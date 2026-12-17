local FLocText = UE.FLocText
return {
  count = 3,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_Name = FLocText("MonsterPlaceCfgClient", "1_LOC_Name", "地点1")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_Name = FLocText("MonsterPlaceCfgClient", "2_LOC_Name", "地点2")
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_Name = FLocText("MonsterPlaceCfgClient", "3_LOC_Name", "地点3")
    }
  }
}
