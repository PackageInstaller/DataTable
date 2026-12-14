__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_ShopType = readonly({
  ShopType_119962_ShopName = {
    Text = "ร้านแลกของ"
  },
  ShopType_122260_ShopName = {
    Text = "ห้องเพาะเลี้ยง"
  },
  ShopType_122261_ShopName = {
    Text = "ห้องวัสดุ"
  },
  ShopType_122262_ShopName = {
    Text = "ห้องเข้าสู่ความฝัน"
  },
  ShopType_134248_ShopName = {
    Text = "กล่องของขวัญจำกัดเวลา"
  },
  ShopType_141365_ShopName = {
    Text = "ลูกธนูเหล็ก"
  },
  ShopType_141366_ShopName = {
    Text = "อาวุธร้อน"
  },
  ShopType_141367_ShopName = {
    Text = "เวทมนตร์"
  },
  ShopType_145432_ShopName = {
    Text = "แท่นบูชาในสนามประลอง"
  },
  ShopType_148956_ShopName = {
    Text = "กระเป๋าของพ่อค้าพเนจร"
  },
  ShopType_152467_ShopName = {
    Text = "ข้อความชั่วคราว"
  },
  ShopType_153909_ShopName = {
    Text = "แท่นบูชาในสนามประลอง"
  },
  ShopType_18651_ShopName = {
    Text = "แลกไข่มุกหลอมรวม"
  },
  ShopType_18652_ShopName = {
    Text = "การซื้อเงินใจ"
  },
  ShopType_18653_ShopName = {
    Text = "การแลกเปลี่ยนเฟส"
  },
  ShopType_18654_ShopName = {
    Text = "การแลกการตกตะกอน"
  },
  ShopType_18655_ShopName = {
    Text = "การสกัดของเหลวต้นกำเนิด"
  },
  ShopType_18656_ShopName = {
    Text = "กล่องของขวัญชั้นเลิศ"
  },
  ShopType_18657_ShopName = {
    Text = "กล่องของขวัญภารกิจ"
  },
  ShopType_18658_ShopName = {
    Text = "การสังเกตุดวงจันทร์"
  },
  ShopType_18659_ShopName = {
    Text = "แลกคะแนนสะสมทอง"
  },
  ShopType_20591_ShopName = {
    Text = "แลกเปลี่ยนไร้แสง"
  },
  ShopType_20592_ShopName = {
    Text = "การแลกเปลี่ยนจากการสอบสวน"
  },
  ShopType_34757_ShopName = {
    Text = "ร้านค้าสคริปต์เวทมนตร์"
  },
  ShopType_38813_ShopName = {
    Text = "กล่องสมบัติล้ำค่าของวันดา"
  },
  ShopType_46615_ShopName = {
    Text = "แผนการวิเคราะห์บุคลิกภาพแอลฟา"
  },
  ShopType_46616_ShopName = {
    Text = "แผนการวิเคราะห์บุคลิกภาพแกมมา"
  },
  ShopType_46617_ShopName = {
    Text = "โครงการวิเคราะห์บุคลิกภาพβ"
  },
  ShopType_51137_ShopName = {
    Text = "ร้านค้าสคริปต์เวทมนตร์"
  },
  ShopType_53731_ShopName = {
    Text = "ร้านค้ากลับไปโรงเรียน"
  },
  ShopType_53842_ShopName = {
    Text = "การเฉลิมฉลองสีทองแดง"
  },
  ShopType_57037_ShopName = {
    Text = "กรงแห่งการหลับลึก"
  },
  ShopType_57038_ShopName = {
    Text = "เหวของจุดจบ"
  },
  ShopType_57039_ShopName = {
    Text = "ดินแดนฟื้นคืน"
  },
  ShopType_57346_ShopName = {
    Text = "การจับหนาม"
  },
  ShopType_57347_ShopName = {
    Text = "สะท้อน"
  },
  ShopType_57348_ShopName = {
    Text = "พันธนาการแห่งความหม่น"
  },
  ShopType_57349_ShopName = {
    Text = "ผู้ปกป้องซากปรักหักพัง"
  },
  ShopType_57350_ShopName = {
    Text = "คลับโชคดี"
  },
  ShopType_57351_ShopName = {
    Text = "แผนการวิเคราะห์บุคลิกภาพแกมมา"
  },
  ShopType_57352_ShopName = {
    Text = "โครงการวิเคราะห์บุคลิกภาพβ"
  },
  ShopType_57353_ShopName = {
    Text = "แผนการวิเคราะห์บุคลิกภาพแอลฟา"
  },
  ShopType_57354_ShopName = {
    Text = "วังแห่งการหลับใหล"
  },
  ShopType_59691_ShopName = {
    Text = "ร้านค้าลับ"
  },
  ShopType_68454_ShopName = {
    Text = "ห้วงเหวลึกแห่งความเศร้าโศก"
  },
  ShopType_68455_ShopName = {
    Text = "ห้วงทะเลแห่งความสุข"
  },
  ShopType_68456_ShopName = {
    Text = "ห้วงทะเลล้า"
  },
  ShopType_83564_ShopName = {
    Text = "การสั่งซื้อเสื้อผ้าแฟนตาซี"
  },
  ShopType_88979_ShopName = {
    Text = "วิชาเลือกเรียนวรรณคดี"
  },
  ShopType_88980_ShopName = {
    Text = "วิชาเลือกเรียนวิทยาศาสตร์"
  },
  ShopType_88981_ShopName = {
    Text = "วิชาเลือกทั่วไป"
  },
  ShopType_89257_ShopName = {
    Text = "กล่องของขวัญฟรีประจำวัน"
  },
  ShopType_91080_ShopName = {
    Text = "รางวัลของเจ้าของทาส"
  },
  ShopType_95255_ShopName = {
    Text = "ค่ายรบ"
  },
  ShopType_95256_ShopName = {
    Text = "ห้องรับมอบหมายลับ"
  },
  ShopType_95257_ShopName = {
    Text = "คลังสมบัติของคอลเลกชัน"
  },
  ShopType_97891_ShopName = {
    Text = "จุดแลกรางวัลกิจกรรมสโมสร"
  }
})
return Text_ShopType
