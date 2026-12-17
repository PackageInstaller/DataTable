local FLocText = UE.FLocText
return {
  count = 3,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_TabName = FLocText("StickerBGTabCfgClient", "1_LOC_TabName", "爱藏版"),
      TabSort = 1,
      Function = 1
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_TabName = FLocText("StickerBGTabCfgClient", "2_LOC_TabName", "特装版"),
      TabSort = 2,
      Function = 2
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_TabName = FLocText("StickerBGTabCfgClient", "3_LOC_TabName", "纪念版"),
      TabSort = 3,
      Function = 0
    }
  }
}
