local FLocText = UE.FLocText
return {
  count = 8,
  is_array = true,
  rows = {
    {
      Name = "101",
      ID = 101,
      LOC_Name = FLocText("WorldMapProgressCfgClient", "101_LOC_Name", "全部地点"),
      EventTypes = {
        1001,
        1002,
        1003,
        1004,
        1201,
        1202,
        1203,
        3001,
        3002,
        3003,
        3004,
        3005,
        3006,
        3007,
        3008,
        3009,
        4001,
        4002,
        1901,
        1902
      },
      DisPlayTypes = {}
    },
    {
      Name = "102",
      ID = 102,
      LOC_Name = FLocText("WorldMapProgressCfgClient", "102_LOC_Name", "癔兽清理"),
      EventTypes = {
        1001,
        1002,
        1003,
        1004,
        1902
      },
      DisPlayTypes = {
        1001,
        1002,
        1003,
        1004,
        1902
      }
    },
    {
      Name = "103",
      ID = 103,
      LOC_Name = FLocText("WorldMapProgressCfgClient", "103_LOC_Name", "街道探索"),
      EventTypes = {
        1201,
        1202,
        1203,
        4001,
        4002
      },
      DisPlayTypes = {
        1201,
        1202,
        1203,
        4001,
        4002
      }
    },
    {
      Name = "104",
      ID = 104,
      LOC_Name = FLocText("WorldMapProgressCfgClient", "104_LOC_Name", "都市传说"),
      EventTypes = {
        3001,
        3002,
        3003,
        3004,
        3005,
        3006,
        3007,
        3008,
        3009
      },
      DisPlayTypes = {
        3001,
        3002,
        3003,
        3004,
        3005,
        3006,
        3007,
        3008,
        3009
      }
    },
    {
      Name = "105",
      ID = 105,
      LOC_Name = FLocText("WorldMapProgressCfgClient", "105_LOC_Name", "活动关卡"),
      EventTypes = {},
      DisPlayTypes = {}
    },
    {
      Name = "106",
      ID = 106,
      LOC_Name = FLocText("WorldMapProgressCfgClient", "106_LOC_Name", "作战特训"),
      EventTypes = {},
      DisPlayTypes = {
        1101,
        1102,
        1103
      }
    },
    {
      Name = "107",
      ID = 107,
      LOC_Name = FLocText("WorldMapProgressCfgClient", "107_LOC_Name", "区域巡查"),
      EventTypes = {},
      DisPlayTypes = {5001}
    },
    {
      Name = "108",
      ID = 108,
      LOC_Name = FLocText("WorldMapProgressCfgClient", "108_LOC_Name", "癔兽连战"),
      EventTypes = {},
      DisPlayTypes = {1901}
    }
  }
}
