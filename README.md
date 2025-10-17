# Shaunebu.MAUI.LocalizationManager 🗄️✨


![NuGet Version](https://img.shields.io/nuget/v/Shaunebu.MAUI.LocalizationManager?color=blue&label=NuGet)

![NET Support](https://img.shields.io/badge/.NET%20MAUI-%3E%3D%208.0-blueviolet) [![Support](https://img.shields.io/badge/support-buy%20me%20a%20coffee-FFDD00)](https://buymeacoffee.com/jcz65te)

**Shaunebu.MAUI.LocalizationManager** provides a powerful and flexible way to manage **localization** in your .NET MAUI applications.  
It is an enhanced version of the Xamarin Community Toolkit’s `LocalizationResourceManager`, adapted and improved for .NET MAUI.

🚀 Installation
---------------

Install via **NuGet**:

`PM> Install-Package Shaunebu.MAUI.LocalizationManager`

**NuGet Link:** Shaunebu.MAUI.LocalizationManager
Compatible with **.NET MAUI 8+** projects.

⚙ Setup
-------

Configure localization with the **builder extension**:

```csharp
var builder = MauiApp.CreateBuilder();
builder
    .UseMauiApp<App>()
    .UseLocalizationResourceManager(settings =>
    {
        settings.AddResource(AppResources.ResourceManager);
        settings.RestoreLatestCulture(true);
    });
```

### Available settings methods

| Method | Description |
| --- | --- |
| `AddResource` | Add one or more `ResourceManager` instances |
| `AddFileResource` | Add file-based resource managers (supports runtime read/write with `ResourceWriter` / `ResourceReader`) |
| `InitialCulture` | Set the startup culture (default: system culture) |
| `RestoreLatestCulture` | Restore latest used culture on app start |
| `SupportNameWithDots` | Enable resource keys containing dots (configurable substitution) |
| `SuppressTextNotFoundException` | Suppress errors when resource not found, with optional placeholder text |

* * *

🧩 Features
-----------

*   ✅ Multiple Resource Managers
    
*   ✅ File-based resource manager support
    
*   ✅ Stores and restores latest culture
    
*   ✅ DI-ready `ILocalizationResourceManager` interface
    
*   ✅ Supports `TranslateExtension` (XAML) & `LocalizedString` (Code)
    
*   ✅ Culture-aware bindings (`TranslateBindingExtension`) with plural & format support
    
*   ✅ Resource name dot support
    
*   ✅ Placeholder text for missing resources
    

* * *

🔤 Use in XAML
--------------

Add namespace reference:

```xml
xmlns:localization="clr-namespace:Shaunebu.MAUI.LocalizationManager;assembly=Shaunebu.MAUI.LocalizationManager"
```

Use `Translate` for localized text:

```xml
<Label
    Text="{localization:Translate WelcomeToMAUI}"
    FontSize="18"
    HorizontalOptions="Center"/>
```

* * *

🔗 Custom Bindings with TranslateBindingExtension
-------------------------------------------------

### Pluralization

```xml
<Button Text="{localization:TranslateBinding Count, TranslateFormat=ClickedManyTimes, TranslateOne=ClickedOneTime, TranslateZero=ClickMe}" />
```

### Date / Time

```xml
<Label Text="{localization:TranslateBinding CurrentDateTime, TranslateFormat=DateIs}"/>
<Label Text="{localization:TranslateBinding CurrentDateTime, TranslateFormat=TimeIs}"/>
```

### Currency

```xml
<Label Text="{localization:TranslateBinding Price, TranslateFormat=TotalPrice}" />
```

### Collections

```xml
<CollectionView ItemsSource="{Binding Fruits}">
    <CollectionView.ItemTemplate>
        <DataTemplate>
            <Label Text="{localization:TranslateBinding ., TranslateValue=True}"/>
        </DataTemplate>
    </CollectionView.ItemTemplate>
</CollectionView>
```

### Booleans

```xml
<Label Text="{localization:TranslateBinding OrderSent, TranslateTrue=Yes, TranslateFalse=No}" />
```

* * *

🖥️ Use in Code
---------------

### Localized Strings

```csharp
public LocalizedString HelloWorld { get; } = 
    new(() => $"{AppResources.Hello}, {AppResources.World}!");
```

### With Dependency Injection

```csharp
public MainPage(ILocalizationResourceManager resourceManager)
{
    HelloWorld = new(() => $"{resourceManager["Hello"]}, {resourceManager["World"]}!");
}
```

Bind in XAML:

```xml
<Label Text="{Binding HelloWorld.Localized}" FontSize="32"/>
```

### Change Culture at Runtime

```chsarp
resourceManager.CurrentCulture = new CultureInfo("en");
```

* * *

🌐 Culture Management
---------------------

| Property / Method | Description |
| --- | --- |
| `CurrentCulture` | Get/Set current culture (applies immediately) |
| `DefaultCulture` | Get system culture |
| `GetValue` / `[]` | Retrieve localized text manually |
| `ReleaseAllResources()` | Release resources (file-based scenarios) |

* * *

🛠 Example Flow
---------------

```chsarp
public partial class MainPage : ContentPage
{
    private readonly ILocalizationResourceManager resourceManager;

    public MainPage(ILocalizationResourceManager resourceManager)
    {
        InitializeComponent();
        this.resourceManager = resourceManager;
    }

    void SwitchLanguage()
    {
        resourceManager.CurrentCulture = new CultureInfo("fr");
    }
}
```

* * *

🔍 Comparison & Advantages
--------------------------

| Feature | Shaunebu.MAUI.LocalizationManager | Xamarin Community Toolkit | MAUI Toolkit |
| --- | --- | --- | --- |
| Multiple Resource Managers | ✅ | ❌ | ❌ |
| File-based resources | ✅ | ❌ | ❌ |
| Restore latest culture | ✅ | ❌ | ❌ |
| `ILocalizationResourceManager` for DI | ✅ | ❌ | ❌ |
| Plural / Format binding | ✅ | ❌ | ❌ |
| WeakEventManager support | ✅ | ✅ | ✅ |

**Key Advantages:**
1.  Works seamlessly in .NET MAUI projects.
    
2.  More powerful than the original XCT version.
    
3.  DI-ready for ViewModels and services.
    
4.  Format, pluralization, collections, booleans supported in XAML.