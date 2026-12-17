local FLocText = UE.FLocText
return {
  count = 3,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      Order = 1,
      LOC_Name = FLocText("MainStoryChapterGroupCfgClient", "1_LOC_Name", "追逐·交融·Ride ON！"),
      LOC_ID = FLocText("MainStoryChapterGroupCfgClient", "1_LOC_ID", "第一季")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      Order = 2,
      LOC_Name = FLocText("MainStoryChapterGroupCfgClient", "2_LOC_Name", ""),
      LOC_ID = FLocText("MainStoryChapterGroupCfgClient", "2_LOC_ID", "第二季")
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      Order = 3,
      LOC_Name = FLocText("MainStoryChapterGroupCfgClient", "3_LOC_Name", ""),
      LOC_ID = FLocText("MainStoryChapterGroupCfgClient", "3_LOC_ID", "第三季")
    }
  }
}
