local FLocText = UE.FLocText
return {
  count = 2,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_Name = FLocText("TypeMatchLocCfgClient", "1_LOC_Name", "克制")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_Name = FLocText("TypeMatchLocCfgClient", "2_LOC_Name", "抵抗")
    }
  }
}
