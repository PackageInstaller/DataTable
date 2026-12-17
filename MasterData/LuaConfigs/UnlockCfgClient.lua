local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 34,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      Conditions = {},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1_LOC_UnlockTitle", ""),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1_LOC_UnlockTips", ""),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1_LOC_UnlockDesc", ""),
      Order = 1,
      IsShow = false,
      ShowPlatforms = {},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      Conditions = {},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "2_LOC_UnlockTitle", "解锁新玩法"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "2_LOC_UnlockTips", "作战训练：资源收集"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "2_LOC_UnlockDesc", ""),
      Order = 2,
      IsShow = false,
      ShowPlatforms = {},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      Conditions = {},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "3_LOC_UnlockTitle", "解锁新玩法"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "3_LOC_UnlockTips", "作战训练：战术演练"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "3_LOC_UnlockDesc", ""),
      Order = 3,
      IsShow = false,
      ShowPlatforms = {},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      Conditions = {},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "4_LOC_UnlockTitle", "解锁新玩法"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "4_LOC_UnlockTips", "作战训练：癔兽核心"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "4_LOC_UnlockDesc", ""),
      Order = 4,
      IsShow = false,
      ShowPlatforms = {},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      Conditions = {2032, 100701},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "5_LOC_UnlockTitle", "解锁新玩法"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "5_LOC_UnlockTips", "大都会巡查"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "5_LOC_UnlockDesc", ""),
      Order = 5,
      IsShow = false,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Unlock/T_Dynamic_Unlock_Metropolitan-Patrol.T_Dynamic_Unlock_Metropolitan-Patrol"),
      JumpKey = "ToModeSelection",
      JumpParamString = [[
{

WorldTab = 2
}]]
    },
    ["6"] = {
      Name = "6",
      ID = 6,
      Conditions = {2022, 300001},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "6_LOC_UnlockTitle", "解锁新玩法"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "6_LOC_UnlockTips", "灭虫计划"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "6_LOC_UnlockDesc", ""),
      Order = 10,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["7"] = {
      Name = "7",
      ID = 7,
      Conditions = {},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "7_LOC_UnlockTitle", "解锁新功能"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "7_LOC_UnlockTips", "商店"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "7_LOC_UnlockDesc", ""),
      Order = 7,
      IsShow = false,
      ShowPlatforms = {},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["8"] = {
      Name = "8",
      ID = 8,
      Conditions = {2080},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "8_LOC_UnlockTitle", "解锁新功能"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "8_LOC_UnlockTips", "癔兽核心"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "8_LOC_UnlockDesc", ""),
      Order = 8,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["9"] = {
      Name = "9",
      ID = 9,
      Conditions = {1056},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "9_LOC_UnlockTitle", "解锁新功能"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "9_LOC_UnlockTips", "场域"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "9_LOC_UnlockDesc", ""),
      Order = 9,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["10"] = {
      Name = "10",
      ID = 10,
      Conditions = {1056},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "10_LOC_UnlockTitle", "解锁新玩法"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "10_LOC_UnlockTips", "羁绊"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "10_LOC_UnlockDesc", ""),
      Order = 12,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["11"] = {
      Name = "11",
      ID = 11,
      Conditions = {2020},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "11_LOC_UnlockTitle", "解锁新玩法"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "11_LOC_UnlockTips", "意识海"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "11_LOC_UnlockDesc", ""),
      Order = 18,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["12"] = {
      Name = "12",
      ID = 12,
      Conditions = {},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "12_LOC_UnlockTitle", "解锁新玩法"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "12_LOC_UnlockTips", "卡蕾喵"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "12_LOC_UnlockDesc", ""),
      Order = 17,
      IsShow = false,
      ShowPlatforms = {},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["13"] = {
      Name = "13",
      ID = 13,
      Conditions = {1056, 1010},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "13_LOC_UnlockTitle", "解锁新功能"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "13_LOC_UnlockTips", "领航执照"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "13_LOC_UnlockDesc", ""),
      Order = 6,
      IsShow = false,
      ShowPlatforms = {},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["14"] = {
      Name = "14",
      ID = 14,
      Conditions = {2028},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "14_LOC_UnlockTitle", "解锁新系统"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "14_LOC_UnlockTips", "巡游活动"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "14_LOC_UnlockDesc", ""),
      Order = 25,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["15"] = {
      Name = "15",
      ID = 15,
      Conditions = {1013},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "15_LOC_UnlockTitle", "解锁新系统"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "15_LOC_UnlockTips", "天赋激活"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "15_LOC_UnlockDesc", ""),
      Order = 13,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["16"] = {
      Name = "16",
      ID = 16,
      Conditions = {2015},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "16_LOC_UnlockTitle", "解锁新系统"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "16_LOC_UnlockTips", "显影行动"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "16_LOC_UnlockDesc", ""),
      Order = 20,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["17"] = {
      Name = "17",
      ID = 17,
      Conditions = {1013},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "17_LOC_UnlockTitle", "解锁新系统"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "17_LOC_UnlockTips", "藏卡"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "17_LOC_UnlockDesc", ""),
      Order = 19,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1001"] = {
      Name = "1001",
      ID = 1001,
      Conditions = {},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1001_LOC_UnlockTitle", ""),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1001_LOC_UnlockTips", ""),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1001_LOC_UnlockDesc", ""),
      Order = 0,
      IsShow = false,
      ShowPlatforms = {},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1002"] = {
      Name = "1002",
      ID = 1002,
      Conditions = {1010},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1002_LOC_UnlockTitle", "解锁新系统"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1002_LOC_UnlockTips", "活动"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1002_LOC_UnlockDesc", ""),
      Order = 11,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1005"] = {
      Name = "1005",
      ID = 1005,
      Conditions = {2080},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1005_LOC_UnlockTitle", "解锁新系统"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1005_LOC_UnlockTips", "引擎"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1005_LOC_UnlockDesc", ""),
      Order = 14,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1006"] = {
      Name = "1006",
      ID = 1006,
      Conditions = {},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1006_LOC_UnlockTitle", "解锁新系统"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1006_LOC_UnlockTips", "物语"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1006_LOC_UnlockDesc", ""),
      Order = 15,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1007"] = {
      Name = "1007",
      ID = 1007,
      Conditions = {2028},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1007_LOC_UnlockTitle", "解锁新系统"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1007_LOC_UnlockTips", "巡游活动"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1007_LOC_UnlockDesc", ""),
      Order = 16,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1008"] = {
      Name = "1008",
      ID = 1008,
      Conditions = {1010},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1008_LOC_UnlockTitle", "解锁新系统"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1008_LOC_UnlockTips", "世界课题"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1008_LOC_UnlockDesc", ""),
      Order = 26,
      IsShow = false,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1009"] = {
      Name = "1009",
      ID = 1009,
      Conditions = {102101},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1009_LOC_UnlockTitle", "解锁新功能"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1009_LOC_UnlockTips", "桌面陪伴"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1009_LOC_UnlockDesc", ""),
      Order = 31,
      IsShow = true,
      ShowPlatforms = {1},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1021"] = {
      Name = "1021",
      ID = 1021,
      Conditions = {2080},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1021_LOC_UnlockTitle", "解锁新功能"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1021_LOC_UnlockTips", "癔兽核心装备位"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1021_LOC_UnlockDesc", ""),
      Order = 21,
      IsShow = false,
      ShowPlatforms = {},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1022"] = {
      Name = "1022",
      ID = 1022,
      Conditions = {2080},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1022_LOC_UnlockTitle", "解锁新功能"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1022_LOC_UnlockTips", "癔兽核心装备位"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1022_LOC_UnlockDesc", ""),
      Order = 22,
      IsShow = false,
      ShowPlatforms = {},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1023"] = {
      Name = "1023",
      ID = 1023,
      Conditions = {2080},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1023_LOC_UnlockTitle", "解锁新功能"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1023_LOC_UnlockTips", "癔兽核心装备位"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1023_LOC_UnlockDesc", ""),
      Order = 23,
      IsShow = false,
      ShowPlatforms = {},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1024"] = {
      Name = "1024",
      ID = 1024,
      Conditions = {2080},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1024_LOC_UnlockTitle", "解锁新功能"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1024_LOC_UnlockTips", "癔兽核心装备位"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1024_LOC_UnlockDesc", ""),
      Order = 24,
      IsShow = false,
      ShowPlatforms = {},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1025"] = {
      Name = "1025",
      ID = 1025,
      Conditions = {1010},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1025_LOC_UnlockTitle", "解锁新系统"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1025_LOC_UnlockTips", "卡蕾多"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1025_LOC_UnlockDesc", ""),
      Order = 27,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1026"] = {
      Name = "1026",
      ID = 1026,
      Conditions = {},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1026_LOC_UnlockTitle", ""),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1026_LOC_UnlockTips", ""),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1026_LOC_UnlockDesc", ""),
      Order = 0,
      IsShow = false,
      ShowPlatforms = {},
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    },
    ["1027"] = {
      Name = "1027",
      ID = 1027,
      Conditions = {1056},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1027_LOC_UnlockTitle", "解锁新区域"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1027_LOC_UnlockTips", "「文泽区」"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1027_LOC_UnlockDesc", ""),
      Order = 28,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Unlock/T_Dynamic_Unlock_WenzeSquare.T_Dynamic_Unlock_WenzeSquare"),
      JumpKey = "ToModeSelection",
      JumpParamString = [[
{

WorldTab = 1
}]]
    },
    ["1028"] = {
      Name = "1028",
      ID = 1028,
      Conditions = {100702, 2025},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1028_LOC_UnlockTitle", "解锁新区域"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1028_LOC_UnlockTips", "「海川区」"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1028_LOC_UnlockDesc", ""),
      Order = 29,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Unlock/T_Dynamic_Unlock_HaichuanSquare.T_Dynamic_Unlock_HaichuanSquare"),
      JumpKey = "ToModeSelection",
      JumpParamString = [[
{

WorldTab = 1
}]]
    },
    ["1029"] = {
      Name = "1029",
      ID = 1029,
      Conditions = {100705, 2038},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1029_LOC_UnlockTitle", "解锁新区域"),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1029_LOC_UnlockTips", "「多摩区」"),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1029_LOC_UnlockDesc", ""),
      Order = 30,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Unlock/T_Dynamic_Unlock_DuomoSquare.T_Dynamic_Unlock_DuomoSquare"),
      JumpKey = "ToModeSelection",
      JumpParamString = [[
{

WorldTab = 1
}]]
    },
    ["1030"] = {
      Name = "1030",
      ID = 1030,
      Conditions = {300002},
      LOC_UnlockTitle = FLocText("UnlockCfgClient", "1030_LOC_UnlockTitle", ""),
      LOC_UnlockTips = FLocText("UnlockCfgClient", "1030_LOC_UnlockTips", ""),
      LOC_UnlockDesc = FLocText("UnlockCfgClient", "1030_LOC_UnlockDesc", ""),
      Order = 32,
      IsShow = true,
      ShowPlatforms = {
        1,
        2,
        3,
        4
      },
      UnlockImg = FGameAssetID(""),
      JumpKey = "",
      JumpParamString = ""
    }
  }
}
