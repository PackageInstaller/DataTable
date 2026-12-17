local FLocText = UE.FLocText
return {
  count = 132,
  rows = {
    ["1001"] = {
      Name = "二进制饺子",
      ID = 1001,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1001_LOC_ApplyText1", "恢复生命值。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1001_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1001_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1001_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1001_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 4,
          Param1 = 30,
          ReqEventId = 17
        }
      },
      Buffs = {}
    },
    ["1002"] = {
      Name = "猫爪会员-黑卡",
      ID = 1002,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1002_LOC_ApplyText1", "获得选择印记机会。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1002_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1002_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1002_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1002_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 61,
          Param1 = 22001,
          Param2 = 1,
          Param3 = 3,
          ReqEventId = 4
        }
      },
      Buffs = {}
    },
    ["1003"] = {
      Name = "电子木天蓼",
      ID = 1003,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1003_LOC_ApplyText1", "商店出现概率提升。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1003_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1003_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1003_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1003_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 1,
          Param1 = 200,
          ReqEventId = 1
        }
      }
    },
    ["1004"] = {
      Name = "泡泡存钱罐",
      ID = 1004,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1004_LOC_ApplyText1", "异态原核增加。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1004_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1004_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1004_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1004_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 5,
          Param1 = 5,
          ReqEventId = 31
        }
      },
      Buffs = {}
    },
    ["1005"] = {
      Name = "时空口袋",
      ID = 1005,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1005_LOC_ApplyText1", "商品价格降低。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1005_LOC_ApplyText2", "商店永不售空。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1005_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1005_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1005_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {Type = 2, ReqEventId = 1},
        {
          Type = 3,
          Param1 = 10,
          ReqEventId = 1
        }
      }
    },
    ["1006"] = {
      Name = "糯米丸子星",
      ID = 1006,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1006_LOC_ApplyText1", "生命值上限提升。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1006_LOC_ApplyText2", "生命值上限提升。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1006_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1006_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1006_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 74,
          Param1 = 1025,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1007"] = {
      Name = "混沌口袋",
      ID = 1007,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1007_LOC_ApplyText1", "获得免费重置次数。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1007_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1007_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1007_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1007_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 10,
          Param1 = 1,
          ReqEventId = 1
        }
      }
    },
    ["1008"] = {
      Name = "黄金的太阳",
      ID = 1008,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1008_LOC_ApplyText1", "增加可选印记数量。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1008_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1008_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1008_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1008_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 18,
          Param1 = 1,
          ReqEventId = 1
        }
      }
    },
    ["1009"] = {
      Name = "",
      ID = 1009,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1009_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1009_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1009_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1009_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1009_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 2,
          Param1 = 3,
          Param2 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1010"] = {
      Name = "",
      ID = 1010,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1010_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1010_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1010_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1010_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1010_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 3,
          Param1 = 3,
          Param2 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1011"] = {
      Name = "",
      ID = 1011,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1011_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1011_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1011_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1011_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1011_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 10,
          Param1 = 2,
          ReqEventId = 4
        }
      },
      Buffs = {}
    },
    ["1012"] = {
      Name = "",
      ID = 1012,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1012_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1012_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1012_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1012_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1012_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 10,
          Param1 = 1,
          ReqEventId = 17,
          ReqConditionId = 101001
        }
      },
      Buffs = {}
    },
    ["1013"] = {
      Name = "",
      ID = 1013,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1013_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1013_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1013_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1013_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1013_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 10,
          Param1 = 1,
          ReqEventId = 16,
          ReqConditionId = 101001
        }
      },
      Buffs = {}
    },
    ["1014"] = {
      Name = "电话连线",
      ID = 1014,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1014_LOC_ApplyText1", "尝试邀请联系人。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1014_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1014_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1014_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1014_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 6,
          Param1 = 35,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1015"] = {
      Name = "小猪存钱罐",
      ID = 1015,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1015_LOC_ApplyText1", "获得大量异态原核。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1015_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1015_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1015_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1015_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 7,
          Param1 = 300,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1016"] = {
      Name = "金铲铲",
      ID = 1016,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1016_LOC_ApplyText1", "获得选择印记机会。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1016_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1016_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1016_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1016_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 61,
          Param1 = 22001,
          Param2 = 1,
          Param3 = 3,
          ReqEventId = 19,
          ReqConditionId = 101002
        }
      },
      Buffs = {}
    },
    ["1017"] = {
      Name = "银铲铲",
      ID = 1017,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1017_LOC_ApplyText1", "获得选择造物机会。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1017_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1017_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1017_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1017_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 61,
          Param1 = 30001,
          Param2 = 2,
          Param3 = 3,
          ReqEventId = 20
        }
      },
      Buffs = {}
    },
    ["1018"] = {
      Name = "盾构机核心",
      ID = 1018,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1018_LOC_ApplyText1", "转换免单机会。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1018_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1018_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1018_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1018_LOC_ApplyText5", ""),
      bHideRemainCount = true,
      Effects = {
        {
          Type = 76,
          Param1 = 200,
          ReqEventId = 23,
          MaxApplyCount = 3
        }
      },
      Buffs = {}
    },
    ["1019"] = {
      Name = "宝虫",
      ID = 1019,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1019_LOC_ApplyText1", "恢复生命值。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1019_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1019_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1019_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1019_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 4,
          Param1 = 10,
          ReqEventId = 11
        }
      },
      Buffs = {}
    },
    ["1020"] = {
      Name = "肌肉电视猫",
      ID = 1020,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1020_LOC_ApplyText1", "异态原核获取提升。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1020_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1020_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1020_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1020_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 16,
          Param1 = 30,
          ReqEventId = 1
        }
      }
    },
    ["1021"] = {
      Name = "涡轮老太拉风墨镜",
      ID = 1021,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1021_LOC_ApplyText1", "稀有印记概率提升。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1021_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1021_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1021_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1021_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 21,
          Param1 = 50,
          Param2 = 5,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1022"] = {
      Name = "红色缎带",
      ID = 1022,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1022_LOC_ApplyText1", "携带RIDER一同加入。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1022_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1022_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1022_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1022_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 20,
          Param1 = 75,
          ReqEventId = 1,
          MaxApplyCount = 5
        }
      },
      Buffs = {}
    },
    ["1023"] = {
      Name = "猫爪会员-金卡",
      ID = 1023,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1023_LOC_ApplyText1", "印记价格降低。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1023_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1023_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1023_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1023_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 40,
          Param1 = 30,
          ReqEventId = 1
        }
      }
    },
    ["1024"] = {
      Name = "弱点放大镜",
      ID = 1024,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1024_LOC_ApplyText1", "获得弱点印记。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1024_LOC_ApplyText2", "弱点印记概率提升。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1024_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1024_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1024_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 13,
          Param1 = 1,
          Param2 = 22541,
          Param3 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {
        {
          Type = 19,
          Param1 = 100,
          ReqEventId = 1
        }
      }
    },
    ["1025"] = {
      Name = "大天使的气息",
      ID = 1025,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1025_LOC_ApplyText1", "获得治疗印记。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1025_LOC_ApplyText2", "治疗印记概率提升。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1025_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1025_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1025_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 13,
          Param1 = 1,
          Param2 = 22551,
          Param3 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {
        {
          Type = 20,
          Param1 = 100,
          ReqEventId = 1
        }
      }
    },
    ["1026"] = {
      Name = "信仰之盾",
      ID = 1026,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1026_LOC_ApplyText1", "获得护盾印记。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1026_LOC_ApplyText2", "护盾印记概率提升。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1026_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1026_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1026_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 13,
          Param1 = 1,
          Param2 = 22561,
          Param3 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {
        {
          Type = 21,
          Param1 = 100,
          ReqEventId = 1
        }
      }
    },
    ["1027"] = {
      Name = "狂战士项链",
      ID = 1027,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1027_LOC_ApplyText1", "获得暴击印记。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1027_LOC_ApplyText2", "暴击印记概率提升。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1027_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1027_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1027_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 13,
          Param1 = 1,
          Param2 = 22521,
          Param3 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {
        {
          Type = 22,
          Param1 = 100,
          ReqEventId = 1
        }
      }
    },
    ["1028"] = {
      Name = "总攻号角",
      ID = 1028,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1028_LOC_ApplyText1", "获得总攻印记。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1028_LOC_ApplyText2", "总攻印记概率提升。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1028_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1028_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1028_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 13,
          Param1 = 1,
          Param2 = 22531,
          Param3 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {
        {
          Type = 23,
          Param1 = 100,
          ReqEventId = 1
        }
      }
    },
    ["1029"] = {
      Name = "军用能量棒",
      ID = 1029,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1029_LOC_ApplyText1", "获得异常印记。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1029_LOC_ApplyText2", "异常印记概率提升。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1029_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1029_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1029_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 13,
          Param1 = 1,
          Param2 = 22581,
          Param3 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {
        {
          Type = 24,
          Param1 = 100,
          ReqEventId = 1
        }
      }
    },
    ["1030"] = {
      Name = "鬼手的金戒指",
      ID = 1030,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1030_LOC_ApplyText1", "攻击力提升。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1030_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1030_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1030_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1030_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 23,
          Param1 = 1023,
          Param2 = 100,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1031"] = {
      Name = "",
      ID = 1031,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1031_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1031_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1031_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1031_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1031_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 16,
          Param1 = 50,
          Param2 = 30,
          ReqEventId = 18
        }
      },
      Buffs = {}
    },
    ["1032"] = {
      Name = "零售疗法",
      ID = 1032,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1032_LOC_ApplyText1", "回能效率提高。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1032_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1032_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1032_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1032_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 75,
          Param1 = 200,
          Param2 = 1026,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1033"] = {
      Name = "差分魔方",
      ID = 1033,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1033_LOC_ApplyText1", "获得造物选择机会。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1033_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1033_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1033_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1033_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 9,
          Param1 = 30001,
          Param2 = 3,
          ReqEventId = 1,
          MaxApplyCount = 2
        }
      },
      Buffs = {}
    },
    ["1034"] = {
      Name = "",
      ID = 1034,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1034_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1034_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1034_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1034_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1034_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 17,
          Param1 = 50,
          Param2 = 200,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1035"] = {
      Name = "赛博纸杯电话",
      ID = 1035,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1035_LOC_ApplyText1", "邀请RIDER。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1035_LOC_ApplyText2", "获得异态原核。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1035_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1035_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1035_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 19,
          Param1 = 8,
          Param2 = 200,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1036"] = {
      Name = "",
      ID = 1036,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1036_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1036_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1036_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1036_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1036_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 24,
          Param1 = 2,
          Param2 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1037"] = {
      Name = "",
      ID = 1037,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1037_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1037_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1037_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1037_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1037_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 25,
          Param1 = 1,
          ReqEventId = 7,
          ReqConditionId = 101001
        }
      },
      Buffs = {}
    },
    ["1038"] = {
      Name = "",
      ID = 1038,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1038_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1038_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1038_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1038_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1038_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 24,
          Param1 = 1,
          Param2 = 1,
          ReqEventId = 21
        }
      },
      Buffs = {}
    },
    ["1039"] = {
      Name = "异态原核矿机",
      ID = 1039,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1039_LOC_ApplyText1", "获得异态原核。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1039_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1039_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1039_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1039_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 26,
          Param1 = 4,
          ReqEventId = 17
        }
      },
      Buffs = {}
    },
    ["1040"] = {
      Name = "VIP会员卡",
      ID = 1040,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1040_LOC_ApplyText1", "获得免单机会。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1040_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1040_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1040_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1040_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 29,
          Param1 = 3,
          ReqEventId = 1
        }
      }
    },
    ["1041"] = {
      Name = "独行者手册",
      ID = 1041,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1041_LOC_ApplyText1", "成功率固定为50%。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1041_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1041_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1041_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1041_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 27,
          Param1 = 1,
          Param2 = 50,
          ReqEventId = 1,
          MaxApplyCount = 10
        }
      },
      Buffs = {}
    },
    ["1042"] = {
      Name = "性格互补器",
      ID = 1042,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1042_LOC_ApplyText1", "事件必定成功。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1042_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1042_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1042_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1042_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 28,
          ReqEventId = 1,
          MaxApplyCount = 2
        }
      },
      Buffs = {}
    },
    ["1043"] = {
      Name = "贪心算法",
      ID = 1043,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1043_LOC_ApplyText1", "异态原核获取提升。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1043_LOC_ApplyText2", "商品价格上涨。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1043_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1043_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1043_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 16,
          Param1 = 40,
          ReqEventId = 1
        },
        {
          Type = 30,
          Param1 = 20,
          ReqEventId = 1
        }
      }
    },
    ["1044"] = {
      Name = "团建策划书",
      ID = 1044,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1044_LOC_ApplyText1", "攻击力提升。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1044_LOC_ApplyText2", "攻击力提升。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1044_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1044_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1044_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 29,
          Param1 = 1024,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1045"] = {
      Name = "合影相框",
      ID = 1045,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1045_LOC_ApplyText1", "异态原核获取提升。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1045_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1045_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1045_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1045_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 37,
          Param1 = 3,
          ReqEventId = 1
        }
      }
    },
    ["1046"] = {
      Name = "回溯磁带",
      ID = 1046,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1046_LOC_ApplyText1", "重新进行判定。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1046_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1046_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1046_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1046_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 37,
          ReqEventId = 1,
          MaxApplyCount = 2
        }
      },
      Buffs = {}
    },
    ["1047"] = {
      Name = "安神药片",
      ID = 1047,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1047_LOC_ApplyText1", "恢复RIDER行动力。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1047_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1047_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1047_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1047_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 34,
          Param1 = 4,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1048"] = {
      Name = "异色拼图",
      ID = 1048,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1048_LOC_ApplyText1", "获得随机印记。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1048_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1048_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1048_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1048_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 35,
          Param1 = 15,
          Param2 = 20000,
          Param3 = 1,
          ReqEventId = 7
        }
      },
      Buffs = {}
    },
    ["1049"] = {
      Name = "联合战术板",
      ID = 1049,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1049_LOC_ApplyText1", "获得造物选择机会。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1049_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1049_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1049_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1049_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 36,
          Param1 = 30001,
          Param2 = 15,
          Param3 = 20,
          Param4 = 30,
          Param5 = 3,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1050"] = {
      Name = "通勤优惠券",
      ID = 1050,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1050_LOC_ApplyText1", "恢复行动力。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1050_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1050_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1050_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1050_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 39,
          Param1 = 200,
          Param2 = 2,
          Param3 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1051"] = {
      Name = "预付券",
      ID = 1051,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1051_LOC_ApplyText1", "降低行动力消耗。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1051_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1051_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1051_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1051_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 38,
          Param1 = 4,
          Param2 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1052"] = {
      Name = "早班闹钟",
      ID = 1052,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1052_LOC_ApplyText1", "降低行动力消耗。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1052_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1052_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1052_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1052_LOC_ApplyText5", ""),
      bHideRemainCount = true,
      Effects = {
        {
          Type = 40,
          Param1 = 2,
          ReqEventId = 23
        }
      },
      Buffs = {}
    },
    ["1053"] = {
      Name = "后备能源",
      ID = 1053,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1053_LOC_ApplyText1", "提高行动力上限。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1053_LOC_ApplyText2", "恢复行动力。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1053_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1053_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1053_LOC_ApplyText5", ""),
      bHideRemainCount = true,
      Effects = {
        {
          Type = 41,
          Param1 = 1,
          Param2 = 3,
          Param3 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1054"] = {
      Name = "缓存命中",
      ID = 1054,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1054_LOC_ApplyText1", "降低行动力消耗。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1054_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1054_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1054_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1054_LOC_ApplyText5", ""),
      bHideRemainCount = true,
      Effects = {
        {
          Type = 42,
          Param1 = 2,
          Param2 = 1,
          ReqEventId = 31
        }
      },
      Buffs = {}
    },
    ["1055"] = {
      Name = "调休单",
      ID = 1055,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1055_LOC_ApplyText1", "仍可参与1次事件。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1055_LOC_ApplyText2", "降低行动力恢复。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1055_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1055_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1055_LOC_ApplyText5", ""),
      bHideRemainCount = true,
      Effects = {
        {
          Type = 43,
          Param1 = 1,
          ReqEventId = 1
        },
        {
          Type = 44,
          Param1 = 1,
          Param2 = 2,
          ReqEventId = 6
        }
      },
      Buffs = {}
    },
    ["1056"] = {
      Name = "满勤奖章",
      ID = 1056,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1056_LOC_ApplyText1", "获得异态原核。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1056_LOC_ApplyText2", "恢复行动力。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1056_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1056_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1056_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 45,
          Param1 = 50,
          Param2 = 2,
          Param3 = 1,
          ReqEventId = 24
        }
      },
      Buffs = {}
    },
    ["1057"] = {
      Name = "末班车票",
      ID = 1057,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1057_LOC_ApplyText1", "恢复行动力。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1057_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1057_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1057_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1057_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 46,
          Param1 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1058"] = {
      Name = "加班补给",
      ID = 1058,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1058_LOC_ApplyText1", "获得MBTI经验。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1058_LOC_ApplyText2", "获得MBTI经验。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1058_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1058_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1058_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 47,
          Param1 = 1,
          Param2 = 1,
          Param3 = 0,
          Param4 = 3,
          ReqEventId = 31
        }
      },
      Buffs = {}
    },
    ["1059"] = {
      Name = "回收熔炉",
      ID = 1059,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1059_LOC_ApplyText1", "随机印记升级。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1059_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1059_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1059_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1059_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 24,
          Param1 = 1,
          Param2 = 1,
          ReqEventId = 25
        }
      },
      Buffs = {}
    },
    ["1060"] = {
      Name = "玩具型推币机",
      ID = 1060,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1060_LOC_ApplyText1", "获得异态原核。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1060_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1060_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1060_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1060_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 7,
          Param1 = 200,
          ReqEventId = 4
        }
      },
      Buffs = {}
    },
    ["1061"] = {
      Name = "试用样品",
      ID = 1061,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1061_LOC_ApplyText1", "获得随机造物。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1061_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1061_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1061_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1061_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 13,
          Param1 = 2,
          Param2 = 30001,
          Param3 = 1,
          ReqEventId = 4
        }
      },
      Buffs = {}
    },
    ["1062"] = {
      Name = "许愿池",
      ID = 1062,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1062_LOC_ApplyText1", "无法获得异态原核。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1062_LOC_ApplyText2", "事件必定成功。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1062_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1062_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1062_LOC_ApplyText5", ""),
      bHideRemainCount = true,
      Effects = {
        {
          Type = 48,
          Param1 = 2,
          Param2 = 100,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1063"] = {
      Name = "门禁卡",
      ID = 1063,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1063_LOC_ApplyText1", "额外见闻事件。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1063_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1063_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1063_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1063_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 49,
          Param1 = 0,
          Param2 = 2,
          ReqEventId = 8
        }
      },
      Buffs = {}
    },
    ["1064"] = {
      Name = "还是我的回合",
      ID = 1064,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1064_LOC_ApplyText1", "额外战斗事件。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1064_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1064_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1064_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1064_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 49,
          Param1 = 1,
          Param2 = 1,
          ReqEventId = 8
        }
      },
      Buffs = {}
    },
    ["1065"] = {
      Name = "社团招新传单",
      ID = 1065,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1065_LOC_ApplyText1", "获得MBTI经验。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1065_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1065_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1065_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1065_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 50,
          Param1 = 3,
          Param2 = 1,
          Param3 = 1,
          Param4 = 0,
          ReqEventId = 31
        }
      },
      Buffs = {}
    },
    ["1066"] = {
      Name = "我独自升级",
      ID = 1066,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1066_LOC_ApplyText1", "获得MBTI经验。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1066_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1066_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1066_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1066_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 50,
          Param1 = 3,
          Param2 = 0,
          Param3 = 1,
          Param4 = 1,
          ReqEventId = 31
        }
      },
      Buffs = {}
    },
    ["1067"] = {
      Name = "复盘记录",
      ID = 1067,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1067_LOC_ApplyText1", "不消耗行动力。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1067_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1067_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1067_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1067_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 51,
          Param1 = 2,
          Param2 = 1,
          Param3 = 100,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1068"] = {
      Name = "灵感棱镜",
      ID = 1068,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1068_LOC_ApplyText1", "不消耗行动力。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1068_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1068_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1068_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1068_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 52,
          Param1 = 2,
          Param2 = 0,
          Param3 = 30,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1069"] = {
      Name = "逻辑算尺",
      ID = 1069,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1069_LOC_ApplyText1", "判定成功率提升。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1069_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1069_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1069_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1069_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 53,
          Param1 = 1,
          Param2 = 0,
          Param3 = 10,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1070"] = {
      Name = "直觉罗盘",
      ID = 1070,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1070_LOC_ApplyText1", "失败变为成功。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1070_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1070_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1070_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1070_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 54,
          Param1 = 1,
          Param2 = 1,
          Param3 = 10,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1071"] = {
      Name = "行程规划表",
      ID = 1071,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1071_LOC_ApplyText1", "额外见闻事件。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1071_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1071_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1071_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1071_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 55,
          Param1 = 0,
          Param2 = 0,
          Param3 = 4,
          ReqEventId = 24
        }
      },
      Buffs = {}
    },
    ["1072"] = {
      Name = "俄罗斯轮盘",
      ID = 1072,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1072_LOC_ApplyText1", "恢复生命值。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1072_LOC_ApplyText2", "降低生命值。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1072_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1072_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1072_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 56,
          Param1 = 83,
          Param2 = 30,
          Param3 = 17,
          Param4 = 50,
          ReqEventId = 3
        }
      },
      Buffs = {}
    },
    ["1073"] = {
      Name = "薛定谔的快递",
      ID = 1073,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1073_LOC_ApplyText1", "获得多个随机印记。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1073_LOC_ApplyText2", "获得随机印记。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1073_LOC_ApplyText3", "失去随机印记。"),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1073_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1073_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 57,
          Param1 = 20000,
          Param2 = 25,
          Param3 = 3,
          Param4 = 60,
          Param5 = 1,
          Param6 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1074"] = {
      Name = "刮刮乐彩票",
      ID = 1074,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1074_LOC_ApplyText1", "获得多个随机造物。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1074_LOC_ApplyText2", "获得随机造物。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1074_LOC_ApplyText3", "无事发生。"),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1074_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1074_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 58,
          Param1 = 30001,
          Param2 = 15,
          Param3 = 3,
          Param4 = 55,
          Param5 = 1,
          Param6 = 0,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1075"] = {
      Name = "潘多拉魔盒",
      ID = 1075,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1075_LOC_ApplyText1", "获得异态原核。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1075_LOC_ApplyText2", "失去随机印记。"),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1075_LOC_ApplyText3", "获得随机造物。"),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1075_LOC_ApplyText4", "降低生命值。"),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1075_LOC_ApplyText5", "恢复生命值。"),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 59,
          Param1 = 2,
          Param2 = 150,
          Param3 = 1,
          Param4 = 30001,
          Param5 = 1,
          Param6 = 20,
          ReqEventId = 23
        }
      },
      Buffs = {}
    },
    ["1076"] = {
      Name = "临时货架",
      ID = 1076,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1076_LOC_ApplyText1", "额外可购买商品。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1076_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1076_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1076_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1076_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 60,
          Param1 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["1077"] = {
      Name = "汇兑单据",
      ID = 1077,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1077_LOC_ApplyText1", "消耗行动力换取异态原核。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1077_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1077_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1077_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1077_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 71,
          Param1 = 2,
          Param2 = 2,
          Param3 = 200,
          Param4 = 3,
          ReqEventId = 5
        }
      },
      Buffs = {}
    },
    ["1078"] = {
      Name = "随心签",
      ID = 1078,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1078_LOC_ApplyText1", "获得刷新事件机会。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1078_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1078_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1078_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1078_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 70,
          Param1 = 0,
          Param2 = 1,
          Param3 = 1,
          ReqEventId = 24,
          MaxApplyCount = 3
        }
      },
      Buffs = {}
    },
    ["1079"] = {
      Name = "满溢之泉",
      ID = 1079,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1079_LOC_ApplyText1", "获得异态原核。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1079_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1079_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1079_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1079_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 77,
          Param1 = 5,
          ReqEventId = 23
        }
      },
      Buffs = {}
    },
    ["1080"] = {
      Name = "余烬之刃",
      ID = 1080,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1080_LOC_ApplyText1", "获得异态原核。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1080_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1080_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1080_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1080_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 78,
          Param1 = 100,
          Param2 = 1,
          ReqEventId = 29
        }
      },
      Buffs = {}
    },
    ["1081"] = {
      Name = "起搏器",
      ID = 1081,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "1081_LOC_ApplyText1", "RIDER复活。"),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "1081_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "1081_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "1081_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "1081_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 79,
          ReqEventId = 1,
          MaxApplyCount = 1
        }
      },
      Buffs = {}
    },
    ["2001"] = {
      Name = "救死扶伤",
      ID = 2001,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2001_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2001_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2001_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2001_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2001_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {Type = 5, ReqEventId = 1}
      }
    },
    ["2002"] = {
      Name = "生命强化Ⅰ",
      ID = 2002,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2002_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2002_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2002_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2002_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2002_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1004,
          ReqEventId = 1
        }
      }
    },
    ["2003"] = {
      Name = "攻击强化Ⅰ",
      ID = 2003,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2003_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2003_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2003_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2003_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2003_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1005,
          ReqEventId = 1
        }
      }
    },
    ["2004"] = {
      Name = "防御强化Ⅰ",
      ID = 2004,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2004_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2004_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2004_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2004_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2004_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1006,
          ReqEventId = 1
        }
      }
    },
    ["2005"] = {
      Name = "",
      ID = 2005,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2005_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2005_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2005_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2005_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2005_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 8,
          Param1 = 1,
          ReqEventId = 1
        }
      }
    },
    ["2006"] = {
      Name = "",
      ID = 2006,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2006_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2006_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2006_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2006_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2006_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 7,
          Param1 = 1,
          ReqEventId = 1
        }
      }
    },
    ["2007"] = {
      Name = "暴击强化",
      ID = 2007,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2007_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2007_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2007_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2007_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2007_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1007,
          ReqEventId = 1
        }
      }
    },
    ["2008"] = {
      Name = "能量回复",
      ID = 2008,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2008_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2008_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2008_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2008_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2008_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1008,
          ReqEventId = 1
        }
      }
    },
    ["2009"] = {
      Name = "暴伤强化",
      ID = 2009,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2009_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2009_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2009_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2009_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2009_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1009,
          ReqEventId = 1
        }
      }
    },
    ["2010"] = {
      Name = "幸运邀约",
      ID = 2010,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2010_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2010_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2010_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2010_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2010_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 27,
          Param1 = 10,
          ReqEventId = 1
        }
      }
    },
    ["2011"] = {
      Name = "亲密邀约",
      ID = 2011,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2011_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2011_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2011_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2011_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2011_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 18,
          Param1 = 8,
          ReqEventId = 1,
          MaxApplyCount = 1
        }
      },
      Buffs = {}
    },
    ["2012"] = {
      Name = "生命强化Ⅱ",
      ID = 2012,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2012_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2012_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2012_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2012_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2012_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1010,
          ReqEventId = 1
        }
      }
    },
    ["2013"] = {
      Name = "攻击强化Ⅱ",
      ID = 2013,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2013_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2013_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2013_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2013_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2013_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1011,
          ReqEventId = 1
        }
      }
    },
    ["2014"] = {
      Name = "防御强化Ⅱ",
      ID = 2014,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2014_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2014_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2014_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2014_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2014_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1012,
          ReqEventId = 1
        }
      }
    },
    ["2015"] = {
      Name = "",
      ID = 2015,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2015_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2015_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2015_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2015_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2015_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 6,
          Param1 = 10,
          ReqEventId = 1
        }
      }
    },
    ["2016"] = {
      Name = "伤害强化",
      ID = 2016,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2016_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2016_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2016_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2016_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2016_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1013,
          ReqEventId = 1
        }
      }
    },
    ["2017"] = {
      Name = "治疗强化",
      ID = 2017,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2017_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2017_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2017_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2017_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2017_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1014,
          ReqEventId = 1
        }
      }
    },
    ["2018"] = {
      Name = "护盾强化",
      ID = 2018,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2018_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2018_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2018_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2018_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2018_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1015,
          ReqEventId = 1
        }
      }
    },
    ["2019"] = {
      Name = "黑市频道A",
      ID = 2019,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2019_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2019_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2019_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2019_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2019_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 11,
          Param1 = 20,
          ReqEventId = 1
        }
      }
    },
    ["2020"] = {
      Name = "黑市频道B",
      ID = 2020,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2020_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2020_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2020_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2020_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2020_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 12,
          Param1 = 60,
          ReqEventId = 1
        }
      }
    },
    ["2021"] = {
      Name = "生命强化Ⅲ",
      ID = 2021,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2021_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2021_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2021_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2021_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2021_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1016,
          ReqEventId = 1
        }
      }
    },
    ["2022"] = {
      Name = "攻击强化Ⅲ",
      ID = 2022,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2022_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2022_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2022_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2022_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2022_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1017,
          ReqEventId = 1
        }
      }
    },
    ["2023"] = {
      Name = "防御强化Ⅲ",
      ID = 2023,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2023_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2023_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2023_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2023_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2023_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1018,
          ReqEventId = 1
        }
      }
    },
    ["2024"] = {
      Name = "",
      ID = 2024,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2024_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2024_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2024_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2024_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2024_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 21,
          Param1 = 50,
          Param2 = 5,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["2025"] = {
      Name = "热烈强化",
      ID = 2025,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2025_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2025_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2025_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2025_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2025_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1019,
          ReqEventId = 1
        }
      }
    },
    ["2026"] = {
      Name = "宁静强化",
      ID = 2026,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2026_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2026_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2026_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2026_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2026_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1020,
          ReqEventId = 1
        }
      }
    },
    ["2027"] = {
      Name = "理智强化",
      ID = 2027,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2027_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2027_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2027_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2027_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2027_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1021,
          ReqEventId = 1
        }
      }
    },
    ["2028"] = {
      Name = "信念强化",
      ID = 2028,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2028_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2028_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2028_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2028_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2028_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 17,
          Param1 = 1022,
          ReqEventId = 1
        }
      }
    },
    ["2029"] = {
      Name = "异常响应A",
      ID = 2029,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2029_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2029_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2029_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2029_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2029_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 25,
          Param1 = 10,
          ReqEventId = 1
        },
        {
          Type = 38,
          Param1 = 30,
          ReqEventId = 1
        }
      }
    },
    ["2030"] = {
      Name = "惊喜访客",
      ID = 2030,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2030_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2030_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2030_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2030_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2030_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 22,
          Param1 = 10,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["2031"] = {
      Name = "",
      ID = 2031,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2031_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2031_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2031_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2031_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2031_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 30,
          Param1 = 2,
          Param2 = 5,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["2032"] = {
      Name = "重校模块B",
      ID = 2032,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2032_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2032_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2032_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2032_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2032_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 31,
          ReqEventId = 1,
          MaxApplyCount = 2
        },
        {
          Type = 32,
          ReqEventId = 1,
          MaxApplyCount = 2
        }
      },
      Buffs = {}
    },
    ["2033"] = {
      Name = "战前准备",
      ID = 2033,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2033_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2033_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2033_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2033_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2033_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 72,
          Param1 = 2,
          Param2 = 2,
          ReqEventId = 8
        }
      },
      Buffs = {}
    },
    ["2034"] = {
      Name = "异常响应B",
      ID = 2034,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2034_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2034_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2034_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2034_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2034_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 31,
          Param1 = 10,
          ReqEventId = 1
        },
        {
          Type = 39,
          Param1 = 10,
          ReqEventId = 1
        }
      }
    },
    ["2035"] = {
      Name = "避险本能",
      ID = 2035,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2035_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2035_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2035_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2035_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2035_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 32,
          Param1 = 50,
          ReqEventId = 1
        }
      }
    },
    ["2036"] = {
      Name = "巡查回执A",
      ID = 2036,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2036_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2036_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2036_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2036_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2036_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 7,
          Param1 = 10,
          ReqEventId = 22
        }
      },
      Buffs = {}
    },
    ["2037"] = {
      Name = "巡查回执B",
      ID = 2037,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2037_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2037_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2037_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2037_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2037_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 7,
          Param1 = 10,
          ReqEventId = 17
        }
      },
      Buffs = {}
    },
    ["2038"] = {
      Name = "共鸣信标A",
      ID = 2038,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2038_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2038_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2038_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2038_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2038_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 33,
          Param1 = 1,
          Param2 = 3,
          ReqEventId = 8
        }
      },
      Buffs = {}
    },
    ["2039"] = {
      Name = "漂流路线A",
      ID = 2039,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2039_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2039_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2039_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2039_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2039_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 33,
          Param1 = 20,
          ReqEventId = 1
        },
        {
          Type = 36,
          Param1 = 5,
          ReqEventId = 1
        }
      }
    },
    ["2040"] = {
      Name = "漂流路线B",
      ID = 2040,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2040_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2040_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2040_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2040_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2040_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 34,
          Param1 = 20,
          ReqEventId = 1
        },
        {
          Type = 35,
          Param1 = 10,
          ReqEventId = 1
        }
      }
    },
    ["2041"] = {
      Name = "重校模块A",
      ID = 2041,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2041_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2041_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2041_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2041_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2041_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {},
      Buffs = {
        {
          Type = 8,
          Param1 = 1,
          ReqEventId = 1
        },
        {
          Type = 7,
          Param1 = 1,
          ReqEventId = 1
        }
      }
    },
    ["2042"] = {
      Name = "节点刷新",
      ID = 2042,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2042_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2042_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2042_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2042_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2042_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 64,
          ReqEventId = 1,
          MaxApplyCount = 1
        }
      },
      Buffs = {}
    },
    ["2043"] = {
      Name = "绝对优势",
      ID = 2043,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2043_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2043_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2043_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2043_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2043_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 69,
          Param1 = 3000,
          Param2 = 300,
          ReqEventId = 30
        }
      },
      Buffs = {}
    },
    ["2044"] = {
      Name = "先遣信号A",
      ID = 2044,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2044_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2044_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2044_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2044_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2044_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 62,
          Param1 = 20000,
          Param2 = 1,
          Param3 = 3,
          Param4 = 1,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["2045"] = {
      Name = "先遣信号B",
      ID = 2045,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2045_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2045_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2045_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2045_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2045_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 62,
          Param1 = 30001,
          Param2 = 2,
          Param3 = 3,
          Param4 = 2,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["2046"] = {
      Name = "节点侦察",
      ID = 2046,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2046_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2046_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2046_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2046_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2046_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 66,
          Param1 = 20,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["2047"] = {
      Name = "会员返现",
      ID = 2047,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2047_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2047_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2047_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2047_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2047_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 67,
          Param1 = 15,
          ReqEventId = 26
        }
      },
      Buffs = {}
    },
    ["2048"] = {
      Name = "聚沙成塔",
      ID = 2048,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2048_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2048_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2048_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2048_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2048_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 65,
          Param1 = 30,
          ReqEventId = 1
        }
      },
      Buffs = {}
    },
    ["2049"] = {
      Name = "人格修炼A",
      ID = 2049,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2049_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2049_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2049_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2049_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2049_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 68,
          Param1 = 0,
          Param2 = 10,
          Param3 = 30001,
          Param4 = 2,
          Param5 = 1,
          Param6 = 3,
          ReqEventId = 27
        }
      },
      Buffs = {}
    },
    ["2050"] = {
      Name = "人格修炼B",
      ID = 2050,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2050_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2050_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2050_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2050_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2050_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 68,
          Param1 = 1,
          Param2 = 3,
          Param3 = 30001,
          Param4 = 2,
          Param5 = 1,
          Param6 = 3,
          ReqEventId = 27
        }
      },
      Buffs = {}
    },
    ["2051"] = {
      Name = "共鸣信标B",
      ID = 2051,
      LOC_ApplyText1 = FLocText("RogueWorldSkillCfgClient", "2051_LOC_ApplyText1", ""),
      LOC_ApplyText2 = FLocText("RogueWorldSkillCfgClient", "2051_LOC_ApplyText2", ""),
      LOC_ApplyText3 = FLocText("RogueWorldSkillCfgClient", "2051_LOC_ApplyText3", ""),
      LOC_ApplyText4 = FLocText("RogueWorldSkillCfgClient", "2051_LOC_ApplyText4", ""),
      LOC_ApplyText5 = FLocText("RogueWorldSkillCfgClient", "2051_LOC_ApplyText5", ""),
      bHideRemainCount = false,
      Effects = {
        {
          Type = 73,
          Param1 = 1,
          Param2 = 6,
          Param3 = 8,
          ReqEventId = 28
        }
      },
      Buffs = {}
    }
  }
}
