# Báo cáo thẩm định AI · Đề 10

- **Phụ trách theo phân công nhóm** Trần Phạm Hoàng Minh
- **Trang đối chiếu** [SauceDemo](https://www.saucedemo.com/)
- **Môi trường đối chiếu** Chrome Headless, NUnit và Selenium WebDriver

## Prompt dùng để sinh kịch bản

```text
Bạn là trợ lý QA. Đề xuất các kịch bản NUnit/Selenium cho SauceDemo, tập trung vào standard_user và performance_glitch_user. Bao phủ Login, sắp xếp giá tăng dần, thêm Sauce Labs Backpack vào giỏ và checkout hoàn tất. Với mỗi ca, nêu tài khoản, thao tác, kết quả quan sát được và ngưỡng thời gian gợi ý. Đề xuất thêm vài ca biên hoặc ca so sánh để tôi thẩm định. Dùng Page Object Model và WebDriverWait, không đoán selector hoặc tài khoản chưa xác minh. Phân biệt thời gian chờ phần tử với ngân sách toàn luồng.
```

## Chọn lọc đề xuất của AI

| Đề xuất | Quyết định | Lý do |
| --- | --- | --- |
| Đăng nhập bằng từng tài khoản và đợi tiêu đề `Products` | GIỮ | Tiêu đề xuất hiện thực tế sau khi đăng nhập thành công. Có hai dòng Login trong JSON. |
| Sắp xếp giá tăng dần và kiểm tra mục đầu có vẻ rẻ | SỬA | So sánh toàn bộ danh sách giá sau thao tác với danh sách ban đầu đã sắp xếp theo số để phát hiện phần tử sai thứ tự hoặc bị mất. |
| Thêm Backpack và xác nhận bộ đếm giỏ bằng 1 | SỬA | Kiểm tra thêm tiêu đề giỏ và tên sản phẩm trong giỏ. Số lượng đúng vẫn có thể đi kèm sai sản phẩm. |
| Checkout qua form và chỉ kiểm tra đang ở trang Overview | SỬA | Kiểm tra tên sản phẩm ở Overview, bấm Finish và xác nhận `Thank you for your order!`. |
| So sánh hai tài khoản với điều kiện cứng rằng tài khoản chậm luôn chậm hơn mỗi lần | SỬA | Đo hai lần trong hai phiên Chrome mới và ghi chênh lệch. Dùng ngưỡng riêng trong JSON vì thời gian có thể biến động theo trình duyệt và mạng. |
| Đăng nhập bằng `slow_user` để gây trễ | BỎ | Ca đối chiếu trên SauceDemo trả lỗi thông tin đăng nhập. |
| Xác nhận tài khoản chuẩn luôn đăng nhập trong dưới 100 ms | BỎ | Thời gian còn chịu ảnh hưởng của mạng và trình duyệt. Bản chạy lưu lại thời gian thực và dùng ngân sách giây theo kịch bản. |

Ngân sách trong JSON là ngưỡng kiểm thử do nhóm chọn cho bài thực hành. Nó khác với `TimeoutSeconds`, là thời gian tối đa cho từng điều kiện chờ tường minh.

## Thẩm định bản nháp có sẵn

Bản gốc nằm trong commit nhập mã khởi đầu. Có thể đọc bằng lệnh sau.

```powershell
git show "$(git rev-list --max-parents=0 HEAD):Tests/AI_Generated_Draft.cs"
```

| Vấn đề trong bản nháp | Đối chiếu thực tế / phân tích | Bản sửa |
| --- | --- | --- |
| Dùng tài khoản `slow_user` | Chrome Headless hiển thị `Username and password do not match any user in this service` và URL vẫn là trang đăng nhập. | Lấy `performance_glitch_user` và mật khẩu tài khoản demo từ JSON. |
| Chờ cố định 10 giây sau khi submit | Chờ theo đồng hồ không xác nhận được tải thành công. Trong phép thử với `slow_user`, trạng thái nhận được là lỗi đăng nhập. | Chờ tiêu đề nhìn thấy được và có nội dung đúng `Products` qua `WebDriverWait`. |
| Gán `ImplicitWait` 15 giây sau thao tác | Giá trị này chỉ áp dụng khi tìm phần tử, còn bước kế tiếp của bản nháp đọc `driver.Url`. Nó cũng thay đổi thiết lập của toàn phiên đang dùng. | Dùng chờ tường minh trong Page Object với `TimeoutSeconds` từ cấu hình. |
| Chỉ kiểm tra URL chứa `inventory` | Probe giữ nguyên điều kiện này và đã tái hiện lỗi. URL cũng không chứng minh tiêu đề đã hiển thị. | Assertion kiểm tra chính nội dung `Products`, sau đó xác minh ngân sách thời gian. |
| Phương thức nháp thiếu `[Test]` và tự giả định đã mở trang | NUnit không tự phát hiện phương thức nháp. | Đưa ca đã sửa vào fixture NUnit, mở `BaseUrl` và lấy kịch bản đăng nhập chậm từ JSON. |

Thử nghiệm tạm `AuditDraftSlowUser` chạy trên trang thật ngày 15/12/2026. Test xác nhận thông báo lỗi rồi cố ý giữ assertion URL của bản nháp để kiểm chứng teardown. NUnit ghi một lỗi có chủ đích và tạo ảnh đính kèm trong `TestResults/ai-audit-probe.trx`. Probe đã được gỡ khỏi bộ test nộp bài.

[Ảnh Chrome chụp tự động tại lỗi](screenshots/ai-draft-failure.png) · [Ca NUnit đã sửa](Tests/AI_Generated_Draft.cs) · [Dữ liệu kịch bản](TestData/performance_users.json)
