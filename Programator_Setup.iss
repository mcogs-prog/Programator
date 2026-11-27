; PROGRAMATOR 3.0.0 — Skrypt instalatora Inno Setup 6/7
#define MyAppName "PROGRAMATOR"
#define MyAppVersion "3.0.0"
#define MyAppPublisher "OGŚ"
#define MyAppExeName "Programator.exe"

[Setup]
AppId={{8F6E2A1B-9C4D-4E5F-A1B2-3C4D5E6F7A8B}
AppName={#MyAppName} {#MyAppVersion}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=Output
OutputBaseFilename=Programator-Setup-{#MyAppVersion}-x64
SetupIconFile=Assets\app.ico
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
ChangesAssociations=yes
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "polish"; MessagesFile: "compiler:Languages\Polish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName} {#MyAppVersion}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autoprograms}\{#MyAppName} — Poradnik"; Filename: "{app}\PROGRAMATOR_Poradnik.txt"
Name: "{autodesktop}\{#MyAppName} {#MyAppVersion}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Registry]
Root: HKA; Subkey: "Software\Classes\.pyc"; ValueType: string; ValueName: ""; ValueData: "ProgramatorFile"; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\.prog"; ValueType: string; ValueName: ""; ValueData: "ProgramatorFile"; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\ProgramatorFile"; ValueType: string; ValueName: ""; ValueData: "Projekt PROGRAMATOR 3.0.0"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Classes\ProgramatorFile\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\{#MyAppExeName},0"
Root: HKA; Subkey: "Software\Classes\ProgramatorFile\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
