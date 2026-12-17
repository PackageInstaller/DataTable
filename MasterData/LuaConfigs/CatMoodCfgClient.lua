local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 5,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_MoodDesc = FLocText("CatMoodCfgClient", "1_LOC_MoodDesc", "非常差"),
      MoodMiniIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_Mini_7.T_Dynamic_CharaFav_Emoj_Mini_7"),
      PlaceExpRate = 0.5
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_MoodDesc = FLocText("CatMoodCfgClient", "2_LOC_MoodDesc", "差一点"),
      MoodMiniIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_Mini_5.T_Dynamic_CharaFav_Emoj_Mini_5"),
      PlaceExpRate = 0.8
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_MoodDesc = FLocText("CatMoodCfgClient", "3_LOC_MoodDesc", "一般般"),
      MoodMiniIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_Mini_4.T_Dynamic_CharaFav_Emoj_Mini_4"),
      PlaceExpRate = 1.0
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LOC_MoodDesc = FLocText("CatMoodCfgClient", "4_LOC_MoodDesc", "很不错"),
      MoodMiniIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_Mini_3.T_Dynamic_CharaFav_Emoj_Mini_3"),
      PlaceExpRate = 1.2
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      LOC_MoodDesc = FLocText("CatMoodCfgClient", "5_LOC_MoodDesc", "超级好"),
      MoodMiniIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_Mini_1.T_Dynamic_CharaFav_Emoj_Mini_1"),
      PlaceExpRate = 1.5
    }
  }
}
