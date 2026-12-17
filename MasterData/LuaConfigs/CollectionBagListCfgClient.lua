local FLocText = UE.FLocText
return {
  count = 3,
  rows = {
    ["1"] = {
      Name = "1",
      SubType = 1,
      LOC_SubTypeName = FLocText("CollectionBagListCfgClient", "1_LOC_SubTypeName", "车牌"),
      Icon = "",
      UnLock = true
    },
    ["2"] = {
      Name = "2",
      SubType = 2,
      LOC_SubTypeName = FLocText("CollectionBagListCfgClient", "2_LOC_SubTypeName", "摆件"),
      Icon = "",
      UnLock = true
    },
    ["3"] = {
      Name = "3",
      SubType = 3,
      LOC_SubTypeName = FLocText("CollectionBagListCfgClient", "3_LOC_SubTypeName", "挂饰"),
      Icon = "",
      UnLock = true
    }
  }
}
