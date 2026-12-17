local FLocText = UE.FLocText
return {
  count = 3,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      CharaId = 101,
      LOC_Word = FLocText("DesktopCardWordCfgClient", "1_LOC_Word", "")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      CharaId = 101,
      LOC_Word = FLocText("DesktopCardWordCfgClient", "2_LOC_Word", "")
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      CharaId = 102,
      LOC_Word = FLocText("DesktopCardWordCfgClient", "3_LOC_Word", "")
    }
  }
}
