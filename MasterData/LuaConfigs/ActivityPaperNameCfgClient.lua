local FLocText = UE.FLocText
return {
  count = 3,
  is_array = true,
  rows = {
    {
      Name = "1",
      ID = 1,
      LOC_ActivityPaperName = FLocText("ActivityPaperNameCfgClient", "1_LOC_ActivityPaperName", "领航执照考试"),
      ConditionID = 1010,
      Enabled = false
    },
    {
      Name = "2",
      ID = 2,
      LOC_ActivityPaperName = FLocText("ActivityPaperNameCfgClient", "2_LOC_ActivityPaperName", "日常任务"),
      ConditionID = 1010,
      Enabled = true
    },
    {
      Name = "3",
      ID = 3,
      LOC_ActivityPaperName = FLocText("ActivityPaperNameCfgClient", "3_LOC_ActivityPaperName", "限时活动"),
      ConditionID = 1010,
      Enabled = true
    }
  }
}
