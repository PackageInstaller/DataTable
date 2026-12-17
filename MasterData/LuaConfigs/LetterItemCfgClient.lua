local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 1,
  rows = {
    ["7800001"] = {
      Name = "7800001",
      ID = 7800001,
      MainType = 1,
      SubType = 42,
      Quality = 5,
      StackMax = 1,
      ItemType = 1,
      LOC_Name = FLocText("LetterItemCfgClient", "7800001_LOC_Name", "「莫利哀」的信笺"),
      LOC_Desc_func = FLocText("LetterItemCfgClient", "7800001_LOC_Desc_func", "「新的信号」活动奖励"),
      LOC_Desc = FLocText("LetterItemCfgClient", "7800001_LOC_Desc", "在她抵达之前，这封信早已写就。意识海曾将字句吞没，但炽烈的执念足以从噪声中辨析真意，如今埋藏在字里行间的心意已完全显现。"),
      LOC_Letter_Desc = FLocText("LetterItemCfgClient", "7800001_LOC_Letter_Desc", "小小的歌手返回了舞台，仰望着未知的彼方。\n\n聚光灯打在她的脸上，她才从影子里，看清自己的形状。\n\n流星已经划过天际，带走了阴霾，和嘶哑的歌。\n\n她终于知道，两颗星比一颗星更加闪耀。\n\n她悄悄告诉我，另一颗星的名字，那是个再熟悉不过的音节。\n\n夜幕从此被两颗星点亮，旋转、共舞、洒下丝丝缕缕的尘辉。\n\n她说，她会永远等待着，与那颗星重逢的一夜。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_M/T_ItemIcon_M_348.T_ItemIcon_M_348"),
      WBP = "WBP_Inventory_Letter",
      Pic = FGameAssetID(""),
      CharacterID = 112,
      IsImportant = true
    }
  }
}
