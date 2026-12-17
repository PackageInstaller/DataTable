local FLocText = UE.FLocText
return {
  count = 4,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_Name = FLocText("ArchiveOverviewCfgClient", "1_LOC_Name", "徽记"),
      TabSort = 1,
      JumpKey = ""
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_Name = FLocText("ArchiveOverviewCfgClient", "2_LOC_Name", "机车"),
      TabSort = 2,
      JumpKey = "ToIllustrationVehicle"
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_Name = FLocText("ArchiveOverviewCfgClient", "3_LOC_Name", "藏品"),
      TabSort = 3,
      JumpKey = "ToIllustrationCollection"
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LOC_Name = FLocText("ArchiveOverviewCfgClient", "4_LOC_Name", "怪物"),
      TabSort = 4,
      JumpKey = "ToIllustrationEnemy"
    }
  }
}
