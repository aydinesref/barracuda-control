# Contributing

Thanks for taking the time to improve Barracuda Control.

## Reporting an issue

Use the Bug report template. Include the app version, Windows version, headset model and USB receiver VID/PID, exact reproduction steps, and expected versus actual behavior. Review logs and screenshots for private information before posting them.

## Proposing a change

1. Discuss hardware compatibility or protocol changes in an issue first.
2. Work on a focused branch and keep unrelated formatting changes separate.
3. Build with the .NET 8 SDK and run the battery self-test.
4. For HID changes, verify the exact supported device, response validation, route restoration and read-back behavior. Do not introduce unknown commands, firmware writes or broad device access.
5. For UI changes, check both English and Turkish layouts. For installer changes, verify install, uninstall and reinstall.
6. Explain the change, test coverage, and any untested hardware in the pull request.

Keep upstream license notices intact. Do not include proprietary Razer binaries, activation codes, personal diagnostic data, or build outputs.
