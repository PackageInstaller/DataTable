__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_ShopType = readonly({
  ShopType_119962_ShopName = {
    Text = "Cửa hàng trao đổi"
  },
  ShopType_122260_ShopName = {
    Text = "Phòng nuôi"
  },
  ShopType_122261_ShopName = {
    Text = "Phòng vật liệu"
  },
  ShopType_122262_ShopName = {
    Text = "Phòng nhập mộng"
  },
  ShopType_134248_ShopName = {
    Text = "Hộp Quà Giới Hạn"
  },
  ShopType_141365_ShopName = {Text = "Tên Sắt"},
  ShopType_141366_ShopName = {
    Text = "Vũ Khí Nóng"
  },
  ShopType_141367_ShopName = {
    Text = "Phép Thuật"
  },
  ShopType_145432_ShopName = {
    Text = "Bàn Tế Lễ Đấu Trường"
  },
  ShopType_148956_ShopName = {
    Text = "Túi Của Thương Nhân Du Hành"
  },
  ShopType_152467_ShopName = {
    Text = "Văn bản tạm thời"
  },
  ShopType_153909_ShopName = {
    Text = "Bàn Tế Lễ Đấu Trường"
  },
  ShopType_18651_ShopName = {
    Text = "Đổi Dung Châu"
  },
  ShopType_18652_ShopName = {
    Text = "Mua bằng bạc tâm"
  },
  ShopType_18653_ShopName = {
    Text = "Quy đổi Pha"
  },
  ShopType_18654_ShopName = {
    Text = "Đổi đọng lại"
  },
  ShopType_18655_ShopName = {
    Text = "Trích xuất nguồn lỏng"
  },
  ShopType_18656_ShopName = {
    Text = "Hộp quà tuyển chọn"
  },
  ShopType_18657_ShopName = {
    Text = "Hộp quà nhiệm vụ"
  },
  ShopType_18658_ShopName = {
    Text = "quan sát pha Mặt Trăng"
  },
  ShopType_18659_ShopName = {
    Text = "Phiếu vàng đổi"
  },
  ShopType_20591_ShopName = {
    Text = "Đổi Không Ánh Sáng"
  },
  ShopType_20592_ShopName = {
    Text = "Điều tra đổi quà"
  },
  ShopType_34757_ShopName = {
    Text = "cửa hàng kịch bản ma thuật"
  },
  ShopType_38813_ShopName = {
    Text = "hòm báu kỳ diệu của Wanda"
  },
  ShopType_46615_ShopName = {
    Text = "Kế hoạch Phân tích Nhân cách Alpha"
  },
  ShopType_46616_ShopName = {
    Text = "Kế hoạch phân tích nhân cách γ"
  },
  ShopType_46617_ShopName = {
    Text = "Kế hoạch Phân tích Nhân cách beta"
  },
  ShopType_51137_ShopName = {
    Text = "cửa hàng kịch bản ma thuật"
  },
  ShopType_53731_ShopName = {
    Text = "Cửa hàng trở lại trường học"
  },
  ShopType_53842_ShopName = {
    Text = "Lễ hội Vàng Đỏ"
  },
  ShopType_57037_ShopName = {
    Text = "Lồng mê ngủ"
  },
  ShopType_57038_ShopName = {
    Text = "Hố Tận Cùng"
  },
  ShopType_57039_ShopName = {
    Text = "Đất Phục Sinh"
  },
  ShopType_57346_ShopName = {
    Text = "Gai nhọn Nắm"
  },
  ShopType_57347_ShopName = {
    Text = "Tiếng vọng"
  },
  ShopType_57348_ShopName = {
    Text = "Dây trói mờ tối"
  },
  ShopType_57349_ShopName = {
    Text = "Người Gác Di Tích"
  },
  ShopType_57350_ShopName = {
    Text = "Câu lạc bộ May mắn"
  },
  ShopType_57351_ShopName = {
    Text = "Kế hoạch phân tích nhân cách γ"
  },
  ShopType_57352_ShopName = {
    Text = "Kế hoạch Phân tích Nhân cách beta"
  },
  ShopType_57353_ShopName = {
    Text = "Kế hoạch Phân tích Nhân cách Alpha"
  },
  ShopType_57354_ShopName = {
    Text = "Cung điện An Miên"
  },
  ShopType_59691_ShopName = {
    Text = "Cửa hàng bí mật đặc biệt"
  },
  ShopType_68454_ShopName = {
    Text = "Đại Dương Sầu Bi"
  },
  ShopType_68455_ShopName = {
    Text = "Vực Biển Hân Hoan"
  },
  ShopType_68456_ShopName = {
    Text = "Biển Sâu Bệ Hạ"
  },
  ShopType_83564_ShopName = {
    Text = "Đặt hàng quần áo huyền ảo"
  },
  ShopType_88979_ShopName = {
    Text = "Khóa học văn học tự chọn"
  },
  ShopType_88980_ShopName = {
    Text = "Khóa học khoa học tự chọn"
  },
  ShopType_88981_ShopName = {
    Text = "Khóa học tự chọn chung"
  },
  ShopType_89257_ShopName = {
    Text = "Hộp quà miễn phí hàng ngày"
  },
  ShopType_91080_ShopName = {
    Text = "Thưởng của chủ nô"
  },
  ShopType_95255_ShopName = {
    Text = "Trại chiến đấu"
  },
  ShopType_95256_ShopName = {
    Text = "Phòng uỷ thác bí mật"
  },
  ShopType_95257_ShopName = {
    Text = "Kho báu bộ sưu tập"
  },
  ShopType_97891_ShopName = {
    Text = "Điểm đổi thưởng hoạt động câu lạc bộ"
  }
})
return Text_ShopType
