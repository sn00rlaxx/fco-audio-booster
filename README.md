# FC Online Audio Booster

Công cụ nhỏ gọn cho Windows giúp giữ và làm tiếng game **FC Online (FIFA Online 4)** to và nổi bật hơn khi chơi.

## Tính năng
- **Khóa âm lượng game ở mức 100%:** Tự động theo dõi các tiến trình game (`fconline`, `fifa4zf`, `fifa4`, `fc_online`, có thể thêm tên tùy ý) và giữ mức âm lượng 100%, tránh bị Windows hoặc các ứng dụng gọi thoại tự động giảm nhỏ tiếng.
- **Chế độ Tập Trung (Focus Mode):** Giảm âm lượng các ứng dụng khác (trình duyệt, Discord, trình phát nhạc...) xuống mức tùy chọn để tiếng game nổi bật hơn.
- **Chỉnh Master Volume tự động:** Tùy chọn tự động đặt âm lượng tổng của Windows lên mức mong muốn khi game đang chạy.
- **Khuếch đại vượt 100% (+0 dB đến +15 dB):** Hỗ trợ ghi cấu hình Preamp nếu máy có cài sẵn [Equalizer APO](https://sourceforge.net/projects/equalizerapo/).

## Cách dùng
1. Tải file `FCOAudioBooster.exe` ở mục **Releases** (hoặc tự biên dịch từ mã nguồn bằng `build.bat`).
2. Chạy `FCOAudioBooster.exe` trước hoặc trong khi chơi game.
3. Nếu muốn tiếng to vượt ngưỡng 100% của Windows:
   - Cài đặt **Equalizer APO** rồi kéo thanh Preamp trong phần mềm (cần chạy bằng quyền Administrator để ghi file cấu hình), **hoặc**
   - Bấm nút **Mo Sound Settings** trong app để bật **Loudness Equalization** trong phần thuộc tính thiết bị phát âm thanh.

## Tự biên dịch từ mã nguồn (Windows)
Không cần cài thêm SDK hay thư viện ngoài — chỉ cần chạy file `build.bat` (sử dụng trình biên dịch `csc.exe` có sẵn trên Windows 10/11):

```bat
build.bat
```
