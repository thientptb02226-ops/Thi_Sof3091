# SauceDemo · Đề 10

[![Automated Tests CI](https://github.com/thientptb02226-ops/Thi_Sof3091/actions/workflows/tests.yml/badge.svg?branch=main)](https://github.com/thientptb02226-ops/Thi_Sof3091/actions/workflows/tests.yml)

Bộ kiểm thử dùng .NET 8, NUnit và Selenium WebDriver để đo thời gian đăng nhập, sắp xếp, giỏ hàng và checkout trên [SauceDemo](https://www.saucedemo.com/). Đề tài tập trung vào `performance_glitch_user` và chờ tường minh.

[Repo Public của nhóm](https://github.com/thientptb02226-ops/Thi_Sof3091)

| Thành viên | Nhánh | Phụ trách |
| --- | --- | --- |
| CHO HOÀNG HIẾU TRUNG | `feat/01-pom` | Page Object Model và locator |
| NGUYỄN CHÂU VĂN PHÁT | `feat/02-performance` | Luồng kiểm thử và đo thời gian |
| TRẦN PHÚC THIÊN | `test/03-data-report` | Kịch bản JSON, kết quả và CI |
| TRẦN PHẠM HOÀNG MINH | `docs/04-audit-readme` | Báo cáo AI, ảnh minh chứng và hướng dẫn |

## Chạy kiểm thử

Cài .NET SDK 8 hoặc SDK mới hơn kèm .NET 8 Runtime, cài Google Chrome, rồi mở PowerShell tại thư mục chứa `SauceDemo.Exam.De10.csproj`. Máy chạy cần truy cập được SauceDemo và tải được ChromeDriver khi Selenium Manager chưa có driver tương thích.

```powershell
$env:HEADLESS = 'true'
dotnet build --configuration Release
dotnet test --configuration Release --no-build --logger "console;verbosity=normal" --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

Trên Bash, dùng `export HEADLESS=true` và hai lệnh `dotnet` tương tự. Muốn mở cửa sổ Chrome trên PowerShell, đặt `$env:HEADLESS = 'false'`.

`appsettings.json` cấu hình `BaseUrl`, `Browser`, `Headless`, `TimeoutSeconds` và `WindowSize`. Giá trị `HEADLESS` từ môi trường ghi đè `Headless`. File JSON được copy khi build. Khi sửa cấu hình hoặc dữ liệu, chạy lại build hoặc bỏ `--no-build`.

## Cách kiểm tra 8 câu

| Câu | Cách kiểm tra |
| --- | --- |
| 1 | Mở [Pages](Pages), xem `BasePage.cs` dùng `WebDriverWait` và các Page giữ locator `private`. Tìm `By.` trong [Tests](Tests) để xác nhận test gọi phương thức Page Object. |
| 2 | Dùng vòng lặp bên dưới để chạy ba lượt. Mở các file TRX và tìm `[COMPARE]` để xem thời gian checkout của hai tài khoản. Tìm `Thread.Sleep` trong các file C# để kiểm tra không còn chờ cố định. |
| 3 | Đối chiếu [cấu hình](appsettings.json), [mã đọc cấu hình](Config/TestSettings.cs), [tám dòng JSON](TestData/performance_users.json) và [TestCaseSource](Tests/PerformanceDataTests.cs). Chạy `dotnet test --list-tests` để thấy tám kịch bản và hai ca riêng. |
| 4 | Xem log `[START]` và `[END]` của hai fixture bắt đầu xen kẽ. Mở `TestResults/test-results.trx`, kiểm tra ảnh FAIL bên dưới hoặc chạy phép thử có chủ đích. |
| 5 | Đọc [AI_Audit_Report.md](AI_Audit_Report.md), xem prompt, bảng GIỮ / BỎ / SỬA, ảnh đối chiếu bản nháp với trang thật và [ca NUnit đã sửa](Tests/AI_Generated_Draft.cs). |
| 6 | Chạy `git branch --list` và `git log --oneline --graph --all`. Trên [Pull Requests](https://github.com/thientptb02226-ops/Thi_Sof3091/pulls?q=is%3Apr+is%3Amerged), kiểm tra ít nhất hai PR đã merge vào `main`. |
| 7 | Mở [GitHub Actions](https://github.com/thientptb02226-ops/Thi_Sof3091/actions/workflows/tests.yml), xem lượt mới nhất của `main`, xác nhận trạng thái xanh và tải artifact `sauce-demo-test-results` chứa `test-results.trx`. |
| 8 | Mở README trên repo Public, kiểm tra badge, danh sách bốn thành viên, hai ảnh bên dưới và mở link repo trong cửa sổ ẩn danh trước khi nộp. |

### Chạy lại ba lượt liên tiếp

```powershell
$env:HEADLESS = 'true'
dotnet build --configuration Release
if ($LASTEXITCODE -ne 0) { throw 'Build thất bại.' }

1..3 | ForEach-Object {
    dotnet test --configuration Release --no-build --logger "trx;LogFileName=run-$_.trx" --results-directory ./TestResults
    if ($LASTEXITCODE -ne 0) { throw "Lượt $_ thất bại." }
}
```

Thời gian ghi bằng `Stopwatch` từ lúc bắt đầu điền thông tin đăng nhập đến khi đạt điểm xác nhận của luồng. Chrome và trang đăng nhập được mở trước khi đo. Hai lượt đo checkout trong ca so sánh chạy với hai phiên Chrome mới. Test kiểm tra ngưỡng riêng cho từng tài khoản trong JSON và ghi chênh lệch quan sát được.

![Kết quả ba lượt Chrome Headless lấy từ báo cáo TRX](screenshots/three-headless-runs.png)

### Kiểm tra tự chụp ảnh FAIL

Tạm đặt `MaxAllowedSeconds` của `Standard_Login` thành `0.001` trong JSON rồi chạy lệnh dưới đây. Test đăng nhập sẽ thất bại ở assertion thời gian. Kiểm tra ảnh `screenshots/Standard_Login_*.png` và attachment trong `TestResults/failure-demo.trx`. Sau đó khôi phục ngưỡng `10` và chạy lại lệnh kiểm thử chuẩn.

```powershell
$env:HEADLESS = 'true'
dotnet test --configuration Release --filter "Name=Standard_Login" --logger "trx;LogFileName=failure-demo.trx" --results-directory ./TestResults
```

Ảnh sau được chụp tự động trong lần tái hiện lỗi bản nháp AI, dùng tài khoản `slow_user`.

![SauceDemo hiển thị lỗi đăng nhập trong phép thử đối chiếu AI](screenshots/ai-draft-failure.png)

### Minh chứng GitHub

- [PR từ nhánh kiểm thử hướng dữ liệu và CI](https://github.com/thientptb02226-ops/Thi_Sof3091/pull/1).
- [Các PR đã merge vào main](https://github.com/thientptb02226-ops/Thi_Sof3091/pulls?q=is%3Apr+is%3Amerged+base%3Amain).
- [Lịch sử CI của main](https://github.com/thientptb02226-ops/Thi_Sof3091/actions/workflows/tests.yml?query=branch%3Amain).
