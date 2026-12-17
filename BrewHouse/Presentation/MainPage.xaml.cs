using BrewHouse.Presentation.MockData;
using Microsoft.UI.Xaml;
using Windows.UI.ViewManagement;

namespace BrewHouse.Presentation;

public sealed partial class MainPage : Page
{
    // Width threshold in device-independent pixels.
    // Narrow phone         : < 700 → bottom TabBar
    // Tablet / desktop     : ≥ 700 → NavigationView sidebar + hamburger
    // A system side strip (iPhone Duo, folded or unfolded) takes priority at any width → vertical tabs
    private const double WideBreakpoint = 700.0;

    // How much wider one side's safe-area inset must be than the other's to count as a system strip.
    // Other iPhones in landscape inset both sides equally, and tablets/desktop inset neither.
    private const double MinSideStripWidth = 60.0;

    // Clears the clock and Wi-Fi/battery cluster that iOS draws at the top of the strip. The cluster
    // sits lower on the outer display, where the camera is above it.
    private const double UnfoldedTabsTop = 116.0;
    private const double FoldedTabsTop = 164.0;

    // Keeps the tabs off the bezel and centred under the clock, which iOS draws left of the strip's centre.
    private const double SideStripEdgeInset = 16.0;

    // Separates the selection line from full-bleed content such as the Home banner.
    private const double SideStripContentGap = 4.0;

    private const double SideTabHeight = 64.0;

    public MainPage()
    {
        this.InitializeComponent();

        // Hot Design fallback: at runtime Navigation injects the real MainModel.
        this.DataContext = MainPageMockData.Data;

        // Wire up the layout listener as soon as the page is in the visual tree.
        this.Loaded   += OnLoaded;
        this.Unloaded += OnUnloaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Apply layout for the current size immediately on load.
        ApplyLayout(this.ActualWidth, this.ActualHeight);

        // The safe area can settle after the size does when the device folds or rotates.
        ApplicationView.GetForCurrentView().VisibleBoundsChanged += OnVisibleBoundsChanged;

        // Subscribe to window size changes — fires every time the user resizes,
        // rotates the device, or opens/closes a foldable hinge.
        this.SizeChanged += OnSizeChanged;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        this.SizeChanged -= OnSizeChanged;
        ApplicationView.GetForCurrentView().VisibleBoundsChanged -= OnVisibleBoundsChanged;
    }

    private void OnVisibleBoundsChanged(ApplicationView sender, object args)
    {
        ApplyLayout(this.ActualWidth, this.ActualHeight);
    }

    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        ApplyLayout(e.NewSize.Width, e.NewSize.Height);
    }

    /// <summary>
    /// Picks the navigation layout for the current window size and safe area: vertical tabs when iOS
    /// reserves a side strip (iPhone Duo), otherwise bottom tabs when narrow and the sidebar when wide.
    /// </summary>
    private void ApplyLayout(double width, double height)
    {
        var isWide = width >= WideBreakpoint;
        var (stripSide, stripWidth) = GetSideStrip(width);
        var useSideTabs = stripWidth > 0;
        var useSidebar = isWide && !useSideTabs;

        // NavigationView pane — open and auto-docked as a sidebar, hidden when the tabs take over.
        NavView.PaneDisplayMode           = useSidebar ? NavigationViewPaneDisplayMode.Auto
                                                       : NavigationViewPaneDisplayMode.LeftMinimal;
        NavView.IsPaneToggleButtonVisible = useSidebar;
        NavView.IsPaneOpen                = useSidebar;

        BottomTabs.Visibility = isWide || useSideTabs ? Visibility.Collapsed : Visibility.Visible;

        SideTabs.Visibility = useSideTabs ? Visibility.Visible : Visibility.Collapsed;
        if (useSideTabs)
        {
            SideTabs.Width  = stripWidth - SideStripEdgeInset - SideStripContentGap;
            SideTabs.Height = SideTabs.Items.Count * SideTabHeight;
            SideTabs.HorizontalAlignment = stripSide;

            var top = GetSideTabsTop(width, height);
            SideTabs.Margin = stripSide == HorizontalAlignment.Left
                ? new Thickness(SideStripEdgeInset, top, 0, 0)
                : new Thickness(0, top, SideStripEdgeInset, 0);
        }
    }

    private double GetSideTabsTop(double width, double height)
    {
        if (width >= WideBreakpoint)
        {
            return UnfoldedTabsTop;
        }

        // Folded and held sideways, iOS hides the clock and the camera is in a corner at one end of
        // the strip, so centring keeps the tabs clear of it whichever way the device is turned.
        return width > height ? Math.Max(0, (height - SideTabs.Height) / 2) : FoldedTabsTop;
    }

    /// <summary>
    /// The side and width of the strip iOS reserves beside the content; the width is 0 if there is none.
    /// </summary>
    private static (HorizontalAlignment Side, double Width) GetSideStrip(double width)
    {
        var visible = ApplicationView.GetForCurrentView().VisibleBounds;
        var left = Math.Max(0, visible.Left);
        var right = Math.Max(0, width - visible.Right);

        if (Math.Abs(right - left) < MinSideStripWidth)
        {
            return (HorizontalAlignment.Right, 0);
        }

        return right > left ? (HorizontalAlignment.Right, right) : (HorizontalAlignment.Left, left);
    }
}
