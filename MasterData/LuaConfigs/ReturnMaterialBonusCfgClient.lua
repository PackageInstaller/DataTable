local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 3,
  is_array = true,
  rows = {
    {
      Name = "1",
      ID = 1,
      BonusType = 1,
      CategoryType = 3,
      SubType = 1,
      LevelGroup = {},
      BonusRate = 200,
      DailyMaxCount = 18,
      TotalCount = 18,
      LOC_Title = FLocText("ReturnMaterialBonusCfgClient", "1_LOC_Title", "资源搜集"),
      LOC_TipsDescription = FLocText("ReturnMaterialBonusCfgClient", "1_LOC_TipsDescription", "活动期间，通关「资源搜集」任意关卡，可获得双倍材料掉落。活动期间内最多可享受18次加成。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_Level_Img_01.T_Mission_Level_Img_01"),
      JumpKey = "ToCombatTraining",
      JumpParamString = "{ChapterType=9, CombatTrainingID=1}"
    },
    {
      Name = "2",
      ID = 2,
      BonusType = 2,
      CategoryType = 3,
      SubType = 2,
      LevelGroup = {201},
      BonusRate = 200,
      DailyMaxCount = 12,
      TotalCount = 12,
      LOC_Title = FLocText("ReturnMaterialBonusCfgClient", "2_LOC_Title", "机动作战"),
      LOC_TipsDescription = FLocText("ReturnMaterialBonusCfgClient", "2_LOC_TipsDescription", "活动期间，通关「机动作战」任意关卡，可获得双倍藏卡经验掉落。活动期间内最多可享受12次加成。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_Level_Img_02.T_Mission_Level_Img_02"),
      JumpKey = "ToCombatTraining",
      JumpParamString = "{ChapterType=9, CombatTrainingID=2, DungeonsID = 201}"
    },
    {
      Name = "3",
      ID = 3,
      BonusType = 3,
      CategoryType = 3,
      SubType = 2,
      LevelGroup = {202},
      BonusRate = 200,
      DailyMaxCount = 8,
      TotalCount = 8,
      LOC_Title = FLocText("ReturnMaterialBonusCfgClient", "3_LOC_Title", "渗透作战"),
      LOC_TipsDescription = FLocText("ReturnMaterialBonusCfgClient", "3_LOC_TipsDescription", "活动期间，通关「渗透作战」任意关卡，可获得双倍起源言纹掉落。活动期间内最多可享受8次加成。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_Level_Img_03.T_Mission_Level_Img_03"),
      JumpKey = "ToCombatTraining",
      JumpParamString = "{ChapterType=9, CombatTrainingID=2, DungeonsID = 202}"
    }
  }
}
