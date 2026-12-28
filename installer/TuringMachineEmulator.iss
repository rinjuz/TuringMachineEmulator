#define AppVersion "1.0.0"
#define Project ".."
#define AppExe "TuringMachineEmulator.exe"

[Setup]
AppId=rinjuz.TuringMachineEmulator.x64
AppName=Turing Machine Emulator
AppVersion={#AppVersion}
AppPublisher=rinjuz
AppPublisherURL=https://github.com/rinjuz/TuringMachineEmulator
DefaultDirName={localappdata}\Programs\TuringMachineEmulator
DefaultGroupName=TuringMachineEmulator
UsePreviousGroup=no
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.17763
SetupIconFile={#Project}\Assets\AppIcon.ico
UninstallDisplayIcon={app}\{#AppExe}
OutputDir=dist
OutputBaseFilename=TuringMachineEmulator-{#AppVersion}-win-x64-Setup
Compression=lzma2
SolidCompression=yes
ShowLanguageDialog=yes
LanguageDetectionMethod=uilanguage

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "german"; MessagesFile: "compiler:Languages\German.isl"
Name: "french"; MessagesFile: "compiler:Languages\French.isl"
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"

[Files]
Source: "{#Project}\Publish\{#AppExe}"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Project}\Publish\*"; Excludes: "{#AppExe},*.pdb"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "{#Project}\LICENSE"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\Turing Machine Emulator"; Filename: "{app}\{#AppExe}"

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,Turing Machine Emulator}"; Flags: nowait postinstall skipifsilent
