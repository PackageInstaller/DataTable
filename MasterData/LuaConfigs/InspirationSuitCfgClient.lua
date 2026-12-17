local FLocText = UE.FLocText
return {
  count = 4,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_Name = FLocText("InspirationSuitCfgClient", "1_LOC_Name", "馈赏协奏"),
      Impacts = {101010}
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_Name = FLocText("InspirationSuitCfgClient", "2_LOC_Name", "心之协奏"),
      Impacts = {102010}
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_Name = FLocText("InspirationSuitCfgClient", "3_LOC_Name", "言语协奏"),
      Impacts = {103010}
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LOC_Name = FLocText("InspirationSuitCfgClient", "4_LOC_Name", "充盈协奏"),
      Impacts = {104010}
    }
  }
}
