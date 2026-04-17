namespace ChecklistApi.Definitions;

/// <summary>
/// Cấu trúc checklist cố định trong code (giống bảng Word): key, nhóm, tiêu chí, tiêu chuẩn, type pass_fail.
/// </summary>
public static class ChecklistCatalog
{
    public static readonly IReadOnlyList<ChecklistDefinition> All =
    [
        new(
            Key: "cong-khu-a",
            Title: "Checklist ra vào cổng Khu A",
            Groups:
            [
                new("Hệ thống kiểm soát ra vào cổng",
                [
                    new(
                        Key: "khu-a-may-server",
                        Label: "Máy Server",
                        Standard:
                        "CPU, LCD, Windows Server hoạt động bình thường (xoá rác vào ngày 01 và 15 hàng tháng).",
                        Type: "pass_fail",
                        Subchecks:
                        [
                            new("disk-c", "C: Windows — trống ≥ 60%"),
                            new("disk-f", "F: Hình xe — trống ≥ 40%"),
                            new("disk-g", "G: Hình SV — trống ≥ 70%"),
                        ]),
                    new(
                        Key: "khu-a-may-ks-xe-loi-ra",
                        Label: "Máy kiểm soát xe lối ra",
                        Standard: "CPU, LCD, phần mềm kiểm soát xe hoạt động bình thường.",
                        Type: "pass_fail",
                        Subchecks: [new("disk-c", "C: Windows — trống ≥ 60%")]),
                    new(
                        Key: "khu-a-may-ks-xe-loi-vao",
                        Label: "Máy kiểm soát xe lối vào",
                        Standard: "CPU, LCD, phần mềm kiểm soát xe hoạt động bình thường.",
                        Type: "pass_fail",
                        Subchecks: [new("disk-c", "C: Windows — trống ≥ 60%")]),
                    new(
                        Key: "khu-a-may-ks-bo-hanh-loi-ra",
                        Label: "Máy kiểm soát bộ hành lối ra",
                        Standard:
                        "CPU, LCD, phần mềm kiểm soát bộ hành, kết nối mạng hoạt động bình thường.",
                        Type: "pass_fail",
                        Subchecks: [new("disk-c", "C: Windows — trống ≥ 60%")]),
                    new(
                        Key: "khu-a-may-ks-bo-hanh-loi-vao",
                        Label: "Máy kiểm soát bộ hành lối vào",
                        Standard:
                        "CPU, LCD, phần mềm kiểm soát bộ hành, kết nối mạng hoạt động bình thường.",
                        Type: "pass_fail",
                        Subchecks: [new("disk-c", "C: Windows — trống ≥ 60%")]),
                    new(
                        Key: "khu-a-rfid-xe-may",
                        Label: "Đầu quét thẻ RFID (Xe máy)",
                        Standard: "8 đầu quét thẻ có báo đèn và quét thẻ bình thường.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-a-gp90-bo-hanh",
                        Label: "Đầu quét thẻ GP90 (Bộ hành)",
                        Standard: "3 đầu quét thẻ có báo đèn và quét thẻ bình thường.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-a-camera-cong",
                        Label: "Hệ thống camera kiểm soát cổng ra vào",
                        Standard: "10 camera không bị mất kết nối.",
                        Type: "pass_fail"),
                ]),
                new("Thiết bị & hạ tầng cổng",
                [
                    new(
                        Key: "khu-a-barie",
                        Label: "Hệ thống Barie kiểm soát cổng ra vào",
                        Standard: "4 Barie hoạt động bình thường + Remote hoạt động bình thường.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-a-rada",
                        Label: "Rada cảm biến",
                        Standard: "4 cảm biến hoạt động bình thường.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-a-ups-apc",
                        Label: "Hệ thống lưu điện APC-1",
                        Standard: "Hoạt động bình thường, không báo lỗi.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-a-ip-phone",
                        Label: "Điện thoại IP phone",
                        Standard: "01 điện thoại IP có nhận số nội bộ trên màn hình.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-a-mang-internet",
                        Label: "Mạng Internet",
                        Standard: "Kết nối bình thường.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-a-camera-vong-ngoai",
                        Label: "Camera vòng ngoài",
                        Standard: "59 camera.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-a-camera-do-thi",
                        Label: "Camera đô thị",
                        Standard: "11 camera.",
                        Type: "pass_fail"),
                ]),
                new("PHÒNG SERVER A7",
                [
                    new(
                        Key: "khu-a-phong-a7-dau-ghi",
                        Label: "Đầu ghi",
                        Standard: "02 đầu ghi hoạt động bình thường.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-a-phong-a7-may-lanh",
                        Label: "Máy lạnh",
                        Standard: "02 máy lạnh hoạt động bình thường.",
                        Type: "pass_fail"),
                ]),
            ]),
        new(
            Key: "cong-khu-b",
            Title: "Checklist ra vào cổng Khu B",
            Groups:
            [
                new("Hệ thống kiểm soát ra vào cổng",
                [
                    new(
                        Key: "khu-b-may-server",
                        Label: "Máy Server",
                        Standard: "CPU, LCD, Windows Server hoạt động bình thường (xoá rác vào ngày 01 và 15 hàng tháng).",
                        Type: "pass_fail",
                        Subchecks:
                        [
                            new("disk-c", "C: Windows — trống ≥ 60%"),
                            new("disk-f", "F: Hình xe — trống ≥ 40%"),
                            new("disk-g", "G: Hình SV — trống ≥ 70%"),
                        ]),
                    new(
                        Key: "khu-b-may-ks-xe-loi-ra",
                        Label: "Máy kiểm soát xe lối ra",
                        Standard: "CPU, LCD, phần mềm kiểm soát xe hoạt động bình thường.",
                        Type: "pass_fail",
                        Subchecks: [new("disk-c", "C: Windows — trống ≥ 60%")]),
                    new(
                        Key: "khu-b-may-ks-xe-loi-vao",
                        Label: "Máy kiểm soát xe lối vào",
                        Standard: "CPU, LCD, phần mềm kiểm soát xe hoạt động bình thường.",
                        Type: "pass_fail",
                        Subchecks: [new("disk-c", "C: Windows — trống ≥ 60%")]),
                    new(
                        Key: "khu-b-faceid-cong-1",
                        Label: "Máy kiểm soát bộ hành bằng FaceID cổng 1 (8 cái)",
                        Standard: "Phần mềm kiểm soát bộ hành, kết nối mạng, barrie hoạt động bình thường.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-b-faceid-cong-2",
                        Label: "Máy kiểm soát bộ hành bằng FaceID cổng 2 (8 cái)",
                        Standard: "Phần mềm kiểm soát bộ hành, kết nối mạng, barrie hoạt động bình thường.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-b-lan-phu-loi-ra",
                        Label: "Máy kiểm soát xe làn phụ lối ra",
                        Standard: "CPU, LCD, phần mềm kiểm soát xe hoạt động bình thường.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-b-lan-phu-loi-vao",
                        Label: "Máy kiểm soát xe làn phụ lối vào",
                        Standard: "CPU, LCD, phần mềm kiểm soát xe hoạt động bình thường.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-b-xe-ra-vao-cong-2",
                        Label: "Máy kiểm soát xe ra vào cổng số 2",
                        Standard: "CPU, LCD, phần mềm kiểm soát xe hoạt động bình thường.",
                        Type: "pass_fail",
                        Subchecks: [new("disk-c", "C: Windows — trống ≥ 60%")]),
                    new(
                        Key: "khu-b-rfid-xe-may",
                        Label: "Đầu quét thẻ RFID (Xe máy)",
                        Standard: "8 đầu quét thẻ có báo đèn và quét thẻ bình thường.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-b-camera-cong",
                        Label: "Hệ thống camera kiểm soát cổng ra vào",
                        Standard: "20 camera không bị mất kết nối.",
                        Type: "pass_fail"),
                ]),
                new("Thiết bị & hạ tầng cổng",
                [
                    new(
                        Key: "khu-b-barie",
                        Label: "Hệ thống Barie kiểm soát cổng ra vào",
                        Standard: "4 Barie hoạt động bình thường + Remote hoạt động bình thường.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-b-rada",
                        Label: "Rada cảm biến",
                        Standard: "4 cảm biến hoạt động bình thường.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-b-ups-apc",
                        Label: "Hệ thống lưu điện APC-1",
                        Standard: "Hoạt động bình thường, không báo lỗi.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-b-ip-phone",
                        Label: "Điện thoại IP phone",
                        Standard: "4 điện thoại IP có nhận số nội bộ trên màn hình.",
                        Type: "pass_fail"),
                    new(
                        Key: "khu-b-mang-internet",
                        Label: "Mạng Internet",
                        Standard: "Kết nối bình thường.",
                        Type: "pass_fail"),
                ]),
            ]),
        new(
            Key: "phong-server",
            Title: "Daily checklist phòng server",
            Groups:
            [
                new("1. Thiết bị vật lý",
                [
                    new("ps-1-1", "1.1. Dell EMC R650 -1", "LCD không báo lỗi, đèn tín hiệu màu xanh lá hoặc xanh dương", "pass_fail"),
                    new("ps-1-2", "1.2. Dell EMC R650 -2", "LCD không báo lỗi, đèn tín hiệu màu xanh lá hoặc xanh dương", "pass_fail"),
                    new("ps-1-3", "1.3. Dell EMC PV ME5024", "LCD không báo lỗi, đèn tín hiệu màu xanh lá hoặc xanh dương", "pass_fail"),
                    new("ps-1-4", "1.4. Dell EMC R750", "LCD không báo lỗi, đèn tín hiệu màu xanh lá hoặc xanh dương", "pass_fail"),
                    new("ps-1-5", "1.5. Máy chủ iVSS", "LCD không báo lỗi, đèn tín hiệu màu xanh lá hoặc xanh dương", "pass_fail"),
                    new("ps-1-6", "1.6. Thiết bị lưu trữ VMS", "LCD không báo lỗi, đèn tín hiệu màu xanh lá hoặc xanh dương", "pass_fail"),
                ]),
                new("2. Thiết bị Switch",
                [
                    new("ps-2-1", "2.1. Switch Cisco SG300-20", "Các đèn tín hiệu ổn, không có Port bị Down, LCD màu xanh lá", "pass_fail"),
                    new("ps-2-2", "2.2. Dell EMC S3148 -1", "Các đèn tín hiệu ổn, không có Port bị Down, LCD màu xanh lá", "pass_fail"),
                    new("ps-2-3", "2.3. Dell EMC S3148 -2", "Các đèn tín hiệu ổn, không có Port bị Down, LCD màu xanh lá", "pass_fail"),
                    new("ps-2-4", "2.4. Dell EMC S4128F-ON -1", "Các đèn tín hiệu ổn, không có Port bị Down, LCD màu xanh lá", "pass_fail"),
                    new("ps-2-5", "2.5. Dell EMC S4128F-ON -2", "Các đèn tín hiệu ổn, không có Port bị Down, LCD màu xanh lá", "pass_fail"),
                ]),
                new("3. Thiết bị Firewall",
                [
                    new("ps-3-1", "3.1. Fortigate 200F -1", "Các đèn tín hiệu ổn, không có Port bị Down, LCD màu xanh lá", "pass_fail"),
                    new("ps-3-2", "3.2. Fortigate 200F -2", "Các đèn tín hiệu ổn, không có Port bị Down, LCD màu xanh lá", "pass_fail"),
                ]),
                new("4. Thiết bị Access Point",
                [
                    new("ps-4-1", "4.1. Access Point Khu A", "5 AP không bị mất kết nối", "pass_fail"),
                ]),
                new("5. Thiết bị khác",
                [
                    new("ps-5-1", "5.1. NAS DS1522+", "Đèn vàng", "pass_fail"),
                    new("ps-5-2", "5.2. Hệ thống lưu điện Santak -1", "LCD báo trạng thái ổn, không báo lỗi", "pass_fail"),
                    new("ps-5-3", "5.3. Hệ thống lưu điện Santak -2", "LCD báo trạng thái ổn, không báo lỗi", "pass_fail"),
                ]),
                new("6. Hệ thống phần mềm website",
                [
                    new("ps-6-1", "6.1. Sinh viên nội trú", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-2", "6.2. Quản lý sinh viên", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-3", "6.3. Trang chủ trung tâm", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-4", "6.4. Thư viện ảnh", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-5", "6.5. Không gian văn hóa HCM", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-6", "6.6. Thanh tra pháp chế", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-7", "6.7. Xác thực thông tin", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-8", "6.8. Quản lý tài khoản", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-9", "6.9. Quản lý cây xanh", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-10", "6.10. Hướng dẫn thông tin", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-11", "6.11. Tham quan KTX Online", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-12", "6.12. Quản lý tài sản", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-13", "6.13. Quản lý nhân sự", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-14", "6.14. Quản lý FaceID", "Hiển thị được nội dung trên website", "pass_fail"),
                    new("ps-6-15", "6.15. Báo cáo thông minh", "Hiển thị được nội dung trên website", "pass_fail"),
                ]),
                new("7. Hệ thống giám sát thiết bị",
                [
                    new("ps-7-1", "7. Hệ thống giám sát thiết bị", "Không có thiết bị báo màu đỏ", "pass_fail"),
                ]),
                new("8. Kiểm tra tốc độ đường truyền mạng",
                [
                    new("ps-8-1", "8. Kiểm tra tốc độ đường truyền mạng", "Đảm bảo tốc độ đường truyền 300Mbps", "pass_fail"),
                ]),
                new("9. Nhiệt độ, độ ẩm phòng máy chủ",
                [
                    new("ps-9-1", "9. Nhiệt độ, độ ẩm phòng máy chủ", "Nhiệt độ từ 16-21°C; Độ ẩm < 55%", "pass_fail"),
                ]),
                new("10. Hệ thống PCCC",
                [
                    new("ps-10-1", "10. Hệ thống PCCC", "Đèn báo màu vàng", "pass_fail"),
                ]),
                new("11. Thiết bị kiểm soát ra vào",
                [
                    new("ps-11-1", "11. Thiết bị kiểm soát ra vào", "Phản hồi tốt khi quét", "pass_fail"),
                ]),
                new("12. Hệ thống camera kiểm soát cổng ra vào",
                [
                    new("ps-12-1", "12. Hệ thống camera kiểm soát cổng ra vào", "28 camera không bị mất kết nối", "pass_fail"),
                ]),
                new("13. Controller Wifi",
                [
                    new("ps-13-1", "13. Controller Wifi (Aruba)", "Aruba", "pass_fail"),
                    new("ps-13-2", "13. Controller Wifi (Unifi)", "Unifi", "pass_fail"),
                ]),
                new("14. Backup dữ liệu",
                [
                    new("ps-14-1", "14.1. Server đến Onedrive", "Backup dữ liệu", "pass_fail"),
                    new("ps-14-2", "14.2. Server đến NAS", "Backup dữ liệu", "pass_fail"),
                    new("ps-14-3", "14.3. NAS đến HDD Local", "Backup dữ liệu", "pass_fail"),
                ]),
            ]),
    ];

    public static ChecklistDefinition? Find(string key) =>
        All.FirstOrDefault(c => string.Equals(c.Key, key, StringComparison.OrdinalIgnoreCase));

    public static IReadOnlyDictionary<string, ChecklistItemRef> FlattenItems(string checklistKey)
    {
        var def = Find(checklistKey) ?? throw new ArgumentException("Unknown checklist", nameof(checklistKey));
        var map = new Dictionary<string, ChecklistItemRef>(StringComparer.OrdinalIgnoreCase);
        foreach (var g in def.Groups)
        {
            foreach (var it in g.Items)
            {
                if (!map.TryAdd(it.Key, new ChecklistItemRef(def.Key, g.Title, it)))
                    throw new InvalidOperationException($"Duplicate item key: {it.Key}");
            }
        }

        return map;
    }
}

public sealed record ChecklistDefinition(string Key, string Title, IReadOnlyList<ChecklistGroupDefinition> Groups);

public sealed record ChecklistGroupDefinition(string Title, IReadOnlyList<ChecklistItemDefinition> Items);

public sealed record ChecklistSubcheckDefinition(string Key, string Label);

public sealed record ChecklistItemDefinition(
    string Key,
    string Label,
    string Standard,
    string Type,
    IReadOnlyList<ChecklistSubcheckDefinition>? Subchecks = null);

public sealed record ChecklistItemRef(string ChecklistKey, string GroupTitle, ChecklistItemDefinition Item);
