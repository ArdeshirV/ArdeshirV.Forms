# ArdeshirV.Forms

[![NuGet](https://img.shields.io/nuget/v/ArdeshirV.Forms.svg)](https://www.nuget.org/packages/ArdeshirV.Forms)
[![License: LGPL-3.0-or-later](https://img.shields.io/badge/license-LGPL--3.0--or--later-blue.svg)](https://github.com/ArdeshirV/ArdeshirV.Forms/blob/master/LICENSE)

`ArdeshirV.Forms` is a collection of ready-to-use Windows Forms components for .NET:

- **`FormBase`** — base form with gradient backgrounds, inactive-state colors, fade-in/fade-out, mouse-drag moving, animated shrinking and splash integration.
- **`FormAbout`** — tabbed About box with Copyright, Credits, Donation (cryptocurrency addresses with QR codes) and License tabs.
- **`FormErrorHandler`** — error dialog with stack trace, expand/collapse, copy, inner exception navigation and issue-report link.
- **`FormMessage`** — customizable replacement for `MessageBox.Show`.
- **`FormInput`** — input dialog with optional validation callback.
- **`FormSplash`** — splash screen with timed close or progress callback.
- **`ComboBoxImage`** — owner-drawn `ComboBox` with images for items.
- **`GlobalResouces`**, `DefaultDonationList`, `DefaultCreditList` — built-in logos, license texts, cryptocurrency logos and default donation/credit data.
- **`ArdeshirV.Tools.QrCode`** — QR Code generator embedded in the package (same assembly, `ArdeshirV.Tools.QrCode` namespace).

> Requires **Windows** and a project targeting `net8.0-windows` (or later) with `<UseWindowsForms>true</UseWindowsForms>`.

## Installation

### .NET 10 CLI

```bash
dotnet package add ArdeshirV.Forms
```

### Older .NET SDKs

```bash
dotnet add package ArdeshirV.Forms
```

### Package Manager Console

```powershell
Install-Package ArdeshirV.Forms
```

### Direct `PackageReference`

```xml
<ItemGroup>
  <PackageReference Include="ArdeshirV.Forms" Version="5.0.0" />
</ItemGroup>
```

Your project must enable Windows Forms:

```xml
<PropertyGroup>
  <TargetFramework>net8.0-windows</TargetFramework>
  <UseWindowsForms>true</UseWindowsForms>
</PropertyGroup>
```

## Screenshots - Test ArdeshirV.Forms components in Windows Forms:

| Component | Preview |
| --- | --- |
| `FormBase` | <img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/TestArdeshirVFormsInitial.png" width="320" alt="FormBase"> |
| About — Copyright | <img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutTestFormCopyright.png" width="320" alt="FormAbout Copyright"> |
| About — Credits | <img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutTestFormCredits.png" width="320" alt="FormAbout Credits"> |
| About — Donation | <img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutTestFormDonation.png" width="320" alt="FormAbout Donation"> |
| About — License | <img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutTestFormLicense.png" width="320" alt="FormAbout License"> |
| `FormErrorHandler` | <img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormErrorHandler.png" width="320" alt="FormErrorHandler"> |
| `FormMessage` | <img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormMessageTestForm.png" width="320" alt="FormMessage"> |
| `FormInput` validation | <img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormInputTestFormWithWrongInput.png" width="320" alt="FormInput"> |
| `FormSplash` | <img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormSplashTestForm.png" width="320" alt="FormSplash"> |
| Shrink horizontally | <img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/TestArdeshirVFormsShrinkHorizontally.png" width="320" alt="Shrink"> |
| Fade out | <img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/TestArdeshirVFormFadeOut.png" width="320" alt="Fade out"> |

## Quick start: `FormBase`

Inherit your form from `ArdeshirV.Forms.FormBase` instead of `System.Windows.Forms.Form`:

```csharp
using System.Drawing;
using System.Windows.Forms;
using ArdeshirV.Forms;

public class MainForm : FormBase
{
    public MainForm()
    {
        Text = "My Application";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(640, 400);

        BackgoundStartGradientColor = Color.White;
        BackgoundEndGradientColor = Color.Lime;
        BackgoundInactiveStartGradientColor = Color.White;
        BackgoundInactiveEndGradientColor = Color.LightBlue;
        BackgroundGradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
        BackgroundInactiveGradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;

        OnShrinkEnd += (sender, e) => { /* update UI after shrink */ };
    }
}
```

Useful `FormBase` members:

```csharp
// Gradient background
form.BackgroundGradientColor = true;
form.BackgoundStartGradientColor = Color.White;
form.BackgoundEndGradientColor = Color.CornflowerBlue;
form.BackgoundInactiveStartGradientColor = Color.White;
form.BackgoundInactiveEndGradientColor = Color.LightGray;
form.BackgroundGradientMode = LinearGradientMode.Vertical;
form.BackgroundInactiveGradientMode = LinearGradientMode.Horizontal;

// Fade in / fade out on show / close
form.OpacityChanger = true;

// Allow dragging the form by its client area and child controls
form.MoveFormWithMouse = true;

// Animated or instant resizing
form.ShrinkWidthByTime(form.Width - 150);
form.ShrinkHeightByTime(form.Height - 100);
form.ShrinkWidth(form.Width - 150);
form.ShrinkHeight(form.Height - 100);

// Events
form.OnShrinkBegan += (s, e) => { };
form.OnShrinkEnd += (s, e) => { };
form.OnBackgroundGradientColorChange += (s, e) => { };

// Copy visual settings from another FormBase
form.FollowFormBase(masterForm);

// Draggable child controls
form.AddSpecialMouseEvent(form);
form.RemoveSpecialMouseEvent(form);
```

### Splash image on a `FormBase`

```csharp
public MainForm()
{
    InitializeComponent();
    SplashImage = Properties.Resources.SplashImage;
}
```

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormSplashTestForm.png" width="360" alt="Splash screen">

## `FormMessage`

Drop-in styled replacement for `MessageBox`:

```csharp
using System.Windows.Forms;
using ArdeshirV.Forms;

DialogResult result = FormMessage.Show(
    this,
    "Do you want to save changes?",
    "Confirm",
    MessageBoxButtons.YesNoCancel,
    MessageBoxIcon.Question);

if (result == DialogResult.Yes)
{
    // save
}
```

Short overloads:

```csharp
FormMessage.Show(this, "Operation completed.");
FormMessage.Show(this, "Operation completed.", "Status");
FormMessage.Show(this, "Retry?", "Error", MessageBoxButtons.RetryCancel);
```

Supported buttons follow `MessageBoxButtons`: `OK`, `OKCancel`, `YesNo`, `YesNoCancel`, `RetryCancel`, `AbortRetryIgnore`.

## `FormInput`

Simple input:

```csharp
using ArdeshirV.Forms;

if (FormInput.Show(this, out string name) == DialogResult.OK)
{
    // use name
}
```

Input with validation and custom text/default value/size:

```csharp
using System.Drawing;
using ArdeshirV.Forms;

bool IsInteger(string input, out string error)
{
    error = string.Empty;
    if (int.TryParse(input, out _))
        return true;

    error = "Please enter an integer number.";
    return false;
}

if (FormInput.Show(this,
                   out string value,
                   IsInteger,
                   "Enter an integer: ",
                   "Input",
                   "0",
                   new Size(420, 0)) == DialogResult.OK)
{
    int number = int.Parse(value);
}
```

The validation callback runs when **OK** is clicked. On failure the error is shown under the text box and the dialog stays open.

## `FormErrorHandler`

Show an unexpected exception with stack trace, Copy, More/Less, Inner Error and an optional report link:

```csharp
using ArdeshirV.Forms;

try
{
    RunApplication();
}
catch (Exception ex)
{
    FormErrorHandler.Show(
        this,
        ex,
        "https://github.com/ArdeshirV/ArdeshirV.Forms/issues/new");
}
```

Without a report link:

```csharp
FormErrorHandler.Show(this, ex);
```

Use it in global exception handlers:

```csharp
Application.ThreadException += (sender, e) =>
    FormErrorHandler.Show(activeForm, e.Exception);

AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
    FormErrorHandler.Show(activeForm, e.ExceptionObject as Exception);
```

## `FormAbout`

The About box supports multiple components, each with its own copyright, credits, licenses and donations. The donation tab can generate QR codes for addresses, copy addresses/QR images and save QR images.

Basic example with automatic assembly metadata:

```csharp
using System.Windows.Forms;
using ArdeshirV.Forms;

private void ShowAbout()
{
    string product = Application.ProductName;
    string website = "https://github.com/ArdeshirV/ArdeshirV.Forms";
    string email = "ArdeshirV@protonmail.com";

    var copyrights = new[]
    {
        new Copyright(this, Properties.Resources.Logo)
    };

    var credits = new[]
    {
        new Credits(product, new[]
        {
            DefaultCreditList.GetItem("ArdeshirV.Forms"),
            new Credit("My Team", "Developed and tested the application.", Properties.Resources.Logo)
        })
    };

    var licenses = new[]
    {
        new License(product,
                    GlobalResouces.Licenses.LGPLLicense,
                    GlobalResouces.Licenses.LGPLLicenseLogo)
    };

    var donations = new[]
    {
        new Donations(product, new[]
        {
            DefaultDonationList.CreateDonationByDefaultLogos(
                "Bitcoin", "1GtjrxH6t8om8KwHAHKpcG5SAwVSsm4PEi"),
            DefaultDonationList.CreateDonationByDefaultLogos(
                "Ethereum", "0x6E6465394D14975956cd1BD37ab4E35F2C60300E")
        })
    };

    var data = new FormAboutData(
        this,
        copyrights,
        credits,
        licenses,
        donations,
        website,
        email);

    FormAbout.Show(data);
}
```

### Explicit copyright metadata

```csharp
var copyright = new Copyright(
    "My Product",
    "2.0.0",
    "My Company",
    "Copyright © 2026 My Company",
    "My product description",
    myLogo);

var data = new FormAboutData(this, new[] { copyright }, null, null, null,
                             "https://example.com", "support@example.com");
FormAbout.Show(data);
```

### Custom donation list

```csharp
var donation = new Donation(
    "Bitcoin",
    "1GtjrxH6t8om8KwHAHKpcG5SAwVSsm4PEi",
    GlobalResouces.CurrencyLogos.GetItemByName("Bitcoin"));

var donations = new[] { new Donations(Application.ProductName, new[] { donation }) };
```

Browse built-in currency logos:

```csharp
foreach (string currency in GlobalResouces.CurrencyLogos.NamesList)
    Console.WriteLine(currency);

var logo = GlobalResouces.CurrencyLogos.GetItemByName("Bitcoin");
```

### Built-in license resources

```csharp
string lgpl = GlobalResouces.Licenses.LGPLLicense;
Image lgplLogo = GlobalResouces.Licenses.LGPLLicenseLogo;

string gpl = GlobalResouces.Licenses.GPLLicense;
Image gplLogo = GlobalResouces.Licenses.GPLLicenseLogo;

string mit = GlobalResouces.Licenses.MITLicense;
Image mitLogo = GlobalResouces.Licenses.MITLicenseLogo;
```

### Using `FormAbout` from the Designer

1. Inherit the form from `FormBase`.
2. Use a button click handler that builds `FormAboutData` and calls `FormAbout.Show(data)`.
3. `FormAbout` reads `AssemblyTitle`, `AssemblyProduct`, `AssemblyVersion`, `AssemblyCompany`, `AssemblyCopyright` and `AssemblyDescription` from the owning application’s project/assembly metadata for the default copyright entry.

## `FormSplash`

Timed splash screen (default 3000 ms):

```csharp
using System.Drawing;
using ArdeshirV.Forms;

FormSplash.Show(this, Properties.Resources.SplashImage);
FormSplash.Show(this, Properties.Resources.SplashImage, 5000);
```

Splash with progress callback:

```csharp
FormSplash splash = FormSplash.Show(
    this,
    Properties.Resources.SplashImage,
    5000,
    progressBar =>
    {
        // Update progressBar or report loading progress.
        // Returning closes the splash form automatically.
        progressBar.Value = 100;
    });

splash.SplashEnd += (s, e) =>
{
    // Continue application startup here.
};
```

The splash image is sized to its native dimensions; when a progress callback is supplied the progress bar is added below the image.

## `ComboBoxImage`

```csharp
using System.Drawing;
using System.Windows.Forms;
using ArdeshirV.Forms;

var combo = new ComboBoxImage
{
    Location = new Point(12, 12),
    Size = new Size(200, 28),
    Images = new ImageList { ImageSize = new Size(16, 16) }
};

combo.Images.Images.Add("Bitcoin", GlobalResouces.CurrencyLogos.GetItemByName("Bitcoin"));
combo.Images.Images.Add("Ethereum", GlobalResouces.CurrencyLogos.GetItemByName("Ethereum"));
combo.Items.Add("Bitcoin");
combo.Items.Add("Ethereum");
combo.SelectedIndex = 0;

this.Controls.Add(combo);
```

The item text is used as the image key in `Images`. The combo box is owner-drawn with `DropDownList` style.

## QR Code generation

The QR generator is compiled into the `ArdeshirV.Forms` assembly under the `ArdeshirV.Tools.QrCode` namespace. Generate and save a QR image:

```csharp
using System.Drawing.Imaging;
using QR = ArdeshirV.Tools.QrCode.QrCode;

var qr = QR.EncodeText("https://example.com", QR.Ecc.High);
using System.Drawing.Bitmap bitmap = qr.ToBitmap(scale: 6, border: 2);
bitmap.Save("qr.png", ImageFormat.Png);
```

`FormAbout` uses this library automatically to render donation QR codes.

## Custom icons and resources

```csharp
// GlobalResource has built-in component logos and author photos
Image formsLogo = GlobalResouces.ComponentsLogos.ArdeshirVFormsLogo;
Image qrLogo = GlobalResouces.ComponentsLogos.QrCodeLogo;
Image ardeshirV = GlobalResouces.AuthorsPhotos.ArdeshirV;
```

Typical Designer configuration for a `FormBase`:

- Set `BackgroundGradientColor = true`.
- Choose active colors with `BackgoundStartGradientColor` / `BackgoundEndGradientColor`.
- Choose inactive colors with `BackgoundInactiveStartGradientColor` / `BackgoundInactiveEndGradientColor`.
- Set `BackgroundGradientMode` and `BackgroundInactiveGradientMode`.
- Set `OpacityChanger = true` for fade animations.
- Keep `MoveFormWithMouse = true` to let users drag the form by its client area.
- Use `AddSpecialMouseEvent(this)` when child controls should also drag the form.
- Use `FollowParentFormBase = true` so child forms inherit the parent `FormBase` styling.

## Build from source

Requirements: .NET SDK and Windows for running WinForms apps. Building on Linux/macOS is possible with Windows targeting enabled.

```bash
git submodule update --init --recursive
dotnet build ArdeshirV.Forms.sln
```

Create the NuGet package:

```bash
dotnet pack ArdeshirV.Forms/ArdeshirV.Forms.csproj -c Release -o ./artifacts
```

Publish to NuGet:

```bash
dotnet nuget push ./artifacts/ArdeshirV.Forms.5.0.0.nupkg \
  --api-key <NUGET_API_KEY> \
  --source https://api.nuget.org/v3/index.json
```

A GitHub Actions workflow is included at `.github/workflows/publish.yml`. Pushing a tag such as `v5.0.0` and configuring the `NUGET_API_KEY` repository secret builds, packs and publishes the package automatically.

Run the demo application on Windows:

```powershell
dotnet run --project "Test ArdeshirV.Forms/TestForms.csproj"
```

## Project layout

```text
ArdeshirV.Forms/
├─ ArdeshirV.Forms/               # Main WinForms library (NuGet package)
├─ ArdeshirV.Tools.QrCode/        # QR Code generator sources (submodule, compiled into ArdeshirV.Forms)
├─ Test ArdeshirV.Forms/          # Demo application
├─ Images/                        # Screenshots used in this README
├─ ArdeshirV.Forms.sln
└─ README.md
```

## License

`ArdeshirV.Forms` is licensed under **LGPL-3.0-or-later**. `ArdeshirV.Tools.QrCode` is licensed under **MIT**. See [LICENSE](https://github.com/ArdeshirV/ArdeshirV.Forms/blob/master/LICENSE) and `ArdeshirV.Tools.QrCode/LICENSE` for details.
## [ArdeshirV.Forms](https://github.com/ArdeshirV/ArdeshirV.Forms) is a customized version of everyday Windows .NET forms, such as About Box, Error Handler, Splash Screen, and my base Windows form with many fantastic special abilities.

### Describtion
The 'ArdeshirV.Forms.dll' is the main target library that contains a set of everyday Windows forms, such as About Box, Error Handler, Splash Form, and my own custom Windows base form for all my own Windows forms with many new abilities and beauties. You are free to use the 'ArdeshirV.Forms.dll' library in your code with different kinds of licenses without any problem because I published this library with the LGPL license that allows you to use this library in all kinds of projects with varied licenses.

### Example
The 'Test.ArdeshirV.Forms.zip' file contains three files: 'ArdeshirV.Forms.dll', 'ArdeshirV.Tools.QrCode.dll', and 'TestForms.exe'. The 'TestForms.exe' is a simple application that showcases the power of the 'ArdeshirV.Forms.dll' library and all the abilities of that library. This app is just for testing the library, and it only works alongside the 'ArdeshirV.Forms.dll' library:

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutTestFormCopyright.png" alt="ArdeshirV.Forms.FormAbout">

I hope you use "ArdeshirV.Forms" in your project to create fantastic Windows Forms applications. You can access its repository on Github [here](https://github.com/ArdeshirV/ArdeshirV.Forms).

#### Copyright&copy; 2002-2023 [ArdeshirV](mailto:ArdeshirV@protonmail.com), Licensed under LGPL
