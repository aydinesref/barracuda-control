Unicode true
!include "MUI2.nsh"
!include "LogicLib.nsh"
!include "x64.nsh"
!define APPNAME "Barracuda Control"
!define APPVERSION "2.1.0"
!define UNINSTALLKEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\BarracudaControlIndependent"
Name "${APPNAME} ${APPVERSION}"
OutFile "${OUTFILE}"
InstallDir "$LOCALAPPDATA\Programs\Barracuda Control"
RequestExecutionLevel user
SetCompressor /SOLID lzma
ShowInstDetails show
ShowUninstDetails show
BrandingText "Barracuda Control | Independent Windows utility"
VIProductVersion "2.1.0.0"
VIAddVersionKey /LANG=1033 "ProductName" "Barracuda Control"
VIAddVersionKey /LANG=1033 "FileDescription" "Barracuda Control Setup"
VIAddVersionKey /LANG=1033 "CompanyName" "Barracuda Control contributors"
VIAddVersionKey /LANG=1033 "FileVersion" "2.1.0"
VIAddVersionKey /LANG=1033 "LegalCopyright" "Copyright 2026 Barracuda Control contributors"
!define MUI_ICON "${__FILEDIR__}\..\src\Assets\BarracudaControl.ico"
!define MUI_UNICON "${__FILEDIR__}\..\src\Assets\BarracudaControl.ico"
!define MUI_HEADERIMAGE
!define MUI_HEADERIMAGE_BITMAP "${__FILEDIR__}\header.bmp"
!define MUI_WELCOMEFINISHPAGE_BITMAP "${__FILEDIR__}\welcome.bmp"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TITLE "Barracuda Control 2.1"
!define MUI_WELCOMEPAGE_TEXT "$(WelcomeText)"
!define MUI_FINISHPAGE_RUN "$INSTDIR\BarracudaControl.exe"
!define MUI_FINISHPAGE_RUN_TEXT "$(RunText)"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_LICENSE "${__FILEDIR__}\..\LICENSE"
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "English"
!insertmacro MUI_LANGUAGE "Turkish"
LangString WelcomeText ${LANG_ENGLISH} "Install Barracuda Control, an independent Windows controller for the Barracuda X (2022). No firmware or audio drivers will be installed or changed. This release includes the .NET runtime."
LangString WelcomeText ${LANG_TURKISH} "Barracuda X (2022) için bağımsız Windows kontrol uygulamasını kur. Firmware veya ses sürücüsü kurulmaz ya da değiştirilmez. .NET çalışma zamanı pakete dahildir."
LangString RunText ${LANG_ENGLISH} "Launch Barracuda Control"
LangString RunText ${LANG_TURKISH} "Barracuda Control'u aç"
LangString CoreName ${LANG_ENGLISH} "Barracuda Control (required)"
LangString CoreName ${LANG_TURKISH} "Barracuda Control (gerekli)"
LangString DesktopName ${LANG_ENGLISH} "Desktop shortcut"
LangString DesktopName ${LANG_TURKISH} "Masaüstü kısayolu"
LangString Need64 ${LANG_ENGLISH} "Windows x64 is required."
LangString Need64 ${LANG_TURKISH} "Windows x64 gereklidir."
LangString CloseApp ${LANG_ENGLISH} "Exit Barracuda Control from its tray menu and try again. The installer will not force-close a device operation."
LangString CloseApp ${LANG_TURKISH} "Barracuda Control'u sistem tepsisi menüsünden kapatıp tekrar dene. Kurulum devam eden cihaz işlemini zorla kesmez."
LangString InvalidDir ${LANG_ENGLISH} "For safety, the installer uses its fixed per-user application directory."
LangString InvalidDir ${LANG_TURKISH} "Güvenlik için kurulum yalnızca kullanıcıya ait sabit uygulama klasörünü kullanır."
Function .onInit
  SetShellVarContext current
  ${IfNot} ${RunningX64}
    MessageBox MB_OK|MB_ICONSTOP "$(Need64)"
    SetErrorLevel 2
    Abort
  ${EndIf}
  IfSilent skipLang
  !insertmacro MUI_LANGDLL_DISPLAY
  skipLang:
  StrCmp "$INSTDIR" "$LOCALAPPDATA\Programs\Barracuda Control" goodDir
  IfSilent wrongDir
  MessageBox MB_OK|MB_ICONSTOP "$(InvalidDir)"
  wrongDir:
  SetErrorLevel 2
  Abort
  goodDir:
