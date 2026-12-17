local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 2,
  rows = {
    ["17101"] = {
      Name = "17101",
      ItemId = "17",
      OverrideId = "101",
      Icon = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_XS/T_XS_Prize_4.T_XS_Prize_4"),
      Icon_Big = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_M/Prize/T_Prize_4.T_Prize_4"),
      LOC_Name = FLocText("ItemInfoOverrideCfgClient", "17101_LOC_Name", "里程券")
    },
    ["17102"] = {
      Name = "17102",
      ItemId = "17",
      OverrideId = "102",
      Icon = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_XS/T_XS_Prize_3.T_XS_Prize_3"),
      Icon_Big = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_M/Prize/T_Prize_3.T_Prize_3"),
      LOC_Name = FLocText("ItemInfoOverrideCfgClient", "17102_LOC_Name", "游戏券")
    }
  }
}
