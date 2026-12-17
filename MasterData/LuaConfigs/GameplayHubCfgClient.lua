local FLocText = UE.FLocText
return {
  count = 6,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_TabName = FLocText("GameplayHubCfgClient", "1_LOC_TabName", "巡游活动"),
      IsOpen = true,
      BlueprintName = "WBP_GameplayHub_MonthlyActivity",
      ShowItems = {
        1012,
        1013,
        2
      },
      SubShowItems = {},
      RareItem = 0,
      JumpKey = "ToMonthlyActivityLobby",
      JumpParamString = ""
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_TabName = FLocText("GameplayHubCfgClient", "2_LOC_TabName", "显影行动"),
      IsOpen = true,
      BlueprintName = "WBP_GameplayHub_DailyChallenge",
      ShowItems = {
        1011,
        1012,
        2
      },
      SubShowItems = {},
      RareItem = 0,
      JumpKey = "ToDailyChallenge",
      JumpParamString = ""
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_TabName = FLocText("GameplayHubCfgClient", "3_LOC_TabName", "灭虫计划"),
      IsOpen = true,
      BlueprintName = "WBP_GameplayHub_BossRush",
      ShowItems = {
        1011,
        1012,
        2
      },
      SubShowItems = {2},
      RareItem = 0,
      JumpKey = "ToBossRush",
      JumpParamString = ""
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LOC_TabName = FLocText("GameplayHubCfgClient", "4_LOC_TabName", "大都会巡查"),
      IsOpen = true,
      BlueprintName = "WBP_GameplayHub_Rogue",
      ShowItems = {
        1012,
        2,
        1091825,
        12005
      },
      SubShowItems = {},
      RareItem = 11,
      JumpKey = "ToModeSelection",
      JumpParamString = [[
{
WorldTab = 2
}]]
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      LOC_TabName = FLocText("GameplayHubCfgClient", "5_LOC_TabName", "探索意识海"),
      IsOpen = true,
      BlueprintName = "WBP_GameplayHub_SeaOfConsciousness",
      ShowItems = {2, 1091821},
      SubShowItems = {2},
      RareItem = 1012,
      JumpKey = "ToTower",
      JumpParamString = ""
    },
    ["6"] = {
      Name = "6",
      ID = 6,
      LOC_TabName = FLocText("GameplayHubCfgClient", "6_LOC_TabName", "场域巡查"),
      IsOpen = true,
      BlueprintName = "WBP_GameplayHub_AreaPatrol",
      ShowItems = {1012},
      SubShowItems = {},
      RareItem = 2,
      JumpKey = "ToModeSelection",
      JumpParamString = [[
{
WorldTab = 1
}]]
    }
  }
}
