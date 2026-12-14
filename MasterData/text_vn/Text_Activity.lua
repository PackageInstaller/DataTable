__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_Activity = readonly({
  Activity_100432_ActivityName = {
    Text = "Yêu Trùng Thôi Miên"
  },
  Activity_100432_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Yêu Trùng Thôi Miên\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Clementine để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_100433_ActivityName = {
    Text = "Giám Mục Nhân Ái"
  },
  Activity_100433_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Giám Mục Nhân Ái\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Salvador để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_116469_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_116470_ActivityName = {
    Text = "Đêm cực của ngày dài"
  },
  Activity_116470_ActivityPlot = {
    Text = "Họ đã đi ngang qua số phận của nhau, chiếc đồng hồ tái khởi động đã quá muộn, chỉ còn lại trái tim hối hận, thề rằng sẽ chiếu sáng mọi thứ ô uế trong bóng tối."
  },
  Activity_116470_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện tại chỉ có thể tham gia \"Lễ ban phước\""
  },
  Activity_116470_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1, Trong thời gian sự kiện, người giữ bí mật có thể thông qua lối chơi giới hạn thời gian \"Máu khổ hòa hợp\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ sự kiện \"triều kiến dâng lễ\", \"Thú tội cống lễ\", \"Trung thành dâng lễ\", \"triều kiến dâng lễ\", \"Thú tội cống lễ\", \"Trung thành dâng lễ\" có thể dùng để mua hàng trong \"Lễ ban phước\", bao gồm vòng mệnh SR Giới hạn sự kiện \"Con Thánh tôn vinh\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v.v.\n2, Trong thời gian sự kiện, \"Thế giới Mộng Ảo: Sau đường chân trời·dưới\" mở khóa miễn phí có hạn giờ, hoàn thành thành tựu sự kiện còn có thể nhận được avatar Giới hạn sự kiện \"Tên của chìa khóa bạc: Pollux\"!\n\n<Title:Thời gian sự kiện>\n1, 9:00 ngày 20 tháng 10 - 9:00 ngày 3 tháng 11 (GMT+8), có thể tham gia tất cả Hoạt động gameplay.\n2, 9:00 ngày 3 tháng 11 - 9:00 ngày 10 tháng 11 (GMT+8), chỉ có thể tham gia \"Lễ ban phước\" và phần thưởng thành tựu.\n\n<Title:Máu khổ hòa hợp>\n1, \"Máu khổ hòa hợp\" bao gồm 7 Màn chơi, mỗi 1 ngày tự động mở 1 Màn chơi.\n2, Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền tệ sự kiện.\n3, Sau khi Màn chơi Hoàn thành, mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn qua màn dễ dàng hơn.\n\n<Title: Vòng xoáy ký ức>\n·Sau khi sự kiện Bắt đầu, mỗi giờ tự động nhận được 60 \"triều kiến dâng lễ\", tích trữ tối đa 25 giờ.\n\n<Title: Lễ ban phước>\n1, \"Lễ ban phước\" có tổng cộng ba cửa hàng, thời gian mở như sau:\n·\"Rửa sạch thân thể\": Mở lúc 9 giờ ngày 20 tháng 10.\n·\"Thú tội linh hồn\": Mở lúc 9 giờ ngày 21 tháng 10.\n·\"Tách ra tội lỗi\": Mở lúc 9 giờ ngày 22 tháng 10.\n2, Mỗi lần trao đổi sẽ tiêu hao 750 \"triều kiến dâng lễ\"/\"Thú tội cống lễ\"/\"Trung thành dâng lễ\", nhận ngẫu nhiên năm phần thưởng vật phẩm trong phòng tranh.\n3, Phần thưởng vật phẩm của mỗi phòng tranh chia làm 2 loại là \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\", khi đặt lại có thể khiến số lượng còn lại của phần thưởng vật phẩm đặc biệt được đặt lại về giới hạn tối đa, quy tắc cụ thể là:\n(1) 2 lần đặt lại đầu: Khi \"Đặc biệt vật phẩm\" không còn số lượng, người giữ bí mật có thể chọn đặt lại, sau khi đặt lại sẽ đặt lại số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về giới hạn tối đa; cũng có thể chọn tiếp tục trao đổi, khi \"Vật phẩm bình thường\" cũng không còn số lượng thì phải đặt lại mới có thể tiếp tục trao đổi.\n(2) Bắt đầu đặt lại từ lần thứ 3: Chỉ có thể đặt lại khi \"Vật phẩm bình thường\" không còn số lượng, đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn tối đa, \"Đặc biệt vật phẩm\" sẽ không được đặt lại nữa.\n\n<Title:Tăng thưởng sự kiện>\n1, người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể giúp \"triều kiến dâng lễ\", \"Thú tội cống lễ\", \"Trung thành dâng lễ\" trong phần thưởng nhiệm vụ Màn chơi \"Máu khổ hòa hợp\" nhận thêm tăng thưởng rơi, mức tăng cụ thể như sau:\n·Thể thức tỉnh \"Pollux\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·vòng mệnh SSR \"Bốt Lợi Khắc Tư\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·vòng mệnh SR \"Con Thánh tôn vinh\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n2, Tăng thưởng sự kiện của các Thể thức tỉnh hoặc vòng mệnh khác nhau được kết toán theo phương thức cộng dồn.\n3, Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu độ khó điên cuồng sẽ không chịu ảnh hưởng của tăng thưởng sự kiện.\n\n<Title:Thế giới Mộng Ảo>\n1, Trong thời gian sự kiện, \"Thế giới Mộng Ảo: Sau đường chân trời·dưới\" có thể mở khóa miễn phí.\n2, Sau khi sự kiện kết thúc, tiến độ điều tra của \"Thế giới Mộng Ảo: Sau đường chân trời·dưới\" sẽ được Giữ lại, sau khi hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian sự kiện cũng có thể nhận được phần thưởng điều tra giống như trong thời gian sự kiện. Nếu trong thời gian sự kiện chưa mở khóa \"Thế giới Mộng Ảo: Sau đường chân trời·dưới\", sau khi sự kiện kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" × 7 để mở khóa.\n3, Bất kể có trong thời gian sự kiện hay không, sau khi Hoàn thành \"Thế giới Mộng Ảo: Sau đường chân trời·dưới\" đều có thể nhận được \"Mật lệnh: Thánh Tâm khóc máu\"."
  },
  Activity_116470_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_116765_ActivityName = {
    Text = "Khởi hành khắc ghi"
  },
  Activity_116765_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Khắc Ghi Khởi Hành\".\n2. Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n3. Lần mua \"Kỷ Hành Cao Cấp\" này có giới hạn thời gian, quá hạn sẽ không thể mua được nữa. Người Giữ Bí Mật hãy cân nhắc mua trước 9:00 ngày 3 tháng 11.\n4. Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Người Giữ Bí Mật hãy cân nhắc chi tiêu hợp lý."
  },
  Activity_116765_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_116818_ActivityName = {
    Text = "Chiến đấu nguyên thuỷ"
  },
  Activity_116818_ActivityPlot = {
    Text = "\"Các vì sao\" là đôi mắt của Ngài, thay Ngài nhìn, hoặc nói cách khác, giám sát mọi thứ trên thế giới.\nBạn nghĩ rằng bạn đã thoát khỏi tầm nhìn của Ngài, nhưng sự thật là—bạn vẫn còn trong giấc mơ của Ngài.\n \"Đã bắt được bạn——\"\nNgay khi bắt giữ bạn, các vì sao phát ra một tiếng thở dài mãn nguyện."
  },
  Activity_116818_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc"
  },
  Activity_116818_ActivityTips = {
    Text = "<Title: Tái chiến nguyên thủy>\n·\"Tái chiến nguyên thủy\" bao gồm 7 Màn chơi không thể tái hiện, trực tiếp khiêu chiến Nhìn ban đầu. Hai ngày đầu của sự kiện mở 1 màn, ngày thứ ba mở 3 màn, hai ngày tiếp theo mỗi ngày mở 1 màn.\n·Mỗi lần khiêu chiến chiến thắng Nhìn ban đầu của các vì sao tương ứng, sẽ nhận được phần thưởng tương ứng.\n·Mỗi loại Nhìn ban đầu của các vì sao đều có số lượng lớn phân thân. Mỗi khi một loại Nhìn ban đầu của các vì sao bị bất kỳ người giữ bí mật nào khiêu chiến thành công, \"Số lượng còn lại\" của loại đó sẽ giảm 1. Khi loại Nhìn ban đầu của các vì sao đó bị tiêu diệt hết, Màn chơi tương ứng sẽ đóng lại và không thể khiêu chiến tiếp.\n·Mỗi Màn chơi sẽ cung cấp Di vật khác nhau, mang lại cho bạn hiệu ứng tăng cường mạnh mẽ.\n·Tất cả các Màn chơi đều bắt buộc chọn Trợ Chiến. Trong suốt sự kiện, mỗi người giữ bí mật cùng theo dõi nhau chỉ có thể cung cấp Trợ Chiến cho bạn 1 lần. Nhờ sử dụng Trợ Chiến, phần thưởng tỷ lệ đồng điều thực tế sẽ tăng thêm 50% dựa trên mức thưởng gốc.\n·Mỗi Thể thức tỉnh, vòng mệnh, Mật lệnh chỉ có thể xuất chiến 1 lần mỗi ngày.\n·Trong thời gian sự kiện, Bản ghi đặc nhiệm \"Khúc ca của các vì sao\" được mở khóa miễn phí và không cần điều kiện tiên quyết! Sau khi sự kiện gameplay \"Tái chiến nguyên thủy\" kết thúc, cần hoàn thành \"điều tra hành động-Bài sao-Chương 4\" mới có thể mở Bản ghi đặc nhiệm \"Khúc ca của các vì sao\".\n\n<Title: Bù Cấp độ>\n·Trong \"Tái chiến nguyên thủy\" có cơ chế bù Cấp độ để các người giữ bí mật có thể Đánh trận bên nhau!\nQuy tắc bù Cấp độ như sau:\n  ·Trong đội điều tra, Thể thức tỉnh có Cấp độ dưới 60 sẽ được bù lên Cấp độ 60 trong lần khiêu chiến này.\n  ·Trong đội điều tra, Thể thức tỉnh có Cấp độ kỹ năng dưới 5 sẽ được bù lên Cấp độ 5 trong lần khiêu chiến này.\n  ·Trong đội điều tra, Thể thức tỉnh có \"Điềm báo điên loạn\" dưới Cấp độ 6 sẽ được bù lên Cấp độ 6 trong lần khiêu chiến này.\n  ·Trong đội điều tra, Thể thức tỉnh có \"Khả năng thích ứng hình thái linh hồn\" dưới Cấp độ 5 sẽ được bù lên Cấp độ 5 trong lần khiêu chiến này.\n  ·Nếu Cấp độ của người giữ bí mật dưới 60, sẽ được bù lên Cấp độ 60 trong lần khiêu chiến này.\n\n<Title:Bản ghi đặc nhiệm>\n·Trong thời gian sự kiện, \"Bản ghi đặc nhiệm: Khúc ca của các vì sao\" có thể mở khóa miễn phí mà không cần điều kiện tiên quyết!\n·Sau khi sự kiện kết thúc, tiến độ điều tra của \"Bản ghi đặc nhiệm: Khúc ca của các vì sao\" sẽ được Giữ lại, hoàn thành Điều tra sự kiện chưa hoàn thành trong sự kiện vẫn có thể nhận phần thưởng điều tra như trong sự kiện. Nếu chưa mở khóa \"Bản ghi đặc nhiệm: Khúc ca của các vì sao\" trong sự kiện, sau khi sự kiện kết thúc cần hoàn thành \"điều tra hành động-Bài sao-Chương 4\" và tiêu hao \"điểm khởi đầu thực tế\" ×7 mới có thể mở Bản ghi đặc nhiệm \"Khúc ca của các vì sao\".\n·Bất kể có trong thời gian sự kiện hay không, sau khi Hoàn thành \"Bản ghi đặc nhiệm: Khúc ca của các vì sao\" đều có thể nhận được \"Mật lệnh: Gặp lại ước nguyện\"."
  },
  Activity_116818_BannerText = {
    Text = "Sự kiện đặc biệt đã bắt đầu!"
  },
  Activity_117836_ActivityName = {
    Text = "Hồng Phu Nhân"
  },
  Activity_117836_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Hồng Phu Nhân\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Soreil, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_117837_ActivityName = {
    Text = "Thục nữ biển sâu"
  },
  Activity_117837_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Thục Nữ Biển Sâu\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Murphy để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_117838_ActivityName = {
    Text = "Thánh Tử·Hắc Vũ"
  },
  Activity_117838_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Thánh Tử·Hắc Vũ\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Castor để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_117839_ActivityName = {
    Text = "Chìa Khóa Cánh Cổng"
  },
  Activity_117839_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Chìa Khóa Cánh Cổng\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Tavi để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_119662_ActivityName = {
    Text = "Hoa Bùn Lầy"
  },
  Activity_119662_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Hoa Bùn Lầy\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Lily, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_119663_ActivityName = {
    Text = "Hơi Thở Phong Nhưỡng"
  },
  Activity_119663_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Hơi Thở Phong Nhưỡng\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Teyis để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_119664_ActivityName = {
    Text = "Thánh Tử·Hắc Vũ"
  },
  Activity_119664_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Thánh Tử·Hắc Vũ\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Castor để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_119693_ActivityName = {
    Text = "Nhân Danh Chìa Khóa Bạc"
  },
  Activity_119693_ActivityPlot = {
    Text = "Sau khi hoàn thành nhiệm vụ, có thể chọn 1 trong các Thể Đánh Thức giới hạn sau để đánh thức!"
  },
  Activity_119693_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động, sau khi mỗi Người Giữ Bí Mật tích lũy sử dụng 200 lần Chìa Lệnh, có thể chọn 1 trong 8 Thể Đánh Thức SSR giới hạn để đánh thức, bao gồm Dung Hủy·Doll, Clementine, Chrysanthemum, Castor, Dulcein, Caligula, Pickman, Pollux.\n·Khi Người Giữ Bí Mật chọn Thể Đánh Thức đã được đánh thức, lần thứ 2~16 nhận được cùng Thể Đánh Thức SSR, mỗi lần sẽ chuyển đổi thành 1 Mảnh vỡ Thể Đánh Thức tương ứng và\"Kết Tủa Nguồn Gốc\" × 50; từ lần thứ 17 trở đi, Thể Đánh Thức SSR giới hạn sẽ chuyển đổi thành \"Mảnh Linh Hạch Tinh Túy\" × 2,\"Mảnh Linh Hạch\" × 6 và\"Kết Tủa Nguồn Gốc\" × 250."
  },
  Activity_119693_BannerText = {
    Text = "Nhận miễn phí Thể Đánh Thức giới hạn"
  },
  Activity_119694_ActivityName = {
    Text = "Sự Dẫn Lối của Sao Mai"
  },
  Activity_119694_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành chỉ định, có thể nhận phần thưởng tại \"Sự Dẫn Lối của Sao Mai\".\n·Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n·Lần này \"Kỷ Hành Cao Cấp\" có giới hạn thời gian mua, quá hạn sẽ không thể mua được nữa. Xin Người Giữ Bí Mật cân nhắc mua trước 9:00 ngày 26 tháng 1(GMT+8).\n·Xin lưu ý: \"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Xin Người Giữ Bí Mật cân nhắc tiêu dùng hợp lý."
  },
  Activity_119694_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_119857_ActivityName = {
    Text = "Chúa Tể Trầm Ngủ"
  },
  Activity_119857_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Chúa Tể Trầm Ngủ\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Cthulhu, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_120495_ActivityName = {
    Text = "Hồi Tưởng Hành Trình Hiến Lễ·Tinh Thần Thiên IV"
  },
  Activity_120495_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_120496_ActivityName = {
    Text = "Kỷ Hành Luân Hồi"
  },
  Activity_120496_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Kỷ Hành Luân Hồi\".\n2,\"Kỷ Hành Luân Hồi\" mở vĩnh viễn.\n3, Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4, Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Xin Người Giữ Bí Mật cân nhắc chi tiêu hợp lý."
  },
  Activity_120954_ActivityName = {
    Text = "Khúc ca ngợi của các vì sao"
  },
  Activity_122195_ActivityName = {
    Text = "Lễ tế hỏa trong vùng sương mù"
  },
  Activity_122195_ActivityPlot = {
    Text = "Ánh sáng của bình minh đang giải thể nỗi khổ của những tín đồ, những vì sao như chiếc thuyền, chở anh em đến vương quốc cao vời. \n Những chú cừu lạc lối đang hát múa nơi cửa, những ngọn nến sao trang trí cho thần đình vĩnh cửu. \n Nhưng sương mù sau cánh cửa đã sớm đáp lại lời gọi, sương mù ấy lừa dối, dối trá, chỉ để thỏa mãn sở thích biến dạng của chính nó. \n Sương mù đó vì vậy đã phong tỏa \"bình minh\", chặn đứng con đường tìm kiếm sự giải thoát. \n Cô sẽ ở đây, chứng kiến một lần nữa sự kết thúc của thế giới."
  },
  Activity_122195_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Căn nhà của Mộc Hạ\""
  },
  Activity_122195_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thông qua Hoạt động gameplay giới hạn thời gian \"Mất tích bản thân\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ hoạt động \"tầm nhìn của sương mù\", \"Giấc mơ của sương mù\", \"nguồn của sương mù\", \"tầm nhìn của sương mù\", \"Giấc mơ của sương mù\", \"nguồn của sương mù\" có thể dùng để mua vật phẩm trong \"Căn nhà của Mouchette\", bao gồm vòng mệnh SR Giới hạn hoạt động \"ánh đèn lý trí\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v.v.\n2. Trong thời gian hoạt động, \"Kết nối đa chiều: Lễ rửa bạc và máu\" mở khóa miễn phí có giới hạn thời gian, hoàn thành thành tựu hoạt động còn có thể nhận avatar Giới hạn hoạt động \"Tên của chìa khóa bạc: Mouchette\"!\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 29 tháng 12 - 9:00 ngày 12 tháng 1 (GMT+8), có thể tham gia tất cả Hoạt động gameplay.\n2. 9:00 ngày 12 tháng 1 - 9:00 ngày 19 tháng 1 (GMT+8), chỉ có thể tham gia \"Căn nhà của Mouchette\" và phần thưởng thành tựu.\n\n<Title:Mất tích bản thân>\n1. \"Mất tích bản thân\" bao gồm 7 Màn chơi, mỗi 1 ngày tự động mở 1 Màn chơi.\n2. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền tệ hoạt động.\n3. Sau khi Hoàn thành Màn chơi, sẽ mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn vượt ải dễ dàng hơn.\n\n<Title: Căn nhà của Mouchette>\n\"Căn nhà của Mouchette\" có tổng cộng 3 cửa hàng, thời gian mở như sau:\n·\"Phòng vật liệu\": Mở lúc 9:00 ngày 29 tháng 12.\n·\"Nhập vào giấc mơ\": Mở lúc 9:00 ngày 30 tháng 12.\n·\"Phòng nuôi\": Mở lúc 9:00 ngày 31 tháng 12.\nTrong cửa hàng có thể chọn vật phẩm để mua trực tiếp.\n\n<Title:Tăng thưởng hoạt động>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu xuất trận) có thể giúp \"tầm nhìn của sương mù\", \"Giấc mơ của sương mù\", \"nguồn của sương mù\" trong phần thưởng nhiệm vụ Màn chơi \"Mất tích bản thân\" nhận thêm tăng tỷ lệ rơi, cụ thể như sau:\n·Thể thức tỉnh \"Mouchette\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·SSR vòng mệnh \"Mouchette\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·SR vòng mệnh \"ánh đèn lý trí\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n2. Tăng thưởng hoạt động của các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được kết toán theo phương thức cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của tăng thưởng hoạt động.\n\n<Title:Kết nối đa chiều>\n1. Trong thời gian hoạt động, \"Kết nối đa chiều: Lễ rửa bạc và máu\" có thể mở khóa miễn phí.\n2. Sau khi hoạt động kết thúc, tiến độ Điều tra sự kiện của \"Kết nối đa chiều: Lễ rửa bạc và máu\" sẽ được Giữ lại, hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian hoạt động cũng có thể nhận phần thưởng điều tra như trong thời gian hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"Kết nối đa chiều: Lễ rửa bạc và máu\", sau khi hoạt động kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" × 3 để mở khóa.\n4. Dù có trong thời gian hoạt động hay không, sau khi Hoàn thành \"Kết nối đa chiều: Lễ rửa bạc và máu\" đều có thể nhận được \"Mật lệnh: Từ vùng sương mù\"."
  },
  Activity_122195_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_122196_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_122520_ActivityName = {
    Text = "Bóng ma trong thị trấn mưa·Phục chế"
  },
  Activity_122520_ActivityPlot = {
    Text = "Trong cơn mưa đêm mờ ảo và ẩm ướt kia, có một cuộc gặp gỡ định mệnh đang chờ đợi bạn.\nBạn nhớ tên cô ấy, quen thuộc với vẻ ngoài của cô ấy, giọng nói dịu dàng và thanh nhã luôn khiến bạn cảm thấy an lòng.\nChỉ là bạn đã quên, những kẻ sẵn lòng thỏa mãn mong muốn của con người xưa nay chỉ có thần minh và ác quỷ.\nĐoán xem, cô ấy thuộc về bên nào?"
  },
  Activity_122520_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Kho Báu Phù Thủy\""
  },
  Activity_122520_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thông qua Hoạt động gameplay giới hạn thời gian \"Cửa hàng nhỏ của phù thủy\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ hoạt động, tiền tệ hoạt động có thể dùng để đổi trong \"Kho báu của nữ phù thủy bí ẩn\" nhằm nhận phần thưởng đạo cụ, bao gồm vòng mệnh SR Giới hạn hoạt động \"Mũ phù thủy rộng vành\", đá triết học, Hạt Nhân Sạch Will, Lõi Lưu Minh, v.v.\n2. Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Bóng tối của thị trấn mưa\" sẽ mở miễn phí, hoàn thành thành tựu hoạt động còn có thể nhận avatar Giới hạn hoạt động \"Tên của chìa khóa bạc: Đào Đen Đá\"!\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 12 tháng 1 - 9:00 ngày 26 tháng 1 (GMT+8), có thể tham gia tất cả nội dung hoạt động.\n2. 9:00 ngày 26 tháng 1 - 9:00 ngày 2 tháng 2 (GMT+8), chỉ Giữ lại \"Kho báu của nữ phù thủy bí ẩn\" và \"Phần thưởng thành tựu\", các nội dung khác đều Đã kết thúc và không thể tham gia.\n\n<Title: Cửa hàng nhỏ của phù thủy>\n1. \"Cửa hàng nhỏ của phù thủy\" bao gồm 5 Màn chơi, mỗi 2 ngày tự động mở 1 Màn chơi.\n2. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền tệ hoạt động.\n3. Sau khi Hoàn thành Màn chơi, sẽ mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn Hoàn thành Màn chơi dễ dàng hơn.\n\n<Title: Tăng thưởng hoạt động>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu xuất trận) có thể giúp \"Skull của thú nhợt nhạt\", \"Đầu lâu thú bóng\", \"Xương đầu thú vật màu đỏ thẫm\" trong phần thưởng nhiệm vụ Màn chơi \"Cửa hàng nhỏ của phù thủy\" nhận thêm tăng tỷ lệ rơi (bao gồm tái hiện), cụ thể như sau:\n·Thể thức tỉnh \"Đào Đen Đá\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·SSR vòng mệnh \"Bộ sưu tập quý giá nhất\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·SR vòng mệnh \"Mũ phù thủy rộng vành\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n2. Tăng thưởng hoạt động của các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được kết toán theo phương thức cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của tăng thưởng hoạt động.\n\n<Title: Kho báu của nữ phù thủy bí ẩn>\n1. \"Kho báu của nữ phù thủy bí ẩn\" có tổng cộng 3 kho, thời gian mở như sau:\n·\"Món quà giải sầu\": 9:00 ngày 12 tháng 1 - 9:00 ngày 2 tháng 2.\n·\"Kho Báu Tuyệt Mỹ\": 9:00 ngày 14 tháng 1 - 9:00 ngày 2 tháng 2.\n·\"Kỳ vật quý hiếm\": 9:00 ngày 16 tháng 1 - 9:00 ngày 2 tháng 2.\n2. Mỗi lần đổi sẽ tiêu hao 750 \"Skull của thú nhợt nhạt\"/\"Đầu lâu thú bóng\"/\"Xương đầu thú vật màu đỏ thẫm\", ngẫu nhiên nhận được 5 phần thưởng vật phẩm trong kho báu.\n3. Phần thưởng vật phẩm của mỗi kho báu được chia làm 2 loại: \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\". Khi đặt lại có thể khiến số lượng còn lại của phần thưởng vật phẩm chỉ định được đặt lại về giới hạn tối đa, quy tắc cụ thể như sau:\n(1) 2 lần đặt lại đầu: Khi \"Đặc biệt vật phẩm\" không còn số lượng dư, người giữ bí mật có thể chọn đặt lại, sau khi đặt lại sẽ đưa số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về giới hạn tối đa; cũng có thể chọn tiếp tục đổi, khi \"Vật phẩm bình thường\" cũng hết số lượng, phải tiến hành đặt lại mới có thể tiếp tục đổi.\n(2) Bắt đầu từ lần đặt lại thứ 3: Chỉ khi \"Vật phẩm bình thường\" không còn số lượng mới có thể tiến hành đặt lại, đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn tối đa, \"Đặc biệt vật phẩm\" sẽ không đặt lại nữa.\n\n<Title: Bản ghi đặc nhiệm>\n1. Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Bóng tối của thị trấn mưa\" sẽ mở miễn phí.\n2. Sau khi hoạt động kết thúc, tiến độ Điều tra sự kiện của \"Bản ghi đặc nhiệm: Bóng tối của thị trấn mưa\" sẽ được Giữ lại. Nếu trong thời gian hoạt động chưa mở khóa \"Bản ghi đặc nhiệm: Bóng tối của thị trấn mưa\", sau khi hoạt động kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" × 7 để mở khóa.\n3. Dù có trong thời gian hoạt động hay không, sau khi Hoàn thành \"Bản ghi đặc nhiệm: Bóng tối của thị trấn mưa\" đều có thể nhận được \"Mật lệnh: Vẻ thật của Sương Xám\"."
  },
  Activity_122520_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_122521_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_122803_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_122803_ActivityPlot = {
    Text = "Sau khi mua, \"Mạt Hạ\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_122804_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_122804_ActivityPlot = {
    Text = "Sau khi mua, \"Mocha\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_122827_ActivityName = {
    Text = "Ân Sủng Sinh Sôi"
  },
  Activity_122827_ActivityTips = {
    Text = "<Title:Giới thiệu>\n·Trong thời gian sự kiện, Người Giữ Bí Mật sau khi hoàn thành mục tiêu chỉ định có thể nhận phần thưởng tương ứng trong \"Ân Sủng Sinh Sôi\"."
  },
  Activity_122827_BannerText = {
    Text = "Nhận miễn phí Huyễn Y!"
  },
  Activity_123150_ActivityName = {
    Text = "Ma Nữ Săn Sọ"
  },
  Activity_123150_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Ma Nữ Săn Sọ\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Daphodel, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_123151_ActivityName = {
    Text = "Chúa Tể Táng Hài"
  },
  Activity_123151_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Chúa Tể Táng Hài\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Dulcesein để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_123152_ActivityName = {
    Text = "Sứ Đồ Biển Cả"
  },
  Activity_123152_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Sứ Đồ Biển Cả\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Miriam để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_123322_ActivityName = {
    Text = "Ngân Sương Kỷ Hành"
  },
  Activity_123322_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n1. Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Ngân Sương Kỷ Hành\".\n2.\"Ngân Sương Kỷ Hành\" sẽ kết thúc vào ngày 12 tháng 1 lúc 9:00(GMT+8).\n3. Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4. Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Người Giữ Bí Mật hãy cân nhắc chi tiêu hợp lý."
  },
  Activity_123322_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_123323_ActivityName = {
    Text = "Kim Dương Cuồng Vũ"
  },
  Activity_123323_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n1. Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Kim Dương Cuồng Vũ\".\n2.\"Kim Dương Cuồng Vũ\" sẽ kết thúc vào ngày 26 tháng 1 lúc 9:00(GMT+8).\n3. Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4. Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Người Giữ Bí Mật hãy cân nhắc chi tiêu hợp lý."
  },
  Activity_123323_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_124049_ActivityName = {
    Text = "Bộ Não Mục Rữa"
  },
  Activity_124049_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bộ Não Mục Rữa\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"Dung Hủy·Doll\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_124050_ActivityName = {
    Text = "Sứ Đồ Biển Cả"
  },
  Activity_124050_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Sứ Đồ Biển Cả\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Miriam để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_124052_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_124053_ActivityName = {
    Text = "Nữ Hoàng Gai"
  },
  Activity_124053_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Nữ Hoàng Gai\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Wanda để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_124800_ActivityName = {
    Text = "Đảo ngược lượt"
  },
  Activity_124801_ActivityName = {Text = "Đảo pha"},
  Activity_124801_ActivityPlot = {
    Text = "\"Tôi sẽ khiến mọi người chơi Bài Vạn Tượng!\" \n Khách đến từ không gian khác vì một tai nạn đã bước vào không gian đối đầu pha, biến đổi nó thành một hình dạng hoàn toàn mới. \n Để khôi phục không gian, các Người Giữ Gìn từ các không gian khác nhau sẽ chọn ra một người mạnh nhất để thách thức vị khách này."
  },
  Activity_124801_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thông qua việc tham gia \"đối đầu pha\" để hoàn thành các thành tựu trong \"Phần thưởng thành tựu\" và nhận \"Quả sồi phép\".\n2. \"Quả sồi phép\" có thể dùng nhận các phần thưởng phong phú trong \"Thưởng kỳ diệu lượt\", bao gồm ảnh đại diện giới hạn sự kiện \"Đảo ngược lượt: Bài Vạn Tượng\", 10 biểu cảm giới hạn sự kiện, cũng như \"Giấc mơ vỡ vụn\", \"Giấc mơ dư của các ngôi sao\", v.v.\n3. Trong thời gian hoạt động, \"Kết nối đa chiều: Đảo ngược lượt\" sẽ mở miễn phí!\n4. Trong thời gian hoạt động, người giữ bí mật đã Hoàn thành \"Kết nối đa chiều: Đảo ngược lượt: Khách từ thế giới khác\", phông nền đối chiến của \"đối đầu pha\" sẽ được thay thế có hạn giờ thành \"Đảo ngược lượt: Không gian ý thức\".\n\n<Title: Phần thưởng thành tựu>\n1. \"Phần thưởng thành tựu\" bao gồm \"Khiêu chiến bí nghi\", \"Khiêu chiến vinh dự\", \"Khiêu chiến ngưỡng hạn\", người giữ bí mật có thể nhận \"Quả sồi phép\" bằng cách hoàn thành các mục tiêu thành tựu.\n2. Trong thành tựu \"Khiêu chiến bí nghi\":\n· Mỗi khi đánh bại 3 Thể thức tỉnh của đối phương sẽ nhận được \"Quả sồi phép\" × 10, tối đa có thể hoàn thành 50 lần.\n· Mỗi khi thi triển Bùng nổ 6 lần sẽ nhận được \"Quả sồi phép\" × 10, tối đa có thể hoàn thành 50 lần.\n· Mỗi khi chơi 20 lá bài sẽ nhận được \"Quả sồi phép\" × 10, tối đa có thể hoàn thành 50 lần.\n3. Các \"Thể thức tỉnh\", \"vòng mệnh\", \"Mật lệnh\" được tạm thời mở khóa bởi Chủ đề chính sẽ được tính vào \"Phần thưởng thành tựu\" như bình thường. Trận đấu giao hữu và đối đầu mật khẩu không được tính vào \"Phần thưởng thành tựu\".\n\n<Title: Thưởng kỳ diệu lượt>\n1. Người giữ bí mật tích lũy \"Quả sồi phép\" sẽ có thể nhận phần thưởng tương ứng, tích lũy \"Quả sồi phép\" × 3600 có thể nhận toàn bộ phần thưởng cốt lõi, tích lũy \"Quả sồi phép\" × 6000 sẽ có thể nhận tất cả phần thưởng!\n2. Sau khi Hoàn thành \"Đảo ngược lượt: Khách từ thế giới khác\" sẽ mở khóa phần thưởng tích lũy 100-900 \"Quả sồi phép\", sau khi Hoàn thành \"Đảo ngược lượt: Khoảnh khắc đảo ngược vạn vật\" sẽ mở khóa phần thưởng tích lũy 1000-6000 \"Quả sồi phép\".\n\n<Title: Kết nối đa chiều>\n1. Trong thời gian hoạt động, \"Kết nối đa chiều: Đảo ngược lượt\" sẽ mở miễn phí.\n2. Sau khi hoạt động kết thúc, tiến độ Điều tra sự kiện của \"Kết nối đa chiều: Đảo ngược lượt\" sẽ được Giữ lại, nếu trong thời gian hoạt động chưa mở khóa \"Kết nối đa chiều: Đảo ngược lượt\", sau khi hoạt động kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" ×3 để mở khóa.\n4. Bất kể có trong thời gian hoạt động hay không, sau khi Hoàn thành \"Kết nối đa chiều: Đảo ngược lượt\" đều có thể nhận được \"Mật lệnh: Cánh cửa quán rượu\".\n\n<Title:Thời gian hoạt động>\nHoạt động lần này chỉ mở trong khoảng thời gian từ 9:00 ngày 16 tháng 3 - 9:00 ngày 30 tháng 3 (GMT+8), sau 9:00 ngày 30 tháng 3 (GMT+8) hoạt động sẽ kết thúc, các vị người giữ bí mật nhớ nhận phần thưởng trong \"Thưởng kỳ diệu lượt\" nhé!"
  },
  Activity_124801_BannerText = {
    Text = "Sự kiện đặc biệt đã bắt đầu!"
  },
  Activity_124801_UnlockConditionExplanation = {
    Text = "Mở khóa sau khi hoàn thành \"điều tra hành động\" 3-2·Phổ thông"
  },
  Activity_124834_ActivityName = {
    Text = "Nhân Danh Sương Mù"
  },
  Activity_124834_ActivityPlot = {
    Text = "Đêm Trước Lãng Quên × Chuỗi Vụ Sương Mù\nLời mời đặc biệt liên động\n\n \"Mạc Hạ, đoàn điều tra...à không, giờ không còn là tiên phong đoàn điều tra nữa rồi. Vậy, để tôi giới thiệu lại bản thân — tôi tên Mạc Hạ, chỉ là một cô gái dễ thương thôi~\""
  },
  Activity_124834_ActivityTips = {
    Text = "<Title:Quy tắc sự kiện>\n·Trong thời gian sự kiện \"Nhân Danh Sương Mù\", sau khi hoàn thành Chương 1 \"Bí mật Khu Đông\" của Hành động Điều tra, bạn có thể nhận miễn phí Thức Tỉnh Thể SSR giới hạn hoàn toàn mới \"Mạc Hạ\"!\n·Khi nhận được Thức Tỉnh Thể SSR giống nhau lần thứ 2~16, mỗi lần sẽ chuyển đổi thành 1 Mảnh vỡ Thức Tỉnh Thể tương ứng và\"Căn Nguyên Trầm Tích\" × 50; Từ lần thứ 17 trở đi, Thức Tỉnh Thể SSR giới hạn sẽ chuyển đổi thành \"Mảnh Tinh Túy Linh Hạch\" × 2,\"Mảnh Linh Hạch\" × 6 và\"Căn Nguyên Trầm Tích\" × 250."
  },
  Activity_124834_BannerText = {
    Text = "Nhận miễn phí Thể Đánh Thức giới hạn"
  },
  Activity_124981_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_124982_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Hỗn Loạn"
  },
  Activity_124982_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Hỗn Loạn\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_124983_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Huyết Nhục"
  },
  Activity_124983_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Huyết Nhục\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_124984_ActivityName = {
    Text = "Thi Thiên Vô Danh"
  },
  Activity_124984_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Thi Thiên Vô Danh\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Aurla để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_124985_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Biển Sâu"
  },
  Activity_124985_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Biển Sâu\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_124986_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Siêu Chiều"
  },
  Activity_124986_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Siêu Chiều\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_124987_ActivityName = {
    Text = "Đa tầng chữa lành·tái hiện"
  },
  Activity_124987_ActivityPlot = {
    Text = "Hysteria, còn được gọi là chứng cuồng loạn, chứng hysteria. \nTrong thời đại của các bạn, nó đồng nghĩa với cái chết. \n\nMay mắn thay, các nhà khoa học và điều tra viên của Misaque cũng đầy nhiệt huyết và quyết tâm: họ nhất quyết vượt qua thử thách này."
  },
  Activity_124987_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Phân tích Nhân cách\""
  },
  Activity_124987_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ hoạt động \"Ghép Ký Ức\" thông qua các chế độ giới hạn thời gian \"Mã Ký Ức\", \"Bộ Nhớ Biên\" và \"Phần Thưởng Thành Tựu\", \"Ghép Ký Ức\" có thể mua hàng trong \"Phân Tích Nhân Cách\", bao gồm bánh xe định mệnh SR giới hạn hoạt động \"Định mệnh của Bạc Khô\", Lõi Lưu Minh, Hạt Nhân Sạch, v. v.\n2, Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\" sẽ được mở khóa miễn phí trong thời gian giới hạn, hoàn thành thành tựu hoạt động còn có thể nhận được hình đại diện giới hạn hoạt động \"Tên của chìa khóa bạc:\" 24 \"\"!\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 23 tháng 2 đến 9:00 ngày 9 tháng 3(GMT+8), tất cả các chế độ hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 9 tháng 3 đến 9:00 ngày 16 tháng 3(GMT+8), chỉ có thể tham gia \"Phân Tích Nhân Cách\" và Phần Thưởng Thành Tựu.\n\n<Title:Mã Ký Ức>\n1,\"Mã Ký Ức\" bao gồm 5 màn chơi, mỗi 2 ngày sẽ tự động mở 1 màn.\n2, Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thách thức thành công sẽ nhận được tiền tệ hoạt động.\n3, Sau khi hoàn thành màn chơi, mở khóa chức năng \"Tái Hiện\" của màn đó. Lưu ý: Khi sử dụng chức năng \"Tái Hiện\", không thể nhận tỷ lệ đồng điều.\n4, Có thể sử dụng sự trợ giúp từ hội cựu sinh viên và \"Cảm ứng: Phân chia chứng\"để giúp bạn dễ dàng vượt qua hơn.\n\n<Title:Tăng Cường Lý Tính>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc bánh xe định mệnh cụ thể(không yêu cầu tham gia) có thể khiến phần thưởng nhiệm vụ trong màn chơi \"Mã Ký Ức\" nhận được \"Ghép Ký Ức\" rơi thêm, cụ thể như sau:\n· Thể thức tỉnh \"24\": Khởi linh 0/1/2/3 và trên, tăng 20%/30%/40%/50%.\n· Bánh xe định mệnh SSR \"Sự phản đòn của cơ thể biến dạng\": Vị trí chồng 0/1/2/3 và trên, tăng 20%/30%/40%/50%.\n· Bánh xe định mệnh SR \"Định mệnh của Bạc Khô\": Vị trí chồng 0/1/2/3 và trên, tăng 20%/30%/40%/50%.\n2, Các \"tăng cường lý tính\" từ các thể thức tỉnh hoặc bánh xe định mệnh khác nhau sẽ được tính theo hình thức cộng dồn.\n3,Đặc biệt, phần thưởng thách thức đầu tiên độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"tăng cường lý tính\".\n\n<Title:Cảm ứng: Phân chia chứng>\n1, Người giữ bí mật có thể nhận \"Trái tim phân chia\" bằng cách hoàn thành thành tựu hoạt động.\n2, Tiêu tốn \"Trái tim phân chia\", kích hoạt \"Cảm ứng: Phân chia chứng\", có thể nhận được các tăng cường sau:\n(1)Khiến Người Giữ Gìn trở nên mạnh mẽ hơn trong các chế độ hoạt động \"Mã Ký Ức\" và \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\", thách thức dễ dàng hơn.\n(2)Tăng phần thưởng nhận được sau khi hoàn thành thách thức \"Mã Ký Ức\".\n(3)Kích hoạt chế độ hoạt động \"Bộ Nhớ Biên\".\n\n<Title:Bộ Nhớ Biên>\n1, Sau khi kích hoạt cảm ứng \"Chẩn đoán: Rối loạn phân ly nhân cách\", mỗi giờ tự động nhận \"Ghép Ký Ức α\" × 60, tối đa lưu trữ 25 giờ.\n2, Sau khi kích hoạt cảm ứng \"Cộng hưởng nhận thức\", mỗi giờ tự động nhận \"Ghép Ký Ức β\" × 30, tối đa lưu trữ 25 giờ.\n\n<Title:Bản ghi đặc nhiệm>\n1, Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\" có thể mở khóa miễn phí.\n2, Sau khi kết thúc hoạt động, tiến độ điều tra của \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\" sẽ được giữ lại, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\", sau khi hoạt động kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" ×7 để mở khóa.\n3, Bất kể có trong thời gian hoạt động hay không, sau khi hoàn thành \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\"đều có thể nhận được \"Mật lệnh: Toàn bộ của cô ấy\".\n\n<Title:Bồi Thường Phục Hồi>\n1, Người giữ bí mật đã mở khóa \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\" trước đó, trong thời gian phục hồi lần này khi mở khóa lại sẽ nhận được bồi thường \"Ghép Ký Ức α\" × 700.\n2, Người giữ bí mật đã nhận được hình đại diện giới hạn hoạt động \"Tên của chìa khóa bạc:\" 24 \"\" trước đó, khi nhận lại sẽ tự động chuyển đổi thành \"Lời mời của Vô hình giả\" × 1.\n3, Người giữ bí mật đã nhận được nguyên liệu kích hoạt cảm ứng \"Trái tim phân chia\" trước đó, mỗi khi nhận được 1 \"Trái tim phân chia\" dư thừa sẽ tự động chuyển đổi thành \"Vé hoa hồng vàng\" × 5000.\n"
  },
  Activity_124987_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_124988_ActivityName = {
    Text = "Kẻ Đoạt Hồn"
  },
  Activity_124988_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Kẻ Đoạt Hồn\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Huyết Liên·Shilo để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_125364_ActivityName = {
    Text = "Tin cũ của thành phố biển"
  },
  Activity_125364_ActivityPlot = {
    Text = "Quyền lực, dục vọng, say sưa trong vàng bạc, trên bàn thờ nơi căn nhà sâu kín, những xác chết nằm la liệt, một tồn tại cổ xưa từ từ mở mắt. \n À, nhưng đây không phải là một câu chuyện đáng sợ, Ngài \"yêu\" bạn, Ngài sẽ mãi mãi \"bảo vệ\" bạn... Ngài sẽ trao cho bạn tất cả những gì \"tốt nhất\"."
  },
  Activity_125364_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Hoang TNhà Dã Phụng\""
  },
  Activity_125364_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\nTrong thời gian hoạt động, người giữ bí mật có thể thông qua Hoạt động gameplay giới hạn thời gian \"Nữ thần huyền bí không hình dạng\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ hoạt động \"bánh đường lê\", \"bánh đường lê\" có thể dùng trong \"Nhà hoang dã cúng bái\" để đổi phần thưởng, bao gồm vòng mệnh SR Giới hạn hoạt động \"mồi hoa ngọc lan\", Lõi Lưu Minh, Hạt Nhân Sạch Will, Phân mảnh đá hiền, Tinh thể mịn, v.v.\n\n<Title:Nữ thần huyền bí không hình dạng>\n1. \"Nữ thần huyền bí không hình dạng\" bao gồm 9 Màn chơi nguyên liệu chiến đấu trực tiếp không cần thám hiểm, mỗi ngày mở 1 Màn chơi.\n2. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được nguyên liệu bồi dưỡng và tiền tệ hoạt động.\n3. Sau khi Hoàn thành Màn chơi, sẽ mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn Hoàn thành Màn chơi dễ dàng hơn.\n\n<Title:Tăng thưởng hoạt động>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu xuất trận) có thể giúp \"bánh đường lê\" trong phần thưởng nhiệm vụ Màn chơi \"Nữ thần huyền bí không hình dạng\" nhận thêm tăng tỷ lệ rơi (bao gồm tái hiện), cụ thể như sau:\n·Thể thức tỉnh \"Tuần\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·SSR vòng mệnh \"nhíu mày uổng phí\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·SR vòng mệnh \"mồi hoa ngọc lan\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n2. Tăng thưởng hoạt động của các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được kết toán theo phương thức cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng bởi mức tăng nói trên.\n\n<Title: Nhà hoang dã cúng bái>\n1. Mỗi lần \"Lễ Vật\" sẽ tiêu hao 750 \"bánh đường lê\", ngẫu nhiên nhận được 5 phần thưởng vật phẩm trong \"Nhà hoang dã cúng bái\".\n2. Phần thưởng vật phẩm của \"Nhà hoang dã cúng bái\" được chia làm 2 loại: \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\". Khi đặt lại có thể khiến số lượng còn lại của phần thưởng Đặc biệt vật phẩm được đặt lại về giới hạn tối đa, quy tắc cụ thể như sau:\n(1) 5 lần đặt lại đầu: Khi \"Đặc biệt vật phẩm\" không còn số lượng dư, người giữ bí mật có thể chọn đặt lại, sau khi đặt lại sẽ đưa số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về giới hạn tối đa; cũng có thể chọn tiếp tục đổi, khi \"Vật phẩm bình thường\" cũng hết số lượng, phải tiến hành đặt lại mới có thể tiếp tục đổi.\n(2) Lần đặt lại thứ 6 trở đi: Chỉ khi \"Vật phẩm bình thường\" không còn số lượng mới có thể tiến hành đặt lại, đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn tối đa, \"Đặc biệt vật phẩm\" sẽ không đặt lại nữa.\n\n<Title:duy thức tiềm hành>\n1. Trong thời gian hoạt động, \"Đàm đạo dưới quạt\" có thể mở khóa miễn phí.\n2. Sau khi hoạt động kết thúc, tiến độ Điều tra sự kiện của \"Đàm đạo dưới quạt\" sẽ được Giữ lại, hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian hoạt động cũng có thể nhận phần thưởng điều tra như trong thời gian hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"Đàm đạo dưới quạt\", sau khi hoạt động kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" × 3 để mở khóa.\n4. Dù có trong thời gian hoạt động hay không, sau khi Hoàn thành \"duy thức tiềm hành: Đàm đạo dưới quạt\" đều có thể nhận được \"Mật lệnh: Ký ức về ngôi nhà sâu\".\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 26 tháng 1 - 9:00 ngày 9 tháng 2 (GMT+8), có thể tham gia tất cả nội dung trong giới thiệu hoạt động.\n2. 9:00 ngày 9 tháng 2 - 9:00 ngày 16 tháng 2 (GMT+8), chỉ Giữ lại \"Nhà hoang dã cúng bái\" và \"Phần thưởng thành tựu\", các nội dung khác đều Đã kết thúc và không thể tham gia.\n3. Sau 9:00 ngày 16 tháng 2 (GMT+8), số \"bánh đường lê\" còn lại chưa đổi sẽ được thu hồi theo tỷ lệ mỗi cái đổi lấy \"Vé hoa hồng vàng\" × 40, người giữ bí mật vui lòng chú ý kiểm tra thư."
  },
  Activity_125364_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_125366_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_125366_ActivityPlot = {
    Text = "Sau khi mua, \"Từ\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_125367_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_125368_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_125368_ActivityPlot = {
    Text = "Sau khi mua,\"Từ\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_126275_ActivityName = {
    Text = "Tự trói mình"
  },
  Activity_126275_ActivityPlot = {
    Text = "Xa quay nhẹ xoay, vĩnh hằng không ngừng. Hãy khiêu vũ theo sợi tơ, hỡi người dệt vĩ đại. Số mệnh, là sân khấu mà ngươi không thể trốn thoát.\nKẻ phán xét. Kẻ cứu chuộc. Chủ nhân. Tù nhân…\nKhi bước chân lên sân khấu này, vai diễn thuộc về ngươi, từ lâu đã không còn lựa chọn."
  },
  Activity_126275_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Cửa hàng quà tặng Nhà hát\""
  },
  Activity_126275_ActivityTips = {
    Text = "<Title:Tổng quan sự kiện>\nTrong thời gian sự kiện, Người Giữ Gìn có thể thu thập tiền tệ sự kiện \"Vé ngồi nhung\" thông qua các chế độ chơi giới hạn \"Sân khấu của búp bê\" và\"Phần thưởng thành tựu\",\"Vé ngồi nhung\" có thể được đổi lấy phần thưởng tại \"Cửa hàng quà tặng nhà hát\", bao gồm vòng mệnh SR giới hạn sự kiện \"Guồng Tơ Dệt Mệnh\", Lõi Ảo Vọng, Hạt Nhân Sạch Will, Phân mảnh đá hiền, Tinh thể mịn, v. v.\n\n<Title:Sân khấu của búp bê>\n1,\"Sân khấu của búp bê\" bao gồm 5 cấp độ vật liệu không cần khám phá mà chỉ cần chiến đấu trực tiếp, mỗi 2 ngày mở 1 cấp độ.\n2, Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thành công thách thức sẽ nhận được vật liệu nuôi dưỡng và tiền tệ sự kiện.\n3, Sau khi hoàn thành cấp độ, mở khóa chức năng \"tái hiện\" của cấp độ đó. Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng hỗ trợ chiến đấu từ hội cựu sinh viên để giúp bạn dễ dàng hoàn thành hơn.\n\n<Title:Tăng thêm hoạt động>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh nhất định(không yêu cầu xuất trận) có thể khiến phần thưởng nhiệm vụ trong màn chơi \"Sân khấu của búp bê\" của \"Vé ngồi nhung\" nhận được thêm phần rơi(bao gồm tái hiện), cụ thể như sau:\n·Thể thức tỉnh \"Arachne\":khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·Vòng mệnh SSR \"Lưới Dệt Vĩnh Hằng\":vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·Vòng mệnh SR \"Guồng Tơ Dệt Mệnh\":vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n2, Các \"tăng thêm hoạt động\" của thể thức tỉnh hoặc vòng mệnh khác nhau được tính theo cách cộng dồn.\n3, Đặc biệt, phần thưởng thách thức lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi các tăng thêm nêu trên.\n\n<Title: Cửa hàng quà tặng nhà hát>\n1, Mỗi lần \"Đổi quà\" sẽ tiêu tốn 750 \"Vé ngồi nhung\", ngẫu nhiên nhận được 5 phần thưởng vật phẩm trong \"Cửa hàng quà tặng nhà hát\".\n2, Phần thưởng vật phẩm trong \"Cửa hàng quà tặng nhà hát\"được chia thành \"Đặc biệt vật phẩm\" và\"Vật phẩm bình thường\", khi đặt lại có thể làm số lượng còn lại của phần thưởng vật phẩm đặc biệt trở về giới hạn, quy tắc cụ thể như sau:\n(1) 5 lần đặt lại đầu tiên: Khi \"Đặc biệt vật phẩm\" không còn số lượng, Người Giữ Gìn có thể chọn đặt lại, sau khi đặt lại sẽ đưa số lượng còn lại của \"Đặc biệt vật phẩm\" và\"Vật phẩm bình thường\" trở về giới hạn; cũng có thể chọn tiếp tục trao đổi, khi \"Vật phẩm bình thường\" cũng không còn số lượng, phải thực hiện đặt lại mới có thể tiếp tục trao đổi.\n(2) Từ lần đặt lại thứ 6 trở đi: Khi \"Vật phẩm bình thường\" không còn số lượng mới có thể thực hiện đặt lại, đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" trở về giới hạn,\"Đặc biệt vật phẩm\" sẽ không còn được đặt lại.\n\n<Title:Thời gian sự kiện>\n1, Từ 9:00 ngày 20 tháng 4 đến 9:00 ngày 18 tháng 5(GMT+8), tất cả nội dung trong tổng quan sự kiện đều có thể tham gia.\n2, Từ 9:00 ngày 18 tháng 5 đến 9:00 ngày 25 tháng 5(GMT+8), chỉ giữ lại \"Cửa hàng quà tặng nhà hát\" và\"Phần thưởng thành tựu\", các nội dung khác đều đã kết thúc không thể tham gia.\n3, Sau 9:00 ngày 25 tháng 5(GMT+8), số lượng \"Vé ngồi nhung\" chưa đổi còn lại sẽ được thu hồi theo tỷ lệ 40 \"Vé hoa hồng vàng\" cho mỗi đổi, xin Người Giữ Gìn chú ý kiểm tra email."
  },
  Activity_126275_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_126365_ActivityName = {
    Text = "Kỷ Hành Mệnh Lũ"
  },
  Activity_126365_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Kỷ Hành Mệnh Lũ\".\n2,\"Kỷ Hành Mệnh Lũ\" mở vĩnh viễn.\n3, Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4, Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Xin Người Giữ Bí Mật cân nhắc chi tiêu hợp lý."
  },
  Activity_126366_ActivityName = {
    Text = "Hồi Tưởng Hành Trình Hiến Lễ·Tinh Thần Thiên V"
  },
  Activity_126366_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_126492_ActivityName = {
    Text = "Tạp Trở Cổ Quốc"
  },
  Activity_126492_ActivityTips = {
    Text = "<Title: Tạp Trở Cổ Quốc>\n·Kỷ Hành giới hạn lần này bao gồm 8 gói quà, trong đó gói quà đầu tiên có thể nhận miễn phí trực tiếp, gói quà thứ 2-8 cần mua \"Tạp Trở Cổ Quốc\" mới có thể nhận.\n·Sau khi mua \"Tạp Trở Cổ Quốc\" có thể nhận ngay phần thưởng gói quà thứ 2; các gói quà tiếp theo cần đợi một khoảng thời gian nhất định mới có thể nhận.\n·Mua \"Tạp Trở Cổ Quốc\" trước 9:00 ngày 26 tháng 1 còn có thể nhận thêm phần thưởng: Avatar chuyên thuộc \"Chân Hình Trong Quạt\",\"Thiệp Mời Của Vô Hình Giả\" ×10! Sau 9:00 ngày 26 tháng 1 mua sẽ không còn nhận được phần thưởng chuyên thuộc giới hạn. \n· Sau khi mua, thời hạn Kỷ Hành giới hạn lần này sẽ trở thành vĩnh viễn, sau khi nhận hết tất cả gói quà thì ngày hôm sau sự kiện sẽ đóng.\n·\"Tạp Trở Cổ Quốc\" có giới hạn thời gian mua, quá hạn sẽ không thể mua được nữa. Xin Người Giữ Bí Mật cân nhắc mua trước 9:00 ngày 23 tháng 2."
  },
  Activity_126492_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_129488_ActivityName = {
    Text = "Tàu hỏa hạnh phúc lao nhanh"
  },
  Activity_129488_ActivityPlot = {
    Text = "Trên tàu, tiếng gầm gào bực bội liên tục vọng ra từ phòng sang trọng.\n \"Salvador, toa thứ ba cần chi viện!\"\n \"Wanda, điều những kẻ địch mà cậu đang khống chế về cuối tàu, chúng đuổi theo rồi!\"\n \"Lake! Đừng tán tỉnh nữa! Mau lại đây đuổi mấy tên ngoài cửa sổ tôi đi!\"\nĐang đau đầu trong khoang hạng sang, bạn hoàn toàn không để ý rằng, một bóng hình nhỏ bé đã lén lút chui vào túi của bạn.\n \"Hí hí, quả nhiên phải thế này mới thú vị.\"\n \"Chụp được hình ảnh không tồi đấy~ Vậy tiếp theo — đến lượt trợ thủ nhỏ\" N \" xuất trận rồi~\""
  },
  Activity_129488_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, Người Giữ Bí Mật có thể nhận phần thưởng giới hạn phong phú thông qua \"Hành Trình Chuyên Liệt\". Sau khi hoạt động kết thúc, phần thưởng trong \"Hành Trình Chuyên Liệt\" sẽ không thể nhận được nữa, xin các Người Giữ Bí Mật hãy nhận phần thưởng giới hạn kịp thời.\n2. Trong thời gian hoạt động, tham gia \"Khởi Hành Liệt Xa\" sẽ nhận được bù đắp cấp độ, quy tắc cụ thể như sau:\n  · Trong đội điều tra, Thể Thức Tỉnh có cấp độ chưa đạt 60 sẽ được bù đắp lên cấp 60 trong thử thách này.\n  · Trong đội điều tra, Thể Thức Tỉnh có cấp kỹ năng chưa đạt cấp 5 sẽ được bù đắp lên cấp 5 trong thử thách này.\n  · Trong đội điều tra, Thể Thức Tỉnh có \"Điềm Báo Điên Cuồng\" chưa đạt cấp 6 sẽ được bù đắp lên cấp 6 trong thử thách này.\n  · Trong đội điều tra, Thể Thức Tỉnh có \"Linh Tố Thích Tính\" chưa đạt cấp 5 sẽ được bù đắp lên cấp 5 trong thử thách này.\n  · Nếu cấp độ Người Giữ Bí Mật chưa đạt cấp 60, trong thử thách này sẽ được bù đắp lên cấp 60.\n\n<Title:Hồ Sơ Đặc Phái>\n1. Trong thời gian hoạt động, \"Hồ Sơ Đặc Phái: Chuyến Tàu Đến Lễ Kỳ Tuế\" sẽ được mở miễn phí.\n2. Sau khi hoạt động kết thúc, tiến độ điều tra của \"Hồ Sơ Đặc Phái: Chuyến Tàu Đến Lễ Kỳ Tuế\" sẽ được giữ lại. Nếu trong thời gian hoạt động chưa mở khóa \"Hồ Sơ Đặc Phái: Chuyến Tàu Đến Lễ Kỳ Tuế\", sau khi hoạt động kết thúc vẫn có thể tiêu hao \"Khởi Điểm Hiện Thực\" ×7 để mở khóa.\n3. Dù có tham gia trong thời gian hoạt động hay không, sau khi hoàn thành \"Hồ Sơ Đặc Phái: Chuyến Tàu Đến Lễ Kỳ Tuế\" đều có thể nhận được \"Chìa Khóa Lệnh: Hoa Lửa Cuối Năm\".\n\n<Title:Chuyên Liệt Hoan Lạc Phi Tốc>\n1. \"Chuyên Liệt Hoan Lạc Phi Tốc\" là chế độ thử thách liên tục sử dụng quy tắc \"Tinh Thần Thiên\". Người Giữ Bí Mật sẽ liên tục thử thách nhiều Boss cuối cùng đã xuất hiện trong các hành động điều tra giữa những cuộc chạm trán ngẫu nhiên đa dạng!\n2. Trong lối chơi, giới hạn sở hữu Tạo Vật tối đa có thể nâng lên 36 cái.\n3. Trong quá trình thử thách, có thể đồng thời sở hữu và cường hóa 3 loại hiệu ứng \"Cộng Hưởng\" mạnh mẽ trong hành động điều tra.\n4. Mỗi lần sử dụng 1 Thể Linh Tri Khẩn Cấp sẽ giảm 20% \"Điểm Quý Khách\" nhận được trong thử thách này.\n5. Hỗ trợ thoát giữa chừng và giữ lại tiến độ, nhưng trạng thái đội hình sẽ không đồng bộ cập nhật theo thay đổi bồi dưỡng bên ngoài. Tiến độ được giữ tối đa 7 ngày kể từ lần thử thách trước đó, nếu trong thời gian giữ lại không tiếp tục thử thách thì sẽ được coi là từ bỏ thử thách, tiến độ không còn được giữ lại.\n\n<Title:Danh Sách Quý Khách>\n1. Trong thời gian hoạt động, hồ sơ trong \"Danh Sách Quý Khách\" sẽ được giữ lại, sau khi hoạt động kết thúc sẽ được đặt lại theo chu kỳ hoạt động Học Viện.\n2. \"Danh Sách Quý Khách\" sẽ ghi nhận những Người Giữ Bí Mật có thành tích thử thách xuất sắc. Trong mỗi kỳ hoạt động Học Viện, Người Giữ Bí Mật thử thách 1 lần và thành công nhận được \"Điểm Quý Khách\" sẽ được ghi vào \"Danh Sách Quý Khách\".\n3. Xếp hạng \"Danh Sách Quý Khách\" sẽ dựa trên \"Điểm Quý Khách\" cao nhất nhận được trong một lần thử thách và \"Số Lượt\" ít nhất đã sử dụng, có thể thử thách lại để nâng cao xếp hạng.\n\n<Title:Thời gian hoạt động>\n1. 9 tháng 2 9:00 - 9 tháng 3 9:00 (GMT+8), tất cả nội dung hoạt động đều có thể tham gia.\n2. Sau 9:00 ngày 9 tháng 3 (GMT+8), hoạt động sẽ được lưu trữ vào \"Hành Lang Ký Ức\", phần thưởng trong \"Hành Trình Chuyên Liệt\" sẽ không thể nhận được nữa."
  },
  Activity_129488_BannerText = {
    Text = "Sự kiện lối chơi đặc biệt hoàn toàn mới khai mở!"
  },
  Activity_129508_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_129509_ActivityName = {
    Text = "Ánh sáng đầu năm"
  },
  Activity_129509_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Người Giữ Bí Mật mỗi ngày sau khi đăng nhập có thể nhận thưởng trong \"Ánh sáng đầu năm\".\n2, Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_129509_BannerText = {
    Text = "Điểm danh nhận Ngân Tâm và nhiều phần thưởng"
  },
  Activity_129705_ActivityName = {
    Text = "Chúa Tể Bạo Viêm"
  },
  Activity_129705_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Chúa Tể Bạo Viêm\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Caligula để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_129706_ActivityName = {
    Text = "Giám Mục Nhân Ái"
  },
  Activity_129706_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Giám Mục Nhân Ái\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Salvador để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_130174_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_130175_ActivityName = {
    Text = "Tân Sinh Đảo Ngược"
  },
  Activity_130175_ActivityPlot = {
    Text = "Thế giới thật quá cô liêu, thế giới thật quá hoang vu, xin hãy lắng nghe, xin hãy chứng kiến.\nHuyết nhục gào thét chờ đợi trong sự tĩnh lặng dài lâu, chờ đợi bồ công anh nở rộ giữa sa mạc.\nRồi nó sẽ được lấp đầy bởi tình yêu tỏa sáng huy hoàng, một lần nữa được tái sinh."
  },
  Activity_130175_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện tại chỉ có thể tham gia \"Vườn Bồ Công Anh\""
  },
  Activity_130175_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ hoạt động \"Phấn Vảy Trắng Tinh\"\"Phấn Vảy Đỏ\"\"Phấn Vảy Diệu Quang\" thông qua gameplay giới hạn thời gian \"Ghi Chép Trong Phòng Tối\" và \"Phần thưởng thành tựu\", đồng thời đổi hàng hóa tại \"Vườn Bồ Công Anh\", bao gồm vòng mệnh SR giới hạn hoạt động \"Cổ Tích Trong Bùn Lầy\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v. v.\n2, Trong thời gian hoạt động, \"Kết nối đa chiều: Mầm Ái Vùi Sâu Trong Quên Lãng\"được mở khóa miễn phí giới hạn thời gian, hoàn thành thành tựu hoạt động còn có thể nhận được avatar giới hạn hoạt động \"Tên của chìa khóa bạc: Saya\"!\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 30 tháng 5 đến 9:00 ngày 24 tháng 8(GMT+8), tất cả các gameplay hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 24 tháng 8 đến 9:00 ngày 31 tháng 8(GMT+8), chỉ có thể tham gia \"Vườn Bồ Công Anh\" và phần thưởng thành tựu.\n\n<Title:Ghi Chép Trong Phòng Tối>\n1,\"Ghi Chép Trong Phòng Tối\" bao gồm 7 màn chơi, mỗi ngày tự động mở 1 màn.\n2, Mỗi lần thử thách sẽ tiêu hao \"Menophin\" × 120, thử thách thành công sẽ nhận được tiền tệ hoạt động.\n3, Sau khi hoàn thành màn chơi, mở khóa chức năng \"Tái hiện\" của màn chơi đó. Lưu ý: Khi sử dụng chức năng \"Tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng hỗ trợ chiến đấu của hội đồng môn để giúp bạn vượt qua màn chơi dễ dàng hơn.\n\n<Title: Vườn Bồ Công Anh>\n1,\"Vườn Bồ Công Anh\" có tổng cộng ba cửa hàng, thời gian mở như sau:\n·\"Vườn Ươm Giống\": Mở lúc 9 giờ ngày 30 tháng 5.\n·\"Vườn Sinh Trưởng\": Mở lúc 9 giờ ngày 31 tháng 5.\n·\"Vườn Nở Rộ\": Mở lúc 9 giờ ngày 1 tháng 6.\n2, Mỗi lần trao đổi sẽ tiêu hao \"Phấn Vảy Trắng Tinh\"/\"Phấn Vảy Đỏ\"/\"Phấn Vảy Diệu Quang\" × 750, ngẫu nhiên nhận được năm phần thưởng vật phẩm trong \"Vườn Bồ Công Anh\".\n3, Phần thưởng vật phẩm của mỗi \"Vườn Bồ Công Anh\"được chia thành hai loại: \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\", khi đặt lại có thể khôi phục số lượng còn lại của đặc biệt vật phẩm về giới hạn trên, quy tắc cụ thể như sau:\n(1) 2 lần đặt lại đầu tiên: Khi \"Đặc biệt vật phẩm\" không còn số lượng, Người Giữ Gìn có thể chọn đặt lại, sau khi đặt lại sẽ khôi phục số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về giới hạn trên; cũng có thể chọn tiếp tục trao đổi, khi \"Vật phẩm bình thường\" cũng không còn số lượng, phải tiến hành đặt lại mới có thể tiếp tục trao đổi.\n(2) Từ lần đặt lại thứ 3 trở đi: Chỉ có thể đặt lại khi \"Vật phẩm bình thường\" không còn số lượng, việc đặt lại sẽ khôi phục số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn trên, \"Đặc biệt vật phẩm\" không còn được đặt lại.\n\n<Title:Tăng thưởng hoạt động>\n1, Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu đưa vào trận) có thể nhận được tăng thưởng bổ sung cho lượt rơi của ba loại tiền tệ hoạt động trong phần thưởng nhiệm vụ màn chơi \"Ghi Chép Trong Phòng Tối\":\n·Thể thức tỉnh \"Saya\": khởi linh 0/1/2/3 trở lên, tăng thưởng 20%/30%/40%/50%.\n·Vòng mệnh SSR \"Nguyện Thế Hóa Hương Hoa\": Vị trí chồng 0/1/2/3 trở lên, tăng thưởng 20%/30%/40%/50%.\n·Vòng mệnh SR \"Cổ Tích Trong Bùn Lầy\": Vị trí chồng 0/1/2/3 trở lên, tăng thưởng 20%/30%/40%/50%.\n2, Nhiều \"Tăng thưởng hoạt động\" có thể cộng dồn tính toán. \n3, Lưu ý, phần thưởng thử thách thông quan lần đầu ở độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"Tăng thưởng hoạt động\".\n\n<Title:Kết nối đa chiều>\n1, Trong thời gian hoạt động, \"Kết nối đa chiều: Mầm Ái Vùi Sâu Trong Quên Lãng\" có thể mở khóa miễn phí.\n2, Sau khi hoạt động kết thúc, tiến độ điều tra sẽ được giữ lại, các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động vẫn có thể hoàn thành sau hoạt động và nhận phần thưởng tương ứng. Nếu chưa mở khóa trong thời gian hoạt động, sau khi hoạt động kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" × 3 để mở khóa.\n3, Dù trong hay ngoài thời gian hoạt động, hoàn thành \"Kết nối đa chiều: Mầm Ái Vùi Sâu Trong Quên Lãng\"đều có thể nhận được \"Mật lệnh: Vì Một Thế Giới Mới\"."
  },
  Activity_130175_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_130176_ActivityName = {
    Text = "Nhụy Nở Tình Yêu"
  },
  Activity_130176_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian mở\"Nhụy Nở Tình Yêu\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống thiết lập sẵn bao gồm Saya, trải nghiệm không giới hạn số lần tại màn chơi chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi đạt được thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_130408_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_130408_ActivityPlot = {
    Text = "Sau khi mua, \"Saya\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_130409_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_130409_ActivityPlot = {
    Text = "Sau khi mua, \"Saya\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_130921_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_130922_ActivityName = {Text = "Vortex"},
  Activity_130922_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Xoáy Nước\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Moss để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_130923_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_130923_ActivityPlot = {
    Text = "Sau khi mua, \"Moss\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_130924_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_130924_ActivityPlot = {
    Text = "Sau khi mua, \"Moss\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_130925_ActivityName = {
    Text = "Gọi của Mersekses"
  },
  Activity_130925_ActivityPlot = {
    Text = "Ở sâu thẳm đại dương, vortex đang tiêu thụ mọi thứ. \nQuỷ dữ dưới Merscus mở ra cái miệng khổng lồ, mời gọi bình đẳng tất cả các sinh linh đến gần. \nNó xoay tròn ngày này qua ngày khác, gào thét một lần lại một lần, gọi tên người định mệnh cuối cùng sẽ đến. \nHãy đến đi, hãy đến đi, \"cỏ nước\" sẽ vướng víu bạn, \"đá ngầm\" sẽ đồng hành cùng bạn, trong đáy biển tối tăm, bạn đã định sẵn phải múa cùng tai họa. \nVà tai họa, cũng sẽ đáp lại lời cầu xin cuối cùng của bạn. \nChào mừng trở về nhà, người định mệnh không thể lựa chọn."
  },
  Activity_130925_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Kho Báu Mosk\""
  },
  Activity_130925_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thông qua Hoạt động gameplay giới hạn thời gian \"Mosk và biển\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ hoạt động \"ốc biển số một\", \"ốc biển số hai\", \"ốc biển số ba\", \"ốc biển số một\", \"ốc biển số hai\", \"ốc biển số ba\" có thể dùng để mua vật phẩm trong \"Kho báu của Mosk\", bao gồm vòng mệnh SR Giới hạn hoạt động \"điên rồ bị giam cầm\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v.v.\n2. Trong thời gian hoạt động, \"duy thức tiềm hành: Đắm Chìm\" mở khóa miễn phí có giới hạn thời gian, hoàn thành thành tựu hoạt động còn có thể nhận avatar Giới hạn hoạt động \"Tên của chìa khóa bạc: Mosk\"!\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 9 tháng 3 - 9:00 ngày 6 tháng 4 (GMT+8), có thể tham gia tất cả Hoạt động gameplay.\n2. 9:00 ngày 6 tháng 4 - 9:00 ngày 13 tháng 4 (GMT+8), chỉ có thể tham gia \"Kho báu của Mosk\" và phần thưởng thành tựu.\n\n<Title:Mosk và biển>\n1. \"Mosk và biển\" bao gồm 7 Màn chơi, mỗi 1 ngày tự động mở 1 Màn chơi.\n2. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền tệ hoạt động.\n3. Sau khi Hoàn thành Màn chơi, sẽ mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn vượt ải dễ dàng hơn.\n\n<Title: Kho báu của Mosk>\n1. \"Kho báu của Mosk\" có tổng cộng 3 cửa hàng, thời gian mở như sau:\n·\"Rương kho báu số một\": Mở lúc 9:00 ngày 9 tháng 3.\n·\"Rương kho báu số hai\": Mở lúc 9:00 ngày 10 tháng 3.\n·\"Rương kho báu số ba\": Mở lúc 9:00 ngày 11 tháng 3.\n2. Mỗi lần đổi sẽ tiêu hao \"ốc biển số một\"/\"ốc biển số hai\"/\"ốc biển số ba\" × 750, ngẫu nhiên nhận được 5 phần thưởng vật phẩm trong \"Kho báu của Mosk\".\n3. Phần thưởng vật phẩm của mỗi \"Kho báu của Mosk\" được chia làm 2 loại: \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\". Khi đặt lại có thể khiến số lượng còn lại của phần thưởng Đặc biệt vật phẩm được đặt lại về giới hạn tối đa, quy tắc cụ thể như sau:\n(1) 2 lần đặt lại đầu: Khi \"Đặc biệt vật phẩm\" không còn số lượng dư, người giữ bí mật có thể chọn đặt lại, sau khi đặt lại sẽ đưa số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về giới hạn tối đa; cũng có thể chọn tiếp tục đổi, khi \"Vật phẩm bình thường\" cũng hết số lượng, phải tiến hành đặt lại mới có thể tiếp tục đổi.\n(2) Bắt đầu từ lần đặt lại thứ 3: Chỉ khi \"Vật phẩm bình thường\" không còn số lượng mới có thể tiến hành đặt lại, đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn tối đa, \"Đặc biệt vật phẩm\" sẽ không đặt lại nữa.\n\n<Title:Tăng thưởng hoạt động>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu xuất trận) có thể giúp \"ốc biển số một\", \"ốc biển số hai\", \"ốc biển số ba\" trong phần thưởng nhiệm vụ Màn chơi \"Kho báu của Mosk\" nhận thêm tăng tỷ lệ rơi, cụ thể như sau:\n·Thể thức tỉnh \"Mosk\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·SSR vòng mệnh \"Vườn địa đàng xa xôi\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·SR vòng mệnh \"điên rồ bị giam cầm\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n2. Tăng thưởng hoạt động của các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được kết toán theo phương thức cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của tăng thưởng hoạt động.\n\n<Title:duy thức tiềm hành>\n1. Trong thời gian hoạt động, \"duy thức tiềm hành: Đắm Chìm\" có thể mở khóa miễn phí.\n2. Sau khi hoạt động kết thúc, tiến độ Điều tra sự kiện của \"duy thức tiềm hành: Đắm Chìm\" sẽ được Giữ lại, hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian hoạt động cũng có thể nhận phần thưởng điều tra như trong thời gian hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"duy thức tiềm hành: Đắm Chìm\", sau khi hoạt động kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" × 3 để mở khóa.\n4. Dù có trong thời gian hoạt động hay không, sau khi Hoàn thành \"duy thức tiềm hành: Đắm Chìm\" đều có thể nhận được \"Mật lệnh: Sự trong sáng của cái chết đuối\"."
  },
  Activity_130925_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_131090_ActivityName = {
    Text = "Bữa tiệc cháy rực·Tái hiện"
  },
  Activity_131090_ActivityPlot = {
    Text = "Isara U, thành phố trong hồ, được cho là quê hương của Vanda. \nLần này, bạn sẽ đi qua cánh cửa giấc mơ, đến với những ngọn tháp cổ xưa với vô số chiếc chuông reo vang…"
  },
  Activity_131090_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"hòm báu kỳ diệu của Vanda\""
  },
  Activity_131090_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thông qua lối chơi giới hạn thời gian \"Bữa tiệc bừng cháy\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ sự kiện \"Xương cẳng chân nguyên bản\", \"Amónito lá tròn\", \"Di tích xoắn ốc\". Tiền tệ sự kiện có thể dùng mua hàng trong \"hòm báu kỳ diệu của Wanda\", bao gồm vòng mệnh SR giới hạn sự kiện \"Ánh mắt của Isarau\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v.v.\n2. Trong thời gian hoạt động, \"duy thức tiềm hành: Bữa tiệc bừng cháy\" sẽ mở khóa miễn phí có hạn giờ, hoàn thành thành tựu hoạt động còn có thể nhận ảnh đại diện giới hạn sự kiện \"Tên của chìa khóa bạc: Vanda\"!\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 23 tháng 3 - 9:00 ngày 20 tháng 4 (GMT+8), có thể tham gia tất cả hoạt động gameplay.\n2. 9:00 ngày 20 tháng 4 - 9:00 ngày 27 tháng 4 (GMT+8), chỉ có thể tham gia \"hòm báu kỳ diệu của Wanda\" và nhận phần thưởng thành tựu.\n\n<Title:Thành phố trong hồ>\n1. \"Thành phố trong hồ\" có 7 Màn chơi, mỗi ngày sẽ tự động mở 1 màn.\n2. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền tệ sự kiện.\n3. Sau khi Hoàn thành Màn chơi, sẽ mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên và \"Cộng hưởng: Lệnh bí mật\" để giúp bạn vượt qua màn chơi dễ dàng hơn.\n\n<Title:Tăng thưởng kỳ trân>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể giúp tiền tệ sự kiện trong phần thưởng nhiệm vụ Màn chơi \"Thành phố trong hồ\" nhận thêm tỷ lệ rơi, mức tăng cụ thể như sau:\n· Thể thức tỉnh \"Vanda\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n· vòng mệnh SSR \"Sắc lệch nữ hoàng\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n· vòng mệnh SR \"Ánh mắt của Isarau\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n2. \"Tăng thưởng kỳ trân\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau được tính theo phương thức cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Tăng thưởng kỳ trân\".\n\n<Title:Cộng hưởng: Lệnh bí mật>\n1. Người giữ bí mật có thể nhận được \"Trái tim hưởng lạc\" thông qua việc hoàn thành thành tựu hoạt động.\n2. Tiêu hao \"Trái tim hưởng lạc\" để kích hoạt \"Cộng hưởng: Lệnh bí mật\", có thể giúp người giữ bí mật trở nên mạnh hơn trong \"Thành phố trong hồ\", khiêu chiến dễ dàng hơn; cũng có thể giúp người giữ bí mật nhận thêm tiền tệ sự kiện khi Hoàn thành màn chơi.\n\n<Title:duy thức tiềm hành>\n1. Trong thời gian hoạt động, có thể mở khóa miễn phí \"Bữa tiệc bừng cháy\".\n2. Sau khi hoạt động kết thúc, tiến độ Điều tra sự kiện của \"Bữa tiệc bừng cháy\" sẽ được Giữ lại, sau khi hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian hoạt động vẫn có thể nhận phần thưởng điều tra giống như trong thời gian hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"Bữa tiệc bừng cháy\", sau khi hoạt động kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" ×3 để mở khóa.\n4. Bất kể có trong thời gian hoạt động hay không, sau khi Hoàn thành \"Bữa tiệc bừng cháy\" đều có thể nhận được \"Mật lệnh: Tiệc Thối Rữa\".\n\n<Title:Đền bù mở lại>\n1. Người giữ bí mật đã mở khóa \"duy thức tiềm hành: Bữa tiệc bừng cháy\" trước đó, khi mở khóa lại trong thời gian hoạt động mở lại lần này sẽ nhận được đền bù \"Xương cẳng chân nguyên bản\" ×300.\n2. Người giữ bí mật đã nhận ảnh đại diện giới hạn sự kiện \"Tên của chìa khóa bạc: Vanda\" trước đó, khi nhận lại sẽ tự động chuyển đổi thành \"Lời mời của Người Vô Hình\" × 1.\n3. Người giữ bí mật đã nhận nguyên liệu kích hoạt cộng hưởng \"Trái tim hưởng lạc\" trước đó, mỗi 1 \"Trái tim hưởng lạc\" dư thừa nhận được sẽ tự động chuyển đổi thành \"Vé hoa hồng vàng\" ×5000.\n"
  },
  Activity_131090_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_131091_ActivityName = {
    Text = "Tiệc Đám Đốt"
  },
  Activity_131370_ActivityName = {
    Text = "Người Chiến Thắng May Mắn"
  },
  Activity_131370_ActivityTips = {
    Text = "<Title:Quy tắc sự kiện>\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ kỷ hành chỉ định, có thể nhận phần thưởng tại \"Người Chiến Thắng May Mắn\".\n2,\"Người Chiến Thắng May Mắn\" sẽ kết thúc vào 9:00 ngày 6 tháng 4.\n3, Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4, Lưu ý: \"Kỷ Hành Cao Cấp\"được mở khóa trong sự kiện này chỉ có hiệu lực trong sự kiện này. Xin Người Giữ Bí Mật cân nhắc chi tiêu hợp lý."
  },
  Activity_131370_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_131849_ActivityName = {
    Text = "Ký Ức Vĩnh Hằng"
  },
  Activity_131849_ActivityTips = {
    Text = "<Title: Ký Ức Vĩnh Hằng>\n·Kỷ Hành giới hạn lần này bao gồm 8 gói quà, trong đó gói quà đầu tiên có thể nhận miễn phí trực tiếp, gói quà thứ 2-8 cần mua \"Ký Ức Vĩnh Hằng\" mới có thể nhận.\n·Sau khi mua \"Ký Ức Vĩnh Hằng\" có thể nhận ngay phần thưởng gói quà thứ 2; các gói quà tiếp theo cần đợi một khoảng thời gian nhất định mới có thể nhận.\n·Mua \"Ký Ức Vĩnh Hằng\" trước 9:00 ngày 30 tháng 5 còn có thể nhận thêm phần thưởng: Avatar chuyên thuộc \"Cuộc Săn Vui Vẻ\",\"Thiệp Mời Của Kẻ Vô Hình\" ×10! Mua sau 9:00 ngày 30 tháng 5 sẽ không còn nhận được phần thưởng chuyên thuộc giới hạn.\n·\"Ký Ức Vĩnh Hằng\" có giới hạn thời gian mua, quá hạn sẽ không thể mua được nữa. Xin Người Giữ Bí Mật cân nhắc mua trước 9:00 ngày 29 tháng 6."
  },
  Activity_131849_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_132331_ActivityName = {
    Text = "Hồng Phu Nhân"
  },
  Activity_132331_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Hồng Phu Nhân\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"Soreil\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_132332_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_132333_ActivityName = {
    Text = "Phục hồi Thần Vương"
  },
  Activity_132333_ActivityPlot = {
    Text = "Trong lời cầu nguyện khao khát vô tận, Ngài ngắn ngủi hồi tỉnh từ giấc ngủ dài dằng dặc, dành cho thế giới nhàm chán này một ánh nhìn chân thực. \nTrong sức sống vĩnh hằng, ánh nhìn ấy thật quá đỗi ngắn ngủi."
  },
  Activity_132333_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Biển sâu Giác tri\""
  },
  Activity_132333_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thông qua lối chơi giới hạn thời gian \"Nhìn chằm chằm biển sâu\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ sự kiện \"Ý nghĩ mệt mỏi\", \"Nghĩ suy buồn bã\", \"Niềm vui suy nghĩ\". Tiền tệ sự kiện có thể dùng mua hàng trong \"Abyss của Biển Tri giác\", bao gồm vòng mệnh SR giới hạn sự kiện \"Ngai đá xanh\", Lõi Lưu Minh, Hạt Nhân Sạch Will, Phân mảnh đá hiền, Tinh thể mịn, v.v.\n2. Trong thời gian hoạt động, hoàn thành thành tựu hoạt động còn có thể nhận ảnh đại diện giới hạn sự kiện \"Tên của chìa khóa bạc: tulô\", vòng mệnh SR giới hạn sự kiện \"Ngai đá xanh\", bạc tâm và lượng lớn tiền tệ sự kiện!\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 6 tháng 4 - 9:00 ngày 4 tháng 5 (GMT+8), có thể tham gia tất cả hoạt động gameplay.\n2. 9:00 ngày 4 tháng 5 - 9:00 ngày 11 tháng 5 (GMT+8), chỉ có thể tham gia \"Abyss của Biển Tri giác\" và nhận phần thưởng thành tựu.\n\n<Title:Nhìn chằm chằm biển sâu>\n1. \"Nhìn chằm chằm biển sâu\" có 5 Màn chơi, mỗi 2 ngày sẽ tự động mở 1 màn.\n2. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền tệ sự kiện.\n3. Sau khi Hoàn thành Màn chơi, sẽ mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn vượt qua màn chơi dễ dàng hơn.\n\n<Title:Tăng thưởng suy nghĩ>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể giúp tiền tệ sự kiện trong phần thưởng nhiệm vụ Màn chơi \"Nhìn chằm chằm biển sâu\" nhận thêm tỷ lệ rơi, mức tăng cụ thể như sau:\n· Thể thức tỉnh \"tulô\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n· vòng mệnh SSR \"Ngợi ca Thần Vương\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n· vòng mệnh SR \"Ngai đá xanh\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n2. \"Tăng thưởng suy nghĩ\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau được tính theo phương thức cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Tăng thưởng suy nghĩ\".\n\n<Title: Abyss của Biển Tri giác>\n1. \"Abyss của Biển Tri giác\" chỉ mở trong khoảng thời gian từ 9:00 ngày 6 tháng 4 - 9:00 ngày 11 tháng 5 (GMT+8).\n2. Sau 9:00 ngày 11 tháng 5 (GMT+8), \"Ý nghĩ mệt mỏi\", \"Nghĩ suy buồn bã\", \"Niềm vui suy nghĩ\" chưa đổi còn lại sẽ được thu hồi theo tỷ lệ mỗi cái đổi lấy \"Vé hoa hồng vàng\" × 40, người giữ bí mật vui lòng kiểm tra thư.\n\n<Title:duy thức tiềm hành>\n1. Trong thời gian hoạt động, có thể mở khóa miễn phí \"duy thức tiềm hành: Ngày đăng quang\".\n2. Sau khi hoạt động kết thúc, tiến độ Điều tra sự kiện của \"duy thức tiềm hành: Ngày đăng quang\" sẽ được Giữ lại, sau khi hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian hoạt động vẫn có thể nhận phần thưởng điều tra giống như trong thời gian hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"duy thức tiềm hành: Ngày đăng quang\", sau khi hoạt động kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" ×3 để mở khóa.\n4. Bất kể có trong thời gian hoạt động hay không, sau khi Hoàn thành \"duy thức tiềm hành: Ngày đăng quang\" đều có thể nhận được \"Mật lệnh: Bảo hộ của các ngôi sao\".\n\n<Title:Đền bù mở lại>\n1. Người giữ bí mật đã mở khóa \"duy thức tiềm hành: Ngày đăng quang\" trước đó, khi mở khóa lại trong thời gian hoạt động mở lại lần này sẽ nhận được đền bù \"Ý nghĩ mệt mỏi\" ×300.\n2. Người giữ bí mật đã nhận ảnh đại diện giới hạn sự kiện \"Tên của chìa khóa bạc: tulô\" trước đó, khi nhận lại sẽ tự động chuyển đổi thành \"Lời mời của Người Vô Hình\" ×1."
  },
  Activity_132333_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_132334_ActivityName = {
    Text = "Chúa Tể Trầm Ngủ"
  },
  Activity_132334_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Chúa Tể Ngủ Say\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"Thulu\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_132688_ActivityName = {
    Text = "Di Chuyển Thông Tin"
  },
  Activity_132688_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n 1, Sau khi Người Giữ Gìn hoàn thành nhiệm vụ chỉ định trong hoạt động, có thể nhận \"Lõi Lưu Minh\", ảnh đại diện giới hạn hoạt động \"Wenkel·Thiết bị đầu cuối lớn\", \"Erika·Thiết bị đầu cuối di động\" và \"Bộ sưu tập tem thư: Người giữ gìn\", cùng với trang phục ảo 1 sao mới \"Nốtira·Tiếng vang ren\", \"Hiro·Khoảnh khắc phá vỡ\" và các phần thưởng giới hạn hoạt động khác! \n 2, Hoạt động này mở vĩnh viễn. Sau khi hoàn thành tất cả nhiệm vụ trong hoạt động và nhận hết phần thưởng, hoạt động sẽ kết thúc và không còn hiển thị sau 9:00(GMT+8) ngày hôm sau.\n 3, Nếu trước đây đã hoàn thành nhiệm vụ \"Đăng nhập bằng thiết bị PC\" hoặc \"Đăng nhập bằng thiết bị di động\" trong tính năng phần thưởng đăng nhập, thì tại đây sẽ không được tính là hoàn thành lại."
  },
  Activity_132908_ActivityName = {
    Text = "Văn bản tạm thời"
  },
  Activity_132908_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ kỷ hành chỉ định, có thể nhận phần thưởng tại \"Văn Bản Tạm Thời\".\n2, Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n3,\"Kỷ Hành Cao Cấp\" lần này có giới hạn thời gian mua, quá hạn sẽ không thể mua được nữa. Xin Người Giữ Bí Mật cân nhắc mua trước 9:00 ngày 20 tháng 5.\n6, Lưu ý: \"Kỷ Hành Cao Cấp\"được mở khóa trong sự kiện này chỉ có hiệu lực trong sự kiện này. Xin Người Giữ Bí Mật cân nhắc chi tiêu hợp lý."
  },
  Activity_132908_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_132934_ActivityName = {
    Text = "Câu Vẫn Táng Thịnh"
  },
  Activity_132934_ActivityTips = {
    Text = "<Title:Giới thiệu>\n·Trong thời gian sự kiện, Người Giữ Bí Mật sau khi hoàn thành mục tiêu chỉ định có thể nhận phần thưởng tương ứng trong \"Câu Vẫn Táng Thịnh\"."
  },
  Activity_132934_BannerText = {
    Text = "Nhận miễn phí Huyễn Y!"
  },
  Activity_133271_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_133272_ActivityName = {
    Text = "Cuộc Chinh Phục Vĩ Đại · Tái Bản"
  },
  Activity_133272_ActivityPlot = {
    Text = "Một thời đại vĩ đại có thể cuối cùng sẽ biến mất, nhưng ý chí của những người chiến đấu vĩ đại sẽ không bao giờ tắt. \nTấm bia không thể chôn vùi họ, xích không thể khuất phục họ. \nKhi con đường mới xuất hiện, bữa tiệc thịt nướng thơm ngon ở cuối con đường chinh phục gọi mời, các chiến binh xông lên, thu thập chiến lợi phẩm vinh quang. \nHãy để chúng ta ca hát vì sự can đảm bất diệt, cho đế chế thiêng liêng này! \nRome! Rome!"
  },
  Activity_133272_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện tại chỉ có thể tham gia \"Dâng hiến cống phẩm\""
  },
  Activity_133272_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1. Trong thời gian sự kiện, Người Giữ Bí Mật có thể thu thập tiền tệ sự kiện \"Thịt Nướng Leo Ngon Lành\" thông qua lối chơi giới hạn \"Cuộc Săn Mồi Thần Thánh\". \"Thịt Nướng Leo Ngon Lành\" có thể dùng để mua hàng hóa trong \"Dâng Cống Phẩm\", bao gồm Lõi Lưu Minh, Lõi Vô Cấu, v.v.\n2. Trong thời gian sự kiện, \"Dị Mộng Thị Giới: Ký Sự Chinh Phục Nhà Bếp\" được mở khóa miễn phí giới hạn thời gian.\n\n<Title:Thời gian sự kiện>\n1. 4 tháng 5, 9:00 - 18 tháng 5, 9:00 (GMT+8), tất cả lối chơi sự kiện đều có thể tham gia.\n2. 18 tháng 5, 9:00 - 25 tháng 5, 9:00 (GMT+8), chỉ có thể tham gia \"Dâng Cống Phẩm\" và Phần thưởng thành tựu.\n\n<Title:Cuộc Săn Mồi Thần Thánh>\n1. \"Cuộc Săn Mồi Thần Thánh\" bao gồm 5 màn chơi, mỗi 2 ngày tự động mở 1 màn.\n2. Mỗi lần thử thách sẽ tiêu hao \"Linh Phê Peptide\" × 120, thử thách thành công sẽ nhận được tiền tệ sự kiện.\n3. Sau khi vượt qua màn chơi, mở khóa chức năng \"Tái Hiện\" của màn đó. Lưu ý: Khi sử dụng chức năng \"Tái Hiện\", không thể nhận được Tỷ Lệ Đồng Điệu.\n4. Có thể sử dụng trợ chiến Hội Cựu Sinh Viên để giúp bạn vượt ải dễ dàng hơn.\n\n<Title: Dâng Cống Phẩm>\nTrong cửa hàng \"Dâng Cống Phẩm\" có thể sử dụng tiền tệ sự kiện \"Thịt Nướng Leo Ngon Lành\" để chọn hàng hóa mua trực tiếp.\n\n<Title:Dị Mộng Thị Giới>\n1. Trong thời gian sự kiện, \"Dị Mộng Thị Giới: Ký Sự Chinh Phục Nhà Bếp\" có thể mở khóa miễn phí.\n2. Sau khi sự kiện kết thúc, tiến độ điều tra của \"Dị Mộng Thị Giới: Ký Sự Chinh Phục Nhà Bếp\" sẽ được giữ lại, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian sự kiện vẫn có thể nhận được phần thưởng điều tra giống như trong thời gian sự kiện. Nếu trong thời gian sự kiện chưa mở khóa \"Dị Mộng Thị Giới: Ký Sự Chinh Phục Nhà Bếp\", sau khi sự kiện kết thúc vẫn có thể tiêu hao \"Khởi Điểm Hiện Thực\" ×7 để mở khóa.\n3. Bất kể có trong thời gian sự kiện hay không, sau khi vượt qua \"Dị Mộng Thị Giới: Ký Sự Chinh Phục Nhà Bếp\" đều có thể nhận được \"Chìa Lệnh: Quyết Tâm Săn Mồi\"."
  },
  Activity_133272_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_133301_ActivityName = {
    Text = "Phong Đan Trà Vận"
  },
  Activity_133301_ActivityTips = {
    Text = "<Title:Quy tắc sự kiện>\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành chỉ định, có thể nhận thưởng trong \"Hương Trà Phong Đan\".\n2,\"Hương Trà Phong Đan\" sẽ kết thúc vào lúc 9:00 ngày 18 tháng 5.\n3, Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4, Lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong sự kiện này chỉ có hiệu lực trong sự kiện này. Người Giữ Bí Mật vui lòng cân nhắc chi tiêu hợp lý."
  },
  Activity_133301_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_134393_ActivityName = {
    Text = "Gửi Muôn Vì Sao"
  },
  Activity_134393_ActivityPlot = {
    Text = "Đăng nhập hàng ngày có thể nhận Vòng Mệnh SSR kỷ niệm giới hạn \"Gửi Quần Tinh\", tổng cộng có thể nhận 16 cái!"
  },
  Activity_134393_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động, mỗi ngày sau khi đăng nhập, Người Giữ Bí Mật có thể nhận Vòng Mệnh SSR kỷ niệm giới hạn \"Gửi Quần Tinh\" trong sự kiện \"Gửi Quần Tinh\", tổng cộng có thể nhận 16 lần.\n·Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng đăng nhập trong ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_134393_BannerText = {
    Text = "Nhận miễn phí Mệnh Luân SSR giới hạn"
  },
  Activity_138582_ActivityName = {
    Text = "Anh Đình Trà Hội"
  },
  Activity_138582_ActivityTips = {
    Text = "<Title:Quy tắc sự kiện>\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành chỉ định, có thể nhận thưởng trong \"Tiệc Trà Anh Đình\".\n2,\"Tiệc Trà Anh Đình\" sẽ kết thúc vào lúc 09:00 ngày 15 tháng 6.\n3, Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4, Lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong sự kiện này chỉ có hiệu lực trong sự kiện này. Người Giữ Bí Mật vui lòng cân nhắc chi tiêu hợp lý."
  },
  Activity_138582_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_139116_ActivityName = {
    Text = "Cuộc Gặp Gỡ Như Mơ"
  },
  Activity_139116_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành chỉ định, có thể nhận phần thưởng trong \"Cuộc Gặp Gỡ Như Mơ\".\n·Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n·\"Kỷ Hành Cao Cấp\" lần này có giới hạn thời gian mua, quá hạn sẽ không thể mua được nữa. Xin Người Giữ Bí Mật cân nhắc mua trước 9:00 ngày 29 tháng 6(GMT+8).\n·Xin lưu ý: \"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Xin Người Giữ Bí Mật cân nhắc chi tiêu hợp lý."
  },
  Activity_139116_BannerText = {
    Text = "Nhận miễn phí Thể Thức Tỉnh giới hạn hoàn toàn mới!"
  },
  Activity_139117_ActivityName = {
    Text = "Hư Mộng Lễ Tặng"
  },
  Activity_139117_ActivityTips = {
    Text = "<Title:Giới thiệu>\n·Trong thời gian sự kiện, sau khi Người Giữ Bí Mật hoàn thành mục tiêu chỉ định, có thể nhận phần thưởng tương ứng trong \"Hư Mộng Lễ Tặng\"."
  },
  Activity_139117_BannerText = {
    Text = "Nhận miễn phí Dư Mộng Quần Tinh!"
  },
  Activity_139591_ActivityName = {
    Text = "\"Báo Ơn\" Của Mèo"
  },
  Activity_139591_ActivityPlot = {
    Text = "\"Thông báo khẩn cấp, toàn thể giáo viên và học sinh hãy lập tức dừng công việc hiện tại, hỗ trợ bắt giữ thể thí nghiệm đã trốn thoát.\"\n \"Nhắc lại một lần nữa, toàn thể giáo viên và học sinh hãy lập tức dừng công việc hiện tại, hỗ trợ bắt giữ đối tượng trốn... Chết tiệt! Lũ mèo đã vào rồi!\"\nKhi bạn nghe thấy giọng nói hoảng loạn trong loa phát thanh, toàn bộ học viện đã bị nhấn chìm trong lông đen, mọi người đang cuống cuồng bắt giữ những tên quỷ nhỏ trốn khỏi phòng thí nghiệm.\nDường như để trả thù cho lễ Kỳ Tuế, những con mèo đen đang chậm rãi và có trật tự tập trung về phía ký túc xá của bạn.\nNhưng mà... xét đến lượng lớn Kim Quyển và Ngân Tâm mà chúng mang theo, bạn khó mà nói được chúng đến để trả thù, hay là để\"báo ơn\".\nLưu ý, đừng đánh bắt quá mức nhé."
  },
  Activity_139591_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc"
  },
  Activity_139591_ActivityTips = {
    Text = "<Title: \"Báo Ơn\"Của Mèo>\n·\"Báo Ơn\"Của Mèo bao gồm 7 màn chơi không thể tái hiện, thách đấu trực tiếp, mỗi ngày mở 1 màn.\n·Mỗi lần thách đấu chiến thắng\"Mèo Đen Chiều Không Gian\"tương ứng, sẽ tích lũy tiến độ nhiệm vụ, nhận phần thưởng tương ứng trong\"Nhật Ký Bắt Mèo Đen\".\n·Mỗi loại\"Mèo Đen Chiều Không Gian\"đều có số lượng lớn phân thân, trong thời gian hoạt động có thể tham gia thách đấu không giới hạn số lần, thách đấu hỗ trợ chiến đấu tự động.\n·Mỗi màn chơi sẽ cung cấp các tạo vật khác nhau, mang đến cho bạn những tăng cường mạnh mẽ.\n·Tất cả màn chơi phải chọn trợ chiến, trong toàn bộ hoạt động, mỗi Người Giữ Bí Mật theo dõi lẫn nhau chỉ có thể cung cấp cho bạn một lần trợ chiến.\n\n<Title: Bù Cấp Độ>\n·Trong\"Báo Ơn\"Của Mèo có cơ chế bù cấp độ, để các Người Giữ Bí Mật có thể sát cánh chiến đấu!\nQuy tắc bù cấp độ như sau:\n  ·Trong đội điều tra, Thể Thức Tỉnh chưa đạt cấp 60 sẽ được bù lên cấp 60 trong lần thách đấu này.\n  ·Trong đội điều tra, Thể Thức Tỉnh có cấp kỹ năng chưa đạt cấp 5 sẽ được bù lên cấp 5 trong lần thách đấu này.\n  ·Trong đội điều tra, Thể Thức Tỉnh có\"Điềm Báo Điên Cuồng\"chưa đạt cấp 6 sẽ được bù lên cấp 6 trong lần thách đấu này.\n  ·Trong đội điều tra, Thể Thức Tỉnh có\"Linh Tố Thích Tính\"chưa đạt cấp 5 sẽ được bù lên cấp 5 trong lần thách đấu này.\n  ·Nếu cấp độ Người Giữ Bí Mật chưa đạt cấp 60, trong lần thách đấu này sẽ được bù lên cấp 60.\n\n<Title:Nhật Ký Bắt Mèo Đen>\n·Trong thời gian hoạt động, sau khi Người Giữ Bí Mật chiến thắng\"Mèo Đen Chiều Không Gian\"tương ứng, có thể tích lũy tiến độ nhiệm vụ tương ứng, nhận phần thưởng tương ứng trong\"Nhật Ký Bắt Mèo Đen\", chia thành\"Nhật Ký Bắt Cá Nhân\"và\"Nhật Ký Bắt Học Viện\".\"Nhật Ký Bắt Cá Nhân\"là nhiệm vụ cá nhân của Người Giữ Bí Mật.\"Nhật Ký Bắt Học Viện\"là nhiệm vụ của toàn bộ Người Giữ Bí Mật trong học viện.\n\n<Title:Bảng Xếp Hạng Bắt Giữ>\n·Trong thời gian hoạt động, Người Giữ Bí Mật có thể xem\"Bảng Số Lần Bắt\"và\"Bảng Số Lần Hỗ Trợ\"trong\"Bảng Xếp Hạng Bắt Giữ\".\n\n<Title:Thời Gian Hoạt Động>\n· Trước 9:00 ngày 15 tháng 6 (GMT+8), Người Giữ Bí Mật có thể vào trang hoạt động để tham gia. Sau thời gian này sẽ không tiếp nhận Người Giữ Bí Mật mới tham gia thách đấu. Nếu hoạt động chưa kết thúc, Người Giữ Bí Mật đã tham gia có thể tiếp tục thách đấu.\n·Nếu đạt được\"Tổng Số Bắt Giữ\"trước 9:00 ngày 15 tháng 6 (GMT+8), hoạt động sẽ kết thúc vào 9:00 ngày 29 tháng 6 (GMT+8). Nếu chưa đạt\"Tổng Số Bắt Giữ\"trước 9:00 ngày 15 tháng 6 (GMT+8), hoạt động sẽ kết thúc sau 14 ngày kể từ khi đạt\"Tổng Số Bắt Giữ\"."
  },
  Activity_139591_BannerText = {
    Text = "Sự kiện đặc biệt đã bắt đầu!"
  },
  Activity_139672_ActivityName = {
    Text = "Không phát kẹo thì quậy phá!·klon"
  },
  Activity_139672_ActivityTips = {
    Text = "<Title:Giới thiệu>\nÁnh nến ma quái, tiệc đêm náo nhiệt, cô phù thủy nhỏ săn kẹo xuất hiện hoành tráng giữa vòng vây của những bóng ma!\n\"Cướp đây! Mau gom hết kẹo bơ cứng, sô-cô-la, kẹo sữa, kẹo dẻo trái cây… Khụ khụ! Tóm lại, gom hết kẹo lại cho ta!\"\n\"Ngươi bảo kẹo bông gòn khó gom ư? Ưm… đưa đây cho ta, ta sẽ xử lý chúng ngay!\"\n\n<Title:Quy tắc hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể dùng \"Kẹo bí ngô vị lạ\" để rút trang phục ảo 4 sao \"Vụ cướp kẹo\" của Muphí.\n2. Lần rút đầu tiên miễn phí! Mỗi \"Kẹo bí ngô vị lạ\" cần mua bằng 60 \"nguồn lỏng\"; từ lần rút thứ 2 đến lần thứ 10, số lượng cần dùng lần lượt là 1/2/2/3/5/5/5/5/5 \"Kẹo bí ngô vị lạ\".\n3. Từ lần rút thứ 5 trở đi, có cơ hội nhận trang phục ảo 4 sao; rút tối đa 10 lần chắc chắn nhận được trang phục ảo 4 sao của đợt này.\n4. Người giữ bí mật đã nhận được trang phục ảo 4 sao \"Vụ cướp kẹo\" trước đó, khi rút trúng \"Vụ cướp kẹo\" lần nữa sẽ được đổi thành 1 \"Lõi Trở Lại Linh Hồn\".\n5. Sau khi hoạt động kết thúc, số \"Kẹo bí ngô vị lạ\" còn lại sẽ được thu hồi qua thư, hoàn trả lượng nguồn lỏng tặng tương đương với giá gốc."
  },
  Activity_139672_BannerText = {
    Text = "Rút Huyễn Y giới hạn thời gian khai mở!"
  },
  Activity_139922_ActivityName = {
    Text = "Yêu Trùng Thôi Miên"
  },
  Activity_139922_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Yêu Trùng Thôi Miên\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Clementine để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_139923_ActivityName = {
    Text = "Giao hưởng vô hình"
  },
  Activity_139923_ActivityPlot = {
    Text = "Giao hưởng là nghệ thuật kết nối, những đường đi của các nhạc cụ đan xen thành một bản đồ chằng chịt. \nTrong lưới dệt của anh, mỗi nốt nhạc đều sẽ đảm nhận vai trò của mình. \nHãy lắng nghe, một bản giao hưởng tuyệt vời sắp được trình diễn."
  },
  Activity_139923_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"An Miên Cung\""
  },
  Activity_139923_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1, Trong thời gian sự kiện, Người Giữ Bí Mật có thể thu thập tiền tệ sự kiện \"Nhạc Chương Cao Vút\" thông qua lối chơi giới hạn \"Âm Thanh Gầm Vang\" và\"Phần Thưởng Thành Tựu\",\"Nhạc Chương Cao Vút\" có thể dùng để đổi phần thưởng phong phú trong \"Cung Điện An Miên\", bao gồm Mệnh Luân SR giới hạn sự kiện \"Buổi Biểu Diễn Không Ngừng Nghỉ\",\"Lõi Vô Cấu\",\"Lõi Lưu Minh\",\"Mảnh Hiền Thạch\",\"Nghĩ Thái Ngưng Tinh\" v. v.\n2, Trong thời gian sự kiện, hoàn thành nhiệm vụ\"Phần Thưởng Thành Tựu\" có thể nhận được avatar giới hạn sự kiện \"Nhân Danh Ngân Chìa: Hamelin\", Mệnh Luân SR giới hạn sự kiện \"Buổi Biểu Diễn Không Ngừng Nghỉ\", Ngân Tâm và lượng lớn tiền tệ sự kiện \"Nhạc Chương Cao Vút\".\n\n<Title:Thời gian sự kiện>\n1,15 tháng 6 9:00 - 13 tháng 7 9:00(GMT+8), tất cả nội dung sự kiện đều có thể tham gia.\n2,13 tháng 7 9:00 - 20 tháng 7 9:00(GMT+8), chỉ giữ lại \"Cung Điện An Miên\" và\"Phần Thưởng Thành Tựu\", các nội dung khác đã kết thúc và không thể tham gia.\n\n<Title: Âm Thanh Gầm Vang>\n1,\"Âm Thanh Gầm Vang\" bao gồm 9 màn chơi, mỗi ngày tự động mở 1 màn.\n2, Mỗi lần thử thách sẽ tiêu hao \"Linh Phê Peptide\" × 120, thử thách các màn chơi khác nhau ngoài việc nhận được vật liệu rơi khác nhau, còn nhận được tiền tệ sự kiện \"Nhạc Chương Cao Vút\".\n3, Màn chơi sự kiện lần này là màn chơi vật liệu chiến đấu trực tiếp, sau khi vượt ải có thể Tái Hiện! Mỗi lần \"Tái Hiện\" tiêu hao \"Linh Phê Peptide\" × 120.\n4, Lưu ý: Khi sử dụng chức năng \"Tái Hiện\", không thể nhận được Tỷ Lệ Đồng Điệu.\n\n<Title: Gia Tăng Nhạc Chương>\n1, Người Giữ Bí Mật sở hữu Thể Thức Tỉnh hoặc Mệnh Luân cụ thể(không yêu cầu ra trận) có thể giúp \"Nhạc Chương Cao Vút\" trong phần thưởng nhiệm vụ màn chơi \"Âm Thanh Gầm Vang\" nhận được gia tăng rơi thêm(bao gồm Tái Hiện), cụ thể như sau:\n·Thể Thức Tỉnh \"Hamelin\": Khải Linh 0/1/2/3 trở lên, gia tăng 20%/30%/40%/50%\n·Mệnh Luân SSR \"Khúc An Hồn Vĩnh Hằng\": Điệp Vị 0/1/2/3 trở lên, gia tăng 20%/30%/40%/50%\n·Mệnh Luân SR \"Buổi Biểu Diễn Không Ngừng Nghỉ\": Điệp Vị 0/1/2/3 trở lên, gia tăng 20%/30%/40%/50%\n2,\"Gia Tăng Nhạc Chương\" của các Thể Thức Tỉnh hoặc Mệnh Luân khác nhau được tính theo phương thức cộng dồn.\n3,Đặc biệt, phần thưởng thử thách lần đầu vượt ải độ khó Điên Cuồng sẽ không bị ảnh hưởng bởi \"Gia Tăng Nhạc Chương\".\n\n<Title: Cung Điện An Miên>\n1,\"Cung Điện An Miên\" chỉ mở trong khoảng thời gian 15 tháng 6 9:00 - 13 tháng 7 9:00(GMT+8).\n2, Sau 9:00 ngày 20 tháng 7(GMT+8), các \"Nhạc Chương Cao Vút\" còn lại chưa đổi sẽ được thu hồi theo tỷ lệ mỗi đơn vị đổi \"Phiếu Vàng Tường Vi\" × 40, Người Giữ Bí Mật vui lòng chú ý kiểm tra thư."
  },
  Activity_139923_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_139924_ActivityName = {
    Text = "Tấu Giả Vĩnh Hằng"
  },
  Activity_139924_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Tấu Giả Vĩnh Hằng\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Hamelin để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_139925_ActivityName = {
    Text = "Thục nữ biển sâu"
  },
  Activity_139925_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Thục Nữ Biển Sâu\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Murphy để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_140080_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_140081_ActivityName = {
    Text = "Chúa Tể Bạo Viêm"
  },
  Activity_140081_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Chúa Tể Bạo Viêm\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Caligula để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_140082_ActivityName = {
    Text = "Nhiều ánh sáng chói chang rơi xuống·klon"
  },
  Activity_140082_ActivityPlot = {
    Text = "Chúng cao giọng ca bài hát không bao giờ quên, chào đón chủ nhân vĩnh cửu không bao giờ tắt. \nNgài sẽ mang ánh sáng rực rỡ từ cực đỉnh rơi xuống, kể lại ánh sáng không bao giờ tắt của vĩnh cửu. \nKhi Ngài đến, ánh sáng hổ phách phủ lên thế giới. \nĐây là tang lễ mà Ngài gửi tặng thế giới."
  },
  Activity_140082_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Căn cứ bí mật\""
  },
  Activity_140082_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thông qua lối chơi giới hạn thời gian \"Săn lùng tro tàn\", \"Bữa tiệc không xung đột\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ sự kiện \"In của Sự Giàu Có\", \"In của Tử thần\", \"Chiến Tranh\"Ấn\"\", có thể dùng \"In của Sự Giàu Có\", \"In của Tử thần\", \"Chiến Tranh\"Ấn\"\" mua hàng trong \"Căn cứ bí mật\", bao gồm vòng mệnh SR giới hạn sự kiện \"Mặt trời sắp đến\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v.v.\n2. Trong thời gian hoạt động, \"Ngày cực quang bất tử\" sẽ mở khóa miễn phí có hạn giờ, hoàn thành thành tựu hoạt động còn có thể nhận ảnh đại diện giới hạn sự kiện \"Tên của chìa khóa bạc: Katie Gula\"!\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 7 tháng 9 - 9:00 ngày 5 tháng 10 (GMT+8), có thể tham gia tất cả hoạt động gameplay.\n2. 9:00 ngày 5 tháng 10 - 9:00 ngày 12 tháng 10 (GMT+8), chỉ có thể tham gia \"Căn cứ bí mật\" và nhận phần thưởng thành tựu.\n\n<Title:Săn lùng tro tàn>\n1. \"Săn lùng tro tàn\" bao gồm 7 Màn chơi, mỗi 1 ngày sẽ tự động mở 1 màn.\n2. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền tệ sự kiện.\n3. Sau khi Hoàn thành Màn chơi, sẽ mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn vượt qua màn chơi dễ dàng hơn.\n\n<Title: Căn cứ bí mật>\n\"Căn cứ bí mật\" có tổng cộng ba cửa hàng, thời gian mở như sau:\n· \"Kho báu bộ sưu tập\": Mở lúc 9:00 ngày 7 tháng 9.\n· \"Phòng uỷ thác bí mật\": Mở lúc 9:00 ngày 8 tháng 9.\n· \"Trại chiến đấu\": Mở lúc 9:00 ngày 9 tháng 9.\nCó thể chọn hàng hóa trong cửa hàng để mua trực tiếp.\n\n<Title:Tăng thưởng hoạt động>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể giúp phần thưởng nhiệm vụ Màn chơi \"Săn lùng tro tàn\" nhận thêm tỷ lệ rơi cho \"In của Sự Giàu Có\", \"In của Tử thần\", \"Chiến Tranh\"Ấn\"\", mức tăng cụ thể như sau:\n· Thể thức tỉnh \"Katie Gula\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n· vòng mệnh SSR \"Cái chết màu hổ phách\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n· vòng mệnh SR \"Mặt trời sắp đến\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n2. \"Tăng thưởng hoạt động\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau được tính theo phương thức cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Tăng thưởng hoạt động\".\n\n<Title: Bữa tiệc không xung đột>\n1. Mỗi giờ tự động nhận 60 \"In của Sự Giàu Có\", lưu trữ tối đa 25 giờ.\n\n<Title:duy thức tiềm hành>\n1. Trong thời gian hoạt động, có thể mở khóa miễn phí \"Ngày cực quang bất tử\".\n2. Sau khi hoạt động kết thúc, tiến độ Điều tra sự kiện của \"Ngày cực quang bất tử\" sẽ được Giữ lại, sau khi hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian hoạt động vẫn có thể nhận phần thưởng điều tra giống như trong thời gian hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"Ngày cực quang bất tử\", sau khi hoạt động kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" ×3 để mở khóa.\n4. Bất kể có trong thời gian hoạt động hay không, sau khi Hoàn thành \"duy thức tiềm hành: Ngày cực quang bất tử\" đều có thể nhận được \"Mật lệnh: Mặt Trời Bất Lạc\"."
  },
  Activity_140082_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_140188_ActivityName = {
    Text = "Nguồn Cội Yêu Thương"
  },
  Activity_140188_ActivityTips = {
    Text = "<Title:Giới thiệu>\n·Trong thời gian sự kiện, sau khi Thủ Mật tích lũy chiết xuất đủ số lượng Nguyên Dịch chỉ định trong \"Chiết Xuất Nguyên Dịch\", có thể nhận phần thưởng tương ứng trong \"Ái Ý Nguyên Lưu\".\n·Xin lưu ý, Nguyên Dịch được tặng trong \"Chiết Xuất Nguyên Dịch\" sẽ không được tính vào số lượng Nguyên Dịch tích lũy chiết xuất trong sự kiện."
  },
  Activity_140188_BannerText = {
    Text = "Sự kiện đặc biệt đã bắt đầu!"
  },
  Activity_140462_ActivityName = {
    Text = "Khúc Dạo Đầu Vạn Vật"
  },
  Activity_140462_ActivityTips = {
    Text = "<Title:Giới thiệu>\n·Trong thời gian sự kiện, sau khi Thủ Mật hoàn thành mục tiêu chỉ định, có thể nhận phần thưởng tương ứng trong \"Vạn Lại Tự Khúc\"."
  },
  Activity_140462_BannerText = {
    Text = "Nhận miễn phí Huyễn Y!"
  },
  Activity_140760_ActivityName = {
    Text = "Thánh Tử·Bạch Dạ"
  },
  Activity_140760_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Thánh Tử·Bạch Dạ\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Pollux để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_140761_ActivityName = {Text = "Hàn Quang"},
  Activity_140761_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Hàn Quang\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Corpusant để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_140762_ActivityName = {
    Text = "Hung Thú Trong Sương"
  },
  Activity_140762_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Hung Thú Trong Sương\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Mocha để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_140763_ActivityName = {
    Text = "Thi Thiên Vô Danh"
  },
  Activity_140763_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Thi Thiên Vô Danh\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Aurla để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_140764_ActivityName = {
    Text = "Chúa Tể Táng Hài"
  },
  Activity_140764_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Chúa Tể Táng Hài\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Dulcesein để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_141306_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_141306_ActivityPlot = {
    Text = "Sau khi mua, \"Pontos\" có thể kích hoạt <BlueQuality:khởi linh 3>"
  },
  Activity_141307_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_141307_ActivityPlot = {
    Text = "Sau khi mua, \"Pontos\" có thể kích hoạt\n<BlueQuality:Phát triển nhân cách +4, mở khóa Bùng Phát Vượt Giới>"
  },
  Activity_141308_ActivityName = {
    Text = "Nguồn Gốc Vực Thẳm"
  },
  Activity_141308_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Nguồn Gốc Vực Thẳm\" mở, Người giữ bí mật có thể sử dụng đội hình mặc định của hệ thống bao gồm Pontos, trải nghiệm màn chơi được chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể thức tỉnh trong biên đội.\n<Title:Phần thưởng hoạt động>\n·Sau khi lần đầu đạt được thử thách màn chơi, có thể nhận phần thưởng thử nghiệm trong giao diện hoạt động."
  },
  Activity_141462_ActivityName = {
    Text = "Chúa Tể Trầm Ngủ"
  },
  Activity_141462_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Chúa Tể Trầm Ngủ\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Cthulhu, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_141464_ActivityName = {
    Text = "Thiên Phiến Huyền Nữ"
  },
  Activity_141464_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Thiên Phiến Huyền Nữ\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Từ để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_141466_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_141467_ActivityName = {
    Text = "Tù nhân gương·klon"
  },
  Activity_141467_ActivityPlot = {
    Text = "Chim bay à chim bay, tại sao chân bạn có xích bị gãy? \nChim bay à chim bay, tại sao bạn đơn độc hót trên không trung? \nVượt qua gai góc, trốn thoát khỏi cũi, bạn dang đôi cánh bay qua những cồn cát vàng rộng lớn, chỉ là tiếng hót buồn thương của bạn không từng ngừng lại. Ai mới là bạn đồng hành trung thành mà bạn đang tìm kiếm? Nơi nào mới là quê hương thực sự mà bạn đang tìm?"
  },
  Activity_141467_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện tại chỉ có thể tham gia \"Nguyện vọng tri thức\""
  },
  Activity_141467_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ hoạt động \"Sách về sự thông minh\", \"Sách số học\", \"Sách văn học\" thông qua gameplay giới hạn thời gian \"Vượt bầu trời xanh\", \"Chuyến du lịch trong mơ\" và \"Phần Thưởng Thành Tựu\". \"Sách về sự thông minh\", \"Sách số học\", \"Sách văn học\" có thể dùng để mua hàng trong \"Khát vọng tri thức\", bao gồm vòng mệnh SR giới hạn hoạt động \"Lông vũ cô độc\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v. v.\n2, Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Sau đường chân trời·Trên\"được mở khóa miễn phí giới hạn thời gian, hoàn thành thành tựu hoạt động còn có thể nhận được avatar giới hạn hoạt động \"Tên của chìa khóa bạc: Cas-tơ-lơ\"!\n\n<Title:Thời gian hoạt động>\n1,9:00 ngày 5 tháng 10 - 9:00 ngày 2 tháng 11(GMT+8), tất cả gameplay hoạt động đều có thể tham gia.\n2,9:00 ngày 2 tháng 11 - 9:00 ngày 9 tháng 11(GMT+8), chỉ có thể tham gia \"Khát vọng tri thức\" và phần thưởng thành tựu.\n\n<Title:Vượt bầu trời xanh>\n1,\"Vượt bầu trời xanh\" bao gồm 7 màn chơi, mỗi 1 ngày tự động mở 1 màn.\n2, Mỗi lần thử thách sẽ tiêu tốn Menophin × 120, thử thách thành công sẽ nhận được tiền tệ hoạt động.\n3, Sau khi hoàn thành màn chơi, mở khóa chức năng \"Tái hiện\" của màn đó. Lưu ý: Khi sử dụng chức năng \"Tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng hỗ trợ chiến đấu của hội cựu sinh viên để giúp bạn vượt qua dễ dàng hơn.\n\n<Title: Khát vọng tri thức>\n\"Khát vọng tri thức\" có tổng cộng ba cửa hàng, thời gian mở như sau:\n·\"Khóa học tự chọn chung\": Mở lúc 9 giờ ngày 5 tháng 10.\n·\"Khóa học khoa học tự chọn\": Mở lúc 9 giờ ngày 6 tháng 10.\n·\"Khóa học văn học tự chọn\": Mở lúc 9 giờ ngày 7 tháng 10.\nTrong cửa hàng có thể chọn hàng hóa để mua trực tiếp.\n\n<Title:Tăng thêm hoạt động>\n1, Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu đưa vào trận) có thể giúp \"Sách về sự thông minh\", \"Sách số học\", \"Sách văn học\" trong phần thưởng nhiệm vụ màn chơi \"Vượt bầu trời xanh\" nhận được tăng thêm rơi đồ, chi tiết như sau:\n·Thể thức tỉnh \"Cas-tơ-lơ\": khởi linh 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%.\n·Vòng mệnh SSR \"Tự do không thể chịu đựng nổi\": Vị trí chồng 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%.\n·Vòng mệnh SR \"Lông vũ cô độc\": Vị trí chồng 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%.\n2,\"Tăng thêm hoạt động\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thử thách lần đầu hoàn thành độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"Tăng thêm hoạt động\".\n\n<Title: Chuyến du lịch trong mơ>\n1, Mỗi giờ tự động nhận được 60 \"Sách về sự thông minh\", tối đa lưu trữ 25 giờ.\n\n<Title:Thế giới Mộng Ảo>\n1, Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Sau đường chân trời·Trên\" có thể mở khóa miễn phí.\n2, Sau khi hoạt động kết thúc, tiến độ điều tra của \"Thế giới Mộng Ảo: Sau đường chân trời·Trên\" sẽ được giữ lại, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian hoạt động. Nếu chưa mở khóa \"Thế giới Mộng Ảo: Sau đường chân trời·Trên\" trong thời gian hoạt động, sau khi hoạt động kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" ×7 để mở khóa.\n3, Dù có trong thời gian hoạt động hay không, sau khi hoàn thành \"Thế giới Mộng Ảo: Sau đường chân trời·Trên\"đều có thể nhận được \"Mật lệnh: Sự sai lệch của số phận\"."
  },
  Activity_141467_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_141509_ActivityName = {
    Text = "Nhật ký du hành bí cảnh"
  },
  Activity_141509_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n1, Sau khi Người giữ bí mật hoàn thành nhiệm vụ hành trình được chỉ định, có thể nhận phần thưởng trong \"Nhật ký du hành bí cảnh\".\n2,\"Nhật ký du hành bí cảnh\" sẽ kết thúc vào lúc 09:00 ngày 27 tháng 7.\n3, Sau khi mở khóa \"Hành trình Cao cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4, Lưu ý: \"Hành trình Cao cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Người giữ bí mật vui lòng cân nhắc tiêu dùng hợp lý."
  },
  Activity_141509_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_141533_ActivityName = {
    Text = "Epojans Vĩnh Cửu"
  },
  Activity_141533_ActivityPlot = {
    Text = "Hãy cùng cất tiếng cười vang, hãy cùng ăn mừng suốt đêm thâu.\nHãy để móng vuốt của chúng ta xuyên thủng cổ họng kẻ thù, hãy để những tháng ngày tầm thường rỉ sét trong vực thẳm.\nChúng ta sẽ không bao giờ bị tuổi già, sự tầm thường và cô đơn bắt giữ nữa.\nĐây là Epoyanth, chúng ta mãi mãi hạnh phúc, chúng ta mãi mãi sum họp.\nChúng ta sẽ không bao giờ chia lìa."
  },
  Activity_141533_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện tại chỉ có thể tham gia \"Trường Săn Vô Biên\""
  },
  Activity_141533_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1, Trong thời gian hoạt động, Người giữ bí mật có thể thu thập tiền tệ hoạt động \"\" Mồi \" Tươi\"\"\" Mồi \" Khổng Lồ\"\"\" Mồi \" Cổ Xưa\" thông qua gameplay giới hạn thời gian \"Săn Mồi Từ Trên Cao\" và \"Phần Thưởng Thành Tựu\", và đổi hàng tại \"Bãi Săn Vô Tận\", bao gồm vòng mệnh SR giới hạn hoạt động \"La bàn chỉ đường lạc lối\", Lõi Lưu Minh, Hạt Nhân Sạch Will v. v.\n2, Trong thời gian hoạt động, \"duy thức tiềm hành: Epojans Vĩnh Cửu\" mở khóa miễn phí giới hạn thời gian, hoàn thành thành tựu hoạt động còn có thể nhận được avatar giới hạn hoạt động \"Tên của chìa khóa bạc: Pontos\"!\n\n<Title:Thời gian hoạt động>\n1, Ngày 29 tháng 6 9:00 - Ngày 27 tháng 7 9:00(GMT+8), tất cả gameplay hoạt động đều có thể tham gia.\n2, Ngày 27 tháng 7 9:00 - Ngày 3 tháng 8 9:00(GMT+8), chỉ có thể tham gia \"Bãi Săn Vô Tận\" và phần thưởng thành tựu.\n\n<Title:Săn Mồi Từ Trên Cao>\n1,\"Săn Mồi Từ Trên Cao\" bao gồm 7 màn chơi, mỗi ngày tự động mở 1 màn.\n2, Mỗi lần thử thách sẽ tiêu tốn \"Menophin\" × 120, thử thách thành công sẽ nhận được tiền tệ hoạt động.\n3, Sau khi hoàn thành màn chơi, mở khóa chức năng \"Tái hiện\" của màn chơi đó. Lưu ý: Khi sử dụng chức năng \"Tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng hỗ trợ chiến đấu của hội cựu sinh viên để giúp bạn vượt qua màn chơi dễ dàng hơn.\n\n<Title: Bãi Săn Vô Tận>\n\"Bãi Săn Vô Tận\" có tổng cộng ba cửa hàng, thời gian mở như sau:\n·\"Tên Sắt\": Mở lúc 9 giờ ngày 29 tháng 6.\n·\"Vũ Khí Nóng\": Mở lúc 9 giờ ngày 30 tháng 6.\n·\"Phép Thuật\": Mở lúc 9 giờ ngày 1 tháng 7.\nTrong cửa hàng có thể chọn hàng hóa để mua trực tiếp.\n\n<Title:Tăng thưởng hoạt động>\n1, Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu lên trận) có thể giúp ba loại tiền tệ hoạt động trong phần thưởng nhiệm vụ màn chơi \"Săn Mồi Từ Trên Cao\" nhận được tăng thưởng rơi đồ thêm:\n·Thể thức tỉnh \"Pontos\": khởi linh 0/1/2/3 trở lên, tăng thưởng 20%/30%/40%/50%.\n·Vòng mệnh SSR \"Lồng tù sống\": Vị trí chồng 0/1/2/3 trở lên, tăng thưởng 20%/30%/40%/50%.\n·Vòng mệnh SR \"La bàn chỉ đường lạc lối\": Vị trí chồng 0/1/2/3 trở lên, tăng thưởng 20%/30%/40%/50%.\n2,\"Tăng thưởng hoạt động\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thử thách lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"Tăng thưởng hoạt động\".\n\n<Title:duy thức tiềm hành>\n1, Trong thời gian hoạt động, \"duy thức tiềm hành: Epojans Vĩnh Cửu\" có thể mở khóa miễn phí.\n2, Sau khi hoạt động kết thúc, tiến độ điều tra sẽ được giữ lại, các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động sau khi hoạt động kết thúc tiếp tục hoàn thành cũng có thể nhận được phần thưởng tương ứng. Nếu chưa mở khóa trong thời gian hoạt động, sau khi hoạt động kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" × 3 để mở khóa.\n3, Dù có trong thời gian hoạt động hay không, sau khi hoàn thành \"duy thức tiềm hành: Epojans Vĩnh Cửu\"đều có thể nhận được \"Mật lệnh: Người rỗng\"."
  },
  Activity_141533_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_141534_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_141535_ActivityName = {
    Text = "Mùa hè vĩnh cửu dưới ánh mặt trời đen·klon"
  },
  Activity_141535_ActivityPlot = {
    Text = "Mùa hè, bãi biển, ánh nắng chói chang, cùng với nhiều gương mặt thân quen.\nDưới ánh sáng đen, hãy quên mọi thứ, chìm đắm trong giấc mơ cuồng hoan thỏa mãn mọi ảo tưởng này đi."
  },
  Activity_141535_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1, Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Tạm biệt Xứ sở Bao giờ cũng không\" mở khóa miễn phí giới hạn thời gian!\n2, Trong thời gian hoạt động, đăng nhập tích lũy 7 ngày có thể nhận được \"Lõi Lưu Minh\" × 10 trong \"Cuộc vui tới tận đêm tàn\", ngày thứ 7 có thể nhận thêm avatar đối chiến giới hạn \"Bóng chuyền 'Đại Tướng'\".\n\n<Title:Thời gian hoạt động>\n1, Ngày 6 tháng 7 9:00 - Ngày 20 tháng 7 9:00(GMT+8), tất cả hoạt động đều có thể tham gia.\n\n<Title:Thế giới Mộng Ảo>\n1, Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Tạm biệt Xứ sở Bao giờ cũng không\" có thể mở khóa miễn phí.\n2, Sau khi hoạt động kết thúc, tiến độ điều tra của \"Thế giới Mộng Ảo: Tạm biệt Xứ sở Bao giờ cũng không\" sẽ được giữ lại, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động sau khi hoạt động kết thúc cũng có thể nhận được phần thưởng điều tra tương ứng. Nếu chưa mở khóa \"Thế giới Mộng Ảo: Tạm biệt Xứ sở Bao giờ cũng không\" trong thời gian hoạt động, sau khi hoạt động kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" × 7 để mở khóa.\n3, Dù có trong thời gian hoạt động hay không, sau khi hoàn thành \"Thế giới Mộng Ảo: Tạm biệt Xứ sở Bao giờ cũng không\"đều có thể nhận được \"Mật lệnh: Khoảnh khắc mùa hè được định hình - Kỷ niệm giữa mùa hè\"."
  },
  Activity_141535_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_141536_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_142866_ActivityName = {
    Text = "Thần Mẫu Hải Tự"
  },
  Activity_142866_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Thần Mẫu Hải Tự\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Đản Vọng·Murphy để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_142867_ActivityName = {
    Text = "Ma Nữ Săn Sọ"
  },
  Activity_142867_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Ma Nữ Săn Sọ\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Daphodel, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_143933_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_144359_ActivityName = {
    Text = "Nhìn Thấu Vạn Tượng"
  },
  Activity_144359_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n1、Sau khi Người giữ bí mật hoàn thành nhiệm vụ hành trình được chỉ định, có thể nhận phần thưởng trong \"Nhìn Thấu Vạn Tượng\".\n2、\"Nhìn Thấu Vạn Tượng\" sẽ kết thúc vào lúc 9:00 ngày 24 tháng 8.\n3、Sau khi mở khóa \"Hành trình Cao cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng bổ sung.\n4、Lưu ý: \"Hành trình Cao cấp\" được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Xin Người giữ bí mật cân nhắc tiêu dùng hợp lý."
  },
  Activity_144359_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_145382_ActivityName = {
    Text = "Kình Lạc"
  },
  Activity_145382_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Kình Lạc\" mở, Người giữ bí mật có thể sử dụng đội hình mặc định của hệ thống có chứa Lotan: Ngư Thần, trải nghiệm màn chơi được chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể thức tỉnh trong biên đội.\n<Title:Phần thưởng hoạt động>\n·Sau khi đạt được thử thách màn chơi lần đầu tiên, có thể nhận phần thưởng thử nghiệm trong giao diện hoạt động."
  },
  Activity_145383_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_145383_ActivityPlot = {
    Text = "Sau khi mua, \"Lotan: Ngư Thần\" có thể kích hoạt <BlueQuality:khởi linh 3>"
  },
  Activity_145384_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_145384_ActivityPlot = {
    Text = "Sau khi mua, \"Lotan: Ngư Thần\" có thể kích hoạt\n<BlueQuality:Phát triển nhân cách +4, mở khóa Bùng Phát Vượt Giới>"
  },
  Activity_145458_ActivityName = {
    Text = "Trò Chơi Của Leviathan"
  },
  Activity_145458_ActivityPlot = {
    Text = "Người anh hùng tham lam muốn ngai vàng bất tử, người mẹ tuyệt vọng muốn đứa con được hồi sinh, pháp sư điên rồ muốn tri thức bị cấm đoán — họ quỳ trước Ngài, dùng những lời lẽ mà Ngài đã nghe suốt vạn năm để cầu xin.\nNgài ban cho họ tất cả, rồi nhìn họ mất đi tất cả. Ngài đã chứng kiến bốn nghìn cuộc tranh đấu thảm khốc, nhưng chưa bao giờ thỏa mãn.\nLần này, cánh cửa Đấu trường mở ra cho ngươi. Hãy đến đây, hãy nói với Ngài, ngươi khao khát điều gì.\nHãy nói với Ngài, ngươi và bốn nghìn linh hồn đã chết kia, rốt cuộc có gì khác biệt."
  },
  Activity_145458_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"văn bản tạm thời\""
  },
  Activity_145458_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\nTrong thời gian hoạt động, người giữ bí mật có thể thông qua lối chơi giới hạn thời gian \"Cuộc Tranh Đoạt Tàn Sát\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ sự kiện \"Tế Phẩm Máu Đỏ\", \"Tế Phẩm Máu Đỏ\" có thể dùng đổi thưởng trong \"Bàn Tế Lễ Đấu Trường\", bao gồm vòng mệnh SR giới hạn sự kiện \"Kiếm Xương Bất Diệt\", Lõi Lưu Minh, Hạt Nhân Sạch Will, Phân mảnh đá hiền, Tinh thể mịn, v.v.\n\n<Title:Cuộc Tranh Đoạt Tàn Sát>\n1. \"Cuộc Tranh Đoạt Tàn Sát\" bao gồm 5 Màn chơi, mỗi 2 ngày sẽ tự động mở 1 màn.\n2. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền tệ sự kiện \"Tế Phẩm Máu Đỏ\".\n3. Sau khi Hoàn thành Màn chơi, sẽ mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn Hoàn thành màn chơi dễ dàng hơn.\n\n<Title:Tăng thưởng hoạt động>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể giúp phần thưởng nhiệm vụ Màn chơi \"Cuộc Tranh Đoạt Tàn Sát\" nhận thêm tỷ lệ rơi cho \"Tế Phẩm Máu Đỏ\" (bao gồm cả tái hiện), mức tăng cụ thể như sau:\n· Thể thức tỉnh \"Lotan: Ngư Thần\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n· vòng mệnh SSR \"Hoàng Hôn Của Ngư Thần\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n· vòng mệnh SR \"Kiếm Xương Bất Diệt\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n2. \"Tăng thưởng hoạt động\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau được tính theo phương thức cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của mức tăng thưởng trên.\n\n<Title:duy thức tiềm hành>\n1. Trong thời gian hoạt động, có thể mở khóa miễn phí \"duy thức tiềm hành: Ngày Kình Ngư Băng Hà\".\n2. Sau khi hoạt động kết thúc, tiến độ Điều tra sự kiện của \"duy thức tiềm hành: Ngày Kình Ngư Băng Hà\" sẽ được Giữ lại, sau khi hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian hoạt động vẫn có thể nhận phần thưởng điều tra giống như trong thời gian hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"duy thức tiềm hành: Ngày Kình Ngư Băng Hà\", sau khi hoạt động kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" ×3 để mở khóa.\n4. Bất kể có trong thời gian hoạt động hay không, sau khi Hoàn thành \"duy thức tiềm hành: Ngày Kình Ngư Băng Hà\" đều có thể nhận được \"Mật lệnh: Cơn Bão Của Ngư Thần\".\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 27 tháng 7 - 9:00 ngày 24 tháng 8 (GMT+8), có thể tham gia tất cả nội dung trong phần giới thiệu hoạt động.\n2. 9:00 ngày 24 tháng 8 - 9:00 ngày 31 tháng 8 (GMT+8), chỉ Giữ lại \"Bàn Tế Lễ Đấu Trường\" và \"Phần thưởng thành tựu\", các nội dung khác đều Đã kết thúc không thể tham gia.\n3. Sau 9:00 ngày 31 tháng 8 (GMT+8), \"Tế Phẩm Máu Đỏ\" chưa đổi còn lại sẽ được thu hồi theo tỷ lệ mỗi cái đổi lấy \"Vé hoa hồng vàng\" × 40, người giữ bí mật vui lòng kiểm tra thư."
  },
  Activity_145458_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_145459_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_145465_ActivityName = {
    Text = "Nếu mọi thứ vẫn bình thường·klon"
  },
  Activity_145465_ActivityPlot = {
    Text = "Bạn từng mơ ước rằng nếu thảm họa không xảy ra, cuộc sống của mọi người sẽ như thế nào.\nSức mạnh cứu rỗi thế giới của bạn không còn chỗ phát huy, mỗi ngày đều phải vất vả cho cuộc sống học đường bình thường và kiếm được những tín chỉ tệ hại. Không còn hình bóng luyện tập chiến đấu trên sân tập, thay vào đó là hàng loạt lều vải của các hoạt động câu lạc bộ, cùng tiếng hò reo, náo nhiệt; khi tiếng chuông tan học rung lên, những sinh viên đói bụng lập tức tràn vào căng tin... \nKhi gõ cửa nhà những người mà bạn luôn nhớ, bạn sẽ thấy những nụ cười như thế nào?"
  },
  Activity_145465_ActivityStageEndContent = {
    Text = "【Nếu mọi thứ diễn ra như thường】Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Tòa nhà văn phòng hội học sinh\""
  },
  Activity_145465_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1、Trong thời gian hoạt động, Người giữ bí mật có thể thu thập tiền tệ hoạt động \"Đặc sản ven biển vỏ sò\" thông qua gameplay giới hạn \"Dưới ánh nắng có điều mới\", \"Đặc sản ven biển vỏ sò\" có thể dùng để mua hàng hóa tại \"Tòa nhà văn phòng Hội sinh viên\", bao gồm Lõi Lưu Minh, Hạt Nhân Sạch Will, Phân mảnh đá hiền, v.v.\n2、Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Tạm biệt, Xứ Sở Vĩnh Hằng\" được mở khóa miễn phí có giới hạn thời gian!\n\n<Title:Thời gian hoạt động>\n1、9:00 ngày 3 tháng 8 - 9:00 ngày 17 tháng 8 (GMT+8), tất cả gameplay hoạt động đều có thể tham gia.\n2、9:00 ngày 17 tháng 8 - 9:00 ngày 24 tháng 8 (GMT+8), chỉ có thể tham gia \"Tòa nhà văn phòng Hội sinh viên\" và Phần thưởng thành tựu.\n\n<Title:Dưới ánh nắng có điều mới>\n1、\"Dưới ánh nắng có điều mới\" bao gồm 5 màn chơi, cứ 2 ngày tự động mở 1 màn.\n2、Mỗi lần thử thách sẽ tiêu tốn \"Menophin\" × 120, thử thách thành công sẽ nhận được tiền tệ hoạt động.\n3、Sau khi hoàn thành màn chơi, mở khóa chức năng \"Tái hiện\" của màn chơi đó. Lưu ý: Khi sử dụng chức năng \"Tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4、Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn vượt qua màn chơi dễ dàng hơn.\n\n<Title: Tòa nhà văn phòng Hội sinh viên>\n\"Tòa nhà văn phòng Hội sinh viên\" có một cửa hàng, mở lúc 9 giờ ngày 3 tháng 8.\nTrong cửa hàng có thể chọn hàng hóa để mua trực tiếp.\n\n<Title:Thế giới Mộng Ảo>\n1、Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Tạm biệt, Xứ Sở Vĩnh Hằng\" có thể mở khóa miễn phí.\n2、Sau khi hoạt động kết thúc, tiến độ điều tra của \"Thế giới Mộng Ảo: Tạm biệt, Xứ Sở Vĩnh Hằng\" sẽ được giữ lại, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian hoạt động. Nếu chưa mở khóa \"Thế giới Mộng Ảo: Tạm biệt, Xứ Sở Vĩnh Hằng\" trong thời gian hoạt động, sau khi hoạt động kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" ×7 để mở khóa.\n3、Dù có trong thời gian hoạt động hay không, sau khi hoàn thành \"Thế giới Mộng Ảo: Tạm biệt, Xứ Sở Vĩnh Hằng\" đều có thể nhận được \"Mật lệnh: Mộng đẹp một khoảnh khắc\"."
  },
  Activity_145465_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_145466_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_145717_ActivityName = {
    Text = "Trăng Non và Tuyết Sâu"
  },
  Activity_145717_ActivityPlot = {
    Text = "Bảy lần lễ bái, ba lần thề nguyện, chỉ cần mang trong lòng đức tin thành kính với nàng tiên nữ thuần trắng mà leo lên nơi giao thoa giữa trời và tuyết, nàng sẽ thực hiện tất cả, tất cả mọi điều ước của bạn.\nMỗi người đều có mục đích khác nhau, dưới mỗi mục đích đều ẩn chứa những lời dối trá khác nhau.\nHãy đào xới chúng, hãy phơi bày chúng — trước khi khuất phục trước vẻ ngoài hoàn hảo không tì vết.\nĐừng cùng nàng chìm vào biển tuyết sâu thẳm này."
  },
  Activity_145717_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện tại chỉ có thể tham gia \"Điển Lễ Tiên Nữ\""
  },
  Activity_145717_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1、Trong thời gian hoạt động, người giữ bí mật có thể thu thập tiền tệ hoạt động \"Táo Đỏ\", \"Táo Vàng\", \"Táo Đường\" thông qua lối chơi giới hạn thời gian \"Bảo Vật của Umapati\" và \"Phần thưởng thành tựu\", và đổi vật phẩm trong \"Điển Lễ Tiên Nữ\", bao gồm vòng mệnh SR giới hạn hoạt động \"Chân Lý Thanh Yên\", Lõi Lưu Minh, Hạt Nhân Sạch Will v.v.\n2、Trong thời gian hoạt động, hoàn thành thành tựu hoạt động còn có thể nhận avatar giới hạn hoạt động \"Tên của chìa khóa bạc: Calabu\"!\n\n<Title:Thời gian hoạt động>\n1、24/8 9:00 - 21/9 9:00 (GMT+8), tất cả lối chơi hoạt động đều có thể tham gia.\n2、21/9 9:00 - 28/9 9:00 (GMT+8), chỉ có thể tham gia \"Điển Lễ Tiên Nữ\" và phần thưởng thành tựu.\n\n<Title:Bảo Vật của Umapati>\n1、\"Bảo Vật của Umapati\" gồm 7 màn chơi, mỗi ngày tự động mở 1 màn.\n2、Mỗi lần thử thách tiêu hao \"Menophin\" × 120, thử thách thành công sẽ nhận được tiền tệ hoạt động.\n3、Sau khi hoàn thành màn chơi, mở khóa chức năng \"tái hiện\" của màn chơi đó. Lưu ý: khi sử dụng chức năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4、Có thể sử dụng Trợ Chiến của Hội Cựu Sinh Viên để giúp bạn dễ dàng vượt qua màn hơn.\n\n<Title: Điển Lễ Tiên Nữ>\n1、\"Điển Lễ Tiên Nữ\" có tổng cộng ba cửa hàng, thời gian mở như sau:\n·\"Phước Lành Tuyết Nhạt\": mở lúc 9 giờ ngày 24/8.\n·\"Phước Lành Sương Giá\": mở lúc 9 giờ ngày 25/8.\n·\"Phước Lành Thuần Bạch\": mở lúc 9 giờ ngày 26/8.\n2、Mỗi lần \"Thụ Phước\" tiêu hao \"Táo Đỏ\"/\"Táo Vàng\"/\"Táo Đường\" × 750, ngẫu nhiên nhận được năm vật phẩm phần thưởng trong \"Điển Lễ Tiên Nữ\".\n3、Phần thưởng vật phẩm của mỗi \"Điển Lễ Tiên Nữ\" được chia thành \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\". Khi làm mới, có thể đặt số lượng còn lại của phần thưởng đặc biệt về giới hạn, cụ thể như sau:\n（1）Ba lần làm mới đầu: khi \"Đặc biệt vật phẩm\" hết số lượng, người giữ bí mật có thể chọn làm mới, sau khi làm mới số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" sẽ được đặt về giới hạn; cũng có thể chọn tiếp tục đổi, khi \"Vật phẩm bình thường\" cũng hết số lượng thì phải làm mới mới có thể tiếp tục đổi.\n（2）Từ lần làm mới thứ 3 trở đi: chỉ khi \"Vật phẩm bình thường\" hết số lượng mới có thể làm mới, làm mới sẽ đặt số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn, \"Đặc biệt vật phẩm\" không còn được làm mới.\n\n<Title:Bonus hoạt động>\n1、Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh nhất định (không yêu cầu phải xuất trận) có thể khiến việc rơi ba loại tiền tệ hoạt động trong phần thưởng nhiệm vụ màn \"Bảo Vật của Umapati\" nhận thêm bonus:\n·Thể thức tỉnh \"Calabu\": khởi linh 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n·Vòng mệnh SSR \"Lời Ngon Quả Ngọt\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n·Vòng mệnh SR \"Chân Lý Thanh Yên\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n2、Nhiều \"Bonus hoạt động\" có thể cộng dồn để tính toán.\n3、Lưu ý, phần thưởng lần hoàn thành đầu tiên ở độ khó điên cuồng không chịu ảnh hưởng của \"Bonus hoạt động\"."
  },
  Activity_145717_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_146540_ActivityName = {
    Text = "Lễ vật tưởng niệm hành trình·Bài sao VI"
  },
  Activity_146540_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_146541_ActivityName = {
    Text = "Hành Trình Cực Bắc"
  },
  Activity_146541_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1、Sau khi người giữ bí mật hoàn thành nhiệm vụ hành trình được chỉ định, có thể nhận phần thưởng trong \"Hành Trình Cực Bắc\".\n2、\"Hành Trình Cực Bắc\" mở vĩnh viễn.\n3、Sau khi mở khóa \"Hành trình Cao cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4、Lưu ý: \"Hành trình Cao cấp\" được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Mong người giữ bí mật cân nhắc tiêu dùng hợp lý."
  },
  Activity_147423_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_147423_ActivityPlot = {
    Text = "Sau khi mua, \"Mộ Tinh·Tincture\" có thể kích hoạt <BlueQuality:khởi linh 3>"
  },
  Activity_147424_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_147424_ActivityPlot = {
    Text = "Sau khi mua, \"Mộ Tinh·Tincture\" có thể kích hoạt\n<BlueQuality:Nhân cách thâm hóa +4, mở khóa bùng nổ siêu giới hạn>"
  },
  Activity_147425_ActivityName = {
    Text = "Văn bản tạm thời"
  },
  Activity_147425_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"tạm thời văn bản\", người giữ bí mật có thể sử dụng đội hình mặc định của hệ thống bao gồm Mộ Tinh·Tincture, trải nghiệm màn chơi được chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể thức tỉnh trong biên đội.\n<Title:Phần thưởng hoạt động>\n·Sau khi đạt được thử thách màn chơi lần đầu tiên, có thể nhận phần thưởng thử nghiệm tại giao diện hoạt động."
  },
  Activity_147426_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_148119_ActivityName = {
    Text = "Thời gian ngoài giờ học"
  },
  Activity_148119_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n1、Sau khi người giữ bí mật hoàn thành nhiệm vụ hành trình được chỉ định, có thể nhận phần thưởng trong \"Giờ Ra Về\".\n2、\"Giờ Ra Về\" sẽ kết thúc lúc 9:00 ngày 21 tháng 9.\n3、Sau khi mở khóa \"Hành trình Cao cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4、Lưu ý: \"Hành trình Cao cấp\" được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Mong người giữ bí mật cân nhắc tiêu dùng hợp lý."
  },
  Activity_148119_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_148887_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_148888_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_148888_ActivityPlot = {
    Text = "Sau khi mua, \"Ogier: Tử Thệ\" có thể kích hoạt\n<BlueQuality:Thâm Hóa Nhân Cách +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_148889_ActivityName = {
    Text = "Kỵ Sĩ Bóng Đêm"
  },
  Activity_148889_ActivityTips = {
    Text = "<Title:Quy tắc sự kiện>\n·Trong thời gian mở sự kiện \"Kỵ Sĩ Bóng Đêm\", Người Giữ Bí Mật có thể sử dụng đội hình mặc định có chứa Ogier: Tử Thệ để trải nghiệm không giới hạn số lần các ải chỉ định.\n·Khi trải nghiệm ải sự kiện, không thể điều chỉnh Kẻ Thức Tỉnh trong đội hình.\n<Title:Thưởng sự kiện>\n·Sau khi hoàn thành khiêu chiến ải lần đầu, có thể nhận phần thưởng chơi thử tại giao diện sự kiện."
  },
  Activity_148890_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_148890_ActivityPlot = {
    Text = "Sau khi mua, \"Ogier: Tử Thệ\" có thể kích hoạt <BlueQuality:Khai Linh 3>"
  },
  Activity_150852_ActivityName = {Text = "Họa Sĩ"},
  Activity_150852_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Họa Sĩ\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Pickman để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_150860_ActivityName = {
    Text = "Hoa Bùn Lầy"
  },
  Activity_150860_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Hoa Bùn Lầy\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Lily, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_151263_ActivityName = {
    Text = "Tái Sinh Từ Bóng Tối"
  },
  Activity_151263_ActivityTips = {
    Text = "<Title:Quy tắc sự kiện>\n1. Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành chỉ định, có thể nhận thưởng trong \"Tái Sinh Từ Bóng Tối\".\n2. \"Tái Sinh Từ Bóng Tối\" sẽ kết thúc vào lúc 9:00 ngày 19 tháng 10.\n3. Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4. Xin lưu ý: \"Kỷ Hành Cao Cấp\" mở khóa trong sự kiện này chỉ có hiệu lực trong sự kiện này. Người Giữ Bí Mật vui lòng cân nhắc tiêu dùng hợp lý."
  },
  Activity_151263_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_151299_ActivityName = {
    Text = "Phù Thủy Lúc Nửa Đêm"
  },
  Activity_151299_ActivityTips = {
    Text = "<Title: Phù Thủy Lúc Nửa Đêm>\n·Kỷ Hành giới hạn lần này bao gồm 8 gói quà, trong đó gói đầu tiên có thể nhận trực tiếp miễn phí, gói thứ 2-8 cần mua \"Phù Thủy Lúc Nửa Đêm\" mới có thể nhận.\n·Sau khi mua \"Phù Thủy Lúc Nửa Đêm\" có thể lập tức nhận thưởng gói quà thứ 2; các gói quà tiếp theo cần lần lượt chờ một khoảng thời gian nhất định mới có thể nhận.\n·Mua \"Phù Thủy Lúc Nửa Đêm\" trước 9:00 ngày 19 tháng 10 còn nhận thêm phần thưởng: Hình đại diện độc quyền \"Cấm Gõ Cửa\", \"Thư Mời Kẻ Vô Hình\"×10!\n·\"Phù Thủy Lúc Nửa Đêm\" có giới hạn thời gian mua, quá hạn sẽ không thể mua nữa. Người Giữ Bí Mật vui lòng cân nhắc mua trước 9:00 ngày 16 tháng 11. Sau khi mua, thời gian kết thúc Kỷ Hành giới hạn lần này sẽ kéo dài đến 9:00 ngày 23 tháng 11, để các Người Giữ Bí Mật có thêm thời gian nhận thưởng!"
  },
  Activity_151299_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_151848_ActivityName = {
    Text = "Nữ Phù Thủy Cóc"
  },
  Activity_151848_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Phù Thủy Cóc\" diễn ra, người giữ bí mật có thể sử dụng đội hình cài sẵn của hệ thống có Vivian để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể thức tỉnh trong biên đội.\n<Title:Thưởng hoạt động>\n·Sau lần đầu hoàn thành thử thách màn chơi, có thể nhận thưởng trải nghiệm trên giao diện hoạt động."
  },
  Activity_151849_ActivityName = {
    Text = "Và Rồi Chẳng Còn Ai"
  },
  Activity_151849_ActivityPlot = {
    Text = "Trong căn nhà gỗ nhỏ màu cam ấm áp, tiểu nữ phù thủy ẩn cư cúi người ngủ say trong nồi luyện.\nTrong rạp hát rối loạn trong đầu nàng, một vở kịch khác biệt đang được trình diễn."
  },
  Activity_151849_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện chỉ có thể tham gia \"Vạc Chế Phép\""
  },
  Activity_151849_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thu thập tiền hoạt động \"Dấu Ấn Cóc Đen\", \"Dấu Ấn Cóc Trắng\", \"Dấu Ấn Cóc Xinh Đẹp\" thông qua gameplay giới hạn thời gian \"Đêm Của Sát Nhân\" và \"Thưởng thành tựu\", rồi dùng chúng tại \"Vạc Chế Phép\" để đổi vật phẩm, bao gồm vòng mệnh SR giới hạn hoạt động \"Công Chúa Và Hốc Cây\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v.v.\n2. Trong thời gian hoạt động, \"Duy thức tiềm hành: Nhật Ký của Công Chúa\" được mở khóa miễn phí trong thời gian giới hạn. Hoàn thành thành tựu hoạt động còn có thể nhận ảnh đại diện giới hạn hoạt động \"Tên của chìa khóa bạc: Vivian\"!\n\n<Title:Thời gian hoạt động>\n1. Từ 09:00 ngày 19 tháng 10 đến 09:00 ngày 16 tháng 11 (GMT+8), có thể tham gia toàn bộ gameplay hoạt động.\n2. Từ 09:00 ngày 16 tháng 11 đến 09:00 ngày 23 tháng 11, chỉ có thể tham gia \"Vạc Chế Phép\" và Thưởng thành tựu.\n\n<Title:Đêm Của Sát Nhân>\n1. \"Đêm Của Sát Nhân\" gồm 7 màn chơi, cứ mỗi 1 ngày tự động mở 1 màn.\n2. Mỗi lần khiêu chiến tiêu hao 120 \"Menophin\"; khiêu chiến thành công sẽ nhận tiền hoạt động.\n3. Sau khi Hoàn thành màn chơi, mở khóa chức năng \"tái hiện\" của màn đó. Xin lưu ý: Khi dùng chức năng \"tái hiện\", sẽ không nhận được tỷ lệ đồng điều.\n4. Có thể dùng trợ chiến từ Hội Cựu Sinh Viên để vượt màn dễ dàng hơn.\n\n<Title:Vạc Chế Phép>\n1. \"Vạc Chế Phép\" có tổng cộng ba cửa hàng, thời gian mở như sau:\n·\"Quyết Đấu\": Mở lúc 09:00 ngày 19 tháng 10.\n·\"Cảm Tử\": Mở lúc 09:00 ngày 20 tháng 10.\n·\"Đến Khi Cái Chết Chia Lìa\": Mở lúc 09:00 ngày 21 tháng 10.\n2. Mỗi lần \"Luyện thuốc\" tiêu hao 750 \"Dấu Ấn Cóc Đen\"/\"Dấu Ấn Cóc Trắng\"/\"Dấu Ấn Cóc Xinh Đẹp\", ngẫu nhiên nhận 5 phần thưởng vật phẩm trong \"Vạc Chế Phép\".\n3. Phần thưởng vật phẩm của mỗi \"Vạc Chế Phép\" được chia thành \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\". Khi đặt lại, số lượng vật phẩm đặc biệt còn lại có thể được đặt lại về giới hạn tối đa. Quy tắc cụ thể như sau:\n(1) Hai lần đặt lại đầu tiên: Khi \"Đặc biệt vật phẩm\" không còn số lượng, người giữ bí mật có thể chọn đặt lại; sau khi đặt lại, số lượng \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" còn lại sẽ được đặt lại về giới hạn tối đa. Cũng có thể chọn tiếp tục \"Luyện thuốc\"; khi \"Vật phẩm bình thường\" cũng không còn số lượng, phải đặt lại mới có thể tiếp tục \"Luyện thuốc\".\n(2) Từ lần đặt lại thứ 3 trở đi: Chỉ có thể đặt lại khi \"Vật phẩm bình thường\" không còn số lượng. Việc đặt lại sẽ đưa số lượng \"Vật phẩm bình thường\" còn lại về giới hạn tối đa; \"Đặc biệt vật phẩm\" sẽ không được đặt lại nữa.\n\n<Title:Tăng thưởng hoạt động>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không cần ra trận) sẽ giúp tăng thêm lượng \"Dấu Ấn Cóc Đen\", \"Dấu Ấn Cóc Trắng\", \"Dấu Ấn Cóc Xinh Đẹp\" rơi ra từ thưởng nhiệm vụ màn chơi \"Đêm Của Sát Nhân\". Mức tăng cụ thể như sau:\n·Thể thức tỉnh \"Vivian\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·Vòng mệnh SSR \"Câu Đố Của Tiên Tri\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·Vòng mệnh SR \"Công Chúa Và Hốc Cây\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n2. \"Tăng thưởng hoạt động\" từ các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Tăng thưởng hoạt động\".\n\n<Title:Duy thức tiềm hành>\n1. Trong thời gian hoạt động, \"Nhật Ký của Công Chúa\" có thể được mở khóa miễn phí.\n2. Sau khi hoạt động kết thúc, tiến độ điều tra của \"Nhật Ký của Công Chúa\" sẽ được giữ lại. Hoàn thành các Điều tra sự kiện chưa hoàn thành trong thời gian hoạt động vẫn có thể nhận phần thưởng điều tra như trong thời gian hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"Nhật Ký của Công Chúa\", sau khi hoạt động kết thúc vẫn có thể tiêu hao 3 \"điểm khởi đầu thực tế\" để mở khóa.\n3. Dù có trong thời gian hoạt động hay không, sau khi Hoàn thành \"Duy thức tiềm hành: Nhật Ký của Công Chúa\" đều có thể nhận \"Mật lệnh: Cái Ác Từ Màn Đêm\"."
  },
  Activity_151849_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_151850_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_151850_ActivityPlot = {
    Text = "Sau khi mua, \"Vivian\" có thể kích hoạt <BlueQuality:khởi linh 3>"
  },
  Activity_151851_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_151852_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_151852_ActivityPlot = {
    Text = "Sau khi mua, \"Vivian\" có thể kích hoạt\n<BlueQuality:thâm hóa nhân cách +4, mở khóa bùng nổ siêu giới hạn>"
  },
  Activity_152045_ActivityName = {
    Text = "Vinh Quang Lụi Tàn"
  },
  Activity_152045_ActivityPlot = {
    Text = "Từ xưa đến nay, vô số thi nhân ca ngợi mỹ danh của kỵ sĩ, biên soạn câu chuyện của họ thành những khúc ca tựa giấc mộng.\nChỉ là, cũng có người ngay từ lúc khởi hành, đã mất đi tư cách để mộng mơ."
  },
  Activity_152045_ActivityStageEndContent = {
    Text = "Sự kiện Đã kết thúc, hiện chỉ có thể tham gia \"Ba Lô Của Thương Nhân Du Mục\""
  },
  Activity_152045_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1. Trong thời gian sự kiện, Người Giữ Bí Mật có thể thu thập tiền sự kiện \"Huy Hiệu Ngày Cũ\" thông qua lối chơi giới hạn thời gian \"Hành Trình Tìm Chén Thánh\" và \"Thưởng Thành Tựu\". \"Huy Hiệu Ngày Cũ\" có thể dùng đổi thưởng hậu hĩnh trong \"Túi Du Thương\", bao gồm Vòng Mệnh SR giới hạn sự kiện \"Quá Khứ Ám Ảnh\", \"Lõi Vô Cấu\", \"Lõi Quang Minh\", \"Mảnh Đá Hiền Triết\", \"Tinh Thể Phỏng Sinh\", v.v.\n2. Trong thời gian sự kiện, hoàn thành nhiệm vụ trong \"Thưởng Thành Tựu\" có thể nhận khung hình đại diện giới hạn sự kiện \"Nhân Danh Ngân Khóa: Ogier: Tử Thệ\", Vòng Mệnh SR giới hạn sự kiện \"Quá Khứ Ám Ảnh\", Lõi Bạc và lượng lớn tiền sự kiện \"Huy Hiệu Ngày Cũ\".\n\n<Title:Thời gian sự kiện>\n1. 9:00 ngày 21 tháng 9 - 9:00 ngày 19 tháng 10 (GMT+8), mở toàn bộ nội dung sự kiện.\n2. 9:00 ngày 19 tháng 10 - 9:00 ngày 26 tháng 10 (GMT+8), chỉ giữ lại \"Túi Du Thương\" và \"Thưởng Thành Tựu\", các nội dung khác đều đã kết thúc và không thể tham gia.\n\n<Title: Hành Trình Tìm Chén Thánh>\n1. \"Hành Trình Tìm Chén Thánh\" bao gồm 9 ải, mỗi ngày tự động mở 1 ải.\n2. Mỗi lần khiêu chiến tiêu hao \"Endorphin\"× 120. Khiêu chiến các ải khác nhau ngoài nhận các nguyên liệu rơi ra khác nhau còn nhận được tiền sự kiện \"Huy Hiệu Ngày Cũ\".\n3. Ải sự kiện lần này là ải nguyên liệu chiến đấu trực tiếp, sau khi vượt ải có thể tái hiện! Mỗi lần \"Tái Hiện\" tiêu hao \"Endorphin\"× 120.\n4. Xin lưu ý: Khi sử dụng tính năng \"Tái Hiện\", không thể nhận Tỉ Lệ Đồng Điệu.\n\n<Title: Tăng Ích Sự Kiện>\n1. Người Giữ Bí Mật sở hữu Kẻ Thức Tỉnh hoặc Vòng Mệnh chỉ định (không yêu cầu xuất trận) có thể tăng thêm lượng rơi \"Huy Hiệu Ngày Cũ\" từ phần thưởng ải \"Hành Trình Tìm Chén Thánh\" (bao gồm cả Tái Hiện), tăng ích cụ thể như sau:\n·Kẻ Thức Tỉnh \"Ogier: Tử Thệ\": Khai Linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·Vòng Mệnh SSR \"Kỵ Sĩ Hướng Dương\": Xếp Vị 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·Vòng Mệnh SR \"Quá Khứ Ám Ảnh\": Xếp Vị 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n2. \"Tăng Ích Sự Kiện\" từ các Kẻ Thức Tỉnh khác nhau sẽ được tính theo hình thức cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến vượt ải lần đầu ở độ khó Điên Cuồng sẽ không chịu ảnh hưởng của \"Tăng Ích Sự Kiện\".\n\n<Title: Túi Du Thương>\n1. \"Túi Du Thương\" chỉ mở từ 9:00 ngày 21 tháng 9 - 9:00 ngày 26 tháng 10 (GMT+8).\n2. Sau 9:00 ngày 26 tháng 10 (GMT+8), số \"Huy Hiệu Ngày Cũ\" chưa đổi còn lại sẽ được thu hồi theo tỉ lệ mỗi huy hiệu đổi thành \"Phiếu Vàng Hoa Hồng\"× 40, Người Giữ Bí Mật vui lòng chú ý kiểm tra thư."
  },
  Activity_152045_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_152381_ActivityName = {
    Text = "Văn bản tạm thời"
  },
  Activity_152381_ActivityTips = {
    Text = "<Title:Văn bản tạm thời>\n·Hành Trình Giới Hạn lần này gồm 8 gói quà. Gói quà đầu tiên có thể nhận miễn phí ngay, gói thứ 2-8 cần mua \"Văn bản tạm thời\" mới có thể nhận.\n·Sau khi mua \"Văn bản tạm thời\", có thể nhận ngay phần thưởng gói quà thứ 2; các gói quà tiếp theo cần chờ một khoảng thời gian nhất định mới có thể nhận.\n·Mua \"Văn bản tạm thời\" trước 9:00 ngày 30 tháng 11 còn có thể nhận thêm phần thưởng: ảnh đại diện độc quyền \"Văn bản tạm thời\", 10 \"Lời mời của Người Vô Hình\"!\n·\"Văn bản tạm thời\" chỉ có thể mua trong thời hạn quy định, quá hạn sẽ không thể mua. Người giữ bí mật vui lòng cân nhắc mua trước 9:00 ngày 4 tháng 1. Sau khi mua, thời gian kết thúc của Hành Trình Giới Hạn lần này sẽ được kéo dài đến 9:00 ngày 11 tháng 1, để mọi người có thêm thời gian nhận thưởng!"
  },
  Activity_152381_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_152738_ActivityName = {
    Text = "Văn bản tạm thời"
  },
  Activity_152738_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Văn bản tạm thời\" diễn ra, người giữ bí mật có thể sử dụng đội hình cài sẵn của hệ thống có Thái Tuế để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể thức tỉnh trong biên đội.\n<Title:Thưởng hoạt động>\n·Sau lần đầu hoàn thành thử thách màn chơi, có thể nhận thưởng trải nghiệm trên giao diện hoạt động."
  },
  Activity_152813_ActivityName = {
    Text = "Văn bản tạm thời"
  },
  Activity_152813_ActivityPlot = {
    Text = "Văn bản tạm thời"
  },
  Activity_152813_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện chỉ có thể tham gia \"Cửa Hàng Đổi Quà hoạt động Thái Tuế\""
  },
  Activity_152813_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thu thập tiền hoạt động \"Xu hoạt động Thái Tuế\" thông qua gameplay giới hạn thời gian \"Gameplay hoạt động Thái Tuế\" và \"Thưởng thành tựu\". Có thể dùng \"Xu hoạt động Thái Tuế\" tại \"Cửa Hàng Đổi Quà hoạt động Thái Tuế\" để đổi nhiều phần thưởng hấp dẫn, bao gồm vòng mệnh SR giới hạn hoạt động \"Vòng mệnh SR Thái Tuế\", \"Hạt Nhân Sạch Will\", \"Lõi Lưu Minh\", \"Phân mảnh đá hiền\", \"Tinh thể mịn\" và nhiều phần thưởng khác.\n2. Trong thời gian hoạt động, hoàn thành nhiệm vụ \"Thưởng thành tựu\" sẽ nhận được ảnh đại diện giới hạn hoạt động \"Tên của chìa khóa bạc: Thái Tuế\", vòng mệnh SR giới hạn hoạt động \"Vòng mệnh SR Thái Tuế\", bạc tâm và rất nhiều tiền hoạt động \"Xu hoạt động Thái Tuế\".\n\n<Title:Thời gian hoạt động>\n1. Từ 9:00 ngày 25 tháng 1 đến 9:00 ngày 22 tháng 2 (GMT+8), có thể tham gia toàn bộ nội dung hoạt động.\n2. Từ 9:00 ngày 22 tháng 2 đến 9:00 ngày 1 tháng 3 (GMT+8), chỉ còn \"Cửa Hàng Đổi Quà hoạt động Thái Tuế\" và \"Thưởng thành tựu\"; các nội dung khác đã kết thúc và không thể tham gia.\n\n<Title:Văn bản tạm thời>\n1. \"Tên lối vào Màn chơi hoạt động Thái Tuế\" gồm 9 màn chơi, mỗi ngày tự động mở 1 màn.\n2. Mỗi lần khiêu chiến tiêu hao 120 \"Menophin\"; khiêu chiến các màn chơi khác nhau sẽ nhận được nguyên liệu rơi khác nhau, đồng thời nhận tiền hoạt động \"Xu hoạt động Thái Tuế\".\n3. Các màn chơi hoạt động lần này là màn chơi nguyên liệu chiến đấu trực tiếp. Sau khi Hoàn thành, có thể tái hiện! Mỗi lần \"tái hiện\" tiêu hao 120 \"Menophin\".\n4. Xin lưu ý: Khi dùng chức năng \"tái hiện\", sẽ không nhận được tỷ lệ đồng điều.\n\n<Title:Tăng thưởng hoạt động>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không cần ra trận) sẽ giúp tăng thêm lượng \"Xu hoạt động Thái Tuế\" rơi ra từ thưởng nhiệm vụ của Màn chơi \"Tên lối vào Màn chơi hoạt động Thái Tuế\" (bao gồm cả tái hiện). Mức tăng cụ thể như sau:\n·Thể thức tỉnh \"Thái Tuế\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·Vòng mệnh SSR \"Vũ khí chuyên dụng Thái Tuế\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·Vòng mệnh SR \"Vòng mệnh SR Thái Tuế\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n2. \"Tăng thưởng hoạt động\" từ các Thể thức tỉnh khác nhau sẽ được cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Tăng thưởng hoạt động\".\n\n<Title:Túi hành trang của thương nhân du hành>\n1. \"Cửa Hàng Đổi Quà hoạt động Thái Tuế\" chỉ mở từ 9:00 ngày 25 tháng 1 đến 9:00 ngày 1 tháng 3 (GMT+8).\n2. Sau 9:00 ngày 1 tháng 3 (GMT+8), số \"Xu hoạt động Thái Tuế\" chưa đổi sẽ được thu hồi theo tỷ lệ mỗi xu đổi được 40 \"Vé hoa hồng vàng\". Người giữ bí mật vui lòng kiểm tra thư."
  },
  Activity_152813_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_152953_ActivityName = {
    Text = "Nhà Giải Phẫu Linh Hồn"
  },
  Activity_152953_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n1. Sau khi hoàn thành nhiệm vụ Hành Trình được chỉ định, người giữ bí mật có thể nhận thưởng trong \"Nhà Giải Phẫu Linh Hồn\".\n2. \"Nhà Giải Phẫu Linh Hồn\" sẽ kết thúc lúc 9:00 ngày 16 tháng 11.\n3. Sau khi mở khóa \"Hành trình Cao cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4. Xin lưu ý: \"Hành trình Cao cấp\" được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Người giữ bí mật vui lòng cân nhắc chi tiêu hợp lý."
  },
  Activity_152953_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_153012_ActivityName = {
    Text = "Mặt tối của bức tranh·klon"
  },
  Activity_153012_ActivityPlot = {
    Text = "Một đợt nổ hạt nhân của sắc màu, một cuộc điên cuồng của hình thức.\nBức tranh gần như bình thường, bị sự chảy máu tô vẽ lên,\nDưới lưỡi dao, những linh hồn run rẩy thì thào trên bề mặt tối tăm của vải.\nNghệ thuật chân thực và hoàn hảo nhất ẩn mình sau sự điên cuồng và vô lý,\nChỉ có sự điên cuồng xé toạc bề ngoài, mới có thể nhìn thấy bên trong của thế giới."
  },
  Activity_153012_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện chỉ có thể tham gia \"Xưởng vẽ của Pikeman\""
  },
  Activity_153012_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thu thập tiền hoạt động \"Nhiễm chân thực\", \"Nhiễm mộng ảo\", \"Nhiễm điên cuồng\" thông qua gameplay giới hạn thời gian \"Cuộn tranh dị giới\" và \"Thưởng thành tựu\". Có thể dùng \"Nhiễm chân thực\", \"Nhiễm mộng ảo\", \"Nhiễm điên cuồng\" tại \"Phòng tranh của Pickman\" để mua vật phẩm, bao gồm vòng mệnh SR giới hạn hoạt động \"Cây cọ khát khao\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v.v.\n2. Trong thời gian hoạt động, \"Duy thức tiềm hành: Họa thế dị\" được mở khóa miễn phí trong thời gian giới hạn. Hoàn thành thành tựu hoạt động còn có thể nhận ảnh đại diện giới hạn hoạt động \"Tên của chìa khóa bạc: Pickman\"!\n\n<Title:Thời gian hoạt động>\n1. Từ 9:00 ngày 2 tháng 11 đến 9:00 ngày 30 tháng 11 (GMT+8), có thể tham gia toàn bộ gameplay hoạt động.\n2. Từ 9:00 ngày 30 tháng 11 đến 9:00 ngày 7 tháng 12 (GMT+8), chỉ có thể tham gia \"Phòng tranh của Pickman\" và Thưởng thành tựu.\n\n<Title:Cuộn tranh dị giới>\n1. \"Cuộn tranh dị giới\" gồm 7 màn chơi, cứ mỗi 1 ngày tự động mở 1 màn.\n2. Mỗi lần khiêu chiến tiêu hao 120 \"Menophin\"; khiêu chiến thành công sẽ nhận tiền hoạt động.\n3. Sau khi Hoàn thành màn chơi, mở khóa chức năng \"tái hiện\" của màn đó. Xin lưu ý: Khi dùng chức năng \"tái hiện\", sẽ không nhận được tỷ lệ đồng điều.\n4. Có thể dùng trợ chiến từ Hội Cựu Sinh Viên để vượt màn dễ dàng hơn.\n\n<Title:Phòng tranh của Pickman>\n1. \"Phòng tranh của Pickman\" có tổng cộng ba cửa hàng, thời gian mở như sau:\n·\"Phòng tranh chân thực\": Mở lúc 9 giờ ngày 2 tháng 11.\n·\"Phòng tranh ảo mộng\": Mở lúc 9 giờ ngày 3 tháng 11.\n·\"Hội họa điên cuồng\": Mở lúc 9 giờ ngày 4 tháng 11.\n2. Mỗi lần đổi tiêu hao 750 \"Nhiễm chân thực\"/\"Nhiễm mộng ảo\"/\"Nhiễm điên cuồng\", ngẫu nhiên nhận 5 phần thưởng vật phẩm trong phòng tranh.\n3. Phần thưởng vật phẩm của mỗi phòng tranh được chia thành \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\". Khi đặt lại, số lượng vật phẩm đặc biệt còn lại có thể được đặt lại về giới hạn tối đa. Quy tắc cụ thể như sau:\n(1) Hai lần đặt lại đầu tiên: Khi \"Đặc biệt vật phẩm\" không còn số lượng, người giữ bí mật có thể chọn đặt lại; sau khi đặt lại, số lượng \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" còn lại sẽ được đặt lại về giới hạn tối đa. Cũng có thể chọn tiếp tục đổi; khi \"Vật phẩm bình thường\" cũng không còn số lượng, phải đặt lại mới có thể tiếp tục đổi.\n(2) Từ lần đặt lại thứ 3 trở đi: Chỉ có thể đặt lại khi \"Vật phẩm bình thường\" không còn số lượng. Việc đặt lại sẽ đưa số lượng \"Vật phẩm bình thường\" còn lại về giới hạn tối đa; \"Đặc biệt vật phẩm\" sẽ không được đặt lại nữa.\n\n<Title:Tăng thưởng hoạt động>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không cần ra trận) sẽ giúp tăng thêm lượng \"Nhiễm chân thực\", \"Nhiễm mộng ảo\", \"Nhiễm điên cuồng\" rơi ra từ thưởng nhiệm vụ màn chơi \"Cuộn tranh dị giới\". Mức tăng cụ thể như sau:\n·Thể thức tỉnh \"Pickman\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·Vòng mệnh SSR \"Bất thường của Chủ nghĩa Hiện thực\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·Vòng mệnh SR \"Cây cọ khát khao\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n2. \"Tăng thưởng hoạt động\" từ các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Tăng thưởng hoạt động\".\n\n<Title:Duy thức tiềm hành>\n1. Trong thời gian hoạt động, \"Duy thức tiềm hành: Họa thế dị\" có thể được mở khóa miễn phí.\n2. Sau khi hoạt động kết thúc, tiến độ điều tra của \"Duy thức tiềm hành: Họa thế dị\" sẽ được giữ lại. Hoàn thành các Điều tra sự kiện chưa hoàn thành trong thời gian hoạt động vẫn có thể nhận phần thưởng điều tra như trong thời gian hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"Duy thức tiềm hành: Họa thế dị\", sau khi hoạt động kết thúc vẫn có thể tiêu hao 3 \"điểm khởi đầu thực tế\" để mở khóa.\n4. Dù có trong thời gian hoạt động hay không, sau khi Hoàn thành \"Duy thức tiềm hành: Họa thế dị\" đều có thể nhận \"Mật lệnh: Sắc màu của thế giới hư ảo\"."
  },
  Activity_153012_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_153013_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_153830_ActivityName = {
    Text = "Văn bản tạm thời"
  },
  Activity_153830_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"tạm thời văn bản\", người giữ bí mật có thể sử dụng đội hình mặc định của hệ thống bao gồm Mộ Tinh·Tincture, trải nghiệm màn chơi được chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể thức tỉnh trong biên đội.\n<Title:Phần thưởng hoạt động>\n·Sau khi đạt được thử thách màn chơi lần đầu tiên, có thể nhận phần thưởng thử nghiệm tại giao diện hoạt động."
  },
  Activity_153831_ActivityName = {
    Text = "Văn bản tạm thời"
  },
  Activity_153831_ActivityPlot = {
    Text = "Văn bản tạm thời"
  },
  Activity_153831_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"văn bản tạm thời\""
  },
  Activity_153831_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\nVăn bản tạm thời"
  },
  Activity_153831_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_153832_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_153832_ActivityPlot = {
    Text = "Sau khi mua, \"Thần Vương·Tulô\" có thể kích hoạt\n<BlueQuality:Nhân cách thâm hóa +4, mở khóa Bùng nổ siêu giới hạn>"
  },
  Activity_153833_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_153833_ActivityPlot = {
    Text = "Sau khi mua, \"Thần Vương·Tulô\" có thể kích hoạt <BlueQuality:khởi linh 3>"
  },
  Activity_153980_ActivityName = {
    Text = "Gói Quà Quay Lại"
  },
  Activity_15788_ActivityName = {
    Text = "Mỹ Học Giả Kim"
  },
  Activity_15788_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Mỹ Học Giả Kim\", sau khi Người Giữ Bí Mật vượt qua \"Tìm Kiếm Kim Quyển\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng kịp thời nhé～"
  },
  Activity_15791_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_15791_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", sau khi Thủ Mật Nhân hoàn thành \"Chế Tễ Tôi Luyện\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào 9 giờ sáng ngày hôm sau(GMT+8), Thủ Mật Nhân nhớ sử dụng kịp thời nhé～"
  },
  Activity_15793_ActivityName = {
    Text = "Bóng tối của thị trấn mưa"
  },
  Activity_15793_ActivityPlot = {
    Text = "Mỗi đêm mưa rơi, đều đi kèm với thất ý và cô liêu.\nCó người mất đi tình yêu, có người mất đi tôn nghiêm.\nCòn có người mất đi đầu của chính mình."
  },
  Activity_15793_ActivityTips = {
    Text = "<Title:Điều kiện tham gia>\n·Hoàn thành \"Hành Động Điều Tra\" 2-9·Thường sau đó có thể tham gia.\n<Title:Sự kiện Điều Tra>\n·Trong thời gian hoạt động, mỗi ngày sẽ mở một sự kiện điều tra mới trong \"U Ảnh Vũ Trấn\", Thủ Mật Nhân không cần tiêu hao vật tư để mở khóa và tiến hành điều tra, hoàn thành sự kiện điều tra có thể nhận được Vô Cấu Chi Tâm, Huy Chương Điều Tra và kinh nghiệm Thủ Mật Nhân cùng các phần thưởng điều tra khác.\n·Sau khi hoạt động kết thúc, tiến độ điều tra của \"U Ảnh Vũ Trấn\" sẽ được giữ lại, Thủ Mật Nhân có thể tiêu hao Dung Thực Chi Châu trong Đặc Khiển Kỷ Lục để mở khóa các cuộc điều tra chưa mở khóa, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian hoạt động.<Title:Phần thưởng giới hạn>\n·Trong thời gian hoạt động sẽ mở phần thưởng giới hạn, Thủ Mật Nhân sau khi vượt qua chế độ Thường của \"U Ảnh Vũ Trấn\" và hoàn thành sự kiện điều tra của \"U Ảnh Vũ Trấn\", có thể nhận được phần thưởng Vô Cấu Chi Tâm, Hiền Giả Chi Thạch và Ngân Tâm! Phần thưởng giới hạn chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận thưởng."
  },
  Activity_15793_UnlockConditionExplanation = {
    Text = "Hoàn thành \"điều tra hành động\" 2-9·bình thường sau đó mở khóa"
  },
  Activity_15797_ActivityName = {
    Text = "Chúa Tể Trầm Ngủ"
  },
  Activity_15797_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Chúa Tể Trầm Ngủ\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Cthulhu, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_15805_ActivityName = {
    Text = "Hành trình sương mù"
  },
  Activity_15805_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Vụ Đô Kỷ Hành\".\n2.\"Vụ Đô Kỷ Hành\" mở vĩnh viễn.\n3. Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4. Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Người Giữ Bí Mật hãy cân nhắc chi tiêu hợp lý."
  },
  Activity_15809_ActivityName = {
    Text = "Mầm Sao (Đã hết hạn)"
  },
  Activity_15809_ActivityTips = {
    Text = "Quy tắc hoạt động:\nSau khi Người Giữ Bí Mật hoàn thành nhiệm vụ chỉ định, có thể nhận thưởng trong \"Mầm Sao\"."
  },
  Activity_15818_ActivityName = {
    Text = "Người Điêu Khắc (Đã hết hạn)"
  },
  Activity_15818_ActivityTips = {
    Text = "Quy tắc hoạt động:\nSau khi Người Giữ Bí Mật hoàn thành nhiệm vụ chỉ định, có thể nhận thưởng trong \"Người Điêu Khắc\"."
  },
  Activity_15821_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_15821_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_15825_ActivityName = {
    Text = "Thi Thiên Vô Danh (Đã hết hạn)"
  },
  Activity_15825_ActivityTips = {
    Text = "Quy tắc hoạt động:\nSau khi Người Giữ Bí Mật hoàn thành nhiệm vụ chỉ định, có thể nhận thưởng trong \"Thi Thiên Vô Danh\"."
  },
  Activity_15828_ActivityName = {
    Text = "Lễ Nhập Học"
  },
  Activity_15828_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Khi cấp độ điều tra của Người Giữ Bí Mật đạt 5/15/25/35/45/55, có thể nhận thưởng trong \"Lễ Nhập Học\".\n2. Có thể nhận kinh nghiệm Người Giữ Bí Mật thông qua các màn chơi điều tra, diễn tập giữa màn."
  },
  Activity_20344_ActivityName = {
    Text = "Vô Quang Sơ Kiến"
  },
  Activity_20344_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Vô Quang Sơ Kiến\".\n2,\"Vô Quang Sơ Kiến\" mở vĩnh viễn."
  },
  Activity_20683_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_20683_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", sau khi Thủ Mật Nhân hoàn thành \"Duy Độ Tàn Tượng\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào 9 giờ sáng ngày hôm sau(GMT+8), Thủ Mật Nhân nhớ sử dụng kịp thời nhé～"
  },
  Activity_20684_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_20684_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hóa\", sau khi Người Giữ Bí Mật vượt qua \"Họng Schwarzschild\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng kịp thời nhé～"
  },
  Activity_20685_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_20685_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", sau khi Thủ Mật Nhân hoàn thành \"Khí Chất Tàn Tượng\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào 9 giờ sáng ngày hôm sau(GMT+8), Thủ Mật Nhân nhớ sử dụng kịp thời nhé～"
  },
  Activity_20686_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_20686_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hóa\", sau khi Người Giữ Bí Mật vượt qua \"Phế Tích Pohnpei\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng kịp thời nhé～"
  },
  Activity_20687_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_20687_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hóa\", sau khi Người Giữ Bí Mật vượt qua \"Hỗn Loạn Tập Quần\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng kịp thời nhé～"
  },
  Activity_20688_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_20688_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hóa\", sau khi Người Giữ Bí Mật vượt qua \"Sào Huyệt Giun\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng kịp thời nhé～"
  },
  Activity_20689_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_20689_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", sau khi Thủ Mật Nhân hoàn thành \"Hải Uyên Tàn Tượng\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào 9 giờ sáng ngày hôm sau(GMT+8), Thủ Mật Nhân nhớ sử dụng kịp thời nhé～"
  },
  Activity_20690_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_20690_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", sau khi Thủ Mật Nhân hoàn thành \"Hỗn Trọc Tàn Tượng\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào 9 giờ sáng ngày hôm sau(GMT+8), Thủ Mật Nhân nhớ sử dụng kịp thời nhé～"
  },
  Activity_20691_ActivityName = {
    Text = "Ma Nữ Săn Sọ"
  },
  Activity_20691_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Ma Nữ Săn Sọ\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Daphodel, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_21502_ActivityName = {
    Text = "Sứ Đồ Biển Cả"
  },
  Activity_21502_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Sứ Đồ Biển Cả\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Miriam để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_21781_ActivityName = {
    Text = "Nghiên Tập Tự Chọn"
  },
  Activity_21781_ActivityPlot = {
    Text = "Hoàn thành nhiệm vụ, có thể tự chọn thể thức tỉnh cụ thể trong \"Giới Vực Nghiên Tập\" hoặc Mệnh Luân cụ thể trong \"Luân Chuyển Chi Tướng\"!"
  },
  Activity_21781_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Tích lũy thức tỉnh 50 lần, tích lũy đăng nhập 3 ngày, tích lũy đăng nhập 7 ngày, có thể nhận phần thưởng \"Nguyên Chất Lạc Viên\".\"Nguyên Chất Lạc Viên\" có thể sử dụng trong \"Vật tư: Vật phẩm tiêu hao\", sau khi sử dụng có thể tự chọn 1 thể thức tỉnh cụ thể trong \"Giới Vực Nghiên Tập\"để thức tỉnh.\n2. Tích lũy thức tỉnh 300 lần, tích lũy thức tỉnh 1000 lần, tích lũy đăng nhập 30 ngày, có thể nhận phần thưởng \"Luân Chuyển Chi Thư\".\"Luân Chuyển Chi Thư\" có thể sử dụng trong \"Vật tư: Vật phẩm tiêu hao\", sau khi sử dụng có thể tự chọn 1 Mệnh Luân cụ thể trong \"Luân Chuyển Chi Tướng\"để nhận."
  },
  Activity_22367_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_22367_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23671_ActivityName = {
    Text = "Lặn Sâu Đối Cờ"
  },
  Activity_23671_ActivityPlot = {
    Text = "Trong thời gian sự kiện, kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm."
  },
  Activity_23671_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Lặn Sâu Đối Cờ\", kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm. Nếu đồng thời mở khóa Khóa Đề Cốt Lõi, kinh nghiệm Người Giữ Bí Mật nhận được qua con đường đó sẽ được nhân đôi rồi nhân đôi thêm lần nữa, giới hạn hàng ngày vẫn giữ nguyên 480 điểm.\n2, Kinh nghiệm nhân đôi Người Giữ Bí Mật chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng hết kịp thời nhé～"
  },
  Activity_23693_ActivityName = {
    Text = "Hậu duệ người da trắng"
  },
  Activity_23693_ActivityPlot = {
    Text = "Tương truyền bên dưới Luân Đế Ni Ân, có một cánh cửa duy nhất.\nNó dẫn đến nơi Chúa Thương Bạch ngự trị…"
  },
  Activity_23693_ActivityTips = {
    Text = "<Title:Điều kiện tham gia>\n·Có thể tham gia sau khi hoàn thành chế độ Thường của Ý Thức Tiềm Du \"Nguyện Vọng Của Kỵ Sĩ\". \n<Title:Sự kiện điều tra>\n·Trong thời gian hoạt động, mỗi ngày sẽ mở một sự kiện điều tra mới trong \"Hậu Duệ Thương Bạch\", Thủ Mật Nhân không cần tiêu hao vật tư để mở khóa tiến hành điều tra, hoàn thành sự kiện điều tra có thể nhận được Vô Cấu Chi Tâm, Huy Hiệu Điều Tra và kinh nghiệm Thủ Mật Nhân cùng các phần thưởng điều tra khác.\n·Sau khi hoạt động kết thúc, tiến độ điều tra của \"Hậu Duệ Thương Bạch\" sẽ được giữ lại, Thủ Mật Nhân có thể tiêu hao Dung Thực Chi Châu trong Ý Thức Tiềm Du để mở khóa các điều tra chưa mở khóa, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra tương tự.<Title:Phần thưởng giới hạn>\n·Trong thời gian hoạt động sẽ có phần thưởng giới hạn, Thủ Mật Nhân vượt qua chế độ Thường của \"Hậu Duệ Thương Bạch\" và hoàn thành sự kiện điều tra của \"Hậu Duệ Thương Bạch\", có thể nhận được Tất Hắc Tỏa Khấu và phần thưởng Ngân Tâm! Phần thưởng giới hạn chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận."
  },
  Activity_23693_UnlockConditionExplanation = {
    Text = "Mở khóa sau khi hoàn thành Ý Thức Tiềm Du \"Nguyện Vọng Của Kỵ Sĩ\""
  },
  Activity_23723_ActivityName = {
    Text = "Bão Tố Sắp Đến"
  },
  Activity_23723_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện, Chương 5 Hành Động Điều Tra tạm thời đóng, Chìa Khóa Lệnh \"Vĩnh Thế Chấp Niệm\" tạm thời nhận được khi hoàn thành Chương 4 Hành Động Điều Tra.\n2, Sau khi sự kiện kết thúc, Chương 5 Hành Động Điều Tra sẽ mở lại, Chìa Khóa Lệnh \"Vĩnh Thế Chấp Niệm\" vẫn cần hoàn thành Chương 5 Hành Động Điều Tra để nhận.\n3, Ngoài ra, phần thưởng thành tựu Chương 5, phần thưởng thành tựu màn chơi, phần thưởng khám phá, phần thưởng hoàn thành đã đạt được trước đó sẽ được giữ lại. Khi mở lại(kế hoạch hiện tại là ngày 27 tháng 12), tiến độ đã hoàn thành sẽ được giữ nguyên tối đa, không cần hoàn thành lại."
  },
  Activity_23870_ActivityName = {
    Text = "Suy Diễn Pha Vị"
  },
  Activity_23870_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện, hoàn thành nhiệm vụ sự kiện để nhận phần thưởng.\n2, Sau khi sự kiện kết thúc, phần thưởng chưa nhận sẽ không thể nhận lại được, Người Giữ Bí Mật hãy nhớ nhận kịp thời nhé～"
  },
  Activity_23936_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23936_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hải Uyên\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23937_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23937_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Cụm Hỗn Loạn\" sẽ nhận thêm 50% phần thưởng nguyên liệu(ngoại trừ kinh nghiệm Người Giữ Bí Mật, Phiếu Vàng Tường Vi), không giới hạn số lần mỗi ngày."
  },
  Activity_23938_ActivityName = {
    Text = "Lặn Sâu Đối Cờ"
  },
  Activity_23938_ActivityPlot = {
    Text = "Trong thời gian sự kiện, kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm."
  },
  Activity_23938_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Lặn Sâu Đối Cờ\", kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm. Nếu đồng thời mở khóa Khóa Đề Cốt Lõi, kinh nghiệm Người Giữ Bí Mật nhận được qua con đường đó sẽ được nhân đôi rồi nhân đôi thêm lần nữa, giới hạn hàng ngày vẫn giữ nguyên 480 điểm.\n2, Kinh nghiệm nhân đôi Người Giữ Bí Mật chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng hết kịp thời nhé～"
  },
  Activity_23939_ActivityName = {
    Text = "Lặn Sâu Đối Cờ"
  },
  Activity_23939_ActivityPlot = {
    Text = "Trong thời gian sự kiện, kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm."
  },
  Activity_23939_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Lặn Sâu Đối Cờ\", kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm. Nếu đồng thời mở khóa Khóa Đề Cốt Lõi, kinh nghiệm Người Giữ Bí Mật nhận được qua con đường đó sẽ được nhân đôi rồi nhân đôi thêm lần nữa, giới hạn hàng ngày vẫn giữ nguyên 480 điểm.\n2, Kinh nghiệm nhân đôi Người Giữ Bí Mật chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng hết kịp thời nhé～"
  },
  Activity_23940_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_23940_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", sau khi Thủ Mật Nhân hoàn thành \"Chế Tễ Tôi Luyện\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào 9 giờ sáng ngày hôm sau(GMT+8), Thủ Mật Nhân nhớ sử dụng kịp thời nhé～"
  },
  Activity_23941_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23941_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Họng Schwarzschild\" sẽ nhận thêm 50% phần thưởng nguyên liệu(ngoại trừ kinh nghiệm Người Giữ Bí Mật, Phiếu Vàng Tường Vi), không giới hạn số lần mỗi ngày."
  },
  Activity_23942_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23942_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hóa\", sau khi Người Giữ Bí Mật vượt qua \"Sào Huyệt Giun\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng kịp thời nhé～"
  },
  Activity_23943_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23943_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Chiều Không\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23944_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23944_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Khí Chất\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23945_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23945_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", sau khi Thủ Mật Nhân hoàn thành \"Hỗn Trọc Tàn Tượng\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào 9 giờ sáng ngày hôm sau(GMT+8), Thủ Mật Nhân nhớ sử dụng kịp thời nhé～"
  },
  Activity_23946_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23946_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Chiều Không\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23947_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23947_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Phế Tích Pohnpei\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23948_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23948_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Cụm Hỗn Loạn\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23949_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23949_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hỗn Trọc\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23950_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23950_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hải Uyên\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23951_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23951_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Cụm Hỗn Loạn\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23953_ActivityName = {
    Text = "Lặn Sâu Đối Cờ"
  },
  Activity_23953_ActivityPlot = {
    Text = "Trong thời gian sự kiện, kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm."
  },
  Activity_23953_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Lặn Sâu Đối Cờ\", kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm. Nếu đồng thời mở khóa Khóa Đề Cốt Lõi, kinh nghiệm Người Giữ Bí Mật nhận được qua con đường đó sẽ được nhân đôi rồi nhân đôi thêm lần nữa, giới hạn hàng ngày vẫn giữ nguyên 480 điểm.\n2, Kinh nghiệm nhân đôi Người Giữ Bí Mật chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng hết kịp thời nhé～"
  },
  Activity_23954_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23954_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Cụm Hỗn Loạn\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23955_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23955_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", khi Người Giữ Bí Mật điều tra hoặc tái hiện trong \"Hải Uyên Tàn Tượng\", sẽ nhận thêm 50% phần thưởng nguyên liệu(ngoại trừ kinh nghiệm Người Giữ Bí Mật, Tường Vi Kim Quyển), không giới hạn số lần mỗi ngày."
  },
  Activity_23956_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23956_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Phế Tích Pohnpei\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23957_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_23957_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23958_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23958_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Khí Chất\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23959_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23959_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Họng Schwarzschild\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23960_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23960_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Phế Tích Pohnpei\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23961_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23961_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Cụm Hỗn Loạn\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23962_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_23962_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23963_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23963_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hải Uyên\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23964_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23964_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Chiều Không\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23965_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23965_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Cụm Hỗn Loạn\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23966_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23966_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Chiều Không\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23967_ActivityName = {
    Text = "Lặn Sâu Đối Cờ"
  },
  Activity_23967_ActivityPlot = {
    Text = "Trong thời gian sự kiện, kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm."
  },
  Activity_23967_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Lặn Sâu Đối Cờ\", kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm. Nếu đồng thời mở khóa Khóa Đề Cốt Lõi, kinh nghiệm Người Giữ Bí Mật nhận được qua con đường đó sẽ được nhân đôi rồi nhân đôi thêm lần nữa, giới hạn hàng ngày vẫn giữ nguyên 480 điểm.\n2, Kinh nghiệm nhân đôi Người Giữ Bí Mật chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng hết kịp thời nhé～"
  },
  Activity_23968_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_23968_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23969_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23969_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Họng Schwarzschild\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23970_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23970_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hải Uyên\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23971_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23971_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Chiều Không\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23972_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23972_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Sào Huyệt Giun\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23973_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23973_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", khi Người Giữ Bí Mật điều tra hoặc tái hiện trong \"Hỗn Trọc Tàn Tượng\", sẽ nhận thêm 50% phần thưởng nguyên liệu(ngoại trừ kinh nghiệm Người Giữ Bí Mật, Tường Vi Kim Quyển), không giới hạn số lần mỗi ngày."
  },
  Activity_23974_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_23974_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23975_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23975_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", sau khi Thủ Mật Nhân hoàn thành \"Khí Chất Tàn Tượng\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào 9 giờ sáng ngày hôm sau(GMT+8), Thủ Mật Nhân nhớ sử dụng kịp thời nhé～"
  },
  Activity_23976_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23976_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hải Uyên\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23977_ActivityName = {
    Text = "Mỹ Học Giả Kim"
  },
  Activity_23977_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Mỹ Học Giả Kim\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tìm Kiếm Kim Quyển\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23978_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_23978_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23979_ActivityName = {
    Text = "Mỹ Học Giả Kim"
  },
  Activity_23979_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Mỹ Học Giả Kim\", sau khi Người Giữ Bí Mật vượt qua \"Tìm Kiếm Kim Quyển\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng kịp thời nhé～"
  },
  Activity_23980_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23980_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hóa\", sau khi Người Giữ Bí Mật vượt qua \"Hỗn Loạn Tập Quần\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng kịp thời nhé～"
  },
  Activity_23981_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23981_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Chiều Không\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23982_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23982_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Sào Huyệt Giun\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23983_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23983_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", sau khi Thủ Mật Nhân hoàn thành \"Duy Độ Tàn Tượng\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào 9 giờ sáng ngày hôm sau(GMT+8), Thủ Mật Nhân nhớ sử dụng kịp thời nhé～"
  },
  Activity_23984_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23984_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Sào Huyệt Giun\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23985_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_23985_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23986_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23986_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hỗn Trọc\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23987_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_23987_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23988_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23988_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hỗn Trọc\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23989_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23989_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Sào Huyệt Giun\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23990_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23990_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Họng Schwarzschild\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23991_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23991_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Sào Huyệt Giun\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23992_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23992_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hải Uyên\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23993_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23993_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Khí Chất\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23994_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23994_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Cụm Hỗn Loạn\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23995_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23995_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Họng Schwarzschild\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23996_ActivityName = {
    Text = "Lặn Sâu Đối Cờ"
  },
  Activity_23996_ActivityPlot = {
    Text = "Trong thời gian sự kiện, kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm."
  },
  Activity_23996_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Lặn Sâu Đối Cờ\", kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm. Nếu đồng thời mở khóa Khóa Đề Cốt Lõi, kinh nghiệm Người Giữ Bí Mật nhận được qua con đường đó sẽ được nhân đôi rồi nhân đôi thêm lần nữa, giới hạn hàng ngày vẫn giữ nguyên 480 điểm.\n2, Kinh nghiệm nhân đôi Người Giữ Bí Mật chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng hết kịp thời nhé～"
  },
  Activity_23997_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23997_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Phế Tích Pohnpei\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_23998_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_23998_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", khi Người Giữ Bí Mật điều tra hoặc tái hiện trong \"Khí Chất Tàn Tượng\", sẽ nhận thêm 50% phần thưởng nguyên liệu(ngoại trừ kinh nghiệm Người Giữ Bí Mật, Tường Vi Kim Quyển), không giới hạn số lần mỗi ngày."
  },
  Activity_23999_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_23999_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Họng Schwarzschild\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24000_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24000_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hải Uyên\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24001_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24001_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Cụm Hỗn Loạn\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24002_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24002_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Khí Chất\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24003_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24003_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Sào Huyệt Giun\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24004_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24004_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Chiều Không\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24005_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24005_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Họng Schwarzschild\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24006_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24006_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Phế Tích Pohnpei\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24007_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24007_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hóa\", sau khi Người Giữ Bí Mật vượt qua \"Phế Tích Pohnpei\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng kịp thời nhé～"
  },
  Activity_24009_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24009_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Khí Chất\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24010_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24010_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hỗn Trọc\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24011_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_24011_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24012_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24012_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Khí Chất\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24013_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24013_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Họng Schwarzschild\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24014_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24014_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hỗn Trọc\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24015_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_24015_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24016_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24016_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hải Uyên\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24017_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24017_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Họng Schwarzschild\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24018_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24018_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hỗn Trọc\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24019_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24019_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", sau khi Thủ Mật Nhân hoàn thành \"Hải Uyên Tàn Tượng\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào 9 giờ sáng ngày hôm sau(GMT+8), Thủ Mật Nhân nhớ sử dụng kịp thời nhé～"
  },
  Activity_24020_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_24020_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24021_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24021_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Phế Tích Pohnpei\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24022_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_24022_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24023_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24023_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hóa\", sau khi Người Giữ Bí Mật vượt qua \"Họng Schwarzschild\", một phần phần thưởng nguyên liệu sẽ được nhân đôi, mỗi ngày được hưởng 3 lần.\n2, Số lần thưởng nhân đôi chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng kịp thời nhé～"
  },
  Activity_24025_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24025_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Phế Tích Pohnpei\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24026_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24026_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Sào Huyệt Giun\" sẽ nhận thêm 50% phần thưởng nguyên liệu(ngoại trừ kinh nghiệm Người Giữ Bí Mật, Phiếu Vàng Tường Vi), không giới hạn số lần mỗi ngày."
  },
  Activity_24027_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24027_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Sào Huyệt Giun\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24028_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24028_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Khí Chất\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24029_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24029_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Họng Schwarzschild\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24030_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24030_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hỗn Trọc\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24031_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_24031_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24032_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24032_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hải Uyên\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24033_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24033_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Khí Chất\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24034_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24034_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Phế Tích Pohnpei\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24035_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24035_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Sào Huyệt Giun\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24036_ActivityName = {
    Text = "Lặn Sâu Đối Cờ"
  },
  Activity_24036_ActivityPlot = {
    Text = "Trong thời gian sự kiện, kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm."
  },
  Activity_24036_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Lặn Sâu Đối Cờ\", kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm. Nếu đồng thời mở khóa Khóa Đề Cốt Lõi, kinh nghiệm Người Giữ Bí Mật nhận được qua con đường đó sẽ được nhân đôi rồi nhân đôi thêm lần nữa, giới hạn hàng ngày vẫn giữ nguyên 480 điểm.\n2, Kinh nghiệm nhân đôi Người Giữ Bí Mật chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng hết kịp thời nhé～"
  },
  Activity_24037_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24037_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", khi Người Giữ Bí Mật điều tra hoặc tái hiện trong \"Duy Độ Tàn Tượng\", sẽ nhận thêm 50% phần thưởng nguyên liệu(ngoại trừ kinh nghiệm Người Giữ Bí Mật, Tường Vi Kim Quyển), không giới hạn số lần mỗi ngày."
  },
  Activity_24038_ActivityName = {
    Text = "Lặn Sâu Đối Cờ"
  },
  Activity_24038_ActivityPlot = {
    Text = "Trong thời gian sự kiện, kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm."
  },
  Activity_24038_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Lặn Sâu Đối Cờ\", kinh nghiệm Người Giữ Bí Mật mà Người Giữ Bí Mật nhận được thông qua \"Huyễn Mộng Thâm Tiềm\" và\"Tương Vị Đối Dịch\" sẽ được nhân đôi, giới hạn hàng ngày tăng lên 480 điểm. Nếu đồng thời mở khóa Khóa Đề Cốt Lõi, kinh nghiệm Người Giữ Bí Mật nhận được qua con đường đó sẽ được nhân đôi rồi nhân đôi thêm lần nữa, giới hạn hàng ngày vẫn giữ nguyên 480 điểm.\n2, Kinh nghiệm nhân đôi Người Giữ Bí Mật chưa sử dụng hết trong ngày sẽ bị xóa vào lúc 9 giờ(GMT+8) ngày hôm sau, Người Giữ Bí Mật nhớ sử dụng hết kịp thời nhé～"
  },
  Activity_24039_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24039_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Sào Huyệt Giun\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24040_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_24040_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24041_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_24041_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", khi Người Giữ Bí Mật điều tra hoặc tái hiện trong \"Chế Tễ Tôi Luyện\", sẽ nhận thêm 50% phần thưởng Linh Tri Chế Tễ, không giới hạn số lần mỗi ngày."
  },
  Activity_24042_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24042_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Chiều Không\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24043_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_24043_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24044_ActivityName = {
    Text = "Mỹ Học Giả Kim"
  },
  Activity_24044_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Mỹ Học Giả Kim\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tìm Kiếm Kim Quyển\" sẽ nhận thêm 50% phần thưởng Phiếu Vàng Tường Vi, không giới hạn số lần mỗi ngày."
  },
  Activity_24045_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24045_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Cụm Hỗn Loạn\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24046_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_24046_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24047_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24047_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Phế Tích Pohnpei\" sẽ nhận thêm 50% phần thưởng nguyên liệu(ngoại trừ kinh nghiệm Người Giữ Bí Mật, Phiếu Vàng Tường Vi), không giới hạn số lần mỗi ngày."
  },
  Activity_24049_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24049_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Khí Chất\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24050_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24050_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Phế Tích Pohnpei\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24051_ActivityName = {
    Text = "Đặc Huấn Cường Hóa"
  },
  Activity_24051_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Đặc Huấn Cường Hiệu\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Cụm Hỗn Loạn\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24052_ActivityName = {
    Text = "Linh Tri Bùng Phát"
  },
  Activity_24052_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Linh Tri Bùng Phát\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tôi Luyện Chế Tễ\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24053_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24053_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hỗn Trọc\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24054_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24054_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Hỗn Trọc\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24055_ActivityName = {
    Text = "Thăng Cách Diễn Dịch"
  },
  Activity_24055_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Thăng Cách Diễn Dịch\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tàn Ảnh Chiều Không\" sẽ nhận thêm 50% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), không giới hạn số lần mỗi ngày."
  },
  Activity_24194_ActivityName = {
    Text = "Hồng Phu Nhân"
  },
  Activity_24194_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Hồng Phu Nhân\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Soreil, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_24195_ActivityName = {
    Text = "Hoa Bùn Lầy"
  },
  Activity_24195_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Hoa Bùn Lầy\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Lily, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_24992_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_24992_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_25011_ActivityName = {
    Text = "Một Bước Chân"
  },
  Activity_25011_ActivityPlot = {
    Text = "Bạn bước về phía trước một bước, bước vào một thời không khác."
  },
  Activity_25011_ActivityTips = {
    Text = "<Title:Điều kiện tham gia>\n·Có thể tham gia sau khi hoàn thành chế độ Thường của Ý Thức Tiềm Du \"Nguyện Vọng Của Kỵ Sĩ\". \n<Title:Sự kiện điều tra>\n·Trong thời gian hoạt động, mỗi ngày sẽ mở một sự kiện điều tra mới trong \"Một Bước Chân\", Thủ Mật Nhân không cần tiêu hao vật tư để mở khóa tiến hành điều tra, hoàn thành sự kiện điều tra có thể nhận được Vô Cấu Chi Tâm, Huy Hiệu Điều Tra và kinh nghiệm Thủ Mật Nhân cùng các phần thưởng điều tra khác.\n·Sau khi hoạt động kết thúc, tiến độ điều tra của \"Một Bước Chân\" sẽ được giữ lại, Thủ Mật Nhân có thể tiêu hao Dung Thực Chi Châu trong Ý Thức Tiềm Du để mở khóa các điều tra chưa mở khóa, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra tương tự.<Title:Phần thưởng giới hạn>\n·Trong thời gian hoạt động sẽ có phần thưởng giới hạn, Thủ Mật Nhân vượt qua chế độ Thường của \"Một Bước Chân\" và hoàn thành sự kiện điều tra của \"Một Bước Chân\", có thể nhận được Kẹo May Mắn và phần thưởng Ngân Tâm! Phần thưởng giới hạn chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận."
  },
  Activity_25011_UnlockConditionExplanation = {
    Text = "Mở khóa sau khi hoàn thành Ý Thức Tiềm Du \"Nguyện Vọng Của Kỵ Sĩ\""
  },
  Activity_25012_ActivityName = {
    Text = "Lời ca ngợi hoa hồng"
  },
  Activity_25012_ActivityPlot = {
    Text = "Các quý bà, quý ông.\nĐêm hiền hòa đã mở màn, hãy chuẩn bị rượu ngon bên cạnh.\nĐây là một câu chuyện dài, xin hãy lắng nghe chúng tôi kể từ từ…"
  },
  Activity_25012_ActivityTips = {
    Text = "<Title:Điều kiện tham gia>\n·Hoàn thành \"điều tra hành động\" 2-9·Thông thường sau khi có thể tham gia.\n<Title:Sự kiện điều tra>\n·Trong thời gian hoạt động, mỗi ngày sẽ ra mắt một sự kiện điều tra mới trong \"Lời khen Hoa hồng\", Người Giữ Gìn không cần tiêu thụ vật tư để mở khóa và tiến hành điều tra, hoàn thành sự kiện điều tra sau có thể nhận được Hạt Nhân Sạch Will, huy hiệu điều tra và kinh nghiệm của Người Giữ Gìn cùng các phần thưởng điều tra khác.\n·Sau khi hoạt động kết thúc, tiến độ điều tra của \"Lời khen Hoa hồng\" sẽ được bảo lưu, Người Giữ Gìn có thể sử dụng hạt ngọc tan rã trong bản ghi đặc biệt để mở khóa điều tra chưa hoàn thành, sau khi hoàn thành các sự kiện điều tra chưa xong trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian diễn ra sự kiện.<Title:Phần thưởng có hạn>\n·Trong thời gian hoạt động sẽ xuất hiện phần thưởng có giới hạn, Người Giữ Gìn hoàn thành chế độ thông thường của \"Lời khen Hoa hồng\" và sự kiện điều tra \"Lời khen Hoa hồng\" sau đó có thể nhận được Hạt Nhân Sạch Will, đá triết học và bạc tâm làm phần thưởng! Phần thưởng có giới hạn chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành hoặc nhận."
  },
  Activity_25012_UnlockConditionExplanation = {
    Text = "Hoàn thành \"điều tra hành động\" 2-9·bình thường sau đó mở khóa"
  },
  Activity_34754_ActivityName = {
    Text = "Phép thuật của câu chuyện"
  },
  Activity_34754_ActivityTips = {
    Text = "<Title:Điều kiện tham gia>\n·Hoàn thành \"điều tra hành động\" 2-9·phổ thông sau có thể tham gia. \n<Title:Sự kiện điều tra>\n·Trong thời gian hoạt động, mỗi ngày sẽ ra mắt một sự kiện điều tra mới trong \"câu chuyện của phép thuật\", Người Giữ Gìn không cần tiêu thụ vật tư để mở khóa và tiến hành điều tra, hoàn thành sự kiện điều tra có thể nhận được Hạt Nhân Sạch Will, huy hiệu điều tra và kinh nghiệm của Người Giữ Gìn cùng các phần thưởng điều tra khác. \n·Sau khi hoạt động kết thúc, tiến độ điều tra của \"câu chuyện của phép thuật\" sẽ được giữ lại, Người Giữ Gìn có thể sử dụng hạt ngọc tan rã trong bản ghi nhiệm vụ đặc biệt để mở khóa những điều tra chưa hoàn thành. Hoàn thành các sự kiện điều tra chưa xong trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian diễn ra sự kiện. <Title:Phần thưởng giới hạn thời gian>\n·Trong thời gian hoạt động sẽ có phần thưởng giới hạn thời gian, Người Giữ Gìn hoàn thành \"câu chuyện của phép thuật\"ở chế độ phổ thông và hoàn thành các sự kiện điều tra của \"câu chuyện của phép thuật\" có thể nhận được Hạt Nhân Sạch Will, đá triết học và bạc tâm làm phần thưởng! Phần thưởng giới hạn thời gian chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành hoặc nhận."
  },
  Activity_34755_ActivityName = {
    Text = "Phép thuật của câu chuyện"
  },
  Activity_34755_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n· Trong thời gian hoạt động, lối chơi \"bí ẩn kịch bản\" sẽ mở có hạn giờ, đồng thời \"Bản ghi đặc nhiệm: Phép thuật của câu chuyện\" mở khóa miễn phí!\n\n<Title:Bí ẩn kịch bản>\n· \"bí ẩn kịch bản\" bao gồm 9 Màn chơi có độ khó khác nhau, Cấp độ đề xuất từ 30~70, sau khi Hoàn thành Màn chơi độ khó thấp hơn sẽ mở khóa Màn chơi độ khó cao hơn.\n· Mỗi lần khiêu chiến cần tiêu hao Menophin × 60, sau mỗi lần Hoàn thành màn đều có thể nhận được tiền tệ hoạt động \"Cảm hứng phiêu bạt\". Độ khó Màn chơi càng cao, \"Cảm hứng phiêu bạt\" nhận được càng nhiều!\n· \"Cảm hứng phiêu bạt\" có thể dùng để đổi lượng lớn nguyên liệu bồi dưỡng Thể thức tỉnh trong \"cửa hàng kịch bản ma thuật\", ngoài ra còn có thể đổi vòng mệnh SR Giới hạn hoạt động \"Ma thuật 35mm\", vòng mệnh này trong tương lai có thể sẽ ra mắt lại hoặc gia nhập Hoán tỉnh thường trực.\n· Mỗi lần khiêu chiến, ngoại trừ Thủ lĩnh thì kẻ địch, sự kiện, bản đồ đều có thể có những thay đổi nhất định, Di vật có thể xuất hiện trong Màn chơi cũng nhiều hơn!\n· Trong \"bí ẩn kịch bản\" có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên.\n\n<Title:Cộng hưởng và thành tựu>\n· Tiêu hao \"Trái tim của sự diễn xuất\" để kích hoạt \"Cộng hưởng: Mật mã đạo diễn\", có thể giúp người giữ bí mật trở nên mạnh hơn trong \"bí ẩn kịch bản\", khiêu chiến dễ dàng hơn.\n· Người giữ bí mật có thể thông qua hoàn thành thành tựu hoạt động để nhận \"Trái tim của sự diễn xuất\", ngoài ra thông qua thành tựu hoạt động còn có thể nhận hình đại diện Giới hạn hoạt động \"Tên của chìa khóa bạc: Lily\"!\n\n<Title:Bản ghi đặc nhiệm>\n· Trong thời gian hoạt động, mỗi ngày sẽ ra mắt một Điều tra sự kiện mới trong \"Phép thuật của câu chuyện\", người giữ bí mật không cần tiêu hao vật tư là có thể mở khóa để tiến hành điều tra, sau khi hoàn thành Điều tra sự kiện có thể nhận phần thưởng điều tra như Hạt Nhân Sạch Will, huy hiệu điều tra và kinh nghiệm của người giữ bí mật.\n· Sau khi hoạt động kết thúc, tiến độ điều tra của \"Phép thuật của câu chuyện\" sẽ được Giữ lại, người giữ bí mật có thể tiêu hao hạt ngọc tan rã trong Bản ghi đặc nhiệm để mở khóa các cuộc điều tra Chưa mở khóa, sau khi hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian hoạt động cũng có thể nhận phần thưởng điều tra tương đương trong hoạt động.\n· Trong thời gian hoạt động sẽ ra mắt phần thưởng thành tựu có hạn giờ, sau khi người giữ bí mật Hoàn thành chế độ thường của \"Phép thuật của câu chuyện\" và hoàn thành Điều tra sự kiện của \"Phép thuật của câu chuyện\", có thể nhận phần thưởng bạc tâm trong thành tựu hoạt động! Phần thưởng thành tựu chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận thưởng.\n"
  },
  Activity_34764_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34765_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34766_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34767_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34768_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34769_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34770_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34771_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34772_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34773_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34774_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34775_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34776_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34777_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34778_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34779_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34780_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34781_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34782_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34783_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34784_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34785_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34786_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34787_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34788_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34789_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34790_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34791_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34792_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34793_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34794_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34795_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34796_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34797_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34798_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34799_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34800_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34801_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34802_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34803_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34804_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34805_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34806_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34807_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34808_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34809_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34810_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34811_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34812_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34813_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34814_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34815_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34816_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34817_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34818_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34819_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34820_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34821_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34822_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34823_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34824_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34825_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34826_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34827_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_34828_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_35844_ActivityName = {
    Text = "Thục nữ biển sâu"
  },
  Activity_35844_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Thục Nữ Biển Sâu\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Murphy để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_35983_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_35983_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_36841_ActivityName = {
    Text = "Mọi Sự Như Thường"
  },
  Activity_36841_ActivityPlot = {
    Text = "Đây là một ngày đơn giản và vui vẻ của Oreta, đây là mỗi ngày của cô ấy."
  },
  Activity_36841_ActivityTips = {
    Text = "<Title:Điều kiện tham gia>\n·Có thể tham gia sau khi hoàn thành chế độ Thường của Ý Thức Tiềm Du \"Nguyện Vọng Của Kỵ Sĩ\". \n<Title:Sự kiện điều tra>\n·Trong thời gian hoạt động, Thủ Mật Nhân không cần tiêu hao vật tư để mở khóa tiến hành điều tra, hoàn thành sự kiện điều tra có thể nhận được Vô Cấu Chi Tâm, Huy Hiệu Điều Tra và kinh nghiệm Thủ Mật Nhân cùng các phần thưởng điều tra khác.\n·Sau khi hoạt động kết thúc, tiến độ điều tra của \"Mọi Sự Như Thường\" sẽ được giữ lại, Thủ Mật Nhân có thể tiêu hao Dung Thực Chi Châu trong Ý Thức Tiềm Du để mở khóa các điều tra chưa mở khóa, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra tương tự.<Title:Phần thưởng giới hạn>\n·Trong thời gian hoạt động sẽ có phần thưởng giới hạn, Thủ Mật Nhân vượt qua chế độ Thường của \"Mọi Sự Như Thường\" và hoàn thành sự kiện điều tra của \"Mọi Sự Như Thường\", có thể nhận được Tất Hắc Tỏa Khấu và phần thưởng Ngân Tâm! Phần thưởng giới hạn chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận."
  },
  Activity_36841_UnlockConditionExplanation = {
    Text = "Mở khóa sau khi hoàn thành Ý Thức Tiềm Du \"Nguyện Vọng Của Kỵ Sĩ\""
  },
  Activity_36885_ActivityName = {
    Text = "Tiệc Đám Đốt"
  },
  Activity_36886_ActivityName = {
    Text = "Nữ Hoàng Gai"
  },
  Activity_36886_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Nữ Hoàng Gai\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Wanda để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_38716_ActivityName = {
    Text = "Khởi động lại điều tra"
  },
  Activity_38716_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n·Người giữ bí mật có thể trực tiếp nhận phần thưởng \"Khởi động lại bổ sung\" từ \"Phần thưởng tái nhập học\".\n·Hoàn thành nhiệm vụ huấn luyện để nhận phần thưởng trong hoạt động \"Điều tra khởi động lại\".\n·Hoàn thành tất cả nhiệm vụ huấn luyện, còn có thể nhận thêm phần thưởng."
  },
  Activity_38717_ActivityName = {
    Text = "Báo cáo trở lại trường"
  },
  Activity_38717_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n·Mỗi ngày sau khi đăng nhập, người giữ bí mật có thể nhận phần thưởng điểm danh trong ngày tại \"Trở lại trường để đăng ký\".\n·Phần thưởng sẽ mở khóa lần lượt theo số ngày đăng nhập tích lũy của người giữ bí mật, phần thưởng điểm danh trong ngày sẽ Làm mới vào 9:00 (GMT+8)."
  },
  Activity_38805_ActivityName = {
    Text = "Tiệc Đám Đốt"
  },
  Activity_38805_ActivityPlot = {
    Text = "Isara U, thành phố trong hồ, được cho là quê hương của Vanda. \nLần này, bạn sẽ đi qua cánh cửa giấc mơ, đến với những ngọn tháp cổ xưa với vô số chiếc chuông reo vang…"
  },
  Activity_38805_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n· Trong thời gian hoạt động, lối chơi \"Bữa tiệc bừng cháy\" sẽ mở có hạn giờ, đồng thời \"duy thức tiềm hành: Bữa tiệc bừng cháy\" mở khóa miễn phí có hạn giờ!\n\n<Title:Thành phố trong hồ>\n· \"Thành phố trong hồ\" có 7 Màn chơi, mỗi 2 ngày mở 1 màn! Kẻ địch và sự kiện của mỗi Màn chơi đều có thể thay đổi ngẫu nhiên.\n· Xin lưu ý, loại, số lượng, tỷ lệ kết hợp của nguyên liệu phần thưởng trong mỗi Màn chơi đều có thể thay đổi. Màn chơi mở càng sớm thì chủng loại càng đơn giản, Màn chơi mở càng muộn thì chủng loại càng phong phú nhưng tổng lượng sẽ nhiều hơn, hãy chọn phương thức vượt màn theo nhu cầu của bản thân nhé!\n· Mỗi Màn chơi gồm 7 Cấp độ khó, Cấp độ đề xuất từ 15~65, tất cả độ khó đều được mở khóa mặc định.\n· Mỗi lần khiêu chiến cần tiêu hao Menophin × 120, độ khó càng cao, phần thưởng nhận được càng nhiều, vui lòng chọn độ khó phù hợp với bản thân để tiến hành khiêu chiến.\n· Nguyên liệu phần thưởng Màn chơi có thể đổi được lượng lớn nguyên liệu bồi dưỡng Thể thức tỉnh trong cửa hàng \"hòm báu kỳ diệu của Wanda\", ngoài ra còn có hình đại diện Giới hạn hoạt động \"Tên của chìa khóa bạc: Vanda\".\n· Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên và \"Cộng hưởng: Lệnh bí mật\" để giúp bạn vượt màn dễ dàng hơn.\n\n<Title:Cộng hưởng và thành tựu>\n· Tiêu hao \"Trái tim hưởng lạc\" để kích hoạt \"Cộng hưởng: Lệnh bí mật\", có thể giúp người giữ bí mật trở nên mạnh hơn trong \"Thành phố trong hồ\", khiêu chiến dễ dàng hơn; cũng có thể giúp người giữ bí mật nhận thêm tiền tệ hoạt động khi Hoàn thành màn.\n· Người giữ bí mật có thể thông qua hoàn thành thành tựu hoạt động để nhận \"Trái tim hưởng lạc\", cũng có thể đổi trong cửa hàng \"hòm báu kỳ diệu của Wanda\".\n\n<Title:Duy thức tiềm hành>\n· Trong thời gian hoạt động, \"Bữa tiệc bừng cháy\" có thể mở khóa miễn phí. Mỗi ngày sẽ ra mắt một Điều tra sự kiện mới trong \"Bữa tiệc bừng cháy\", sau khi hoàn thành Điều tra sự kiện có thể nhận phần thưởng điều tra như Hạt Nhân Sạch Will, huy hiệu điều tra và kinh nghiệm của người giữ bí mật.\n· Sau khi hoạt động kết thúc, tiến độ điều tra của \"Bữa tiệc bừng cháy\" sẽ được Giữ lại, sau khi hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian hoạt động cũng có thể nhận phần thưởng điều tra tương đương trong hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"Bữa tiệc bừng cháy\", sau khi kết thúc hoạt động vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" × 3 để mở khóa.\n· Trong thời gian hoạt động sẽ ra mắt phần thưởng thành tựu có hạn giờ, sau khi người giữ bí mật hoàn thành Điều tra sự kiện của \"Bữa tiệc bừng cháy\", có thể nhận phần thưởng bạc tâm trong thành tựu hoạt động! Phần thưởng thành tựu chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận thưởng.\n"
  },
  Activity_41378_ActivityName = {
    Text = "Huấn luyện đặc biệt ứng phó thảm họa"
  },
  Activity_41378_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ được chỉ định, có thể nhận thưởng trong \"Đặc Huấn Nghênh Tai\".\n2,\"Đặc Huấn Nghênh Tai\" mở vĩnh viễn.\n3, Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4, Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Xin Người Giữ Bí Mật cân nhắc chi tiêu hợp lý."
  },
  Activity_43569_ActivityName = {
    Text = "Viễn dương kỷ hành"
  },
  Activity_43569_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Viễn Dương Kỷ Hành\".\n2.\"Viễn Dương Kỷ Hành\" mở vĩnh viễn.\n3. Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4. Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Người Giữ Bí Mật hãy cân nhắc chi tiêu hợp lý."
  },
  Activity_43570_ActivityName = {
    Text = "Hành trình đến thị trấn tuyết"
  },
  Activity_43570_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Tuyết Trấn Kỷ Hành\".\n2.\"Tuyết Trấn Kỷ Hành\" mở vĩnh viễn.\n3. Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4. Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Người Giữ Bí Mật hãy cân nhắc chi tiêu hợp lý."
  },
  Activity_43572_ActivityName = {
    Text = "Mỹ Học Giả Kim"
  },
  Activity_43572_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Mỹ Học Giả Kim\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tìm Kiếm Kim Quyển\" sẽ nhận thêm 100% phần thưởng(ngoại trừ kinh nghiệm Người Giữ Bí Mật), giới hạn 6 lần mỗi ngày."
  },
  Activity_43573_ActivityName = {
    Text = "Mỹ Học Giả Kim"
  },
  Activity_43573_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Mỹ Học Giả Kim\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tìm Kiếm Kim Quyển\" sẽ nhận thêm 50% phần thưởng Phiếu Vàng Tường Vi."
  },
  Activity_43574_ActivityName = {
    Text = "Mỹ Học Giả Kim"
  },
  Activity_43574_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Trong thời gian sự kiện \"Mỹ Học Giả Kim\", Người Giữ Bí Mật điều tra hoặc tái hiện tại \"Tìm Kiếm Kim Quyển\" sẽ nhận thêm 50% phần thưởng Phiếu Vàng Tường Vi."
  },
  Activity_44273_ActivityName = {
    Text = "Người chăn linh hồn"
  },
  Activity_44273_ActivityPlot = {
    Text = "Ông đã chịu khổ vì các ngươi, gánh lấy tai ương của các ngươi. \n Nhờ thịt máu Người đã hy sinh, các ngươi được chữa lành; \n Nhờ sự sống Người đã trao, các ngươi được tha thứ."
  },
  Activity_44273_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thông qua các chế độ chơi giới hạn thời gian \"Đường đền thánh\",\"Lòng tốt của công dân\" và\"Phần thưởng thành tựu\"để thu thập tiền tệ hoạt động \"Phiếu bán hàng từ thiện\",\"Phiếu bán hàng từ thiện\" có thể được đổi lấy hàng hóa ngẫu nhiên trong \"Sân từ thiện tại đền thánh\", bao gồm vòng mệnh SR giới hạn hoạt động \"Người trong gương\", Hạt Nhân Sạch và Lõi Lưu Minh, v. v.\n2, Hoàn thành \"Bản ghi đặc nhiệm: Màu máu\" có thể nhận được lệnh khóa hoàn toàn mới \"Dấu hiệu thần thánh xuất hiện\". Trong thời gian hoạt động,\"Bản ghi đặc nhiệm: Màu máu\" mở khóa miễn phí trong thời gian giới hạn, hoàn thành thành tựu hoạt động còn có thể nhận được hình đại diện giới hạn hoạt động \"Tên của chìa khóa bạc: Salvador\"!\n\n<Title:Đường đền thánh>\n1,\"Đường đền thánh\" bao gồm 5 màn chơi, Người Giữ Gìn có thể lần lượt mở khóa bằng cách hoàn thành các màn 2/4/6/7/9 của \"Bản ghi đặc nhiệm: Màu máu\".\n2, Mỗi màn chơi có 7 độ khó, cấp độ khuyến nghị từ 15~65, tất cả độ khó đều mặc định mở khóa. Kẻ thù và sự kiện trong mỗi màn chơi đều có thể xảy ra thay đổi ngẫu nhiên.\n3, Có thể sử dụng sự trợ giúp của hội cựu sinh viên và\"Cảm ứng: Ngã rẽ linh hồn\"để giúp bạn dễ dàng vượt qua hơn.\n4, Mỗi lần thách thức cần tiêu tốn 120 Menophin, độ khó càng cao, số lượng \"Phiếu bán hàng từ thiện\" nhận được khi hoàn thành càng nhiều, ngoài ra Người Giữ Gìn có thể chọn thách thức gấp đôi, tiêu tốn 240 Menophin, nhận được gấp đôi \"Phiếu bán hàng từ thiện\" và kinh nghiệm của Người Giữ Gìn.\n\n<Title:Thêm ánh sáng>\n1, Dưới ảnh hưởng của \"Ánh sáng linh hồn\", thể thức tỉnh \"Salvador\", bảng đá SSR \"Lời Chúa\" và vòng mệnh SR \"Người trong gương\" có thể giúp \"Nhiệm vụ màn chơi Đường đền thánh\" nhận được thêm phần thưởng \"Phiếu bán hàng từ thiện\", cụ thể là các phần thưởng như sau:\n(1)Cách một: Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu đưa vào đội hình)\n· Thể thức tỉnh \"Salvador\": Khởi linh 0/1/2/3 và trên 0/1/2/3, tăng thêm 30%/40%/50%/60%.\n· Bảng đá SSR \"Lời Chúa\": Vị trí chồng 0/1/2/3 và trên 0/1/2/3, tăng thêm 30%/40%/50%/60%.\n· Vòng mệnh SR \"Người trong gương\": Vị trí chồng 0/1/2/3 và trên 0/1/2/3, tăng thêm 15%/20%/25%/30%.\n(2)Cách hai: Sử dụng thể thức tỉnh hoặc vòng mệnh cụ thể để trợ giúp\n· Thể thức tỉnh \"Salvador\": Tăng thêm 10%.\n· Bảng đá SSR \"Lời Chúa\": Tăng thêm 10%.\n· Vòng mệnh SR \"Người trong gương\": Tăng thêm 5%.\n2, Đối với cùng một thể thức tỉnh hoặc vòng mệnh,\"Thêm ánh sáng\" sẽ áp dụng cách có phần thưởng cao hơn, không cộng dồn.\n3,\"Thêm ánh sáng\" của các thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn, theo quy tắc trên, Người Giữ Gìn tối đa có thể nhận được 150%\"Thêm ánh sáng\"!\n\n<Title:Cảm ứng: Ngã rẽ linh hồn>\n1, Người giữ bí mật có thể thông qua việc hoàn thành thành tựu hoạt động để nhận \"Trái tim sám hối\".\n2, Tiêu tốn \"Trái tim sám hối\", kích hoạt \"Cảm ứng: Ngã rẽ linh hồn\", có thể nhận được các phần thưởng sau:\n(1)Giúp Người Giữ Gìn trở nên mạnh mẽ hơn trong các chế độ chơi hoạt động \"Đường đền thánh\" và\"Bản ghi đặc nhiệm: Màu máu\", thách thức dễ dàng hơn.\n(2)Nâng cao tỷ lệ đồng điều sau khi hoàn thành thử thách \"Đường đền thánh\".\n(3)Kích hoạt chế độ chơi hoạt động \"Lòng tốt của công dân\".\n\n<Title:Lòng tốt của công dân>\n1, Sau khi kích hoạt cảm ứng \"Cách dễ dàng\", mỗi giờ tự động nhận 60 \"Phiếu bán hàng từ thiện\", tối đa lưu trữ 25 giờ.\n2, Sau khi kích hoạt cảm ứng \"Sự chuộc tội, Sự chuộc tội\", mỗi giờ nhận thêm tự động 1800 vé hoa hồng vàng.\n\n<Title:Sân từ thiện tại đền thánh>\n1, Người giữ bí mật có thể sử dụng \"Phiếu bán hàng từ thiện\"để ngẫu nhiên đổi lấy hàng hóa trong cửa hàng tại \"Sân từ thiện tại đền thánh\", hàng hóa giới hạn hoạt động SR vòng mệnh \"Người trong gương\", Lõi Lưu Minh và Hạt Nhân Sạch, v. v. đang chờ bạn~\n2, Sân từ thiện tại đền thánh có tổng cộng ba cửa hàng, thời gian mở như sau:\n· Cửa hàng \"Cửa hàng nhỏ của Bà Grey\": Mở cửa ban đầu.\n· Cửa hàng \"Bán hàng từ thiện kỳ diệu của John lớn\": Mở cửa vào ngày thứ 4 của hoạt động.\n· Cửa hàng \"Smith khuyến mãi\": Mở cửa vào ngày thứ 7 của hoạt động.\n3, Hàng hóa trong các cửa hàng khác nhau có sự khác biệt, Người Giữ Gìn có thể chọn hàng hóa để đổi theo nhu cầu của mình.\n4, Mỗi cửa hàng đều bao gồm hàng hóa đặc biệt và hàng hóa thông thường, mỗi lần đổi sẽ tiêu tốn 600 \"Phiếu bán hàng từ thiện\", ngẫu nhiên nhận được năm hàng hóa trong cửa hàng.\n5, Khi tất cả hàng hóa đặc biệt trong cửa hàng đã được đổi, Người Giữ Gìn có thể yêu cầu cửa hàng bổ sung hàng hóa, cũng có thể chọn tiếp tục đổi. Khi tất cả hàng hóa trong cửa hàng đã được đổi, Người Giữ Gìn cần chọn bổ sung hàng hóa mới có thể tiếp tục đổi.\n6, Hai lần bổ sung hàng hóa đầu tiên của mỗi cửa hàng, số lượng hàng hóa còn lại trong cửa hàng sẽ được bổ sung đến giới hạn, từ lần bổ sung hàng hóa thứ ba trở đi, hàng hóa đặc biệt sẽ không được bổ sung, chỉ bổ sung hàng hóa thông thường. Sau khi bổ sung hàng hóa, số lượng hàng hóa chưa đổi sẽ không được giữ lại, mong Người Giữ Gìn suy nghĩ kỹ trước khi chọn bổ sung hàng hóa nhé~\n\n<Title:Bản ghi đặc nhiệm>\n1, Trong thời gian hoạt động, bản ghi đặc nhiệm \"Màu máu\" có thể được mở khóa miễn phí. Mỗi 2 ngày sẽ phát hành \"Màu máu\" sự kiện điều tra mới, hoàn thành sự kiện điều tra có thể nhận được lệnh khóa \"Dấu hiệu thần thánh xuất hiện\", Hạt Nhân Sạch, huy hiệu điều tra và kinh nghiệm của Người Giữ Gìn, v. v. phần thưởng điều tra.\n2, Sau khi hoạt động kết thúc, tiến độ điều tra của \"Màu máu\" sẽ được giữ lại, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"Màu máu\", sau khi hoạt động kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" ×7 để mở khóa.\n3, Trong thời gian hoạt động sẽ phát hành phần thưởng thành tựu giới hạn thời gian, Người Giữ Gìn hoàn thành tất cả các sự kiện điều tra của \"Màu máu\" sẽ có thể nhận được hình đại diện \"Tên của chìa khóa bạc: Salvador\" trong thành tựu hoạt động! Phần thưởng thành tựu chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận được.\n\n"
  },
  Activity_44626_ActivityName = {
    Text = "Người chăn linh hồn"
  },
  Activity_44705_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_44705_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_44706_ActivityName = {
    Text = "Giám Mục Nhân Ái"
  },
  Activity_44706_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Giám Mục Nhân Ái\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Salvador để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_44716_ActivityName = {
    Text = "Chúa Tể Trầm Ngủ"
  },
  Activity_44716_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Chúa Tể Trầm Ngủ\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Cthulhu, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_45664_ActivityName = {
    Text = "Sự Sụp Đổ Của Người Khổng Lồ"
  },
  Activity_45664_ActivityPlot = {
    Text = "Đại dương vô tận, ánh mặt trời thiêu đốt, anh hùng Phi Lợi Sĩ bị lưu đày và tùy tùng duy nhất của anh.\nĐây là một câu chuyện về\"Tìm Kiếm\"."
  },
  Activity_45664_ActivityTips = {
    Text = "<Title:Điều kiện tham gia>\n·Có thể tham gia sau khi hoàn thành chế độ Thường của Ý Thức Tiềm Du \"Nguyện Vọng Của Kỵ Sĩ\". \n<Title:Sự kiện điều tra>\n·Trong thời gian hoạt động, Thủ Mật Nhân không cần tiêu hao vật tư để mở khóa tiến hành điều tra, hoàn thành sự kiện điều tra có thể nhận được Vô Cấu Chi Tâm, Huy Hiệu Điều Tra và kinh nghiệm Thủ Mật Nhân cùng các phần thưởng điều tra khác.\n·Sau khi hoạt động kết thúc, trạng thái mở khóa và tiến độ điều tra của \"Sự Sụp Đổ Của Người Khổng Lồ\" sẽ được giữ lại, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra tương tự; nếu chưa mở khóa trong thời gian hoạt động, sau khi hoạt động kết thúc có thể tiêu hao Hiện Thực Khởi Điểm×3 để mở khóa.<Title:Phần thưởng giới hạn>\n·Trong thời gian hoạt động sẽ có phần thưởng giới hạn, Thủ Mật Nhân vượt qua chế độ Thường của \"Sự Sụp Đổ Của Người Khổng Lồ\" và hoàn thành sự kiện điều tra của \"Sự Sụp Đổ Của Người Khổng Lồ\", có thể nhận được Duy Độ Ngưng Tinh và phần thưởng Ngân Tâm! Phần thưởng giới hạn chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận."
  },
  Activity_45664_UnlockConditionExplanation = {
    Text = "Mở khóa sau khi hoàn thành Ý Thức Tiềm Du \"Nguyện Vọng Của Kỵ Sĩ\""
  },
  Activity_46167_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Hỗn Loạn"
  },
  Activity_46167_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Hỗn Loạn\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_46168_ActivityName = {
    Text = "Ma Nữ Săn Sọ"
  },
  Activity_46168_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Ma Nữ Săn Sọ\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Daphodel, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_46609_ActivityName = {
    Text = "Chữa lành nhiều lần"
  },
  Activity_46609_ActivityPlot = {
    Text = "Hysteria, còn được gọi là chứng cuồng loạn, chứng hysteria. \nTrong thời đại của các bạn, nó đồng nghĩa với cái chết. \n\nMay mắn thay, các nhà khoa học và điều tra viên của Misaque cũng đầy nhiệt huyết và quyết tâm: họ nhất quyết vượt qua thử thách này."
  },
  Activity_46609_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Phân tích Nhân cách\""
  },
  Activity_46609_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1,Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ hoạt động \"Ghép Ký Ức\" thông qua các chế độ chơi giới hạn thời gian \"Mã Ký Ức\",\"Bộ Nhớ Biên\" và \"Phần Thưởng Thành Tựu\". \"Ghép Ký Ức\" có thể được sử dụng để mua hàng hóa trong \"Phân Tích Nhân Cách\", bao gồm bánh xe định mệnh SR giới hạn hoạt động \"Định mệnh của Bạc Khô\",Lõi Lưu Minh,Hạt Nhân Sạch Will,đá triết học và nguyên liệu nuôi dưỡng phong phú. \n2,Hoàn thành \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\" có thể nhận được mật lệnh mới \"Toàn bộ của cô ấy\". Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\" sẽ được mở khóa miễn phí trong thời gian giới hạn, hoàn thành thành tựu hoạt động còn có thể nhận được hình đại diện giới hạn hoạt động \"Tên của chìa khóa bạc:\"24\"\"!\n\n<Title:Thời gian hoạt động>\n1,Từ 9:00 ngày 27 tháng 4 đến 9:00 ngày 18 tháng 5 (GMT+8), tất cả các chế độ chơi hoạt động đều có thể tham gia, \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\" sẽ được mở khóa miễn phí trong thời gian giới hạn.\n2,Từ 9:00 ngày 18 tháng 5 đến 9:00 ngày 25 tháng 5 (GMT+8), chỉ có thể tham gia \"Phân Tích Nhân Cách\" và Phần Thưởng Thành Tựu, \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\" cần tiêu tốn 7 điểm khởi đầu thực tế để mở khóa.\n\n<Title:Mã Ký Ức>\n1,\"Mã Ký Ức\" bao gồm 5 màn chơi, Người Giữ Gìn có thể mở khóa từng màn bằng cách hoàn thành các màn 2/4/6/8/10 của \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\".\n2,Mỗi màn chơi có 7 độ khó, cấp độ khuyến nghị từ 15 đến 65, tất cả độ khó đều được mở khóa mặc định. Kẻ thù và sự kiện trong mỗi màn có thể thay đổi ngẫu nhiên.\n3,Có thể sử dụng sự trợ giúp từ hội cựu sinh viên và \"Cảm ứng: Phân Li Tính\" để giúp bạn dễ dàng vượt qua hơn.\n4,Mỗi lần thử thách cần tiêu tốn 120 Menophin, độ khó càng cao, số lượng \"Ghép Ký Ức\" nhận được khi hoàn thành càng nhiều, ngoài ra Người Giữ Gìn có thể chọn thử thách gấp đôi, tiêu tốn 240 Menophin, nhận gấp đôi \"Ghép Ký Ức\" và kinh nghiệm của Người Giữ Gìn.\n\n<Title:Tăng Cường Lý Tính>\n1,Người giữ bí mật sở hữu thể thức tỉnh hoặc bánh xe định mệnh cụ thể (không yêu cầu xuất trận) có thể làm cho số lượng \"Ghép Ký Ức\" trong phần thưởng nhiệm vụ của màn chơi \"Mã Ký Ức\" nhận được thêm phần thưởng rơi ra, cụ thể như sau:\n·Thể thức tỉnh \"24\": Khởi linh 0/1/2/3 trở lên, tăng thêm 15%/20%/25%/30%.\n·Thể thức tỉnh \"Đào Đen Đá\": Khởi linh 0/1/2/3 trở lên, tăng thêm 15%/20%/25%/30%.\n·Bánh xe định mệnh SSR \"Sự phản đòn của cơ thể biến dạng\": Vị trí chồng 0/1/2/3 trở lên, tăng thêm 15%/20%/25%/30%.\n·Bánh xe định mệnh SSR \"Bộ sưu tập quý giá nhất\": Vị trí chồng 0/1/2/3 trở lên, tăng thêm 15%/20%/25%/30%.\n·Bánh xe định mệnh SR \"Định mệnh của Bạc Khô\": Vị trí chồng 0/1/2/3 trở lên, tăng thêm 15%/20%/25%/30%.\n2,Các \"Tăng Cường Lý Tính\" của thể thức tỉnh hoặc bánh xe định mệnh khác nhau sẽ được tính toán theo cách cộng dồn. \n\n<Title:Cảm ứng: Phân Li Tính>\n1,Người giữ bí mật có thể nhận được \"Trái Tim Phân Chia\" bằng cách hoàn thành các thành tựu hoạt động. \n2,Tiêu tốn \"Trái Tim Phân Chia\", kích hoạt \"Cảm ứng: Phân Li Tính\", có thể nhận được các tăng cường sau:\n(1)Giúp Người Giữ Gìn trở nên mạnh mẽ hơn trong các chế độ chơi hoạt động \"Mã Ký Ức\" và \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\", thử thách trở nên dễ dàng hơn.\n(2)Tăng cường phần thưởng nhận được sau khi hoàn thành thử thách \"Mã Ký Ức\".\n(3)Kích hoạt chế độ chơi hoạt động \"Bộ Nhớ Biên\".\n\n<Title:Bộ Nhớ Biên>\n·Kích hoạt cảm ứng \"Chẩn đoán: Rối loạn phân ly nhân cách\", tự động nhận được 60\"Ghép Ký Ức α\" mỗi giờ, tối đa lưu trữ 25 giờ.\n\n<Title:Bản ghi đặc nhiệm>\n1,Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\" sẽ được mở khóa miễn phí. Mỗi 2 ngày sẽ ra mắt một sự kiện điều tra mới \"Sự chia đôi yên bình\", hoàn thành sự kiện điều tra có thể nhận được mật lệnh \"Toàn bộ của cô ấy\",Hạt Nhân Sạch Will,huy hiệu điều tra và kinh nghiệm của Người Giữ Gìn cùng các phần thưởng điều tra khác.\n2,Sau khi kết thúc hoạt động, tiến độ điều tra của \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\" sẽ được giữ lại, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\", sau khi hoạt động kết thúc vẫn có thể tiêu tốn 7 điểm khởi đầu thực tế để mở khóa.\n3,Trong thời gian hoạt động sẽ ra mắt các phần thưởng thành tựu giới hạn thời gian, Người Giữ Gìn hoàn thành tất cả các sự kiện điều tra của \"Bản ghi đặc nhiệm: Sự chia đôi yên bình\" có thể nhận được hình đại diện \"Tên của chìa khóa bạc:\"24\"\" trong thành tựu hoạt động! Phần thưởng thành tựu chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận được"
  },
  Activity_46609_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_47534_ActivityName = {
    Text = "Chia đôi yên bình"
  },
  Activity_48136_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Biển Sâu"
  },
  Activity_48136_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Biển Sâu\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_48137_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Huyết Nhục"
  },
  Activity_48137_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Huyết Nhục\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_48138_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Siêu Chiều"
  },
  Activity_48138_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Siêu Chiều\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_48719_ActivityName = {
    Text = "Sóng Dục Vọng"
  },
  Activity_48719_ActivityPlot = {
    Text = "Giấc mơ là sự tiết lộ của những dục vọng tiềm thức, người dạo chơi trong giấc mơ cuối cùng sẽ sa vào lưới của dục vọng, trở thành sứ đồ của tìnhdục, trừ khi……"
  },
  Activity_48719_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện tại chỉ có thể tham gia \"dục nghiệp sinh sôi\""
  },
  Activity_48719_ActivityTips = {
    Text = "<Title:Tóm tắt hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ hoạt động\"hạt giống phong thuần\"thông qua các chế độ chơi giới hạn thời gian\"ham muốn hỗn loạn\"và\"phần thưởng thành tựu\".\"hạt giống phong thuần\"có thể được đổi lấy phần thưởng trong\"Dục niệm sinh sôi\", bao gồm Lõi Lưu Minh, Hạt Nhân Sạch và nguyên liệu nuôi dưỡng phong phú.\n2, Trong thời gian hoạt động, Người Giữ Gìn chỉ cần hoàn thành\"điều tra hành động\"2-9·thường cũng có thể tham gia\"cơn sốt sinh sản\", và không cần đáp ứng yêu cầu tỷ lệ đồng điều của thể thức tỉnh để mở khóa\"sự kiện cơn sốt sinh sản\". Hơn nữa, yêu cầu số lượng\"điểm khởi đầu thực tế\"tiêu thụ cũng chỉ cần 1 cái!\n3, Sự xuất hiện của một sức mạnh huyền bí dường như giúp bạn thiết lập mối quan hệ sâu sắc hơn với thể thức tỉnh, trong thời gian hoạt động, tỷ lệ đồng điều thu được bằng mọi cách sẽ tăng gấp đôi!\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 18 tháng 5 đến 9:00 ngày 3 tháng 6 (GMT+8), tất cả nội dung trong tóm tắt hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 3 tháng 6 đến 9:00 ngày 10 tháng 6 (GMT+8), chỉ giữ lại\"Dục niệm sinh sôi\"và\"phần thưởng thành tựu\", các nội dung khác đã kết thúc không thể tham gia.\n\n<Title:Ham muốn hỗn loạn>\n1,\"ham muốn hỗn loạn\"bao gồm 10 cấp độ nguyên liệu không cần khám phá mà trực tiếp chiến đấu, mỗi ngày mở 1 cấp độ.\n2, Trong các cấp độ nguyên liệu này, bạn sẽ trực tiếp thức tỉnh tất cả thể thức tỉnh và nhận được các di vật đã định sẵn, ngoài ra sau 6 vòng sẽ nhận được 1 lần hỗ trợ từ Thái Di Sơ.\n3, Mỗi lần thách thức sẽ tiêu tốn 60 điểm Menophin, sau khi hoàn thành cấp độ nguyên liệu của hoạt động lần này có thể hỗ trợ tái hiện.\n4, Có thể sử dụng sự trợ giúp từ hội cựu sinh viên để giúp bạn dễ dàng hoàn thành hơn.\n\n<Title:Tăng cường khát vọng>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh nhất định (không yêu cầu ra trận) có thể khiến\"cấp độ nhiệm vụ\"trong\"ham muốn hỗn loạn\"nhận thêm phần thưởng\"hạt giống phong thuần\"được rơi ra thêm (bao gồm tái hiện), cụ thể như sau:\n· Thể thức tỉnh\"Thái Di Sơ\": Khởi linh 0/1/2/3 và trên, tăng cường 20%/30%/40%/50%\n· Vòng mệnh SSR\"Từ bi dưỡng dục\": Vị trí chồng 0/1/2/3 và trên, tăng cường 20%/30%/40%/50%\n· Vòng mệnh SR\"Nụ hôn chia ly nóng bỏng\": Vị trí chồng 0/1/2/3 và trên, tăng cường 20%/30%/40%/50%\n2, Các\"tăng cường khát vọng\"của các thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn.\n\n<Title:Cơn sốt sinh sản>\n1, Sau khi hoàn thành\"điều tra hành động\"7-3·thường, nội dung điều tra đặc biệt hoàn toàn mới\"cơn sốt sinh sản\"sẽ được mở!\n2, Cùng với sự xuất hiện của hoạt động\"Sóng Dục Vọng\", các thể thức tỉnh đã bị ảnh hưởng bởi sức mạnh huyền bí, rơi vào trạng thái\"cơn sốt sinh sản\"… xin hãy cẩn thận, các Người Giữ Gìn!\n3, Khi tỷ lệ đồng điều của thể thức tỉnh đạt cấp 10 có thể mở khóa\"sự kiện cơn sốt sinh sản\"của thể thức tỉnh đó, tiêu tốn\"điểm khởi đầu thực tế\"×7 để mở khóa, hoàn thành sẽ nhận được\"Hạt Nhân Sạch\"×1!\n4, Trong thời gian hoạt động\"Sóng Dục Vọng\"(trước 9:00 ngày 3 tháng 6), điều kiện tham gia được nới lỏng xuống hoàn thành\"điều tra hành động\"2-9·thường, và thể thức tỉnh không cần yêu cầu tỷ lệ đồng điều để mở khóa\"sự kiện cơn sốt sinh sản\", ngoài ra yêu cầu số lượng\"điểm khởi đầu thực tế\"tiêu tốn cũng chỉ cần 1 cái!\n\n<Title:Tỷ lệ đồng điều gấp đôi>\n1, Sự xuất hiện của một sức mạnh huyền bí dường như giúp bạn thiết lập mối quan hệ sâu sắc hơn với thể thức tỉnh, trong thời gian hoạt động, tỷ lệ đồng điều thu được bằng mọi cách sẽ tăng gấp đôi!\n2, Phần thưởng tăng cường tỷ lệ đồng điều khác sẽ được tính theo cách nhân, như sử dụng trợ giúp tăng cường tỷ lệ đồng điều.\n<Title:Phần thưởng thành tựu>\n1, Hoàn thành tất cả nhiệm vụ có thể nhận được phần thưởng: bạc tâm×800, số lượng lớn\"hạt giống phong thuần\", vòng mệnh SR giới hạn hoạt động\"Nụ hôn chia ly nóng bỏng\"×16, ảnh đại diện giới hạn hoạt động\"Tên của chìa khóa bạc: Thái Di Sơ\".\n2, Bao gồm 16 nhiệm vụ: Hoàn thành mỗi cấp độ trong\"ham muốn hỗn loạn\"1 lần, tái hiện tổng cộng 10/20/30/40/50 lần trong\"ham muốn hỗn loạn\", hoàn thành tất cả thành tựu hoạt động.\n\n\n\n"
  },
  Activity_48719_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_48825_ActivityName = {
    Text = "Quà cảm ơn của Mèo Trường"
  },
  Activity_48825_ActivityPlot = {
    Text = "Người Giữ Bí Mật có thể chọn 1 trong các Thể Đánh Thức giới hạn sau để đánh thức!"
  },
  Activity_48825_ActivityTips = {
    Text = "<Title:Giới thiệu>\nNếu không có sự dõi theo nhiệt thành của mọi người, Misagar có lẽ sẽ mãi chìm trong đêm dài vô tận. Giờ đây, chúng ta đã thực hiện lời hẹn ước, cùng nhau vượt qua gian khó, chào đón khoảnh khắc kỷ niệm nửa năm. Vì vậy, Mèo Trường sẽ dành tặng bạn một món quà đặc biệt, cảm ơn sự đồng hành của mọi người suốt thời gian qua.\n\n<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động, mỗi Người Giữ Bí Mật có thể chọn 1 trong 8 Thể Đánh Thức SSR giới hạn để đánh thức, bao gồm Turu, Daphdale, Sorel, Lily, Murphy, Wanda, Salvador, \"24\".\n·Khi Người Giữ Bí Mật chọn Thể Đánh Thức đã được đánh thức, sẽ chuyển đổi thành Mảnh vỡ Thể Đánh Thức tương ứng ×1 và Kết Tủa Nguồn Gốc ×50; nếu cấp Khai Linh của Thể Đánh Thức tương ứng đã đạt tối đa, sẽ chuyển đổi thành \"Mảnh Linh Hạch\" × 1 và \"Kết Tủa Nguồn Gốc\" × 150."
  },
  Activity_48825_BannerText = {
    Text = "Nhận miễn phí Thể Đánh Thức giới hạn"
  },
  Activity_48826_ActivityName = {
    Text = "Hoàng hôn và Bình minh"
  },
  Activity_48826_ActivityPlot = {
    Text = "Đăng nhập mỗi ngày để nhận Vòng Mệnh SSR kỷ niệm giới hạn \"Đêm Cực và Bình Minh\", tổng cộng có thể nhận 16 cái!"
  },
  Activity_48826_ActivityTips = {
    Text = "<Title:Giới thiệu>\nĐây là một bài thơ dành tặng người chơi, về lý tưởng, về niềm tin, về khoảng thời gian cùng nhau tiến bước. Nguyện trái tim chân thành không bao giờ ngừng đập, nguyện Chìa Khóa Bạc dẫn lối tiến về phía trước.\n\n<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động, sau khi đăng nhập mỗi ngày, Người Giữ Bí Mật có thể nhận Vòng Mệnh SSR kỷ niệm giới hạn \"Đêm Cực và Bình Minh\" tại \"Đêm Cực và Bình Minh\", tổng cộng có thể nhận 16 lần.\n·Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng đăng nhập trong ngày sẽ làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_48826_BannerText = {
    Text = "Nhận miễn phí Mệnh Luân SSR giới hạn"
  },
  Activity_48827_ActivityName = {
    Text = "Ngân Tâm trong chiếc mũ"
  },
  Activity_48827_ActivityPlot = {
    Text = "Theo thống kê chưa đầy đủ, trong nửa năm qua, chiếc mũ của Mèo Trường đã bị học sinh vỗ hàng ngàn lần, nhiều Ngân Tâm nhỏ bé không đáng chú ý đã rơi xuống đất nhưng không ai quan tâm. Nhân viên vệ sinh của trường rất phiền lòng, hiện trường đã thu gom những Ngân Tâm này, rửa sạch hoàn toàn và lưu giữ tại quầy nhận đồ thất lạc, xin mời chủ nhân tự đến nhận lại kịp thời."
  },
  Activity_48827_ActivityTips = {
    Text = "<Title:Giới thiệu>\nTheo thống kê chưa đầy đủ, trong nửa năm qua, chiếc mũ của Mèo Trường đã bị học sinh vỗ hàng ngàn lần, nhiều Ngân Tâm nhỏ bé không đáng chú ý đã rơi xuống đất nhưng không ai quan tâm. Nhân viên vệ sinh của trường rất phiền lòng, hiện trường đã thu gom những Ngân Tâm này, rửa sạch hoàn toàn và lưu giữ tại quầy nhận đồ thất lạc, xin mời chủ nhân tự đến nhận lại.\n\n<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động, sau khi đăng nhập mỗi ngày, Người Giữ Bí Mật có thể nhận \"Ngân Tâm\" ×1000 tại \"Ngân Tâm trong chiếc mũ\", tối đa có thể nhận 5 lần.\n·Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng đăng nhập trong ngày sẽ làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_48827_BannerText = {
    Text = "Điểm danh nhận thật nhiều Ngân Tâm"
  },
  Activity_48849_ActivityName = {
    Text = "Sứ Đồ Biển Cả"
  },
  Activity_48849_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Sứ Đồ Biển Cả\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Miriam để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_48850_ActivityName = {
    Text = "Hơi Thở Phong Nhưỡng"
  },
  Activity_48850_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Hơi Thở Phong Nhưỡng\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Teyis để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_48851_ActivityName = {
    Text = "Thục nữ biển sâu"
  },
  Activity_48851_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Thục Nữ Biển Sâu\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Murphy để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_48852_ActivityName = {
    Text = "Nữ Hoàng Gai"
  },
  Activity_48852_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Nữ Hoàng Gai\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Wanda để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_48853_ActivityName = {
    Text = "Thi Thiên Vô Danh"
  },
  Activity_48853_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Thi Thiên Vô Danh\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Aurla để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_48854_ActivityName = {
    Text = "Thám Tử May Mắn"
  },
  Activity_48854_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Thám Tử May Mắn\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Lake để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_48855_ActivityName = {
    Text = "Hoa Bùn Lầy"
  },
  Activity_48855_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Hoa Bùn Lầy\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Lily, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_48856_ActivityName = {
    Text = "Hồng Phu Nhân"
  },
  Activity_48856_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Hồng Phu Nhân\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Soreil, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_49249_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_49249_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_49405_ActivityName = {
    Text = "Sự kiện ưu đãi mở khóa đặc biệt"
  },
  Activity_49406_ActivityName = {
    Text = "Sự kiện ‘tỷ lệ đồng điều’ gấp đôi"
  },
  Activity_51127_ActivityName = {
    Text = "Câu chuyện phép thuật·bản sao ánh sáng"
  },
  Activity_51127_ActivityPlot = {
    Text = "Nhiệm vụ mà đóa giao cho, chưa bao giờ đơn giản. \nDù cô ấy đã nhắc nhở mọi người \"hãy vui vẻ\" nhiều lần, nhưng lần đầu tiên dẫn một nhóm thân thể được đánh thức ra ngoài, Người Giữ Gìn làm sao có thể không lo lắng? \nNhưng, hãy nhớ \"chơi vui vẻ\" nhé."
  },
  Activity_51127_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia vào \"cửa hàng kịch bản ma thuật\""
  },
  Activity_51127_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1, Hoạt động lối chơi tái bản \"Phép Thuật Của Câu Chuyện\" mở giới hạn, Người Giữ Bí Mật có thể thông qua \"Cửa Hàng Kịch Bản Phép Thuật\" và\"Phần Thưởng Thành Tựu\" nhận lại Vòng Mệnh giới hạn hoạt động \"Phép Thuật 35mm\" và avatar giới hạn hoạt động \"Nhân Danh Ngân Thược: Lily\"!\n2, Trong thời gian hoạt động,\"Đặc Khiển Kỷ Lục: Phép Thuật Của Câu Chuyện\" sẽ được mở khóa miễn phí giới hạn.\n\n<Title:Thời gian hoạt động>\n1,9:00 ngày 3 tháng 6 - 9:00 ngày 17 tháng 6(GMT+8), tất cả nội dung trong giới thiệu hoạt động đều có thể tham gia.\n2,9:00 ngày 17 tháng 6 - 9:00 ngày 24 tháng 6(GMT+8), chỉ giữ lại \"Cửa Hàng Kịch Bản Phép Thuật\" và\"Phần Thưởng Thành Tựu\", các nội dung khác đã kết thúc không thể tham gia.\n\n<Title:Mê Tư Kịch Bản>\n1,\"Mê Tư Kịch Bản\" bao gồm 9 màn chơi nguyên liệu, mỗi ngày tự động mở 1 màn, sau khi mở cần thông quan màn Đặc Khiển Kỷ Lục tiên quyết mới có thể thách đấu.\n2, Mỗi lần thách đấu sẽ tiêu hao 60 điểm Linh Phê Thái, thách đấu thành công sẽ nhận được tiền tệ hoạt động \"Cảm Hứng Phiêu Linh\" và nguyên liệu bồi dưỡng; màn chơi nguyên liệu hoạt động lần này sau khi thông quan sẽ hỗ trợ tái hiện.\n3, Có thể sử dụng trợ chiến Hội Cựu Sinh và\"Cộng Hưởng: Mật Mã Đạo Diễn\"để giúp bạn thông quan dễ dàng hơn.\n\n<Title:Tăng Cường Cảm Hứng>\n1, Người Giữ Bí Mật sở hữu Thể Thức Tỉnh hoặc Vòng Mệnh cụ thể(không yêu cầu ra trận) có thể nhận được tăng cường rơi thêm cho \"Cảm Hứng Phiêu Linh\" trong phần thưởng nhiệm vụ màn chơi \"Mê Tư Kịch Bản\"(bao gồm tái hiện), tăng cường cụ thể như sau:\n·Thể Thức Tỉnh \"Lily\": Khải Linh 0/1/2/3 trở lên, tăng cường 20%/30%/40%/50%\n·Vòng Mệnh SSR \"Vượt Qua Đau Đớn\": Điệp Vị 0/1/2/3 trở lên, tăng cường 20%/30%/40%/50%\n·Vòng Mệnh SR \"Phép Thuật 35mm\": Điệp Vị 0/1/2/3 trở lên, tăng cường 20%/30%/40%/50%\n2,\"Tăng Cường Cảm Hứng\" của các Thể Thức Tỉnh hoặc Vòng Mệnh khác nhau được tính theo phương thức cộng dồn.\n\n<Title:Cộng Hưởng: Mật Mã Đạo Diễn>\n1, Người Giữ Bí Mật có thể nhận \"Diễn Nghệ Chi Tâm\" thông qua hoàn thành thành tựu hoạt động. \n2, Tiêu hao \"Diễn Nghệ Chi Tâm\", kích hoạt \"Cộng Hưởng: Mật Mã Đạo Diễn\", có thể giúp Người Giữ Bí Mật trở nên mạnh hơn trong lối chơi hoạt động \"Mê Tư Kịch Bản\" và\"Đặc Khiển Kỷ Lục: Phép Thuật Của Câu Chuyện\", còn có thể tăng \"Cảm Hứng Phiêu Linh\" và phần thưởng Đồng Điệu Suất nhận được sau khi hoàn thành thách đấu \"Mê Tư Kịch Bản\".\n\n<Title:Phần Thưởng Thành Tựu>\n1, Hoàn thành nhiệm vụ thành tựu có thể nhận avatar giới hạn hoạt động \"Nhân Danh Ngân Thược: Lily\", tiền tệ hoạt động \"Cảm Hứng Phiêu Linh\", Ngân Tâm.\n2, Bao gồm 25 nhiệm vụ: Thông quan mỗi màn chơi \"Mê Tư Kịch Bản\" 1 lần, sử dụng đội ngũ mỗi Giới Vực thông quan \"Mê Tư Kịch Bản\" 1/2 lần, thông quan mỗi sự kiện điều tra \"Đặc Khiển Kỷ Lục: Phép Thuật Của Câu Chuyện\" 1 lần, hoàn thành tất cả thành tựu hoạt động.\n\n<Title:Đặc Khiển Kỷ Lục>\n1, Trong thời gian hoạt động,\"Đặc Khiển Kỷ Lục: Phép Thuật Của Câu Chuyện\" có thể mở khóa miễn phí.\n2, Trong \"Đặc Khiển Kỷ Lục: Phép Thuật Của Câu Chuyện\", Người Giữ Bí Mật sẽ sử dụng đội hình đặc biệt bao gồm thiết lập kịch tình \"Lily\"để thách đấu.\n\n<Title:Bù Đắp Tái Bản>\n1, Người Giữ Bí Mật đã mở khóa \"Đặc Khiển Kỷ Lục: Phép Thuật Của Câu Chuyện\" trước đó, khi mở khóa lại trong hoạt động tái bản lần này sẽ nhận được bù đắp \"Cảm Hứng Phiêu Linh\" ×1000.\nNgười Giữ Bí Mật đã nhận avatar giới hạn hoạt động \"Nhân Danh Ngân Thược: Lily\" trước đó, khi nhận trùng sẽ tự động chuyển đổi thành \"Cảm Hứng Phiêu Linh\" ×3000.\nNgười Giữ Bí Mật đã nhận nguyên liệu kích hoạt cộng hưởng \"Diễn Nghệ Chi Tâm\" trước đó, mỗi khi nhận được 1 \"Diễn Nghệ Chi Tâm\" dư thừa sẽ tự động chuyển đổi thành \"Tường Vi Kim Quyển\" ×5000.\n"
  },
  Activity_51127_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_51611_ActivityName = {
    Text = "Phép thuật của câu chuyện"
  },
  Activity_51611_ActivityTips = {
    Text = "<Title:Điều kiện tham gia>\n·Hoàn thành \"điều tra hành động\" 2-9·phổ thông sau có thể tham gia. \n<Title:Sự kiện điều tra>\n·Trong thời gian hoạt động, mỗi ngày sẽ ra mắt một sự kiện điều tra mới trong \"câu chuyện của phép thuật\", Người Giữ Gìn không cần tiêu thụ vật tư để mở khóa và tiến hành điều tra, hoàn thành sự kiện điều tra có thể nhận được Hạt Nhân Sạch Will, huy hiệu điều tra và kinh nghiệm của Người Giữ Gìn cùng các phần thưởng điều tra khác. \n·Sau khi hoạt động kết thúc, tiến độ điều tra của \"câu chuyện của phép thuật\" sẽ được giữ lại, Người Giữ Gìn có thể sử dụng hạt ngọc tan rã trong bản ghi nhiệm vụ đặc biệt để mở khóa những điều tra chưa hoàn thành. Hoàn thành các sự kiện điều tra chưa xong trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian diễn ra sự kiện. <Title:Phần thưởng giới hạn thời gian>\n·Trong thời gian hoạt động sẽ có phần thưởng giới hạn thời gian, Người Giữ Gìn hoàn thành \"câu chuyện của phép thuật\"ở chế độ phổ thông và hoàn thành các sự kiện điều tra của \"câu chuyện của phép thuật\" có thể nhận được Hạt Nhân Sạch Will, đá triết học và bạc tâm làm phần thưởng! Phần thưởng giới hạn thời gian chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành hoặc nhận."
  },
  Activity_51888_ActivityName = {
    Text = "Xâm phạm"
  },
  Activity_51905_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_51905_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_52040_ActivityName = {
    Text = "Lễ tế thẳm sâu"
  },
  Activity_52040_ActivityPlot = {
    Text = "Phản chiếu trên biển sâu, giấc mơ của vua tan biến, vương quốc của thần đã thối rữa. \nNàng từ những ảo mộng cũ kỹ bước tới, đi vào đống đổ nát của tương lai sụp đổ. \nNàng hỏi hố sâu, hố sâu im lặng không lời. \nNàng dâng lễ tế cho hố sâu, đáp lại nàng, chỉ có chính bản thân nàng."
  },
  Activity_52040_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Tiếng vọng từ vực thẳm\""
  },
  Activity_52040_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thông qua lối chơi giới hạn thời gian \"Sự xuất hiện của Thần Quốc\", \"Lệnh của vua\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ hoạt động. Tiền tệ hoạt động có thể dùng để dâng hiến trong \"Phản hồi của vực thẳm\" nhằm nhận phần thưởng đạo cụ, bao gồm vòng mệnh SR Giới hạn hoạt động \"Gọi của Biển Sâu\", đá triết học, Hạt Nhân Sạch Will, Lõi Lưu Minh, v.v.\n2. Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Xâm phạm\" sẽ mở miễn phí.\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 17/6 - 9:00 ngày 1/7 (GMT+8), có thể tham gia tất cả nội dung hoạt động.\n2. 9:00 ngày 1/7 - 9:00 ngày 8/7 (GMT+8), chỉ Giữ lại \"Phản hồi của vực thẳm\" và \"Phần thưởng thành tựu\", các nội dung khác đều Đã kết thúc và không thể tham gia.\n\n<Title: Sự xuất hiện của Thần Quốc>\n1. \"Sự xuất hiện của Thần Quốc\" gồm 5 Màn chơi, mỗi 2 ngày tự động mở 1 màn.\n2. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền tệ hoạt động \"nước mắt của người thờ cúng\", \"Máu của người thờ cúng\" và \"tủy của người tế lễ\". Khi khiêu chiến nhân đôi, cần tiêu hao 240 Menophin, phần thưởng nhiệm vụ Màn chơi cũng sẽ nhân đôi, phần thưởng tỷ lệ đồng điều không đổi.\n3. Sau khi tiến độ hoàn thành \"Phần thưởng thành tựu\" đạt 100%, sẽ mở khóa tính năng \"tái hiện\" cho các Màn chơi đã Hoàn thành. Mỗi lần \"tái hiện\" tiêu hao \"Menophin\" × 120. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", sẽ không thể nhận được tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên và \"Cộng hưởng: Lễ tế biển sâu\" để giúp bạn Hoàn thành màn dễ dàng hơn.\n\n<Title: Bonus Tế Phẩm>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể nhận thêm bonus rơi \"nước mắt của người thờ cúng\", \"Máu của người thờ cúng\" và \"tủy của người tế lễ\" trong phần thưởng nhiệm vụ Màn chơi \"Sự xuất hiện của Thần Quốc\" (bao gồm cả tái hiện), cụ thể như sau:\n· Thể thức tỉnh \"Miriam\": khởi linh 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n· Vòng mệnh SSR \"sức mạnh thành tâm\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n· Vòng mệnh SR \"Gọi của Biển Sâu\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n2. \"Bonus Tế Phẩm\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được cộng dồn khi kết toán.\n\n<Title:Cộng hưởng: Lễ tế biển sâu>\n1. Người giữ bí mật có thể thông qua hoàn thành thành tựu hoạt động để nhận \"Trái tim thành tâm\".\n2. Tiêu hao \"Trái tim thành tâm\" để kích hoạt \"Cộng hưởng: Lễ tế biển sâu\", có thể nhận được các bonus sau:\n(1) Giúp người giữ bí mật trở nên mạnh hơn trong lối chơi hoạt động \"Sự xuất hiện của Thần Quốc\", khiêu chiến dễ dàng hơn.\n(2) Tăng lượng tiền tệ hoạt động nhận được sau khi hoàn thành khiêu chiến \"Sự xuất hiện của Thần Quốc\".\n(3) Kích hoạt lối chơi hoạt động \"Lệnh của vua\".\n\n<Title: Lệnh của vua>\n· Sau khi kích hoạt cộng hưởng \"Thử thách hy sinh\", mỗi giờ tự động nhận 60 \"nước mắt của người thờ cúng\", tích trữ tối đa 25 giờ.\n\n<Title: Phản hồi của vực thẳm>\n1. \"Phản hồi của vực thẳm\" có tổng cộng ba bàn thờ, thời gian mở như sau:\n· \"Altar của Nước Mắt Tinh Khiết\": Mở lúc 9:00 ngày 17/6.\n· \"Bàn thờ máu khỉ\": Mở lúc 9:00 ngày 19/6.\n· \"Bàn thờ Tinh hồn\": Mở lúc 9:00 ngày 21/6.\n2. Mỗi lần dâng Lễ vật sẽ tiêu hao 500 \"nước mắt của người thờ cúng\" / \"Máu của người thờ cúng\" / \"tủy của người tế lễ\", ngẫu nhiên nhận được năm phần thưởng vật phẩm trong bàn thờ.\n3. Phần thưởng vật phẩm của mỗi bàn thờ được chia thành hai loại: \"Ân huệ của Thần Quốc\" và \"Phần thưởng phàm tục\". Khi đặt lại có thể làm cho số lượng còn lại của phần thưởng vật phẩm chỉ định được đặt lại về giới hạn tối đa, quy tắc cụ thể như sau:\n(1) 2 lần đặt lại đầu tiên: Khi \"Ân huệ của Thần Quốc\" không còn số lượng còn lại, người giữ bí mật có thể chọn đặt lại, sau khi đặt lại sẽ hồi phục số lượng còn lại của \"Ân huệ của Thần Quốc\" và \"Phần thưởng phàm tục\" về mức tối đa; cũng có thể chọn tiếp tục dâng Lễ vật, khi \"Phần thưởng phàm tục\" cũng không còn số lượng còn lại, bắt buộc phải đặt lại mới có thể tiếp tục dâng Lễ vật.\n(2) Bắt đầu từ lần đặt lại thứ 3: Chỉ khi \"Phần thưởng phàm tục\" không còn số lượng còn lại mới có thể tiến hành đặt lại, việc đặt lại sẽ hồi phục số lượng còn lại của \"Phần thưởng phàm tục\" về mức tối đa, \"Ân huệ của Thần Quốc\" sẽ không đặt lại nữa.\n\n<Title: Thế giới Mộng Ảo>\n1. \"Thế giới Mộng Ảo\" là một loại hình điều tra hoàn toàn mới, so với hình thức diễn dịch cốt truyện thông thường, \"Thế giới Mộng Ảo\" sẽ chú trọng hơn vào biểu đạt ngôn từ, dung lượng nội dung chữ cũng nhiều hơn.\n2. Trong \"Thế giới Mộng Ảo: Xâm phạm\", bạn sẽ thông qua việc liên kết tinh thần với Miriam để trực tiếp đọc ký ức của cô ấy, từ đó chứng kiến: Miriam khi còn là một đứa trẻ đã từng bước trải qua những nỗi thống khổ của Lemuria, lạc lối trong đức tin, giãy giụa trong đức tin, và cuối cùng bước lên con đường trở thành Đấng cứu thế và kẻ hủy diệt...\n3. Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Xâm phạm\" sẽ mở miễn phí. Cứ mỗi 2 ngày sẽ ra mắt sự kiện mới, sau khi Hoàn thành \"Thế giới Mộng Ảo: Xâm phạm\" có thể nhận bạc tâm, vòng mệnh SR Giới hạn hoạt động \"Gọi của Biển Sâu\" cùng nhiều phần thưởng khác trong phần thưởng thành tựu. Phần thưởng thành tựu chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận thưởng.\n4. Sau khi kết thúc hoạt động, tiến độ điều tra của \"Thế giới Mộng Ảo: Xâm phạm\" sẽ được Giữ lại. Nếu trong thời gian hoạt động chưa mở khóa \"Thế giới Mộng Ảo: Xâm phạm\", sau khi hoạt động kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" × 7 để mở khóa.\n5. Bất kể có trong thời gian hoạt động hay không, sau khi Hoàn thành \"Thế giới Mộng Ảo: Xâm phạm\" đều có thể nhận được \"Mật lệnh: Lễ hội Biển\".\n\n\n\n"
  },
  Activity_52040_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_53727_ActivityName = {
    Text = "Ngày trở lại trường"
  },
  Activity_53727_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n· Nhiệm vụ \"Ngày Trở Lại Trường\"được chia thành 4 nhóm, lần lượt mở khóa vào ngày thứ 1, 2, 3 và 4 khi sự kiện bắt đầu.\n· Người giữ bí mật có thể nhận được \"Lời Mời Trở Lại Trường\" bằng cách hoàn thành nhiệm vụ \"Ngày Trở Lại Trường\".\n· Sử dụng \"Lời Mời Trở Lại Trường\"để đổi lấy phần thưởng phong phú tại \"Cửa Hàng Trở Lại Trường\"."
  },
  Activity_53728_ActivityName = {
    Text = "Đồng hành cùng chặng đường mới"
  },
  Activity_53728_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n·Trong thời gian hoạt động \"Hỗ trợ hành trình mới\", Người Giữ Gìn hoàn thành \"Chế phẩm luyện kim\"\"Dư ảnh đục\"\"Residu Lãnh Cảm\"\"Residu hữu cơ\"\"Dư ảnh chiều\"\"Cluster hỗn loạn\"\"Phế tích của Ponape\"\"Sarang Cacing\"\"Họng Schwarzschild\" sẽ nhận được \"Vé hoa hồng vàng\" và phần thưởng nguyên liệu gấp đôi, mỗi ngày có thể tận hưởng tổng cộng 6 lần.\n·Số lần thưởng gấp đôi chưa sử dụng trong ngày sẽ được làm mới vào lúc 9 giờ sáng(GMT+8) ngày hôm sau, xin nhớ sử dụng kịp thời nhé~"
  },
  Activity_53729_ActivityName = {
    Text = "Báo cáo trở lại trường"
  },
  Activity_53729_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n·Mỗi ngày sau khi đăng nhập, người giữ bí mật có thể nhận phần thưởng điểm danh trong ngày tại \"Trở lại trường để đăng ký\".\n·Phần thưởng sẽ mở khóa lần lượt theo số ngày đăng nhập tích lũy của người giữ bí mật, phần thưởng điểm danh trong ngày sẽ Làm mới vào 9:00 (GMT+8)."
  },
  Activity_53829_ActivityName = {
    Text = "Với cuốn sách hồng"
  },
  Activity_53829_ActivityPlot = {
    Text = "Kim cương lấp lánh, ánh ngọc trai rực rỡ…\nVô số điểm trang xa hoa đã mang lại cho cô những ảo mộng như một nữ hoàng.\nGiờ đây, cô quyết tâm giữ mãi những ảo mộng này."
  },
  Activity_53829_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Lễ kỷ niệm Vàng Đỏ\""
  },
  Activity_53829_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1,Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ hoạt động \"Quá khứ Hoa Hồng\" và \"Phần thưởng thành tựu\" thông qua các hình thức chơi có thời hạn, \"Quạt Lông Chim Thông Linh\" có thể đổi lấy phần thưởng phong phú trong \"Lễ hội Vàng Đỏ\", bao gồm vòng mệnh SR giới hạn hoạt động \"Triệu ánh nhìn yêu thương\",\"Hạt Nhân Sạch Will\",\"Lõi Lưu Minh\",\"Phân mảnh đá hiền\",\"Tinh thể mịn\"v.v.\n2,Trong thời gian hoạt động, hoàn thành nhiệm vụ của \"Phần thưởng thành tựu\" có thể nhận được ảnh đại diện giới hạn hoạt động \"Tên của chìa khóa bạc: Sorrel\",vòng mệnh SR giới hạn hoạt động \"Triệu ánh nhìn yêu thương\",bạc tâm và số lượng lớn tiền tệ hoạt động \"Quạt Lông Chim Thông Linh\".\n3,Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Lời ca ngợi hoa hồng\" sẽ mở miễn phí.\n\n<Title:Thời gian hoạt động>\n1,Từ 9:00 ngày 1 tháng 7 đến 9:00 ngày 15 tháng 7 (GMT+8), tất cả nội dung hoạt động đều có thể tham gia.\n2,Từ 9:00 ngày 15 tháng 7 đến 9:00 ngày 22 tháng 7 (GMT+8), chỉ giữ lại \"Lễ hội Vàng Đỏ\" và \"Phần thưởng thành tựu\",các nội dung khác đã kết thúc không thể tham gia.\n\n<Title:Quá khứ Hoa Hồng>\n1,\"Quá khứ Hoa Hồng\"bao gồm 9 màn chơi, mỗi ngày tự động mở 1 màn.\n2,Mỗi lần thách thức sẽ tiêu tốn \"Menophin\"× 120, thách thức các màn chơi khác nhau ngoài việc nhận được các vật liệu rơi khác nhau, còn nhận được tiền tệ hoạt động \"Quạt Lông Chim Thông Linh\".\n3,Màn chơi hoạt động lần này là màn chơi vật liệu chiến đấu trực tiếp, sau khi hoàn thành có thể tái hiện! Mỗi lần \"tái hiện\" tiêu tốn \"Menophin\"× 120.\n4,Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n\n<Title:Thưởng thêm từ quạt>\n1,Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể (không yêu cầu xuất trận) có thể làm cho tiền thưởng từ nhiệm vụ màn chơi \"Quá khứ Hoa Hồng\" trong \"Quạt Lông Chim Thông Linh\" nhận được phần thưởng rơi thêm (bao gồm tái hiện), cụ thể phần thưởng thêm như sau:\n·Thể thức tỉnh \"Sorrel\": Khởi linh 0/1/2/3 trở lên, thưởng thêm 20%/30%/40%/50%\n·Vòng mệnh SSR \"Nhân danh đóa hồng\": Vị trí chồng 0/1/2/3 trở lên, thưởng thêm 20%/30%/40%/50%\n·Vòng mệnh SR \"Triệu ánh nhìn yêu thương\": Vị trí chồng 0/1/2/3 trở lên, thưởng thêm 20%/30%/40%/50%\n2,Khác nhau giữa các thể thức tỉnh hoặc vòng mệnh sẽ được tính theo cách cộng dồn cho phần thưởng \"quạt thưởng thêm\".\n\n<Title:Bản ghi đặc nhiệm>\n1,Trong thời gian hoạt động, những Người Giữ Gìn đã mở khóa trước \"Bản ghi đặc nhiệm: Lời ca ngợi hoa hồng\", mở khóa lại sẽ nhận được \"Quạt Lông Chim Thông Linh\"×600 bồi thường.\n2,Trong \"Bản ghi đặc nhiệm: Lời ca ngợi hoa hồng\", Người Giữ Gìn sẽ sử dụng một đội hình đặc biệt bao gồm cốt truyện được định trước \"Sorrel\" để thách thức."
  },
  Activity_53829_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_54375_ActivityName = {
    Text = "Lời ca ngợi hoa hồng"
  },
  Activity_54375_ActivityPlot = {
    Text = "Các quý bà, quý ông.\nĐêm hiền hòa đã mở màn, hãy chuẩn bị rượu ngon bên cạnh.\nĐây là một câu chuyện dài, xin hãy lắng nghe chúng tôi kể từ từ…"
  },
  Activity_54375_ActivityTips = {
    Text = "<Title:Điều kiện tham gia>\n·Hoàn thành \"điều tra hành động\" 2-9·Thông thường sau khi có thể tham gia.\n<Title:Sự kiện điều tra>\n·Trong thời gian hoạt động, mỗi ngày sẽ ra mắt một sự kiện điều tra mới trong \"Lời khen Hoa hồng\", Người Giữ Gìn không cần tiêu thụ vật tư để mở khóa và tiến hành điều tra, hoàn thành sự kiện điều tra sau có thể nhận được Hạt Nhân Sạch Will, huy hiệu điều tra và kinh nghiệm của Người Giữ Gìn cùng các phần thưởng điều tra khác.\n·Sau khi hoạt động kết thúc, tiến độ điều tra của \"Lời khen Hoa hồng\" sẽ được bảo lưu, Người Giữ Gìn có thể sử dụng hạt ngọc tan rã trong bản ghi đặc biệt để mở khóa điều tra chưa hoàn thành, sau khi hoàn thành các sự kiện điều tra chưa xong trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian diễn ra sự kiện.<Title:Phần thưởng có hạn>\n·Trong thời gian hoạt động sẽ xuất hiện phần thưởng có giới hạn, Người Giữ Gìn hoàn thành chế độ thông thường của \"Lời khen Hoa hồng\" và sự kiện điều tra \"Lời khen Hoa hồng\" sau đó có thể nhận được Hạt Nhân Sạch Will, đá triết học và bạc tâm làm phần thưởng! Phần thưởng có giới hạn chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành hoặc nhận."
  },
  Activity_54402_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Hỗn Loạn"
  },
  Activity_54402_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Hỗn Loạn\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_54403_ActivityName = {
    Text = "Chìa Khóa Cánh Cổng"
  },
  Activity_54403_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Chìa Khóa Cánh Cổng\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Tavi để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_54404_ActivityName = {
    Text = "Giám Mục Nhân Ái"
  },
  Activity_54404_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Giám Mục Nhân Ái\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Salvador để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_54405_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Siêu Chiều"
  },
  Activity_54405_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Siêu Chiều\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_54406_ActivityName = {
    Text = "Sứ Đồ Biển Cả"
  },
  Activity_54406_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Sứ Đồ Biển Cả\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Miriam để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_54407_ActivityName = {
    Text = "Tấu Giả Vĩnh Hằng"
  },
  Activity_54407_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Tấu Giả Vĩnh Hằng\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Hamelin để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_54408_ActivityName = {
    Text = "Kẻ Đoạt Hồn"
  },
  Activity_54408_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Kẻ Đoạt Hồn\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Huyết Liên·Shilo để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_54409_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Biển Sâu"
  },
  Activity_54409_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Biển Sâu\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_54410_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Huyết Nhục"
  },
  Activity_54410_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Huyết Nhục\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_54411_ActivityName = {
    Text = "Bộ Não Mục Rữa"
  },
  Activity_54411_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bộ Não Mục Rữa\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"Dung Hủy·Doll\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_54521_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_54521_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_54522_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_54522_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_54523_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_54523_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_54524_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_54524_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_54525_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_54525_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_54526_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_54526_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_54527_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_54527_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_54596_ActivityName = {
    Text = "Tri Thức Tặng Lễ"
  },
  Activity_54596_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ chỉ định của sự kiện, có thể nhận các phần thưởng phong phú như\"Nguyên Chất Lạc Viên\",\"Sách Luân Chuyển\",\"Nguyên Mẫu Thị Giới\",\"Tuần Hoàn Mẫu Bản\",\"Lõi Hồi Tố Linh Hồn\",\"Lõi Hồi Tố Mệnh Đồ\", cùng Thể Thức Tỉnh giới hạn \"Thiên Vong\" và Mệnh Luân, Thể Thức Tỉnh giới hạn \"Tinh Thần\" và Mệnh Luân, ngoài ra còn có khung avatar giới hạn sự kiện \"Bạc Bạch Chi Củ\", tăng tốc kinh nghiệm Người Giữ Bí Mật và các phần thưởng độc quyền khác!\n2, Sự kiện này mở vĩnh viễn. Sau khi hoàn thành tất cả nhiệm vụ trong sự kiện và nhận hết phần thưởng, sự kiện sẽ kết thúc và không còn hiển thị sau 9:00(GMT+8) ngày hôm sau.\n\n<Title:Chí Cao Lễ Tán>\n1, Hoàn thành nhiệm vụ chỉ định của sự kiện có thể nhận hiệu ứng \"Chí Cao Lễ Tán\", giúp tăng tốc kinh nghiệm Người Giữ Bí Mật, tối đa lên đến 100%. Khi nhiều hiệu ứng \"Chí Cao Lễ Tán\" tồn tại đồng thời, sẽ áp dụng hiệu ứng tăng tốc cao nhất.\n2, Khi mở khóa hoặc nhận được hiệu ứng \"Chí Cao Lễ Tán\" cấp cao hơn, sẽ ngay lập tức nhận thêm kinh nghiệm Người Giữ Bí Mật dựa trên tỷ lệ tăng tốc và tổng lượng kinh nghiệm Người Giữ Bí Mật hiện có thể được tăng tốc.\n3, Sau khi mở khóa \"Chí Cao Lễ Tán\", mỗi lần Người Giữ Bí Mật nhận kinh nghiệm, sẽ nhận thêm kinh nghiệm Người Giữ Bí Mật tương ứng với tỷ lệ tăng tốc.\n4, Xin lưu ý, kinh nghiệm Người Giữ Bí Mật bổ sung từ\"Chí Cao Lễ Tán\" sẽ không được tính vào tổng lượng kinh nghiệm Người Giữ Bí Mật có thể được tăng tốc.\n5, Tổng lượng kinh nghiệm Người Giữ Bí Mật hiện có thể được tăng tốc: {s1}.\n6, Tăng tốc đã tích lũy nhận thêm kinh nghiệm Người Giữ Bí Mật: {s2}({s3}%)."
  },
  Activity_55110_ActivityName = {
    Text = "Trước khi mùa xuân phai nhạt"
  },
  Activity_55110_ActivityPlot = {
    Text = "Tiếng cười của các cô gái vang lên, vọng lại trong khu vườn chưa bị ngọn lửa bao trùm. \nHãy tạm dừng để hòa mình vào vẻ đẹp của những ký ức xưa, bạn của tôi. \nNghe mùa xuân chưa phai tàn, thì thầm kể về những câu chuyện của quá khứ."
  },
  Activity_55110_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Nhà kính của Colette\""
  },
  Activity_55110_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập ba loại \"thơ văn\" thông qua các chế độ chơi giới hạn thời gian \"Ký ức khu vườn\", \"Nụ hôn của Nàng Thơ\" và \"Phần thưởng thành tựu\". \"Thơ văn\" có thể được sử dụng để đổi lấy phần thưởng vật phẩm tại \"Nhà hoa của Colette\", bao gồm vòng mệnh SR giới hạn hoạt động \"Hoa và Thơ của Quá Khứ\",\"Hạt Nhân Sạch Will\",\"Lõi Lưu Minh\",\"Phân mảnh đá hiền\",\"Tinh thể mịn\", v. v.\n2, Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Nơi cư trú của hoa hồng\" sẽ được mở miễn phí.\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 15 tháng 7 đến 9:00 ngày 29 tháng 7(GMT+8), tất cả nội dung hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 29 tháng 7 đến 9:00 ngày 5 tháng 8(GMT+8), chỉ giữ lại \"Nhà hoa của Colette\" và \"Phần thưởng thành tựu\", các nội dung khác đều đã kết thúc và không thể tham gia.\n\n<Title: Ký ức khu vườn>\n1, \"Ký ức khu vườn\" bao gồm 5 màn chơi, mỗi 2 ngày sẽ tự động mở 1 màn.\n2, Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thành công trong thách thức sẽ nhận được tiền tệ hoạt động \"thơ văn u uất\",\"thơ của tiếc nuối\" và \"Thơ vui vẻ\".\n3, Sau khi hoàn thành màn chơi, mở khóa chức năng \"Tái hiện\" của màn đó. Xin lưu ý: Khi sử dụng chức năng \"Tái hiện\", sẽ không nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng sự trợ giúp của hội cựu sinh viên và \"Cảm ứng: Elegi Vườn\"để giúp bạn dễ dàng hoàn thành màn chơi hơn.\n5, Vào ngày thứ 2 sau khi màn chơi mở khóa, sẽ mở khóa độ khó điên cuồng của màn đó. Hoàn thành thách thức độ khó điên cuồng lần đầu sẽ nhận được phần thưởng tiền tệ hoạt động phong phú.\n6, Xin lưu ý: Thách thức độ khó điên cuồng không tiêu tốn Menophin, không thể tái hiện, và sau khi hoàn thành lần đầu, thách thức lại sẽ không nhận thêm phần thưởng tiền tệ hoạt động.\n\n<Title:Thêm vào thơ văn>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu tham gia trận) có thể khiến phần thưởng nhiệm vụ trong \"Ký ức khu vườn\" bao gồm \"thơ văn u uất\",\"thơ của tiếc nuối\" và \"Thơ vui vẻ\" nhận được thêm phần thưởng rơi(bao gồm tái hiện), cụ thể như sau:\n· Thể thức tỉnh \"Ôrla\": Khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n· Vòng mệnh SSR \"Hồi kết của bài thơ\": Tỷ lệ chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n· Vòng mệnh SR \"Hoa và Thơ của Quá Khứ\": Tỷ lệ chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n2, Các \"thêm vào thơ văn\" từ thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3, Đặc biệt, phần thưởng thách thức lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"thêm vào thơ văn\".\n\n<Title:Cảm ứng: Elegi Vườn>\n1, Người giữ bí mật có thể nhận được \"Trái tim tro tàn\" bằng cách hoàn thành thành tựu hoạt động.\n2, Tiêu tốn \"Trái tim tro tàn\", kích hoạt \"Cảm ứng: Elegi Vườn\", có thể nhận được các phần thưởng sau:\n(1)Giúp Người Giữ Gìn trở nên mạnh mẽ hơn trong chế độ chơi hoạt động \"Ký ức khu vườn\", thách thức dễ dàng hơn.\n(2)Tăng tiền tệ hoạt động nhận được sau khi hoàn thành thách thức \"Ký ức khu vườn\".\n(3)Kích hoạt chế độ chơi hoạt động \"Nụ hôn của Nàng Thơ\".\n\n<Title:Nụ hôn của Nàng Thơ>\n· Sau khi kích hoạt cảm ứng \"Vạn vật sinh trưởng\", tự động nhận 60 \"thơ văn u uất\" mỗi giờ, tối đa lưu trữ 25 giờ.\n· Sau khi kích hoạt cảm ứng \"Trao đổi thơ lấy hoa\", mỗi giờ \"Nụ hôn của Nàng Thơ\" có thể nhận thêm 60 \"thơ của tiếc nuối\".\n\n<Title:Nhà hoa của Colette>\n1, \"Nhà hoa của Colette\" có tổng cộng ba khu vườn, thời gian mở như sau:\n· \"Khu vườn hoa diên vĩ\": Mở vào 9 giờ ngày 15 tháng 7.\n· \"Khu vườn hoa cẩm tú cầu\": Mở vào 9 giờ ngày 17 tháng 7.\n· \"Khu vườn hoa hồng\": Mở vào 9 giờ ngày 19 tháng 7.\n2, Mỗi lần trao đổi sẽ tiêu tốn 1000 \"thơ văn u uất\"/\"thơ của tiếc nuối\"/\"Thơ vui vẻ\", ngẫu nhiên nhận được năm phần thưởng vật phẩm trong khu vườn.\n3, Các phần thưởng vật phẩm trong mỗi khu vườn được chia thành hai loại là \"vật phẩm đặc biệt\" và \"vật phẩm bình thường\", khi đặt lại có thể làm số lượng còn lại của phần thưởng vật phẩm đặc biệt đặt lại về giới hạn, quy tắc cụ thể như sau:\n(1)Hai lần đặt lại đầu tiên: Khi không còn số lượng \"vật phẩm đặc biệt\", Người Giữ Gìn có thể chọn đặt lại, khi đặt lại sẽ làm số lượng còn lại của \"vật phẩm đặc biệt\" và \"vật phẩm bình thường\" trở về giới hạn; cũng có thể chọn tiếp tục trao đổi, khi không còn số lượng \"vật phẩm bình thường\", phải đặt lại mới có thể tiếp tục trao đổi.\n(2)Bắt đầu từ lần đặt lại thứ 3: Chỉ có thể đặt lại khi không còn số lượng \"vật phẩm bình thường\", việc đặt lại sẽ làm số lượng còn lại của \"vật phẩm bình thường\" trở về giới hạn, \"vật phẩm đặc biệt\" sẽ không còn được đặt lại nữa.\n4, Sau 9:00 ngày 5 tháng 8(GMT+8), số lượng \"thơ văn\" chưa trao đổi sẽ được thu hồi theo tỷ lệ mỗi 200 cái đổi lấy \"Vé hoa hồng vàng\" ×5000, xin Người Giữ Gìn chú ý kiểm tra email.\n\n<Title:Bản ghi đặc nhiệm>\n1, Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Nơi cư trú của hoa hồng\" sẽ được mở miễn phí. Mỗi 2 ngày sẽ có sự kiện mới, sau khi hoàn thành \"Bản ghi đặc nhiệm: Nơi cư trú của hoa hồng\" có thể nhận được bạc tâm, vòng mệnh SR giới hạn hoạt động \"Hoa và Thơ của Quá Khứ\" và các phần thưởng khác, phần thưởng thành tựu chỉ được mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận thưởng.\n2, Sau khi hoạt động kết thúc, tiến độ điều tra của \"Bản ghi đặc nhiệm: Nơi cư trú của hoa hồng\" sẽ được giữ lại, nếu trong thời gian hoạt động chưa mở khóa \"Bản ghi đặc nhiệm: Nơi cư trú của hoa hồng\", sau khi hoạt động kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" ×7 để mở khóa.\n3, Dù có trong thời gian hoạt động hay không, sau khi hoàn thành \"Bản ghi đặc nhiệm: Nơi cư trú của hoa hồng\" vẫn có thể nhận được \"Mật lệnh: Thơ dâng mùa xuân\"."
  },
  Activity_55110_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_55457_ActivityName = {
    Text = "Chia đôi yên bình"
  },
  Activity_56427_ActivityName = {
    Text = "Linh hồn của người chăn gia súc·tái hiện"
  },
  Activity_56427_ActivityPlot = {
    Text = "Ông đã chịu khổ vì các ngươi, gánh lấy tai ương của các ngươi. \n Nhờ thịt máu Người đã hy sinh, các ngươi được chữa lành; \n Nhờ sự sống Người đã trao, các ngươi được tha thứ."
  },
  Activity_56427_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Hiện trường bán đấu giá từ thiện tại đền thánh\""
  },
  Activity_56427_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1. Trong thời gian sự kiện, Người giữ bí mật có thể thông qua cách chơi giới hạn thời gian \"Đường đền thánh\", \"Lòng tốt của Công dân\" và \"Phần thưởng thành tựu\"để thu thập tiền tệ sự kiện \"Phiếu bán hàng từ thiện\". \"Phiếu bán hàng từ thiện\" có thể được đổi lấy các mặt hàng ngẫu nhiên tại \"Sân từ thiện tại đền thánh\", bao gồm SSR vòng mệnh giới hạn sự kiện \"người trong gương\", Hạt Nhân Sạch Will, Lõi Lưu Minh, v. v...\n2. Trong thời gian sự kiện, \"Bản ghi đặc nhiệm: Màu máu\" sẽ được mở miễn phí. Hoàn thành thành tựu sự kiện còn có thể nhận được hình đại diện giới hạn sự kiện \"Tên của chìa khóa bạc: Salvador\"!\n\n<Title:Thời gian sự kiện>\n1. Ngày 26 tháng 8 9:00 - ngày 9 tháng 9 9:00(GMT+8), tất cả các nội dung sự kiện đều có thể tham gia.\n2. Ngày 9 tháng 9 9:00 - ngày 16 tháng 9 9:00(GMT+8), chỉ giữ lại \"Sân từ thiện tại đền thánh\" và \"Phần thưởng thành tựu\", các nội dung khác đã kết thúc không thể tham gia.\n\n<Title:Đường đền thánh>\n1. \"Đường đền thánh\" bao gồm 5 màn chơi, mỗi 2 ngày tự động mở 1 màn.\n2. Mỗi lần thử thách tiêu tốn \"Menophin\" ×120. Thử thách thành công sẽ nhận được tiền tệ sự kiện \"Phiếu bán hàng từ thiện\".\n3. Sau khi hoàn thành màn chơi, sẽ mở khóa tính năng \"tái hiện\" của màn đó. Lưu ý: khi sử dụng tính năng \"tái hiện\", sẽ không nhận được tỷ lệ đồng điều.\n4. Có thể sử dụng sự trợ giúp của hội bạn cũ và \"cảm ứng: ngã rẽ linh hồn\"để giúp bạn dễ dàng vượt qua màn chơi hơn.\n\n<Title:Hiệu ứng sáng rực>\n1. Dưới ảnh hưởng của \"Hào quang linh hồn\", Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu xuất trận) có thể khiến phần thưởng nhiệm vụ của màn chơi \"Đường đền thánh\" là \"Phiếu bán hàng từ thiện\" có thể nhận thêm hiệu ứng rơi(bao gồm tái hiện), chi tiết hiệu ứng như sau:\n· Thể thức tỉnh \"Salvador\": khởi linh 0/1/2/3 trở lên, hiệu ứng tăng 20%/30%/40%/50%.\n· SSR vòng mệnh \"Bảng đá Thánh ngôn\": Vị trí chồng 0/1/2/3 trở lên, hiệu ứng tăng 20%/30%/40%/50%.\n· SR vòng mệnh \"người trong gương\": Vị trí chồng 0/1/2/3 trở lên, hiệu ứng tăng 20%/30%/40%/50%.\n2. \"Hiệu ứng sáng rực\" của Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính bằng cách cộng dồn.\n3. Đặc biệt, phần thưởng thử thách hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Hiệu ứng sáng rực\".\n\n<Title:cảm ứng: ngã rẽ linh hồn>\n1. Người giữ bí mật có thể thông qua hoàn thành thành tựu sự kiện để nhận \"Trái tim sám hối\".\n2. Tiêu hao \"Trái tim sám hối\", kích hoạt \"cảm ứng: ngã rẽ linh hồn\", có thể nhận được các hiệu ứng sau:\n(1) Giúp Người giữ bí mật mạnh hơn trong hoạt động gameplay \"Đường đền thánh\" và \"Bản ghi đặc nhiệm: Màu máu\", thử thách dễ dàng hơn.\n(2) Tăng tỷ lệ đồng điều thu được sau khi hoàn thành thử thách \"Đường đền thánh\".\n(3) Kích hoạt hoạt động gameplay \"Lòng tốt của Công dân\".\n\n<Title:Lòng tốt của Công dân>\n1. Sau khi kích hoạt cảm ứng \"cách dễ dàng\", mỗi giờ tự động nhận được 60 \"Phiếu bán hàng từ thiện\", lưu trữ tối đa 25 giờ.\n2. Sau khi kích hoạt cảm ứng \"Sự chuộc tội, Sự chuộc tội\", mỗi giờ tự động nhận thêm 1800 Vé hoa hồng vàng.\n\n<Title: Sân từ thiện tại đền thánh>\n1. \"Sân từ thiện tại đền thánh\" có tổng cộng ba cửa hàng, thời gian mở cửa như sau:\n· \"Cửa hàng nhỏ của Bà Grey\": mở vào ngày 26 tháng 8 lúc 9 giờ.\n· \"Bán hàng từ thiện kỳ diệu của John lớn\": mở vào ngày 29 tháng 8 lúc 9 giờ.\n· \"Smith khuyến mãi\": mở vào ngày 1 tháng 9 lúc 9 giờ.\n2. Mỗi lần trao đổi sẽ tiêu tốn 1000 \"Phiếu bán hàng từ thiện\", ngẫu nhiên nhận được năm phần thưởng sản phẩm từ cửa hàng.\n3. Các phần thưởng sản phẩm của mỗi cửa hàng được chia thành hai loại \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\", khi đặt lại có thể đặt lại số lượng phần thưởng đặc biệt vật phẩm còn lại tối đa, cụ thể quy tắc như sau:\n(1) Hai lần đặt lại đầu tiên: Khi \"Đặc biệt vật phẩm\" không còn lại số lượng, Người giữ bí mật có thể chọn đặt lại. Sau khi đặt lại, số lượng \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" sẽ thiết lập lại tối đa; hoặc tiếp tục trao đổi. Khi \"Vật phẩm bình thường\" cũng không còn số lượng, cần phải đặt lại mới có thể tiếp tục trao đổi.\n(2) Từ lần đặt lại thứ ba trở đi: Chỉ khi \"Vật phẩm bình thường\" không còn lại số lượng mới có thể đặt lại. Việc đặt lại sẽ đặt lại số lượng tối đa của \"Vật phẩm bình thường\", \"Đặc biệt vật phẩm\" sẽ không đặt lại.\n4. Sau ngày 16 tháng 9 lúc 9:00(GMT+8), các \"Phiếu bán hàng từ thiện\" chưa trao đổi còn lại sẽ được thu hồi với tỉ lệ mỗi 200 cái đổi thành \"Vé hoa hồng vàng ×5000\", Người giữ bí mật vui lòng kiểm tra thư.\n\n<Title: Bản ghi đặc nhiệm>\n1. Trong thời gian sự kiện, \"Bản ghi đặc nhiệm: Màu máu\" sẽ được mở miễn phí.\n2. Sau khi kết thúc sự kiện, tiến độ điều tra của \"Bản ghi đặc nhiệm: Màu máu\" sẽ được Giữ lại. Nếu chưa mở khóa \"Bản ghi đặc nhiệm: Màu máu\" trong thời gian sự kiện, sau khi kết thúc sự kiện vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" ×7 để mở khóa.\n3. Bất kể có trong thời gian sự kiện hay không, hoàn thành \"Bản ghi đặc nhiệm: Màu máu\"đều có thể nhận được \"Mật lệnh: Dấu hiệu thần thánh xuất hiện\".\n\n<Title:Đền bù phục chế>\n1. Trước đây đã mở khóa \"Bản ghi đặc nhiệm: Màu máu\" của Người giữ bí mật và lần này mở lại trong suốt thời gian phục chế sự kiện sẽ nhận được đền bù \"Phiếu bán hàng từ thiện\" ×700.\n2. Trước đây đã nhận được hình đại diện giới hạn sự kiện \"Tên của chìa khóa bạc: Salvador\" của Người giữ bí mật, khi nhận lại sẽ tự động chuyển đổi thành \"Phiếu bán hàng từ thiện\" ×2000.\n3. Trước đây đã nhận được vật liệu kích hoạt cảm ứng \"Trái tim sám hối\" của Người giữ bí mật, mỗi một \"Trái tim sám hối\" dư thừa sẽ tự động chuyển đổi thành \"Vé hoa hồng vàng\" ×5000.\n"
  },
  Activity_56427_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_56428_ActivityName = {
    Text = "Lễ tế thẳm sâu·Phiên bản tái hiện"
  },
  Activity_56428_ActivityPlot = {
    Text = "Phản chiếu trên biển sâu, giấc mơ của vua tan biến, vương quốc của thần đã thối rữa. \nNàng từ những ảo mộng cũ kỹ bước tới, đi vào đống đổ nát của tương lai sụp đổ. \nNàng hỏi hố sâu, hố sâu im lặng không lời. \nNàng dâng lễ tế cho hố sâu, đáp lại nàng, chỉ có chính bản thân nàng."
  },
  Activity_56428_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Tiếng vọng từ vực thẳm\""
  },
  Activity_56428_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thông qua Hoạt động gameplay giới hạn \"Sự xuất hiện của Thần Quốc\", \"Lệnh của vua\" và \"Phần thưởng thành tựu\" để thu thập tiền hoạt động, tiền hoạt động có thể dùng để hiến dâng trong \"Phản hồi của vực thẳm\" nhằm nhận thưởng đạo cụ, bao gồm vòng mệnh SR Giới hạn hoạt động \"Gọi của Biển Sâu\", đá triết học, Hạt Nhân Sạch Will, Lõi Lưu Minh, v.v.\n2. Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Xâm phạm\" sẽ mở miễn phí, hoàn thành thành tựu hoạt động còn có thể nhận ảnh đại diện Giới hạn hoạt động \"Tên của chìa khóa bạc: Miriam\"!\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 4 tháng 11 - 9:00 ngày 18 tháng 11 (GMT+8), có thể tham gia tất cả nội dung hoạt động.\n2. 9:00 ngày 18 tháng 11 - 9:00 ngày 25 tháng 11 (GMT+8), chỉ Giữ lại \"Phản hồi của vực thẳm\" và \"Phần thưởng thành tựu\", các nội dung khác đều Đã kết thúc và không thể tham gia.\n\n<Title: Sự xuất hiện của Thần Quốc>\n1. \"Sự xuất hiện của Thần Quốc\" bao gồm 5 Màn chơi, mỗi 2 ngày tự động mở 1 Màn chơi.\n2. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền hoạt động.\n3. Sau khi Hoàn thành Màn chơi, mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên và \"Cộng Hưởng: Lễ tế Hải Uyên\" để giúp bạn Hoàn thành dễ dàng hơn.\n\n<Title: Bonus Tế Phẩm>\n1. người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể giúp \"nước mắt của người thờ cúng\", \"Máu của người thờ cúng\" và \"tủy của người tế lễ\" trong phần thưởng nhiệm vụ Màn chơi \"Sự xuất hiện của Thần Quốc\" nhận thêm bonus rơi (bao gồm tái hiện), mức bonus cụ thể như sau:\n· Thể thức tỉnh \"Miriam\": khởi linh 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n· vòng mệnh SSR \"sức mạnh thành tâm\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n· vòng mệnh SR \"Gọi của Biển Sâu\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n2. \"Bonus Tế Phẩm\" của Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo hình thức cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Bonus Tế Phẩm\".\n\n<Title:Cộng Hưởng: Lễ tế Hải Uyên>\n1. người giữ bí mật có thể thông qua hoàn thành thành tựu hoạt động để nhận \"Trái Tim Tín Tâm\".\n2. Tiêu hao \"Trái Tim Tín Tâm\", kích hoạt \"Cộng Hưởng: Lễ tế Hải Uyên\", có thể nhận các bonus sau:\n(1) Giúp người giữ bí mật trở nên mạnh hơn trong Hoạt động gameplay \"Sự xuất hiện của Thần Quốc\", khiêu chiến dễ dàng hơn.\n(2) Tăng tiền hoạt động nhận được sau khi Hoàn thành khiêu chiến \"Sự xuất hiện của Thần Quốc\".\n(3) Kích hoạt Hoạt động gameplay \"Lệnh của vua\".\n\n<Title: Lệnh của vua>\n· Sau khi kích hoạt cộng hưởng \"Thử thách hy sinh\", mỗi giờ tự động nhận được 60 \"nước mắt của người thờ cúng\", tối đa tích lũy 25 giờ.\n\n<Title: Phản hồi của vực thẳm>\n1. \"Phản hồi của vực thẳm\" có tổng cộng 3 bàn thờ, thời gian mở như sau:\n· \"Altar của Nước Mắt Tinh Khiết\": 9:00 ngày 4 tháng 11 ~ 9:00 ngày 25 tháng 11.\n· \"Bàn thờ máu khỉ\": 9:00 ngày 6 tháng 11 ~ 9:00 ngày 25 tháng 11.\n· \"Bàn thờ Tinh hồn\": 9:00 ngày 8 tháng 11 ~ 9:00 ngày 25 tháng 11.\n2. Mỗi lần dâng Lễ vật sẽ tiêu hao 1000 \"nước mắt của người thờ cúng\" / \"Máu của người thờ cúng\" / \"tủy của người tế lễ\", ngẫu nhiên nhận được 5 phần thưởng vật phẩm trong bàn thờ.\n3. Phần thưởng vật phẩm của mỗi bàn thờ chia thành hai loại là \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\", khi đặt lại có thể khiến số lượng còn lại của phần thưởng vật phẩm chỉ định được đặt lại về mức tối đa, quy tắc cụ thể như sau:\n(1) 2 lần đặt lại đầu: Khi \"Đặc biệt vật phẩm\" không còn số lượng dư, người giữ bí mật có thể chọn đặt lại, sau khi đặt lại sẽ đặt lại số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về mức tối đa; cũng có thể chọn tiếp tục dâng Lễ vật, khi \"Vật phẩm bình thường\" cũng không còn số lượng dư, phải tiến hành đặt lại mới có thể tiếp tục dâng Lễ vật.\n(2) Bắt đầu đặt lại từ lần thứ 3: Chỉ khi \"Vật phẩm bình thường\" không còn số lượng dư mới có thể tiến hành đặt lại, đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về mức tối đa, \"Đặc biệt vật phẩm\" sẽ không đặt lại nữa.\n\n<Title: Thế giới Mộng Ảo>\n1. Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Xâm phạm\" sẽ mở miễn phí.\n2. Sau khi hoạt động kết thúc, tiến độ điều tra của \"Thế giới Mộng Ảo: Xâm phạm\" sẽ được Giữ lại. Nếu trong thời gian hoạt động Chưa mở khóa \"Thế giới Mộng Ảo: Xâm phạm\", sau khi hoạt động kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" × 7 để mở khóa.\n3. Bất kể có trong thời gian hoạt động hay không, sau khi Hoàn thành \"Thế giới Mộng Ảo: Xâm phạm\" đều có thể nhận được \"Mật lệnh: Lễ hội Biển\".\n\n<Title:Bồi thường mở lại>\n1. người giữ bí mật trước đó đã mở khóa \"Thế giới Mộng Ảo: Xâm phạm\", khi mở khóa lại trong thời gian hoạt động mở lại lần này sẽ nhận được bồi thường \"nước mắt của người thờ cúng\" × 700.\n2. người giữ bí mật trước đó đã nhận ảnh đại diện Giới hạn hoạt động \"Tên của chìa khóa bạc: Miriam\", khi nhận trùng lặp sẽ tự động chuyển đổi thành \"nước mắt của người thờ cúng\" × 2000.\n3. người giữ bí mật trước đó đã nhận nguyên liệu kích hoạt cộng hưởng \"Trái Tim Tín Tâm\", mỗi khi nhận thêm 1 \"Trái Tim Tín Tâm\" dư thừa sẽ tự động chuyển đổi thành \"Vé hoa hồng vàng\" × 5000.\n"
  },
  Activity_56428_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_56429_ActivityName = {
    Text = "Một nửa bước cách"
  },
  Activity_56429_ActivityPlot = {
    Text = "Cô ấy luôn đi trước mọi người. \n Một bước, hai bước, dấu chân của cô ấy dẫn dắt bước chân của mọi người. \n Nhưng mọi người thường dễ quên rằng, ranh giới giữa thiên tài và kẻ điên chỉ mỏng như một sợi tóc."
  },
  Activity_56429_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Lời dạy của thầy\""
  },
  Activity_56429_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\nTrong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ sự kiện \"Phụ kiện búp bê\" thông qua các chế độ chơi giới hạn thời gian \"Cánh cửa hư vô\" và \"Phần thưởng thành tựu\", \"Phụ kiện búp bê\" có thể đổi lấy phần thưởng trong \"Dạy dỗ của thầy cô\", bao gồm vòng mệnh SR giới hạn sự kiện \"Cây gậy của người chăn cừu\", Lõi Lưu Minh, Hạt Nhân Sạch Will, Phân mảnh đá hiền, Tinh thể mịn, v. v.\n\n<Title:Cánh cửa hư vô>\n1,\"Cánh cửa hư vô\" bao gồm 9 màn chơi nguyên liệu không cần khám phá mà chỉ chiến đấu, mỗi ngày mở 1 màn.\n2, Mỗi lần thách đấu sẽ tiêu tốn \"Menophin\" × 120, thành công trong thách đấu sẽ nhận được nguyên liệu nuôi dưỡng và tiền tệ sự kiện.\n3, Sau khi hoàn thành màn chơi, sẽ mở khóa chức năng \"tái hiện\" của màn chơi đó. Xin lưu ý: khi sử dụng chức năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4, Có thể sử dụng sự hỗ trợ của hội cựu sinh viên để giúp bạn dễ dàng hoàn thành màn chơi hơn.\n\n<Title:Phụ kiện búp bê tăng cường>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu tham gia) sẽ làm cho phần thưởng nhiệm vụ trong màn chơi \"Cánh cửa hư vô\" nhận được thêm phần rơi \"Phụ kiện búp bê\"(bao gồm tái hiện), cụ thể như sau:\n·Thể thức tỉnh \"Tan chảy · Đóa\": khởi linh 0/1/2/3 trở lên, tăng cường 20%/30%/40%/50%\n·Vòng mệnh SSR \"Ma-nơ-canh của miền quên lãng\": vị trí chồng 0/1/2/3 trở lên, tăng cường 20%/30%/40%/50%\n·Vòng mệnh SR \"Cây gậy của người chăn cừu\": vị trí chồng 0/1/2/3 trở lên, tăng cường 20%/30%/40%/50%\n2, Các thể thức tỉnh hoặc vòng mệnh khác nhau có \"tăng cường phụ kiện búp bê\" sẽ được tính theo cách cộng dồn.\n3, Đặc biệt, phần thưởng thách đấu lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi các tăng cường trên.\n\n<Title:Dạy dỗ của thầy cô>\n1, Mỗi lần \"Đổi phụ kiện\" sẽ tiêu tốn 750 \"Phụ kiện búp bê\", ngẫu nhiên nhận 5 phần thưởng trong \"Dạy dỗ của thầy cô\".\n2, Phần thưởng vật phẩm trong \"Dạy dỗ của thầy cô\"được chia thành 2 loại: \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\", khi thiết lập lại có thể làm cho số lượng còn lại của phần thưởng vật phẩm đặc biệt được thiết lập lại về giới hạn, quy tắc cụ thể như sau:\n(1)5 lần thiết lập đầu tiên: khi không còn số lượng \"Đặc biệt vật phẩm\", Người Giữ Gìn có thể chọn thiết lập lại, sau khi thiết lập lại sẽ đưa số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về giới hạn; cũng có thể chọn tiếp tục đổi, khi không còn số lượng \"Vật phẩm bình thường\", phải thực hiện thiết lập lại để tiếp tục đổi.\n(2)Thiết lập lại từ lần thứ 6 trở đi: khi không còn số lượng \"Vật phẩm bình thường\" mới có thể thực hiện thiết lập lại, thiết lập lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn, \"Đặc biệt vật phẩm\" sẽ không còn được thiết lập lại nữa.\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 17 tháng 2 đến 9:00 ngày 3 tháng 3(GMT+8), tất cả nội dung trong tổng quan hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 3 tháng 3 đến 9:00 ngày 10 tháng 3(GMT+8), chỉ giữ lại \"Dạy dỗ của thầy cô\" và \"Phần thưởng thành tựu\", các nội dung khác đều đã kết thúc không thể tham gia.\n3, Sau 9:00 ngày 10 tháng 3(GMT+8), số lượng \"Phụ kiện búp bê\" còn lại chưa được đổi sẽ được thu hồi theo tỷ lệ mỗi cái đổi lấy \"Vé hoa hồng vàng\" × 40, xin Người Giữ Gìn chú ý kiểm tra email."
  },
  Activity_56429_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_56430_ActivityName = {
    Text = "Giao hưởng vô hình"
  },
  Activity_56430_ActivityPlot = {
    Text = "Giao hưởng là nghệ thuật kết nối, những đường đi của các nhạc cụ đan xen thành một bản đồ chằng chịt. \nTrong lưới dệt của anh, mỗi nốt nhạc đều sẽ đảm nhận vai trò của mình. \nHãy lắng nghe, một bản giao hưởng tuyệt vời sắp được trình diễn."
  },
  Activity_56430_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"An Miên Cung\""
  },
  Activity_56430_ActivityTips = {
    Text = "<Title:Tóm tắt hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thông qua các chế độ giới hạn thời gian \"Tiếng gầm rền\" và \"Phần thưởng thành tựu\"để thu thập tiền tệ hoạt động \"Canto hào hùng\",\"Canto hào hùng\" có thể được đổi lấy phần thưởng hấp dẫn tại \"Cung điện An Miên\", bao gồm vòng mệnh SR giới hạn hoạt động \"Buổi biểu diễn không bao giờ ngừng\", \"Hạt Nhân Sạch Will\",\"Lõi Lưu Minh\",\"Phân mảnh đá hiền\",\"Tinh thể mịn\" v. v.\n2, Trong thời gian hoạt động, hoàn thành nhiệm vụ của \"Phần thưởng thành tựu\" có thể nhận được hình đại diện giới hạn hoạt động \"Tên của chìa khóa bạc: Hamlin\", vòng mệnh SR giới hạn hoạt động \"Buổi biểu diễn không bao giờ ngừng\", bạc tâm và số lượng lớn tiền tệ hoạt động \"Canto hào hùng\".\n\n<Title:Thời gian hoạt động>\n1, Từ 9 giờ ngày 9 tháng 9 đến 9 giờ ngày 23 tháng 9(GMT+8), tất cả nội dung hoạt động đều có thể tham gia.\n2, Từ 9 giờ ngày 23 tháng 9 đến 9 giờ ngày 30 tháng 9(GMT+8), chỉ giữ lại \"Cung điện An Miên\" và \"Phần thưởng thành tựu\", các nội dung khác đều đã kết thúc và không thể tham gia.\n\n<Title:Tiếng gầm rền>\n1,\"Tiếng gầm rền\" bao gồm 9 màn chơi, mỗi ngày tự động mở 1 màn.\n2, Mỗi lần thử thách sẽ tiêu tốn \"Menophin\" × 120, thử thách các màn chơi khác nhau ngoài việc nhận được các nguyên liệu rơi khác nhau, còn sẽ nhận được tiền tệ hoạt động \"Canto hào hùng\".\n3, Màn chơi hoạt động lần này là màn chơi nguyên liệu chiến đấu trực tiếp, sau khi hoàn thành có thể tái hiện! Mỗi lần \"tái hiện\" tiêu tốn \"Menophin\" × 120.\n4, Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n\n<Title:Thêm vào bản nhạc>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu ra trận) có thể khiến tiền thưởng nhiệm vụ trong màn chơi \"Tiếng gầm rền\" nhận được tiền tệ \"Canto hào hùng\" thêm phần rơi(bao gồm tái hiện), cụ thể như sau:\n·Thể thức tỉnh \"Hamlin\": Khởi linh 0/1/2/3 trở lên, thêm 20%/30%/40%/50%\n·Vòng mệnh SSR \"Khúc cầu hồn vĩnh cửu\": Vị trí chồng 0/1/2/3 trở lên, thêm 20%/30%/40%/50%\n·Vòng mệnh SR \"Buổi biểu diễn không bao giờ ngừng\": Vị trí chồng 0/1/2/3 trở lên, thêm 20%/30%/40%/50%\n2, Các \"thêm vào bản nhạc\" của thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thử thách lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"thêm vào bản nhạc\".\n\n<Title:Cung điện An Miên>\n1,\"Cung điện An Miên\" chỉ mở cửa từ 9 giờ ngày 9 tháng 9 đến 9 giờ ngày 30 tháng 9(GMT+8).\n2, Sau 9 giờ ngày 30 tháng 9(GMT+8), số lượng \"Canto hào hùng\" chưa đổi còn lại sẽ được thu hồi theo tỷ lệ mỗi phần đổi \"Vé hoa hồng vàng\" × 40, xin Người Giữ Gìn chú ý kiểm tra email."
  },
  Activity_56430_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_56431_ActivityName = {
    Text = "Chính vị các ngôi sao"
  },
  Activity_56431_ActivityPlot = {
    Text = "Lúc sao đang chính vị, thai động trong ngực như trống đánh. \nCơn ác mộng đen tối đã gặm nhấm cô nhiều năm, được đón nhận bởi vô số tín đồ với nước mắt hạnh phúc khi kết cục đến. \nTừ @1bóng tối @2, vị @3 vĩ đại giáng trần."
  },
  Activity_56431_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"thai thánh nở\""
  },
  Activity_56431_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1. Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập ba loại \"phôi thai\" thông qua các chế độ chơi giới hạn thời gian \"tử cung tối tăm\" và\"phần thưởng thành tựu\".\"phôi thai\" có thể được đổi lấy phần thưởng đồ vật trong \"thai thánh nở\", bao gồm vòng mệnh SR giới hạn hoạt động \"Ngủ dưới sông băng\",\"Hạt Nhân Sạch Will\",\"Lõi Lưu Minh\",\"Phân mảnh đá hiền\",\"Tinh thể mịn\", v. v.\n2. Trong thời gian hoạt động, hoàn thành nhiệm vụ\"phần thưởng thành tựu\" có thể nhận được hình đại diện giới hạn hoạt động \"Tên của chìa khóa bạc: Goliath\", vòng mệnh SR giới hạn hoạt động \"Ngủ dưới sông băng\" và số lượng lớn \"phôi thai\".\n\n<Title:Thời gian hoạt động>\n1. Từ 9:00 ngày 29 tháng 7 đến 9:00 ngày 12 tháng 8(GMT+8), tất cả nội dung hoạt động đều có thể tham gia.\n2. Từ 9:00 ngày 12 tháng 8 đến 9:00 ngày 19 tháng 8(GMT+8), chỉ giữ lại \"thai thánh nở\" và\"phần thưởng thành tựu\", các nội dung khác đều đã kết thúc và không thể tham gia.\n\n<Title: Tử cung tối tăm>\n1.\"tử cung tối tăm\" bao gồm 7 màn chơi, mỗi ngày tự động mở 1 màn.\n2. Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thách thức thành công sẽ nhận được tiền tệ hoạt động \"phôi thai vô thức\",\"Embrio vô dục\" và\"phôi không no\".\n3. Sau khi hoàn thành màn chơi, mở khóa chức năng \"tái hiện\" của màn đó. Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4. Có thể sử dụng trợ chiến từ hội cựu sinh viên để giúp bạn dễ dàng hoàn thành màn chơi hơn.\n5. Sau khi hoàn thành màn chơi ở bất kỳ độ khó nào, mở khóa độ khó điên cuồng của màn chơi đó. Hoàn thành lần đầu độ khó điên cuồng sẽ nhận được phần thưởng tiền tệ hoạt động phong phú.\n6. Xin lưu ý: Thách thức độ khó điên cuồng không tiêu tốn Menophin, không thể tái hiện, và sau lần hoàn thành đầu tiên, thách thức lại sẽ không nhận được phần thưởng tiền tệ hoạt động.\n\n<Title: Tăng cường phôi thai>\n1. Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu ra trận) có thể làm cho phần thưởng nhiệm vụ trong màn chơi \"tử cung tối tăm\" bao gồm \"phôi thai vô thức\",\"Embrio vô dục\" và\"phôi không no\" nhận được thêm tỷ lệ rơi(bao gồm tái hiện), cụ thể như sau:\n·Thể thức tỉnh \"Muphí\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·Vòng mệnh SSR \"Chào đời bí mật\": vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·Vòng mệnh SR \"Ngủ dưới sông băng\": vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n2. Tăng cường \"phôi thai\" của những thể thức tỉnh hoặc vòng mệnh khác nhau được tính theo cách cộng dồn.\n3. Đặc biệt, phần thưởng thách thức lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"tăng cường phôi thai\".\n\n<Title: Thai thánh nở>\n1.\"thai thánh nở\" chỉ mở trong khoảng thời gian từ 9:00 ngày 29 tháng 7 đến 9:00 ngày 19 tháng 8(GMT+8).\n2. Sau 9:00 ngày 19 tháng 8(GMT+8), số lượng \"phôi thai\" chưa đổi còn lại sẽ được thu hồi theo tỷ lệ mỗi \"Vé hoa hồng vàng\" × 40, xin Người Giữ Gìn chú ý kiểm tra email."
  },
  Activity_56431_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_56432_ActivityName = {
    Text = "Khi tuyết sơn tan chảy"
  },
  Activity_56432_ActivityPlot = {
    Text = "Elworth luôn phủ đầy băng tuyết, giống như lòng căm hận của cô ấy. \nKhi tương lai và quá khứ chạm tay vào nhau, chiến binh sẽ giương cao thanh kiếm, lao tới trả thù số phận. \nKhi cô ấy đối mặt với những con sóng đen, bạn chính là biểu tượng dẫn lối của cô ấy."
  },
  Activity_56432_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Hàm Núi Khổng Lồ\""
  },
  Activity_56432_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập ba loại \"nụ hoa\" thông qua các chế độ giới hạn thời gian \"Sự tham vọng của thú vật\" và \"Phần thưởng thành tựu\". \"Nụ hoa\" có thể được sử dụng để trao đổi trong \"Miệng Núi Khổng Lồ\" nhằm nhận phần thưởng vật phẩm, bao gồm vòng mệnh SR giới hạn hoạt động \"Đợi đến khi tuyết sơn tan\", \"Hạt Nhân Sạch Will\", \"Lõi Lưu Minh\", \"Phân mảnh đá hiền\", \"Tinh thể mịn\", v.v.\n2, Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Người trở về của Elworth\" sẽ được mở miễn phí.\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 7 tháng 10 đến 9:00 ngày 21 tháng 10 (GMT+8), tất cả nội dung hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 21 tháng 10 đến 9:00 ngày 28 tháng 10 (GMT+8), chỉ giữ lại \"Miệng Núi Khổng Lồ\" và \"Phần thưởng thành tựu\", các nội dung khác đã kết thúc không thể tham gia.\n\n<Title:Sự tham vọng của thú vật>\n1, \"Sự tham vọng của thú vật\" bao gồm 5 cấp độ, mỗi 2 ngày tự động mở 1 cấp độ.\n2, Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thành công thách thức sẽ nhận được tiền tệ hoạt động \"Bông hoa đóng băng\", \"Búp hoa sương bạc\" và \"Bông hướng dương non\".\n3, Sau khi hoàn thành cấp độ, mở khóa chức năng \"Tái hiện\" của cấp độ đó. Xin lưu ý: Khi sử dụng chức năng \"Tái hiện\", không thể nhận tỷ lệ đồng điều.\n4, Có thể sử dụng sự trợ giúp từ hội cựu sinh viên và \"Cảm ứng: Tiêu thụ núi\" để giúp bạn dễ dàng hoàn thành hơn.\n5, Ngày thứ 2 sau khi mở khóa cấp độ, mở khóa độ khó điên cuồng của cấp độ đó. Hoàn thành lần đầu độ khó điên cuồng có thể nhận được phần thưởng tiền tệ hoạt động phong phú.\n6, Xin lưu ý: Thách thức độ khó điên cuồng không tiêu tốn Menophin, không thể tái hiện, và sau lần đầu hoàn thành, thách thức lặp lại sẽ không nhận được phần thưởng tiền tệ hoạt động.\n\n<Title: Thêm nụ hoa>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể (không yêu cầu tham gia) có thể làm cho phần thưởng nhiệm vụ trong cấp độ \"Sự tham vọng của thú vật\" bao gồm \"Bông hoa đóng băng\", \"Búp hoa sương bạc\" và \"Bông hướng dương non\" nhận được thêm phần thưởng rơi (bao gồm tái hiện), cụ thể như sau:\n· Thể thức tỉnh \"Dây máu · Shiro\": Khởi linh 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n· Vòng mệnh SSR \"Chìm trong màu đỏ thẫm\": Vị trí chồng 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n· Vòng mệnh SR \"Đợi đến khi tuyết sơn tan\": Vị trí chồng 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n2, Các \"Thêm nụ hoa\" từ các thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3, Đặc biệt, phần thưởng thách thức lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"Thêm nụ hoa\".\n\n<Title:Cảm ứng: Tiêu thụ núi>\n1, Người giữ bí mật có thể nhận \"Trái Tim Tiêu Thụ\" bằng cách hoàn thành thành tựu hoạt động.\n2, Tiêu tốn \"Trái Tim Tiêu Thụ\", kích hoạt \"Cảm ứng: Tiêu thụ núi\", có thể giúp Người Giữ Gìn trở nên mạnh mẽ hơn trong chế độ hoạt động \"Sự tham vọng của thú vật\", thách thức dễ dàng hơn.\n\n<Title:Miệng Núi Khổng Lồ>\n1, \"Miệng Núi Khổng Lồ\" có ba cửa hàng trao đổi, thời gian mở như sau:\n· \"Tham vọng nuốt chửng\": Mở vào 9 giờ ngày 7 tháng 10.\n· \"Ý chí báo thù\": Mở vào 9 giờ ngày 9 tháng 10.\n· \"Hy vọng tái sinh\": Mở vào 9 giờ ngày 11 tháng 10.\n2, Mỗi lần trao đổi sẽ tiêu tốn 1000 \"Bông hoa đóng băng\"/\"Búp hoa sương bạc\"/\"Bông hướng dương non\", ngẫu nhiên nhận được năm phần thưởng vật phẩm trong cửa hàng trao đổi.\n3, Phần thưởng vật phẩm trong mỗi cửa hàng trao đổi được chia thành \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\", khi đặt lại có thể làm cho số lượng còn lại của phần thưởng vật phẩm đặc biệt được đặt lại về mức tối đa, quy tắc cụ thể như sau:\n(1) Hai lần đặt lại đầu tiên: Khi \"Đặc biệt vật phẩm\" không còn số lượng còn lại, Người Giữ Gìn có thể chọn đặt lại, sau khi đặt lại sẽ đưa \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về số lượng tối đa; cũng có thể chọn tiếp tục trao đổi, khi \"Vật phẩm bình thường\" cũng không còn số lượng còn lại, phải thực hiện đặt lại mới có thể tiếp tục trao đổi.\n(2) Bắt đầu từ lần đặt lại thứ 3: Khi \"Vật phẩm bình thường\" không còn số lượng còn lại mới có thể thực hiện đặt lại, việc đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về mức tối đa, \"Đặc biệt vật phẩm\" sẽ không còn được đặt lại nữa.\n4, Sau 9:00 ngày 28 tháng 10 (GMT+8), các \"nụ hoa\" chưa trao đổi còn lại sẽ được thu hồi theo tỷ lệ mỗi đổi \"Vé hoa hồng vàng\" × 40, xin Người Giữ Gìn lưu ý kiểm tra email.\n\n<Title:Bản ghi đặc nhiệm>\n1, Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Người trở về của Elworth\" sẽ được mở miễn phí. Mỗi 2 ngày sẽ phát hành sự kiện mới, sau khi hoàn thành \"Bản ghi đặc nhiệm: Người trở về của Elworth\" có thể nhận được \"Bạc tâm\", phần thưởng vòng mệnh SR giới hạn hoạt động \"Đợi đến khi tuyết sơn tan\", phần thưởng thành tựu chỉ được mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận.\n2, Sau khi kết thúc hoạt động, tiến độ điều tra của \"Bản ghi đặc nhiệm: Người trở về của Elworth\" sẽ được giữ lại, nếu trong thời gian hoạt động không mở khóa \"Bản ghi đặc nhiệm: Người trở về của Elworth\", sau khi kết thúc hoạt động vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" × 7 để mở khóa.\n3, Dù trong thời gian hoạt động hay không, sau khi hoàn thành \"Bản ghi đặc nhiệm: Người trở về của Elworth\" đều có thể nhận được \"Mật lệnh: Sự giác ngộ của những ngọn núi\"."
  },
  Activity_56432_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_56433_ActivityName = {
    Text = "Sổ tay thám tử nổi tiếng"
  },
  Activity_56433_ActivityPlot = {
    Text = "Một cuốn sổ tay bình thường. \nGhi chép lại những kinh nghiệm làm việc nhiều năm của một thám tử nổi tiếng. \nHy vọng cung cấp một chút cảm hứng cho những người trẻ tuổi mong muốn trở thành thám tử."
  },
  Activity_56433_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại vẫn chỉ có thể tham gia \"Câu lạc bộ May mắn\""
  },
  Activity_56433_ActivityTips = {
    Text = "<Title:Hoạt động giới thiệu>\n1,Trong thời gian sự kiện, Người Giữ Gìn có thể thu thập tiền tệ sự kiện\"Chip quyết định\"thông qua chế độ chơi giới hạn thời gian \"Truyện đêm trăng\"và\"Phần thưởng thành tựu\",\"Chip quyết định\"có thể đổi phần thưởng phong phú trong\"Câu lạc bộ May mắn\", bao gồm SR vòng mệnh giới hạn sự kiện\"Roulette Số Phận\",\"Hạt Nhân Sạch Will\",\"Lõi Lưu Minh\",\"Phân mảnh đá hiền\",\"Tinh thể mịn\"v.v.\n2,Trong thời gian sự kiện, hoàn thành nhiệm vụ trong\"Phần thưởng thành tựu\"sẽ nhận được ảnh đại diện giới hạn sự kiện\"Tên của chìa khóa bạc: Lắc\", SR vòng mệnh giới hạn sự kiện\"Roulette Số Phận\", bạc tâm và lượng lớn tiền sự kiện\"Chip quyết định\".\n3,Trong thời gian sự kiện,\"Bản ghi đặc nhiệm: Chúc săn bắn vui vẻ!\"sẽ được mở miễn phí.\n\n<Title:Thời gian sự kiện>\n1,12 tháng 8, 9:00 - 26 tháng 8, 9:00 (GMT+8), tất cả nội dung sự kiện có thể tham gia.\n2,26 tháng 8, 9:00 - 2 tháng 9, 9:00 (GMT+8), chỉ giữ lại\"Câu lạc bộ May mắn\"và\"Phần thưởng thành tựu\", các nội dung khác đã Đã kết thúc không thể tham gia.\n\n<Title:Truyện đêm trăng>\n1,\"Truyện đêm trăng\"bao gồm 9 màn chơi, mỗi ngày tự động mở 1 màn.\n2,Mỗi lần thử thách sẽ tiêu hao \"Menophin\"× 120, thử thách các màn chơi khác nhau ngoài việc nhận được vật phẩm rơi khác nhau còn nhận được tiền sự kiện\"Chip quyết định\".\n3,Màn chơi sự kiện lần này là màn chơi vật phẩm chiến đấu trực tiếp, sau khi Hoàn thành có thể tái hiện! Mỗi lần \"tái hiện\"tiêu hao \"Menophin\"× 120.\n4,Lưu ý: Khi sử dụng tính năng\"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n\n<Title:Tăng thêm Chip>\n1,Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể (không yêu cầu đưa vào đội) có thể khiến phần thưởng nhiệm vụ của màn chơi\"Truyện đêm trăng\"nhận thêm rơi thêm\"Chip quyết định\"(bao gồm tái hiện), tăng thêm cụ thể như sau:\n·Thể thức tỉnh\"Lắc\": khởi linh0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n·SSR vòng mệnh\"Thời khắc may mắn\": Vị trí chồng0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n·SR vòng mệnh\"Roulette Số Phận\": Vị trí chồng0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n2,Tăng thêm Chip của thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính gộp đè lên nhau.\n3,Đặc biệt, phần thưởng lần đầu chinh phục độ khó điên cuồng sẽ không chịu ảnh hưởng bởi\"Tăng thêm Chip\".\n\n<Title:Câu lạc bộ May mắn>\n1,\"Câu lạc bộ May mắn\"chỉ mở trong khoảng thời gian 12 tháng 8, 9:00 - 2 tháng 9, 9:00 (GMT+8).\n2,Sau 9:00, ngày 2 tháng 9 (GMT+8),\"Chip quyết định\"còn Còn lại chưa đổi sẽ được thu hồi theo tỷ lệ mỗi Chip đổi được\"Vé hoa hồng vàng\"× 40, xin Người Giữ Gìn chú ý kiểm tra email.\n\n<Title:Bản ghi đặc nhiệm>\n1,Trong\"Bản ghi đặc nhiệm: Chúc săn bắn vui vẻ!\", Người Giữ Gìn sẽ sử dụng biên đội đặc biệt với cốt truyện cài đặt sẵn\"Lắc\"để tham gia thử thách.\n2,Hoàn thành\"Bản ghi đặc nhiệm: Chúc săn bắn vui vẻ!\"sẽ nhận được Mật lệnh mới\"Mật lệnh: Một tiếng súng\"."
  },
  Activity_56433_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_56434_ActivityName = {
    Text = "Cánh cửa Vạn Tượng"
  },
  Activity_56434_ActivityPlot = {
    Text = "Không ai biết được những năm tháng cô ấy im lặng trước cánh cửa. \nCô ấy vốn không có ý định tham gia vào bất kỳ thế giới cụ thể nào, không nên để bất kỳ dòng thời gian liên tục nào chi phối tinh thần, không cho phép bất kỳ thứ gì xao động sự ổn định của cánh cửa tận cùng. \nCho đến khoảnh khắc ánh mắt cô ấy gặp ánh mắt của bạn."
  },
  Activity_56434_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"tiếng vang\""
  },
  Activity_56434_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ sự kiện \"Poin Cuối cùng\" thông qua các chế độ chơi giới hạn \"Kiểm tra cuối cùng\" và\"Phần thưởng thành tựu\".\"Poin Cuối cùng\" có thể được đổi lấy phần thưởng hấp dẫn trong \"Tiếng vọng\", bao gồm bánh xe số phận SR giới hạn sự kiện \"Cánh cửa Sự thật\",\"Hạt Nhân Sạch Will\",\"Lõi Lưu Minh\",\"Phân mảnh đá hiền\",\"Tinh thể mịn\" v. v.\n2, Trong thời gian hoạt động, hoàn thành nhiệm vụ\"Phần thưởng thành tựu\" sẽ nhận được biểu tượng giới hạn sự kiện \"Tên của chìa khóa bạc: Tà Vy\", bánh xe số phận SR giới hạn sự kiện \"Cánh cửa Sự thật\", bạc tâm và một lượng lớn tiền tệ sự kiện \"Poin Cuối cùng\".\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 18 tháng 11 đến 9:00 ngày 2 tháng 12(GMT+8), tất cả nội dung sự kiện đều có thể tham gia.\n2, Từ 9:00 ngày 2 tháng 12 đến 9:00 ngày 9 tháng 12(GMT+8), chỉ giữ lại \"Tiếng vọng\" và\"Phần thưởng thành tựu\", các nội dung khác đã kết thúc không thể tham gia.\n\n<Title:Kiểm tra cuối cùng>\n1,\"Kiểm tra cuối cùng\" bao gồm 9 màn chơi, mỗi ngày tự động mở 1 màn.\n2, Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thách thức các màn chơi khác nhau ngoài việc nhận được các vật liệu khác nhau, còn sẽ nhận được tiền tệ sự kiện \"Poin Cuối cùng\".\n3, Màn chơi sự kiện lần này là màn chơi vật liệu chiến đấu trực tiếp, sau khi hoàn thành có thể tái hiện! Mỗi lần \"tái hiện\" tiêu tốn \"Menophin\" × 120.\n4, Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n\n<Title:Tăng cường Poin Cuối cùng>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc bánh xe số phận cụ thể(không yêu cầu xuất trận) có thể khiến \"Poin Cuối cùng\" trong phần thưởng nhiệm vụ màn chơi \"Kiểm tra cuối cùng\" nhận được thêm phần thưởng rơi(bao gồm tái hiện), cụ thể như sau:\n·Thể thức tỉnh \"Tà Vy\": Khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·Bánh xe số phận SSR \"Vòng quay vô định\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·Bánh xe số phận SR \"Cánh cửa Sự thật\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n2, Các \"tăng cường Poin Cuối cùng\" của các thể thức tỉnh hoặc bánh xe số phận khác nhau sẽ được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thách thức lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"tăng cường Poin Cuối cùng\".\n\n<Title:Tiếng vọng>\n1,\"Tiếng vọng\" chỉ mở cửa từ 9:00 ngày 18 tháng 11 đến 9:00 ngày 9 tháng 12(GMT+8).\n2, Sau 9:00 ngày 9 tháng 12(GMT+8), số\"Poin Cuối cùng\" chưa được đổi còn lại sẽ được thu hồi theo tỷ lệ mỗi cái đổi lấy \"Vé hoa hồng vàng\" × 40, xin Người Giữ Gìn chú ý kiểm tra email."
  },
  Activity_56434_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_56435_ActivityName = {
    Text = "Đa tầng chữa lành·tái hiện"
  },
  Activity_56435_ActivityPlot = {
    Text = "Hysteria, còn được gọi là chứng cuồng loạn, chứng hysteria. \nTrong thời đại của các bạn, nó đồng nghĩa với cái chết. \n\nMay mắn thay, các nhà khoa học và điều tra viên của Misaque cũng đầy nhiệt huyết và quyết tâm: họ nhất quyết vượt qua thử thách này."
  },
  Activity_56435_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Phân tích Nhân cách\""
  },
  Activity_56435_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ hoạt động \"Ghép ký ức\" thông qua các chế độ chơi giới hạn thời gian \"Mã ký ức\",\"Bộ nhớ biên\" và\"Phần thưởng thành tựu\". \"Ghép ký ức\" có thể được sử dụng để mua hàng hóa trong \"Phân tích nhân cách\", bao gồm bánh xe định mệnh SR giới hạn hoạt động \"Định mệnh của Bạc Khô\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v. v.\n2, Trong thời gian hoạt động,\"Bản ghi đặc nhiệm: Sự bình yên bị chia cắt\" sẽ được mở khóa miễn phí trong thời gian có hạn, và hoàn thành thành tựu hoạt động còn có thể nhận được hình đại diện giới hạn hoạt động \"Tên của chìa khóa bạc:\" 24 \"\"!\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 21 tháng 10 đến 9:00 ngày 4 tháng 11(GMT+8), tất cả các chế độ chơi hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 4 tháng 11 đến 9:00 ngày 11 tháng 11(GMT+8), chỉ có thể tham gia \"Phân tích nhân cách\" và phần thưởng thành tựu.\n\n<Title:Mã ký ức>\n1,\"Mã ký ức\" bao gồm 5 màn chơi, mỗi 2 ngày sẽ tự động mở khóa 1 màn.\n2, Mỗi lần thử thách sẽ tiêu tốn \"Menophin\" × 120, và thành công trong thử thách sẽ nhận được tiền tệ hoạt động.\n3, Sau khi hoàn thành màn chơi, sẽ mở khóa chức năng \"Tái hiện\" của màn chơi đó. Xin lưu ý: Khi sử dụng chức năng \"Tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng sự trợ giúp của hội cựu sinh viên và\"Cảm ứng: Phân li\"để giúp bạn dễ dàng vượt qua hơn.\n\n<Title:Tăng cường lý trí>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc bánh xe định mệnh cụ thể(không yêu cầu ra trận) có thể làm cho phần thưởng nhiệm vụ trong màn chơi \"Mã ký ức\" có\"Ghép ký ức\" nhận được thêm phần rơi, cụ thể như sau:\n·Thể thức tỉnh \"24\": Khởi linh 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%.\n·Bánh xe định mệnh SSR \"Sự phản đòn của cơ thể biến dạng\": Vị trí chồng 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%.\n·Bánh xe định mệnh SR \"Định mệnh của Bạc Khô\": Vị trí chồng 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%.\n2, Các \"Tăng cường lý trí\" của các thể thức tỉnh hoặc bánh xe định mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thử thách lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"Tăng cường lý trí\".\n\n<Title:Cảm ứng: Phân li>\n1, Người giữ bí mật có thể nhận được \"Trái tim phân chia\" bằng cách hoàn thành thành tựu hoạt động.\n2, Tiêu tốn \"Trái tim phân chia\", kích hoạt \"Cảm ứng: Phân li\", có thể nhận được các tăng cường sau:\n(1)Giúp Người Giữ Gìn trở nên mạnh mẽ hơn trong các chế độ chơi hoạt động \"Mã ký ức\" và\"Bản ghi đặc nhiệm: Sự bình yên bị chia cắt\", thử thách trở nên dễ dàng hơn.\n(2)Tăng cường phần thưởng nhận được sau khi hoàn thành thử thách \"Mã ký ức\".\n(3)Kích hoạt chế độ chơi hoạt động \"Bộ nhớ biên\".\n\n<Title:Bộ nhớ biên>\n1, Sau khi kích hoạt cảm ứng \"Chẩn đoán: Rối loạn phân ly nhân cách\", mỗi giờ sẽ tự động nhận được 60 \"Ghép ký ức α\", tối đa lưu trữ 25 giờ.\n2, Sau khi kích hoạt cảm ứng \"Cộng hưởng nhận thức\", mỗi giờ sẽ tự động nhận được 30 \"Ghép ký ức β\", tối đa lưu trữ 25 giờ.\n\n<Title:Bản ghi đặc nhiệm>\n1, Trong thời gian hoạt động,\"Bản ghi đặc nhiệm: Sự bình yên bị chia cắt\" sẽ được mở khóa miễn phí.\n2, Sau khi kết thúc hoạt động, tiến độ điều tra của \"Bản ghi đặc nhiệm: Sự bình yên bị chia cắt\" sẽ được giữ lại, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian hoạt động. Nếu trong thời gian hoạt động không mở khóa \"Bản ghi đặc nhiệm: Sự bình yên bị chia cắt\", sau khi kết thúc hoạt động vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" ×7 để mở khóa.\n3, Dù có trong thời gian hoạt động hay không, sau khi hoàn thành \"Bản ghi đặc nhiệm: Sự bình yên bị chia cắt\" sẽ nhận được \"Mật lệnh: Toàn bộ của cô ấy\".\n\n<Title:Bồi thường phục hồi>\n1, Những Người Giữ Gìn đã mở khóa \"Bản ghi đặc nhiệm: Sự bình yên bị chia cắt\" trước đây, khi mở khóa lại trong thời gian hoạt động phục hồi này sẽ nhận được bồi thường \"Ghép ký ức α\" ×700.\n2, Những Người Giữ Gìn đã nhận được hình đại diện giới hạn hoạt động \"Tên của chìa khóa bạc:\" 24 \"\" trước đây, khi nhận lại sẽ tự động chuyển đổi thành \"Ghép ký ức α\" ×2000.\n3, Những Người Giữ Gìn đã nhận được vật liệu kích hoạt cảm ứng \"Trái tim phân chia\" trước đây, mỗi khi nhận được 1 cái \"Trái tim phân chia\" thừa sẽ tự động chuyển đổi thành \"Vé hoa hồng vàng\" ×5000.\n"
  },
  Activity_56435_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_56436_ActivityName = {
    Text = "Bữa tiệc cháy rực·Tái hiện"
  },
  Activity_56436_ActivityPlot = {
    Text = "Isara U, thành phố trong hồ, được cho là quê hương của Vanda. \nLần này, bạn sẽ đi qua cánh cửa giấc mơ, đến với những ngọn tháp cổ xưa với vô số chiếc chuông reo vang…"
  },
  Activity_56436_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"hòm báu kỳ diệu của Vanda\""
  },
  Activity_56436_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thông qua lối chơi giới hạn thời gian \"Bữa tiệc bừng cháy\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ hoạt động \"Xương cẳng chân nguyên bản\", \"Amónito lá tròn\", \"Di tích xoắn ốc\". Tiền tệ hoạt động có thể dùng để mua vật phẩm trong \"hòm báu kỳ diệu của Wanda\", bao gồm vòng mệnh SR Giới hạn hoạt động \"Ánh mắt của Isarau\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v.v.\n2. Trong thời gian hoạt động, \"duy thức tiềm hành: Bữa tiệc bừng cháy\" sẽ mở khóa miễn phí có hạn giờ, hoàn thành thành tựu hoạt động còn có thể nhận hình đại diện Giới hạn hoạt động \"Tên của chìa khóa bạc: Vanda\"!\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 23/9 - 9:00 ngày 7/10 (GMT+8), có thể tham gia tất cả các lối chơi hoạt động.\n2. 9:00 ngày 7/10 - 9:00 ngày 14/10 (GMT+8), chỉ có thể tham gia \"hòm báu kỳ diệu của Wanda\" và phần thưởng thành tựu.\n\n<Title:Thành phố trong hồ>\n1. \"Thành phố trong hồ\" có 7 Màn chơi, mỗi ngày tự động mở 1 màn.\n2. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền tệ hoạt động.\n3. Sau khi Hoàn thành Màn chơi, sẽ mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", sẽ không thể nhận được tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên và \"Cộng hưởng: Lệnh bí mật\" để giúp bạn vượt màn dễ dàng hơn.\n\n<Title:Bonus Kỳ Trân>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể nhận thêm bonus rơi tiền tệ hoạt động trong phần thưởng nhiệm vụ Màn chơi \"Thành phố trong hồ\", cụ thể như sau:\n· Thể thức tỉnh \"Vanda\": khởi linh 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n· Vòng mệnh SSR \"Sắc lệch nữ hoàng\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n· Vòng mệnh SR \"Ánh mắt của Isarau\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n2. \"Bonus Kỳ Trân\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được cộng dồn khi kết toán.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Bonus Kỳ Trân\".\n\n<Title:Cộng hưởng: Lệnh bí mật>\n1. Người giữ bí mật có thể thông qua hoàn thành thành tựu hoạt động để nhận \"Trái tim hưởng lạc\".\n2. Tiêu hao \"Trái tim hưởng lạc\" để kích hoạt \"Cộng hưởng: Lệnh bí mật\", có thể giúp người giữ bí mật trở nên mạnh hơn trong \"Thành phố trong hồ\", khiêu chiến dễ dàng hơn; cũng có thể giúp người giữ bí mật nhận thêm tiền tệ hoạt động khi Hoàn thành màn.\n\n<Title:Duy thức tiềm hành>\n1. Trong thời gian hoạt động, \"Bữa tiệc bừng cháy\" có thể mở khóa miễn phí.\n2. Sau khi hoạt động kết thúc, tiến độ điều tra của \"Bữa tiệc bừng cháy\" sẽ được Giữ lại, sau khi hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian hoạt động cũng có thể nhận phần thưởng điều tra tương đương trong hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"Bữa tiệc bừng cháy\", sau khi kết thúc hoạt động vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" × 3 để mở khóa.\n4. Bất kể có trong thời gian hoạt động hay không, sau khi Hoàn thành \"Bữa tiệc bừng cháy\" đều có thể nhận được \"Mật lệnh: Tiệc Thối Rữa\".\n\n<Title:Bồi thường mở lại>\n1. Người giữ bí mật trước đây đã mở khóa \"duy thức tiềm hành: Bữa tiệc bừng cháy\", khi mở khóa lại trong đợt hoạt động mở lại lần này sẽ nhận được bồi thường \"Xương cẳng chân nguyên bản\" × 300.\n2. Người giữ bí mật trước đây đã nhận hình đại diện Giới hạn hoạt động \"Tên của chìa khóa bạc: Vanda\", khi nhận trùng lặp sẽ tự động chuyển đổi thành \"Xương cẳng chân nguyên bản\" × 2000.\n3. Người giữ bí mật trước đây đã nhận nguyên liệu kích hoạt cộng hưởng \"Trái tim hưởng lạc\", mỗi 1 \"Trái tim hưởng lạc\" dư thừa nhận được sẽ tự động chuyển đổi thành \"Vé hoa hồng vàng\" × 5000.\n"
  },
  Activity_56436_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_56477_ActivityName = {
    Text = "Xâm phạm"
  },
  Activity_56478_ActivityName = {
    Text = "Chúc săn bắn vui vẻ!"
  },
  Activity_56479_ActivityName = {
    Text = "Người chăn linh hồn"
  },
  Activity_56480_ActivityName = {
    Text = "Tiệc Đám Đốt"
  },
  Activity_56481_ActivityName = {
    Text = "Người trở về của Elworth"
  },
  Activity_56482_ActivityName = {
    Text = "Chia đôi yên bình"
  },
  Activity_59841_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59841_ActivityPlot = {
    Text = "Sau khi mua,\"Daphodel\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn kỹ năng Lv4>"
  },
  Activity_59842_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59842_ActivityPlot = {
    Text = "Sau khi mua,\"Wanda\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn kỹ năng Lv4>"
  },
  Activity_59843_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59843_ActivityPlot = {
    Text = "Sau khi mua,\"Turu\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn kỹ năng Lv4>"
  },
  Activity_59844_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59844_ActivityPlot = {
    Text = "Sau khi mua, \"Thais\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn bộ kỹ năng Lv4>"
  },
  Activity_59845_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59845_ActivityPlot = {
    Text = "Sau khi mua, \"Miriam\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn bộ kỹ năng Lv4>"
  },
  Activity_59846_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59846_ActivityPlot = {
    Text = "Sau khi mua, \"Hamelin\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn bộ kỹ năng Lv4>"
  },
  Activity_59847_ActivityName = {
    Text = "Hồi Tưởng Hành Trình Hiến Lễ VIII"
  },
  Activity_59847_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_59848_ActivityName = {
    Text = "Hồi Tưởng Hành Trình Hiến Lễ III"
  },
  Activity_59848_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_59849_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59849_ActivityPlot = {
    Text = "Sau khi mua, \"Huyết Liên·Shilo\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn bộ kỹ năng Lv4>"
  },
  Activity_59850_ActivityName = {
    Text = "Lễ Hiến Truy Tư Hành Trình I"
  },
  Activity_59850_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_59851_ActivityName = {
    Text = "Lễ Hiến Truy Tư Hành Trình·Tự"
  },
  Activity_59851_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_59852_ActivityName = {
    Text = "Hồi Tưởng Hành Trình Hiến Lễ VII"
  },
  Activity_59852_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_59853_ActivityName = {
    Text = "Hồi Tưởng Hành Trình Hiến Lễ VI"
  },
  Activity_59853_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_59854_ActivityName = {
    Text = "Hồi Tưởng Hành Trình Hiến Lễ V"
  },
  Activity_59854_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_59855_ActivityName = {
    Text = "Hồi Tưởng Hành Trình Hiến Lễ IV"
  },
  Activity_59855_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_59856_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59856_ActivityPlot = {
    Text = "Sau khi mua,\"Murphy\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn kỹ năng Lv4>"
  },
  Activity_59857_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59857_ActivityPlot = {
    Text = "Sau khi mua, \"Lake\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn bộ kỹ năng Lv4>"
  },
  Activity_59858_ActivityName = {
    Text = "Hồi Tưởng Hành Trình Hiến Lễ II"
  },
  Activity_59858_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_59859_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59859_ActivityPlot = {
    Text = "Sau khi mua,\"Soreil\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn kỹ năng Lv4>"
  },
  Activity_59860_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59860_ActivityPlot = {
    Text = "Sau khi mua, \"Aurla\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn bộ kỹ năng Lv4>"
  },
  Activity_59861_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59861_ActivityPlot = {
    Text = "Sau khi mua, \"Salvador\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn bộ kỹ năng Lv4>"
  },
  Activity_59862_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59862_ActivityPlot = {
    Text = "Sau khi mua, \"Tavi\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn bộ kỹ năng Lv4>"
  },
  Activity_59863_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59863_ActivityPlot = {
    Text = "Sau khi mua,\"Lily\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn kỹ năng Lv4>"
  },
  Activity_59864_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59864_ActivityPlot = {
    Text = "Sau khi mua, \"\" 24 \"\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn bộ kỹ năng Lv4>"
  },
  Activity_59865_ActivityName = {
    Text = "Gói Phát Triển Siêu Giá Trị (Đã ngừng)"
  },
  Activity_59865_ActivityPlot = {
    Text = "Sau khi mua, \"Bản Nguyên·Dol\" có thể phát triển đến\n<BlueQuality:Lv50>, <BlueQuality:Toàn bộ kỹ năng Lv4>"
  },
  Activity_61156_ActivityName = {
    Text = "Hành trình cuối cùng"
  },
  Activity_61156_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Chung Yên Kỷ Hành\".\n2.\"Chung Yên Kỷ Hành\" mở vĩnh viễn.\n3. Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4. Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Người Giữ Bí Mật hãy cân nhắc chi tiêu hợp lý."
  },
  Activity_61369_ActivityName = {
    Text = "Tiệm Tiến Nhạc Luật"
  },
  Activity_61369_ActivityPlot = {
    Text = "Người Giữ Bí Mật có thể chọn một trong các Vòng Mệnh giới hạn sau để đánh thức!"
  },
  Activity_61369_ActivityTips = {
    Text = "<Title:Giới thiệu>\nHắc Trì biến ảo khôn lường, Mệnh Luân xoay chuyển tuần hoàn, dưới sự dẫn dắt của âm nhạc Hamelin, vô hạn nhạc luật cùng tấu, hội tụ thành Mệnh Luân của hành trình mà bạn đã vượt qua. Nguyện sự trợ lực của chúng đồng hành cùng bạn đến tận dấu lặng của bản tấu minh cuối cùng.\n\n<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động chỉ cần đăng nhập một ngày, là có thể tự chọn một trong 12 Mệnh Luân giới hạn sau đây để thức tỉnh, bao gồm:\"Thánh Ca Của Thần Vương\",\"Bộ Sưu Tập Quý Giá Nhất\",\"Nhân Danh Tường Vi\",\"Vượt Qua Đau Đớn\",\"Sự Khai Sinh Bí Ẩn\",\"Giới Luật Của Nữ Vương\",\"Thần Ngôn Thạch Bản\",\"Dị Thể Phản Phệ\",\"Uy Lực Của Sự Thành Kính\",\"Cuối Câu Thơ Tiên\",\"Sự Nuôi Dưỡng Từ Bi\",\"Thời Khắc May Mắn\"."
  },
  Activity_61369_BannerText = {
    Text = "Nhận miễn phí Vòng Mệnh giới hạn"
  },
  Activity_61370_ActivityName = {
    Text = "Trái tim bạc"
  },
  Activity_61370_ActivityPlot = {
    Text = "Đăng nhập hàng ngày có thể nhận Mệnh Luân SSR kỷ niệm giới hạn \"Tâm Thuần Ngân\", tổng cộng có thể nhận 16 cái！"
  },
  Activity_61370_ActivityTips = {
    Text = "<Title:Giới thiệu>\nDù thế giới có sụp đổ ra sao, chỉ cần mỗi người đều gìn giữ trái tim thuần ngân trong trẻo thuở ban đầu, câu chuyện rồi sẽ tuần hoàn, sinh mệnh mới sẽ tái sinh trên mảnh đất hoang tàn.\n\n<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động, Thủ Mật Nhân mỗi ngày sau khi đăng nhập có thể nhận Mệnh Luân SSR kỷ niệm giới hạn \"Sơ Tâm Thuần Ngân\" trong \"Sơ Tâm Thuần Ngân\", tổng cộng có thể nhận 16 lần.\n·Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Thủ Mật Nhân, phần thưởng đăng nhập trong ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_61370_BannerText = {
    Text = "Nhận miễn phí Mệnh Luân SSR giới hạn"
  },
  Activity_61371_ActivityName = {
    Text = "Nguyện Ước Sáu Cánh Nở Rộ"
  },
  Activity_61371_ActivityPlot = {
    Text = "Giữa cơn biến động của Hắc Trì, Ngân Tâm đến từ vô hạn chiều không gian đã rơi rải qua khe nứt chiều không gian bên bờ Hắc Trì. Tháp Vi cẩn thận thu gom chúng lại, đặt vào một góc Hắc Trì. Dẫu những Ngân Tâm này không thể ngăn chặn sự lan rộng của Dung Thực, nhưng nỗi nhớ và tâm ý ẩn chứa bên trong mãi mãi tỏa sáng rực rỡ."
  },
  Activity_61371_ActivityTips = {
    Text = "<Title:Giới thiệu>\nGiữa cơn biến động của Hắc Trì, Ngân Tâm đến từ vô hạn chiều không gian đã rơi rải qua khe nứt chiều không gian bên bờ Hắc Trì. Tháp Vi cẩn thận thu gom chúng lại, đặt vào một góc Hắc Trì. Dẫu những Ngân Tâm này không thể ngăn chặn sự lan rộng của Dung Thực, nhưng nỗi nhớ và tâm ý ẩn chứa bên trong mãi mãi tỏa sáng rực rỡ.\n\n<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động, Thủ Mật Nhân mỗi ngày sau khi đăng nhập có thể nhận \"Ngân Tâm\" × 1000 trong hoạt động, tối đa có thể nhận 6 lần.\n·Trong thời gian hoạt động, Thủ Mật Nhân đăng nhập tích lũy ngày thứ 7, còn có thể trực tiếp nhận thể thức tỉnh giới hạn kỳ hiện tại \"Tháp Vi\"！\n·Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Thủ Mật Nhân, phần thưởng đăng nhập trong ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_61371_BannerText = {
    Text = "Điểm danh nhận thật nhiều Ngân Tâm"
  },
  Activity_61482_ActivityName = {
    Text = "Thăng Tiến Kỷ Niệm Hiến Lễ V"
  },
  Activity_61482_ActivityPlot = {
    Text = "Đường dài vạn dặm, xói mòn u ám.\nÁnh sáng Chìa Khóa Bạc sẽ dẫn lối cho bạn và tôi."
  },
  Activity_61483_ActivityName = {
    Text = "Thăng Tiến Kỷ Niệm Hiến Lễ IV"
  },
  Activity_61483_ActivityPlot = {
    Text = "Đường dài vạn dặm, xói mòn u ám.\nÁnh sáng Chìa Khóa Bạc sẽ dẫn lối cho bạn và tôi."
  },
  Activity_61484_ActivityName = {
    Text = "Quà Kỷ Niệm Thăng Cấp VII"
  },
  Activity_61484_ActivityPlot = {
    Text = "Đường dài vạn dặm, xói mòn u ám.\nÁnh sáng Chìa Khóa Bạc sẽ dẫn lối cho bạn và tôi."
  },
  Activity_61485_ActivityName = {
    Text = "Thăng Tiến Kỷ Niệm Hiến Lễ VI"
  },
  Activity_61485_ActivityPlot = {
    Text = "Đường dài vạn dặm, xói mòn u ám.\nÁnh sáng Chìa Khóa Bạc sẽ dẫn lối cho bạn và tôi."
  },
  Activity_61486_ActivityName = {
    Text = "Thăng Tiến Kỷ Niệm Hiến Lễ I"
  },
  Activity_61486_ActivityPlot = {
    Text = "Đường dài vạn dặm, xói mòn u ám.\nÁnh sáng Chìa Khóa Bạc sẽ dẫn lối cho bạn và tôi."
  },
  Activity_61487_ActivityName = {
    Text = "Thăng Tiến Kỷ Niệm Hiến Lễ III"
  },
  Activity_61487_ActivityPlot = {
    Text = "Đường dài vạn dặm, xói mòn u ám.\nÁnh sáng Chìa Khóa Bạc sẽ dẫn lối cho bạn và tôi."
  },
  Activity_61488_ActivityName = {
    Text = "Thăng Tiến Kỷ Niệm Hiến Lễ II"
  },
  Activity_61488_ActivityPlot = {
    Text = "Đường dài vạn dặm, xói mòn u ám.\nÁnh sáng Chìa Khóa Bạc sẽ dẫn lối cho bạn và tôi."
  },
  Activity_61489_ActivityName = {
    Text = "Quà Kỷ Niệm Thăng Cấp VIII"
  },
  Activity_61489_ActivityPlot = {
    Text = "Đường dài vạn dặm, xói mòn u ám.\nÁnh sáng Chìa Khóa Bạc sẽ dẫn lối cho bạn và tôi."
  },
  Activity_61517_ActivityName = {
    Text = "Hộp Quà Tiếp Tế Điều Tra"
  },
  Activity_61517_ActivityPlot = {
    Text = "Vật tư tiếp tế điều tra do Phòng Giáo vụ Mythage cung cấp. Được Alistair tinh chế từ các vật thể trôi nổi trong Hắc Trì."
  },
  Activity_61546_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61546_ActivityPlot = {
    Text = "Sau khi mua, \"Tulu\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61547_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61547_ActivityPlot = {
    Text = "Sau khi mua, \"Orlha\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61548_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61548_ActivityPlot = {
    Text = "Sau khi mua, \"Pharos\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61549_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61549_ActivityPlot = {
    Text = "Sau khi mua, \"Elva\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61550_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61550_ActivityPlot = {
    Text = "Sau khi mua, \"Jenkin\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61551_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61551_ActivityPlot = {
    Text = "Sau khi mua, \"Pandiya\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61552_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61552_ActivityPlot = {
    Text = "Sau khi mua, \"Celeste\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61553_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61553_ActivityPlot = {
    Text = "Sau khi mua, \"\" 24 \"\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61554_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61554_ActivityPlot = {
    Text = "Sau khi mua, \"Feint\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61555_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61555_ActivityPlot = {
    Text = "Sau khi mua, \"Tincture\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61556_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61556_ActivityPlot = {
    Text = "Sau khi mua, \"Cassia\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61557_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61557_ActivityPlot = {
    Text = "Sau khi mua, \"Salvador\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61558_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61558_ActivityPlot = {
    Text = "Sau khi mua, \"Salvador\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61559_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61559_ActivityPlot = {
    Text = "Sau khi mua, \"Thais\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61560_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61560_ActivityPlot = {
    Text = "Sau khi mua, \"Lily\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61561_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61561_ActivityPlot = {
    Text = "Sau khi mua, \"Goliath\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61562_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61562_ActivityPlot = {
    Text = "Sau khi mua, \"Lily\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61563_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61563_ActivityPlot = {
    Text = "Sau khi mua, \"Shan\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61564_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61564_ActivityPlot = {
    Text = "Sau khi mua, \"Daffodil\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61565_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61565_ActivityPlot = {
    Text = "Sau khi mua, \"Nodira\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61566_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61566_ActivityPlot = {
    Text = "Sau khi mua, \"Galen\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61567_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61567_ActivityPlot = {
    Text = "Sau khi mua, \"Elva\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61568_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61568_ActivityPlot = {
    Text = "Sau khi mua, \"Rhea\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61569_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61569_ActivityPlot = {
    Text = "Sau khi mua, \"Tulu\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61570_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61570_ActivityPlot = {
    Text = "Sau khi mua, \"Caecus\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61571_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61571_ActivityPlot = {
    Text = "Sau khi mua, \"Winkel\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61572_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61572_ActivityPlot = {
    Text = "Sau khi mua, \"Wanda\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61573_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61573_ActivityPlot = {
    Text = "Sau khi mua, \"Goliah\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61574_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61574_ActivityPlot = {
    Text = "Sau khi mua, \"Lake\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61575_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61575_ActivityPlot = {
    Text = "Sau khi mua, \"Nymphia\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61576_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61576_ActivityPlot = {
    Text = "Sau khi mua, \"Caecus\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61577_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61577_ActivityPlot = {
    Text = "Sau khi mua, \"Miriam\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61578_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61578_ActivityPlot = {
    Text = "Sau khi mua, \"Lake\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61579_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61579_ActivityPlot = {
    Text = "Sau khi mua, \"Shan\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61580_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61580_ActivityPlot = {
    Text = "Sau khi mua, \"Tincture\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61581_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61581_ActivityPlot = {
    Text = "Sau khi mua, \"Rhea\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61582_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61582_ActivityPlot = {
    Text = "Sau khi mua, \"Liz\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61583_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61583_ActivityPlot = {
    Text = "Sau khi mua, \"Shilo\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61584_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61584_ActivityPlot = {
    Text = "Sau khi mua, \"Cassia\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61585_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61585_ActivityPlot = {
    Text = "Sau khi mua, \"Pharos\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61586_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61586_ActivityPlot = {
    Text = "Sau khi mua, \"Agrippa\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61587_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61587_ActivityPlot = {
    Text = "Sau khi mua, \"Nodira\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61588_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61588_ActivityPlot = {
    Text = "Sau khi mua, \"Daffodil\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61589_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61589_ActivityPlot = {
    Text = "Sau khi mua, \"Hamelin\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61590_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61590_ActivityPlot = {
    Text = "Sau khi mua, \"Liz\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61591_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61591_ActivityPlot = {
    Text = "Sau khi mua, \"Miriam\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61592_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61592_ActivityPlot = {
    Text = "Sau khi mua,\"Wanda\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61593_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61593_ActivityPlot = {
    Text = "Sau khi mua, \"Gallen\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61594_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61594_ActivityPlot = {
    Text = "Sau khi mua, \"Yuuhashi\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61595_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61595_ActivityPlot = {
    Text = "Sau khi mua, \"Taiyi\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61596_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61596_ActivityPlot = {
    Text = "Sau khi mua, \"Yuhashi\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61597_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61597_ActivityPlot = {
    Text = "Sau khi mua, \"Hamelin\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61598_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61598_ActivityPlot = {
    Text = "Sau khi mua, \"Murphy\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61599_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61599_ActivityPlot = {
    Text = "Sau khi mua, \"Sorel\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61600_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61600_ActivityPlot = {
    Text = "Sau khi mua, \"Soleil\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61601_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61601_ActivityPlot = {
    Text = "Sau khi mua, \"Shilo\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61602_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61602_ActivityPlot = {
    Text = "Sau khi mua, \"Orlha\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61603_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61603_ActivityPlot = {
    Text = "Sau khi mua, \"Tavi\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61604_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61604_ActivityPlot = {
    Text = "Sau khi mua, \"\" 24 \"\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61605_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61605_ActivityPlot = {
    Text = "Sau khi mua, \"Agrippa\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61606_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61606_ActivityPlot = {
    Text = "Sau khi mua, \"Pandia\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61607_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61607_ActivityPlot = {
    Text = "Sau khi mua, \"Huyết Liên·Shilo\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61608_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61608_ActivityPlot = {
    Text = "Sau khi mua, \"Jenkin\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61609_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61609_ActivityPlot = {
    Text = "Sau khi mua, \"Nymphia\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61610_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61610_ActivityPlot = {
    Text = "Sau khi mua, \"Winkel\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61611_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61611_ActivityPlot = {
    Text = "Sau khi mua, \"Feint\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61612_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61612_ActivityPlot = {
    Text = "Sau khi mua, \"Murphy\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61613_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61613_ActivityPlot = {
    Text = "Sau khi mua, \"Tavi\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_61614_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_61614_ActivityPlot = {
    Text = "Sau khi mua, \"Huyết Liên·Shilo\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_61615_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_61615_ActivityPlot = {
    Text = "Sau khi mua, \"Celeste\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_65387_ActivityName = {
    Text = "Lời Xin Lỗi Của Mèo Trường"
  },
  Activity_65387_ActivityPlot = {
    Text = "Gần đây do lỗ hổng trong biện pháp phòng hộ của nhà trường, dẫn đến tình trạng Dung Thực <Del:\"Văn bản tạm thời, chấm đỏ\"> xâm nhập khuôn viên trường ngày càng nhiều, gây ra nhiều bất tiện cho các học sinh. Vì vậy, phòng giáo vụ đã đặc biệt thiết lập nhiều điểm tiếp tế, phát vật tư cho các bạn học sinh như một khoản bồi thường.(Xét trách nhiệm do sai sót quản lý cơ sở vật chất, vật tư tiếp tế lần này hoàn toàn do mèo trường chịu trách nhiệm vận chuyển.)"
  },
  Activity_65387_ActivityTips = {
    Text = "<Title:Giới thiệu>\nGần đây do lỗ hổng trong biện pháp phòng hộ của nhà trường, dẫn đến tình trạng Dung Thực <Del:\"Văn bản tạm thời, chấm đỏ\"> xâm nhập khuôn viên trường ngày càng nhiều, gây ra nhiều bất tiện cho các học sinh. Vì vậy, phòng giáo vụ đã đặc biệt thiết lập nhiều điểm tiếp tế, phát vật tư cho các bạn học sinh như một khoản bồi thường.(Xét trách nhiệm do sai sót quản lý cơ sở vật chất, vật tư tiếp tế lần này hoàn toàn do mèo trường chịu trách nhiệm vận chuyển.)\n\n<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động, Thủ Mật Nhân mỗi ngày sau khi đăng nhập có thể nhận\"Ngân Tâm\"× 500 trong\"Lời Xin Lỗi Của Mèo Trường\", tối đa có thể nhận 5 lần.\n·Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Thủ Mật Nhân, phần thưởng đăng nhập trong ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65387_BannerText = {
    Text = "Điểm danh nhận Ngân Tâm"
  },
  Activity_65502_ActivityName = {
    Text = "Tiệm Tiến Nhạc Luật·Song Tấu"
  },
  Activity_65502_ActivityPlot = {
    Text = "Người Giữ Bí Mật có thể chọn một trong các Vòng Mệnh giới hạn sau để đánh thức!"
  },
  Activity_65502_ActivityTips = {
    Text = "<Title:Giới thiệu>\nHắc Trì biến ảo khôn lường, Mệnh Luân xoay chuyển tuần hoàn, dưới sự dẫn dắt của âm nhạc Hamelin, vô hạn nhạc luật cùng tấu, hội tụ thành Mệnh Luân của hành trình mà bạn đã vượt qua. Nguyện sự trợ lực của chúng đồng hành cùng bạn đến tận dấu lặng của bản tấu minh cuối cùng.\n\n<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động chỉ cần đăng nhập một ngày, là có thể tự chọn một trong 12 Mệnh Luân giới hạn sau đây để thức tỉnh, bao gồm:\"Thánh Ca Của Thần Vương\",\"Bộ Sưu Tập Quý Giá Nhất\",\"Nhân Danh Tường Vi\",\"Vượt Qua Đau Đớn\",\"Sự Khai Sinh Bí Ẩn\",\"Giới Luật Của Nữ Vương\",\"Thần Ngôn Thạch Bản\",\"Dị Thể Phản Phệ\",\"Uy Lực Của Sự Thành Kính\",\"Cuối Câu Thơ Tiên\",\"Sự Nuôi Dưỡng Từ Bi\",\"Thời Khắc May Mắn\"."
  },
  Activity_65502_BannerText = {
    Text = "Nhận miễn phí Vòng Mệnh giới hạn"
  },
  Activity_65521_ActivityName = {
    Text = "Hộp Quà Tiếp Tế Điều Tra"
  },
  Activity_65521_ActivityPlot = {
    Text = "Vật tư tiếp tế điều tra do Phòng Giáo vụ Mythage cung cấp. Được Alistair tinh chế từ các vật thể trôi nổi trong Hắc Trì."
  },
  Activity_65949_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65949_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65950_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65950_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65951_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65951_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65952_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65952_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65953_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65953_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65954_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65954_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65955_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65955_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65956_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65956_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65957_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65957_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65958_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65958_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65959_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65959_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65960_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65960_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65961_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65961_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65962_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65962_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65963_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65963_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65964_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65964_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65965_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65965_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65966_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65966_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65967_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65967_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65968_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65968_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65969_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65969_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65970_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65970_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65971_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65971_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65972_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65972_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65973_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65973_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65974_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65974_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65975_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65975_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65976_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65976_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65977_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65977_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65978_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65978_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65979_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65979_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65980_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65980_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65981_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65981_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65982_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65982_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65983_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65983_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65984_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65984_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65985_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65985_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65986_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65986_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65987_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65987_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65988_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65988_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65989_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65989_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65990_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65990_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65991_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65991_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65992_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65992_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65993_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65993_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65994_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65994_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65995_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65995_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65996_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65996_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65997_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65997_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65998_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65998_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_65999_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_65999_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66000_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66000_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66001_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66001_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66002_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66002_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66003_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66003_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66004_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66004_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66005_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66005_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66006_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66006_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66007_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66007_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66008_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66008_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66009_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66009_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66010_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66010_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66011_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66011_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66012_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66012_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66013_ActivityName = {
    Text = "Quà Tặng Học Viện"
  },
  Activity_66013_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật đăng nhập mỗi ngày, có thể nhận phần thưởng điểm danh hàng ngày trong \"Quà Tặng Học Viện\".\n2. Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng điểm danh hàng ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_66375_ActivityName = {
    Text = "Quyết định: Bóng tối nguyên thủy"
  },
  Activity_66375_ActivityPlot = {
    Text = "Đôi mắt của Ngài lướt qua hàng ngàn chiều, đối diện với Ngài là hàng ngàn hình bóng màu bạc. \nHọ nhỏ bé, yếu đuối. Họ chiến đấu để ghi nhớ, đến hơi thở cuối cùng."
  },
  Activity_66375_ActivityStageEndContent = {
    Text = "Hoạt động đã đạt được, có thể tiếp tục khám phá."
  },
  Activity_66375_ActivityTips = {
    Text = "<Title: Chung Chiến Nguyên Sơ>\n·\"Chung Chiến Nguyên Sơ\" bao gồm 7 cấp độ không thể tái hiện, thử thách trực tiếp Nguyên Thủy Chi Thị, ngày đầu mở 3 cấp độ đầu tiên, sau đó cứ mỗi 3 ngày mở thêm 1 cấp độ.\n·Mỗi lần chiến thắng khiêu chiến Nguyên Thủy Chi Thị tương ứng, bạn sẽ nhận được phần thưởng tương ứng.\n·Mỗi loại Nguyên Thủy Chi Thị đều có số lượng phân thân lớn, mỗi khi một loại Nguyên Thủy Chi Thị bị bất kỳ Người Giữ Bí Mật nào khiêu chiến thành công, số lượng \"tàn dư thế giới\" của loại Nguyên Thủy Chi Thị này sẽ giảm đi 1. Khi tất cả các phân thân của loại Nguyên Thủy Chi Thị bị tiêu diệt, cấp độ tương ứng sẽ đóng lại và không thể khiêu chiến lại.\n·Tất cả các cấp độ đều chịu ảnh hưởng của \"Dòng Lũ Đen Tối·Cuối Cùng\", nhưng mỗi cấp độ sẽ cung cấp các tạo vật khác nhau như \"lõi bạc tinh khiết\", mang lại cho bạn sức mạnh tăng cường đáng kể. Ngoài ra, mỗi cấp độ còn cung cấp tạo vật \"Toàn Tri Nhãn\", giúp Tà Vy nhận được 120 điểm điên cuồng khi bắt đầu trận chiến, đồng thời tăng cường 50% sát thương, lá chắn và hiệu ứng hồi sức sống mà cô ấy gây ra.\n·Tất cả các cấp độ phải chọn trợ chiến, trong toàn bộ hoạt động, mỗi Người Giữ Bí Mật đã quan tâm lẫn nhau chỉ có thể hỗ trợ bạn một lần. Do sử dụng trợ chiến, phần thưởng tỷ lệ đồng điều thực tế sẽ tăng thêm 50% dựa trên mức thưởng cơ bản.\n·Người Giữ Bí Mật cần hoàn thành ít nhất Hành Động Điều Tra 2-9 để tham gia hoạt động này.\n\n<Title:Điều Tra Hành Động: Chương Cuối>\n·Vẫn cần tự mình đánh bại các Nguyên Thủy Chi Thị chính trong Hành Động Điều Tra 9-5 đến 9-11. Những cấp độ đặc biệt này không có thành tựu, không có sao, cũng không có sự hỗ trợ từ tạo vật \"Toàn Tri Nhãn\", không thể sử dụng trợ chiến, và khó khăn hơn.\n·Sau khi sự kiện \"Chung Chiến Nguyên Sơ\" kết thúc, các cấp độ tiếp theo của \"Điều Tra Hành Động: Chương Cuối\" sẽ được mở khóa. Khi cùng với những Người Giữ Bí Mật khác tiêu diệt tất cả các phân thân của mọi Nguyên Thủy Chi Thị, có thể mở khóa trước các cấp độ tương ứng trong Hành Động Điều Tra 9-5 đến 9-11."
  },
  Activity_66375_BannerText = {
    Text = "Sự kiện đặc biệt đã bắt đầu!"
  },
  Activity_66908_ActivityName = {
    Text = "Hơi Thở Phong Nhưỡng"
  },
  Activity_66908_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Hơi Thở Phong Nhưỡng\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Teyis để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_67077_ActivityName = {
    Text = "Hồi Tưởng Hành Trình Hiến Lễ IX"
  },
  Activity_67077_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_67718_ActivityName = {
    Text = "Trước khi mùa xuân phai nhạt·tái hiện"
  },
  Activity_67718_ActivityPlot = {
    Text = "Tiếng cười của các cô gái vang lên, vọng lại trong khu vườn chưa bị ngọn lửa bao trùm. \nHãy tạm dừng để hòa mình vào vẻ đẹp của những ký ức xưa, bạn của tôi. \nNghe mùa xuân chưa phai tàn, thì thầm kể về những câu chuyện của quá khứ."
  },
  Activity_67718_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Nhà kính của Colette\""
  },
  Activity_67718_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập ba loại \"thơ văn\" thông qua gameplay giới hạn thời gian \"Khu vườn ký ức\", \"Nụ hôn của Myu-s\" và \"Phần Thưởng Thành Tựu\". \"Thơ văn\" có thể dùng để trao đổi lấy vật phẩm thưởng trong \"Nhà hoa của Colette\", bao gồm vòng mệnh SR giới hạn hoạt động \"Hoa và thơ của ngày hôm qua\", \"Hạt Nhân Sạch Will\", \"Lõi Lưu Minh\", \"Phân mảnh đá hiền\", \"Tinh thể mịn\", v. v.\n2, Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Nơi ở của hoa hồng\" sẽ được mở miễn phí.\n\n<Title:Thời gian hoạt động>\n1,9:00 ngày 10 tháng 8 - 9:00 ngày 7 tháng 9(GMT+8), tất cả nội dung hoạt động đều có thể tham gia.\n2,9:00 ngày 7 tháng 9 - 9:00 ngày 14 tháng 9(GMT+8), chỉ giữ lại \"Nhà hoa của Colette\" và \"Phần Thưởng Thành Tựu\", các nội dung khác đã kết thúc và không thể tham gia.\n\n<Title: Khu vườn ký ức>\n1,\"Khu vườn ký ức\" bao gồm 5 màn chơi, mỗi 2 ngày tự động mở 1 màn.\n2, Mỗi lần thử thách sẽ tiêu tốn Menophin × 120, thử thách thành công sẽ nhận được tiền tệ hoạt động \"thơ văn u uất\", \"Thơ của tiếc nuối\" và \"Thơ vui vẻ\".\n3, Sau khi hoàn thành màn chơi, mở khóa chức năng \"Tái hiện\" của màn đó. Lưu ý: Khi sử dụng chức năng \"Tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng hỗ trợ chiến đấu của hội cựu sinh viên và \"cảm ứng: Elegi Vườn\"để giúp bạn hoàn thành dễ dàng hơn.\n5, Ngày thứ 2 sau khi màn chơi được mở khóa, mở khóa độ khó điên cuồng của màn đó. Hoàn thành lần đầu độ khó điên cuồng có thể nhận được phần thưởng tiền tệ hoạt động phong phú.\n6, Lưu ý: Thử thách độ khó điên cuồng không tiêu tốn Menophin, không thể tái hiện, và sau lần đầu hoàn thành, thử thách lặp lại sẽ không nhận được thêm phần thưởng tiền tệ hoạt động.\n\n<Title: Tăng thêm thơ văn>\n1, Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu đưa vào trận) có thể giúp \"thơ văn u uất\", \"Thơ của tiếc nuối\" và \"Thơ vui vẻ\" trong phần thưởng nhiệm vụ màn chơi \"Khu vườn ký ức\" nhận được tăng thêm rơi đồ(bao gồm tái hiện), chi tiết như sau:\n·Thể thức tỉnh \"Ôrla\": khởi linh 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n·Vòng mệnh SSR \"Hồi kết của bài thơ\": Vị trí chồng 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n·Vòng mệnh SR \"Hoa và thơ của ngày hôm qua\": Vị trí chồng 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n2,\"Tăng thêm thơ văn\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thử thách lần đầu hoàn thành độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"Tăng thêm thơ văn\".\n\n<Title:cảm ứng: Elegi Vườn>\n1, Người giữ bí mật có thể nhận \"Trái tim tro tàn\" thông qua việc hoàn thành thành tựu hoạt động.\n2, Tiêu tốn \"Trái tim tro tàn\", kích hoạt \"cảm ứng: Elegi Vườn\", có thể nhận được các tăng thêm sau:\n(1)Giúp Người Giữ Gìn trở nên mạnh hơn trong gameplay hoạt động \"Khu vườn ký ức\", thử thách dễ dàng hơn.\n(2)Tăng tiền tệ hoạt động nhận được sau khi hoàn thành thử thách \"Khu vườn ký ức\".\n(3)Kích hoạt gameplay hoạt động \"Nụ hôn của Myu-s\".\n\n<Title: Nụ hôn của Myu-s>\n·Sau khi kích hoạt cảm ứng \"Vạn vật sinh trưởng\", mỗi giờ tự động nhận được \"thơ văn u uất\" × 60, tối đa lưu trữ 25 giờ.\n·Sau khi kích hoạt cảm ứng \"Trao đổi thơ lấy hoa\", \"Nụ hôn của Myu-s\" mỗi giờ có thể nhận thêm \"Thơ của tiếc nuối\" × 60.\n\n<Title: Nhà hoa của Colette>\n1,\"Nhà hoa của Colette\" có tổng cộng ba vườn hoa, thời gian mở như sau:\n·\"Vườn hoa diên vĩ\": Mở lúc 9 giờ ngày 10 tháng 8.\n·\"Vườn hoa cát cánh\": Mở lúc 9 giờ ngày 12 tháng 8.\n·\"Vườn Hoa hồng\": Mở lúc 9 giờ ngày 14 tháng 8.\n2, Mỗi lần trao đổi sẽ tiêu tốn \"thơ văn u uất\"/\"Thơ của tiếc nuối\"/\"Thơ vui vẻ\" × 750, ngẫu nhiên nhận được năm vật phẩm thưởng trong vườn hoa.\n3, Vật phẩm thưởng của mỗi vườn hoa được chia thành \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\", khi đặt lại có thể khôi phục số lượng Còn Lại của vật phẩm đặc biệt về giới hạn trên, quy tắc cụ thể như sau:\n(1)2 lần đặt lại đầu tiên: Khi \"Đặc biệt vật phẩm\" không Còn Lại, Người Giữ Gìn có thể chọn đặt lại, sau khi đặt lại sẽ khôi phục số lượng Còn Lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về giới hạn trên; cũng có thể chọn tiếp tục trao đổi, khi \"Vật phẩm bình thường\" cũng không Còn Lại, phải đặt lại mới có thể tiếp tục trao đổi.\n(2)Từ lần đặt lại thứ 3 trở đi: Chỉ khi \"Vật phẩm bình thường\" không Còn Lại mới có thể đặt lại, việc đặt lại sẽ khôi phục số lượng Còn Lại của \"Vật phẩm bình thường\" về giới hạn trên, \"Đặc biệt vật phẩm\" sẽ không được đặt lại nữa.\n4, Sau 9:00 ngày 14 tháng 9(GMT+8), \"thơ văn\" chưa được trao đổi Còn Lại sẽ được thu hồi theo tỷ lệ mỗi đơn vị đổi \"Vé hoa hồng vàng\" × 40, Người Giữ Gìn vui lòng chú ý kiểm tra hộp thư.\n\n<Title: Bản ghi đặc nhiệm>\n1, Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Nơi ở của hoa hồng\" sẽ được mở miễn phí. Cứ mỗi 2 ngày sẽ có sự kiện mới, sau khi hoàn thành \"Bản ghi đặc nhiệm: Nơi ở của hoa hồng\" có thể nhận được bạc tâm, vòng mệnh SR giới hạn hoạt động \"Hoa và thơ của ngày hôm qua\" và các phần thưởng khác trong phần thưởng thành tựu. Phần thưởng thành tựu chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận.\n2, Sau khi hoạt động kết thúc, tiến độ điều tra của \"Bản ghi đặc nhiệm: Nơi ở của hoa hồng\" sẽ được giữ lại. Nếu chưa mở khóa \"Bản ghi đặc nhiệm: Nơi ở của hoa hồng\" trong thời gian hoạt động, sau khi hoạt động kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" ×7 để mở khóa.\n3, Dù có trong thời gian hoạt động hay không, sau khi hoàn thành \"Bản ghi đặc nhiệm: Nơi ở của hoa hồng\"đều có thể nhận được \"Mật lệnh: Bài thơ dâng mùa xuân\"."
  },
  Activity_67718_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_67719_ActivityName = {
    Text = "Sự kiện ưu đãi mở khóa đặc biệt"
  },
  Activity_67721_ActivityName = {
    Text = "Trước khi mùa xuân phai nhạt·tái hiện"
  },
  Activity_67721_ActivityPlot = {
    Text = "Tiếng cười của các cô gái vang lên, vọng lại trong khu vườn chưa bị ngọn lửa bao trùm. \nHãy tạm dừng để hòa mình vào vẻ đẹp của những ký ức xưa, bạn của tôi. \nNghe mùa xuân chưa phai tàn, thì thầm kể về những câu chuyện của quá khứ."
  },
  Activity_67721_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Nhà kính của Colette\""
  },
  Activity_67721_ActivityTips = {
    Text = "<Title:Tóm tắt sự kiện>\n1, Trong thời gian sự kiện, Người Giữ Gìn có thể thu thập ba loại \"thơ văn\" thông qua các hoạt động giới hạn thời gian \"Ký ức vườn\",\"Nụ hôn của Nàng Thơ\" và\"Phần thưởng thành tựu\".\"Thơ văn\" có thể được sử dụng để trao đổi tại \"Nhà hoa của Colette\"để nhận phần thưởng đồ vật, bao gồm vòng mệnh SR giới hạn sự kiện \"Hoa và Thơ của Quá Khứ\",\"Hạt Nhân Sạch Will\",\"Lõi Lưu Minh\",\"Phân mảnh đá hiền\",\"Tinh thể mịn\" v. v.\n2, Trong thời gian sự kiện,\"Bản ghi đặc nhiệm: Nơi cư trú của hoa hồng\" sẽ được mở miễn phí.\n\n<Title:Thời gian sự kiện>\n1, Từ 9:00 ngày 25 tháng 8 đến 9:00 ngày 8 tháng 9(GMT+8), tất cả nội dung sự kiện đều có thể tham gia.\n2, Từ 9:00 ngày 8 tháng 9 đến 9:00 ngày 15 tháng 9(GMT+8), chỉ giữ lại \"Nhà hoa của Colette\" và\"Phần thưởng thành tựu\", các nội dung khác đều đã kết thúc không thể tham gia.\n\n<Title: Ký ức vườn>\n1,\"Ký ức vườn\" bao gồm 5 cấp độ, mỗi 2 ngày sẽ tự động mở 1 cấp độ.\n2, Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thách thức thành công sẽ nhận được tiền tệ sự kiện \"thơ văn u uất\",\"thơ của tiếc nuối\" và\"thơ vui vẻ\".\n3, Sau khi hoàn thành cấp độ, sẽ mở khóa chức năng \"tái hiện\" của cấp độ đó. Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", sẽ không nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng sự trợ giúp của hội cựu sinh viên và\"cảm ứng: Elegi Vườn\"để giúp bạn dễ dàng hoàn thành hơn.\n\n<Title:Thêm vào thơ văn>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu ra trận) có thể khiến phần thưởng nhiệm vụ cấp độ\"Ký ức vườn\" bao gồm \"thơ văn u uất\",\"thơ của tiếc nuối\" và\"thơ vui vẻ\" nhận được thêm phần thưởng rơi(bao gồm cả tái hiện), cụ thể như sau: \n·Thể thức tỉnh \"Ôrla\": Khởi linh 0/1/2/3 và trên, cộng thêm 20%/30%/40%/50%\n·Vòng mệnh SSR \"Hồi kết của bài thơ\": Tỷ lệ chồng 0/1/2/3 và trên, cộng thêm 20%/30%/40%/50%\n·Vòng mệnh SR \"Hoa và Thơ của Quá Khứ\": Tỷ lệ chồng 0/1/2/3 và trên, cộng thêm 20%/30%/40%/50%\n2, Các \"thêm vào thơ văn\" của thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thách thức lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"thêm vào thơ văn\".\n\n<Title:cảm ứng: Elegi Vườn>\n1, Người giữ bí mật có thể nhận \"Trái tim tro tàn\" bằng cách hoàn thành thành tựu sự kiện. \n2, Tiêu tốn \"Trái tim tro tàn\", kích hoạt \"cảm ứng: Elegi Vườn\", có thể nhận được các phần thưởng sau: \n(1)Giúp Người Giữ Gìn trở nên mạnh mẽ hơn trong hoạt động \"Ký ức vườn\", thách thức dễ dàng hơn.\n(2)Tăng tiền tệ sự kiện nhận được sau khi hoàn thành thách thức \"Ký ức vườn\".\n(3)Kích hoạt hoạt động \"Nụ hôn của Nàng Thơ\".\n\n<Title:Nụ hôn của Nàng Thơ>\n·Sau khi kích hoạt cảm ứng \"Vạn vật sinh trưởng\", mỗi giờ tự động nhận 60 \"thơ văn u uất\", tối đa lưu trữ 25 giờ.\n·Sau khi kích hoạt cảm ứng \"Trao đổi thơ lấy hoa\",\"Nụ hôn của Nàng Thơ\" có thể nhận thêm 60 \"thơ của tiếc nuối\" mỗi giờ.\n\n<Title:Nhà hoa của Colette>\n1,\"Nhà hoa của Colette\" có tổng cộng ba vườn hoa, thời gian mở như sau: \n·\"Vườn hoa diên vĩ\": Mở vào 9 giờ ngày 25 tháng 8.\n·\"Vườn hoa bồ công anh\": Mở vào 9 giờ ngày 27 tháng 8.\n·\"Vườn hoa hồng\": Mở vào 9 giờ ngày 29 tháng 8.\n2, Mỗi lần trao đổi sẽ tiêu tốn 750 \"thơ văn u uất\"/\"thơ của tiếc nuối\"/\"thơ vui vẻ\", ngẫu nhiên nhận được năm phần thưởng đồ vật trong vườn hoa.\n3, Phần thưởng đồ vật của mỗi vườn hoa được chia thành \"đặc biệt vật phẩm\" và\"vật phẩm bình thường\", khi đặt lại có thể làm số lượng còn lại của phần thưởng vật phẩm đặc biệt trở về giới hạn, quy tắc cụ thể là: \n(1)Hai lần đặt lại đầu tiên: Khi \"đặc biệt vật phẩm\" không còn số lượng, Người Giữ Gìn có thể chọn đặt lại, đặt lại sẽ đưa số lượng còn lại của \"đặc biệt vật phẩm\" và\"vật phẩm bình thường\" trở về giới hạn; cũng có thể chọn tiếp tục trao đổi, khi \"vật phẩm bình thường\" cũng không còn số lượng, phải tiến hành đặt lại mới có thể tiếp tục trao đổi.\n(2)Bắt đầu từ lần đặt lại thứ 3: Chỉ có thể tiến hành đặt lại khi \"vật phẩm bình thường\" không còn số lượng, đặt lại sẽ đưa số lượng còn lại của \"vật phẩm bình thường\" trở về giới hạn,\"đặc biệt vật phẩm\" sẽ không còn được đặt lại.\n4, Sau 9:00 ngày 15 tháng 9(GMT+8), số lượng \"thơ văn\" chưa trao đổi còn lại sẽ được thu hồi theo tỷ lệ mỗi cái đổi lấy \"Vé hoa hồng vàng\" × 40, xin Người Giữ Gìn chú ý kiểm tra email.\n\n<Title:Bản ghi đặc nhiệm>\n1, Trong thời gian sự kiện \"Bản ghi đặc nhiệm: Nơi cư trú của hoa hồng\" sẽ được mở miễn phí. Mỗi 2 ngày sẽ ra mắt sự kiện mới, sau khi hoàn thành \"Bản ghi đặc nhiệm: Nơi cư trú của hoa hồng\" có thể nhận được phần thưởng như bạc tâm, vòng mệnh SR giới hạn sự kiện \"Hoa và Thơ của Quá Khứ\" trong phần thưởng thành tựu, phần thưởng thành tựu chỉ mở trong thời gian sự kiện, sau khi sự kiện kết thúc sẽ không thể hoàn thành và nhận được.\n2, Sau khi sự kiện kết thúc, tiến trình điều tra của \"Bản ghi đặc nhiệm: Nơi cư trú của hoa hồng\" sẽ được giữ lại, nếu trong thời gian sự kiện chưa mở khóa \"Bản ghi đặc nhiệm: Nơi cư trú của hoa hồng\", sau khi sự kiện kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" ×7 để mở khóa.\n3, Bất kể có trong thời gian sự kiện hay không, sau khi hoàn thành \"Bản ghi đặc nhiệm: Nơi cư trú của hoa hồng\"đều có thể nhận được \"Mật lệnh: thơ dâng mùa xuân\"."
  },
  Activity_67721_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_67723_ActivityName = {
    Text = "Sự kiện ưu đãi mở khóa đặc biệt"
  },
  Activity_67725_ActivityName = {
    Text = "Sự kiện ‘tỷ lệ đồng điều’ gấp đôi"
  },
  Activity_67726_ActivityName = {
    Text = "Linh hồn của người chăn gia súc·tái hiện"
  },
  Activity_67726_ActivityPlot = {
    Text = "Ông đã chịu khổ vì các ngươi, gánh lấy tai ương của các ngươi. \n Nhờ thịt máu Người đã hy sinh, các ngươi được chữa lành; \n Nhờ sự sống Người đã trao, các ngươi được tha thứ."
  },
  Activity_67726_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Hiện trường bán đấu giá từ thiện tại đền thánh\""
  },
  Activity_67726_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ hoạt động \"Phiếu bán hàng từ thiện\" qua các chế độ chơi giới hạn \"Đường đền thánh\",\"Lòng tốt của công dân\" và\"Phần thưởng thành tựu\",\"Phiếu bán hàng từ thiện\" có thể được đổi lấy hàng hóa ngẫu nhiên trong \"Sân từ thiện tại đền thánh\", bao gồm vòng mệnh SR giới hạn hoạt động \"Người trong gương\", Hạt Nhân Sạch, Lõi Lưu Minh, v. v.\n2, Trong thời gian hoạt động,\"Bản ghi đặc nhiệm: Màu máu\" sẽ được mở miễn phí. Hoàn thành thành tựu hoạt động cũng sẽ nhận được biểu tượng giới hạn hoạt động \"Tên của chìa khóa bạc: Salvador\"!\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 24 tháng 3 đến 9:00 ngày 7 tháng 4(GMT+8), tất cả nội dung hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 7 tháng 4 đến 9:00 ngày 14 tháng 4(GMT+8), chỉ giữ lại \"Sân từ thiện tại đền thánh\" và\"Phần thưởng thành tựu\", các nội dung khác đã kết thúc không thể tham gia.\n\n<Title:Đường đền thánh>\n1,\"Đường đền thánh\" bao gồm 5 màn chơi, mỗi 2 ngày tự động mở 1 màn.\n2, Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thành công trong thách thức sẽ nhận được tiền tệ hoạt động \"Phiếu bán hàng từ thiện\".\n3, Sau khi hoàn thành màn chơi, mở khóa chức năng \"Tái hiện\" của màn đó. Xin lưu ý: Khi sử dụng chức năng \"Tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng sự trợ giúp của hội cựu sinh viên và\"Cảm ứng: Ngã rẽ linh hồn\"để giúp bạn dễ dàng vượt qua.\n\n<Title:Thêm sáng>\n1, Dưới ảnh hưởng của \"Sáng linh hồn\", Người Giữ Gìn có các thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu ra trận) có thể khiến tiền thưởng nhiệm vụ từ\"Đường đền thánh\" có thêm phần trăm rơi ra \"Phiếu bán hàng từ thiện\"(bao gồm cả tái hiện), cụ thể như sau:\n·Thể thức tỉnh \"Salvador\": Khởi linh 0/1/2/3 và hơn, thêm 20%/30%/40%/50%.\n·Vòng mệnh SSR \"Bảng đá Thánh ngôn\": Tỷ lệ chồng 0/1/2/3 và hơn, thêm 20%/30%/40%/50%.\n·Vòng mệnh SR \"Người trong gương\": Tỷ lệ chồng 0/1/2/3 và hơn, thêm 20%/30%/40%/50%.\n2, Các \"Thêm sáng\" của các thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thách thức lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"Thêm sáng\".\n\n<Title:Cảm ứng: Ngã rẽ linh hồn>\n1, Người giữ bí mật có thể nhận được \"Trái tim sám hối\" bằng cách hoàn thành thành tựu hoạt động.\n2, Tiêu tốn \"Trái tim sám hối\", kích hoạt \"Cảm ứng: Ngã rẽ linh hồn\", có thể nhận được các phần thưởng sau:\n(1)Giúp Người Giữ Gìn trở nên mạnh mẽ hơn trong các chế độ chơi hoạt động \"Đường đền thánh\" và\"Bản ghi đặc nhiệm: Màu máu\", thách thức dễ dàng hơn.\n(2)Tăng tỷ lệ đồng điều nhận được sau khi hoàn thành thách thức \"Đường đền thánh\".\n(3)Kích hoạt chế độ chơi hoạt động \"Lòng tốt của công dân\".\n\n<Title:Lòng tốt của công dân>\n1, Sau khi kích hoạt cảm ứng \"Cách dễ dàng\", mỗi giờ tự động nhận được 60 \"Phiếu bán hàng từ thiện\", tối đa lưu trữ 25 giờ.\n2, Sau khi kích hoạt cảm ứng \"Sự chuộc tội, Sự chuộc tội\", mỗi giờ tự động nhận thêm 1800 vé hoa hồng vàng.\n\n<Title:Sân từ thiện tại đền thánh>\n1,\"Sân từ thiện tại đền thánh\" có tổng cộng ba cửa hàng, thời gian mở như sau:\n·\"Cửa hàng nhỏ của Bà Grey\": Mở lúc 9 giờ ngày 24 tháng 3.\n·\"Bán hàng từ thiện kỳ diệu của John lớn\": Mở lúc 9 giờ ngày 27 tháng 3.\n·\"Smith khuyến mãi\": Mở lúc 9 giờ ngày 30 tháng 3.\n2, Mỗi lần đổi sẽ tiêu tốn 750 \"Phiếu bán hàng từ thiện\", ngẫu nhiên nhận được 5 phần thưởng trong cửa hàng.\n3, Phần thưởng trong mỗi cửa hàng được chia thành \"Đặc biệt vật phẩm\" và\"Vật phẩm bình thường\", khi đặt lại có thể làm số lượng phần thưởng vật phẩm đặc biệt còn lại được đặt lại về giới hạn, quy tắc cụ thể như sau:\n(1)2 lần đặt lại đầu tiên: Khi \"Đặc biệt vật phẩm\" không còn số lượng còn lại, Người Giữ Gìn có thể chọn đặt lại, sau khi đặt lại sẽ đưa số lượng còn lại của \"Đặc biệt vật phẩm\" và\"Vật phẩm bình thường\" về giới hạn; cũng có thể chọn tiếp tục đổi, khi \"Vật phẩm bình thường\" cũng không còn số lượng còn lại, phải thực hiện đặt lại mới có thể tiếp tục đổi.\n(2)Từ lần thứ 3 bắt đầu đặt lại: Khi \"Vật phẩm bình thường\" không còn số lượng còn lại mới có thể đặt lại, việc đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn,\"Đặc biệt vật phẩm\" sẽ không còn được đặt lại nữa.\n4, Sau 9:00 ngày 14 tháng 4(GMT+8), số lượng \"Phiếu bán hàng từ thiện\" chưa đổi sẽ được thu hồi theo tỷ lệ đổi lấy \"Vé hoa hồng vàng\" × 40, xin vui lòng Người Giữ Gìn chú ý kiểm tra email.\n\n<Title:Bản ghi đặc nhiệm>\n1, Trong thời gian hoạt động \"Bản ghi đặc nhiệm: Màu máu\" sẽ được mở miễn phí.\n2, Sau khi kết thúc hoạt động, tiến độ điều tra của \"Bản ghi đặc nhiệm: Màu máu\" sẽ được giữ lại, nếu trong thời gian hoạt động chưa mở khóa \"Bản ghi đặc nhiệm: Màu máu\", sau khi kết thúc hoạt động vẫn có thể tiêu tốn \"Điểm khởi đầu thực tế\" ×7 để mở khóa.\n3, Bất kể có trong thời gian hoạt động hay không, sau khi hoàn thành \"Bản ghi đặc nhiệm: Màu máu\" có thể nhận được \"Mật lệnh: Dấu hiệu thần thánh xuất hiện\".\n\n<Title:Bồi thường phục chế>\n1, Người giữ bí mật đã mở khóa \"Bản ghi đặc nhiệm: Màu máu\" trước đó, trong thời gian hoạt động phục chế này khi mở khóa lại sẽ nhận được \"Phiếu bán hàng từ thiện\" ×700 bồi thường.\n2, Người giữ bí mật đã nhận được biểu tượng giới hạn hoạt động \"Tên của chìa khóa bạc: Salvador\" trước đó, khi nhận lại sẽ tự động chuyển đổi thành \"Lời mời của Vô hình giả\" ×1.\n3, Người giữ bí mật đã nhận được vật liệu kích hoạt cảm ứng \"Trái tim sám hối\" trước đó, mỗi khi nhận được 1 cái \"Trái tim sám hối\" thừa sẽ tự động chuyển đổi thành \"Vé hoa hồng vàng\" ×5000.\n"
  },
  Activity_67726_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_67727_ActivityName = {
    Text = "Dục hải lật sóng·tái hiện"
  },
  Activity_67727_ActivityPlot = {
    Text = "Giấc mơ là sự tiết lộ của những dục vọng tiềm thức, người dạo chơi trong giấc mơ cuối cùng sẽ sa vào lưới của dục vọng, trở thành sứ đồ của tìnhdục, trừ khi……"
  },
  Activity_67727_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện tại chỉ có thể tham gia \"dục nghiệp sinh sôi\""
  },
  Activity_67727_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thông qua Hoạt động gameplay giới hạn \"ham muốn hỗn loạn\" và \"Phần thưởng thành tựu\" để thu thập tiền hoạt động \"hạt giống phong thuần\", \"hạt giống phong thuần\" có thể dùng để đổi thưởng trong \"Dục niệm sinh sôi\", bao gồm vòng mệnh SR Giới hạn hoạt động \"Nụ hôn chia ly nóng bỏng\", Lõi Lưu Minh, Hạt Nhân Sạch Will, Phân mảnh đá hiền, Tinh thể mịn, v.v.\n2. Trong thời gian hoạt động, điều kiện tham gia \"Sự cuồng nhiệt sinh sản\" được nới lỏng thành Hoàn thành \"điều tra hành động\" 2-9·Thường, đồng thời không cần đáp ứng yêu cầu tỷ lệ đồng điều của Thể thức tỉnh là có thể mở khóa \"sự kiện Sự cuồng nhiệt sinh sản\", ngoài ra yêu cầu số lượng \"điểm khởi đầu thực tế\" tiêu hao cũng đổi thành chỉ cần 1 điểm!\n3. Sự xuất hiện của một luồng sức mạnh thần bí dường như giúp bạn thiết lập mối quan hệ sâu sắc hơn với Thể thức tỉnh, trong thời gian hoạt động, tỷ lệ đồng điều nhận được qua mọi phương thức sẽ tăng gấp đôi!\n\n<Title:ham muốn hỗn loạn>\n1. \"ham muốn hỗn loạn\" bao gồm 10 Màn chơi nguyên liệu chiến đấu trực tiếp không cần thám hiểm, mỗi ngày mở 1 Màn chơi.\n2. Trong các Màn chơi nguyên liệu này, bạn sẽ trực tiếp thức tỉnh tất cả Thể thức tỉnh và nhận Di vật thiết lập sẵn, ngoài ra sau 6 hiệp sẽ nhận được 1 lần trợ giúp của Thái Di Sơ.\n3. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được nguyên liệu bồi dưỡng và tiền hoạt động.\n4. Sau khi Hoàn thành Màn chơi, mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n5. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn Hoàn thành dễ dàng hơn.\n\n<Title:Tăng cường khát vọng>\n1. người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể giúp \"hạt giống phong thuần\" trong phần thưởng nhiệm vụ Màn chơi \"ham muốn hỗn loạn\" nhận thêm bonus rơi (bao gồm tái hiện), mức bonus cụ thể như sau:\n· Thể thức tỉnh \"Thái Di Sơ\": khởi linh 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n· vòng mệnh SSR \"Từ bi dưỡng dục\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n· vòng mệnh SR \"Nụ hôn chia ly nóng bỏng\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n2. \"Tăng cường khát vọng\" của Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo hình thức cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu độ khó điên cuồng sẽ không chịu ảnh hưởng của mức tăng nói trên.\n\n<Title: Dục niệm sinh sôi>\n1. Mỗi lần \"Trao đổi hạt giống\" sẽ tiêu hao 1000 \"hạt giống phong thuần\", ngẫu nhiên nhận được 5 phần thưởng vật phẩm trong \"Dục niệm sinh sôi\".\n2. Phần thưởng vật phẩm của \"Dục niệm sinh sôi\" chia thành hai loại là \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\", khi đặt lại có thể khiến số lượng còn lại của phần thưởng vật phẩm đặc biệt được đặt lại về mức tối đa, quy tắc cụ thể như sau:\n(1) 4 lần đặt lại đầu: Khi \"Đặc biệt vật phẩm\" không còn số lượng dư, người giữ bí mật có thể chọn đặt lại, sau khi đặt lại sẽ đặt lại số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về mức tối đa; cũng có thể chọn tiếp tục trao đổi, khi \"Vật phẩm bình thường\" cũng không còn số lượng dư, phải tiến hành đặt lại mới có thể tiếp tục trao đổi.\n(2) Lần đặt lại thứ 5 trở đi: Chỉ khi \"Vật phẩm bình thường\" không còn số lượng dư mới có thể tiến hành đặt lại, đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về mức tối đa, \"Đặc biệt vật phẩm\" sẽ không đặt lại nữa.\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 16 tháng 12 - 9:00 ngày 30 tháng 12 (GMT+8), có thể tham gia tất cả nội dung trong Giới thiệu hoạt động.\n2. 9:00 ngày 30 tháng 12 - 9:00 ngày 6 tháng 1 (GMT+8), chỉ Giữ lại \"Dục niệm sinh sôi\" và \"Phần thưởng thành tựu\", các nội dung khác đều Đã kết thúc và không thể tham gia.\n3. Sau 9:00 ngày 6 tháng 1 (GMT+8), \"hạt giống phong thuần\" còn lại chưa quy đổi sẽ được thu hồi theo tỷ lệ mỗi hạt đổi thành \"Vé hoa hồng vàng\" × 40, người giữ bí mật vui lòng chú ý kiểm tra thư."
  },
  Activity_67727_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_67728_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_67729_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_67731_ActivityName = {
    Text = "Bữa tiệc cháy rực·Tái hiện"
  },
  Activity_67731_ActivityPlot = {
    Text = "Isara U, thành phố trong hồ, được cho là quê hương của Vanda. \nLần này, bạn sẽ đi qua cánh cửa giấc mơ, đến với những ngọn tháp cổ xưa với vô số chiếc chuông reo vang…"
  },
  Activity_67731_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"hòm báu kỳ diệu của Vanda\""
  },
  Activity_67731_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thông qua lối chơi giới hạn thời gian \"Bữa tiệc bừng cháy\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ hoạt động \"Xương cẳng chân nguyên bản\", \"Amónito lá tròn\", \"Di tích xoắn ốc\". Tiền tệ hoạt động có thể dùng để mua vật phẩm trong \"hòm báu kỳ diệu của Wanda\", bao gồm vòng mệnh SR Giới hạn hoạt động \"Ánh mắt của Isarau\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v.v.\n2. Trong thời gian hoạt động, \"duy thức tiềm hành: Bữa tiệc bừng cháy\" sẽ mở khóa miễn phí có hạn giờ, hoàn thành thành tựu hoạt động còn có thể nhận hình đại diện Giới hạn hoạt động \"Tên của chìa khóa bạc: Vanda\"!\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 23/9 - 9:00 ngày 7/10 (GMT+8), có thể tham gia tất cả các lối chơi hoạt động.\n2. 9:00 ngày 7/10 - 9:00 ngày 14/10 (GMT+8), chỉ có thể tham gia \"hòm báu kỳ diệu của Wanda\" và phần thưởng thành tựu.\n\n<Title:Thành phố trong hồ>\n1. \"Thành phố trong hồ\" có 7 Màn chơi, mỗi ngày tự động mở 1 màn.\n2. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền tệ hoạt động.\n3. Sau khi Hoàn thành Màn chơi, sẽ mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", sẽ không thể nhận được tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên và \"Cộng hưởng: Lệnh bí mật\" để giúp bạn vượt màn dễ dàng hơn.\n\n<Title:Bonus Kỳ Trân>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể nhận thêm bonus rơi tiền tệ hoạt động trong phần thưởng nhiệm vụ Màn chơi \"Thành phố trong hồ\", cụ thể như sau:\n· Thể thức tỉnh \"Vanda\": khởi linh 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n· Vòng mệnh SSR \"Sắc lệch nữ hoàng\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n· Vòng mệnh SR \"Ánh mắt của Isarau\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n2. \"Bonus Kỳ Trân\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được cộng dồn khi kết toán.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Bonus Kỳ Trân\".\n\n<Title:Cộng hưởng: Lệnh bí mật>\n1. Người giữ bí mật có thể thông qua hoàn thành thành tựu hoạt động để nhận \"Trái tim hưởng lạc\".\n2. Tiêu hao \"Trái tim hưởng lạc\" để kích hoạt \"Cộng hưởng: Lệnh bí mật\", có thể giúp người giữ bí mật trở nên mạnh hơn trong \"Thành phố trong hồ\", khiêu chiến dễ dàng hơn; cũng có thể giúp người giữ bí mật nhận thêm tiền tệ hoạt động khi Hoàn thành màn.\n\n<Title:Duy thức tiềm hành>\n1. Trong thời gian hoạt động, \"Bữa tiệc bừng cháy\" có thể mở khóa miễn phí.\n2. Sau khi hoạt động kết thúc, tiến độ điều tra của \"Bữa tiệc bừng cháy\" sẽ được Giữ lại, sau khi hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian hoạt động cũng có thể nhận phần thưởng điều tra tương đương trong hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"Bữa tiệc bừng cháy\", sau khi kết thúc hoạt động vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" × 3 để mở khóa.\n4. Bất kể có trong thời gian hoạt động hay không, sau khi Hoàn thành \"Bữa tiệc bừng cháy\" đều có thể nhận được \"Mật lệnh: Tiệc Thối Rữa\".\n\n<Title:Bồi thường mở lại>\n1. Người giữ bí mật trước đây đã mở khóa \"duy thức tiềm hành: Bữa tiệc bừng cháy\", khi mở khóa lại trong đợt hoạt động mở lại lần này sẽ nhận được bồi thường \"Xương cẳng chân nguyên bản\" × 300.\n2. Người giữ bí mật trước đây đã nhận hình đại diện Giới hạn hoạt động \"Tên của chìa khóa bạc: Vanda\", khi nhận trùng lặp sẽ tự động chuyển đổi thành \"Xương cẳng chân nguyên bản\" × 2000.\n3. Người giữ bí mật trước đây đã nhận nguyên liệu kích hoạt cộng hưởng \"Trái tim hưởng lạc\", mỗi 1 \"Trái tim hưởng lạc\" dư thừa nhận được sẽ tự động chuyển đổi thành \"Vé hoa hồng vàng\" × 5000.\n"
  },
  Activity_67731_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_67732_ActivityName = {
    Text = "Sổ tay thám tử danh tiếng · Bản tái bản"
  },
  Activity_67732_ActivityPlot = {
    Text = "Một cuốn sổ tay bình thường. \nGhi chép lại những kinh nghiệm làm việc nhiều năm của một thám tử nổi tiếng. \nHy vọng cung cấp một chút cảm hứng cho những người trẻ tuổi mong muốn trở thành thám tử."
  },
  Activity_67732_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại vẫn chỉ có thể tham gia \"Câu lạc bộ May mắn\""
  },
  Activity_67732_ActivityTips = {
    Text = "<Title:Hoạt động giới thiệu>\n1,Trong thời gian sự kiện, Người Giữ Gìn có thể thu thập tiền tệ sự kiện\"Chip quyết định\"thông qua chế độ chơi giới hạn thời gian \"Truyện đêm trăng\"và\"Phần thưởng thành tựu\",\"Chip quyết định\"có thể đổi phần thưởng phong phú trong\"Câu lạc bộ May mắn\", bao gồm SR vòng mệnh giới hạn sự kiện\"Roulette Số Phận\",\"Hạt Nhân Sạch Will\",\"Lõi Lưu Minh\",\"Phân mảnh đá hiền\",\"Tinh thể mịn\"v.v.\n2,Trong thời gian sự kiện, hoàn thành nhiệm vụ trong\"Phần thưởng thành tựu\"sẽ nhận được ảnh đại diện giới hạn sự kiện\"Tên của chìa khóa bạc: Lắc\", SR vòng mệnh giới hạn sự kiện\"Roulette Số Phận\", bạc tâm và lượng lớn tiền sự kiện\"Chip quyết định\".\n3,Trong thời gian sự kiện,\"Bản ghi đặc nhiệm: Chúc săn bắn vui vẻ!\"sẽ được mở miễn phí.\n\n<Title:Thời gian sự kiện>\n1,12 tháng 8, 9:00 - 26 tháng 8, 9:00 (GMT+8), tất cả nội dung sự kiện có thể tham gia.\n2,26 tháng 8, 9:00 - 2 tháng 9, 9:00 (GMT+8), chỉ giữ lại\"Câu lạc bộ May mắn\"và\"Phần thưởng thành tựu\", các nội dung khác đã Đã kết thúc không thể tham gia.\n\n<Title:Truyện đêm trăng>\n1,\"Truyện đêm trăng\"bao gồm 9 màn chơi, mỗi ngày tự động mở 1 màn.\n2,Mỗi lần thử thách sẽ tiêu hao \"Menophin\"× 120, thử thách các màn chơi khác nhau ngoài việc nhận được vật phẩm rơi khác nhau còn nhận được tiền sự kiện\"Chip quyết định\".\n3,Màn chơi sự kiện lần này là màn chơi vật phẩm chiến đấu trực tiếp, sau khi Hoàn thành có thể tái hiện! Mỗi lần \"tái hiện\"tiêu hao \"Menophin\"× 120.\n4,Lưu ý: Khi sử dụng tính năng\"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n\n<Title:Tăng thêm Chip>\n1,Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể (không yêu cầu đưa vào đội) có thể khiến phần thưởng nhiệm vụ của màn chơi\"Truyện đêm trăng\"nhận thêm rơi thêm\"Chip quyết định\"(bao gồm tái hiện), tăng thêm cụ thể như sau:\n·Thể thức tỉnh\"Lắc\": khởi linh0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n·SSR vòng mệnh\"Thời khắc may mắn\": Vị trí chồng0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n·SR vòng mệnh\"Roulette Số Phận\": Vị trí chồng0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n2,Tăng thêm Chip của thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính gộp đè lên nhau.\n3,Đặc biệt, phần thưởng lần đầu chinh phục độ khó điên cuồng sẽ không chịu ảnh hưởng bởi\"Tăng thêm Chip\".\n\n<Title:Câu lạc bộ May mắn>\n1,\"Câu lạc bộ May mắn\"chỉ mở trong khoảng thời gian 12 tháng 8, 9:00 - 2 tháng 9, 9:00 (GMT+8).\n2,Sau 9:00, ngày 2 tháng 9 (GMT+8),\"Chip quyết định\"còn Còn lại chưa đổi sẽ được thu hồi theo tỷ lệ mỗi Chip đổi được\"Vé hoa hồng vàng\"× 40, xin Người Giữ Gìn chú ý kiểm tra email.\n\n<Title:Bản ghi đặc nhiệm>\n1,Trong\"Bản ghi đặc nhiệm: Chúc săn bắn vui vẻ!\", Người Giữ Gìn sẽ sử dụng biên đội đặc biệt với cốt truyện cài đặt sẵn\"Lắc\"để tham gia thử thách.\n2,Hoàn thành\"Bản ghi đặc nhiệm: Chúc săn bắn vui vẻ!\"sẽ nhận được Mật lệnh mới\"Mật lệnh: Một tiếng súng\"."
  },
  Activity_67732_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_67733_ActivityName = {
    Text = "Lễ tế thẳm sâu·Phiên bản tái hiện"
  },
  Activity_67733_ActivityPlot = {
    Text = "Phản chiếu trên biển sâu, giấc mơ của vua tan biến, vương quốc của thần đã thối rữa. \nNàng từ những ảo mộng cũ kỹ bước tới, đi vào đống đổ nát của tương lai sụp đổ. \nNàng hỏi hố sâu, hố sâu im lặng không lời. \nNàng dâng lễ tế cho hố sâu, đáp lại nàng, chỉ có chính bản thân nàng."
  },
  Activity_67733_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Tiếng vọng từ vực thẳm\""
  },
  Activity_67733_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1. Trong thời gian sự kiện, người giữ bí mật có thể thông qua Hoạt động gameplay giới hạn \"Sự xuất hiện của Thần Quốc\", \"Lệnh của vua\" và \"Phần thưởng thành tựu\" để thu thập tiền sự kiện, tiền sự kiện có thể dùng để tiến cống trong \"Phản hồi của vực thẳm\" nhằm nhận phần thưởng đạo cụ, bao gồm vòng mệnh SR Giới hạn sự kiện \"Gọi của Biển Sâu\", đá triết học, Hạt Nhân Sạch Will, Lõi Lưu Minh, v.v.\n2. Trong thời gian sự kiện, \"Thế giới Mộng Ảo: Xâm phạm\" sẽ mở miễn phí, hoàn thành thành tựu sự kiện còn nhận được ảnh đại diện Giới hạn sự kiện \"Tên của chìa khóa bạc: Miriam\"!\n\n<Title:Thời gian sự kiện>\n1. 9:00 ngày 28 tháng 7 - 9:00 ngày 18 tháng 8 (GMT+8), có thể tham gia toàn bộ nội dung sự kiện.\n2. 9:00 ngày 18 tháng 8 - 9:00 ngày 25 tháng 8 (GMT+8), chỉ Giữ lại \"Phản hồi của vực thẳm\" và \"Phần thưởng thành tựu\", các nội dung khác Đã kết thúc và không thể tham gia.\n\n<Title:Sự xuất hiện của Thần Quốc>\n1. \"Sự xuất hiện của Thần Quốc\" bao gồm 5 Màn chơi, mỗi 2 ngày tự động mở 1 Màn chơi.\n2. Mỗi lần khiêu chiến tiêu hao \"Menophin\" ×120, khiêu chiến thành công sẽ nhận được tiền sự kiện.\n3. Sau khi Hoàn thành Màn chơi, sẽ mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên và \"Cộng hưởng: Lễ tế biển sâu\" để giúp bạn Hoàn thành màn chơi dễ dàng hơn.\n\n<Title:Bonus Tế Phẩm>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể tăng thêm tỷ lệ rơi của \"nước mắt của người thờ cúng\", \"Máu của người thờ cúng\" và \"tủy của người tế lễ\" trong phần thưởng nhiệm vụ Màn chơi \"Sự xuất hiện của Thần Quốc\" (bao gồm tái hiện), chi tiết bonus như sau:\n· Thể thức tỉnh \"Miriam\": khởi linh 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n· Vòng mệnh SSR \"sức mạnh thành tâm\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n· Vòng mệnh SR \"Gọi của Biển Sâu\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n2. \"Bonus Tế Phẩm\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được cộng dồn khi kết toán.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Bonus Tế Phẩm\".\n\n<Title:Cộng hưởng: Lễ tế biển sâu>\n1. Người giữ bí mật có thể nhận \"Trái Tim Thành Tín\" bằng cách hoàn thành thành tựu sự kiện.\n2. Tiêu hao \"Trái Tim Thành Tín\" để kích hoạt \"Cộng hưởng: Lễ tế biển sâu\", có thể nhận các bonus sau:\n(1) Giúp người giữ bí mật trở nên mạnh hơn trong Hoạt động gameplay \"Sự xuất hiện của Thần Quốc\", khiêu chiến dễ dàng hơn.\n(2) Tăng lượng tiền sự kiện nhận được sau khi hoàn thành khiêu chiến \"Sự xuất hiện của Thần Quốc\".\n(3) Kích hoạt Hoạt động gameplay \"Lệnh của vua\".\n\n<Title:Lệnh của vua>\n· Sau khi kích hoạt cộng hưởng \"Thử thách hy sinh\", mỗi giờ tự động nhận 60 \"nước mắt của người thờ cúng\", lưu trữ tối đa 25 giờ.\n\n<Title:Phản hồi của vực thẳm>\n1. \"Phản hồi của vực thẳm\" có tổng cộng 3 bàn thờ, thời gian mở như sau:\n· \"Altar của Nước Mắt Tinh Khiết\": 9:00 ngày 28 tháng 7 ~ 9:00 ngày 25 tháng 8.\n· \"Bàn thờ máu khỉ\": 9:00 ngày 30 tháng 7 ~ 9:00 ngày 25 tháng 8.\n· \"Bàn thờ Tinh hồn\": 9:00 ngày 1 tháng 8 ~ 9:00 ngày 25 tháng 8.\n2. Mỗi lần dâng Lễ vật sẽ tiêu hao 1000 \"nước mắt của người thờ cúng\"/\"Máu của người thờ cúng\"/\"tủy của người tế lễ\", nhận ngẫu nhiên 5 phần thưởng vật phẩm trong bàn thờ.\n3. Phần thưởng vật phẩm của mỗi bàn thờ chia thành 2 loại: \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\". Khi cài lại có thể làm số lượng còn lại của phần thưởng vật phẩm chỉ định trở về giới hạn tối đa, quy tắc cụ thể như sau:\n(1) 3 lần cài lại đầu tiên: Khi \"Đặc biệt vật phẩm\" không còn số lượng, người giữ bí mật có thể chọn cài lại, sau khi cài lại sẽ đặt lại số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về giới hạn tối đa; cũng có thể chọn tiếp tục dâng Lễ vật, khi \"Vật phẩm bình thường\" cũng không còn số lượng, bắt buộc phải cài lại mới có thể tiếp tục dâng Lễ vật.\n(2) Từ lần cài lại thứ 4 trở đi: Chỉ có thể cài lại khi \"Vật phẩm bình thường\" không còn số lượng, cài lại sẽ đặt lại số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn tối đa, \"Đặc biệt vật phẩm\" sẽ không cài lại nữa.\n\n<Title:Thế giới Mộng Ảo>\n1. Trong thời gian sự kiện, \"Thế giới Mộng Ảo: Xâm phạm\" sẽ mở miễn phí.\n2. Sau khi sự kiện kết thúc, tiến độ điều tra của \"Thế giới Mộng Ảo: Xâm phạm\" sẽ được Giữ lại. Nếu trong thời gian sự kiện chưa mở khóa \"Thế giới Mộng Ảo: Xâm phạm\", sau khi sự kiện kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" ×7 để mở khóa.\n3. Bất kể có trong thời gian sự kiện hay không, sau khi Hoàn thành \"Thế giới Mộng Ảo: Xâm phạm\" đều có thể nhận \"Mật lệnh: Lễ hội Biển\".\n\n<Title:Đền bù mở lại>\n1. Người giữ bí mật trước đây đã mở khóa \"Thế giới Mộng Ảo: Xâm phạm\", khi mở khóa lại trong thời gian sự kiện mở lại lần này sẽ nhận được đền bù \"nước mắt của người thờ cúng\" ×700.\n2. Người giữ bí mật trước đây đã nhận ảnh đại diện Giới hạn sự kiện \"Tên của chìa khóa bạc: Miriam\", khi nhận trùng lặp sẽ tự động chuyển đổi thành \"Lời mời của Người Vô Hình\" ×1.\n3. Người giữ bí mật trước đây đã nhận nguyên liệu kích hoạt cộng hưởng \"Trái Tim Thành Tín\", mỗi 1 \"Trái Tim Thành Tín\" dư thừa nhận được sẽ tự động chuyển đổi thành \"Vé hoa hồng vàng\" ×5000.\n"
  },
  Activity_67733_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_67734_ActivityName = {
    Text = "Giao Hưởng Vô Hình·Tái Bản"
  },
  Activity_67734_ActivityPlot = {
    Text = "Giao hưởng là nghệ thuật kết nối, những đường đi của các nhạc cụ đan xen thành một bản đồ chằng chịt. \nTrong lưới dệt của anh, mỗi nốt nhạc đều sẽ đảm nhận vai trò của mình. \nHãy lắng nghe, một bản giao hưởng tuyệt vời sắp được trình diễn."
  },
  Activity_67734_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"An Miên Cung\""
  },
  Activity_67734_ActivityTips = {
    Text = "<Title:Tóm tắt hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thông qua các chế độ giới hạn thời gian \"Tiếng gầm rền\" và \"Phần thưởng thành tựu\"để thu thập tiền tệ hoạt động \"Canto hào hùng\",\"Canto hào hùng\" có thể được đổi lấy phần thưởng hấp dẫn tại \"Cung điện An Miên\", bao gồm vòng mệnh SR giới hạn hoạt động \"Buổi biểu diễn không bao giờ ngừng\", \"Hạt Nhân Sạch Will\",\"Lõi Lưu Minh\",\"Phân mảnh đá hiền\",\"Tinh thể mịn\" v. v.\n2, Trong thời gian hoạt động, hoàn thành nhiệm vụ của \"Phần thưởng thành tựu\" có thể nhận được hình đại diện giới hạn hoạt động \"Tên của chìa khóa bạc: Hamlin\", vòng mệnh SR giới hạn hoạt động \"Buổi biểu diễn không bao giờ ngừng\", bạc tâm và số lượng lớn tiền tệ hoạt động \"Canto hào hùng\".\n\n<Title:Thời gian hoạt động>\n1, Từ 9 giờ ngày 9 tháng 9 đến 9 giờ ngày 23 tháng 9(GMT+8), tất cả nội dung hoạt động đều có thể tham gia.\n2, Từ 9 giờ ngày 23 tháng 9 đến 9 giờ ngày 30 tháng 9(GMT+8), chỉ giữ lại \"Cung điện An Miên\" và \"Phần thưởng thành tựu\", các nội dung khác đều đã kết thúc và không thể tham gia.\n\n<Title:Tiếng gầm rền>\n1,\"Tiếng gầm rền\" bao gồm 9 màn chơi, mỗi ngày tự động mở 1 màn.\n2, Mỗi lần thử thách sẽ tiêu tốn \"Menophin\" × 120, thử thách các màn chơi khác nhau ngoài việc nhận được các nguyên liệu rơi khác nhau, còn sẽ nhận được tiền tệ hoạt động \"Canto hào hùng\".\n3, Màn chơi hoạt động lần này là màn chơi nguyên liệu chiến đấu trực tiếp, sau khi hoàn thành có thể tái hiện! Mỗi lần \"tái hiện\" tiêu tốn \"Menophin\" × 120.\n4, Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n\n<Title:Thêm vào bản nhạc>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu ra trận) có thể khiến tiền thưởng nhiệm vụ trong màn chơi \"Tiếng gầm rền\" nhận được tiền tệ \"Canto hào hùng\" thêm phần rơi(bao gồm tái hiện), cụ thể như sau:\n·Thể thức tỉnh \"Hamlin\": Khởi linh 0/1/2/3 trở lên, thêm 20%/30%/40%/50%\n·Vòng mệnh SSR \"Khúc cầu hồn vĩnh cửu\": Vị trí chồng 0/1/2/3 trở lên, thêm 20%/30%/40%/50%\n·Vòng mệnh SR \"Buổi biểu diễn không bao giờ ngừng\": Vị trí chồng 0/1/2/3 trở lên, thêm 20%/30%/40%/50%\n2, Các \"thêm vào bản nhạc\" của thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thử thách lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"thêm vào bản nhạc\".\n\n<Title:Cung điện An Miên>\n1,\"Cung điện An Miên\" chỉ mở cửa từ 9 giờ ngày 9 tháng 9 đến 9 giờ ngày 30 tháng 9(GMT+8).\n2, Sau 9 giờ ngày 30 tháng 9(GMT+8), số lượng \"Canto hào hùng\" chưa đổi còn lại sẽ được thu hồi theo tỷ lệ mỗi phần đổi \"Vé hoa hồng vàng\" × 40, xin Người Giữ Gìn chú ý kiểm tra email."
  },
  Activity_67734_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_67735_ActivityName = {
    Text = "Dục hải lật sóng·tái hiện"
  },
  Activity_67735_ActivityPlot = {
    Text = "Giấc mơ là sự tiết lộ của những dục vọng tiềm thức, người dạo chơi trong giấc mơ cuối cùng sẽ sa vào lưới của dục vọng, trở thành sứ đồ của tìnhdục, trừ khi……"
  },
  Activity_67735_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện tại chỉ có thể tham gia \"dục nghiệp sinh sôi\""
  },
  Activity_67735_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1, Trong thời gian sự kiện, người giữ bí mật có thể thông qua lối chơi giới hạn thời gian \"ham muốn hỗn loạn\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ sự kiện \"hạt giống phong thuần\", \"hạt giống phong thuần\" có thể dùng đổi thưởng trong \"Dục niệm sinh sôi\", bao gồm vòng mệnh SR Giới hạn sự kiện \"Nụ hôn chia ly nóng bỏng\", Lõi Lưu Minh, Hạt Nhân Sạch Will, Phân mảnh đá hiền, Tinh thể mịn, v.v.\n2, Trong thời gian sự kiện, điều kiện tham gia \"Sự cuồng nhiệt sinh sản\" được nới lỏng thành Hoàn thành \"điều tra hành động\" 1-2·Thường, và không cần đáp ứng yêu cầu tỷ lệ đồng điều của Thể thức tỉnh là có thể mở khóa \"Sự kiện Sự cuồng nhiệt sinh sản\", ngoài ra, số lượng \"điểm khởi đầu thực tế\" tiêu hao cũng đổi thành chỉ cần 1 cái!\n3, Sự xuất hiện của một nguồn sức mạnh bí ẩn dường như giúp bạn thiết lập mối quan hệ sâu sắc hơn với Thể thức tỉnh, trong thời gian sự kiện tỷ lệ đồng điều nhận được qua mọi phương thức sẽ tăng gấp đôi!\n\n<Title:ham muốn hỗn loạn>\n1, \"ham muốn hỗn loạn\" bao gồm 10 Màn chơi nguyên liệu chiến đấu trực tiếp không cần thám hiểm, mỗi ngày mở 1 Màn chơi.\n2, Trong các Màn chơi nguyên liệu này, bạn sẽ trực tiếp thức tỉnh tất cả Thể thức tỉnh, và nhận được Di vật được thiết lập sẵn, ngoài ra sau 6 hiệp sẽ nhận được 1 lần trợ giúp của Thái Di Sơ.\n3, Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được nguyên liệu bồi dưỡng và tiền tệ sự kiện.\n4, Sau khi Màn chơi Hoàn thành, mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n5, Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn Hoàn thành dễ dàng hơn.\n\n<Title:Tăng cường khát vọng>\n1, người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể giúp \"hạt giống phong thuần\" trong phần thưởng nhiệm vụ Màn chơi \"ham muốn hỗn loạn\" nhận thêm tăng thưởng rơi (bao gồm cả tái hiện), mức tăng cụ thể như sau:\n·Thể thức tỉnh \"Thái Di Sơ\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·vòng mệnh SSR \"Từ bi dưỡng dục\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n·vòng mệnh SR \"Nụ hôn chia ly nóng bỏng\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n2, \"Tăng cường khát vọng\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau được kết toán theo phương thức cộng dồn.\n3, Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu độ khó điên cuồng sẽ không chịu ảnh hưởng của mức tăng nói trên.\n\n<Title: Dục niệm sinh sôi>\n1, Mỗi lần \"Trao đổi hạt giống\" sẽ tiêu hao 750 \"hạt giống phong thuần\", nhận ngẫu nhiên năm phần thưởng vật phẩm trong \"Dục niệm sinh sôi\".\n2, Phần thưởng vật phẩm của \"Dục niệm sinh sôi\" chia làm 2 loại là \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\", khi đặt lại có thể khiến số lượng còn lại của phần thưởng vật phẩm đặc biệt được đặt lại về giới hạn tối đa, quy tắc cụ thể là:\n(1) 4 lần đặt lại đầu: Khi \"Đặc biệt vật phẩm\" không còn số lượng, người giữ bí mật có thể chọn đặt lại, sau khi đặt lại sẽ đặt lại số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về giới hạn tối đa; cũng có thể chọn tiếp tục trao đổi, khi \"Vật phẩm bình thường\" cũng không còn số lượng thì phải đặt lại mới có thể tiếp tục trao đổi.\n(2) Từ lần đặt lại thứ 5 trở đi: Chỉ có thể đặt lại khi \"Vật phẩm bình thường\" không còn số lượng, đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn tối đa, \"Đặc biệt vật phẩm\" sẽ không được đặt lại nữa.\n\n<Title:Thời gian sự kiện>\n1, 9:00 ngày 15 tháng 12 - 9:00 ngày 29 tháng 12 (GMT+8), có thể tham gia tất cả nội dung trong phần giới thiệu sự kiện.\n2, 9:00 ngày 29 tháng 12 - 9:00 ngày 5 tháng 1 (GMT+8), chỉ Giữ lại \"Dục niệm sinh sôi\" và \"Phần thưởng thành tựu\", các nội dung khác đều Đã kết thúc không thể tham gia.\n3, Sau 9:00 ngày 5 tháng 1 (GMT+8), \"hạt giống phong thuần\" còn lại chưa đổi sẽ được thu hồi theo tỷ lệ mỗi cái đổi thành \"Vé hoa hồng vàng\" × 40, xin người giữ bí mật chú ý kiểm tra thư."
  },
  Activity_67735_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_67736_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_67737_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_67738_ActivityName = {
    Text = "Sự kiện ‘tỷ lệ đồng điều’ gấp đôi"
  },
  Activity_67739_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_67741_ActivityName = {
    Text = "Câu chuyện phép thuật·Tái bản"
  },
  Activity_67741_ActivityPlot = {
    Text = "Nhiệm vụ mà đóa giao cho, chưa bao giờ đơn giản. \nDù cô ấy đã nhắc nhở mọi người \"hãy vui vẻ\" nhiều lần, nhưng lần đầu tiên dẫn một nhóm thân thể được đánh thức ra ngoài, Người Giữ Gìn làm sao có thể không lo lắng? \nNhưng, hãy nhớ \"chơi vui vẻ\" nhé."
  },
  Activity_67741_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia vào \"cửa hàng kịch bản ma thuật\""
  },
  Activity_67741_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1, Hoạt động gameplay tái hiện \"Phép thuật của câu chuyện\" mở giới hạn thời gian, Người Giữ Gìn có thể thông qua \"cửa hàng kịch bản ma thuật\" và \"Phần thưởng thành tựu\" một lần nữa nhận được vòng mệnh giới hạn hoạt động \"Ma thuật 35mm\" và ảnh đại diện giới hạn hoạt động \"Tên của chìa khóa bạc:Lily\"！\n2, Trong thời gian hoạt động, \"Bản ghi đặc nhiệm:Phép thuật của câu chuyện\" sẽ mở khóa miễn phí trong giới hạn thời gian.\n\n<Title:Bí ẩn kịch bản>\n1,\"Bí ẩn kịch bản\" bao gồm 9 Màn chơi thu thập tài liệu, mỗi ngày tự động mở một màn.\n2, Mỗi lần thách đấu sẽ tiêu hao \"Menophin\" ×120, thách đấu thành công sẽ nhận được tiền tệ hoạt động.\n3, Sau khi hoàn thành Màn chơi, mở khóa chức năng \"tái hiện\" của màn đó. Hãy chú ý: sử dụng chức năng \"tái hiện\" sẽ không nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng hỗ trợ từ hội thiện nguyện và \"cảm ứng:mật mã đạo diễn\"để giúp bạn dễ dàng hoàn thành thử thách hơn.\n\n<Title:Cảm hứng cộng thêm>\n1, Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh đặc định(không yêu cầu ra trận) có thể khiến phần thưởng nhiệm vụ trong màn chơi \"Bí ẩn kịch bản\" có thêm phần rơi phụ \"Cảm hứng phiêu bạt\"(bao gồm cả tái hiện), cụ thể cộng thêm như sau:\n·Thể thức tỉnh \"Lily\":khởi linh 0/1/2/3 trở lên, cộng thêm 20%/30%/40%/50%\n·Vòng mệnh SSR \"Vượt qua nỗi đau\":Vị trí chồng 0/1/2/3 trở lên, cộng thêm 20%/30%/40%/50%\n·Vòng mệnh SR \"Ma thuật 35mm\":Vị trí chồng 0/1/2/3 trở lên, cộng thêm 20%/30%/40%/50%\n2,\"Cảm hứng cộng thêm\" từ các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính bằng cách cộng dồn.\n3,Đặc biệt, phần thưởng hoàn thành lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi các cộng thêm nêu trên.\n\n<Title:Cảm ứng:Mật mã đạo diễn>\n1, Người giữ bí mật có thể thông qua hoàn thành thành tựu hoạt động để nhận được \"Trái tim của sự diễn xuất\".\n2, Tiêu hao \"Trái tim của sự diễn xuất\", kích hoạt \"cảm ứng:Mật mã đạo diễn\", giúp Người Giữ Gìn trở nên mạnh mẽ hơn trong hoạt động gameplay \"Bí ẩn kịch bản\" và \"Bản ghi đặc nhiệm:Phép thuật của câu chuyện\".\n\n<Title:Bồi thường tái hiện>\n1, Trước đây đã mở khóa \"Bản ghi đặc nhiệm:Phép thuật của câu chuyện\", trong thời gian hoạt động tái hiện lần này nếu mở khóa lại sẽ nhận được bồi thường \"Cảm hứng phiêu bạt\" ×700.\nTrước đây đã nhận được ảnh đại diện giới hạn hoạt động \"Tên của chìa khóa bạc:Lily\", nếu nhận lặp lại sẽ tự động chuyển đổi thành \"Cảm hứng phiêu bạt\" ×2000.\nTrước đây đã nhận được nguyên liệu kích hoạt cảm ứng \"Trái tim của sự diễn xuất\", mỗi lần nhận thêm một \"Trái tim của sự diễn xuất\" dư sẽ tự động chuyển đổi thành \"Vé hoa hồng vàng\" ×5000.\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 13 tháng 1 đến 9:00 ngày 27 tháng 1(GMT+8), tất cả nội dung trong phần giới thiệu hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 27 tháng 1 đến 9:00 ngày 3 tháng 2(GMT+8), chỉ giữ lại \"cửa hàng kịch bản ma thuật\" và \"Phần thưởng thành tựu\", các nội dung khác đều Đã kết thúc không thể tham gia.\n3, Sau 9:00 ngày 3 tháng 2(GMT+8), \"Cảm hứng phiêu bạt\" dư chưa đổi sẽ được thu hồi theo tỉ lệ 1 đổi \"Vé hoa hồng vàng\" ×40, kính mời Người Giữ Gìn kiểm tra hộp thư."
  },
  Activity_67741_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_67742_ActivityName = {
    Text = "Quyển sách Hoa Hồng·Phục Chế"
  },
  Activity_67742_ActivityPlot = {
    Text = "Kim cương lấp lánh, ánh ngọc trai rực rỡ…\nVô số điểm trang xa hoa đã mang lại cho cô những ảo mộng như một nữ hoàng.\nGiờ đây, cô quyết tâm giữ mãi những ảo mộng này."
  },
  Activity_67742_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Lễ kỷ niệm Vàng Đỏ\""
  },
  Activity_67742_ActivityTips = {
    Text = "<Title:Hoạt động giới thiệu>\n1, Trong thời gian diễn ra sự kiện, Người Giữ Gìn có thể thông qua lối chơi giới hạn thời gian \"Ký ức Hoa Hồng\" và\"Phần thưởng thành tựu\" thu thập tiền tệ sự kiện \"Quạt Lông Chim Thông Linh\",\"Quạt Lông Chim Thông Linh\" có thể đổi lấy phần thưởng phong phú trong \"Lễ hội Vàng Đỏ\", bao gồm SR giới hạn sự kiện vòng mệnh \"Triệu ánh nhìn yêu thương\",\"Hạt Nhân Sạch Will\",\"Lõi Lưu Minh\",\"Phân mảnh đá hiền\",\"Tinh thể mịn\" v. v.\n2, Trong thời gian diễn ra sự kiện, hoàn thành nhiệm vụ của \"Phần thưởng thành tựu\" sẽ nhận được khung hình đại diện sự kiện giới hạn \"Tên của chìa khóa bạc:Sorrel\", vòng mệnh SR giới hạn sự kiện \"Triệu ánh nhìn yêu thương\", bạc tâm và lượng lớn tiền tệ sự kiện \"Quạt Lông Chim Thông Linh\".\n3, Trong thời gian diễn ra sự kiện,\"Bản ghi đặc nhiệm:Lời ca ngợi hoa hồng\" sẽ được mở miễn phí.\n\n<Title: Ký ức Hoa Hồng>\n1,\"Ký ức Hoa Hồng\" bao gồm 9 màn chơi, mỗi ngày tự động mở một màn.\n2, Mỗi lần thử thách sẽ tiêu hao \"Menophin\" × 120, thử thách các màn chơi khác nhau ngoài việc nhận được các nguyên liệu rơi khác nhau, còn nhận được tiền tệ sự kiện \"Quạt Lông Chim Thông Linh\".\n3, Sau khi hoàn thành màn chơi, sẽ mở khóa chức năng \"tái hiện\" của màn đó. Lưu ý rằng: khi sử dụng chức năng \"tái hiện\", sẽ không nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng hỗ trợ từ hội cựu học sinh để giúp bạn dễ dàng hơn trong việc hoàn thành màn chơi.\n\n<Title: Hỗ trợ Quạt Lông>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu xuất trận) có thể làm cho phần thưởng nhiệm vụ trong các màn chơi \"Ký ức Hoa Hồng\" nhận được thêm phần rơi thêm tiền tệ\"Quạt Lông Chim Thông Linh\"(bao gồm cả tái hiện), mức bổ sung cụ thể như sau:\n·Thể thức tỉnh \"Sorrel\":khởi linh 0/1/2/3 và trên, bổ sung 20%/30%/40%/50%\n·Vòng mệnh SSR \"Nhân danh đóa hồng\":Vị trí chồng 0/1/2/3 và trên, bổ sung 20%/30%/40%/50%\n·Vòng mệnh SR \"Triệu ánh nhìn yêu thương\":Vị trí chồng 0/1/2/3 và trên, bổ sung 20%/30%/40%/50%\n2, Các mức bổ sung \"Hỗ trợ Quạt Lông\" của thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính bằng cách cộng dồn.\n3, Lưu ý đặc biệt, phần thưởng thử thách hoàn thành đầu tiên ở độ khó điên cuồng sẽ không bị ảnh hưởng bởi mức bổ sung trên.\n\n<Title:Đền bù phục hồi>\n1, Trong thời gian diễn ra sự kiện, Người Giữ Gìn trước đây đã mở khóa \"Bản ghi đặc nhiệm:Lời ca ngợi hoa hồng\", nếu mở khóa lại sẽ nhận được đền bù\"Quạt Lông Chim Thông Linh\" × 700.\nNgười giữ bí mật trước đây đã nhận được khung hình đại diện giới hạn sự kiện \"Tên của chìa khóa bạc:Sorrel\", nếu nhận được lại sẽ tự động chuyển đổi thành \"Quạt Lông Chim Thông Linh\" × 2000.\n\n<Title:Thời gian sự kiện>\n1, Từ 27 tháng 1 lúc 9:00 - 10 tháng 2 lúc 9:00(GMT+8), có thể tham gia tất cả nội dung sự kiện.\n2, Từ 10 tháng 2 lúc 9:00 - 17 tháng 2 lúc 9:00(GMT+8), chỉ giữ lại \"Lễ hội Vàng Đỏ\" và\"Phần thưởng thành tựu\", các nội dung khác đều đã kết thúc và không thể tham gia.\n3, Sau ngày 17 tháng 2 lúc 9:00(GMT+8), số lượng \"Quạt Lông Chim Thông Linh\" chưa đổi sẽ được thu hồi với tỷ lệ mỗi cái đổi thành \"Vé hoa hồng vàng\" × 40, vui lòng chú ý kiểm tra thư trong trò chơi để nhận."
  },
  Activity_67742_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_67743_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_67744_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_67744_ActivityPlot = {
    Text = "Các quý bà, quý ông.\nĐêm hiền hòa đã mở màn, hãy chuẩn bị rượu ngon bên cạnh.\nĐây là một câu chuyện dài, xin hãy lắng nghe chúng tôi kể từ từ…"
  },
  Activity_67745_ActivityName = {
    Text = "Khi tuyết sơn tan chảy · Phiên bản tái hiện"
  },
  Activity_67745_ActivityPlot = {
    Text = "Elworth luôn phủ đầy băng tuyết, giống như lòng căm hận của cô ấy. \nKhi tương lai và quá khứ chạm tay vào nhau, chiến binh sẽ giương cao thanh kiếm, lao tới trả thù số phận. \nKhi cô ấy đối mặt với những con sóng đen, bạn chính là biểu tượng dẫn lối của cô ấy."
  },
  Activity_67745_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Hàm Núi Khổng Lồ\""
  },
  Activity_67745_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập ba loại \"Bông hoa\" thông qua gameplay giới hạn thời gian \"Sự tham vọng của thú vật\" và \"Phần thưởng thành tựu\", \"Bông hoa\" có thể dùng để đổi tại \"Miệng Núi Khổng Lồ\"để nhận phần thưởng đạo cụ, bao gồm vòng mệnh SR giới hạn hoạt động \"Cho đến khi tuyết tan\", \"Hạt Nhân Sạch Will\", \"Lõi Lưu Minh\", \"Phân mảnh đá hiền\", \"Tinh thể mịn\", v. v.\n2, Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Người trở về của Elworth\" sẽ được mở miễn phí.\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 13 tháng 7 đến 9:00 ngày 10 tháng 8(GMT+8), tất cả nội dung hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 10 tháng 8 đến 9:00 ngày 17 tháng 8(GMT+8), chỉ giữ lại \"Miệng Núi Khổng Lồ\" và \"Phần thưởng thành tựu\", các nội dung khác đã kết thúc và không thể tham gia.\n\n<Title: Sự tham vọng của thú vật>\n1,\"Sự tham vọng của thú vật\" bao gồm 5 màn chơi, cứ mỗi 2 ngày sẽ tự động mở 1 màn.\n2, Mỗi lần thử thách sẽ tiêu thụ \"Menophin\" × 120, thử thách thành công sẽ nhận được tiền tệ hoạt động \"Bông hoa đóng băng\", \"Búp hoa sương bạc\" và \"Bông hướng dương non\".\n3, Sau khi hoàn thành màn chơi, mở khóa chức năng \"Tái hiện\" của màn đó. Xin lưu ý: Khi sử dụng chức năng \"Tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên và \"cảm ứng: Nuốt chửng sơn mạch\"để giúp bạn hoàn thành dễ dàng hơn.\n5, Xin lưu ý: Thử thách độ khó điên cuồng không tiêu thụ Menophin, không thể tái hiện, và sau lần đầu hoàn thành, thử thách lặp lại sẽ không nhận được thêm phần thưởng tiền tệ hoạt động.\n\n<Title: Tăng thêm Bông hoa>\n1, Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu đưa vào trận) có thể giúp \"Bông hoa đóng băng\", \"Búp hoa sương bạc\" và \"Bông hướng dương non\" trong phần thưởng nhiệm vụ màn chơi \"Sự tham vọng của thú vật\" nhận được tăng thêm tỷ lệ rơi đồ(bao gồm tái hiện), chi tiết tăng thêm như sau:\n·Thể thức tỉnh \"Máu Liên · Shiro\": khởi linh 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n·Vòng mệnh SSR \"Chìm trong màu đỏ thẫm\": Vị trí chồng 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n·Vòng mệnh SR \"Cho đến khi tuyết tan\": Vị trí chồng 0/1/2/3 trở lên, tăng thêm 20%/30%/40%/50%\n2,\"Tăng thêm Bông hoa\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thử thách lần đầu hoàn thành độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"Tăng thêm Bông hoa\".\n\n<Title:cảm ứng: Nuốt chửng sơn mạch>\n1, Người giữ bí mật có thể nhận được \"Trái Tim Tiêu Thụ\" bằng cách hoàn thành thành tựu hoạt động. \n2, Tiêu thụ \"Trái Tim Tiêu Thụ\", kích hoạt \"cảm ứng: Nuốt chửng sơn mạch\", có thể giúp Người Giữ Gìn trở nên mạnh hơn trong gameplay hoạt động \"Sự tham vọng của thú vật\", thử thách dễ dàng hơn.\n\n<Title: Miệng Núi Khổng Lồ>\n1,\"Miệng Núi Khổng Lồ\" có tổng cộng ba cửa hàng đổi thưởng, thời gian mở như sau:\n·\"Tham vọng nuốt chửng\": Mở lúc 9 giờ ngày 13 tháng 7.\n·\"Ý chí báo thù\": Mở lúc 9 giờ ngày 15 tháng 7.\n·\"Hy vọng tái sinh\": Mở lúc 9 giờ ngày 17 tháng 7.\n2, Mỗi lần đổi sẽ tiêu thụ \"Bông hoa đóng băng\"/\"Búp hoa sương bạc\"/\"Bông hướng dương non\" × 750, ngẫu nhiên nhận được năm phần thưởng vật phẩm trong cửa hàng đổi thưởng.\n3, Phần thưởng vật phẩm của mỗi cửa hàng đổi thưởng được chia thành hai loại \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\", khi làm mới có thể đặt lại số lượng còn lại của phần thưởng đặc biệt về giới hạn tối đa, quy tắc cụ thể như sau:\n(1) 2 lần làm mới đầu tiên: Khi \"Đặc biệt vật phẩm\" không còn số lượng, Người Giữ Gìn có thể chọn làm mới, sau khi làm mới sẽ đặt lại số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về giới hạn tối đa; cũng có thể chọn tiếp tục đổi, khi \"Vật phẩm bình thường\" cũng không còn số lượng, phải làm mới mới có thể tiếp tục đổi.\n(2) Bắt đầu từ lần làm mới thứ 3: Chỉ có thể làm mới khi \"Vật phẩm bình thường\" không còn số lượng, làm mới sẽ đặt lại số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn tối đa, \"Đặc biệt vật phẩm\" sẽ không được làm mới nữa.\n4, Sau 9:00 ngày 17 tháng 8(GMT+8), các \"Bông hoa\" còn lại chưa đổi sẽ được thu hồi theo tỷ lệ mỗi cái đổi \"Vé hoa hồng vàng\" × 40, xin Người Giữ Gìn chú ý kiểm tra hộp thư.\n\n<Title: Bản ghi đặc nhiệm>\n1, Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Người trở về của Elworth\" sẽ được mở miễn phí. Sau khi hoàn thành \"Bản ghi đặc nhiệm: Người trở về của Elworth\" có thể nhận được \"bạc tâm\", vòng mệnh SR giới hạn hoạt động \"Cho đến khi tuyết tan\" và các phần thưởng khác trong Phần thưởng thành tựu, Phần thưởng thành tựu chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận.\n2, Sau khi hoạt động kết thúc, tiến độ điều tra của \"Bản ghi đặc nhiệm: Người trở về của Elworth\" sẽ được giữ lại, nếu chưa mở khóa \"Bản ghi đặc nhiệm: Người trở về của Elworth\" trong thời gian hoạt động, sau khi hoạt động kết thúc vẫn có thể tiêu thụ \"điểm khởi đầu thực tế\" × 7 để mở khóa.\n3, Dù có hay không trong thời gian hoạt động, sau khi hoàn thành \"Bản ghi đặc nhiệm: Người trở về của Elworth\"đều có thể nhận được \"Mật lệnh: Sự giác ngộ của những ngọn núi\"."
  },
  Activity_67745_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_67746_ActivityName = {
    Text = "Cánh cửa Vạn Tượng · Phiên bản tái hiện"
  },
  Activity_67746_ActivityPlot = {
    Text = "Không ai biết được những năm tháng cô ấy im lặng trước cánh cửa. \nCô ấy vốn không có ý định tham gia vào bất kỳ thế giới cụ thể nào, không nên để bất kỳ dòng thời gian liên tục nào chi phối tinh thần, không cho phép bất kỳ thứ gì xao động sự ổn định của cánh cửa tận cùng. \nCho đến khoảnh khắc ánh mắt cô ấy gặp ánh mắt của bạn."
  },
  Activity_67746_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"tiếng vang\""
  },
  Activity_67746_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ sự kiện \"Poin Akhir\" thông qua các chế độ chơi giới hạn thời gian \"Kiểm tra cuối cùng\" và\"Phần thưởng thành tựu\".\"Poin Akhir\" có thể được đổi lấy phần thưởng hấp dẫn trong \"Tiếng vọng\", bao gồm bánh xe số phận SR giới hạn sự kiện \"Cánh cửa Sự thật\",\"Hạt Nhân Sạch Will\",\"Lõi Lưu Minh\",\"Phân mảnh đá hiền\",\"Tinh thể mịn\" v. v.\n2, Trong thời gian sự kiện, hoàn thành nhiệm vụ\"Phần thưởng thành tựu\" có thể nhận được hình đại diện giới hạn sự kiện \"Tên của chìa khóa bạc: Tà Vy\", bánh xe số phận SR giới hạn sự kiện \"Cánh cửa Sự thật\", bạc tâm và số lượng lớn tiền tệ sự kiện \"Poin Akhir\".\n\n<Title:Thời gian sự kiện>\n1, Từ 9:00 ngày 3 tháng 11 đến 9:00 ngày 17 tháng 11(GMT+8), tất cả nội dung sự kiện đều có thể tham gia.\n2, Từ 9:00 ngày 17 tháng 11 đến 9:00 ngày 24 tháng 11(GMT+8), chỉ giữ lại \"Tiếng vọng\" và\"Phần thưởng thành tựu\", các nội dung khác đã kết thúc không thể tham gia.\n\n<Title: Kiểm tra cuối cùng>\n1,\"Kiểm tra cuối cùng\" bao gồm 9 màn chơi, mỗi ngày tự động mở 1 màn.\n2, Mỗi lần thử thách sẽ tiêu tốn \"Menophin\" × 120, thử thách các màn chơi khác nhau sẽ nhận được các vật liệu rơi khác nhau, ngoài ra còn nhận được tiền tệ sự kiện \"Poin Akhir\".\n3, Các màn chơi sự kiện lần này là màn chơi vật liệu chiến đấu trực tiếp, sau khi hoàn thành có thể tái hiện! Mỗi lần \"tái hiện\" tiêu tốn \"Menophin\" × 120.\n4, Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", sẽ không nhận được tỷ lệ đồng điều.\n\n<Title:Thêm vào Poin Akhir>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc bánh xe số phận cụ thể(không yêu cầu có mặt) có thể khiến \"Poin Akhir\" trong phần thưởng nhiệm vụ màn chơi \"Kiểm tra cuối cùng\" nhận được thêm vật phẩm rơi(bao gồm tái hiện), cụ thể như sau:\n·Thể thức tỉnh \"Tà Vy\": Khởi linh 0/1/2/3 trở lên, thêm 20%/30%/40%/50%\n·Bánh xe số phận SSR \"Vòng quay vô định\": Vị trí chồng 0/1/2/3 trở lên, thêm 20%/30%/40%/50%\n·Bánh xe số phận SR \"Cánh cửa Sự thật\": Vị trí chồng 0/1/2/3 trở lên, thêm 20%/30%/40%/50%\n2, Các \"thêm vào Poin Akhir\" của các thể thức tỉnh hoặc bánh xe số phận khác nhau sẽ được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thử thách đầu tiên độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"thêm vào Poin Akhir\".\n\n<Title:Tiếng vọng>\n1,\"Tiếng vọng\" chỉ mở cửa trong khoảng thời gian từ 9:00 ngày 3 tháng 11 đến 9:00 ngày 24 tháng 11(GMT+8).\n2, Sau 9:00 ngày 24 tháng 11(GMT+8), số\"Poin Akhir\" chưa được đổi sẽ được thu hồi theo tỷ lệ mỗi \"Vé hoa hồng vàng\" × 40, xin Người Giữ Gìn chú ý kiểm tra email."
  },
  Activity_67746_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_67746_UnlockConditionExplanation = {
    Text = "Hoàn thành \"điều tra hành động\" 2-9·bình thường sau đó mở khóa"
  },
  Activity_67748_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_67749_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_68349_ActivityName = {
    Text = "Vượt qua các vì sao·Mua trước thời gian giới hạn"
  },
  Activity_68349_ActivityTips = {
    Text = "<Title: Vượt Qua Tinh Thần·Mua Trước Giới Hạn>\n·Sự kiện mua trước giới hạn lần này bao gồm 8 gói quà, trong đó gói quà đầu tiên có thể nhận miễn phí trực tiếp, gói quà thứ 2-8 cần mua \"Vượt Qua Tinh Thần·Mua Trước Giới Hạn\" mới có thể nhận.\n·Sau khi mua \"Vượt Qua Tinh Thần·Mua Trước Giới Hạn\" có thể nhận ngay phần thưởng gói quà thứ 2; các gói quà tiếp theo cần đợi một khoảng thời gian nhất định mới có thể nhận.\n·\"Vượt Qua Tinh Thần·Mua Trước Giới Hạn\" có giới hạn thời gian mua, quá hạn sẽ không thể mua được nữa. Xin Người Giữ Bí Mật cân nhắc mua."
  },
  Activity_68374_ActivityName = {
    Text = "Hộp Quà Lễ Hội Đông Độ"
  },
  Activity_68374_ActivityPlot = {
    Text = "Hộp quà do Mythage cung cấp tại lễ hội mừng Đông Độ. Sương gió cũng không thể phá hủy ý chí chống lại Dung Thực của Mythage. Trong ánh lửa hoan hỉ, những linh hồn nương tựa lẫn nhau sẽ che chở cho tất cả những người đến sau không khuất phục trước số mệnh."
  },
  Activity_68375_ActivityName = {
    Text = "Hộp Quà Đặc Biệt Kỷ Niệm"
  },
  Activity_68375_ActivityPlot = {
    Text = "Dưới sự tái tạo của công nghệ Ngân Tâm, ánh mắt của Ngài đã biến đổi hình dạng để đồng hành bên bạn. Từng khoảnh khắc trong suốt một năm qua, Ngài luôn ở bên bạn."
  },
  Activity_68405_ActivityName = {
    Text = "Phục hồi Thần Vương"
  },
  Activity_68405_ActivityPlot = {
    Text = "Trong lời cầu nguyện khao khát vô tận, Ngài ngắn ngủi hồi tỉnh từ giấc ngủ dài dằng dặc, dành cho thế giới nhàm chán này một ánh nhìn chân thực. \nTrong sức sống vĩnh hằng, ánh nhìn ấy thật quá đỗi ngắn ngủi."
  },
  Activity_68405_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Biển sâu Giác tri\""
  },
  Activity_68405_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1. Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ sự kiện \"Ý nghĩ mệt mỏi\",\"Nghĩ suy buồn bã\",\"Niềm vui suy nghĩ\" thông qua các hoạt động giới hạn thời gian \"Nhìn chằm chằm biển sâu\" và\"Phần thưởng thành tựu\". Tiền tệ sự kiện có thể được sử dụng để mua hàng hóa trong \"Abyss của Biển Tri giác\", bao gồm vòng mệnh SR giới hạn hoạt động \"Ngai đá xanh\", Lõi Lưu Minh, Hạt Nhân Sạch Will, Phân mảnh đá hiền, Tinh thể mịn, v. v.\n2. Trong thời gian hoạt động, hoàn thành thành tựu hoạt động còn có thể nhận được hình đại diện giới hạn hoạt động \"Tên của chìa khóa bạc: Tulu\", vòng mệnh SR giới hạn hoạt động \"Ngai đá xanh\", bạc tâm và một lượng lớn tiền tệ sự kiện!\n\n<Title:Thời gian hoạt động>\n1. Từ 9:00 ngày 30 tháng 12 đến 9:00 ngày 13 tháng 1(GMT+8), tất cả các hoạt động gameplay đều có thể tham gia.\n2. Từ 9:00 ngày 13 tháng 1 đến 9:00 ngày 20 tháng 1(GMT+8), chỉ có thể tham gia \"Abyss của Biển Tri giác\" và phần thưởng thành tựu.\n\n<Title:Nhìn chằm chằm biển sâu>\n1.\"Nhìn chằm chằm biển sâu\" có 5 màn chơi, mỗi 2 ngày tự động mở 1 màn.\n2. Mỗi lần thử thách sẽ tiêu tốn \"Menophin\" × 120, thử thách thành công sẽ nhận được tiền tệ sự kiện.\n3. Sau khi hoàn thành màn chơi, mở khóa chức năng \"tái hiện\" của màn chơi đó. Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4. Có thể sử dụng sự hỗ trợ từ hội cựu sinh viên để giúp bạn dễ dàng hơn trong việc vượt qua màn chơi.\n\n<Title:Thêm phần thưởng>\n1. Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu xuất trận) có thể làm cho tiền tệ sự kiện trong phần thưởng nhiệm vụ màn chơi \"Nhìn chằm chằm biển sâu\" nhận được thêm phần thưởng rơi ra, cụ thể như sau:\n· Thể thức tỉnh \"Tulu\": khởi linh 0/1/2/3 trở lên, thêm 20%/30%/40%/50%.\n· Vòng mệnh SSR \"Ngợi ca Thần Vương\": vị trí chồng 0/1/2/3 trở lên, thêm 20%/30%/40%/50%.\n· Vòng mệnh SR \"Ngai đá xanh\": vị trí chồng 0/1/2/3 trở lên, thêm 20%/30%/40%/50%.\n2. Phần thưởng \"Thêm phần thưởng\" từ các thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3. Đặc biệt, phần thưởng thử thách lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"Thêm phần thưởng\".\n\n<Title:Abyss của Biển Tri giác>\n1.\"Abyss của Biển Tri giác\" chỉ mở cửa trong khoảng thời gian từ 9:00 ngày 30 tháng 12 đến 9:00 ngày 20 tháng 1(GMT+8).\n2. Sau 9:00 ngày 20 tháng 1(GMT+8), số lượng \"Ý nghĩ mệt mỏi\",\"Nghĩ suy buồn bã\",\"Niềm vui suy nghĩ\" chưa được đổi sẽ được thu hồi theo tỷ lệ mỗi đổi \"Vé hoa hồng vàng\" × 40, xin Người Giữ Gìn chú ý kiểm tra email."
  },
  Activity_68405_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_68406_ActivityName = {
    Text = "Chôn sâu trong ký ức"
  },
  Activity_68406_ActivityPlot = {
    Text = "Mọi người chôn sâu những điều khát khao trong tâm trí, đeo mặt nạ ảo tưởng để làm vừa lòng thế giới.\nNghe này, tiếng kêu của những thứ bị che đậy bởi xác thịt đang vang vọng trong sương mù ký ức.\nHãy trống rỗng tâm trí, bỏ qua xác thịt, để chào đón bản thân thật sự."
  },
  Activity_68406_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện nay chỉ có thể tham gia \"Phòng khám thần kinh\""
  },
  Activity_68406_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\nTrong thời gian sự kiện, người giữ bí mật có thể thông qua Hoạt động gameplay giới hạn \"Chữa lành nỗi sợ hãi\" và \"Phần thưởng thành tựu\" để thu thập tiền sự kiện, tiền sự kiện có thể dùng để đổi trong \"Phòng khám thần kinh\" nhằm nhận phần thưởng đạo cụ, bao gồm vòng mệnh SR Giới hạn sự kiện \"Con lắc thôi miên\", đá triết học, Hạt Nhân Sạch Will, Lõi Lưu Minh, v.v.\n\n<Title:Thời gian sự kiện>\n1. 9:00 ngày 7 tháng 4 - 9:00 ngày 21 tháng 4 (GMT+8), có thể tham gia toàn bộ nội dung sự kiện.\n2. 9:00 ngày 21 tháng 4 - 9:00 ngày 28 tháng 4 (GMT+8), chỉ Giữ lại \"Phòng khám thần kinh\" và \"Phần thưởng thành tựu\", các nội dung khác Đã kết thúc và không thể tham gia.\n\n<Title:Chữa lành nỗi sợ hãi>\n1. \"Chữa lành nỗi sợ hãi\" bao gồm 5 Màn chơi, mỗi 2 ngày tự động mở 1 Màn chơi.\n2. Mỗi lần khiêu chiến tiêu hao \"Menophin\" ×120, khiêu chiến thành công sẽ nhận được tiền sự kiện.\n3. Sau khi Hoàn thành Màn chơi, sẽ mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn Hoàn thành màn chơi dễ dàng hơn.\n\n<Title:Bonus sự kiện>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể tăng thêm tỷ lệ rơi của \"Báo cáo chẩn đoán\" trong phần thưởng nhiệm vụ Màn chơi \"Chữa lành nỗi sợ hãi\" (bao gồm tái hiện), chi tiết bonus như sau:\n· Thể thức tỉnh \"Clementine\": khởi linh 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n· Vòng mệnh SSR \"Nỗi đau ẩn dấu\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n· Vòng mệnh SR \"Con lắc thôi miên\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n2. \"Bonus sự kiện\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được cộng dồn khi kết toán.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Bonus sự kiện\".\n\n<Title:Phòng khám thần kinh>\n1. Mỗi lần \"Gửi báo cáo\" sẽ tiêu hao 1000 \"Báo cáo chẩn đoán\", nhận ngẫu nhiên 5 phần thưởng vật phẩm trong \"Phòng khám thần kinh\".\n2. Phần thưởng vật phẩm của \"Phòng khám thần kinh\" chia thành 2 loại: \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\". Khi cài lại có thể làm số lượng còn lại của phần thưởng vật phẩm đặc biệt trở về giới hạn tối đa, quy tắc cụ thể như sau:\n(1) 5 lần cài lại đầu tiên: Khi \"Đặc biệt vật phẩm\" không còn số lượng, người giữ bí mật có thể chọn cài lại, sau khi cài lại sẽ đặt lại số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về giới hạn tối đa; cũng có thể chọn tiếp tục đổi, khi \"Vật phẩm bình thường\" cũng không còn số lượng, bắt buộc phải cài lại mới có thể tiếp tục đổi.\n(2) Từ lần cài lại thứ 6 trở đi: Chỉ có thể cài lại khi \"Vật phẩm bình thường\" không còn số lượng, cài lại sẽ đặt lại số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn tối đa, \"Đặc biệt vật phẩm\" sẽ không cài lại nữa.\n3. Sau 9:00 ngày 28 tháng 4 (GMT+8), lượng \"Báo cáo chẩn đoán\" còn lại chưa quy đổi sẽ được thu hồi theo tỷ lệ mỗi cái đổi thành \"Vé hoa hồng vàng\" ×40, xin người giữ bí mật chú ý kiểm tra thư."
  },
  Activity_68406_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_68407_ActivityName = {
    Text = "Văn bản tạm thời"
  },
  Activity_68407_ActivityPlot = {
    Text = "Văn bản tạm thời"
  },
  Activity_68407_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"văn bản tạm thời\""
  },
  Activity_68407_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\nVăn bản tạm thời"
  },
  Activity_68407_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_68409_ActivityName = {
    Text = "Văn bản tạm thời"
  },
  Activity_68409_ActivityPlot = {
    Text = "Văn bản tạm thời"
  },
  Activity_68409_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"văn bản tạm thời\""
  },
  Activity_68409_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\nVăn bản tạm thời"
  },
  Activity_68409_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_68410_ActivityName = {
    Text = "Bóng tối của thị trấn mưa"
  },
  Activity_68410_ActivityPlot = {
    Text = "Trong cơn mưa đêm mờ ảo và ẩm ướt kia, có một cuộc gặp gỡ định mệnh đang chờ đợi bạn.\nBạn nhớ tên cô ấy, quen thuộc với vẻ ngoài của cô ấy, giọng nói dịu dàng và thanh nhã luôn khiến bạn cảm thấy an lòng.\nChỉ là bạn đã quên, những kẻ sẵn lòng thỏa mãn mong muốn của con người xưa nay chỉ có thần minh và ác quỷ.\nĐoán xem, cô ấy thuộc về bên nào?"
  },
  Activity_68410_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Kho Báu Phù Thủy\""
  },
  Activity_68410_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể thông qua Hoạt động gameplay giới hạn \"Cửa hàng nhỏ của phù thủy\" và \"Phần thưởng thành tựu\" để thu thập tiền hoạt động, tiền hoạt động có thể dùng để trao đổi trong \"Kho báu của nữ phù thủy bí ẩn\" nhằm nhận thưởng đạo cụ, bao gồm vòng mệnh SR Giới hạn hoạt động \"Mũ phù thủy rộng vành\", đá triết học, Hạt Nhân Sạch Will, Lõi Lưu Minh, v.v.\n2. Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Bóng tối của thị trấn mưa\" sẽ mở miễn phí, hoàn thành thành tựu hoạt động còn có thể nhận ảnh đại diện Giới hạn hoạt động \"Tên của chìa khóa bạc: Đào Đen Đá\"!\n\n<Title:Thời gian hoạt động>\n1. 9:00 ngày 24 tháng 2 - 9:00 ngày 10 tháng 3 (GMT+8), có thể tham gia tất cả nội dung hoạt động.\n2. 9:00 ngày 10 tháng 3 - 9:00 ngày 17 tháng 3 (GMT+8), chỉ Giữ lại \"Kho báu của nữ phù thủy bí ẩn\" và \"Phần thưởng thành tựu\", các nội dung khác đều Đã kết thúc và không thể tham gia.\n\n<Title: Cửa hàng nhỏ của phù thủy>\n1. \"Cửa hàng nhỏ của phù thủy\" bao gồm 5 Màn chơi, mỗi 2 ngày tự động mở 1 Màn chơi.\n2. Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền hoạt động.\n3. Sau khi Hoàn thành Màn chơi, mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn Hoàn thành dễ dàng hơn.\n\n<Title: Bonus hoạt động>\n1. người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể giúp \"Skull của thú nhợt nhạt\", \"Đầu lâu thú bóng\" và \"Xương đầu thú vật màu đỏ thẫm\" trong phần thưởng nhiệm vụ Màn chơi \"Cửa hàng nhỏ của phù thủy\" nhận thêm bonus rơi (bao gồm tái hiện), mức bonus cụ thể như sau:\n· Thể thức tỉnh \"Đào Đen Đá\": khởi linh 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n· vòng mệnh SSR \"Bộ sưu tập quý giá nhất\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n· vòng mệnh SR \"Mũ phù thủy rộng vành\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%\n2. \"Bonus hoạt động\" của Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo hình thức cộng dồn.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Bonus hoạt động\".\n\n<Title: Kho báu của nữ phù thủy bí ẩn>\n1. \"Kho báu của nữ phù thủy bí ẩn\" có tổng cộng 3 kho, thời gian mở như sau:\n· \"Món quà giải sầu\": 9:00 ngày 24 tháng 2 ~ 9:00 ngày 17 tháng 3.\n· \"Kho Báu Tuyệt Mỹ\": 9:00 ngày 26 tháng 2 ~ 9:00 ngày 17 tháng 3.\n· \"Kỳ vật quý hiếm\": 9:00 ngày 28 tháng 2 ~ 9:00 ngày 17 tháng 3.\n2. Mỗi lần trao đổi sẽ tiêu hao 750 \"Skull của thú nhợt nhạt\" / \"Đầu lâu thú bóng\" / \"Xương đầu thú vật màu đỏ thẫm\", ngẫu nhiên nhận được 5 phần thưởng vật phẩm trong kho báu.\n3. Phần thưởng vật phẩm của mỗi kho báu chia thành hai loại là \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\", khi đặt lại có thể khiến số lượng còn lại của phần thưởng vật phẩm chỉ định được đặt lại về mức tối đa, quy tắc cụ thể như sau:\n(1) 2 lần đặt lại đầu: Khi \"Đặc biệt vật phẩm\" không còn số lượng dư, người giữ bí mật có thể chọn đặt lại, sau khi đặt lại sẽ đặt lại số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về mức tối đa; cũng có thể chọn tiếp tục trao đổi, khi \"Vật phẩm bình thường\" cũng không còn số lượng dư, phải tiến hành đặt lại mới có thể tiếp tục trao đổi.\n(2) Bắt đầu đặt lại từ lần thứ 3: Chỉ khi \"Vật phẩm bình thường\" không còn số lượng dư mới có thể tiến hành đặt lại, đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về mức tối đa, \"Đặc biệt vật phẩm\" sẽ không đặt lại nữa.\n\n<Title: Bản ghi đặc nhiệm>\n1. Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Bóng tối của thị trấn mưa\" sẽ mở miễn phí.\n2. Sau khi hoạt động kết thúc, tiến độ điều tra của \"Bản ghi đặc nhiệm: Bóng tối của thị trấn mưa\" sẽ được Giữ lại. Nếu trong thời gian hoạt động Chưa mở khóa \"Bản ghi đặc nhiệm: Bóng tối của thị trấn mưa\", sau khi hoạt động kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" × 7 để mở khóa.\n3. Bất kể có trong thời gian hoạt động hay không, sau khi Hoàn thành \"Bản ghi đặc nhiệm: Bóng tối của thị trấn mưa\" đều có thể nhận được \"Mật lệnh: Vẻ thật của Sương Xám\"."
  },
  Activity_68410_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_68411_ActivityName = {
    Text = "Văn bản tạm thời"
  },
  Activity_68411_ActivityPlot = {
    Text = "Văn bản tạm thời"
  },
  Activity_68411_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"văn bản tạm thời\""
  },
  Activity_68411_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\nVăn bản tạm thời"
  },
  Activity_68411_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_70438_ActivityName = {
    Text = "Uma Nya Nya Rate"
  },
  Activity_70438_ActivityPlot = {
    Text = "Lễ hội Cầu Tuế sắp đến, mọi người đều tập trung vào việc chuẩn bị lễ kỷ niệm, không ai để ý đến mảng đen ở góc đang từ từ di chuyển, tên tù nhân nhỏ bé biến thành chất lỏng thoát khỏi nhà tù. \n Khi vết nứt chiều không gian lấp lánh, khối lông đen bắt đầu phân chia... một biển mèo đen đang tiêu thụ cả trường học! \n Bạn vốn muốn làm ngơ, giao những sự kiện kỳ lạ này cho phòng quản lý trường giải quyết. \n Nhưng vì chúng có thể rớt bạc tâm và vé vàng, bạn đã thay đổi ý định."
  },
  Activity_70438_ActivityTips = {
    Text = "<Title:Tổng quan sự kiện>\nSự kiện chơi game \"Ussar mèo mèo\" mở cửa trong thời gian giới hạn! Trong thời gian sự kiện, Người Giữ Gìn có thể đánh bại \"Nhóm mèo nhảy múa hỗn loạn\" và nhận được nhiều bạc tâm và vé hoa hồng vàng!\n\n<Title:Thời gian sự kiện>\nTừ 9:00 ngày 24 tháng 1 đến 9:00 ngày 5 tháng 2(GMT+8), trong thời gian sự kiện, mỗi ngày đều có thể tham gia vào các màn chơi \"Nhóm mèo nhảy múa hỗn loạn\" mở khóa trong ngày, nội dung của các màn chơi đã kết thúc không thể tham gia lại.\n\n<Title:Nhóm mèo nhảy múa hỗn loạn>\n1,\"Nhóm mèo nhảy múa hỗn loạn\" có tổng cộng 12 màn chơi, mỗi ngày mở khóa các màn chơi khác nhau, nội dung của các màn chơi đã kết thúc không thể tham gia lại.\n2, Mỗi lần thách thức không tiêu tốn \"Menophin\", sau khi hoàn thành 1 màn chơi có thể nhận được \"Hạt Nhân Sạch Will\",\"bạc tâm\",\"vé hoa hồng vàng\".\n3, Màn chơi này không thể sử dụng sự trợ giúp của hội cựu sinh viên.\n4, Trong màn chơi trong ngày, mỗi thể thức tỉnh chỉ được ra trận 1 lần.\n5, Mỗi ngày của màn chơi đều cần dùng các cõi chỉ định để thách thức.\n·Ngày 24 tháng 1: Cõi hỗn mang\n·Ngày 25 tháng 1: Cõi hải vực\n·Ngày 26 tháng 1: Cõi thịt máu\n·Ngày 27 tháng 1: Cõi siêu chiều\n·Ngày 28 tháng 1: Không giới hạn\n·Ngày 29 tháng 1: Không giới hạn\n·Ngày 30 tháng 1: Cõi hỗn mang và cõi hải vực\n·Ngày 31 tháng 1: Cõi thịt máu và cõi siêu chiều\n·Ngày 1 tháng 2: Cõi hỗn mang và cõi thịt máu\n·Ngày 2 tháng 2: Cõi hải vực và cõi siêu chiều\n·Ngày 3 tháng 2: Cõi hỗn mang và cõi siêu chiều\n·Ngày 4 tháng 2: Cõi thịt máu và cõi hải vực"
  },
  Activity_70438_BannerText = {
    Text = "Sự kiện đặc biệt đã bắt đầu!"
  },
  Activity_71095_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_71095_ActivityTips = {
    Text = "<Title:Điều kiện tham gia>\n·Hoàn thành \"điều tra hành động\" 2-9·phổ thông sau có thể tham gia. \n<Title:Sự kiện điều tra>\n·Trong thời gian hoạt động, mỗi ngày sẽ ra mắt một sự kiện điều tra mới trong \"câu chuyện của phép thuật\", Người Giữ Gìn không cần tiêu thụ vật tư để mở khóa và tiến hành điều tra, hoàn thành sự kiện điều tra có thể nhận được Hạt Nhân Sạch Will, huy hiệu điều tra và kinh nghiệm của Người Giữ Gìn cùng các phần thưởng điều tra khác. \n·Sau khi hoạt động kết thúc, tiến độ điều tra của \"câu chuyện của phép thuật\" sẽ được giữ lại, Người Giữ Gìn có thể sử dụng hạt ngọc tan rã trong bản ghi nhiệm vụ đặc biệt để mở khóa những điều tra chưa hoàn thành. Hoàn thành các sự kiện điều tra chưa xong trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian diễn ra sự kiện. <Title:Phần thưởng giới hạn thời gian>\n·Trong thời gian hoạt động sẽ có phần thưởng giới hạn thời gian, Người Giữ Gìn hoàn thành \"câu chuyện của phép thuật\"ở chế độ phổ thông và hoàn thành các sự kiện điều tra của \"câu chuyện của phép thuật\" có thể nhận được Hạt Nhân Sạch Will, đá triết học và bạc tâm làm phần thưởng! Phần thưởng giới hạn thời gian chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành hoặc nhận."
  },
  Activity_71097_ActivityName = {
    Text = "Văn bản tạm thời"
  },
  Activity_71097_ActivityPlot = {
    Text = "Văn bản tạm thời"
  },
  Activity_71097_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"văn bản tạm thời\""
  },
  Activity_71097_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\nVăn bản tạm thời"
  },
  Activity_71097_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_71098_ActivityName = {
    Text = "Nửa bước ngăn cách · Tái hiện"
  },
  Activity_71098_ActivityPlot = {
    Text = "Cô ấy luôn đi trước mọi người. \n Một bước, hai bước, dấu chân của cô ấy dẫn dắt bước chân của mọi người. \n Nhưng mọi người thường dễ quên rằng, ranh giới giữa thiên tài và kẻ điên chỉ mỏng như một sợi tóc."
  },
  Activity_71098_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Lời dạy của thầy\""
  },
  Activity_71098_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\nTrong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ sự kiện \"Phụ kiện búp bê\" thông qua các chế độ chơi giới hạn thời gian \"Cánh cửa hư vô\" và\"Phần thưởng thành tựu\".\"Phụ kiện búp bê\" có thể được đổi lấy phần thưởng trong \"Dạy dỗ của thầy cô\", bao gồm SR vòng mệnh giới hạn sự kiện \"Cây gậy của người chăn cừu\", Lõi Lưu Minh, Hạt Nhân Sạch Will, Phân mảnh đá hiền, Tinh thể mịn, v. v.\n\n<Title:Cánh cửa hư vô>\n1,\"Cánh cửa hư vô\" bao gồm 9 cấp độ vật liệu không cần khám phá mà chỉ cần chiến đấu trực tiếp, mỗi ngày mở 1 cấp độ.\n2, Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thành công thách thức sẽ nhận được vật liệu nuôi dưỡng và tiền tệ sự kiện.\n3, Sau khi hoàn thành cấp độ, mở khóa chức năng \"tái hiện\" của cấp độ đó. Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng sự trợ giúp của hội cựu sinh viên để giúp bạn dễ dàng hoàn thành hơn.\n\n<Title:Phụ kiện búp bê tăng cường>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu xuất trận) có thể khiến \"Cánh cửa hư vô\" cấp độ nhiệm vụ thưởng \"Phụ kiện búp bê\" nhận được thêm phần thưởng rơi(bao gồm cả tái hiện), cụ thể như sau:\n·Thể thức tỉnh \"Tan chảy · Đóa\": Khởi linh 0/1/2/3 và cao hơn, tăng 20%/30%/40%/50%\n·Vòng mệnh SSR \"Ma-nơ-canh của miền quên lãng\": Vị trí chồng 0/1/2/3 và cao hơn, tăng 20%/30%/40%/50%\n·Vòng mệnh SR \"Cây gậy của người chăn cừu\": Vị trí chồng 0/1/2/3 và cao hơn, tăng 20%/30%/40%/50%\n2, Tăng cường \"Phụ kiện búp bê\" của các thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thách thức lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi các tăng cường trên.\n\n<Title:Dạy dỗ của thầy cô>\n1, Mỗi lần \"Đổi phụ kiện\" sẽ tiêu tốn 750 \"Phụ kiện búp bê\", ngẫu nhiên nhận được 5 phần thưởng từ\"Dạy dỗ của thầy cô\".\n2, Phần thưởng vật phẩm của \"Dạy dỗ của thầy cô\"được chia thành \"Đặc biệt vật phẩm\" và\"Vật phẩm bình thường\", khi đặt lại có thể đặt lại số lượng còn lại của phần thưởng vật phẩm đặc biệt về giới hạn, quy tắc cụ thể như sau:\n(1)5 lần đặt lại đầu tiên: Khi \"Đặc biệt vật phẩm\" không còn số lượng, Người Giữ Gìn có thể chọn đặt lại, sau khi đặt lại sẽ đưa \"Đặc biệt vật phẩm\" và\"Vật phẩm bình thường\" về số lượng tối đa; cũng có thể chọn tiếp tục đổi, khi \"Vật phẩm bình thường\" cũng không còn số lượng, phải thực hiện đặt lại mới có thể tiếp tục đổi.\n(2)Đặt lại từ lần thứ 6 trở đi: Khi \"Vật phẩm bình thường\" không còn số lượng mới có thể thực hiện đặt lại, đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về số lượng tối đa,\"Đặc biệt vật phẩm\" sẽ không còn được đặt lại nữa.\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 16 tháng 6 đến 9:00 ngày 30 tháng 6(GMT+8), tất cả nội dung trong tổng quan hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 30 tháng 6 đến 9:00 ngày 7 tháng 7(GMT+8), chỉ giữ lại \"Dạy dỗ của thầy cô\" và\"Phần thưởng thành tựu\", các nội dung khác đều đã kết thúc không thể tham gia.\n3, Sau 9:00 ngày 7 tháng 7(GMT+8), số lượng \"Phụ kiện búp bê\" chưa đổi còn lại sẽ được thu hồi theo tỷ lệ mỗi cái đổi lấy \"Vé hoa hồng vàng\" × 40, xin Người Giữ Gìn chú ý kiểm tra thư điện tử."
  },
  Activity_71098_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_71100_ActivityName = {
    Text = "Phục hồi Thần Vương"
  },
  Activity_71100_ActivityPlot = {
    Text = "Trong lời cầu nguyện khao khát vô tận, Ngài ngắn ngủi hồi tỉnh từ giấc ngủ dài dằng dặc, dành cho thế giới nhàm chán này một ánh nhìn chân thực. \nTrong sức sống vĩnh hằng, ánh nhìn ấy thật quá đỗi ngắn ngủi."
  },
  Activity_71100_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Biển sâu Giác tri\""
  },
  Activity_71100_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1, Trong thời gian sự kiện, Người Giữ Bí Mật có thể thu thập tiền tệ sự kiện \"Tự Tư Mệt Mỏi\",\"Tự Tư Bi Sầu\",\"Tự Tư Hoan Duyệt\" thông qua lối chơi giới hạn \"Ngưng Thị Thâm Hải\" và\"Phần Thưởng Thành Tựu\". Tiền tệ sự kiện có thể dùng để mua hàng hóa tại \"Giác Tri Hải Uyên\", bao gồm Mệnh Luân SR giới hạn sự kiện \"Ngai Đá Xanh\", Lõi Lưu Minh, Lõi Vô Cấu, Mảnh Hiền Thạch, Nghê Thái Ngưng Tinh, v. v.\n2, Trong thời gian sự kiện, hoàn thành thành tựu sự kiện còn có thể nhận được avatar giới hạn sự kiện \"Nhân Danh Chìa Khóa Bạc: Ceyx\", Mệnh Luân SR giới hạn sự kiện \"Ngai Đá Xanh\", Ngân Tâm và lượng lớn tiền tệ sự kiện!\n\n<Title:Thời gian sự kiện>\n1,12 tháng 30 9:00 - 1 tháng 13 9:00(GMT+8)，tất cả lối chơi sự kiện đều có thể tham gia.\n2,1 tháng 13 9:00 - 1 tháng 20 9:00(GMT+8)，chỉ có thể tham gia \"Giác Tri Hải Uyên\" và Phần Thưởng Thành Tựu.\n\n<Title:Ngưng Thị Thâm Hải>\n1,\"Ngưng Thị Thâm Hải\" có 5 màn chơi, mỗi 2 ngày tự động mở 1 màn.\n2, Mỗi lần thử thách sẽ tiêu hao \"Linh Phê Thái\" × 120, thử thách thành công sẽ nhận được tiền tệ sự kiện.\n3, Sau khi thông quan màn chơi, mở khóa chức năng \"Tái Hiện\" của màn đó. Lưu ý: Khi sử dụng chức năng \"Tái Hiện\", không thể nhận được Tỷ Lệ Đồng Điệu.\n4, Có thể sử dụng trợ chiến Hội Cựu Sinh để giúp bạn vượt ải dễ dàng hơn.\n\n<Title:Gia tăng Tự Tư>\n1, Người Giữ Bí Mật sở hữu Thể Thức Tỉnh hoặc Mệnh Luân cụ thể(không yêu cầu ra trận) có thể nhận được bonus rơi thêm tiền tệ sự kiện trong phần thưởng nhiệm vụ màn chơi \"Ngưng Thị Thâm Hải\", chi tiết bonus như sau:\n·Thể Thức Tỉnh \"Turu\": Khải Linh 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n·Mệnh Luân SSR \"Tụng Ca Thần Vương\": Điệp Vị 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n·Mệnh Luân SR \"Ngai Đá Xanh\": Điệp Vị 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n2,\"Gia tăng Tự Tư\" của các Thể Thức Tỉnh hoặc Mệnh Luân khác nhau được tính theo phương thức cộng dồn. \n3,Đặc biệt, phần thưởng thông quan lần đầu độ khó Điên Cuồng sẽ không bị ảnh hưởng bởi \"Gia tăng Tự Tư\".\n\n<Title: Giác Tri Hải Uyên>\n1,\"Giác Tri Hải Uyên\" chỉ mở trong khoảng thời gian 30 tháng 12 9:00 - 20 tháng 1 9:00(GMT+8).\n2, Sau 20 tháng 1 9:00(GMT+8)，\"Tự Tư Mệt Mỏi\",\"Tự Tư Bi Sầu\",\"Tự Tư Hoan Duyệt\" chưa đổi sẽ được thu hồi theo tỷ lệ mỗi đơn vị đổi thành \"Phiếu Vàng Tường Vi\" × 40, xin Người Giữ Bí Mật chú ý kiểm tra thư."
  },
  Activity_71100_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_71101_ActivityName = {
    Text = "Văn bản tạm thời"
  },
  Activity_71101_ActivityPlot = {
    Text = "Văn bản tạm thời"
  },
  Activity_71101_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"văn bản tạm thời\""
  },
  Activity_71101_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\nVăn bản tạm thời"
  },
  Activity_71101_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_71102_ActivityName = {
    Text = "Câu chuyện phép thuật·Tái bản"
  },
  Activity_71102_ActivityPlot = {
    Text = "Nhiệm vụ mà đóa giao cho, chưa bao giờ đơn giản. \nDù cô ấy đã nhắc nhở mọi người \"hãy vui vẻ\" nhiều lần, nhưng lần đầu tiên dẫn một nhóm thân thể được đánh thức ra ngoài, Người Giữ Gìn làm sao có thể không lo lắng? \nNhưng, hãy nhớ \"chơi vui vẻ\" nhé."
  },
  Activity_71102_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia vào \"cửa hàng kịch bản ma thuật\""
  },
  Activity_71102_ActivityTips = {
    Text = "<Title:Giới thiệu hoạt động>\n1, Hoạt động lối chơi tái bản \"Phép Thuật Của Câu Chuyện\" mở giới hạn, Người Giữ Bí Mật có thể thông qua \"Cửa Hàng Kịch Bản Phép Thuật\" và\"Phần Thưởng Thành Tựu\" nhận lại Vòng Mệnh giới hạn hoạt động \"Phép Thuật 35mm\" và avatar giới hạn hoạt động \"Nhân Danh Ngân Thược: Lily\"!\n2, Trong thời gian hoạt động,\"Đặc Khiển Kỷ Lục: Phép Thuật Của Câu Chuyện\" sẽ được mở khóa miễn phí giới hạn.\n\n<Title:Thời gian hoạt động>\n1,9:00 ngày 3 tháng 6 - 9:00 ngày 17 tháng 6(GMT+8), tất cả nội dung trong giới thiệu hoạt động đều có thể tham gia.\n2,9:00 ngày 17 tháng 6 - 9:00 ngày 24 tháng 6(GMT+8), chỉ giữ lại \"Cửa Hàng Kịch Bản Phép Thuật\" và\"Phần Thưởng Thành Tựu\", các nội dung khác đã kết thúc không thể tham gia.\n\n<Title:Mê Tư Kịch Bản>\n1,\"Mê Tư Kịch Bản\" bao gồm 9 màn chơi nguyên liệu, mỗi ngày tự động mở 1 màn, sau khi mở cần thông quan màn Đặc Khiển Kỷ Lục tiên quyết mới có thể thách đấu.\n2, Mỗi lần thách đấu sẽ tiêu hao 60 điểm Linh Phê Thái, thách đấu thành công sẽ nhận được tiền tệ hoạt động \"Cảm Hứng Phiêu Linh\" và nguyên liệu bồi dưỡng; màn chơi nguyên liệu hoạt động lần này sau khi thông quan sẽ hỗ trợ tái hiện.\n3, Có thể sử dụng trợ chiến Hội Cựu Sinh và\"Cộng Hưởng: Mật Mã Đạo Diễn\"để giúp bạn thông quan dễ dàng hơn.\n\n<Title:Tăng Cường Cảm Hứng>\n1, Người Giữ Bí Mật sở hữu Thể Thức Tỉnh hoặc Vòng Mệnh cụ thể(không yêu cầu ra trận) có thể nhận được tăng cường rơi thêm cho \"Cảm Hứng Phiêu Linh\" trong phần thưởng nhiệm vụ màn chơi \"Mê Tư Kịch Bản\"(bao gồm tái hiện), tăng cường cụ thể như sau:\n·Thể Thức Tỉnh \"Lily\": Khải Linh 0/1/2/3 trở lên, tăng cường 20%/30%/40%/50%\n·Vòng Mệnh SSR \"Vượt Qua Đau Đớn\": Điệp Vị 0/1/2/3 trở lên, tăng cường 20%/30%/40%/50%\n·Vòng Mệnh SR \"Phép Thuật 35mm\": Điệp Vị 0/1/2/3 trở lên, tăng cường 20%/30%/40%/50%\n2,\"Tăng Cường Cảm Hứng\" của các Thể Thức Tỉnh hoặc Vòng Mệnh khác nhau được tính theo phương thức cộng dồn.\n\n<Title:Cộng Hưởng: Mật Mã Đạo Diễn>\n1, Người Giữ Bí Mật có thể nhận \"Diễn Nghệ Chi Tâm\" thông qua hoàn thành thành tựu hoạt động. \n2, Tiêu hao \"Diễn Nghệ Chi Tâm\", kích hoạt \"Cộng Hưởng: Mật Mã Đạo Diễn\", có thể giúp Người Giữ Bí Mật trở nên mạnh hơn trong lối chơi hoạt động \"Mê Tư Kịch Bản\" và\"Đặc Khiển Kỷ Lục: Phép Thuật Của Câu Chuyện\", còn có thể tăng \"Cảm Hứng Phiêu Linh\" và phần thưởng Đồng Điệu Suất nhận được sau khi hoàn thành thách đấu \"Mê Tư Kịch Bản\".\n\n<Title:Phần Thưởng Thành Tựu>\n1, Hoàn thành nhiệm vụ thành tựu có thể nhận avatar giới hạn hoạt động \"Nhân Danh Ngân Thược: Lily\", tiền tệ hoạt động \"Cảm Hứng Phiêu Linh\", Ngân Tâm.\n2, Bao gồm 25 nhiệm vụ: Thông quan mỗi màn chơi \"Mê Tư Kịch Bản\" 1 lần, sử dụng đội ngũ mỗi Giới Vực thông quan \"Mê Tư Kịch Bản\" 1/2 lần, thông quan mỗi sự kiện điều tra \"Đặc Khiển Kỷ Lục: Phép Thuật Của Câu Chuyện\" 1 lần, hoàn thành tất cả thành tựu hoạt động.\n\n<Title:Đặc Khiển Kỷ Lục>\n1, Trong thời gian hoạt động,\"Đặc Khiển Kỷ Lục: Phép Thuật Của Câu Chuyện\" có thể mở khóa miễn phí.\n2, Trong \"Đặc Khiển Kỷ Lục: Phép Thuật Của Câu Chuyện\", Người Giữ Bí Mật sẽ sử dụng đội hình đặc biệt bao gồm thiết lập kịch tình \"Lily\"để thách đấu.\n\n<Title:Bù Đắp Tái Bản>\n1, Người Giữ Bí Mật đã mở khóa \"Đặc Khiển Kỷ Lục: Phép Thuật Của Câu Chuyện\" trước đó, khi mở khóa lại trong hoạt động tái bản lần này sẽ nhận được bù đắp \"Cảm Hứng Phiêu Linh\" ×1000.\nNgười Giữ Bí Mật đã nhận avatar giới hạn hoạt động \"Nhân Danh Ngân Thược: Lily\" trước đó, khi nhận trùng sẽ tự động chuyển đổi thành \"Cảm Hứng Phiêu Linh\" ×3000.\nNgười Giữ Bí Mật đã nhận nguyên liệu kích hoạt cộng hưởng \"Diễn Nghệ Chi Tâm\" trước đó, mỗi khi nhận được 1 \"Diễn Nghệ Chi Tâm\" dư thừa sẽ tự động chuyển đổi thành \"Tường Vi Kim Quyển\" ×5000.\n"
  },
  Activity_71102_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_71325_ActivityName = {
    Text = "Thi Thiên Vô Danh"
  },
  Activity_71325_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Thi Thiên Vô Danh\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Aurla để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_71329_ActivityName = {
    Text = "Hoa Bùn Lầy"
  },
  Activity_71329_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Hoa Bùn Lầy\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Lily, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_71743_ActivityName = {
    Text = "Ma Nữ Săn Sọ"
  },
  Activity_71743_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Ma Nữ Săn Sọ\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Daphodel, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_71744_ActivityName = {
    Text = "Giám Mục Nhân Ái"
  },
  Activity_71744_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Giám Mục Nhân Ái\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Salvador để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_71745_ActivityName = {
    Text = "Hồng Phu Nhân"
  },
  Activity_71745_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Hồng Phu Nhân\" diễn ra, Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Soreil, trải nghiệm không giới hạn các màn chơi được chỉ định.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_71746_ActivityName = {
    Text = "Thục nữ biển sâu"
  },
  Activity_71746_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Thục Nữ Biển Sâu\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Murphy để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_71747_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_71982_ActivityName = {
    Text = "Quà Cộng Hưởng Linh Hồn"
  },
  Activity_71982_ActivityPlot = {
    Text = "Bạn đến phòng hiệu trưởng, nhưng phát hiện trong phòng không một bóng người, dường như bức thư đó chỉ là một trò đùa.\nĐúng lúc bạn định rời đi, góc mắt chợt thoáng thấy một hộp quà tinh xảo, cùng với lời nhắn dán trên đó — Gửi người tôi yêu thương."
  },
  Activity_71983_ActivityName = {
    Text = "Quà Nhìn Thấu Định Mệnh"
  },
  Activity_71983_ActivityPlot = {
    Text = "Từ căn phòng yên tĩnh vang lên tiếng lách cách, khi bạn tiến lại xem thì cánh cửa sổ mở toang cho thấy \"vị khách không mời\" đã rời đi.\nÁnh nắng ấm áp chiếu lên hộp quà mới xuất hiện trên bàn, nét chữ thanh tú lấp lánh ánh bạc — Nguyện số mệnh mãi mãi ưu ái bạn."
  },
  Activity_72101_ActivityName = {Text = "Đảo pha"},
  Activity_72101_ActivityPlot = {
    Text = "\"Tôi sẽ khiến mọi người chơi Bài Vạn Tượng!\" \n Khách đến từ không gian khác vì một tai nạn đã bước vào không gian đối đầu pha, biến đổi nó thành một hình dạng hoàn toàn mới. \n Để khôi phục không gian, các Người Giữ Gìn từ các không gian khác nhau sẽ chọn ra một người mạnh nhất để thách thức vị khách này."
  },
  Activity_72101_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1. Trong thời gian sự kiện, người giữ bí mật có thể thông qua tham gia \"đối đầu pha\" để hoàn thành thành tựu trong \"Phần thưởng thành tựu\", và nhận \"Quả sồi phép\".\n2. \"Quả sồi phép\" có thể dùng để nhận vô số phần thưởng phong phú trong \"Kỳ thưởng lượt\", bao gồm avatar Giới hạn sự kiện \"Đảo ngược lượt: Bài Vạn Tượng\", 10 biểu cảm Giới hạn sự kiện, cùng với \"Giấc mơ vỡ vụn\", \"Giấc mơ dư của các ngôi sao\", v.v.\n3. Trong thời gian sự kiện, \"Kết nối đa chiều: Đảo ngược lượt\" sẽ mở miễn phí!\n4. Trong thời gian sự kiện, người giữ bí mật đã Hoàn thành \"Kết nối đa chiều: Đảo ngược lượt: Khách từ thế giới khác\", hình nền trận đấu của \"đối đầu pha\" sẽ được thay thế có hạn giờ thành \"Đảo ngược lượt: Không gian ý thức\".\n\n<Title:Phần thưởng thành tựu>\n1. \"Phần thưởng thành tựu\" bao gồm thành tựu chiến thắng \"Thể thức tỉnh\", thành tựu chiến thắng \"vòng mệnh\", thành tựu chiến thắng \"Mật lệnh\", thành tựu số lượng bài chơi ra, người giữ bí mật có thể nhận \"Quả sồi phép\" bằng cách hoàn thành thành tựu.\n2. Trong \"đối đầu pha\", mỗi khi sử dụng Thể thức tỉnh thuộc chức nghiệp khác nhau để chơi 25 lá bài sẽ nhận được 30 \"Quả sồi phép\". Thành tựu \"chơi bài\" của mỗi chức nghiệp có thể hoàn thành tối đa 80 lần.\n3. Thành tựu \"Thể thức tỉnh\": Mỗi \"Thể thức tỉnh\" khi đạt 1/3/6/10 trận thắng trong \"đối đầu pha\" có thể nhận 10 \"Quả sồi phép\".\n4. Thành tựu \"vòng mệnh\": Mỗi \"vòng mệnh\" khi đạt 1/3/6 trận thắng trong \"đối đầu pha\" có thể nhận 10 \"Quả sồi phép\".\n5. Thành tựu \"Mật lệnh\": Mỗi \"Mật lệnh\" khi đạt 1/3/6 trận thắng trong \"đối đầu pha\" có thể nhận 10 \"Quả sồi phép\".\n6. \"Thể thức tỉnh\", \"vòng mệnh\", \"Mật lệnh\" được mở khóa tạm thời từ Chủ đề chính sẽ vẫn tính số trận thắng và số bài chơi ra bình thường, nhưng chỉ sau khi sở hữu \"Thể thức tỉnh\", \"vòng mệnh\", \"Mật lệnh\" tương ứng mới có thể nhận phần thưởng thành tựu chiến thắng.\n\n<Title:Kỳ thưởng lượt>\n1. Người giữ bí mật tích lũy \"Quả sồi phép\" là có thể nhận phần thưởng tương ứng, tích lũy 2500 \"Quả sồi phép\" có thể nhận toàn bộ phần thưởng Nhân, tích lũy 5000 \"Quả sồi phép\" là có thể nhận tất cả phần thưởng!\n2. Hoàn thành \"Đảo ngược lượt: Khách từ thế giới khác\" sẽ mở khóa phần thưởng tích lũy 100-900 \"Quả sồi phép\", Hoàn thành \"Đảo ngược lượt: Khoảnh khắc đảo ngược vạn vật\" sẽ mở khóa phần thưởng tích lũy 1000-5000 \"Quả sồi phép\".\n\n<Title:Kết nối đa chiều>\n1. Trong thời gian sự kiện, \"Kết nối đa chiều: Đảo ngược lượt\" sẽ mở miễn phí.\n2. Trong thời gian sự kiện, \"Đảo ngược lượt: Ý chí kiên định tuyệt đối\" cần tích lũy 1000 \"Quả sồi phép\" mới có thể mở khóa.\n3. Sau khi sự kiện kết thúc, tiến độ điều tra của \"Kết nối đa chiều: Đảo ngược lượt\" sẽ được Giữ lại. Nếu trong thời gian sự kiện chưa mở khóa \"Kết nối đa chiều: Đảo ngược lượt\", sau khi sự kiện kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" ×3 để mở khóa.\n4. Bất kể có trong thời gian sự kiện hay không, sau khi Hoàn thành \"Kết nối đa chiều: Đảo ngược lượt\" đều có thể nhận \"Mật lệnh: Cánh cửa quán rượu\".\n\n<Title:Thời gian sự kiện>\nSự kiện lần này chỉ mở trong khoảng thời gian từ 9:00 ngày 18 tháng 3 - 9:00 ngày 1 tháng 4 (GMT+8), sau 9:00 ngày 1 tháng 4 (GMT+8) sự kiện sẽ kết thúc, xin các người giữ bí mật hãy nhớ nhận phần thưởng trong \"Kỳ thưởng lượt\" nhé!"
  },
  Activity_72101_BannerText = {
    Text = "Sự kiện đặc biệt đã bắt đầu!"
  },
  Activity_72101_UnlockConditionExplanation = {
    Text = "Mở khóa sau khi hoàn thành \"điều tra hành động\" 3-2·Phổ thông"
  },
  Activity_73680_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_73680_ActivityPlot = {
    Text = "Sau khi mua, \"Dung Hủy·Doll\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_73681_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_73681_ActivityPlot = {
    Text = "Sau khi mua, \"Dung Hủy·Doll\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_73879_ActivityName = {
    Text = "Sao Chính Vị·Tái Hiện"
  },
  Activity_73879_ActivityPlot = {
    Text = "Lúc sao đang chính vị, thai động trong ngực như trống đánh. \nCơn ác mộng đen tối đã gặm nhấm cô nhiều năm, được đón nhận bởi vô số tín đồ với nước mắt hạnh phúc khi kết cục đến. \nTừ @1bóng tối @2, vị @3 vĩ đại giáng trần."
  },
  Activity_73879_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"thai thánh nở\""
  },
  Activity_73879_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập ba loại \"phôi thai\" thông qua các chế độ chơi có thời hạn \"Tử cung tối tăm\" và\"Phần thưởng thành tựu\".\"Phôi thai\" có thể được đổi lấy phần thưởng trong \"thai thánh nở\", bao gồm vòng mệnh SR giới hạn hoạt động \"Ngủ dưới sông băng\",\"Hạt Nhân Sạch Will\",\"Lõi Lưu Minh\",\"Phân mảnh đá hiền\",\"Tinh thể mịn\" v. v.\n2, Trong thời gian hoạt động, hoàn thành nhiệm vụ\"Phần thưởng thành tựu\" có thể nhận được hình đại diện giới hạn hoạt động \"Tên của chìa khóa bạc: Muphí\", vòng mệnh SR giới hạn hoạt động \"Ngủ dưới sông băng\" và một lượng lớn \"phôi thai\".\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 10 tháng 3 đến 9:00 ngày 24 tháng 3(GMT+8), tất cả nội dung hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 24 tháng 3 đến 9:00 ngày 31 tháng 3(GMT+8), chỉ giữ lại \"thai thánh nở\" và\"Phần thưởng thành tựu\", các nội dung khác đã kết thúc không thể tham gia.\n\n<Title: Tử cung tối tăm>\n1,\"Tử cung tối tăm\" bao gồm 7 màn chơi, mỗi ngày tự động mở 1 màn.\n2, Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thách thức thành công sẽ nhận được tiền tệ sự kiện \"Phôi thai vô thức\",\"Embrio vô dục\" và\"Phôi không no\".\n3, Sau khi hoàn thành màn chơi, mở khóa chức năng \"tái hiện\" của màn chơi đó. Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng sự trợ giúp của hội cựu sinh viên để giúp bạn dễ dàng hoàn thành màn chơi hơn.\n5, Sau khi hoàn thành màn chơi ở bất kỳ độ khó nào, mở khóa độ khó điên cuồng của màn chơi đó. Hoàn thành thách thức độ khó điên cuồng lần đầu có thể nhận được phần thưởng tiền tệ sự kiện phong phú.\n6, Xin lưu ý: Thách thức độ khó điên cuồng không tiêu tốn Menophin, không thể tái hiện, và sau khi hoàn thành lần đầu, lặp lại thách thức sẽ không còn nhận được phần thưởng tiền tệ sự kiện.\n\n<Title: Tăng cường phôi thai>\n1, Người giữ bí mật sở hữu thân thức hoặc vòng mệnh cụ thể(không yêu cầu xuất trận) có thể làm cho phần thưởng nhiệm vụ trong màn chơi \"Tử cung tối tăm\" bao gồm \"Phôi thai vô thức\",\"Embrio vô dục\" và\"Phôi không no\" nhận được tăng thêm tỷ lệ rơi(bao gồm tái hiện), cụ thể như sau:\n·Thân thức \"Muphí\": Khởi linh 0/1/2/3 và trên, tăng thêm 20%/30%/40%/50%\n·Vòng mệnh SSR \"Chào đời bí mật\": Vị trí 0/1/2/3 và trên, tăng thêm 20%/30%/40%/50%\n·Vòng mệnh SR \"Ngủ dưới sông băng\": Vị trí 0/1/2/3 và trên, tăng thêm 20%/30%/40%/50%\n2, Tăng cường \"phôi thai\" của các thân thức hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3, Đặc biệt, phần thưởng thách thức lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"tăng cường phôi thai\".\n\n<Title: Thai thánh nở>\n1,\"Thai thánh nở\" chỉ mở trong khoảng thời gian từ 9:00 ngày 10 tháng 3 đến 9:00 ngày 31 tháng 3(GMT+8).\n2, Sau 9:00 ngày 31 tháng 3(GMT+8), số\"phôi thai\" chưa đổi sẽ được thu hồi theo tỷ lệ mỗi cái đổi lấy \"vé hoa hồng vàng\" × 40, xin Người Giữ Gìn chú ý kiểm tra email."
  },
  Activity_73879_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_74213_ActivityName = {
    Text = "Hồi Tưởng Hành Trình Hiến Lễ·Tinh Thần Thiên I"
  },
  Activity_74213_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_74340_ActivityName = {
    Text = "Đảo ngược lượt"
  },
  Activity_74364_ActivityName = {
    Text = "Sổ tay thám tử danh tiếng · Bản tái bản"
  },
  Activity_74364_ActivityPlot = {
    Text = "Một cuốn sổ tay bình thường. \nGhi chép lại những kinh nghiệm làm việc nhiều năm của một thám tử nổi tiếng. \nHy vọng cung cấp một chút cảm hứng cho những người trẻ tuổi mong muốn trở thành thám tử."
  },
  Activity_74364_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại vẫn chỉ có thể tham gia \"Câu lạc bộ May mắn\""
  },
  Activity_74364_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ sự kiện \"Chip quyết định\" qua các chế độ chơi giới hạn \"Truyện đêm trăng\" và \"Phần thưởng thành tựu\". \"Chip quyết định\" có thể được đổi lấy phần thưởng phong phú trong \"Câu lạc bộ May mắn\", bao gồm vòng mệnh SR giới hạn sự kiện \"Roulette Số Phận\", \"Hạt Nhân Sạch Will\", \"Lõi Lưu Minh\", \"Phân mảnh đá hiền\", \"Tinh thể mịn\" và nhiều thứ khác.\n2, Trong thời gian hoạt động, hoàn thành nhiệm vụ \"Phần thưởng thành tựu\" có thể nhận được hình đại diện giới hạn sự kiện \"Tên của chìa khóa bạc: Lắc\", vòng mệnh SR giới hạn sự kiện \"Roulette Số Phận\", bạc tâm và một lượng lớn tiền tệ sự kiện \"Chip quyết định\".\n3, Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Chúc săn bắn vui vẻ!\" sẽ mở miễn phí.\n\n<Title:Thời gian hoạt động>\n1, Từ 9 giờ ngày 22 tháng 9 đến 9 giờ ngày 6 tháng 10(GMT+8), tất cả nội dung sự kiện đều có thể tham gia.\n2, Từ 9 giờ ngày 6 tháng 10 đến 9 giờ ngày 13 tháng 10(GMT+8), chỉ giữ lại \"Câu lạc bộ May mắn\" và \"Phần thưởng thành tựu\", các nội dung khác đã kết thúc và không thể tham gia.\n\n<Title:Truyện đêm trăng>\n1, \"Truyện đêm trăng\" bao gồm 9 màn chơi, mỗi ngày tự động mở 1 màn.\n2, Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thách thức các màn chơi khác nhau ngoài việc nhận được các vật liệu rơi khác nhau, còn sẽ nhận được tiền tệ sự kiện \"Chip quyết định\".\n3, Các màn chơi sự kiện lần này là các màn chơi chiến đấu trực tiếp, sau khi hoàn thành có thể tái hiện! Mỗi lần \"tái hiện\" tiêu tốn \"Menophin\" × 120.\n4, Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n\n<Title:Thêm chip>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu phải ra trận) có thể khiến phần thưởng \"Chip quyết định\" trong nhiệm vụ màn chơi \"Truyện đêm trăng\" nhận được thêm phần thưởng rơi(bao gồm tái hiện), cụ thể như sau:\n· Thể thức tỉnh \"Lắc\": Khởi linh 0/1/2/3 và hơn, tăng thêm 20%/30%/40%/50%\n· Vòng mệnh SSR \"Thời khắc may mắn\": Vị trí chồng 0/1/2/3 và hơn, tăng thêm 20%/30%/40%/50%\n· Vòng mệnh SR \"Roulette Số Phận\": Vị trí chồng 0/1/2/3 và hơn, tăng thêm 20%/30%/40%/50%\n2, Các \"thêm chip\" từ các thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3, Đặc biệt, phần thưởng thách thức lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"thêm chip\".\n\n<Title:Câu lạc bộ May mắn>\n1, \"Câu lạc bộ May mắn\" chỉ mở cửa từ 9 giờ ngày 22 tháng 9 đến 9 giờ ngày 13 tháng 10(GMT+8).\n2, Sau 9 giờ ngày 13 tháng 10(GMT+8), số \"Chip quyết định\" chưa đổi sẽ được thu hồi theo tỷ lệ mỗi cái đổi lấy \"Vé hoa hồng vàng\" × 40, xin Người Giữ Gìn chú ý kiểm tra email.\n\n<Title:Bản ghi đặc nhiệm>\n1, Trong thời gian hoạt động \"Bản ghi đặc nhiệm: Chúc săn bắn vui vẻ!\" sẽ mở miễn phí.\n2, Sau khi kết thúc hoạt động, tiến độ điều tra của \"Bản ghi đặc nhiệm: Chúc săn bắn vui vẻ!\" sẽ được giữ lại, nếu trong thời gian hoạt động chưa mở khóa \"Bản ghi đặc nhiệm: Chúc săn bắn vui vẻ!\", sau khi hoạt động kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" × 7 để mở khóa.\n3, Dù có trong thời gian hoạt động hay không, sau khi hoàn thành \"Bản ghi đặc nhiệm: Chúc săn bắn vui vẻ!\"đều có thể nhận được \"Mật lệnh: Một tiếng súng\".\n\n<Title:Đền bù tái hiện>\n1, Những Người Giữ Gìn đã mở khóa \"Bản ghi đặc nhiệm: Chúc săn bắn vui vẻ!\" trước đó, trong thời gian hoạt động tái hiện lần này sẽ nhận được bồi thường \"Chip quyết định\" × 700.\n2, Những Người Giữ Gìn đã nhận được hình đại diện giới hạn sự kiện \"Tên của chìa khóa bạc: Lắc\" trước đó, khi nhận lại sẽ tự động chuyển thành \"Lời mời của Vô hình giả\" × 1.\n"
  },
  Activity_74364_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_74365_ActivityName = {
    Text = "Chúc săn bắn vui vẻ!"
  },
  Activity_76217_ActivityName = {
    Text = "Hành trình qua thế kỷ khác"
  },
  Activity_76217_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Kỷ Hành Dị Thế\".\n2,\"Kỷ Hành Dị Thế\" mở vĩnh viễn.\n3, Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4, Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Xin Người Giữ Bí Mật cân nhắc chi tiêu hợp lý."
  },
  Activity_76218_ActivityName = {
    Text = "Kỷ Hành Giáng Lâm"
  },
  Activity_76218_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Kỷ Hành Giáng Lâm\".\n2,\"Kỷ Hành Giáng Lâm\" mở vĩnh viễn.\n3, Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4, Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Xin Người Giữ Bí Mật cân nhắc chi tiêu hợp lý."
  },
  Activity_77970_ActivityName = {
    Text = "Thánh Tử·Bạch Dạ"
  },
  Activity_77970_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Thánh Tử·Bạch Dạ\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Pollux để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_77972_ActivityName = {
    Text = "Yêu Trùng Thôi Miên"
  },
  Activity_77972_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Yêu Trùng Thôi Miên\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Clementine để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_77974_ActivityName = {Text = "Hàn Quang"},
  Activity_77974_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Hàn Quang\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Corpusant để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_77977_ActivityName = {
    Text = "Tiên Bạch Tuyết"
  },
  Activity_77977_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Tiên Bạch Tuyết\", người giữ bí mật có thể sử dụng đội hình mặc định của hệ thống bao gồm Caraboo, trải nghiệm màn chơi được chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể thức tỉnh trong biên đội.\n<Title:Phần thưởng hoạt động>\n·Sau khi đạt được thử thách màn chơi lần đầu tiên, có thể nhận phần thưởng thử nghiệm tại giao diện hoạt động."
  },
  Activity_77979_ActivityName = {
    Text = "Chúa Tể Bạo Viêm"
  },
  Activity_77979_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Chúa Tể Bạo Viêm\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Caligula để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_77980_ActivityName = {
    Text = "Mạng Lưới Vĩnh Hằng"
  },
  Activity_77980_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian sự kiện \"Mạng Lưới Vĩnh Hằng\" diễn ra, Người Giữ Gìn có thể sử dụng đội hình hệ thống bao gồm Arachne để trải nghiệm màn chơi chỉ định không giới hạn. \n·Khi trải nghiệm màn chơi sự kiện, không thể điều chỉnh thể thức tỉnh trong đội hình. \n<Title:Phần thưởng sự kiện>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng thử nghiệm trên giao diện sự kiện."
  },
  Activity_77984_ActivityName = {Text = "Họa Sĩ"},
  Activity_77984_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Họa Sĩ\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Pickman để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_78501_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78501_ActivityPlot = {
    Text = "Sau khi mua, \"Hắc Pharaoh\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78502_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78502_ActivityPlot = {
    Text = "Sau khi mua, \"Arachne\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78503_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78503_ActivityPlot = {
    Text = "Sau khi mua, \"Corposant\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78505_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78505_ActivityPlot = {
    Text = "Sau khi mua, \"Clementine\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78506_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78506_ActivityPlot = {
    Text = "Sau khi mua, \"Hắc Pharaoh\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78507_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78507_ActivityPlot = {
    Text = "Sau khi mua, \"Kền Kền\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78508_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78508_ActivityPlot = {
    Text = "Sau khi mua, \"Abhoth\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78509_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78509_ActivityPlot = {
    Text = "Sau khi mua, \"Pollux\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78511_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78511_ActivityPlot = {
    Text = "Sau khi mua, \"Karab\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78513_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78513_ActivityPlot = {
    Text = "Sau khi mua, \"Arachne\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78514_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78514_ActivityPlot = {
    Text = "Sau khi mua, \"Pickman\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78515_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78515_ActivityPlot = {
    Text = "Sau khi mua, \"Pickman\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78516_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78516_ActivityPlot = {
    Text = "Sau khi mua, \"Clementine\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78517_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78517_ActivityPlot = {
    Text = "Sau khi mua, \"Coppersant\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78518_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78518_ActivityPlot = {
    Text = "Sau khi mua, \"Kền Kền\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78519_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78519_ActivityPlot = {
    Text = "Sau khi mua, \"Shantak\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78521_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78521_ActivityPlot = {
    Text = "Sau khi mua, \"Pollux\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78523_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78523_ActivityPlot = {
    Text = "Sau khi mua, \"Abhoth\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78524_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78524_ActivityPlot = {
    Text = "Sau khi mua, \"Rhan-Tegoth\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78525_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78525_ActivityPlot = {
    Text = "Sau khi mua, \"Castor\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78526_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78526_ActivityPlot = {
    Text = "Sau khi mua, \"Caligula\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78531_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78531_ActivityPlot = {
    Text = "Sau khi mua, \"Chim Shantak\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78532_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78532_ActivityPlot = {
    Text = "Sau khi mua, \"Karab\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78533_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78533_ActivityPlot = {
    Text = "Sau khi mua, \"Castor\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78534_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78534_ActivityPlot = {
    Text = "Sau khi mua, \"Lanthigos\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78536_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78536_ActivityPlot = {
    Text = "Sau khi mua, \"Caligula\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78651_ActivityName = {
    Text = "Chia đôi yên bình"
  },
  Activity_78652_ActivityName = {
    Text = "Đa tầng chữa lành·tái hiện"
  },
  Activity_78652_ActivityPlot = {
    Text = "Hysteria, còn được gọi là chứng cuồng loạn, chứng hysteria. \nTrong thời đại của các bạn, nó đồng nghĩa với cái chết. \n\nMay mắn thay, các nhà khoa học và điều tra viên của Misaque cũng đầy nhiệt huyết và quyết tâm: họ nhất quyết vượt qua thử thách này."
  },
  Activity_78652_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Phân tích Nhân cách\""
  },
  Activity_78652_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ sự kiện \"Ghép ký ức\" thông qua các chế độ chơi giới hạn thời gian \"Mã ký ức\",\"Bộ nhớ biên\" và\"Phần thưởng thành tựu\".\"Ghép ký ức\" có thể được sử dụng để mua hàng hóa trong \"Phân tích nhân cách\", bao gồm bánh xe định mệnh SR giới hạn hoạt động \"Định mệnh của Bạc Khô\", Lõi Lưu Minh, Hạt Nhân Sạch Will và nhiều thứ khác.\n2, Trong thời gian hoạt động,\"Bản ghi đặc nhiệm: Chia đôi yên bình\" sẽ được mở khóa miễn phí trong thời gian giới hạn, hoàn thành thành tựu hoạt động còn có thể nhận được hình đại diện giới hạn hoạt động \"Tên của chìa khóa bạc:\" 24 \"\"!\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 21 tháng 4 đến 9:00 ngày 5 tháng 5(GMT+8), tất cả các chế độ chơi đều có thể tham gia.\n2, Từ 9:00 ngày 5 tháng 5 đến 9:00 ngày 12 tháng 5(GMT+8), chỉ có thể tham gia \"Phân tích nhân cách\" và phần thưởng thành tựu.\n\n<Title:Mã ký ức>\n1,\"Mã ký ức\" bao gồm 5 màn chơi, mỗi 2 ngày sẽ tự động mở khóa 1 màn.\n2, Mỗi lần thử thách sẽ tiêu tốn \"Menophin\" × 120, thành công trong thử thách sẽ nhận được tiền tệ sự kiện.\n3, Sau khi hoàn thành màn chơi, sẽ mở khóa chức năng \"Tái hiện\" của màn chơi đó. Xin lưu ý: Khi sử dụng chức năng \"Tái hiện\", sẽ không nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng sự hỗ trợ của hội cựu sinh viên và\"Cảm ứng: Phân li\"để giúp bạn vượt qua dễ dàng hơn.\n\n<Title:Tăng cường lý trí>\n1, Người giữ bí mật có một thể thức tỉnh hoặc bánh xe định mệnh nhất định(không yêu cầu đặt vào đội hình) có thể làm cho phần thưởng nhiệm vụ trong màn chơi \"Mã ký ức\" nhận được \"Ghép ký ức\" rơi thêm, cụ thể như sau:\n·Thể thức tỉnh \"24\":Khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·Bánh xe định mệnh SSR \"Sự phản đòn của cơ thể biến dạng\":Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·Bánh xe định mệnh SR \"Định mệnh của Bạc Khô\":Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n2, Các \"Tăng cường lý trí\" của các thể thức tỉnh hoặc bánh xe định mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thử thách lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"Tăng cường lý trí\".\n\n<Title:Cảm ứng: Phân li>\n1, Người giữ bí mật có thể nhận được \"Trái tim phân chia\" bằng cách hoàn thành các thành tựu hoạt động.\n2, Tiêu tốn \"Trái tim phân chia\", kích hoạt \"Cảm ứng: Phân li\", có thể nhận được các tăng cường sau:\n(1)Giúp Người Giữ Gìn trở nên mạnh mẽ hơn trong các chế độ chơi hoạt động \"Mã ký ức\" và\"Bản ghi đặc nhiệm: Chia đôi yên bình\", thử thách trở nên dễ dàng hơn.\n(2)Cải thiện phần thưởng nhận được sau khi hoàn thành thử thách \"Mã ký ức\".\n(3)Kích hoạt chế độ chơi hoạt động \"Bộ nhớ biên\".\n\n<Title:Bộ nhớ biên>\n1, Sau khi kích hoạt cảm ứng \"Chẩn đoán: Rối loạn phân ly nhân cách\", mỗi giờ tự động nhận 60 \"Ghép ký ức α\", tối đa lưu trữ 25 giờ.\n2, Sau khi kích hoạt cảm ứng \"Cộng hưởng nhận thức\", mỗi giờ tự động nhận 30 \"Ghép ký ức β\", tối đa lưu trữ 25 giờ.\n\n<Title:Bản ghi đặc nhiệm>\n1, Trong thời gian hoạt động,\"Bản ghi đặc nhiệm: Chia đôi yên bình\" có thể được mở khóa miễn phí.\n2, Sau khi hoạt động kết thúc, tiến trình điều tra của \"Bản ghi đặc nhiệm: Chia đôi yên bình\" sẽ được giữ lại, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian hoạt động. Nếu trong thời gian hoạt động chưa mở khóa \"Bản ghi đặc nhiệm: Chia đôi yên bình\", sau khi hoạt động kết thúc vẫn có thể tiêu tốn \"Điểm khởi đầu thực tế\" ×7 để mở khóa.\n3, Bất kể có trong thời gian hoạt động hay không, sau khi hoàn thành \"Bản ghi đặc nhiệm: Chia đôi yên bình\" có thể nhận được \"Mật lệnh: Toàn bộ của cô ấy\".\n\n<Title:Đền bù phục hồi>\n1, Những Người Giữ Gìn đã mở khóa \"Bản ghi đặc nhiệm: Chia đôi yên bình\" trước đó, khi mở khóa lại trong thời gian sự kiện phục hồi này sẽ nhận được \"Ghép ký ức α\" ×700 làm đền bù.\n2, Những Người Giữ Gìn đã nhận được hình đại diện giới hạn hoạt động \"Tên của chìa khóa bạc:\" 24 \"\" trước đó, khi nhận lại sẽ tự động chuyển đổi thành \"Lời mời của Vô hình giả\" ×1.\n3, Những Người Giữ Gìn đã nhận được vật liệu kích hoạt cảm ứng \"Trái tim phân chia\" trước đó, mỗi khi nhận được 1 cái \"Trái tim phân chia\" thừa sẽ tự động chuyển đổi thành \"Vé hoa hồng vàng\" ×5000.\n"
  },
  Activity_78652_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_78722_ActivityName = {
    Text = "Ám Triều Trùng Minh·Đặt Mua Giới Hạn Thời Gian"
  },
  Activity_78722_ActivityTips = {
    Text = "<Title: Ám Triều Trùng Minh·Mua Trước Giới Hạn>\n·Sự kiện mua trước giới hạn lần này bao gồm 8 gói quà, trong đó gói quà đầu tiên có thể nhận miễn phí trực tiếp, gói quà thứ 2-8 cần mua \"Ám Triều Trùng Minh·Mua Trước Giới Hạn\" mới có thể nhận.\n·Sau khi mua \"Ám Triều Trùng Minh·Mua Trước Giới Hạn\" có thể nhận ngay phần thưởng gói quà thứ 2; các gói quà tiếp theo cần đợi một khoảng thời gian nhất định mới có thể nhận.\n·\"Ám Triều Trùng Minh·Mua Trước Giới Hạn\" có giới hạn thời gian mua, quá hạn sẽ không thể mua được nữa. Xin Người Giữ Bí Mật cân nhắc mua trước 9:00 ngày 7 tháng 4."
  },
  Activity_78776_ActivityName = {
    Text = "Thần Mẫu Hải Tự"
  },
  Activity_78776_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Thần Mẫu Hải Tự\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Đản Vọng·Murphy để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_78777_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_78777_ActivityPlot = {
    Text = "Sau khi mua, \"Đản Vọng·Murphy\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_78778_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_78778_ActivityPlot = {
    Text = "Sau khi mua, \"Đản Vọng·Murphy\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_78790_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_78791_ActivityName = {
    Text = "Khi tuyết sơn tan chảy · Phiên bản tái hiện"
  },
  Activity_78791_ActivityPlot = {
    Text = "Elworth luôn phủ đầy băng tuyết, giống như lòng căm hận của cô ấy. \nKhi tương lai và quá khứ chạm tay vào nhau, chiến binh sẽ giương cao thanh kiếm, lao tới trả thù số phận. \nKhi cô ấy đối mặt với những con sóng đen, bạn chính là biểu tượng dẫn lối của cô ấy."
  },
  Activity_78791_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Hàm Núi Khổng Lồ\""
  },
  Activity_78791_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập ba loại \"bông hoa\" thông qua các trò chơi giới hạn \"Sự tham vọng của thú vật\" và \"Phần thưởng thành tựu\". \"Bông hoa\" có thể được sử dụng để trao đổi trong \"Miệng Núi Khổng Lồ\"để nhận phần thưởng đồ vật, bao gồm vòng mệnh SR giới hạn hoạt động \"Đợi đến khi tuyết sơn tan\", \"Hạt Nhân Sạch Will\", \"Lõi Lưu Minh\", \"Phân mảnh đá hiền\", \"Tinh thể mịn\", v. v.\n2, Trong thời gian hoạt động, \"Bản ghi đặc nhiệm: Người trở về của Elworth\" sẽ được mở miễn phí.\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 19 tháng 5 đến 9:00 ngày 2 tháng 6(GMT+8), tất cả nội dung hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 2 tháng 6 đến 9:00 ngày 9 tháng 6(GMT+8), chỉ giữ lại \"Miệng Núi Khổng Lồ\" và \"Phần thưởng thành tựu\", các nội dung khác sẽ không còn tham gia được.\n\n<Title:Sự tham vọng của thú vật>\n1, \"Sự tham vọng của thú vật\" bao gồm 5 cấp độ, mỗi 2 ngày sẽ tự động mở 1 cấp độ.\n2, Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thách thức thành công sẽ nhận được tiền tệ hoạt động \"Bông hoa đóng băng\", \"Búp hoa sương bạc\" và \"Bông hướng dương non\".\n3, Sau khi hoàn thành cấp độ, sẽ mở khóa chức năng \"Tái hiện\" của cấp độ đó. Xin lưu ý: Khi sử dụng chức năng \"Tái hiện\", sẽ không nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng sự trợ giúp của hội cựu sinh viên và \"Cảm ứng: Tiêu thụ đồi núi\"để giúp bạn dễ dàng vượt qua.\n5, Vào ngày thứ 2 sau khi mở khóa cấp độ, sẽ mở khóa độ khó điên cuồng của cấp độ đó. Hoàn thành lần đầu độ khó điên cuồng sẽ nhận được phần thưởng tiền tệ hoạt động phong phú.\n6, Xin lưu ý: Thách thức độ khó điên cuồng không tiêu tốn Menophin, không thể tái hiện, và sau lần đầu hoàn thành, thách thức lặp lại sẽ không nhận được phần thưởng tiền tệ hoạt động nữa.\n\n<Title:Tăng cường bông hoa>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu xuất trận) có thể khiến phần thưởng nhiệm vụ trong cấp độ \"Sự tham vọng của thú vật\" của \"Bông hoa đóng băng\", \"Búp hoa sương bạc\" và \"Bông hướng dương non\" nhận được tăng thêm lượng rơi(bao gồm tái hiện), cụ thể như sau:\n· Thể thức tỉnh \"Dây máu·Hiro\": Khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n· Vòng mệnh SSR \"Chìm trong màu đỏ thẫm\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n· Vòng mệnh SR \"Đợi đến khi tuyết sơn tan\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%\n2, Tăng cường \"bông hoa\" từ các thể thức tỉnh hoặc vòng mệnh khác sẽ được tính theo cách cộng dồn.\n3, Đặc biệt, phần thưởng thách thức lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"tăng cường bông hoa\".\n\n<Title:Cảm ứng: Tiêu thụ đồi núi>\n1, Người giữ bí mật có thể nhận \"Trái Tim Tiêu Thụ\" bằng cách hoàn thành thành tựu hoạt động.\n2, Tiêu tốn \"Trái Tim Tiêu Thụ\", kích hoạt \"Cảm ứng: Tiêu thụ đồi núi\", có thể giúp Người Giữ Gìn trở nên mạnh mẽ hơn trong trò chơi hoạt động \"Sự tham vọng của thú vật\", thách thức dễ dàng hơn.\n\n<Title:Miệng Núi Khổng Lồ>\n1, \"Miệng Núi Khổng Lồ\" có tổng cộng ba cửa hàng trao đổi, thời gian mở như sau:\n· \"Tham vọng nuốt chửng\": Mở vào 9 giờ ngày 19 tháng 5.\n· \"Ý chí báo thù\": Mở vào 9 giờ ngày 21 tháng 5.\n· \"Hy vọng tái sinh\": Mở vào 9 giờ ngày 23 tháng 5.\n2, Mỗi lần trao đổi sẽ tiêu tốn 750 \"Bông hoa đóng băng\"/\"Búp hoa sương bạc\"/\"Bông hướng dương non\", ngẫu nhiên nhận được năm phần thưởng trong cửa hàng trao đổi.\n3, Phần thưởng vật phẩm trong mỗi cửa hàng trao đổi được chia thành \"vật phẩm đặc biệt\" và \"vật phẩm bình thường\", khi đặt lại có thể làm số lượng còn lại của phần thưởng vật phẩm đặc biệt trở lại giới hạn, quy tắc cụ thể như sau:\n(1) Hai lần đặt lại đầu tiên: Khi \"vật phẩm đặc biệt\" không còn số lượng còn lại, Người Giữ Gìn có thể chọn đặt lại, sau khi đặt lại sẽ làm số lượng còn lại của \"vật phẩm đặc biệt\" và \"vật phẩm bình thường\" trở lại giới hạn; cũng có thể chọn tiếp tục trao đổi, khi \"vật phẩm bình thường\" cũng không còn số lượng còn lại, phải tiến hành đặt lại mới có thể tiếp tục trao đổi.\n(2) Từ lần đặt lại thứ 3 trở đi: Khi \"vật phẩm bình thường\" không còn số lượng còn lại mới có thể tiến hành đặt lại, đặt lại sẽ làm số lượng còn lại của \"vật phẩm bình thường\" trở lại giới hạn, \"vật phẩm đặc biệt\" sẽ không còn được đặt lại nữa.\n4, Sau 9:00 ngày 9 tháng 6(GMT+8), số \"bông hoa\" chưa trao đổi sẽ được thu hồi theo tỷ lệ mỗi \"đổi lấy vé hoa hồng vàng\" × 40, xin Người Giữ Gìn chú ý kiểm tra email.\n\n<Title:Bản ghi đặc nhiệm>\n1, Trong thời gian hoạt động \"Bản ghi đặc nhiệm: Người trở về của Elworth\" sẽ được mở miễn phí. Sau khi hoàn thành \"Bản ghi đặc nhiệm: Người trở về của Elworth\", có thể nhận phần thưởng vòng mệnh SR giới hạn hoạt động \"Đợi đến khi tuyết sơn tan\" trong phần thưởng thành tựu, phần thưởng thành tựu chỉ mở trong thời gian hoạt động, sau khi hoạt động kết thúc sẽ không thể hoàn thành và nhận được.\n2, Sau khi kết thúc hoạt động, tiến độ điều tra của \"Bản ghi đặc nhiệm: Người trở về của Elworth\" sẽ được giữ lại, nếu trong thời gian hoạt động chưa mở khóa \"Bản ghi đặc nhiệm: Người trở về của Elworth\", sau khi hoạt động kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" × 7 để mở khóa.\n3, Bất kể có trong thời gian hoạt động hay không, sau khi hoàn thành \"Bản ghi đặc nhiệm: Người trở về của Elworth\"đều có thể nhận \"Mật lệnh: Sự giác ngộ của những ngọn núi\"."
  },
  Activity_78791_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_79851_ActivityName = {
    Text = "Ngân Huy Khởi Trình·Đặc Điển Đầu Tiên"
  },
  Activity_79851_ActivityPlot = {
    Text = "Ánh huy hoàng bạc gửi lời chúc phúc chân thành đến hành trình của mỗi Người Giữ Bí Mật mới. Nguyện Chìa Khóa Bạc dẫn lối phía trước.\n*Sau khi mua có thể sử dụng tại \"Vật Tư-Vật Phẩm Tiêu Hao\"."
  },
  Activity_80163_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Siêu Chiều"
  },
  Activity_80163_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Siêu Chiều\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_80164_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Huyết Nhục"
  },
  Activity_80164_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Huyết Nhục\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_80165_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Biển Sâu"
  },
  Activity_80165_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Biển Sâu\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_80166_ActivityName = {
    Text = "Bệnh Nhân Phân Liệt·Hỗn Loạn"
  },
  Activity_80166_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bệnh Nhân Phân Liệt·Hỗn Loạn\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"24\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_80167_ActivityName = {
    Text = "Kẻ Đoạt Hồn"
  },
  Activity_80167_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Kẻ Đoạt Hồn\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Huyết Liên·Shilo để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_80311_ActivityName = {
    Text = "Hồi Tưởng Hành Trình Hiến Lễ·Tinh Thần Thiên II"
  },
  Activity_80311_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_80312_ActivityName = {
    Text = "Hành trình Điều dưỡng"
  },
  Activity_80312_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Kỷ Hành Liệu Dưỡng\".\n2,\"Kỷ Hành Liệu Dưỡng\" mở vĩnh viễn.\n3, Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4, Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Xin Người Giữ Bí Mật cân nhắc chi tiêu hợp lý."
  },
  Activity_81019_ActivityName = {
    Text = "Hành Trình Kỳ Diệu Của Việc Dọn Dẹp"
  },
  Activity_81019_ActivityPlot = {
    Text = "Ai đang lướt qua giấc mơ của Kadath, dọn dẹp rác cho chủ nhân?\nLà Karen~ Là Karen!\nDọn dẹp phân rã~ Thông gió mơ~ Khử trùng chiều không gian~ Làm sạch mọi thứ~\nDù sao thì trong lĩnh vực dọn dẹp, Karen tôi là chuyên gia mà!\nChủ nhân có muốn thử không! Karen sẽ dạy không gì giấu diếm cho chủ nhân!"
  },
  Activity_81019_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1, Trong thời gian sự kiện, người giữ gìn có thể tham gia \"Tiến trình quét dọn\" và nhận \"Công cụ quét dọn\".\n2, Khi tích lũy đủ lượng \"Công cụ quét dọn\", có thể nhận các phần thưởng phong phú trong \"Trợ cấp quét dọn\", bao gồm ảnh đại diện giới hạn sự kiện \"Bậc thầy dọn dẹp\", bạc, lõi thuần khiết, mảnh vỡ đá hiền tài, v. v.\n\n<Title: Tiến trình quét dọn>\n1,\"Tiến trình quét dọn\" bao gồm nhiều loại nhiệm vụ quét dọn khác nhau, người giữ gìn có thể hoàn thành nhiệm vụ quét dọn để nhận \"Công cụ quét dọn\", sau khi hoàn thành tất cả các loại nhiệm vụ quét dọn mỗi ngày sẽ nhận được một phần thưởng bổ sung!\n2, Trong thời gian sự kiện, mỗi lần đầu tiên hoàn thành một loại nhiệm vụ quét dọn sẽ phát sóng cốt truyện ẩn.\n3,\"Tiến trình quét dọn\" sẽ được làm mới và đặt lại vào 9:00 hàng ngày(GMT+8) trong thời gian sự kiện.\n\n<Title: Trợ cấp quét dọn>\n1, Người giữ gìn tích lũy \"Công cụ quét dọn\" sẽ nhận được phần thưởng tương ứng, cứ mỗi 1000 \"Công cụ quét dọn\" sẽ nhận được phần thưởng hàng hóa phong phú, khi tích lũy đạt 10000 \"Công cụ quét dọn\" sẽ nhận được ảnh đại diện độc quyền cho cuộc hành trình quét dọn \"Bậc thầy dọn dẹp\".\n\n<Title:Lời cảm ơn từ Karen>\nTrong thời gian sự kiện, có thể đăng ký tại \"Lời cảm ơn từ Karen\"để nhận những món quà mà Karen đã chuẩn bị cho người giữ gìn!\n\n<Title:Thời gian sự kiện>\nSự kiện này chỉ mở cửa từ 9:00 ngày 28 tháng 4 đến 9:00 ngày 12 tháng 5(GMT+8), sau 9:00 ngày 12 tháng 5(GMT+8) sự kiện sẽ kết thúc, xin các người giữ gìn nhớ nhận thưởng trong \"Trợ cấp quét dọn\"!"
  },
  Activity_81019_BannerText = {
    Text = "Sự kiện đặc biệt đã bắt đầu!"
  },
  Activity_81178_ActivityName = {
    Text = "Trong cơn mưa bão, lay động"
  },
  Activity_81178_ActivityPlot = {
    Text = "Cơn mưa ào ạt đổ xuống từ bầu trời ảm đạm, làm cho mặt biển vang lên âm thanh đập vỡ.\nNhững tia điện không thương tiếc gầm thét, tuyên bố sự xuất hiện khủng khiếp không biên giới dưới mặt biển.\nNautilus rực rỡ như một em bé đang tập đi, yếu ớt lắc lư trong những đợt sóng cuồng loạn.\nKhông ai biết số phận của mình sẽ như thế nào, cũng như con người chỉ có thể nhận thức được sự nhỏ bé của mình khi biển cả đầy biến động thể hiện cơn giận dữ của nó."
  },
  Activity_81178_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện chỉ có thể tham gia \"Kho báu của thủy thủ\""
  },
  Activity_81178_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\nTrong thời gian sự kiện, Người Giữ Gìn có thể thu thập tiền tệ sự kiện \"Cờ tín hiệu\" thông qua lối chơi giới hạn thời gian \"Mất tích trong đại dương sâu thẳm\" và \"Phần thưởng thành tựu\". \"Cờ tín hiệu\" có thể được đổi thưởng trong \"Báu vật của thuyền viên\", bao gồm SSR độc quyền của sự kiện vòng mệnh \"Hoa tiêu trên biển\", Lõi Lưu Minh, Hạt Nhân Sạch Will, Phân mảnh đá hiền, Tinh thể mịn, v.v...\n\n<Title:Mất tích trong đại dương sâu thẳm>\n1, \"Mất tích trong đại dương sâu thẳm\" bao gồm 9 màn chơi không cần khám phá, trực tiếp chiến đấu sẽ được mở mỗi ngày 1 màn.\n2, Mỗi lần thách đấu sẽ tiêu hao \"Menophin\"× 120, khi thách đấu thành công sẽ nhận được nguyên liệu đào tạo và tiền tệ sự kiện.\n3, Sau khi hoàn thành màn chơi, sẽ mở khóa chức năng \"Tái hiện\" của màn đó. Xin lưu ý: Khi sử dụng chức năng \"Tái hiện\", sẽ không nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng sự hỗ trợ của hội cựu sinh viên để giúp bạn dễ dàng hoàn thành màn chơi.\n\n<Title:Hiệu ứng tăng cường Cờ tín hiệu>\n1, Khi Người Giữ Gìn sở hữu các Thể thức tỉnh hoặc vòng mệnh cụ thể (không yêu cầu đội hình xuất chiến), phần thưởng \"Cờ tín hiệu\" trong phần nhiệm vụ màn chơi của \"Mất tích trong đại dương sâu thẳm\" sẽ nhận được tăng cường rơi thêm (bao gồm cả tái hiện), cụ thể như sau:\n· Thể thức tỉnh \"Crépésant\": khởi linh 0/1/2/3 trở lên, tăng cường 20%/30%/40%/50%.\n· SSR vòng mệnh \"Thánh hỏa dẫn lối\": Vị trí chồng 0/1/2/3 trở lên, tăng cường 20%/30%/40%/50%.\n· SR vòng mệnh \"Hoa tiêu trên biển\": Vị trí chồng 0/1/2/3 trở lên, tăng cường 20%/30%/40%/50%.\n2, Hiệu ứng tăng cường \"Cờ tín hiệu\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính cộng dồn.\n3, Đặc biệt, phần thưởng thử thách lần đầu trong độ khó điên cuồng sẽ không bị ảnh hưởng bởi các tăng cường trên.\n\n<Title:Báu vật của thuyền viên>\n1, Mỗi lần \"Giao cờ\" sẽ tiêu tốn 750 \"Cờ tín hiệu\", nhận ngẫu nhiên năm vật phẩm từ \"Báu vật của thuyền viên\".\n2, Vật phẩm trong \"Báu vật của thuyền viên\" được chia thành hai loại \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\". Khi làm mới, lượng vật phẩm đặc biệt còn lại sẽ được đặt lại tới giới hạn tối đa, các quy tắc cụ thể như sau:\n(1)5 lần làm mới đầu tiên: Trường hợp không còn lượng \"Đặc biệt vật phẩm\", Người Giữ Gìn có thể chọn làm mới. Sau khi làm mới, số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" sẽ được đặt lại tới giới hạn tối đa; Ngoài ra, có thể tiếp tục trao đổi. Khi không còn lượng \"Vật phẩm bình thường\" cũng như \"Đặc biệt vật phẩm\", sẽ phải làm mới để tiếp tục trao đổi.\n(2)Lần làm mới từ lần thứ 6 trở đi: Khi không còn lượng \"Vật phẩm bình thường\", mới có thể làm mới. Khi làm mới, số lượng còn lại của \"Vật phẩm bình thường\" sẽ được đặt lại tới giới hạn tối đa, \"Đặc biệt vật phẩm\" sẽ không được đặt lại.\n\n<Title:Thời gian sự kiện>\n1, Từ ngày 5 tháng 5 lúc 9:00 đến ngày 19 tháng 5 lúc 9:00 (GMT+8), có thể tham gia tất cả nội dung đã nêu trong phần giới thiệu sự kiện.\n2, Từ ngày 19 tháng 5 lúc 9:00 đến ngày 26 tháng 5 lúc 9:00 (GMT+8), chỉ giữ lại \"Báu vật của thuyền viên\" và \"Phần thưởng thành tựu\", tất cả nội dung khác đã kết thúc và không thể tham gia.\n3, Sau ngày 26 tháng 5 lúc 9:00 (GMT+8), \"Cờ tín hiệu\" còn lại chưa được đổi sẽ được thu hồi theo tỷ lệ mỗi cái đổi thành \"Vé hoa hồng vàng\"× 40. Vui lòng Người Giữ Gìn chú ý kiểm tra hộp thư."
  },
  Activity_81178_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_81179_ActivityName = {
    Text = "Cuối cùng dẫn đường"
  },
  Activity_81771_ActivityName = {
    Text = "Nhìn chằm chằm vào bóng tối của vùng đất thần thánh"
  },
  Activity_81771_ActivityPlot = {
    Text = "Không người nào thấy được ánh sáng thánh của Vùng đất thần thánh, nhưng từ sự thật bất ngờ bị rò rỉ, mọi người có thể cảm nhận được bóng tối của Vùng đất thần thánh.\nNó ở đó, luôn ở đó, và vô số tín đồ sẽ biến nó thành hiện thực.\nDù phải phạm phải tội lỗi sâu sắc như thế nào để đổi lấy."
  },
  Activity_81771_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc"
  },
  Activity_81771_ActivityTips = {
    Text = "<Title: Dòng triều biến động>\n·\"Dòng triều biến động\" bao gồm 7 màn chơi, 3 màn đầu tiên sẽ được mở vào ngày đầu tiên của sự kiện, sau đó mỗi 3 ngày sẽ mở 1 màn. Mỗi màn chơi đều có phần thưởng phong phú khác nhau!\n·Mỗi loại \"Dòng triều biến động\"đều có rất nhiều cụm, mỗi khi một loại cụm nào đó bị bất kỳ Người Giữ Gìn nào đó thách thức thành công, số lượng cụm của loại \"Dòng triều biến động\"đó sẽ giảm đi 1, khi tất cả các cụm của loại Dòng triều biến động đó bị tiêu diệt, màn chơi tương ứng sẽ bị đóng lại và không thể thách thức lại.\n·Mỗi Người Giữ Gìn có thể đánh bại tối đa 20 lần cụm \"Dòng triều biến động\" mỗi ngày, số lần sẽ được đặt lại vào lúc 9:00 hàng ngày(GMT+8) trong suốt thời gian sự kiện.\n·Mỗi màn chơi sẽ cung cấp các di vật khác nhau, sẽ mang đến cho bạn sức mạnh bổ sung mạnh mẽ.\n·Tất cả các màn chơi đều phải chọn trợ chiến, trong suốt sự kiện, mỗi Người Giữ Gìn có quan hệ theo dõi lẫn nhau chỉ có thể cung cấp trợ chiến cho bạn một lần.\n·Người giữ bí mật cần hoàn thành ít nhất điều tra hành động 2-9 mới có thể tham gia sự kiện này.\n\n<Title: Bồi thường cấp độ>\n·Trong \"Nhìn lén bóng tối của Thần Quốc: Dòng triều biến động\" có cơ chế bồi thường cấp độ, để các Người Giữ Gìn có thể cùng nhau chống lại sự xâm lược!\nQuy tắc bồi thường cấp độ như sau:\n ·Trong đội điều tra, các thể thức tỉnh có cấp độ dưới 60 sẽ được bồi thường lên đến 60 trong thử thách này.\n·Trong đội điều tra, các thể thức tỉnh có cấp độ kỹ năng dưới 5 sẽ được bồi thường lên đến 5 trong thử thách này.\n·Trong đội điều tra, các thể thức tỉnh có\"Điềm báo điên loạn\" dưới 6 sẽ được bồi thường lên đến 6 trong thử thách này.\n·Trong đội điều tra, các thể thức tỉnh có\"Khả năng thích ứng hình thái linh hồn\" dưới 5 sẽ được bồi thường lên đến 5 trong thử thách này.\n ·Nếu Người Giữ Gìn có cấp độ dưới 60, trong thử thách này sẽ được bồi thường lên đến 60.\n\n<Title:Nhiệm vụ giới hạn thời gian>\n·Trong thời gian sự kiện, tích lũy đánh bại 30 lần Dòng triều biến động sẽ hoàn thành nhiệm vụ giới hạn thời gian, nhận được \"Phiếu Vẽ Hình Ảnh Phantu đơn giản(giai đoạn 1)\" ×1!\n·Từ 9:00 ngày 26 tháng 5 đến 9:00 ngày 9 tháng 6(GMT+8), có thể sử dụng \"Phiếu Vẽ Hình Ảnh Phantu đơn giản(giai đoạn 1)\"để đổi lấy trang phục huyền ảo đơn giản tại \"Cửa hàng: Đặt hàng quần áo huyền ảo\".\n·Thêm cách để có được \"Phiếu Vẽ Hình Ảnh Phantu đơn giản(giai đoạn 1)\" có thể tìm hiểu trong cộng đồng và thông báo."
  },
  Activity_81771_BannerText = {
    Text = "Sự kiện đặc biệt đã bắt đầu!"
  },
  Activity_83305_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83306_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83307_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83308_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83309_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83310_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83311_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83312_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83313_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83314_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83315_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83316_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83317_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83318_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83319_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83320_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83321_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83322_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83323_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83324_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83325_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83326_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83327_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83328_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83329_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83330_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83331_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83332_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83333_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83334_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83335_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83336_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83337_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_83338_ActivityName = {
    Text = "Vực Sâu Dung Thực"
  },
  Activity_84175_ActivityName = {
    Text = "Hành trình Phục luật"
  },
  Activity_84175_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1. Sau khi người giữ bí mật hoàn thành các nhiệm vụ kỷ hành chỉ định, có thể nhận thưởng trong \"Hành trình Phục luật\".\n2. Nhiệm vụ được chia thành nhiều nhóm, mỗi ngày mở khóa một nhóm sau khi sự kiện mở.\n3. Sau khi mở khóa \"Hành trình Phục luật\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4. Lưu ý: \"Hành trình Phục luật\" mở khóa trong sự kiện này chỉ có hiệu lực trong sự kiện này. Người giữ bí mật vui lòng cân nhắc chi tiêu hợp lý."
  },
  Activity_84176_ActivityName = {
    Text = "Hành trình Thời gian"
  },
  Activity_84176_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1. Sau khi người giữ bí mật hoàn thành các nhiệm vụ kỷ hành chỉ định, có thể nhận thưởng trong \"Hành trình Thời gian\".\n2. Nhiệm vụ được chia thành nhiều nhóm, mỗi ngày mở khóa một nhóm sau khi sự kiện mở.\n3. Sau khi mở khóa \"Hành trình Thời gian\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4. Lưu ý: \"Hành trình Thời gian\" mở khóa trong sự kiện này chỉ có hiệu lực trong sự kiện này. Người giữ bí mật vui lòng cân nhắc chi tiêu hợp lý."
  },
  Activity_89008_ActivityName = {
    Text = "Sự Theo Đuổi Xuyên Chiều Không Gian"
  },
  Activity_89008_ActivityPlot = {
    Text = "Cô ấy đã xuyên qua vô số chiều không gian, vô số thế giới, trải qua vô số hy vọng và tuyệt vọng, nhưng cô ấy sẽ không dừng bước. Bởi vì, cô ấy biết rõ đích đến của mình — nơi có bạn."
  },
  Activity_89008_ActivityTips = {
    Text = "<Title:Giới thiệu>\n1, Trong thời gian hoạt động, Thủ Mật Nhân mỗi ngày sau khi đăng nhập có thể nhận phần thưởng điểm danh trong ngày tại \"Sự Theo Đuổi Xuyên Chiều Không Gian\".\n2, Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Thủ Mật Nhân, phần thưởng điểm danh trong ngày sẽ được làm mới lúc 9 giờ(GMT+8).\n\n<Title:Nhiệm vụ giới hạn thời gian>\n·Trong thời gian hoạt động, đăng nhập tích lũy 7 ngày là có thể hoàn thành nhiệm vụ giới hạn thời gian, nhận được \"Phiếu Vẽ Hình Huyễn Y Đơn Giản(Kỳ 1)\" ×1！\n·Trong khoảng thời gian từ 9:00 ngày 26 tháng 5 - 9:00 ngày 9 tháng 6(GMT+8), có thể sử dụng \"Phiếu Vẽ Hình Huyễn Y Đơn Giản(Kỳ 1)\" tại \"Cửa hàng:Đặt Huyễn Y\"để đổi Huyễn Y đơn giản.\n·Để biết thêm cách nhận \"Phiếu Vẽ Hình Huyễn Y Đơn Giản(Kỳ 1)\", vui lòng xem tại cộng đồng và thông báo."
  },
  Activity_89008_BannerText = {
    Text = "Điểm danh nhận thật nhiều Vô Cấu Chi Tâm"
  },
  Activity_89576_ActivityName = {
    Text = "Nguyện Hy Vọng Lại Nảy Mầm"
  },
  Activity_89576_ActivityPlot = {
    Text = "Đăng nhập hàng ngày có thể nhận Mệnh Luân SSR kỷ niệm giới hạn \"Tái Sinh Nơi Yên Thổ\", tổng cộng có thể nhận 16 cái！"
  },
  Activity_89576_ActivityTips = {
    Text = "<Title:Giới thiệu>\nThế giới đang sụp đổ. Trong một thế giới như vậy, tuyệt vọng là thường tình, đau khổ là thường tình. Tôi phải quen với điều đó. Nhưng mà... vẫn có hơi ấm ẩn náu trong trái tim tôi, chờ đợi bùng phát.\n\n<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động, Thủ Mật Nhân mỗi ngày sau khi đăng nhập có thể nhận Mệnh Luân SSR kỷ niệm giới hạn \"Tái Sinh Nơi Yên Thổ\" trong \"Nguyện Hy Vọng Lại Nảy Mầm\", tổng cộng có thể nhận 16 lần.\n·Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Thủ Mật Nhân, phần thưởng đăng nhập trong ngày sẽ được làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_89576_BannerText = {
    Text = "Nhận miễn phí Mệnh Luân SSR giới hạn"
  },
  Activity_89729_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_89730_ActivityName = {
    Text = "Tù nhân gương"
  },
  Activity_89730_ActivityPlot = {
    Text = "Chim bay à chim bay, tại sao chân bạn có xích bị gãy? \nChim bay à chim bay, tại sao bạn đơn độc hót trên không trung? \nVượt qua gai góc, trốn thoát khỏi cũi, bạn dang đôi cánh bay qua những cồn cát vàng rộng lớn, chỉ là tiếng hót buồn thương của bạn không từng ngừng lại. Ai mới là bạn đồng hành trung thành mà bạn đang tìm kiếm? Nơi nào mới là quê hương thực sự mà bạn đang tìm?"
  },
  Activity_89730_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện tại chỉ có thể tham gia \"Nguyện vọng tri thức\""
  },
  Activity_89730_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1. Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ sự kiện \"Sách về sự thông minh\",\"Sách số học\",\"Sách văn học\" thông qua các chế độ chơi giới hạn \"Nhảy qua bầu trời xanh\",\"Chuyến du lịch trong mơ\" và\"Phần thưởng thành tựu\".\"Sách về sự thông minh\",\"Sách số học\",\"Sách văn học\" có thể được sử dụng để mua hàng hóa trong \"Khát vọng tri thức\", bao gồm vòng mệnh SR giới hạn sự kiện \"Lông vũ cô độc\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v. v.\n2. Trong thời gian hoạt động,\"Thế giới Mộng Ảo: Sau đường chân trời·Trên\" sẽ được mở khóa miễn phí trong thời gian có hạn, hoàn thành thành tựu sự kiện cũng có thể nhận được biểu tượng giới hạn sự kiện \"Tên của chìa khóa bạc: Cas-tơ-lơ\"!\n\n<Title:Thời gian hoạt động>\n1. Từ 9:00 ngày 2 tháng 6 đến 9:00 ngày 16 tháng 6(GMT+8), tất cả các chế độ chơi sự kiện đều có thể tham gia.\n2. Từ 9:00 ngày 16 tháng 6 đến 9:00 ngày 23 tháng 6(GMT+8), chỉ có thể tham gia \"Khát vọng tri thức\" và phần thưởng thành tựu.\n\n<Title:Nhảy qua bầu trời xanh>\n1.\"Nhảy qua bầu trời xanh\" bao gồm 7 màn chơi, mỗi ngày sẽ tự động mở khóa 1 màn.\n2. Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thách thức thành công sẽ nhận được tiền tệ sự kiện.\n3. Sau khi hoàn thành màn chơi, chức năng \"Tái hiện\" của màn chơi đó sẽ được mở khóa. Xin lưu ý: Khi sử dụng chức năng \"Tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4. Có thể sử dụng sự hỗ trợ của hội cựu học sinh để giúp bạn dễ dàng vượt qua màn chơi.\n\n<Title:Khát vọng tri thức>\n \"Khát vọng tri thức\" có tổng cộng ba cửa hàng, thời gian mở khóa như sau:\n·\"Khóa học tự chọn chung\": Mở vào 9 giờ ngày 2 tháng 6.\n·\"Khóa học khoa học tự chọn\": Mở vào 9 giờ ngày 4 tháng 6.\n·\"Khóa học văn học tự chọn\": Mở vào 9 giờ ngày 6 tháng 6.\nTrong cửa hàng có thể chọn hàng hóa để thực hiện mua sắm trực tiếp.\n\n<Title:Hoạt động tăng cường>\n1. Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh cụ thể(không yêu cầu phải ra trận) có thể làm cho phần thưởng nhiệm vụ trong \"Nhảy qua bầu trời xanh\" bao gồm \"Sách về sự thông minh\",\"Sách số học\",\"Sách văn học\" nhận được thêm phần thưởng rơi, cụ thể như sau:\n·Thể thức tỉnh \"Cas-tơ-lơ\": Khởi linh 0/1/2/3 trở lên, sẽ nhận được tăng cường 20%/30%/40%/50%.\n·Vòng mệnh SSR \"Tự do không thể chịu đựng nổi\": Vị trí chồng 0/1/2/3 trở lên, sẽ nhận được tăng cường 20%/30%/40%/50%.\n·Vòng mệnh SR \"Lông vũ cô độc\": Vị trí chồng 0/1/2/3 trở lên, sẽ nhận được tăng cường 20%/30%/40%/50%.\n2. Các \"Hoạt động tăng cường\" của các thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3. Đặc biệt, phần thưởng thách thức lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"Hoạt động tăng cường\".\n\n<Title:Chuyến du lịch trong mơ>\n1. Mỗi giờ tự động nhận 60 \"Sách về sự thông minh\", tối đa lưu trữ 25 giờ.\n\n<Title:Thế giới Mộng Ảo>\n1. Trong thời gian hoạt động,\"Thế giới Mộng Ảo: Sau đường chân trời·Trên\" có thể mở khóa miễn phí.\n2. Sau khi kết thúc hoạt động, tiến độ điều tra của \"Thế giới Mộng Ảo: Sau đường chân trời·Trên\" sẽ được giữ lại, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian hoạt động. Nếu trong thời gian hoạt động không mở khóa \"Thế giới Mộng Ảo: Sau đường chân trời·Trên\", sau khi kết thúc hoạt động vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" ×7 để mở khóa.\n3. Bất kể có trong thời gian hoạt động hay không, sau khi hoàn thành \"Thế giới Mộng Ảo: Sau đường chân trời·Trên\" sẽ nhận được \"Mật lệnh: Sự sai lệch của số phận\"."
  },
  Activity_89730_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_89899_ActivityName = {
    Text = "May Huyễn Y"
  },
  Activity_89899_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1, Trong thời gian sự kiện, Người Giữ Bí Mật có thể sử dụng \"Kính Đơn Huyễn Thị\"để rút thưởng. Số lượng \"Kính Đơn Huyễn Thị\" cần thiết cho mỗi lần rút sẽ tăng lên.\n2, Huyễn Y Ngân Xu có cơ hội nhận được từ lần rút thứ 5. Hoàn thành 10 lần rút chắc chắn nhận được Huyễn Y Ngân Xu kỳ hiện tại.\n3, Sau khi sự kiện kết thúc, nếu còn dư\"Kính Đơn Huyễn Thị\" sẽ tự động chuyển đổi thành Nguyên Dịch."
  },
  Activity_89899_BannerText = {
    Text = "Sự kiện rút thưởng giới hạn thời gian khai mở!"
  },
  Activity_90052_ActivityName = {
    Text = "Bộ Não Mục Rữa"
  },
  Activity_90052_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Bộ Não Mục Rữa\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm \"Dung Hủy·Doll\"để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_90493_ActivityName = {
    Text = "Thực Chiến Giáo Học"
  },
  Activity_90493_ActivityTips = {
    Text = "Quy tắc sự kiện:\n1, Người Giữ Bí Mật có thể học và luyện tập nội dung chiến đấu liên quan trong màn chơi tương ứng.\n2, Khi Người Giữ Bí Mật vượt ải màn chơi Hướng Dẫn Thực Chiến tương ứng, có thể nhận thưởng trong \"Hướng Dẫn Thực Chiến\"."
  },
  Activity_90861_ActivityName = {
    Text = "Mệnh Đồ Liên Hợp"
  },
  Activity_90861_ActivityTips = {
    Text = "<Title: Mệnh Đồ Liên Hợp>\n·Kỷ Hành giới hạn lần này bao gồm 8 gói quà, trong đó gói quà đầu tiên có thể nhận miễn phí trực tiếp, gói quà thứ 2-8 cần mua \"Mệnh Đồ Liên Hợp\" mới có thể nhận.\n·Sau khi mua \"Mệnh Đồ Liên Hợp\" có thể nhận ngay phần thưởng gói quà thứ 2; các gói quà tiếp theo cần đợi một khoảng thời gian nhất định mới có thể nhận.\n·Mua \"Mệnh Đồ Liên Hợp\" trước 9:00 ngày 20 tháng 4 còn có thể nhận thêm phần thưởng: Avatar chuyên thuộc \"Người Dệt Vận Mệnh\",\"Thiệp Mời Của Vô Hình Giả\" ×10! Sau 9:00 ngày 20 tháng 4 mua sẽ không còn nhận được phần thưởng chuyên thuộc giới hạn. \n· Sau khi mua, thời hạn Kỷ Hành giới hạn lần này sẽ trở thành vĩnh viễn, sau khi nhận hết tất cả gói quà thì ngày hôm sau sự kiện sẽ đóng.\n·\"Mệnh Đồ Liên Hợp\" có giới hạn thời gian mua, quá hạn sẽ không thể mua được nữa. Xin Người Giữ Bí Mật cân nhắc mua trước 9:00 ngày 18 tháng 5."
  },
  Activity_90861_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_90863_ActivityName = {
    Text = "Vạn Nguyện Mô Phỏng"
  },
  Activity_90863_ActivityTips = {
    Text = "<Title: Vạn Nguyện Mô Phỏng>\n·Hành Trình Giới Hạn lần này bao gồm 8 gói quà, trong đó gói quà đầu tiên có thể nhận miễn phí trực tiếp, gói quà thứ 2-8 cần mua \"Vạn Nguyện Mô Phỏng\" mới có thể nhận.\n·Sau khi mua \"Vạn Nguyện Mô Phỏng\" có thể nhận ngay phần thưởng gói quà thứ 2; các gói quà tiếp theo cần chờ một khoảng thời gian nhất định mới có thể nhận.\n·Mua \"Vạn Nguyện Mô Phỏng\" trước 9:00 ngày 24 tháng 8 còn có thể nhận thêm phần thưởng: Avatar độc quyền \"Mưu Kế Đang Diễn Ra\", \"Lời mời của Vô hình giả\" ×10! Mua sau 9:00 ngày 24 tháng 8 sẽ không còn nhận được phần thưởng độc quyền giới hạn thời gian.\n·\"Vạn Nguyện Mô Phỏng\" có giới hạn thời gian mua, quá hạn sẽ không thể mua nữa. Xin Người giữ bí mật cân nhắc mua trước 9:00 ngày 21 tháng 9, sau khi mua, thời gian kết thúc của Hành Trình Giới Hạn lần này sẽ được kéo dài đến 9:00 ngày 28 tháng 9, để các Người giữ bí mật có đủ thời gian nhận phần thưởng!"
  },
  Activity_90863_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_90864_ActivityName = {
    Text = "Tiễn Biệt Lâu Đài Châu Lâu · Hành Trình Giới Hạn"
  },
  Activity_90864_ActivityTips = {
    Text = "<Title: Lô Đình Vãn Ca·Kỷ Hành Giới Hạn>\n·Kỷ Hành giới hạn lần này bao gồm 8 gói quà, trong đó gói quà đầu tiên có thể nhận miễn phí trực tiếp, gói quà thứ 2-8 cần mua \"Lô Đình Vãn Ca·Kỷ Hành Giới Hạn\" mới có thể nhận.\n·Sau khi mua \"Lô Đình Vãn Ca·Kỷ Hành Giới Hạn\" có thể nhận ngay phần thưởng gói quà thứ 2; các gói quà tiếp theo cần đợi một khoảng thời gian nhất định mới có thể nhận.\n·Mua \"Lô Đình Vãn Ca·Kỷ Hành Giới Hạn\" trước 9:00 ngày 21 tháng 7 còn có thể nhận thêm phần thưởng: Avatar chuyên thuộc \"Ánh Mắt Đói Khát Của Vĩnh Dạ\",\"Thiệp Mời Của Vô Hình Giả\" ×10! Sau 9:00 ngày 21 tháng 7 mua sẽ không còn nhận được phần thưởng chuyên thuộc giới hạn.\n·\"Lô Đình Vãn Ca·Kỷ Hành Giới Hạn\" có giới hạn thời gian mua, quá hạn sẽ không thể mua được nữa. Xin Người Giữ Bí Mật cân nhắc mua trước 9:00 ngày 18 tháng 8."
  },
  Activity_90865_ActivityName = {
    Text = "Thai Động Uyên Hải·Hành Trình Giới Hạn"
  },
  Activity_90865_ActivityTips = {
    Text = "<Title: Uyên Hải Thai Động·Kỷ Hành Giới Hạn>\n·Kỷ Hành giới hạn lần này bao gồm 8 gói quà, trong đó gói quà đầu tiên có thể nhận miễn phí trực tiếp, gói quà thứ 2-8 cần mua \"Uyên Hải Thai Động·Kỷ Hành Giới Hạn\" mới có thể nhận.\n·Sau khi mua \"Uyên Hải Thai Động·Kỷ Hành Giới Hạn\" có thể nhận ngay phần thưởng gói quà thứ 2; các gói quà tiếp theo cần đợi một khoảng thời gian nhất định mới có thể nhận.\n·Mua \"Uyên Hải Thai Động·Kỷ Hành Giới Hạn\" trước 9:00 ngày 17 tháng 11 còn có thể nhận thêm phần thưởng: Avatar chuyên thuộc \"Ai Ca Thâm Hải\",\"Thiệp Mời Của Vô Hình Giả\" ×10! Sau 9:00 ngày 17 tháng 11 mua sẽ không còn nhận được phần thưởng chuyên thuộc giới hạn.\n·\"Uyên Hải Thai Động·Kỷ Hành Giới Hạn\" có giới hạn thời gian mua, quá hạn sẽ không thể mua được nữa. Xin Người Giữ Bí Mật cân nhắc mua trước 9:00 ngày 15 tháng 12."
  },
  Activity_91026_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_91027_ActivityName = {
    Text = "Cuộc chinh phục vĩ đại"
  },
  Activity_91027_ActivityPlot = {
    Text = "Một thời đại vĩ đại có thể cuối cùng sẽ biến mất, nhưng ý chí của những người chiến đấu vĩ đại sẽ không bao giờ tắt. \nTấm bia không thể chôn vùi họ, xích không thể khuất phục họ. \nKhi con đường mới xuất hiện, bữa tiệc thịt nướng thơm ngon ở cuối con đường chinh phục gọi mời, các chiến binh xông lên, thu thập chiến lợi phẩm vinh quang. \nHãy để chúng ta ca hát vì sự can đảm bất diệt, cho đế chế thiêng liêng này! \nRome! Rome!"
  },
  Activity_91027_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện tại chỉ có thể tham gia \"Dâng hiến cống phẩm\""
  },
  Activity_91027_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1, Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ hoạt động \"Thịt nướng ngon của Leo\" thông qua gameplay giới hạn \"Săn bắn thiêng liêng\", \"Thịt nướng ngon của Leo\" có thể được sử dụng để mua hàng hóa trong \"Dâng lễ vật\", bao gồm Lõi Lưu Minh, Hạt Nhân Sạch Will, v. v.\n2, Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Ký sự chinh phục nhà bếp\" mở khóa miễn phí có thời hạn.\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 30 tháng 6 đến 9:00 ngày 21 tháng 7(GMT+8), tất cả các gameplay hoạt động đều có thể tham gia.\n2, Từ 9:00 ngày 21 tháng 7 đến 9:00 ngày 28 tháng 7(GMT+8), chỉ có thể tham gia \"Dâng lễ vật\" và phần thưởng thành tựu.\n\n<Title:Săn bắn thiêng liêng>\n1, \"Săn bắn thiêng liêng\" bao gồm 5 màn chơi, mỗi 2 ngày sẽ tự động mở khóa 1 màn.\n2, Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thành công trong thách thức sẽ nhận được tiền tệ hoạt động.\n3, Sau khi hoàn thành màn chơi, chức năng \"tái hiện\" của màn chơi đó sẽ được mở khóa. Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", tỷ lệ đồng điều sẽ không được nhận.\n4, Có thể sử dụng sự trợ giúp từ hội cựu sinh viên để giúp bạn dễ dàng vượt qua màn chơi hơn.\n\n<Title:Dâng lễ vật>\nTrong cửa hàng \"Dâng lễ vật\", có thể sử dụng tiền tệ hoạt động \"Thịt nướng ngon của Leo\"để lựa chọn hàng hóa và thực hiện mua sắm trực tiếp.\n\n<Title:Thế giới Mộng Ảo>\n1, Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Ký sự chinh phục nhà bếp\" có thể được mở khóa miễn phí.\n2, Sau khi hoạt động kết thúc, tiến độ điều tra của \"Thế giới Mộng Ảo: Ký sự chinh phục nhà bếp\" sẽ được giữ lại, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian hoạt động. Nếu không mở khóa \"Thế giới Mộng Ảo: Ký sự chinh phục nhà bếp\" trong thời gian hoạt động, sau khi hoạt động kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" × 7 để mở khóa.\n3, Bất kể có trong thời gian hoạt động hay không, sau khi hoàn thành \"Thế giới Mộng Ảo: Ký sự chinh phục nhà bếp\" sẽ nhận được \"Mật lệnh: Quyết tâm săn mồi\"."
  },
  Activity_91027_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_91112_ActivityName = {
    Text = "Hung Thú Trong Sương"
  },
  Activity_91112_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động \"Hung Thú Trong Sương\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Mocha để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_91355_ActivityName = {
    Text = "Hồi Tưởng Hành Trình Hiến Lễ·Tinh Thần Thiên III"
  },
  Activity_91355_ActivityPlot = {
    Text = "Một đoạn ký ức được niêm phong lưu trữ, một đoạn hành trình được ghi vào quá khứ. Khi truy tư, đừng quên dâng lên lễ vật kính ngưỡng."
  },
  Activity_91356_ActivityName = {
    Text = "Hành trình đến Thành phố của Người chết"
  },
  Activity_91356_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Kỷ Hành Vong Thành\".\n2,\"Kỷ Hành Vong Thành\" mở vĩnh viễn.\n3, Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4, Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Xin Người Giữ Bí Mật cân nhắc chi tiêu hợp lý."
  },
  Activity_91719_ActivityName = {
    Text = "Vé đổi thời trang giai đoạn hai"
  },
  Activity_91719_ActivityPlot = {
    Text = "Vé đổi thời trang giai đoạn hai"
  },
  Activity_91719_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1. Trong thời gian hoạt động, người giữ gìn có thể thu thập vé vẽ hình áo mỏng qua các hoạt động khác"
  },
  Activity_91728_ActivityName = {
    Text = "Sứ Đồ Biển Cả"
  },
  Activity_91728_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Sứ Đồ Biển Cả\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Miriam để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_94858_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_94859_ActivityName = {
    Text = "Hành trình mùa hè"
  },
  Activity_94859_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Hạ Nhật Kỷ Hành\".\n2. Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n3. Lần mua \"Kỷ Hành Cao Cấp\" này có giới hạn thời gian, quá hạn sẽ không thể mua được nữa. Người Giữ Bí Mật hãy cân nhắc mua trước 9:00 ngày 6 tháng 10.\n4. Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Người Giữ Bí Mật hãy cân nhắc chi tiêu hợp lý."
  },
  Activity_94859_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_94860_ActivityName = {
    Text = "Mùa hè vĩnh cửu dưới ánh mặt trời đen"
  },
  Activity_94860_ActivityPlot = {
    Text = "Mùa hè, bãi biển, ánh nắng chói chang, cùng với nhiều gương mặt thân quen.\nDưới ánh sáng đen, hãy quên mọi thứ, chìm đắm trong giấc mơ cuồng hoan thỏa mãn mọi ảo tưởng này đi."
  },
  Activity_94860_ActivityTips = {
    Text = "<Title:Tóm tắt sự kiện>\n1, Trong thời gian diễn ra sự kiện, \"Thế giới Mộng Ảo: Tạm biệt Xứ sở Bao giờ cũng không\" sẽ được mở khóa miễn phí trong thời gian có hạn!\n2, Trong thời gian diễn ra sự kiện, đăng nhập tích lũy 7 ngày có thể nhận được \"Lõi Lưu Minh\"×10 trong \"Cuộc vui tới tận đêm tàn\", ngày thứ 7 sẽ nhận thêm biểu tượng đối kháng giới hạn \"Bóng chuyền'Đại Tướng'\".\n\n<Title:Thời gian sự kiện>\n1, Từ 9:00 ngày 1 tháng 9 đến 9:00 ngày 6 tháng 10 (GMT+8), tất cả các sự kiện đều có thể tham gia.\n\n<Title:Thế giới Mộng Ảo>\n1, Trong thời gian diễn ra sự kiện, \"Thế giới Mộng Ảo: Tạm biệt Xứ sở Bao giờ cũng không\" có thể mở khóa miễn phí.\n2, Sau khi sự kiện kết thúc, tiến độ điều tra của \"Thế giới Mộng Ảo: Tạm biệt Xứ sở Bao giờ cũng không\" sẽ được giữ lại, và hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian sự kiện cũng có thể nhận được phần thưởng điều tra giống như trong thời gian sự kiện. Nếu trong thời gian sự kiện không mở khóa \"Thế giới Mộng Ảo: Tạm biệt Xứ sở Bao giờ cũng không\", sau khi sự kiện kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\"×7 để mở khóa.\n3, Dù có trong thời gian sự kiện hay không, hoàn thành \"Thế giới Mộng Ảo: Tạm biệt Xứ sở Bao giờ cũng không\" sẽ nhận được \"Mật lệnh: Khoảnh khắc mùa hè được định hình\"."
  },
  Activity_94860_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_95190_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_95191_ActivityName = {
    Text = "Nhiều ánh sáng chói chang rơi xuống"
  },
  Activity_95191_ActivityPlot = {
    Text = "Chúng cao giọng ca bài hát không bao giờ quên, chào đón chủ nhân vĩnh cửu không bao giờ tắt. \nNgài sẽ mang ánh sáng rực rỡ từ cực đỉnh rơi xuống, kể lại ánh sáng không bao giờ tắt của vĩnh cửu. \nKhi Ngài đến, ánh sáng hổ phách phủ lên thế giới. \nĐây là tang lễ mà Ngài gửi tặng thế giới."
  },
  Activity_95191_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Căn cứ bí mật\""
  },
  Activity_95191_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1. Trong thời gian sự kiện, người giữ bí mật có thể thông qua Hoạt động gameplay giới hạn \"Săn lùng tro tàn\", \"Bữa tiệc không xung đột\" và \"Phần thưởng thành tựu\" để thu thập tiền sự kiện \"In của Sự Giàu Có\", \"In của Tử thần\", \"Chiến Tranh\"Ấn\"\", có thể dùng các loại tiền này để mua vật phẩm trong \"Căn cứ bí mật\", bao gồm vòng mệnh SR Giới hạn sự kiện \"Mặt trời sắp đến\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v.v.\n2. Trong thời gian sự kiện, \"Ngày cực quang bất tử\" sẽ mở khóa miễn phí có hạn giờ, hoàn thành thành tựu sự kiện còn nhận được ảnh đại diện Giới hạn sự kiện \"Tên của chìa khóa bạc: Katie Gula\"!\n\n<Title:Thời gian sự kiện>\n1. 9:00 ngày 18 tháng 8 - 9:00 ngày 1 tháng 9 (GMT+8), có thể tham gia tất cả Hoạt động gameplay sự kiện.\n2. 9:00 ngày 1 tháng 9 - 9:00 ngày 8 tháng 9 (GMT+8), chỉ có thể tham gia \"Căn cứ bí mật\" và Phần thưởng thành tựu.\n\n<Title:Săn lùng tro tàn>\n1. \"Săn lùng tro tàn\" bao gồm 7 Màn chơi, mỗi 1 ngày tự động mở 1 Màn chơi.\n2. Mỗi lần khiêu chiến tiêu hao \"Menophin\" ×120, khiêu chiến thành công sẽ nhận được tiền sự kiện.\n3. Sau khi Hoàn thành Màn chơi, sẽ mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận tỷ lệ đồng điều.\n4. Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn vượt qua màn chơi dễ dàng hơn.\n\n<Title:Căn cứ bí mật>\n\"Căn cứ bí mật\" có tổng cộng 3 cửa hàng, thời gian mở như sau:\n· \"Kho báu bộ sưu tập\": Mở vào 9:00 ngày 18 tháng 8.\n· \"Phòng uỷ thác bí mật\": Mở vào 9:00 ngày 20 tháng 8.\n· \"Trại chiến đấu\": Mở vào 9:00 ngày 22 tháng 8.\nCó thể chọn trực tiếp vật phẩm trong cửa hàng để mua.\n\n<Title:Bonus sự kiện>\n1. Người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể tăng thêm tỷ lệ rơi của \"In của Sự Giàu Có\", \"In của Tử thần\", \"Chiến Tranh\"Ấn\"\" trong phần thưởng nhiệm vụ Màn chơi \"Săn lùng tro tàn\", chi tiết bonus như sau:\n· Thể thức tỉnh \"Katie Gula\": khởi linh 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n· Vòng mệnh SSR \"Cái chết màu hổ phách\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n· Vòng mệnh SR \"Mặt trời sắp đến\": Vị trí chồng 0/1/2/3 trở lên, bonus 20%/30%/40%/50%.\n2. \"Bonus sự kiện\" của các Thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được cộng dồn khi kết toán.\n3. Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu ở độ khó điên cuồng sẽ không chịu ảnh hưởng của \"Bonus sự kiện\".\n\n<Title:Bữa tiệc không xung đột>\n1. Mỗi giờ tự động nhận 60 \"In của Sự Giàu Có\", lưu trữ tối đa 25 giờ.\n\n<Title:duy thức tiềm hành>\n1. Trong thời gian sự kiện, có thể mở khóa miễn phí \"Ngày cực quang bất tử\".\n2. Sau khi sự kiện kết thúc, tiến độ điều tra của \"Ngày cực quang bất tử\" sẽ được Giữ lại, sau khi hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian sự kiện cũng có thể nhận phần thưởng điều tra giống hệt trong thời gian sự kiện. Nếu trong thời gian sự kiện chưa mở khóa \"Ngày cực quang bất tử\", sau khi sự kiện kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" ×3 để mở khóa.\n4. Bất kể có trong thời gian sự kiện hay không, sau khi Hoàn thành \"duy thức tiềm hành: Ngày cực quang bất tử\" đều có thể nhận \"Mật lệnh: Mặt Trời Bất Lạc\"."
  },
  Activity_95191_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_95492_ActivityName = {
    Text = "Phần thưởng của quân vương"
  },
  Activity_95492_ActivityPlot = {
    Text = "Ông là một bậc quân vương hào phóng, nhân từ, và từ bi, lãnh đạo một vùng đất đầy cái chết. Chào mừng bạn, kẻ chưa chết xa lạ, mùi hương đậm đà và ngào ngạt của bạn đã thu hút sự quan tâm của ông, hãy nhận lấy phần thưởng này, cánh cổng của tòa lâu đài sẽ mãi mãi mở ra cho bạn."
  },
  Activity_95492_ActivityTips = {
    Text = "<Title:Giới thiệu>\n1. Trong thời gian diễn ra sự kiện, Người giữ gìn có thể nhận phần thưởng điểm danh hàng ngày tại \"Phần thưởng của Quốc Vương\" sau khi đăng nhập hàng ngày.\n2. Phần thưởng sẽ được mở khóa lần lượt theo số lần đăng nhập tích lũy của Người giữ gìn, phần thưởng điểm danh hàng ngày sẽ được làm mới vào 9 giờ(GMT+8).\n"
  },
  Activity_95492_BannerText = {
    Text = "Điểm danh nhận thật nhiều Vô Cấu Chi Tâm"
  },
  Activity_95977_ActivityName = {
    Text = "Thẩm mỹ tử thi"
  },
  Activity_95977_ActivityPlot = {
    Text = "Cái chết, không phải là dấu chấm hết cho cuộc sống.\nĐừng sợ hãi cái chết, khách quý.\nTrong lễ hội hoan ca, bạn sẽ cùng với vị chủ nhân dịu dàng đó, chứng kiến vẻ đẹp thuộc về những hồn ma."
  },
  Activity_95977_ActivityStageEndContent = {
    Text = "Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Nhà hàng Vương Phủ\""
  },
  Activity_95977_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\nTrong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ sự kiện thông qua các chế độ chơi giới hạn thời gian \"Tiệc Linh Hồn\" và\"Phần thưởng thành tựu\", tiền tệ sự kiện có thể được sử dụng để đổi lấy phần thưởng đồ vật trong \"Nhà hàng Vương phủ\", bao gồm vòng mệnh SR giới hạn sự kiện \"Món ngon\",đá triết học, Hạt Nhân Sạch, Lõi Lưu Minh, v. v.\n\n<Title:Thời gian hoạt động>\n1, Từ 9:00 ngày 21 tháng 7 đến 9:00 ngày 4 tháng 8(GMT+8), tất cả nội dung sự kiện đều có thể tham gia.\n2, Từ 9:00 ngày 4 tháng 8 đến 9:00 ngày 11 tháng 8(GMT+8), chỉ giữ lại \"Nhà hàng Vương phủ\" và\"Phần thưởng thành tựu\", các nội dung khác đều đã kết thúc không thể tham gia.\n\n<Title:Tiệc Linh Hồn>\n1,\"Tiệc Linh Hồn\" bao gồm 5 màn chơi, mỗi 2 ngày tự động mở 1 màn.\n2, Mỗi lần thách thức sẽ tiêu tốn \"Menophin\" × 120, thách thức thành công sẽ nhận được tiền tệ sự kiện.\n3, Sau khi hoàn thành màn chơi, mở khóa chức năng \"tái hiện\" của màn chơi đó. Xin lưu ý: Khi sử dụng chức năng \"tái hiện\", sẽ không nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng sự trợ giúp từ hội cựu sinh viên để giúp bạn dễ dàng hoàn thành màn chơi hơn.\n\n<Title:Gia tăng sự kiện>\n1, Người giữ bí mật sở hữu thể thức tỉnh hoặc vòng mệnh nhất định(không yêu cầu xuất trận) có thể khiến phần thưởng nhiệm vụ trong màn chơi \"Tiệc Linh Hồn\" của \"Xương tay thối rữa\" nhận được thêm phần thưởng rơi ra(bao gồm cả tái hiện), cụ thể như sau:\n·Thể thức tỉnh \"Doresain\": Khởi linh 0/1/2/3 và cao hơn, tăng 20%/30%/40%/50%\n·Vòng mệnh SSR \"Nụ hôn yên nghỉ\": Vị trí chồng 0/1/2/3 và cao hơn, tăng 20%/30%/40%/50%\n·Vòng mệnh SR \"Món ngon\": Vị trí chồng 0/1/2/3 và cao hơn, tăng 20%/30%/40%/50%\n2, Các \"gia tăng sự kiện\" của thể thức tỉnh hoặc vòng mệnh khác nhau sẽ được tính theo cách cộng dồn.\n3,Đặc biệt, phần thưởng thách thức lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"gia tăng sự kiện\".\n\n<Title:Nhà hàng Vương phủ>\n1, Mỗi lần \"Gửi báo cáo\" sẽ tiêu tốn 750 \"Xương tay thối rữa\", ngẫu nhiên nhận được năm phần thưởng trong \"Nhà hàng Vương phủ\".\n2, Phần thưởng trong \"Nhà hàng Vương phủ\"được chia thành hai loại \"Đặc biệt vật phẩm\" và\"Vật phẩm bình thường\", khi làm mới có thể làm mới số lượng còn lại của phần thưởng vật phẩm đặc biệt về giới hạn tối đa, quy tắc cụ thể như sau:\n(1)5 lần làm mới đầu tiên: Khi \"Đặc biệt vật phẩm\" không còn số lượng, Người Giữ Gìn có thể chọn làm mới, làm mới sẽ đưa số lượng còn lại của \"Đặc biệt vật phẩm\" và\"Vật phẩm bình thường\" về giới hạn tối đa; cũng có thể chọn tiếp tục đổi, khi \"Vật phẩm bình thường\" cũng không còn số lượng, phải làm mới mới có thể tiếp tục đổi.\n(2)Làm mới lần thứ 6 trở đi: Khi \"Vật phẩm bình thường\" không còn số lượng mới có thể thực hiện làm mới, làm mới sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn tối đa,\"Đặc biệt vật phẩm\" sẽ không còn làm mới nữa.\n3, Sau 9:00 ngày 11 tháng 8(GMT+8), số lượng \"Xương tay thối rữa\" chưa được đổi sẽ được thu hồi theo tỷ lệ mỗi cái đổi lấy \"Vé hoa hồng vàng\" × 40, xin Người Giữ Gìn lưu ý kiểm tra email."
  },
  Activity_95977_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_95978_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch I"
  },
  Activity_95978_ActivityPlot = {
    Text = "Sau khi mua, \"Dulcine\" có thể kích hoạt <BlueQuality:Khải Linh 3>"
  },
  Activity_95979_ActivityName = {
    Text = "Chúa Tể Táng Hài"
  },
  Activity_95979_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Chúa Tể Táng Hài\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Dulcesein để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_95980_ActivityName = {
    Text = "Hộp Quà Cố Hóa Linh Hạch II"
  },
  Activity_95980_ActivityPlot = {
    Text = "Sau khi mua, \"Dulcine\" có thể kích hoạt\n<BlueQuality:Nhân Cách Thâm Hóa +4, Mở khóa Siêu Hạn Bộc Phát>"
  },
  Activity_96174_ActivityName = {
    Text = "Thám Tử May Mắn"
  },
  Activity_96174_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Thám Tử May Mắn\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Lake để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_96617_ActivityName = {
    Text = "Mấy Độ Phong Hồng"
  },
  Activity_96617_ActivityTips = {
    Text = "<Title:Quy tắc sự kiện>\n1, Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ kỷ hành chỉ định, có thể nhận phần thưởng tại \"Mấy Độ Phong Hồng\".\n2,\"Mấy Độ Phong Hồng\" sẽ kết thúc vào 9:00 ngày 23 tháng 3(GMT+8).\n3, Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n4, Lưu ý: \"Kỷ Hành Cao Cấp\"được mở khóa trong sự kiện này chỉ có hiệu lực trong sự kiện này. Xin Người Giữ Bí Mật cân nhắc chi tiêu hợp lý."
  },
  Activity_96617_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_96838_ActivityName = {
    Text = "Mặt tối của bức tranh"
  },
  Activity_96838_ActivityPlot = {
    Text = "Một đợt nổ hạt nhân của sắc màu, một cuộc điên cuồng của hình thức.\nBức tranh gần như bình thường, bị sự chảy máu tô vẽ lên,\nDưới lưỡi dao, những linh hồn run rẩy thì thào trên bề mặt tối tăm của vải.\nNghệ thuật chân thực và hoàn hảo nhất ẩn mình sau sự điên cuồng và vô lý,\nChỉ có sự điên cuồng xé toạc bề ngoài, mới có thể nhìn thấy bên trong của thế giới."
  },
  Activity_96838_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện chỉ có thể tham gia \"Xưởng vẽ của Pikeman\""
  },
  Activity_96838_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1, Trong thời gian sự kiện, người giữ bí mật có thể thông qua lối chơi giới hạn thời gian \"Cuộn tranh dị giới\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ sự kiện \"Nhiễm chân thực\", \"Nhiễm mộng ảo\", \"Nhiễm điên cuồng\", \"Nhiễm chân thực\", \"Nhiễm mộng ảo\", \"Nhiễm điên cuồng\" có thể dùng để mua hàng trong \"Phòng tranh của Pikman\", bao gồm vòng mệnh SR Giới hạn sự kiện \"Cây cọ khát khao\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v.v.\n2, Trong thời gian sự kiện, \"duy thức tiềm hành: Họa thế dị\" mở khóa miễn phí có hạn giờ, hoàn thành thành tựu sự kiện còn có thể nhận được avatar Giới hạn sự kiện \"Tên của chìa khóa bạc: Pickman\"!\n\n<Title:Thời gian sự kiện>\n1, 9:00 ngày 8 tháng 9 - 9:00 ngày 22 tháng 9 (GMT+8), có thể tham gia tất cả Hoạt động gameplay.\n2, 9:00 ngày 22 tháng 9 - 9:00 ngày 29 tháng 9 (GMT+8), chỉ có thể tham gia \"Phòng tranh của Pikman\" và phần thưởng thành tựu.\n\n<Title:Cuộn tranh dị giới>\n1, \"Cuộn tranh dị giới\" bao gồm 7 Màn chơi, mỗi 1 ngày tự động mở 1 Màn chơi.\n2, Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền tệ sự kiện.\n3, Sau khi Màn chơi Hoàn thành, mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn qua màn dễ dàng hơn.\n\n<Title: Phòng tranh của Pikman>\n1, \"Phòng tranh của Pikman\" có tổng cộng ba cửa hàng, thời gian mở như sau:\n·\"Phòng tranh chân thực\": Mở lúc 9 giờ ngày 8 tháng 9.\n·\"Phòng tranh ảo mộng\": Mở lúc 9 giờ ngày 10 tháng 9.\n·\"Hội họa điên cuồng\": Mở lúc 9 giờ ngày 12 tháng 9.\n2, Mỗi lần trao đổi sẽ tiêu hao 750 \"Nhiễm chân thực\"/\"Nhiễm mộng ảo\"/\"Nhiễm điên cuồng\", nhận ngẫu nhiên năm phần thưởng vật phẩm trong phòng tranh.\n3, Phần thưởng vật phẩm của mỗi phòng tranh chia làm 2 loại là \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\", khi đặt lại có thể khiến số lượng còn lại của phần thưởng vật phẩm đặc biệt được đặt lại về giới hạn tối đa, quy tắc cụ thể là:\n(1) 2 lần đặt lại đầu: Khi \"Đặc biệt vật phẩm\" không còn số lượng, người giữ bí mật có thể chọn đặt lại, sau khi đặt lại sẽ đặt lại số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về giới hạn tối đa; cũng có thể chọn tiếp tục trao đổi, khi \"Vật phẩm bình thường\" cũng không còn số lượng thì phải đặt lại mới có thể tiếp tục trao đổi.\n(2) Bắt đầu đặt lại từ lần thứ 3: Chỉ có thể đặt lại khi \"Vật phẩm bình thường\" không còn số lượng, đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn tối đa, \"Đặc biệt vật phẩm\" sẽ không được đặt lại nữa.\n\n<Title:Tăng thưởng sự kiện>\n1, người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể giúp \"Nhiễm chân thực\", \"Nhiễm mộng ảo\", \"Nhiễm điên cuồng\" trong phần thưởng nhiệm vụ Màn chơi \"Cuộn tranh dị giới\" nhận thêm tăng thưởng rơi, mức tăng cụ thể như sau:\n·Thể thức tỉnh \"Pickman\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·vòng mệnh SSR \"Bất thường của Chủ nghĩa Hiện thực\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·vòng mệnh SR \"Cây cọ khát khao\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n2, Tăng thưởng sự kiện của các Thể thức tỉnh hoặc vòng mệnh khác nhau được kết toán theo phương thức cộng dồn.\n3, Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu độ khó điên cuồng sẽ không chịu ảnh hưởng của tăng thưởng sự kiện.\n\n<Title:duy thức tiềm hành>\n1, Trong thời gian sự kiện, \"duy thức tiềm hành: Họa thế dị\" có thể mở khóa miễn phí.\n2, Sau khi sự kiện kết thúc, tiến độ điều tra của \"duy thức tiềm hành: Họa thế dị\" sẽ được Giữ lại, sau khi hoàn thành Điều tra sự kiện chưa hoàn thành trong thời gian sự kiện cũng có thể nhận được phần thưởng điều tra giống như trong thời gian sự kiện. Nếu trong thời gian sự kiện chưa mở khóa \"duy thức tiềm hành: Họa thế dị\", sau khi sự kiện kết thúc vẫn có thể tiêu hao \"điểm khởi đầu thực tế\" × 3 để mở khóa.\n4, Bất kể có trong thời gian sự kiện hay không, sau khi Hoàn thành \"duy thức tiềm hành: Họa thế dị\" đều có thể nhận được \"Mật lệnh: Sắc màu của thế giới hư ảo\"."
  },
  Activity_96838_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_96839_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_97190_ActivityName = {
    Text = "Hành trình Táng Hài"
  },
  Activity_97190_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Táng Hài Kỷ Hành\".\n2. Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n3. Lần mua \"Kỷ Hành Cao Cấp\" này có giới hạn thời gian, quá hạn sẽ không thể mua được nữa. Người Giữ Bí Mật hãy cân nhắc mua trước 9:00 ngày 18 tháng 8.\n4. Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Người Giữ Bí Mật hãy cân nhắc chi tiêu hợp lý."
  },
  Activity_97190_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_97297_ActivityName = {
    Text = "Nữ Hoàng Gai"
  },
  Activity_97297_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Nữ Hoàng Gai\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Wanda để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Giác Tỉnh Thể trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_97672_ActivityName = {
    Text = "Lễ hy sinh của sự ra đời của Thần"
  },
  Activity_97672_ActivityPlot = {
    Text = "Không cần phải khóc thương cho quá khứ của món hy sinh lộng lẫy này.\nDâng máu và xương, dâng linh hồn và thịt, dâng tự do, dâng sinh lực.\nCô ấy định mệnh cao quý vô bờ, cô ấy định mệnh đau đớn không nơi nương tựa. Cô ấy là con gái của Thần, cô ấy là mẹ của Thần.\nCô ấy đã vui vẻ chấp nhận số phận đáng sợ và ghê tởm này."
  },
  Activity_97672_ActivityStageEndContent = {
    Text = "Hoạt động đã kết thúc, hiện tại chỉ có thể tham gia \"Sáng tạo bảy ngày\""
  },
  Activity_97672_ActivityTips = {
    Text = "<Title:Giới thiệu sự kiện>\n1, Trong thời gian sự kiện, người giữ bí mật có thể thông qua lối chơi giới hạn thời gian \"Sự Tạo Sinh Bảy Ngày\" và \"Phần thưởng thành tựu\" để thu thập tiền tệ sự kiện \"Hương liệu an thần\", \"Tinh dầu xua đuổi ác mộng\", \"Nước hoa bắt giấc mơ\", \"Hương liệu an thần\", \"Tinh dầu xua đuổi ác mộng\", \"Nước hoa bắt giấc mơ\" có thể dùng để mua hàng trong \"Cung điện của Mẹ Thần\", bao gồm vòng mệnh SR Giới hạn sự kiện \"Độc tố vòng xanh\", Lõi Lưu Minh, Hạt Nhân Sạch Will, v.v.\n2, Trong thời gian sự kiện hoàn thành thành tựu sự kiện còn có thể nhận được avatar Giới hạn sự kiện \"Tên của chìa khóa bạc: Hoang Tưởng·Muphí\"!\n\n<Title:Thời gian sự kiện>\n1, 9:00 ngày 24 tháng 11 - 9:00 ngày 15 tháng 12 (GMT+8), có thể tham gia tất cả Hoạt động gameplay.\n2, 9:00 ngày 15 tháng 12 - 9:00 ngày 22 tháng 12 (GMT+8), chỉ có thể tham gia \"Cung điện của Mẹ Thần\" và phần thưởng thành tựu.\n\n<Title:Sự Tạo Sinh Bảy Ngày>\n1, \"Sự Tạo Sinh Bảy Ngày\" bao gồm 7 Màn chơi, mỗi 1 ngày tự động mở 1 Màn chơi.\n2, Mỗi lần khiêu chiến sẽ tiêu hao \"Menophin\" × 120, khiêu chiến thành công sẽ nhận được tiền tệ sự kiện.\n3, Sau khi Màn chơi Hoàn thành, mở khóa tính năng \"tái hiện\" của Màn chơi đó. Xin lưu ý: Khi sử dụng tính năng \"tái hiện\", không thể nhận được tỷ lệ đồng điều.\n4, Có thể sử dụng Trợ Chiến Hội Cựu Sinh Viên để giúp bạn qua màn dễ dàng hơn.\n\n<Title: Xâm phạm cầu nguyện lễ hội>\n·Sau khi sự kiện Bắt đầu, mỗi giờ tự động nhận được 60 \"Hương liệu an thần\", tích trữ tối đa 25 giờ.\n\n<Title: Cung điện của Mẹ Thần>\n1, \"Cung điện của Mẹ Thần\" có tổng cộng ba cửa hàng, thời gian mở như sau:\n·\"Giấc mơ ngọt ngào trên con đường khác\": Mở lúc 9 giờ ngày 24 tháng 11.\n·\"Đản thần mơ sâu\": Mở lúc 9 giờ ngày 25 tháng 11.\n·\"Ác mộng vô vọng\": Mở lúc 9 giờ ngày 26 tháng 11.\n2, Mỗi lần dâng lễ sẽ tiêu hao 750 \"Hương liệu an thần\"/\"Tinh dầu xua đuổi ác mộng\"/\"Nước hoa bắt giấc mơ\", nhận ngẫu nhiên năm phần thưởng vật phẩm trong cung điện.\n3, Phần thưởng vật phẩm của mỗi cung điện chia làm 2 loại là \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\", khi đặt lại có thể khiến số lượng còn lại của phần thưởng vật phẩm đặc biệt được đặt lại về giới hạn tối đa, quy tắc cụ thể là:\n(1) 2 lần đặt lại đầu: Khi \"Đặc biệt vật phẩm\" không còn số lượng, người giữ bí mật có thể chọn đặt lại, sau khi đặt lại sẽ đặt lại số lượng còn lại của \"Đặc biệt vật phẩm\" và \"Vật phẩm bình thường\" về giới hạn tối đa; cũng có thể chọn tiếp tục dâng lễ, khi \"Vật phẩm bình thường\" cũng không còn số lượng thì phải đặt lại mới có thể tiếp tục dâng lễ.\n(2) Bắt đầu đặt lại từ lần thứ 3: Chỉ có thể đặt lại khi \"Vật phẩm bình thường\" không còn số lượng, đặt lại sẽ đưa số lượng còn lại của \"Vật phẩm bình thường\" về giới hạn tối đa, \"Đặc biệt vật phẩm\" sẽ không được đặt lại nữa.\n\n<Title:Tăng thưởng sự kiện>\n1, người giữ bí mật sở hữu Thể thức tỉnh hoặc vòng mệnh chỉ định (không yêu cầu ra trận) có thể giúp \"Hương liệu an thần\", \"Tinh dầu xua đuổi ác mộng\", \"Nước hoa bắt giấc mơ\" trong phần thưởng nhiệm vụ Màn chơi \"Sự Tạo Sinh Bảy Ngày\" nhận thêm tăng thưởng rơi, mức tăng cụ thể như sau:\n·Thể thức tỉnh \"Hoang Tưởng·Muphí\": khởi linh 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·vòng mệnh SSR \"Giấc ngủ trong bóng tối\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n·vòng mệnh SR \"Độc tố vòng xanh\": Vị trí chồng 0/1/2/3 trở lên, tăng 20%/30%/40%/50%.\n2, Tăng thưởng sự kiện của các Thể thức tỉnh hoặc vòng mệnh khác nhau được kết toán theo phương thức cộng dồn.\n3, Đặc biệt, phần thưởng khiêu chiến Hoàn thành lần đầu độ khó điên cuồng sẽ không chịu ảnh hưởng của tăng thưởng sự kiện."
  },
  Activity_97672_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_97853_ActivityName = {
    Text = "Nếu mọi thứ vẫn bình thường"
  },
  Activity_97853_ActivityPlot = {
    Text = "Bạn từng mơ ước rằng nếu thảm họa không xảy ra, cuộc sống của mọi người sẽ như thế nào.\nSức mạnh cứu rỗi thế giới của bạn không còn chỗ phát huy, mỗi ngày đều phải vất vả cho cuộc sống học đường bình thường và kiếm được những tín chỉ tệ hại. Không còn hình bóng luyện tập chiến đấu trên sân tập, thay vào đó là hàng loạt lều vải của các hoạt động câu lạc bộ, cùng tiếng hò reo, náo nhiệt; khi tiếng chuông tan học rung lên, những sinh viên đói bụng lập tức tràn vào căng tin... \nKhi gõ cửa nhà những người mà bạn luôn nhớ, bạn sẽ thấy những nụ cười như thế nào?"
  },
  Activity_97853_ActivityStageEndContent = {
    Text = "【Nếu mọi thứ diễn ra như thường】Sự kiện đã kết thúc, hiện tại chỉ có thể tham gia \"Tòa nhà văn phòng hội học sinh\""
  },
  Activity_97853_ActivityTips = {
    Text = "<Title:Tổng quan hoạt động>\n1. Trong thời gian hoạt động, Người Giữ Gìn có thể thu thập tiền tệ hoạt động \"Đặc sản ven biển vỏ sò\" thông qua gameplay giới hạn thời gian \"Dưới ánh nắng có điều mới\", \"Đặc sản ven biển vỏ sò\" có thể được sử dụng để mua hàng hóa trong \"Tòa nhà văn phòng Hội sinh viên\", bao gồm Lõi Lưu Minh, Hạt Nhân Sạch Will, Phân mảnh đá hiền, v. v.\n2. Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Tạm biệt, Xứ Sở Vĩnh Hằng\" sẽ được mở khóa miễn phí trong thời gian giới hạn!\n\n<Title:Thời gian hoạt động>\n1. Từ 9:00 ngày 6 tháng 10 đến 9:00 ngày 20 tháng 10(GMT+8), tất cả các gameplay đều có thể tham gia.\n2. Từ 9:00 ngày 20 tháng 10 đến 9:00 ngày 27 tháng 10(GMT+8), chỉ có thể tham gia \"Tòa nhà văn phòng Hội sinh viên\" và phần thưởng thành tựu.\n\n<Title:Dưới ánh nắng có điều mới>\n1. \"Dưới ánh nắng có điều mới\" bao gồm 5 màn chơi, mỗi 2 ngày sẽ tự động mở khóa 1 màn.\n2. Mỗi lần thử thách sẽ tiêu tốn \"Menophin\" × 120, thử thách thành công sẽ nhận được tiền tệ hoạt động.\n3. Sau khi hoàn thành màn chơi, sẽ mở khóa chức năng \"tái hiện\" cho màn chơi đó. Xin lưu ý: khi sử dụng chức năng \"tái hiện\", sẽ không nhận được tỷ lệ đồng điều.\n4. Có thể sử dụng sự trợ giúp của hội cựu sinh viên để giúp bạn dễ dàng vượt qua màn chơi hơn.\n\n<Title:Thêm phần thưởng>\n1. Mở khóa \"Hành trình Cao cấp\" trong \"Hành trình nghỉ lễ\", có thể nhận thêm 100% \"Đặc sản ven biển vỏ sò\" rơi ra trong phần thưởng màn chơi \"Dưới ánh nắng có điều mới\"(bao gồm cả tái hiện).\n2. Đặc biệt, phần thưởng thử thách lần đầu độ khó điên cuồng sẽ không bị ảnh hưởng bởi \"thêm phần thưởng\".\n\n<Title:Tòa nhà văn phòng Hội sinh viên>\n \"Tòa nhà văn phòng Hội sinh viên\" có một cửa hàng, mở cửa vào lúc 9:00 ngày 6 tháng 10.\nTrong cửa hàng có thể chọn hàng hóa để mua trực tiếp.\n\n<Title:Thế giới Mộng Ảo>\n1. Trong thời gian hoạt động, \"Thế giới Mộng Ảo: Tạm biệt, Xứ Sở Vĩnh Hằng\" có thể được mở khóa miễn phí.\n2. Sau khi hoạt động kết thúc, tiến độ điều tra của \"Thế giới Mộng Ảo: Tạm biệt, Xứ Sở Vĩnh Hằng\" sẽ được giữ lại, hoàn thành các sự kiện điều tra chưa hoàn thành trong thời gian hoạt động cũng có thể nhận được phần thưởng điều tra giống như trong thời gian hoạt động. Nếu trong thời gian hoạt động không mở khóa được \"Thế giới Mộng Ảo: Tạm biệt, Xứ Sở Vĩnh Hằng\", sau khi hoạt động kết thúc vẫn có thể tiêu tốn \"điểm khởi đầu thực tế\" ×7 để mở khóa.\n3. Bất kể có trong thời gian hoạt động hay không, sau khi hoàn thành \"Thế giới Mộng Ảo: Tạm biệt, Xứ Sở Vĩnh Hằng\" sẽ nhận được \"Mật lệnh: Mộng đẹp một khoảnh khắc\"."
  },
  Activity_97853_BannerText = {
    Text = "Sự kiện chơi game mở cửa trong thời gian giới hạn!"
  },
  Activity_97854_ActivityName = {
    Text = "Mở khóa miễn phí màn phụ"
  },
  Activity_97950_ActivityName = {
    Text = "Hành trình đo đạc"
  },
  Activity_97950_ActivityPromotionalText1 = {
    Text = "Tăng 100% phần thưởng tiền tệ hoạt động trong màn chơi \"Chuyện Mới Dưới Ánh Dương\""
  },
  Activity_97950_ActivityTips = {
    Text = "Quy tắc hoạt động:\n1. Sau khi Người Giữ Bí Mật hoàn thành nhiệm vụ Kỷ Hành được chỉ định, có thể nhận thưởng trong \"Giả Nhật Kỷ Hành\".\n2. Sau khi mở khóa \"Kỷ Hành Cao Cấp\", hoàn thành nhiệm vụ có thể nhận thêm phần thưởng.\n3. Sau khi mở khóa \"Kỷ Hành Cao Cấp\", có thể nhận thêm 100%\"Vỏ Sò Đặc Sản Bãi Biển\" rơi trong phần thưởng màn chơi \"Chuyện Mới Dưới Ánh Dương\"(bao gồm tái hiện).\n4. Đặc biệt, phần thưởng thông quan lần đầu độ khó Điên Cuồng sẽ không bị ảnh hưởng bởi \"Gia tăng hoạt động\".\n5. Lần mua \"Kỷ Hành Cao Cấp\" này có giới hạn thời gian, quá hạn sẽ không thể mua được nữa. Người Giữ Bí Mật hãy cân nhắc mua trước 9:00 ngày 20 tháng 10.\n6. Xin lưu ý:\"Kỷ Hành Cao Cấp\"được mở khóa trong hoạt động này chỉ có hiệu lực trong hoạt động này. Người Giữ Bí Mật hãy cân nhắc chi tiêu hợp lý."
  },
  Activity_97950_BannerText = {
    Text = "Hoạt động Kỷ Hành đặc biệt mở giới hạn thời gian!"
  },
  Activity_97995_ActivityName = {
    Text = "Không cho kẹo thì quậy phá!"
  },
  Activity_97995_ActivityTips = {
    Text = "<Title:Giới thiệu>\nÁnh nến ma quái, tiệc đêm náo nhiệt, cô phù thủy nhỏ săn kẹo xuất hiện hoành tráng giữa vòng vây của những bóng ma!\n\"Cướp đây! Mau gom hết kẹo bơ cứng, sô-cô-la, kẹo sữa, kẹo dẻo trái cây… Khụ khụ! Tóm lại, gom hết kẹo lại cho ta!\"\n\"Ngươi bảo kẹo bông gòn khó gom ư? Ưm… đưa đây cho ta, ta sẽ xử lý chúng ngay!\"\n\n<Title:Quy tắc hoạt động>\n1. Trong thời gian hoạt động, người giữ bí mật có thể dùng \"Kẹo bí ngô vị lạ\" để rút trang phục ảo 4 sao mới \"Vụ cướp kẹo\" của Muphí.\n2. Lần rút đầu tiên miễn phí! Mỗi \"Kẹo bí ngô vị lạ\" cần mua bằng 60 \"nguồn lỏng\"; từ lần rút thứ 2 đến lần thứ 10, số lượng cần dùng lần lượt là 1/2/2/3/5/5/5/5/5 \"Kẹo bí ngô vị lạ\".\n3. Từ lần rút thứ 5 trở đi, có cơ hội nhận trang phục ảo 4 sao; rút tối đa 10 lần chắc chắn nhận được trang phục ảo 4 sao của đợt này.\n4. Sau khi hoạt động kết thúc, số \"Kẹo bí ngô vị lạ\" còn lại sẽ được thu hồi qua thư và hoàn trả theo giá gốc."
  },
  Activity_97995_BannerText = {
    Text = "Rút Huyễn Y giới hạn thời gian khai mở!"
  },
  Activity_98445_ActivityName = {
    Text = "Tấu Giả Vĩnh Hằng"
  },
  Activity_98445_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Tấu Giả Vĩnh Hằng\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Hamelin để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_98446_ActivityName = {Text = "Hàn Quang"},
  Activity_98446_ActivityTips = {
    Text = "<Title:Quy tắc hoạt động>\n·Trong thời gian diễn ra hoạt động \"Hàn Quang\", Người Giữ Bí Mật có thể sử dụng đội hình hệ thống có sẵn bao gồm Corpusant để trải nghiệm màn chơi chỉ định không giới hạn số lần.\n·Khi trải nghiệm màn chơi hoạt động, không thể điều chỉnh Thể Thức Tỉnh trong đội hình.\n<Title:Phần thưởng hoạt động>\n·Sau khi hoàn thành thử thách màn chơi lần đầu, có thể nhận phần thưởng dùng thử tại giao diện hoạt động."
  },
  Activity_99296_ActivityName = {
    Text = "Chúng ta cuối cùng sẽ gặp lại nhau"
  },
  Activity_99296_ActivityPlot = {
    Text = "Đăng nhập mỗi ngày để nhận Vòng Mệnh SSR kỷ niệm giới hạn \"Đôi Ta Rồi Sẽ Trùng Phùng\", tổng cộng có thể nhận 16 cái!"
  },
  Activity_99296_ActivityTips = {
    Text = "<Title:Giới thiệu>\nĐây là một bài thơ dành tặng người chơi, về lý tưởng, về niềm tin, về khoảng thời gian cùng nhau tiến bước. Nguyện trái tim chân thành không bao giờ ngừng đập, nguyện Chìa Khóa Bạc dẫn lối tiến về phía trước.\n\n<Title:Quy tắc hoạt động>\n·Trong thời gian hoạt động, sau khi đăng nhập mỗi ngày, Người Giữ Bí Mật có thể nhận Vòng Mệnh SSR kỷ niệm giới hạn \"Đôi Ta Rồi Sẽ Trùng Phùng\" tại \"Đôi Ta Rồi Sẽ Trùng Phùng\", tổng cộng có thể nhận 16 lần.\n·Phần thưởng sẽ được mở khóa lần lượt theo số ngày đăng nhập tích lũy của Người Giữ Bí Mật, phần thưởng đăng nhập trong ngày sẽ làm mới lúc 9 giờ(GMT+8)."
  },
  Activity_99296_BannerText = {
    Text = "Nhận miễn phí Mệnh Luân SSR giới hạn"
  }
})
return Text_Activity
