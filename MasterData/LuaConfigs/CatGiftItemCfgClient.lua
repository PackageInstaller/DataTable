local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 1,
  rows = {
    ["1281001"] = {
      Name = "1281001",
      ID = 1281001,
      MainType = 1,
      SubType = 34,
      LOC_Name = FLocText("CatGiftItemCfgClient", "1281001_LOC_Name", "随机新猫线索（图鉴^C_4-11^）"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_M/Cat/T_CatItem_Clue01.T_CatItem_Clue01"),
      Quality = 4,
      StackMax = 7,
      IsUse = true,
      LOC_Desc_func = FLocText("CatGiftItemCfgClient", "1281001_LOC_Desc_func", "获取后自动使用，可获得未解锁过的（图鉴编号^C_4-11^）新猫线索1条。"),
      LOC_Desc = FLocText("CatGiftItemCfgClient", "1281001_LOC_Desc", "凯尔喵提供的一份绝密线索，在卡蕾喵任务中携带，会遇到新的卡蕾喵伙伴哦！")
    }
  }
}
