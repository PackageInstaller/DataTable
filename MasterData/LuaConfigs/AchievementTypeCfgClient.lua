local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 4,
  is_array = true,
  rows = {
    {
      Name = "01",
      ID = "01",
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Common/Icon/T_Common_Tab_Icon_01.T_Common_Tab_Icon_01"),
      WidgetIndex = 0,
      LOC_Name = FLocText("AchievementTypeCfgClient", "01_LOC_Name", "旅程")
    },
    {
      Name = "02",
      ID = "02",
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Common/Icon/T_Common_Tab_Icon_02.T_Common_Tab_Icon_02"),
      WidgetIndex = 1,
      LOC_Name = FLocText("AchievementTypeCfgClient", "02_LOC_Name", "卡蕾多")
    },
    {
      Name = "03",
      ID = "03",
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Common/Icon/T_Common_Tab_Icon_01.T_Common_Tab_Icon_01"),
      WidgetIndex = 2,
      LOC_Name = FLocText("AchievementTypeCfgClient", "03_LOC_Name", "活动")
    },
    {
      Name = "05",
      ID = "05",
      Icon = FGameAssetID(""),
      WidgetIndex = 0,
      LOC_Name = FLocText("AchievementTypeCfgClient", "05_LOC_Name", "巡查成就")
    }
  }
}
