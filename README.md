# ArdeshirV.Forms

[![NuGet](https://img.shields.io/nuget/v/ArdeshirV.Forms.svg)](https://www.nuget.org/packages/ArdeshirV.Forms)
[![License: LGPL-3.0-or-later](https://img.shields.io/badge/license-LGPL--3.0--or--later-blue.svg)](https://github.com/ArdeshirV/ArdeshirV.Forms/blob/master/LICENSE)
[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4.svg)](https://dotnet.microsoft.com/)

`ArdeshirV.Forms` is a collection of ready-to-use **Windows Forms** components for .NET:

- 🎨 **`FormBase`** — extended base form with gradient backgrounds, inactive-state colors, fade-in/fade-out, drag-to-move, animated shrinking and splash integration.
- ℹ️ **`FormAbout`** — tabbed About box with Copyright, Credits, Donation (cryptocurrency addresses with QR codes) and License tabs.
- 🚨 **`FormErrorHandler`** — error dialog with stack trace, expand/collapse, copy, inner-exception navigation and issue-report link.
- 💬 **`FormMessage`** — customizable replacement for `MessageBox.Show`.
- ⌨️ **`FormInput`** — input dialog with optional validation callback.
- ⏳ **`FormSplash`** — splash screen with timed close or progress callback.
- 🖼️ **`ComboBoxImage`** — owner-drawn `ComboBox` displaying images for items.
- 🗂️ **`GlobalResouces`**, `DefaultDonationList`, `DefaultCreditList` — built-in logos, license texts, cryptocurrency logos and default donation/credit data.
- 🔳 **`ArdeshirV.Tools.QrCode`** — QR Code generator embedded in the package (same assembly, `ArdeshirV.Tools.QrCode` namespace).

> ⚠️ Requires **Windows** and a project targeting `net8.0-windows` (or later) with `<UseWindowsForms>true</UseWindowsForms>`.

## 📦 Installation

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
  <PackageReference Include="ArdeshirV.Forms" Version="5.0.2" />
</ItemGroup>
```

Your project must enable Windows Forms:

```xml
<PropertyGroup>
  <TargetFramework>net8.0-windows</TargetFramework>
  <UseWindowsForms>true</UseWindowsForms>
</PropertyGroup>
```

## 🚀 Quick start: `FormBase`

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

> 📌 `inherit_from_FormBase` vs `inherit_from_Form` and the Visual Studio designer:

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/inherit_from_Form.png" width="360" alt="Inherit from Form">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/inherit_from_FormBase.png" width="360" alt="Inherit from FormBase">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/inherit_from_Form_form.png" width="360" alt="Form designer">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/inherit_from_FormBase_form.png" width="360" alt="FormBase designer">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/inherit_from_FormBaseLime_Code.png" width="360" alt="FormBase lime code">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/inherit_from_FormBase_Properties.png" width="360" alt="FormBase properties">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/inherit_from_FormFireActive_form.png" width="360" alt="FormBase active gradient">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/inherit_from_FormFireInActive_form.png" width="360" alt="FormBase inactive gradient">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/inherit_from_FormFireInActive_form_Properties.png" width="360" alt="FormBase inactive properties">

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

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/TestArdeshirVFormsInitial.png" width="320" alt="FormBase initial">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/TestArdeshirVFormsVariables.png" width="420" alt="FormBase size variables">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/TestForms001.png" width="420" alt="TestForms">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/TestForm_References.png" width="280" alt="TestForms references">

### ✂️ Shrinking and fading

```csharp
private void ButtonShrinkWidth_Click(object sender, EventArgs e)
{
    ShrinkWidthByTime(Width - 150);
}

private void ButtonShrinkHeight_Click(object sender, EventArgs e)
{
    ShrinkHeightByTime(Height - 100);
}
```

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormShrinkCode.png" width="420" alt="Form shrink code">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/ShrinkCode.png" width="420" alt="Shrink code">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/TestArdeshirVFormsShrinkHorizontally.png" width="280" alt="Shrinking horizontally">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/TestArdeshirVFormsShrinkHorizontallyFinished.png" width="220" alt="Shrink finished">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/TestArdeshirVFormFadeOut.png" width="300" alt="Fade out">

### ⏳ Splash image on a `FormBase`

```csharp
public MainForm()
{
    InitializeComponent();
    SplashImage = Properties.Resources.SplashImage;
}
```

## 💬 `FormMessage`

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

Supported buttons follow `MessageBoxButtons`: `OK`, `OKCancel`, `YesNo`, `YesNoCancel`, `RetryCancel`, `AbortRetryIgnore`. Supported icons: `None`, `Information`, `Error`, `Warning`, `Question`.

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormMessageTestForm.png" width="360" alt="FormMessage">

## ⌨️ `FormInput`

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

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormInputCode.png" width="420" alt="FormInput code">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormInputTestFormWithWrongInput.png" width="360" alt="FormInput validation error">

## 🚨 `FormErrorHandler`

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

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormErrorHandler.png" width="380" alt="FormErrorHandler">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormErrorHandlerCode.png" width="400" alt="FormErrorHandler code">

## ℹ️ `FormAbout`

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

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutShowCode.png" width="420" alt="FormAbout show code">

### ©️ Copyright tab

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

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutCopyrightCode.png" width="420" alt="FormAbout copyright code">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutTestFormCopyright.png" width="380" alt="FormAbout copyright tab">

### 👥 Credits tab

```csharp
var credits = new[]
{
    new Credits(Application.ProductName, new[]
    {
        new Credit("ArdeshirV", "Founder and developer of ArdeshirV.Forms.", logo),
        new Credit("My Team", "Developed and tested the application.", teamLogo)
    })
};
```

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutCreditsCode.png" width="420" alt="FormAbout credits code">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutTestFormCredits.png" width="380" alt="FormAbout credits tab">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutTestFormCredits2.png" width="380" alt="FormAbout credits tab 2">

### 💰 Donation tab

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

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutDonationCode.png" width="420" alt="FormAbout donation code">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutTestFormDonation.png" width="380" alt="FormAbout donation tab">

### 📜 License tab

```csharp
string lgpl = GlobalResouces.Licenses.LGPLLicense;
Image lgplLogo = GlobalResouces.Licenses.LGPLLicenseLogo;

string gpl = GlobalResouces.Licenses.GPLLicense;
Image gplLogo = GlobalResouces.Licenses.GPLLicenseLogo;

string mit = GlobalResouces.Licenses.MITLicense;
Image mitLogo = GlobalResouces.Licenses.MITLicenseLogo;
```

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutLicensesCode.png" width="420" alt="FormAbout licenses code">
<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormAboutTestFormLicense.png" width="380" alt="FormAbout license tab">

### 🧭 Using `FormAbout` from the Designer

1. Inherit the form from `FormBase`.
2. Use a button click handler that builds `FormAboutData` and calls `FormAbout.Show(data)`.
3. `FormAbout` reads `AssemblyTitle`, `AssemblyProduct`, `AssemblyVersion`, `AssemblyCompany`, `AssemblyCopyright` and `AssemblyDescription` from the owning application's project/assembly metadata for the default copyright entry.

## ⏳ `FormSplash`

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

<img src="https://raw.githubusercontent.com/ArdeshirV/ArdeshirV.Forms/master/Images/FormSplashTestForm.png" width="360" alt="FormSplash">

## 🖼️ `ComboBoxImage`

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

## 🔳 QR Code generation

The QR generator is compiled into the `ArdeshirV.Forms` assembly under the `ArdeshirV.Tools.QrCode` namespace. Generate and save a QR image:

```csharp
using System.Drawing.Imaging;
using QR = ArdeshirV.Tools.QrCode.QrCode;

var qr = QR.EncodeText("https://example.com", QR.Ecc.High);
using System.Drawing.Bitmap bitmap = qr.ToBitmap(scale: 6, border: 2);
bitmap.Save("qr.png", ImageFormat.Png);
```

`FormAbout` uses this library automatically to render donation QR codes.

## 🎨 Custom icons and resources

```csharp
// GlobalResouces has built-in component logos and author photos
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

## 🧱 Project layout

```text
ArdeshirV.Forms/
├─ ArdeshirV.Forms/               # Main WinForms library (NuGet package)
├─ ArdeshirV.Tools.QrCode/        # QR Code generator sources (submodule, compiled into ArdeshirV.Forms)
├─ Test ArdeshirV.Forms/          # Demo WinForms application
├─ Tests/                         # xUnit tests for QR generator and Extractor
├─ Images/                        # Screenshots used in this README
├─ ArdeshirV.Forms.sln
└─ README.md
```

## 🛠️ Build from source

Requirements: .NET 8 SDK or later. Building on Linux/macOS is possible with Windows targeting enabled; running WinForms applications requires Windows.

```bash
git submodule update --init --recursive
dotnet restore ArdeshirV.Forms.sln
dotnet build ArdeshirV.Forms.sln -c Release
dotnet test Tests/Tests.csproj -c Release
```

Create the NuGet package:

```bash
dotnet pack ArdeshirV.Forms/ArdeshirV.Forms.csproj -c Release -o ./artifacts
```

Publish to NuGet:

```bash
dotnet nuget push ./artifacts/ArdeshirV.Forms.5.0.2.nupkg \
  --api-key <NUGET_API_KEY> \
  --source https://api.nuget.org/v3/index.json
```

A GitHub Actions workflow is included at `.github/workflows/publish.yml`. Pushing a tag such as `v5.0.2` restores, builds, tests, packs and publishes the package to GitHub Packages automatically. If the `NUGET_API_KEY` repository secret is configured, it also publishes to NuGet.org.

Install from GitHub Packages:

```bash
dotnet nuget add source "https://nuget.pkg.github.com/ArdeshirV/index.json" \
  --name github --username YOUR_GITHUB_USERNAME \
  --password YOUR_GITHUB_TOKEN --store-password-in-clear-text
dotnet package add ArdeshirV.Forms
```

Run the demo application on Windows:

```powershell
dotnet run --project "Test ArdeshirV.Forms/TestForms.csproj"
```

## 📄 License

`ArdeshirV.Forms` is licensed under **LGPL-3.0-or-later**. `ArdeshirV.Tools.QrCode` is licensed under **MIT**. See [LICENSE](https://github.com/ArdeshirV/ArdeshirV.Forms/blob/master/LICENSE) and `ArdeshirV.Tools.QrCode/LICENSE` for details.