FunctionEnd
Function CloseInstalledIfLocked
  IfFileExists "$INSTDIR\BarracudaControl.exe" 0 done
  System::Call 'kernel32::CreateFileW(w "$INSTDIR\BarracudaControl.exe", i 0x80000000, i 0, p 0, i 3, i 0x80, p 0) p.r0'
  StrCmp $0 -1 locked
  System::Call 'kernel32::CloseHandle(p r0)'
  Goto done
  locked:
  ExecWait '"$INSTDIR\BarracudaControl.exe" --shutdown' $R0
  StrCmp $R0 0 done
  IfSilent silentError
  MessageBox MB_OK|MB_ICONSTOP "$(CloseApp)"
  silentError:
  SetErrorLevel 2
  Abort
  done:
FunctionEnd
Section "$(CoreName)" SEC_MAIN
  SectionIn RO
  Call CloseInstalledIfLocked
  SetOutPath "$INSTDIR"
  SetOverwrite on
  File /r "${PAYLOAD}\*"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  CreateDirectory "$SMPROGRAMS\Barracuda Control"
  CreateShortCut "$SMPROGRAMS\Barracuda Control\Barracuda Control.lnk" "$INSTDIR\BarracudaControl.exe" "" "$INSTDIR\BarracudaControl.exe" 0
  CreateShortCut "$SMPROGRAMS\Barracuda Control\Uninstall.lnk" "$INSTDIR\Uninstall.exe"
  WriteRegStr HKCU "${UNINSTALLKEY}" "DisplayName" "Barracuda Control"
  WriteRegStr HKCU "${UNINSTALLKEY}" "DisplayVersion" "${APPVERSION}"
  WriteRegStr HKCU "${UNINSTALLKEY}" "Publisher" "Barracuda Control contributors (independent)"
  WriteRegStr HKCU "${UNINSTALLKEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "${UNINSTALLKEY}" "DisplayIcon" "$INSTDIR\BarracudaControl.exe,0"
  WriteRegStr HKCU "${UNINSTALLKEY}" "UninstallString" '$\"$INSTDIR\Uninstall.exe$\"'
  WriteRegStr HKCU "${UNINSTALLKEY}" "QuietUninstallString" '$\"$INSTDIR\Uninstall.exe$\" /S'
  WriteRegDWORD HKCU "${UNINSTALLKEY}" "NoModify" 1
  WriteRegDWORD HKCU "${UNINSTALLKEY}" "NoRepair" 1
SectionEnd
Section "$(DesktopName)" SEC_DESKTOP
  CreateShortCut "$DESKTOP\Barracuda Control.lnk" "$INSTDIR\BarracudaControl.exe" "" "$INSTDIR\BarracudaControl.exe" 0
SectionEnd
Function un.onInit
  SetShellVarContext current
  StrCmp "$INSTDIR" "$LOCALAPPDATA\Programs\Barracuda Control" goodDir
  IfSilent wrongDir
  MessageBox MB_OK|MB_ICONSTOP "$(InvalidDir)"
  wrongDir:
  SetErrorLevel 2
  Abort
  goodDir:
FunctionEnd
Section "Uninstall"
  IfFileExists "$INSTDIR\BarracudaControl.exe" 0 unremove
  System::Call 'kernel32::CreateFileW(w "$INSTDIR\BarracudaControl.exe", i 0x80000000, i 0, p 0, i 3, i 0x80, p 0) p.r0'
  StrCmp $0 -1 un_locked
  System::Call 'kernel32::CloseHandle(p r0)'
  Goto unremove
  un_locked:
  ExecWait '"$INSTDIR\BarracudaControl.exe" --shutdown' $R0
  StrCmp $R0 0 unremove
  IfSilent un_error
  MessageBox MB_OK|MB_ICONSTOP "$(CloseApp)"
  un_error:
  SetErrorLevel 2
  Abort
  unremove:
  ReadRegStr $R1 HKCU "Software\Microsoft\Windows\CurrentVersion\Run" "BarracudaControl"
  StrCmp $R1 '$\"$INSTDIR\BarracudaControl.exe$\" --minimized' 0 +2
  DeleteRegValue HKCU "Software\Microsoft\Windows\CurrentVersion\Run" "BarracudaControl"
  !include "${MANIFEST}"
  Delete "$INSTDIR\Uninstall.exe"
  Delete "$DESKTOP\Barracuda Control.lnk"
  Delete "$SMPROGRAMS\Barracuda Control\Barracuda Control.lnk"
  Delete "$SMPROGRAMS\Barracuda Control\Uninstall.lnk"
  RMDir "$SMPROGRAMS\Barracuda Control"
  DeleteRegKey HKCU "${UNINSTALLKEY}"
  RMDir "$INSTDIR"
SectionEnd
