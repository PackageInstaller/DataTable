local FLocText = UE.FLocText
return {
  count = 3,
  rows = {
    ["1101"] = {
      Name = "1101",
      ID = 1101,
      AttrID = "HP",
      LOC_Name = FLocText("VECoreAttrCfgClient", "1101_LOC_Name", "生命提升"),
      LOC_Desc = FLocText("VECoreAttrCfgClient", "1101_LOC_Desc", "激活后最大生命值增加"),
      lv = {
        1,
        2,
        3
      },
      RequireCnt = {
        5,
        10,
        15
      },
      AttrValue = {
        200.0,
        400.0,
        800.0
      }
    },
    ["1102"] = {
      Name = "1102",
      ID = 1102,
      AttrID = "ATK",
      LOC_Name = FLocText("VECoreAttrCfgClient", "1102_LOC_Name", "攻击提升"),
      LOC_Desc = FLocText("VECoreAttrCfgClient", "1102_LOC_Desc", "激活后最大攻击值增加"),
      lv = {
        1,
        2,
        3
      },
      RequireCnt = {
        5,
        10,
        15
      },
      AttrValue = {
        20.0,
        40.0,
        80.0
      }
    },
    ["1103"] = {
      Name = "1103",
      ID = 1103,
      AttrID = "DEF",
      LOC_Name = FLocText("VECoreAttrCfgClient", "1103_LOC_Name", "防御提升"),
      LOC_Desc = FLocText("VECoreAttrCfgClient", "1103_LOC_Desc", "激活后最大防御值增加"),
      lv = {
        1,
        2,
        3
      },
      RequireCnt = {
        5,
        10,
        15
      },
      AttrValue = {
        10.0,
        20.0,
        40.0
      }
    }
  }
}
