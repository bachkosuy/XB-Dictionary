# XB Dictionary

Từ điển Anh–Việt cho Windows x64. Chọn chữ rồi nhấn **Ctrl + Shift + W** để xem nghĩa, IPA, ví dụ và lưu từng nghĩa trên máy.

## Sử dụng

**[Trang tải và hướng dẫn cài đặt](https://bachkosuy.github.io/XB-Dictionary/)** · [Tải bộ cài Windows](https://github.com/bachkosuy/XB-Dictionary/releases/latest/download/XB-Dictionary-Setup.exe)

Mở bộ cài, chọn Cài đặt rồi Hoàn tất. Nếu muốn dùng bản di động, làm theo hướng dẫn dưới đây.

Tải [XB-Dictionary.zip](XB-Dictionary.zip) bằng nút Download raw file, giải nén vào thư mục có quyền ghi và mở XB.exe.

## Biên dịch

[Xem cách đóng gói bộ cài](installer/README.md).

Chạy build.ps1 trong PowerShell trên Windows có .NET Framework 4.x. Lấy dictionary_en_vi.db từ gói ZIP đặt cạnh XB.exe. LICENSE và ATTRIBUTION.md mô tả giấy phép và nguồn dữ liệu từ điển.

## Hướng dẫn và quyền riêng tư

- XB Dictionary  •  Windows x64
- Mở XB.exe cùng thư mục với dictionary_en_vi.db. Không cần cài đặt.
- Ứng dụng chạy ẩn. Chọn từ và bấm Ctrl + Shift + W để tra. Nếu không lấy được chữ, nhập từ và nhấn Enter.
- Esc hoặc X để ẩn. Nhấp đúp biểu tượng chữ i trong khay hệ thống để mở, nhấp phải để thoát.
- Ứng dụng đọc vùng chọn qua Windows UI Automation khi yêu cầu tra, sau đó thử Ctrl+C nếu cần. Thao tác dự phòng có thể thay đổi clipboard, nhất là ảnh, tệp và định dạng. Không dùng với dữ liệu nhạy cảm.
- Nghĩa, IPA và ví dụ tiếng Anh nằm trên máy. Dữ liệu có thể thiếu nhãn vùng, có nghĩa trùng và ví dụ tự động có thể sai. Thử dạng nguyên thể nếu không có kết quả. Giọng Mỹ dùng Windows Speech.
- Bản dịch tiếng Việt tự hiện dưới từng ví dụ tiếng Anh. Lần đầu, ứng dụng gửi câu ví dụ từ từ điển đến MyMemory để dịch máy. Bản dịch có thể sai hoặc bị giới hạn lượt. Khi gặp lỗi, nhấn dòng báo lỗi để thử lại. US dùng giọng Mỹ của Windows. UK gửi từ cần đọc tới Youdao để tải âm thanh Anh–Anh. Bản dịch và âm thanh UK được lưu trong Cache để dùng lại. Đồng nghĩa mở trang web.
- Bấm + Lưu từ cạnh từng nghĩa. Mở Từ đã lưu để xem danh sách mới nhất trước, tìm theo từ hoặc nghĩa và nhấp đúp để tra lại. Dữ liệu nằm trong Tu-da-luu.txt cạnh XB.exe. Giữ lại tệp này khi cập nhật ứng dụng.
- Dữ liệu gốc và truy vấn SQL điều chỉnh từ schema.sql của skypediacode, CC BY-SA 4.0. Xem LICENSE và ATTRIBUTION.md. Bản điều chỉnh truy vấn và dữ liệu hiển thị cùng giấy phép.
- https://github.com/skypediacode/english-vietnamese-dictionary/tree/68a5594836e6df8a3fab6eae5efda870ec8044f1
- XB.cs là mã ứng dụng. build.ps1 dùng trình biên dịch .NET Framework của Windows.

