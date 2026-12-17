local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 4,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      UnlockID = 2,
      Order = 1,
      LOC_Name = FLocText("CombatTrainingCfgClient", "1_LOC_Name", "资源搜集"),
      TrainingTab = 1,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_AdronIcon_1.T_Mission_AdronIcon_1"),
      ClickAudio = "Play_UI_System_CombatTraining_Resource",
      DungeonsID = {
        101,
        102,
        103,
        104,
        0
      }
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      UnlockID = 3,
      Order = 2,
      LOC_Name = FLocText("CombatTrainingCfgClient", "2_LOC_Name", "战术演练"),
      TrainingTab = 1,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_AdronIcon_2.T_Mission_AdronIcon_2"),
      ClickAudio = "Play_UI_System_CombatTraining_Tactics",
      DungeonsID = {
        201,
        202,
        0
      }
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      UnlockID = 4,
      Order = 3,
      LOC_Name = FLocText("CombatTrainingCfgClient", "3_LOC_Name", "癔兽封锁"),
      TrainingTab = 1,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_AdronIcon_3.T_Mission_AdronIcon_3"),
      ClickAudio = "Play_UI_System_CombatTraining_Tactics",
      DungeonsID = {
        301,
        302,
        0
      }
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      UnlockID = 0,
      Order = 5,
      LOC_Name = FLocText("CombatTrainingCfgClient", "5_LOC_Name", "领航之路"),
      TrainingTab = 3,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_42.T_Map_Icon_42"),
      ClickAudio = "Play_UI_System_CombatTraining_Tactics",
      DungeonsID = {}
    }
  }
}
