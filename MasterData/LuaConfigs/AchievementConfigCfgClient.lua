local FLocText = UE.FLocText
return {
  count = 1,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      Score = {
        0,
        100,
        500,
        1000,
        1500
      },
      LOC_Name = {
        FLocText("AchievementConfigCfgClient", "1_LOC_Name_Index0", "初芽之杯"),
        FLocText("AchievementConfigCfgClient", "1_LOC_Name_Index1", "银锋之杯"),
        FLocText("AchievementConfigCfgClient", "1_LOC_Name_Index2", "金冠之杯"),
        FLocText("AchievementConfigCfgClient", "1_LOC_Name_Index3", "月华之杯"),
        FLocText("AchievementConfigCfgClient", "1_LOC_Name_Index4", "虹晶之杯")
      },
      Stride = 100,
      AlmostNum = 10,
      MaxLevel = 32,
      LOC_Desc = FLocText("AchievementConfigCfgClient", "1_LOC_Desc", "累计成就积分即可达到对应荣誉里程碑，达到炫彩后每{0}分可进行升级"),
      RewardList = {
        "0;0",
        "2;25;0;0",
        "2;30;0;0",
        "2;40;0;0",
        "2;60;0;0"
      }
    }
  }
}
