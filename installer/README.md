# Đóng gói cho Windows

Dùng Inno Setup 6.7.3 và bản ZIP ở thư mục gốc. Trong PowerShell tại thư mục gốc, chạy các lệnh sau với thư mục payload mới.

    Expand-Archive .\XB-Dictionary.zip .\installer\payload
    & "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe" .\installer\XB.iss

Tệp kết quả nằm trong installer/dist. Khi phát hành bản mới, cập nhật AppVersion, giữ tên XB-Dictionary-Setup.exe và XB-Dictionary.zip để hai nút tải trên GitHub Pages luôn hoạt động. Chỉ phát hành bản mới nhất khi đã đính kèm đủ cả hai tệp.
