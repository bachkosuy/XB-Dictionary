[Setup]
AppId=bachkosuy.XBDictionary
AppName=XB Dictionary
AppVersion=1.0
AppPublisher=bachkosuy
AppPublisherURL=https://github.com/bachkosuy/XB-Dictionary
AppUpdatesURL=https://bachkosuy.github.io/XB-Dictionary/
DefaultDirName={localappdata}\Programs\XB Dictionary
DefaultGroupName=XB Dictionary
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
MinVersion=10.0
DisableProgramGroupPage=yes
DisableDirPage=yes
UsePreviousTasks=no
WizardStyle=modern
OutputBaseFilename=XB-Dictionary-Setup
OutputDir=dist
Compression=lzma2/max
SolidCompression=yes
UninstallDisplayIcon={app}\XB.exe
CloseApplications=no

[Tasks]
Name: "desktopicon"; Description: "Tạo biểu tượng trên màn hình Desktop"; Flags: unchecked

[Files]
Source: "payload\XB.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "payload\dictionary_en_vi.db"; DestDir: "{app}"; Flags: ignoreversion
Source: "payload\Huong-dan.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "payload\ATTRIBUTION.md"; DestDir: "{app}"; Flags: ignoreversion
Source: "payload\LICENSE"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\XB Dictionary"; Filename: "{app}\XB.exe"; WorkingDir: "{app}"
Name: "{group}\Hướng dẫn XB Dictionary"; Filename: "{app}\Huong-dan.txt"
Name: "{userdesktop}\XB Dictionary"; Filename: "{app}\XB.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\XB.exe"; WorkingDir: "{app}"; Description: "Mở XB Dictionary ngay"; Flags: nowait postinstall skipifsilent

[Messages]
SetupWindowTitle=Cài đặt %1
SelectTasksLabel2=Chọn tùy chọn bên dưới rồi nhấn Tiếp tục.
WizardSelectTasks=Tùy chọn cài đặt
WizardReady=Sẵn sàng cài đặt
ReadyLabel1=XB Dictionary sẽ được cài cho tài khoản Windows hiện tại.
ReadyLabel2a=Nhấn Cài đặt để bắt đầu. Nếu XB Dictionary đang chạy, hãy thoát ứng dụng ở khay hệ thống trước.
ReadyLabel2b=Nhấn Cài đặt để bắt đầu.
ButtonNext=Tiếp tục >
ButtonBack=< Quay lại
ButtonInstall=Cài đặt
ButtonCancel=Hủy
ButtonFinish=Hoàn tất
WizardInstalling=Đang cài đặt
FinishedHeadingLabel=Đã cài đặt XB Dictionary
FinishedLabel=Nhấn Hoàn tất. Ứng dụng chạy ở khay hệ thống, cạnh đồng hồ. Chọn một từ tiếng Anh rồi nhấn Ctrl + Shift + W để tra.
