local FLocText = UE.FLocText
return {
  count = 4,
  rows = {
    ["100001"] = {
      Name = "100001",
      PeriodID = 100001,
      LOC_Name = FLocText("PeriodConfigCfgClient", "100001_LOC_Name", "标准周期，1期"),
      PeriodType = 1,
      StartTime = {seconds = 1786564801},
      EndTime = {seconds = 1799283600}
    },
    ["100002"] = {
      Name = "100002",
      PeriodID = 100002,
      LOC_Name = FLocText("PeriodConfigCfgClient", "100002_LOC_Name", "标准周期，2期"),
      PeriodType = 1,
      StartTime = {seconds = 1799283900},
      EndTime = {seconds = 1801098000}
    },
    ["100003"] = {
      Name = "100003",
      PeriodID = 100003,
      LOC_Name = FLocText("PeriodConfigCfgClient", "100003_LOC_Name", "标准周期，3期"),
      PeriodType = 1,
      StartTime = {seconds = 1855598401},
      EndTime = {seconds = 1860609600}
    },
    ["200001"] = {
      Name = "200001",
      PeriodID = 200001,
      LOC_Name = FLocText("PeriodConfigCfgClient", "200001_LOC_Name", "未使用"),
      PeriodType = 2,
      StartTime = {seconds = 1761940801},
      EndTime = {seconds = 1784145600}
    }
  }
}
