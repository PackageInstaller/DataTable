local FLocText = UE.FLocText
return {
  count = 5,
  rows = {
    ["10000"] = {
      Name = "10000",
      ID = 10000,
      LOC_Name = FLocText("ConditionSolutionCfgClient", "10000_LOC_Name", "合成"),
      JumpKey = "ToWorkshop",
      JumpParamString = [[
{ 
WorkType = 0, 
}]]
    },
    ["10001"] = {
      Name = "10001",
      ID = 10001,
      LOC_Name = FLocText("ConditionSolutionCfgClient", "10001_LOC_Name", "置换"),
      JumpKey = "ToWorkshop",
      JumpParamString = [[
{ 
WorkType = 0, 
}]]
    },
    ["10002"] = {
      Name = "10002",
      ID = 10002,
      LOC_Name = FLocText("ConditionSolutionCfgClient", "10002_LOC_Name", "完成每日任务"),
      JumpKey = "ToActivity",
      JumpParamString = [[
{
    Id = 999,

}]]
    },
    ["10003"] = {
      Name = "10003",
      ID = 10003,
      LOC_Name = FLocText("ConditionSolutionCfgClient", "10003_LOC_Name", "前往场域完成战斗"),
      JumpKey = "ToModeSelection",
      JumpParamString = [[
{

WorldTab = 1
}]]
    },
    ["10004"] = {
      Name = "10004",
      ID = 10004,
      LOC_Name = FLocText("ConditionSolutionCfgClient", "10004_LOC_Name", "通关【作战特训】"),
      JumpKey = "ToCombatTraining",
      JumpParamString = "{ ChapterType = 9,}"
    }
  }
}
