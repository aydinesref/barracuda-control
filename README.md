<div align="center">
  <img src="src/Assets/logo.png" alt="Barracuda Control icon" width="96" />
  <h1>Barracuda Control</h1>
  <p><strong>An independent Windows control panel for the Razer Barracuda X (2022)</strong></p>
  <p>Battery monitoring · Native EQ · Power settings · Desktop overlay</p>
  <p><a href="https://aydinesref.github.io/barracuda-control/">Download website</a> · <a href="README.tr.md">Türkçe</a> · <a href="CHANGELOG.md">Changelog</a> · <a href="LICENSE">MIT License</a></p>
</div>

![Barracuda Control dashboard](docs/overview-en.png)

*Interface preview with illustrative device telemetry.*

## Why this project exists

The Barracuda X (2022) exposes useful headset settings through its wireless receiver, but accessing them from a Windows PC is not always convenient. Barracuda Control brings battery monitoring and headset configuration into a single desktop app, without installing a replacement audio driver. 

Looking for a Razer Barracuda X (2022) Windows driver? Barracuda Control is an independent companion app, not an official driver. It uses the existing Windows USB HID interface.

## What you can do

| Feature | Details |
| --- | --- |
| Battery monitoring | Device-reported percentage, cable presence, voltage and a clearly marked voltage-based fallback. |
| Desktop overlay | Compact draggable headset battery indicator with saved position; open the panel from the overlay or tray. |
| Sound | Native presets and ten-band relative equalizer; settings are read back from the headset after a write. |
| Power | Do Not Disturb, idle auto-power-off and optional launch with Windows. |
| Playback | Windows playback endpoint selection and output-level visualization; optional integration with an independently installed, licensed Razer 7.1 engine. |
| Installation | Per-user Windows installer, Start menu shortcut, optional desktop shortcut and uninstall support. |
| Language | English and Turkish, with a switch in the title bar. |

<details>
<summary>Screenshots: equalizer and power settings</summary>

![Equalizer interface](docs/equalizer-en.png)

![Power settings interface](docs/power-en.png)

*Both screenshots are labeled demo previews, not captured hardware measurements.*

</details>

## Compatibility

- Windows 10/11, x64.
- **Razer Barracuda X (2022)**, model family RZ04-04430.
- 2.4 GHz USB receiver with hardware ID **1532:0552**.

Tested on one physical receiver of this type. Other headset models, 2021 versions, receiver IDs and Bluetooth-only connections are not supported by this release.

## Install

1. Open the repository's **Releases** section and download `BarracudaControl-2.1.0-Setup-x64.exe`.
2. Compare its SHA-256 with `SHA256SUMS.txt` from the same release.
3. Run the setup wizard and select the installation options.
4. Connect the supported USB receiver, switch the headset to 2.4 GHz and start Barracuda Control from the Start menu.

The installer includes the .NET 8 desktop runtime and installs for the current user, without administrator rights. It is not digitally signed; Windows may identify it as an unknown publisher. No new audio drivers, firmware or system services are installed. If you used an older portable build, exit it from the tray before launching the installed version.

To uninstall, use Windows **Settings > Apps**. User overlay and language preferences are retained for future installations.

## How it works

The application is written in **C# / .NET 8** with **WPF** for the desktop interface. Its HID transport targets the supported vendor-defined receiver interface, validates device responses and serializes requests. It temporarily selects the control route, restores it and verifies the result. A failed restore pauses automatic polling rather than blindly retrying.

Native headset settings are separate from Windows audio routing. The app does not modify firmware, pair receivers, expose arbitrary writes, implement Dolby or Razer's virtual surround engine, or include an activation license.

See [architecture and validation](docs/technical-overview.md) for implementation details, commands and test coverage.

## Build from source

Requirements: Windows x64, .NET 8 SDK, and NSIS 3.13 (for Setup).

```powershell
dotnet build .\src\BarracudaControl.csproj -c Release
powershell -ExecutionPolicy Bypass -File .\build.ps1 -NsisCompiler "C:\path\to\makensis.exe"
```

The build script creates a self-contained x64 payload, includes the required license notices, generates an uninstall manifest, compiles the installer and writes a SHA-256 checksum to the ignored `artifacts/` directory.

## Known limitations

- The firmware decides when the device-reported battery percentage changes. An unchanged percentage does not necessarily indicate stale polling. The cable flag indicates cable presence, not whether charging is complete.
- The voltage fallback is an estimate, used only when the percentage is missing and the necessary voltage/cable information is available.
- Native setting writes use device read-back. Persistence across a headset power cycle has not been independently verified.
- Compatibility beyond the tested receiver, long-duration USB/radio connectivity and independent surround listening tests have not been established.
- The official Razer 7.1 engine is a separate licensed product. Selecting its Windows endpoint is not itself proof that spatial processing is active.

## Support the project

Barracuda Control is free and open source. If it helps you, consider giving the project a **[star on GitHub](https://github.com/aydinesref/barracuda-control)**, [sharing feedback](https://github.com/aydinesref/barracuda-control/issues), or contributing a fix. Financial sponsorship is not available yet.

## Contributing

Hardware reports and targeted improvements are welcome. Please read [CONTRIBUTING.md](CONTRIBUTING.md) before proposing changes; include a model/receiver ID and reproduction steps when reporting an issue.

## License and credits

Barracuda Control's original code is released under the [MIT License](LICENSE). HID transport and protocol research from upstream projects are documented in [THIRD_PARTY_NOTICES.txt](THIRD_PARTY_NOTICES.txt) and the [license notices](licenses/). The self-contained distribution includes .NET runtime notices.

Razer and Barracuda X are product names used for compatibility identification. Barracuda Control is an unofficial, independent project and is not affiliated with, sponsored by, or endorsed by Razer Inc. No official logo, firmware, proprietary audio engine or activation code is included.
