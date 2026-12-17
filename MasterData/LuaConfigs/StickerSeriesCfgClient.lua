local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 2,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_Name = FLocText("StickerSeriesCfgClient", "1_LOC_Name", "系列1"),
      ShopItem = {101, 102},
      Icon = FGameAssetID("T_Dynamic_DrawBoard_Stickers01"),
      OpenTime = {seconds = 1760054400},
      EndTime = {seconds = 1767110400},
      Number = 10,
      RefreshType = 3,
      ItemReward = {
        {ID = 2, Count = 100}
      }
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_Name = FLocText("StickerSeriesCfgClient", "2_LOC_Name", "系列2"),
      ShopItem = {103, 104},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/DrawBoard/Stickers/T_Dynamic_DrawBoard_Stickers02.T_Dynamic_DrawBoard_Stickers02"),
      OpenTime = {seconds = 1761350400},
      EndTime = {seconds = 1738080000},
      Number = 10,
      RefreshType = 3,
      ItemReward = {
        {ID = 2, Count = 100}
      }
    }
  }
}
