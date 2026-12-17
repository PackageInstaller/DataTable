local FLocText = UE.FLocText
return {
  count = 5,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      JumpKey = "ToMonthlyActivityArea",
      JumpParamString = "",
      LOC_GameplayName = FLocText("MonthlyActivityJumpCfgClient", "1_LOC_GameplayName", "巡游场域")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      JumpKey = "ToMonthlyActivityLobby",
      JumpParamString = [[
{
DefaultTabIndex = 3,
}]],
      LOC_GameplayName = FLocText("MonthlyActivityJumpCfgClient", "2_LOC_GameplayName", "巡游任务")
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      JumpKey = "ToMonthlyActivityContinuousCombatPage",
      JumpParamString = "",
      LOC_GameplayName = FLocText("MonthlyActivityJumpCfgClient", "3_LOC_GameplayName", "癔兽连战")
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      JumpKey = "ToMonthlyActivityLobby",
      JumpParamString = [[
{
DefaultTabIndex = 2,
}]],
      LOC_GameplayName = FLocText("MonthlyActivityJumpCfgClient", "4_LOC_GameplayName", "都市漫步")
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      JumpKey = "ToMonthlyActivityLobby",
      JumpParamString = [[
{
DefaultTabIndex = 2,
}]],
      LOC_GameplayName = FLocText("MonthlyActivityJumpCfgClient", "5_LOC_GameplayName", "限定约会")
    }
  }
}
