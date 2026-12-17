local FLocText = UE.FLocText
return {
  count = 47,
  rows = {
    ["1"] = {
      Name = "1",
      Id = 1,
      Type = 3,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 100,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "1_LOC_UnlockDescribe", "完成^C_3^次角色邀约"),
      Limits = {
        {
          Type = 2,
          Param1 = 0,
          Param2 = 0
        }
      }
    },
    ["2"] = {
      Name = "2",
      Id = 2,
      Type = 5,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 300,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "2_LOC_UnlockDescribe", "完成^C_30^次事件判定"),
      Limits = {
        {
          Type = 1,
          Param1 = 0,
          Param2 = 0
        }
      }
    },
    ["3"] = {
      Name = "3",
      Id = 3,
      Type = 6,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 1,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "3_LOC_UnlockDescribe", "在商店累计消费^C_10000^异态原核1次"),
      Limits = {
        {
          Type = 1,
          Param1 = 10000,
          Param2 = 0
        }
      }
    },
    ["4"] = {
      Name = "4",
      Id = 4,
      Type = 5,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 100,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "4_LOC_UnlockDescribe", "完成^C_5^次商店事件"),
      Limits = {
        {
          Type = 2,
          Param1 = 0,
          Param2 = 0
        }
      }
    },
    ["5"] = {
      Name = "5",
      Id = 5,
      Type = 5,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 300,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "5_LOC_UnlockDescribe", "完成^C_20^次挑战事件"),
      Limits = {
        {
          Type = 3,
          Param1 = 0,
          Param2 = 0
        }
      }
    },
    ["6"] = {
      Name = "6",
      Id = 6,
      Type = 2,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 1000,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "6_LOC_UnlockDescribe", "累计通过^C_100^个节点"),
      Limits = {
        {
          Type = 1,
          Param1 = 0,
          Param2 = 0
        }
      }
    },
    ["7"] = {
      Name = "7",
      Id = 7,
      Type = 3,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 20,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "7_LOC_UnlockDescribe", "拥有^C_3^个亲密度^C_7^级以上的RIDER"),
      Limits = {
        {
          Type = 1,
          Param1 = 7,
          Param2 = 0
        }
      }
    },
    ["8"] = {
      Name = "8",
      Id = 8,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "8_LOC_UnlockDescribe", "以大于等于^C_11^人通关1次巡查"),
      Limits = {
        {
          Type = 8,
          Param1 = 11,
          Param2 = 0
        }
      }
    },
    ["9"] = {
      Name = "9",
      Id = 9,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "9_LOC_UnlockDescribe", "拥有^C_30^个及以上的印记时通关1次巡查"),
      Limits = {
        {
          Type = 6,
          Param1 = 30,
          Param2 = 0
        }
      }
    },
    ["10"] = {
      Name = "10",
      Id = 10,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "10_LOC_UnlockDescribe", "拥有^C_20^个及以上的造物时通关1次巡查"),
      Limits = {
        {
          Type = 9,
          Param1 = 20,
          Param2 = 0
        }
      }
    },
    ["11"] = {
      Name = "11",
      Id = 11,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "11_LOC_UnlockDescribe", "累计收集^C_4^个总攻流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 3,
          Param2 = 1
        }
      }
    },
    ["12"] = {
      Name = "12",
      Id = 12,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "12_LOC_UnlockDescribe", "累计收集^C_4^个弱点流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 4,
          Param2 = 1
        }
      }
    },
    ["13"] = {
      Name = "13",
      Id = 13,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "13_LOC_UnlockDescribe", "累计收集^C_4^个护盾流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 6,
          Param2 = 1
        }
      }
    },
    ["14"] = {
      Name = "14",
      Id = 14,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "14_LOC_UnlockDescribe", "累计收集^C_4^个治疗流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 5,
          Param2 = 1
        }
      }
    },
    ["15"] = {
      Name = "15",
      Id = 15,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "15_LOC_UnlockDescribe", "累计收集^C_4^个暴击流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 2,
          Param2 = 1
        }
      }
    },
    ["16"] = {
      Name = "16",
      Id = 16,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "16_LOC_UnlockDescribe", "累计收集^C_4^个异常流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 8,
          Param2 = 1
        }
      }
    },
    ["17"] = {
      Name = "17",
      Id = 17,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "17_LOC_UnlockDescribe", "累计收集^C_6^个总攻流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 3,
          Param2 = 1
        }
      }
    },
    ["18"] = {
      Name = "18",
      Id = 18,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "18_LOC_UnlockDescribe", "累计收集^C_6^个暴击流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 2,
          Param2 = 1
        }
      }
    },
    ["19"] = {
      Name = "19",
      Id = 19,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "19_LOC_UnlockDescribe", "队伍中拥有艾冻冻时，通关^C_1^次任意难度的【大都会巡查·特米纳尔学区】"),
      Limits = {
        {
          Type = 10,
          Param1 = 104,
          Param2 = 0
        },
        {
          Type = 11,
          Param1 = 1,
          Param2 = 0
        }
      }
    },
    ["20"] = {
      Name = "20",
      Id = 20,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "20_LOC_UnlockDescribe", "累计收集^C_6^个护盾流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 6,
          Param2 = 1
        }
      }
    },
    ["21"] = {
      Name = "21",
      Id = 21,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "21_LOC_UnlockDescribe", "累计收集^C_6^个总攻流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 3,
          Param2 = 1
        }
      }
    },
    ["22"] = {
      Name = "22",
      Id = 22,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "22_LOC_UnlockDescribe", "队伍中拥有游希时，通关^C_1^次任意难度的【大都会巡查·流星街】"),
      Limits = {
        {
          Type = 10,
          Param1 = 102,
          Param2 = 0
        },
        {
          Type = 11,
          Param1 = 2,
          Param2 = 0
        }
      }
    },
    ["23"] = {
      Name = "23",
      Id = 23,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "23_LOC_UnlockDescribe", "累计收集^C_6^个弱点流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 4,
          Param2 = 1
        }
      }
    },
    ["24"] = {
      Name = "24",
      Id = 24,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "24_LOC_UnlockDescribe", "累计收集^C_6^个暴击流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 2,
          Param2 = 1
        }
      }
    },
    ["25"] = {
      Name = "25",
      Id = 25,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "25_LOC_UnlockDescribe", "队伍中拥有普罗米时，通关^C_1^次任意难度的【大都会巡查·特米纳尔学区】"),
      Limits = {
        {
          Type = 10,
          Param1 = 105,
          Param2 = 0
        },
        {
          Type = 11,
          Param1 = 1,
          Param2 = 0
        }
      }
    },
    ["26"] = {
      Name = "26",
      Id = 26,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "26_LOC_UnlockDescribe", "累计收集^C_6^个弱点流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 4,
          Param2 = 1
        }
      }
    },
    ["27"] = {
      Name = "27",
      Id = 27,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "27_LOC_UnlockDescribe", "累计收集^C_6^个治疗流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 5,
          Param2 = 1
        }
      }
    },
    ["28"] = {
      Name = "28",
      Id = 28,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "28_LOC_UnlockDescribe", "队伍中拥有娜娜时，通关^C_1^次任意难度的【大都会巡查·白海滩】"),
      Limits = {
        {
          Type = 10,
          Param1 = 101,
          Param2 = 0
        },
        {
          Type = 11,
          Param1 = 3,
          Param2 = 0
        }
      }
    },
    ["29"] = {
      Name = "29",
      Id = 29,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "29_LOC_UnlockDescribe", "累计收集^C_6^个暴击流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 2,
          Param2 = 1
        }
      }
    },
    ["30"] = {
      Name = "30",
      Id = 30,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "30_LOC_UnlockDescribe", "累计收集^C_6^个治疗流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 5,
          Param2 = 1
        }
      }
    },
    ["31"] = {
      Name = "31",
      Id = 31,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "31_LOC_UnlockDescribe", "同时持有造物狂战士项链和大天使的气息时，通关^C_1^次任意难度的【大都会巡查】"),
      Limits = {
        {
          Type = 12,
          Param1 = 90032,
          Param2 = 0
        },
        {
          Type = 12,
          Param1 = 90030,
          Param2 = 0
        }
      }
    },
    ["32"] = {
      Name = "32",
      Id = 32,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "32_LOC_UnlockDescribe", "累计收集^C_6^个总攻流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 3,
          Param2 = 1
        }
      }
    },
    ["33"] = {
      Name = "33",
      Id = 33,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "33_LOC_UnlockDescribe", "累计收集^C_6^个异常流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 8,
          Param2 = 1
        }
      }
    },
    ["34"] = {
      Name = "34",
      Id = 34,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "34_LOC_UnlockDescribe", "同时持有造物总攻号角和军用能量棒时，通关^C_1^次任意难度的【大都会巡查】"),
      Limits = {
        {
          Type = 12,
          Param1 = 90033,
          Param2 = 0
        },
        {
          Type = 12,
          Param1 = 90034,
          Param2 = 0
        }
      }
    },
    ["35"] = {
      Name = "35",
      Id = 35,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "35_LOC_UnlockDescribe", "累计收集^C_6^个护盾流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 6,
          Param2 = 1
        }
      }
    },
    ["36"] = {
      Name = "36",
      Id = 36,
      Type = 7,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 15,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "36_LOC_UnlockDescribe", "累计收集^C_6^个弱点流印记"),
      Limits = {
        {
          Type = 1,
          Param1 = 4,
          Param2 = 1
        }
      }
    },
    ["37"] = {
      Name = "37",
      Id = 37,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "37_LOC_UnlockDescribe", "同时持有造物信仰之盾和弱点放大镜时，通关^C_1^次任意难度的【大都会巡查】"),
      Limits = {
        {
          Type = 12,
          Param1 = 90031,
          Param2 = 0
        },
        {
          Type = 12,
          Param1 = 90029,
          Param2 = 0
        }
      }
    },
    ["38"] = {
      Name = "38",
      Id = 38,
      Type = 4,
      ProgressDisplay = 1,
      RelationType = 0,
      MaxCount = 1,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "38_LOC_UnlockDescribe", "巡查等级达到^C_10^级"),
      Limits = {
        {
          Type = 14,
          Param1 = 10,
          Param2 = 0
        }
      }
    },
    ["39"] = {
      Name = "39",
      Id = 39,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "39_LOC_UnlockDescribe", "同时持有^C_6^个护盾流印记和^C_6^个暴击流印记时，通关^C_1^次任意难度的【大都会巡查】"),
      Limits = {
        {
          Type = 13,
          Param1 = 6,
          Param2 = 6
        },
        {
          Type = 13,
          Param1 = 2,
          Param2 = 6
        }
      }
    },
    ["40"] = {
      Name = "40",
      Id = 40,
      Type = 4,
      ProgressDisplay = 1,
      RelationType = 0,
      MaxCount = 1,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "40_LOC_UnlockDescribe", "巡查等级达到^C_10^级"),
      Limits = {
        {
          Type = 14,
          Param1 = 10,
          Param2 = 0
        }
      }
    },
    ["41"] = {
      Name = "41",
      Id = 41,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "41_LOC_UnlockDescribe", "同时持有^C_6^个治疗流印记和^C_6^个异常流印记时，通关^C_1^次任意难度的【大都会巡查】"),
      Limits = {
        {
          Type = 13,
          Param1 = 5,
          Param2 = 6
        },
        {
          Type = 13,
          Param1 = 8,
          Param2 = 6
        }
      }
    },
    ["42"] = {
      Name = "42",
      Id = 42,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 1,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "42_LOC_UnlockDescribe", "通关【大都会巡查·白海滩】的最高难度"),
      Limits = {
        {
          Type = 11,
          Param1 = 3,
          Param2 = 0
        },
        {
          Type = 2,
          Param1 = 2,
          Param2 = 0
        }
      }
    },
    ["43"] = {
      Name = "43",
      Id = 43,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "43_LOC_UnlockDescribe", "同时持有^C_6^个异常流印记和^C_6^个护盾流印记时，通关^C_1^次任意难度的【大都会巡查】"),
      Limits = {
        {
          Type = 13,
          Param1 = 8,
          Param2 = 6
        },
        {
          Type = 13,
          Param1 = 6,
          Param2 = 6
        }
      }
    },
    ["44"] = {
      Name = "44",
      Id = 44,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 1,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "44_LOC_UnlockDescribe", "通关【大都会巡查·流星街】的最高难度"),
      Limits = {
        {
          Type = 11,
          Param1 = 2,
          Param2 = 0
        },
        {
          Type = 2,
          Param1 = 1,
          Param2 = 0
        }
      }
    },
    ["45"] = {
      Name = "45",
      Id = 45,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "45_LOC_UnlockDescribe", "同时持有^C_6^个治疗流印记和^C_6^个总攻流印记时，通关^C_1^次任意难度的【大都会巡查】"),
      Limits = {
        {
          Type = 13,
          Param1 = 5,
          Param2 = 6
        },
        {
          Type = 13,
          Param1 = 3,
          Param2 = 6
        }
      }
    },
    ["46"] = {
      Name = "46",
      Id = 46,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 1,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "46_LOC_UnlockDescribe", "通关【大都会巡查·特米纳尔学区】的最高难度"),
      Limits = {
        {
          Type = 11,
          Param1 = 1,
          Param2 = 0
        },
        {
          Type = 2,
          Param1 = 3,
          Param2 = 0
        }
      }
    },
    ["47"] = {
      Name = "47",
      Id = 47,
      Type = 4,
      ProgressDisplay = 0,
      RelationType = 0,
      MaxCount = 10,
      LOC_UnlockDescribe = FLocText("RogueConditionCfgClient", "47_LOC_UnlockDescribe", "同时持有^C_6^个弱点流印记和^C_6^个异常流印记时，通关^C_1^次任意难度的【大都会巡查】"),
      Limits = {
        {
          Type = 13,
          Param1 = 4,
          Param2 = 6
        },
        {
          Type = 13,
          Param1 = 8,
          Param2 = 6
        }
      }
    }
  }
}
