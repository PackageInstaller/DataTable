local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 1,
  rows = {
    ["101"] = {
      Name = "101",
      ID = 101,
      LOC_Name = FLocText("SkinWishCfgClient", "101_LOC_Name", "卡蕾多赏"),
      LOC_Desc = FLocText("SkinWishCfgClient", "101_LOC_Desc", "翩翩的蝴蝶漫天飞舞，你看着那月夜下的彩蝶出神……认真练习的亚纪子分外迷人。"),
      LOC_DescPop = FLocText("SkinWishCfgClient", "101_LOC_DescPop", ""),
      Order = 1,
      StartTime = {seconds = 1734120001},
      EndTime = {seconds = 1786651199},
      CostItemId = 1015,
      TotalDraws = 8,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Lobby/EventEntran/T_Dynamic_Lobby_EventEntrance_05.T_Dynamic_Lobby_EventEntrance_05"),
      IconColor = "43091EFF",
      MainWBP = "WBP_SkinWish_MainPanel_Akiko_01",
      PreviewWBP = "WBP_SkinWish_PreviewPanel_Akiko_01"
    }
  }
}
