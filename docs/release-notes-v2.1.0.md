# Barracuda Control v2.1.0

A Windows desktop control panel for the Razer Barracuda X (2022), packaged as a self-contained per-user installer.

## Highlights

- Native battery level, cable state and voltage with a bounded fallback estimate.
- Draggable mini battery overlay, tray indicator and optional start with Windows.
- Device-native sound presets, ten-band EQ, Do Not Disturb and idle auto-power-off.
- English and Turkish interface, including corrected Unicode text in the Setup wizard.
- Windows x64 Setup, Start menu shortcuts, uninstall support and bundled .NET 8 desktop runtime.

## Downloads

- `BarracudaControl-2.1.0-Setup-x64.exe` — Windows x64 installer.
- `SHA256SUMS.txt` — SHA-256 for the installer.

The setup is unsigned. Verify its checksum before running. Exit any older portable Barracuda Control instance before starting the installed app.

## Supported device

Razer Barracuda X (2022), USB 2.4 GHz receiver **1532:0552**. Only one physical receiver revision has been verified. Bluetooth and other models are outside this release's support scope.

## Validation

Battery self-test: 7/7 passed. Per-user installation, uninstallation and reinstallation tested. Device read and same-value write/read-back were verified during development on the supported receiver. Headset power-cycle persistence and other receiver revisions remain unverified.

Independent project. No Razer firmware, proprietary sound engine, license or official logo is redistributed.
