# BrewHouse

A coffee-shop ordering app built with [Uno Platform](https://platform.uno/), with a UX customized for the **iPhone Duo** in each of its fold states.

Browse the menu, build a cart, place an order and track it. The app runs on iOS, Android, WebAssembly and desktop from a single C#/XAML project.

## iPhone Duo UX

The app adapts as the device folds, unfolds or rotates:

| State | Navigation | Content |
| --- | --- | --- |
| **Folded** | Vertical tabs in the side strip iOS reserves next to the content | Single-column phone layout |
| **Unfolded, landscape** (~951pt wide) | Vertical tabs in the side strip | Wide layout: inset hero banner, order summary beside the cart items |
| **Unfolded, portrait** (~669pt wide) | Bottom tab bar | Phone layout with more room |

Other phones get the bottom tab bar, or a sidebar when the window is at least 700px wide. Tablets, desktop and web follow the same width rule.

### How it works

- **Finding the side strip:** the Duo's strip insets one side of the screen much more than the other. The app compares the left and right safe-area insets instead of checking the device model.
- **Placing the tabs:** the vertical tabs sit below the clock and status icons, at different heights when folded and unfolded. Folded and held sideways, they are centered to stay clear of the camera.
- **Reacting to changes:** the layout updates when either the window size or the safe area changes, because the safe area can settle after the resize.
- **Adapting the pages:** the Wide breakpoint is lowered from 1080 to 700, so the unfolded landscape display gets the wide layout. Every page uses `SafeArea` to keep its content out of the strip.

The navigation logic is in [MainPage.xaml.cs](BrewHouse/Presentation/MainPage.xaml.cs), and the breakpoints are in [App.xaml](BrewHouse/App.xaml).

## Run it

You need the .NET 10 SDK and the [Uno Platform prerequisites](https://aka.platform.uno/get-started). iOS builds also need a Mac with Xcode.

```bash
# iOS simulator: build, install and launch
dotnet build BrewHouse/BrewHouse.csproj -f net10.0-ios -p:RuntimeIdentifier=iossimulator-arm64 -t:Run

# Desktop
dotnet run --project BrewHouse/BrewHouse.csproj -f net10.0-desktop

# WebAssembly
dotnet run --project BrewHouse/BrewHouse.csproj -f net10.0-browserwasm
```

To see the fold states, run the app on an iPhone Duo simulator, then fold, unfold and rotate it.

## Built with

Uno Platform single project · MVUX · Uno.Extensions Navigation · Uno Toolkit · Uno Simple theme (light and dark)

## License

[MIT](LICENSE)
