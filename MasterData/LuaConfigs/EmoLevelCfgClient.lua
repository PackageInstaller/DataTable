local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 5,
  rows = {
    ["1"] = {
      Name = "1",
      EmoID = 1,
      LOC_EmoName = FLocText("EmoLevelCfgClient", "1_LOC_EmoName", "沮丧"),
      EmoMinValue = 0,
      EmoMaxValue = 9,
      EmoIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_5.T_Dynamic_CharaFav_Emoj_5"),
      EmoMiniIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_Mini_5.T_Dynamic_CharaFav_Emoj_Mini_5"),
      EmoMaterial = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaFav/MI_PeelAway_CharaFav05.MI_PeelAway_CharaFav05"),
      DatingEmoIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Icon/T_Dynamic_Dating_Icon_Mood05.T_Dynamic_Dating_Icon_Mood05"),
      EmoFavorValue = 0,
      EmoDownFactor = 0.2,
      RiderGiftWeight = 0,
      DailyMaxValue = 50,
      DailyMaxCount = 5
    },
    ["2"] = {
      Name = "2",
      EmoID = 2,
      LOC_EmoName = FLocText("EmoLevelCfgClient", "2_LOC_EmoName", "郁闷"),
      EmoMinValue = 10,
      EmoMaxValue = 39,
      EmoIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_4.T_Dynamic_CharaFav_Emoj_4"),
      EmoMiniIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_Mini_4.T_Dynamic_CharaFav_Emoj_Mini_4"),
      EmoMaterial = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaFav/MI_PeelAway_CharaFav04.MI_PeelAway_CharaFav04"),
      DatingEmoIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Icon/T_Dynamic_Dating_Icon_Mood04.T_Dynamic_Dating_Icon_Mood04"),
      EmoFavorValue = 0,
      EmoDownFactor = 0.6,
      RiderGiftWeight = 0,
      DailyMaxValue = 50,
      DailyMaxCount = 5
    },
    ["3"] = {
      Name = "3",
      EmoID = 3,
      LOC_EmoName = FLocText("EmoLevelCfgClient", "3_LOC_EmoName", "平和"),
      EmoMinValue = 40,
      EmoMaxValue = 59,
      EmoIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_3.T_Dynamic_CharaFav_Emoj_3"),
      EmoMiniIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_Mini_3.T_Dynamic_CharaFav_Emoj_Mini_3"),
      EmoMaterial = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaFav/MI_PeelAway_CharaFav03.MI_PeelAway_CharaFav03"),
      DatingEmoIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Icon/T_Dynamic_Dating_Icon_Mood03.T_Dynamic_Dating_Icon_Mood03"),
      EmoFavorValue = 0,
      EmoDownFactor = 1.5,
      RiderGiftWeight = 10,
      DailyMaxValue = 50,
      DailyMaxCount = 5
    },
    ["4"] = {
      Name = "4",
      EmoID = 4,
      LOC_EmoName = FLocText("EmoLevelCfgClient", "4_LOC_EmoName", "轻松"),
      EmoMinValue = 60,
      EmoMaxValue = 89,
      EmoIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_2.T_Dynamic_CharaFav_Emoj_2"),
      EmoMiniIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_Mini_2.T_Dynamic_CharaFav_Emoj_Mini_2"),
      EmoMaterial = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaFav/MI_PeelAway_CharaFav02.MI_PeelAway_CharaFav02"),
      DatingEmoIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Icon/T_Dynamic_Dating_Icon_Mood02.T_Dynamic_Dating_Icon_Mood02"),
      EmoFavorValue = 0,
      EmoDownFactor = 1.4,
      RiderGiftWeight = 20,
      DailyMaxValue = 50,
      DailyMaxCount = 5
    },
    ["5"] = {
      Name = "5",
      EmoID = 5,
      LOC_EmoName = FLocText("EmoLevelCfgClient", "5_LOC_EmoName", "愉悦"),
      EmoMinValue = 90,
      EmoMaxValue = 150,
      EmoIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_1.T_Dynamic_CharaFav_Emoj_1"),
      EmoMiniIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Emoj_Mini_1.T_Dynamic_CharaFav_Emoj_Mini_1"),
      EmoMaterial = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaFav/MI_PeelAway_CharaFav01.MI_PeelAway_CharaFav01"),
      DatingEmoIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Icon/T_Dynamic_Dating_Icon_Mood01.T_Dynamic_Dating_Icon_Mood01"),
      EmoFavorValue = 0,
      EmoDownFactor = 1.3,
      RiderGiftWeight = 30,
      DailyMaxValue = 50,
      DailyMaxCount = 5
    }
  }
}
