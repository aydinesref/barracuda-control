# Architecture and validation

## Components

| Component | Responsibility |
| --- | --- |
| `App.xaml.cs` | WPF lifecycle, single-instance mutex and cooperative shutdown, diagnostic entry points. |
| `MainWindow.xaml(.cs)`, `Loc.cs` | Desktop controls, localization, polling orchestration, output-level visualization. |
| `Headset.cs`, `Hid.cs` | Supported USB HID discovery, framed requests, validated device read/write and route restoration. |
| `BatteryMath.cs` | Device percentage priority and bounded, model-specific voltage estimate. |
| `BatteryOverlay.xaml(.cs)`, `OverlayPreferences.cs`, `StartupPreference.cs` | Overlay, local preferences and opt-in Windows startup. |
| `Surround.cs` | Explicit Windows playback selection and integration with the separate official surround application. |
| `build.ps1`, `installer/` | Self-contained publishing, redistribution notices, explicit installation and removal manifest. |

The app does not expose arbitrary register writes or modify headset firmware. Its temporary HID control route is restored before returning from an operation. When restoration is not confirmed, the app reports the failure and pauses automatic polling.

## Diagnostics

Run these commands from PowerShell with the path to the built or installed executable.

```powershell
$exe = "C:\path\to\BarracudaControl.exe"
Start-Process -FilePath $exe -ArgumentList '--self-test', 'battery-tests.txt' -Wait
```

The battery self-test covers seven checks. This is not a substitute for real hardware testing.

For an exclusive device diagnostic, exit the normal app from the tray first. The probe reads supported headset settings without changing them.

```powershell
Start-Process -FilePath $exe -ArgumentList '--probe', 'device-state.json' -Wait
```

Do not publish the entire diagnostic output without reviewing it for private hardware or system information.

To reproduce illustrative interface images without hardware access:

```powershell
Start-Process -FilePath $exe -ArgumentList '--render-preview', 'preview-en', '--english' -Wait
```

## Evidence and limits

| Check | Status |
| --- | --- |
| Build and self-contained Windows x64 packaging | Built successfully |
| Battery conversion self-test | 7/7 passed |
| Native HID battery/voltage and supported settings read | Verified on one physical 1532:0552 receiver during development |
| Supported setting writes | Same-value write and read-back tested during development |
| Per-user install, uninstall and reinstall | Tested |
| Corrected Turkish welcome text | Verified in the actual interactive Setup wizard |
| English and Turkish UI | Inspected using labeled demo previews |
| Headset settings across power cycle | Not independently verified |
| Other receivers or Bluetooth-only connection | Not tested |
| Long-term radio/USB stability, independent surround audio accuracy | Not tested |

Test scope is deliberately limited. Please report reproducible issues rather than assuming all device revisions behave alike.
