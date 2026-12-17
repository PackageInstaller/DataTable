local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 173,
  is_array = true,
  rows = {
    {
      Name = "1",
      NodeID = 1,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "1_LOC_TalentName", "破韧增伤"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "1_LOC_Description", "<Pink_Regular_20>队长</>【破韧】伤害提高^C_100^%。"),
      ProperNoun = {},
      Location = {3, 0},
      LeftRight = 1,
      Type = 1,
      GroupID = 1,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 1,
      AbilityIDs = {7100001},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {}
    },
    {
      Name = "2",
      NodeID = 2,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "2_LOC_TalentName", "破韧增伤"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "2_LOC_Description", "<Pink_Regular_20>己方全队</>【破韧】伤害提高^C_100^%。"),
      ProperNoun = {},
      Location = {3, 0},
      LeftRight = 1,
      Type = 1,
      GroupID = 1,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7100002},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {}
    },
    {
      Name = "3",
      NodeID = 3,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "3_LOC_TalentName", "连续破韧"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "3_LOC_Description", "<Pink_Regular_20>队长</>连续造成【破韧】^C_2^次，则自身下一次手牌费用降低^C_2^。"),
      ProperNoun = {},
      Location = {1, 1},
      LeftRight = 1,
      Type = 1,
      GroupID = 2,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 1,
      AbilityIDs = {7100005},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {1}
        }
      }
    },
    {
      Name = "4",
      NodeID = 4,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "4_LOC_TalentName", "连续破韧"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "4_LOC_Description", "<Pink_Regular_20>己方全队</>连续造成【破韧】^C_2^次，则自身下一次手牌费用降低^C_2^。"),
      ProperNoun = {},
      Location = {1, 1},
      LeftRight = 1,
      Type = 1,
      GroupID = 2,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7100006},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {1}
        }
      }
    },
    {
      Name = "5",
      NodeID = 5,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "5_LOC_TalentName", "防御增强"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "5_LOC_Description", "<Pink_Regular_20>队长</>使自身【防御】提高^C_100^%。"),
      ProperNoun = {},
      Location = {3, 2},
      LeftRight = 1,
      Type = 1,
      GroupID = 3,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 1,
      AbilityIDs = {7100007},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {3}
        }
      }
    },
    {
      Name = "6",
      NodeID = 6,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "6_LOC_TalentName", "防御增强"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "6_LOC_Description", "<Pink_Regular_20>己方全队</>使自身【防御】提高^C_100^%。"),
      ProperNoun = {},
      Location = {3, 2},
      LeftRight = 1,
      Type = 1,
      GroupID = 3,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7100008},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {3}
        }
      }
    },
    {
      Name = "7",
      NodeID = 7,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "7_LOC_TalentName", "暴伤强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "7_LOC_Description", "<Pink_Regular_20>队长</>暴击伤害提高^C_100^%。"),
      ProperNoun = {},
      Location = {1, 3},
      LeftRight = 1,
      Type = 1,
      GroupID = 4,
      Level = 1,
      CurrencyCost = {18, 2},
      CoinCost = 2,
      AbilityIDs = {7100011},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {5}
        }
      }
    },
    {
      Name = "8",
      NodeID = 8,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "8_LOC_TalentName", "暴伤强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "8_LOC_Description", "<Pink_Regular_20>己方全队</>暴击伤害提高^C_100^%。"),
      ProperNoun = {},
      Location = {1, 3},
      LeftRight = 1,
      Type = 1,
      GroupID = 4,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7100012},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {5}
        }
      }
    },
    {
      Name = "9",
      NodeID = 9,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "9_LOC_TalentName", "破韧回能"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "9_LOC_Description", "<Pink_Regular_20>队长</>造成【破韧】时，恢复^C_1^点能量。"),
      ProperNoun = {},
      Location = {3, 4},
      LeftRight = 1,
      Type = 1,
      GroupID = 5,
      Level = 1,
      CurrencyCost = {18, 2},
      CoinCost = 2,
      AbilityIDs = {7100013},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {7}
        }
      }
    },
    {
      Name = "10",
      NodeID = 10,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "10_LOC_TalentName", "破韧回能"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "10_LOC_Description", "<Pink_Regular_20>己方全队</>造成【破韧】时，恢复^C_1^点能量。"),
      ProperNoun = {},
      Location = {3, 4},
      LeftRight = 1,
      Type = 1,
      GroupID = 5,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7100014},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {7}
        }
      }
    },
    {
      Name = "11",
      NodeID = 11,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "11_LOC_TalentName", "破韧恢复"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "11_LOC_Description", "<Pink_Regular_20>队长</>造成【破韧】时，回复自身^C_10^%生命上限的生命值。"),
      ProperNoun = {},
      Location = {1, 5},
      LeftRight = 1,
      Type = 1,
      GroupID = 6,
      Level = 1,
      CurrencyCost = {18, 2},
      CoinCost = 2,
      AbilityIDs = {7200003},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {9}
        }
      }
    },
    {
      Name = "12",
      NodeID = 12,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "12_LOC_TalentName", "破韧恢复"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "12_LOC_Description", "<Pink_Regular_20>己方全队</>造成【破韧】时，回复自身^C_10^%生命上限的生命值。"),
      ProperNoun = {},
      Location = {1, 5},
      LeftRight = 1,
      Type = 1,
      GroupID = 6,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7200004},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {9}
        }
      }
    },
    {
      Name = "13",
      NodeID = 13,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "13_LOC_TalentName", "破防"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "13_LOC_Description", "<Pink_Regular_20>队长</>造成【破韧】时，对目标施加^C_1^层【<a Ulink=\"underline\">破防</>】。"),
      ProperNoun = {1},
      Location = {3, 6},
      LeftRight = 1,
      Type = 1,
      GroupID = 7,
      Level = 1,
      CurrencyCost = {18, 3},
      CoinCost = 3,
      AbilityIDs = {7100009},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {11}
        }
      }
    },
    {
      Name = "14",
      NodeID = 14,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "14_LOC_TalentName", "破防"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "14_LOC_Description", "<Pink_Regular_20>己方全队</>造成【破韧】时，对目标施加^C_1^层【<a Ulink=\"underline\">破防</>】。"),
      ProperNoun = {1},
      Location = {3, 6},
      LeftRight = 1,
      Type = 1,
      GroupID = 7,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7100010},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {11}
        }
      }
    },
    {
      Name = "29",
      NodeID = 29,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "29_LOC_TalentName", "淬毒"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "29_LOC_Description", "<Pink_Regular_20>队长</>技能命中敌方时，有^C_50^%概率对其施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {2, 0},
      LeftRight = 2,
      Type = 1,
      GroupID = 15,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 2,
      AbilityIDs = {7100015},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {}
    },
    {
      Name = "30",
      NodeID = 30,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "30_LOC_TalentName", "淬毒"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "30_LOC_Description", "<Pink_Regular_20>己方全队</>技能命中敌方时，有^C_50^%概率对其施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {2, 0},
      LeftRight = 2,
      Type = 1,
      GroupID = 15,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100016},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {}
    },
    {
      Name = "31",
      NodeID = 31,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "31_LOC_TalentName", "毒质激化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "31_LOC_Description", "<Pink_Regular_20>队长</>每施加^C_1^层【<a Ulink=\"underline\">中毒</>】全队持续伤害提高^C_14^%，至多叠加^C_5^次。"),
      ProperNoun = {3},
      Location = {1, 1},
      LeftRight = 2,
      Type = 1,
      GroupID = 16,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100017},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {29}
        }
      }
    },
    {
      Name = "32",
      NodeID = 32,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "32_LOC_TalentName", "毒质激化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "32_LOC_Description", "<Pink_Regular_20>己方全队</>每施加^C_1^层【<a Ulink=\"underline\">中毒</>】全队持续伤害提高^C_14^%，至多叠加^C_5^次。"),
      ProperNoun = {3},
      Location = {1, 1},
      LeftRight = 2,
      Type = 1,
      GroupID = 16,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100018},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {29}
        }
      }
    },
    {
      Name = "33",
      NodeID = 33,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "33_LOC_TalentName", "弱化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "33_LOC_Description", "<Pink_Regular_20>队长</>施加【<a Ulink=\"underline\">中毒</>】的敌人对我方伤害降低^C_18^%。"),
      ProperNoun = {3},
      Location = {0, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 17,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100019},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {31}
        }
      }
    },
    {
      Name = "34",
      NodeID = 34,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "34_LOC_TalentName", "弱化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "34_LOC_Description", "<Pink_Regular_20>己方全队</>施加【<a Ulink=\"underline\">中毒</>】的敌人对我方伤害降低^C_18^%。"),
      ProperNoun = {3},
      Location = {0, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 17,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100020},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {31}
        }
      }
    },
    {
      Name = "35",
      NodeID = 35,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "35_LOC_TalentName", "毒性蔓延"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "35_LOC_Description", "<Pink_Regular_20>队长</>特技命中处于【<a Ulink=\"underline\">中毒</>】状态下的敌方时，有^C_30^%概率对随机敌方施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {1, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 18,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100021},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {31}
        }
      }
    },
    {
      Name = "36",
      NodeID = 36,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "36_LOC_TalentName", "毒性蔓延"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "36_LOC_Description", "<Pink_Regular_20>己方全队</>特技命中处于【<a Ulink=\"underline\">中毒</>】状态下的敌方时，有^C_30^%概率对随机敌方施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {1, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 18,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100022},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {31}
        }
      }
    },
    {
      Name = "37",
      NodeID = 37,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "37_LOC_TalentName", "延时侵蚀"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "37_LOC_Description", "<Pink_Regular_20>队长</>施加的【<a Ulink=\"underline\">中毒</>】持续时间加^C_7^秒。"),
      ProperNoun = {3},
      Location = {1, 3},
      LeftRight = 2,
      Type = 1,
      GroupID = 19,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100023},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {33}
        },
        {
          values = {35}
        }
      }
    },
    {
      Name = "38",
      NodeID = 38,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "38_LOC_TalentName", "延时侵蚀"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "38_LOC_Description", "<Pink_Regular_20>己方全队</>施加的【<a Ulink=\"underline\">中毒</>】持续时间加^C_7^秒。"),
      ProperNoun = {3},
      Location = {1, 3},
      LeftRight = 2,
      Type = 1,
      GroupID = 19,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100024},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {33}
        },
        {
          values = {35}
        }
      }
    },
    {
      Name = "39",
      NodeID = 39,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "39_LOC_TalentName", "淬毒强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "39_LOC_Description", "<Pink_Regular_20>队长</>绝技命中敌人时必定施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {2, 4},
      LeftRight = 2,
      Type = 1,
      GroupID = 20,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 5,
      AbilityIDs = {7200023},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {37}
        },
        {
          values = {51}
        }
      }
    },
    {
      Name = "40",
      NodeID = 40,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "40_LOC_TalentName", "淬毒强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "40_LOC_Description", "<Pink_Regular_20>己方全队</>绝技命中敌人时必定施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {2, 4},
      LeftRight = 2,
      Type = 1,
      GroupID = 20,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200024},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {37}
        },
        {
          values = {51}
        }
      }
    },
    {
      Name = "41",
      NodeID = 41,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "41_LOC_TalentName", "毒性增强"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "41_LOC_Description", "<Pink_Regular_20>队长</>造成的持续伤害提高^C_80^%。"),
      ProperNoun = {},
      Location = {1, 5},
      LeftRight = 2,
      Type = 1,
      GroupID = 21,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100025},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {39}
        }
      }
    },
    {
      Name = "42",
      NodeID = 42,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "42_LOC_TalentName", "毒性增强"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "42_LOC_Description", "<Pink_Regular_20>己方全队</>造成的持续伤害提高^C_80^%。"),
      ProperNoun = {},
      Location = {1, 5},
      LeftRight = 2,
      Type = 1,
      GroupID = 21,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100026},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {39}
        }
      }
    },
    {
      Name = "43",
      NodeID = 43,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "43_LOC_TalentName", "系统侵染"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "43_LOC_Description", "癔兽连战专属：<Pink_Regular_20>队长</>每对敌人施加^C_3^次减益状态消除^C_1^层【<a Ulink=\"underline\">诅咒</>】。"),
      ProperNoun = {4},
      Location = {0, 6},
      LeftRight = 2,
      Type = 2,
      GroupID = 22,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 7,
      AbilityIDs = {7200025},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_113.T_Buff_Icon_113"),
      PreNodeIDs = {
        {
          values = {41}
        }
      }
    },
    {
      Name = "44",
      NodeID = 44,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "44_LOC_TalentName", "系统侵染"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "44_LOC_Description", "癔兽连战专属：<Pink_Regular_20>己方全队</>每对敌人施加^C_3^次减益状态消除^C_1^层【<a Ulink=\"underline\">诅咒</>】。"),
      ProperNoun = {4},
      Location = {0, 6},
      LeftRight = 2,
      Type = 2,
      GroupID = 22,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200026},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_113.T_Buff_Icon_113"),
      PreNodeIDs = {
        {
          values = {41}
        }
      }
    },
    {
      Name = "45",
      NodeID = 45,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "45_LOC_TalentName", "毒性激发"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "45_LOC_Description", "<Pink_Regular_20>队长</>技能^C_15^%概率引爆目标全部【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {3, 1},
      LeftRight = 2,
      Type = 1,
      GroupID = 23,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200015},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {29}
        }
      }
    },
    {
      Name = "46",
      NodeID = 46,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "46_LOC_TalentName", "毒性激发"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "46_LOC_Description", "<Pink_Regular_20>己方全队</>技能^C_15^%概率引爆目标全部【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {3, 1},
      LeftRight = 2,
      Type = 1,
      GroupID = 23,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200016},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {29}
        }
      }
    },
    {
      Name = "47",
      NodeID = 47,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "47_LOC_TalentName", "弱点暴露"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "47_LOC_Description", "破韧的敌人受到队长施加的【<a Ulink=\"underline\">中毒</>】伤害提高^C_90^%。"),
      ProperNoun = {3},
      Location = {3, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 24,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200017},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {45}
        }
      }
    },
    {
      Name = "48",
      NodeID = 48,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "48_LOC_TalentName", "弱点暴露"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "48_LOC_Description", "破韧的敌人受到己方全队施加的【<a Ulink=\"underline\">中毒</>】伤害提高^C_90^%。"),
      ProperNoun = {3},
      Location = {3, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 24,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200018},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {45}
        }
      }
    },
    {
      Name = "49",
      NodeID = 49,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "49_LOC_TalentName", "清算"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "49_LOC_Description", "<Pink_Regular_20>队长</>每引爆^C_2^层【<a Ulink=\"underline\">中毒</>】时下次攻击额外削韧^C_1^点。"),
      ProperNoun = {3},
      Location = {4, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 25,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200019},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {45}
        }
      }
    },
    {
      Name = "50",
      NodeID = 50,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "50_LOC_TalentName", "清算"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "50_LOC_Description", "<Pink_Regular_20>己方全队</>每引爆^C_2^层【<a Ulink=\"underline\">中毒</>】时下次攻击额外削韧^C_1^点。"),
      ProperNoun = {3},
      Location = {4, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 25,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200020},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {45}
        }
      }
    },
    {
      Name = "51",
      NodeID = 51,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "51_LOC_TalentName", "侵蚀补给"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "51_LOC_Description", "<Pink_Regular_20>队长</>添加【<a Ulink=\"underline\">中毒</>】时获得^C_1^点能量。"),
      ProperNoun = {3},
      Location = {3, 3},
      LeftRight = 2,
      Type = 1,
      GroupID = 26,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200021},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {47}
        },
        {
          values = {49}
        }
      }
    },
    {
      Name = "52",
      NodeID = 52,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "52_LOC_TalentName", "侵蚀补给"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "52_LOC_Description", "<Pink_Regular_20>己方全队</>添加【<a Ulink=\"underline\">中毒</>】时获得^C_1^点能量。"),
      ProperNoun = {3},
      Location = {3, 3},
      LeftRight = 2,
      Type = 1,
      GroupID = 26,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200022},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {47}
        },
        {
          values = {49}
        }
      }
    },
    {
      Name = "53",
      NodeID = 53,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "53_LOC_TalentName", "精准淬毒"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "53_LOC_Description", "<Pink_Regular_20>队长</>淬毒触发概率提高^C_10^%。"),
      ProperNoun = {},
      Location = {3, 5},
      LeftRight = 2,
      Type = 1,
      GroupID = 27,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100027},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {39}
        }
      }
    },
    {
      Name = "54",
      NodeID = 54,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "54_LOC_TalentName", "精准淬毒"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "54_LOC_Description", "<Pink_Regular_20>己方全队</>淬毒触发概率提高^C_10^%。"),
      ProperNoun = {},
      Location = {3, 5},
      LeftRight = 2,
      Type = 1,
      GroupID = 27,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100028},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {39}
        }
      }
    },
    {
      Name = "55",
      NodeID = 55,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "55_LOC_TalentName", "时序差"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "55_LOC_Description", "癔兽连战专属：<Pink_Regular_20>队长</>连续出牌时消除^C_1^层【<a Ulink=\"underline\">诅咒</>】。"),
      ProperNoun = {4},
      Location = {4, 6},
      LeftRight = 2,
      Type = 2,
      GroupID = 28,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 7,
      AbilityIDs = {7200027},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_113.T_Buff_Icon_113"),
      PreNodeIDs = {
        {
          values = {53}
        }
      }
    },
    {
      Name = "56",
      NodeID = 56,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "56_LOC_TalentName", "时序差"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "56_LOC_Description", "癔兽连战专属：<Pink_Regular_20>己方全队</>连续出牌时消除^C_1^层【<a Ulink=\"underline\">诅咒</>】。"),
      ProperNoun = {4},
      Location = {4, 6},
      LeftRight = 2,
      Type = 2,
      GroupID = 28,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200028},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_113.T_Buff_Icon_113"),
      PreNodeIDs = {
        {
          values = {53}
        }
      }
    },
    {
      Name = "57",
      NodeID = 57,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "57_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "57_LOC_Description", "巡游场域获得里程券数量提高^C_25^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 1,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 1,
      ConditionIDs = {1015001},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Mista.T_Dynamic_PlayerIcon_Mista"),
      PreNodeIDs = {}
    },
    {
      Name = "58",
      NodeID = 58,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "58_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "58_LOC_Description", "巡游场域获得里程券数量提高^C_30^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 2,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 2,
      ConditionIDs = {1015002},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Mista.T_Dynamic_PlayerIcon_Mista"),
      PreNodeIDs = {}
    },
    {
      Name = "59",
      NodeID = 59,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "59_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "59_LOC_Description", "巡游场域获得里程券数量提高^C_35^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 3,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 3,
      ConditionIDs = {1015003},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Mista.T_Dynamic_PlayerIcon_Mista"),
      PreNodeIDs = {}
    },
    {
      Name = "60",
      NodeID = 60,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "60_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "60_LOC_Description", "巡游场域获得里程券数量提高^C_40^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 4,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 4,
      ConditionIDs = {1015004},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Mista.T_Dynamic_PlayerIcon_Mista"),
      PreNodeIDs = {}
    },
    {
      Name = "61",
      NodeID = 61,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "61_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "61_LOC_Description", "巡游场域获得里程券数量提高^C_45^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 5,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 5,
      ConditionIDs = {1015005},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Mista.T_Dynamic_PlayerIcon_Mista"),
      PreNodeIDs = {}
    },
    {
      Name = "62",
      NodeID = 62,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "62_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "62_LOC_Description", "巡游场域获得里程券数量提高^C_50^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 6,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 6,
      ConditionIDs = {1015006},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Mista.T_Dynamic_PlayerIcon_Mista"),
      PreNodeIDs = {}
    },
    {
      Name = "63",
      NodeID = 63,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "63_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "63_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_4^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 1,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000003},
      EffectID = 0,
      ConditionIDs = {1016001},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Mista.MI_CharList_Motor_Circle_Mista"),
      PreNodeIDs = {}
    },
    {
      Name = "64",
      NodeID = 64,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "64_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "64_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_8^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 2,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000004},
      EffectID = 0,
      ConditionIDs = {1016002},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Mista.MI_CharList_Motor_Circle_Mista"),
      PreNodeIDs = {}
    },
    {
      Name = "65",
      NodeID = 65,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "65_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "65_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_12^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 3,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000005},
      EffectID = 0,
      ConditionIDs = {1016003},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Mista.MI_CharList_Motor_Circle_Mista"),
      PreNodeIDs = {}
    },
    {
      Name = "66",
      NodeID = 66,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "66_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "66_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_16^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 4,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000006},
      EffectID = 0,
      ConditionIDs = {1016004},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Mista.MI_CharList_Motor_Circle_Mista"),
      PreNodeIDs = {}
    },
    {
      Name = "67",
      NodeID = 67,
      PeriodID = 10014,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "67_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "67_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_20^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 5,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000007},
      EffectID = 0,
      ConditionIDs = {1016005},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Mista.MI_CharList_Motor_Circle_Mista"),
      PreNodeIDs = {}
    },
    {
      Name = "71",
      NodeID = 71,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "71_LOC_TalentName", "中毒"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "71_LOC_Description", "<Pink_Regular_20>队长</>技能命中敌方时，有^C_50^%概率对其施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {3, 0},
      LeftRight = 1,
      Type = 1,
      GroupID = 1,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 1,
      AbilityIDs = {7100015},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {}
    },
    {
      Name = "72",
      NodeID = 72,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "72_LOC_TalentName", "中毒"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "72_LOC_Description", "<Pink_Regular_20>己方全队</>技能命中敌方时，有^C_50^%概率对其施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {3, 0},
      LeftRight = 1,
      Type = 1,
      GroupID = 1,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7100016},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {}
    },
    {
      Name = "73",
      NodeID = 73,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "73_LOC_TalentName", "攻击强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "73_LOC_Description", "每次进入总攻时，<Pink_Regular_20>队长</>攻击力提高^C_30^%，至多可叠加^C_2^层。"),
      ProperNoun = {},
      Location = {1, 1},
      LeftRight = 1,
      Type = 1,
      GroupID = 2,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 1,
      AbilityIDs = {7100031},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {71}
        }
      }
    },
    {
      Name = "74",
      NodeID = 74,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "74_LOC_TalentName", "攻击强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "74_LOC_Description", "每次进入总攻时，<Pink_Regular_20>己方全队</>攻击力提高^C_30^%，至多可叠加^C_2^层。"),
      ProperNoun = {},
      Location = {1, 1},
      LeftRight = 1,
      Type = 1,
      GroupID = 2,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7100032},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {71}
        }
      }
    },
    {
      Name = "75",
      NodeID = 75,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "75_LOC_TalentName", "总攻恢复"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "75_LOC_Description", "<Pink_Regular_20>队长</>进入总攻时，回复^C_60^%生命上限的生命值。"),
      ProperNoun = {},
      Location = {3, 2},
      LeftRight = 1,
      Type = 1,
      GroupID = 3,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 1,
      AbilityIDs = {7100039},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {73}
        }
      }
    },
    {
      Name = "76",
      NodeID = 76,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "76_LOC_TalentName", "总攻恢复"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "76_LOC_Description", "<Pink_Regular_20>己方全队</>进入总攻时，回复^C_60^%生命上限的生命值。"),
      ProperNoun = {},
      Location = {3, 2},
      LeftRight = 1,
      Type = 1,
      GroupID = 3,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7100040},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {73}
        }
      }
    },
    {
      Name = "77",
      NodeID = 77,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "77_LOC_TalentName", "回能"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "77_LOC_Description", "<Pink_Regular_20>队长</>每对敌方施加^C_4^次减益效果，恢复^C_1^点能量。"),
      ProperNoun = {},
      Location = {1, 3},
      LeftRight = 1,
      Type = 1,
      GroupID = 4,
      Level = 1,
      CurrencyCost = {18, 2},
      CoinCost = 2,
      AbilityIDs = {7200087},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {75}
        }
      }
    },
    {
      Name = "78",
      NodeID = 78,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "78_LOC_TalentName", "回能"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "78_LOC_Description", "<Pink_Regular_20>己方全队</>每对敌方施加^C_4^次减益效果，恢复^C_1^点能量。"),
      ProperNoun = {},
      Location = {1, 3},
      LeftRight = 1,
      Type = 1,
      GroupID = 4,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7200088},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {75}
        }
      }
    },
    {
      Name = "79",
      NodeID = 79,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "79_LOC_TalentName", "中毒传染"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "79_LOC_Description", "<Pink_Regular_20>队长</>特技命中处于【<a Ulink=\"underline\">中毒</>】状态下的敌方时，有^C_80^%概率对随机敌方施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {3, 4},
      LeftRight = 1,
      Type = 1,
      GroupID = 5,
      Level = 1,
      CurrencyCost = {18, 2},
      CoinCost = 2,
      AbilityIDs = {7100021},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {77}
        }
      }
    },
    {
      Name = "80",
      NodeID = 80,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "80_LOC_TalentName", "中毒传染"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "80_LOC_Description", "<Pink_Regular_20>己方全队</>特技命中处于【<a Ulink=\"underline\">中毒</>】状态下的敌方时，有^C_80^%概率对随机敌方施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {3, 4},
      LeftRight = 1,
      Type = 1,
      GroupID = 5,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7100022},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {77}
        }
      }
    },
    {
      Name = "81",
      NodeID = 81,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "81_LOC_TalentName", "引爆"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "81_LOC_Description", "退出总攻时，引爆<Pink_Regular_20>队长</>施加的【<a Ulink=\"underline\">中毒</>】伤害。"),
      ProperNoun = {3},
      Location = {1, 5},
      LeftRight = 1,
      Type = 1,
      GroupID = 6,
      Level = 1,
      CurrencyCost = {18, 2},
      CoinCost = 2,
      AbilityIDs = {7200035},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {79}
        }
      }
    },
    {
      Name = "82",
      NodeID = 82,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "82_LOC_TalentName", "引爆"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "82_LOC_Description", "退出总攻时，引爆<Pink_Regular_20>己方全队</>施加的【<a Ulink=\"underline\">中毒</>】伤害。"),
      ProperNoun = {3},
      Location = {1, 5},
      LeftRight = 1,
      Type = 1,
      GroupID = 6,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7200036},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {79}
        }
      }
    },
    {
      Name = "83",
      NodeID = 83,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "83_LOC_TalentName", "总攻增幅"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "83_LOC_Description", "<Pink_Regular_20>队长</>处于总攻期间，造成伤害提高^C_80^%。"),
      ProperNoun = {},
      Location = {3, 6},
      LeftRight = 1,
      Type = 1,
      GroupID = 7,
      Level = 1,
      CurrencyCost = {18, 3},
      CoinCost = 3,
      AbilityIDs = {7100041},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {81}
        }
      }
    },
    {
      Name = "84",
      NodeID = 84,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "84_LOC_TalentName", "总攻增幅"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "84_LOC_Description", "<Pink_Regular_20>己方全队</>处于总攻期间，造成伤害提高^C_80^%。"),
      ProperNoun = {},
      Location = {3, 6},
      LeftRight = 1,
      Type = 1,
      GroupID = 7,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 0,
      AbilityIDs = {7100042},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {81}
        }
      }
    },
    {
      Name = "99",
      NodeID = 99,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "99_LOC_TalentName", "淬毒"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "99_LOC_Description", "<Pink_Regular_20>队长</>技能命中敌方时，有^C_50^%概率对其施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {2, 0},
      LeftRight = 2,
      Type = 1,
      GroupID = 15,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 2,
      AbilityIDs = {7100015},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {}
    },
    {
      Name = "100",
      NodeID = 100,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "100_LOC_TalentName", "淬毒"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "100_LOC_Description", "<Pink_Regular_20>己方全队</>技能命中敌方时，有^C_50^%概率对其施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {2, 0},
      LeftRight = 2,
      Type = 1,
      GroupID = 15,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100016},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {}
    },
    {
      Name = "101",
      NodeID = 101,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "101_LOC_TalentName", "毒质激化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "101_LOC_Description", "<Pink_Regular_20>队长</>每施加^C_1^层【<a Ulink=\"underline\">中毒</>】全队持续伤害提高^C_14^%，至多叠加^C_5^次。"),
      ProperNoun = {3},
      Location = {1, 1},
      LeftRight = 2,
      Type = 1,
      GroupID = 16,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100017},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {99}
        }
      }
    },
    {
      Name = "102",
      NodeID = 102,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "102_LOC_TalentName", "毒质激化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "102_LOC_Description", "<Pink_Regular_20>己方全队</>每施加^C_1^层【<a Ulink=\"underline\">中毒</>】全队持续伤害提高^C_14^%，至多叠加^C_5^次。"),
      ProperNoun = {3},
      Location = {1, 1},
      LeftRight = 2,
      Type = 1,
      GroupID = 16,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100018},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {99}
        }
      }
    },
    {
      Name = "103",
      NodeID = 103,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "103_LOC_TalentName", "弱化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "103_LOC_Description", "<Pink_Regular_20>队长</>施加【<a Ulink=\"underline\">中毒</>】的敌人对我方伤害降低^C_18^%。"),
      ProperNoun = {3},
      Location = {0, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 17,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100019},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {101}
        }
      }
    },
    {
      Name = "104",
      NodeID = 104,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "104_LOC_TalentName", "弱化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "104_LOC_Description", "<Pink_Regular_20>己方全队</>施加【<a Ulink=\"underline\">中毒</>】的敌人对我方伤害降低^C_18^%。"),
      ProperNoun = {3},
      Location = {0, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 17,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100020},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {101}
        }
      }
    },
    {
      Name = "105",
      NodeID = 105,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "105_LOC_TalentName", "毒性蔓延"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "105_LOC_Description", "<Pink_Regular_20>队长</>特技命中处于【<a Ulink=\"underline\">中毒</>】状态下的敌方时，有^C_30^%概率对随机敌方施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {1, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 18,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100021},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {101}
        }
      }
    },
    {
      Name = "106",
      NodeID = 106,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "106_LOC_TalentName", "毒性蔓延"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "106_LOC_Description", "<Pink_Regular_20>己方全队</>特技命中处于【<a Ulink=\"underline\">中毒</>】状态下的敌方时，有^C_30^%概率对随机敌方施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {1, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 18,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100022},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {101}
        }
      }
    },
    {
      Name = "107",
      NodeID = 107,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "107_LOC_TalentName", "延时侵蚀"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "107_LOC_Description", "<Pink_Regular_20>队长</>施加的【<a Ulink=\"underline\">中毒</>】持续时间加^C_7^秒。"),
      ProperNoun = {3},
      Location = {1, 3},
      LeftRight = 2,
      Type = 1,
      GroupID = 19,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100023},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {103}
        },
        {
          values = {105}
        }
      }
    },
    {
      Name = "108",
      NodeID = 108,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "108_LOC_TalentName", "延时侵蚀"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "108_LOC_Description", "<Pink_Regular_20>己方全队</>施加的【<a Ulink=\"underline\">中毒</>】持续时间加^C_7^秒。"),
      ProperNoun = {3},
      Location = {1, 3},
      LeftRight = 2,
      Type = 1,
      GroupID = 19,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100024},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {103}
        },
        {
          values = {105}
        }
      }
    },
    {
      Name = "109",
      NodeID = 109,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "109_LOC_TalentName", "淬毒强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "109_LOC_Description", "<Pink_Regular_20>队长</>绝技命中敌人时必定施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {2, 4},
      LeftRight = 2,
      Type = 1,
      GroupID = 20,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 5,
      AbilityIDs = {7200051},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {107}
        },
        {
          values = {121}
        }
      }
    },
    {
      Name = "110",
      NodeID = 110,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "110_LOC_TalentName", "淬毒强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "110_LOC_Description", "<Pink_Regular_20>己方全队</>绝技命中敌人时必定施加^C_1^层【<a Ulink=\"underline\">中毒</>】。"),
      ProperNoun = {3},
      Location = {2, 4},
      LeftRight = 2,
      Type = 1,
      GroupID = 20,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200052},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {107}
        },
        {
          values = {121}
        }
      }
    },
    {
      Name = "111",
      NodeID = 111,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "111_LOC_TalentName", "毒性增强"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "111_LOC_Description", "<Pink_Regular_20>队长</>造成的持续伤害提高^C_80^%。"),
      ProperNoun = {},
      Location = {1, 5},
      LeftRight = 2,
      Type = 1,
      GroupID = 21,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100025},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {109}
        }
      }
    },
    {
      Name = "112",
      NodeID = 112,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "112_LOC_TalentName", "毒性增强"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "112_LOC_Description", "<Pink_Regular_20>己方全队</>造成的持续伤害提高^C_80^%。"),
      ProperNoun = {},
      Location = {1, 5},
      LeftRight = 2,
      Type = 1,
      GroupID = 21,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100026},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {109}
        }
      }
    },
    {
      Name = "113",
      NodeID = 113,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "113_LOC_TalentName", "充能精通"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "113_LOC_Description", "癔兽连战专属：给箱潜王添加^C_3^次减益状态<Pink_Regular_20>队长</>获得^C_1^层充能。"),
      ProperNoun = {9},
      Location = {0, 6},
      LeftRight = 2,
      Type = 2,
      GroupID = 22,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 7,
      AbilityIDs = {7200053},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_115.T_Buff_Icon_115"),
      PreNodeIDs = {
        {
          values = {111}
        }
      }
    },
    {
      Name = "114",
      NodeID = 114,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "114_LOC_TalentName", "充能精通"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "114_LOC_Description", "癔兽连战专属：给箱潜王添加^C_3^次减益状态<Pink_Regular_20>己方全队</>获得^C_1^层充能。"),
      ProperNoun = {9},
      Location = {0, 6},
      LeftRight = 2,
      Type = 2,
      GroupID = 22,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200054},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_115.T_Buff_Icon_115"),
      PreNodeIDs = {
        {
          values = {111}
        }
      }
    },
    {
      Name = "115",
      NodeID = 115,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "115_LOC_TalentName", "总攻获取"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "115_LOC_Description", "被<Pink_Regular_20>队长</>施加【<a Ulink=\"underline\">中毒</>】的敌人总攻值产出提高^C_50^%。"),
      ProperNoun = {3},
      Location = {3, 1},
      LeftRight = 2,
      Type = 1,
      GroupID = 23,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200043},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {99}
        }
      }
    },
    {
      Name = "116",
      NodeID = 116,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "116_LOC_TalentName", "总攻获取"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "116_LOC_Description", "被<Pink_Regular_20>己方全队</>施加【<a Ulink=\"underline\">中毒</>】的敌人总攻值产出提高^C_50^%。"),
      ProperNoun = {3},
      Location = {3, 1},
      LeftRight = 2,
      Type = 1,
      GroupID = 23,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200044},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {99}
        }
      }
    },
    {
      Name = "117",
      NodeID = 117,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "117_LOC_TalentName", "毒性增强Ⅱ"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "117_LOC_Description", "总攻期间<Pink_Regular_20>队长</>施加的【<a Ulink=\"underline\">中毒</>】结算间隔减少^C_40^%。"),
      ProperNoun = {3},
      Location = {3, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 24,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200045},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {115}
        }
      }
    },
    {
      Name = "118",
      NodeID = 118,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "118_LOC_TalentName", "毒性增强Ⅱ"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "118_LOC_Description", "总攻期间<Pink_Regular_20>己方全队</>施加的【<a Ulink=\"underline\">中毒</>】结算间隔减少^C_40^%。"),
      ProperNoun = {3},
      Location = {3, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 24,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200046},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {115}
        }
      }
    },
    {
      Name = "119",
      NodeID = 119,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "119_LOC_TalentName", "淬毒Ⅱ"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "119_LOC_Description", "<Pink_Regular_20>队长</>攻击处于【<a Ulink=\"underline\">中毒</>】状态的怪物伤害提高^C_40^%。"),
      ProperNoun = {3},
      Location = {4, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 25,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200007},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {115}
        }
      }
    },
    {
      Name = "120",
      NodeID = 120,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "120_LOC_TalentName", "淬毒Ⅱ"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "120_LOC_Description", "<Pink_Regular_20>己方全队</>攻击处于【<a Ulink=\"underline\">中毒</>】状态的怪物伤害提高^C_40^%。"),
      ProperNoun = {3},
      Location = {4, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 25,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200008},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {115}
        }
      }
    },
    {
      Name = "121",
      NodeID = 121,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "121_LOC_TalentName", "侵蚀补给"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "121_LOC_Description", "<Pink_Regular_20>队长</>添加【<a Ulink=\"underline\">中毒</>】时获得^C_1^点能量。"),
      ProperNoun = {3},
      Location = {3, 3},
      LeftRight = 2,
      Type = 1,
      GroupID = 26,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200021},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {117}
        },
        {
          values = {119}
        }
      }
    },
    {
      Name = "122",
      NodeID = 122,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "122_LOC_TalentName", "侵蚀补给"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "122_LOC_Description", "<Pink_Regular_20>己方全队</>添加【<a Ulink=\"underline\">中毒</>】时获得^C_1^点能量。"),
      ProperNoun = {3},
      Location = {3, 3},
      LeftRight = 2,
      Type = 1,
      GroupID = 26,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200022},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {117}
        },
        {
          values = {119}
        }
      }
    },
    {
      Name = "123",
      NodeID = 123,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "123_LOC_TalentName", "精准淬毒"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "123_LOC_Description", "<Pink_Regular_20>队长</>淬毒触发概率提高^C_10^%。"),
      ProperNoun = {},
      Location = {3, 5},
      LeftRight = 2,
      Type = 1,
      GroupID = 27,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100027},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {109}
        }
      }
    },
    {
      Name = "124",
      NodeID = 124,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "124_LOC_TalentName", "精准淬毒"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "124_LOC_Description", "<Pink_Regular_20>己方全队</>淬毒触发概率提高^C_10^%。"),
      ProperNoun = {},
      Location = {3, 5},
      LeftRight = 2,
      Type = 1,
      GroupID = 27,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100028},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {109}
        }
      }
    },
    {
      Name = "125",
      NodeID = 125,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "125_LOC_TalentName", "快速充能"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "125_LOC_Description", "癔兽连战专属：<Pink_Regular_20>队长</>进入总攻时获得^C_3^层充能。"),
      ProperNoun = {9},
      Location = {4, 6},
      LeftRight = 2,
      Type = 2,
      GroupID = 28,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 7,
      AbilityIDs = {7200055},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_115.T_Buff_Icon_115"),
      PreNodeIDs = {
        {
          values = {123}
        }
      }
    },
    {
      Name = "126",
      NodeID = 126,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "126_LOC_TalentName", "快速充能"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "126_LOC_Description", "癔兽连战专属：<Pink_Regular_20>己方全队</>进入总攻时获得^C_3^层充能。"),
      ProperNoun = {9},
      Location = {4, 6},
      LeftRight = 2,
      Type = 2,
      GroupID = 28,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200056},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_115.T_Buff_Icon_115"),
      PreNodeIDs = {
        {
          values = {123}
        }
      }
    },
    {
      Name = "127",
      NodeID = 127,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "127_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "127_LOC_Description", "巡游场域获得游戏券数量提高^C_25^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 1,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 9,
      ConditionIDs = {1015007},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Mauriat.T_Dynamic_PlayerIcon_Mauriat"),
      PreNodeIDs = {}
    },
    {
      Name = "128",
      NodeID = 128,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "128_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "128_LOC_Description", "巡游场域获得游戏券数量提高^C_30^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 2,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 10,
      ConditionIDs = {1015008},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Mauriat.T_Dynamic_PlayerIcon_Mauriat"),
      PreNodeIDs = {}
    },
    {
      Name = "129",
      NodeID = 129,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "129_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "129_LOC_Description", "巡游场域获得游戏券数量提高^C_35^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 3,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 11,
      ConditionIDs = {1015009},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Mauriat.T_Dynamic_PlayerIcon_Mauriat"),
      PreNodeIDs = {}
    },
    {
      Name = "130",
      NodeID = 130,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "130_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "130_LOC_Description", "巡游场域获得游戏券数量提高^C_40^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 4,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 12,
      ConditionIDs = {1015010},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Mauriat.T_Dynamic_PlayerIcon_Mauriat"),
      PreNodeIDs = {}
    },
    {
      Name = "131",
      NodeID = 131,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "131_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "131_LOC_Description", "巡游场域获得游戏券数量提高^C_45^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 5,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 13,
      ConditionIDs = {1015011},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Mauriat.T_Dynamic_PlayerIcon_Mauriat"),
      PreNodeIDs = {}
    },
    {
      Name = "132",
      NodeID = 132,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "132_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "132_LOC_Description", "巡游场域获得游戏券数量提高^C_50^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 6,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 14,
      ConditionIDs = {1015012},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Mauriat.T_Dynamic_PlayerIcon_Mauriat"),
      PreNodeIDs = {}
    },
    {
      Name = "133",
      NodeID = 133,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "133_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "133_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_4^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 1,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000003},
      EffectID = 0,
      ConditionIDs = {1016006},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Mauriat.MI_CharList_Motor_Circle_Mauriat"),
      PreNodeIDs = {}
    },
    {
      Name = "134",
      NodeID = 134,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "134_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "134_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_8^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 2,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000004},
      EffectID = 0,
      ConditionIDs = {1016007},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Mauriat.MI_CharList_Motor_Circle_Mauriat"),
      PreNodeIDs = {}
    },
    {
      Name = "135",
      NodeID = 135,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "135_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "135_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_12^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 3,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000005},
      EffectID = 0,
      ConditionIDs = {1016008},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Mauriat.MI_CharList_Motor_Circle_Mauriat"),
      PreNodeIDs = {}
    },
    {
      Name = "136",
      NodeID = 136,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "136_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "136_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_16^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 4,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000006},
      EffectID = 0,
      ConditionIDs = {1016009},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Mauriat.MI_CharList_Motor_Circle_Mauriat"),
      PreNodeIDs = {}
    },
    {
      Name = "137",
      NodeID = 137,
      PeriodID = 10024,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "137_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "137_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_20^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 5,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000007},
      EffectID = 0,
      ConditionIDs = {1016010},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Mauriat.MI_CharList_Motor_Circle_Mauriat"),
      PreNodeIDs = {}
    },
    {
      Name = "141",
      NodeID = 141,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "141_LOC_TalentName", "精密解构"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "141_LOC_Description", "<Pink_Regular_20>队长</>造成【破韧】时，【破韧】伤害提高^C_100^%。"),
      ProperNoun = {},
      Location = {2, 0},
      LeftRight = 1,
      Type = 1,
      GroupID = 1,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 2,
      AbilityIDs = {7100001},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {}
    },
    {
      Name = "142",
      NodeID = 142,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "142_LOC_TalentName", "精密解构"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "142_LOC_Description", "<Pink_Regular_20>己方全队</>造成【破韧】时，【破韧】伤害提高^C_100^%。"),
      ProperNoun = {},
      Location = {2, 0},
      LeftRight = 1,
      Type = 1,
      GroupID = 1,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100002},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {}
    },
    {
      Name = "143",
      NodeID = 143,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "143_LOC_TalentName", "破韧增幅"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "143_LOC_Description", "<Pink_Regular_20>队长</>破韧^C_1^次敌人全队伤害提高^C_6^%，至多叠加^C_7^次。"),
      ProperNoun = {},
      Location = {1, 1},
      LeftRight = 1,
      Type = 1,
      GroupID = 2,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100003},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {141}
        }
      }
    },
    {
      Name = "144",
      NodeID = 144,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "144_LOC_TalentName", "破韧增幅"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "144_LOC_Description", "<Pink_Regular_20>己方全队</>破韧^C_1^次敌人全队伤害提高^C_6^%，至多叠加^C_7^次。"),
      ProperNoun = {},
      Location = {1, 1},
      LeftRight = 1,
      Type = 1,
      GroupID = 2,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100004},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {141}
        }
      }
    },
    {
      Name = "145",
      NodeID = 145,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "145_LOC_TalentName", "模式转换"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "145_LOC_Description", "<Pink_Regular_20>队长</>连续造成【破韧】^C_2^次，则自身下一次手牌费用降低^C_2^。"),
      ProperNoun = {},
      Location = {0, 2},
      LeftRight = 1,
      Type = 1,
      GroupID = 3,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100005},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {143}
        }
      }
    },
    {
      Name = "146",
      NodeID = 146,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "146_LOC_TalentName", "模式转换"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "146_LOC_Description", "<Pink_Regular_20>己方全队</>连续造成【破韧】^C_2^次，则自身下一次手牌费用降低^C_2^。"),
      ProperNoun = {},
      Location = {0, 2},
      LeftRight = 1,
      Type = 1,
      GroupID = 3,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100006},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {143}
        }
      }
    },
    {
      Name = "147",
      NodeID = 147,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "147_LOC_TalentName", "防御增强"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "147_LOC_Description", "<Pink_Regular_20>队长</>使自身【防御】提高^C_80^%。"),
      ProperNoun = {},
      Location = {1, 2},
      LeftRight = 1,
      Type = 1,
      GroupID = 4,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100007},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {143}
        }
      }
    },
    {
      Name = "148",
      NodeID = 148,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "148_LOC_TalentName", "防御增强"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "148_LOC_Description", "<Pink_Regular_20>己方全队</>使自身【防御】提高^C_80^%。"),
      ProperNoun = {},
      Location = {1, 2},
      LeftRight = 1,
      Type = 1,
      GroupID = 4,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100008},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {143}
        }
      }
    },
    {
      Name = "149",
      NodeID = 149,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "149_LOC_TalentName", "破韧植入"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "149_LOC_Description", "<Pink_Regular_20>队长</>造成【破韧】时，对目标施加^C_1^层【<a Ulink=\"underline\">破防</>】。"),
      ProperNoun = {1},
      Location = {1, 3},
      LeftRight = 1,
      Type = 1,
      GroupID = 5,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100009},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {145}
        },
        {
          values = {147}
        }
      }
    },
    {
      Name = "150",
      NodeID = 150,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "150_LOC_TalentName", "破韧植入"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "150_LOC_Description", "<Pink_Regular_20>己方全队</>造成【破韧】时，对目标施加^C_1^层【<a Ulink=\"underline\">破防</>】。"),
      ProperNoun = {1},
      Location = {1, 3},
      LeftRight = 1,
      Type = 1,
      GroupID = 5,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100010},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {145}
        },
        {
          values = {147}
        }
      }
    },
    {
      Name = "151",
      NodeID = 151,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "151_LOC_TalentName", "仇恨抵抗"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "151_LOC_Description", "<Pink_Regular_20>队长</>【<a Ulink=\"underline\">抵挡</>】^C_1^层【<a Ulink=\"underline\">仇恨</>】。"),
      ProperNoun = {2, 6},
      Location = {2, 4},
      LeftRight = 1,
      Type = 1,
      GroupID = 6,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 5,
      AbilityIDs = {7200065},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {149}
        },
        {
          values = {163}
        }
      }
    },
    {
      Name = "152",
      NodeID = 152,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "152_LOC_TalentName", "仇恨抵抗"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "152_LOC_Description", "<Pink_Regular_20>己方全队</>【<a Ulink=\"underline\">抵挡</>】^C_1^层【<a Ulink=\"underline\">仇恨</>】。"),
      ProperNoun = {2, 6},
      Location = {2, 4},
      LeftRight = 1,
      Type = 1,
      GroupID = 6,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200066},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {149}
        },
        {
          values = {163}
        }
      }
    },
    {
      Name = "153",
      NodeID = 153,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "153_LOC_TalentName", "暴伤强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "153_LOC_Description", "<Pink_Regular_20>队长</>暴击伤害提高^C_40^%。"),
      ProperNoun = {},
      Location = {1, 5},
      LeftRight = 1,
      Type = 1,
      GroupID = 7,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100011},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {151}
        }
      }
    },
    {
      Name = "154",
      NodeID = 154,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "154_LOC_TalentName", "暴伤强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "154_LOC_Description", "<Pink_Regular_20>己方全队</>暴击伤害提高^C_40^%。"),
      ProperNoun = {},
      Location = {1, 5},
      LeftRight = 1,
      Type = 1,
      GroupID = 7,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100012},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {151}
        }
      }
    },
    {
      Name = "155",
      NodeID = 155,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "155_LOC_TalentName", "击碎仇恨"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "155_LOC_Description", "癔兽连战专属：<Pink_Regular_20>队长</>破韧Boss时【<a Ulink=\"underline\">抵挡</>】^C_1^层【<a Ulink=\"underline\">仇恨</>】。"),
      ProperNoun = {2, 6},
      Location = {0, 6},
      LeftRight = 1,
      Type = 2,
      GroupID = 8,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 7,
      AbilityIDs = {7200067},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {153}
        }
      }
    },
    {
      Name = "156",
      NodeID = 156,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "156_LOC_TalentName", "击碎仇恨"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "156_LOC_Description", "癔兽连战专属：<Pink_Regular_20>己方全队</>破韧Boss时【<a Ulink=\"underline\">抵挡</>】^C_1^层【<a Ulink=\"underline\">仇恨</>】。"),
      ProperNoun = {2, 6},
      Location = {0, 6},
      LeftRight = 1,
      Type = 2,
      GroupID = 8,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200068},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {153}
        }
      }
    },
    {
      Name = "157",
      NodeID = 157,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "157_LOC_TalentName", "破敌蓄势"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "157_LOC_Description", "<Pink_Regular_20>队长</>破韧目标时额外回复^C_5^点总攻值。"),
      ProperNoun = {},
      Location = {3, 1},
      LeftRight = 1,
      Type = 1,
      GroupID = 9,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200057},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {141}
        }
      }
    },
    {
      Name = "158",
      NodeID = 158,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "158_LOC_TalentName", "破敌蓄势"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "158_LOC_Description", "<Pink_Regular_20>己方全队</>破韧目标时额外回复^C_5^点总攻值。"),
      ProperNoun = {},
      Location = {3, 1},
      LeftRight = 1,
      Type = 1,
      GroupID = 9,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200058},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {141}
        }
      }
    },
    {
      Name = "159",
      NodeID = 159,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "159_LOC_TalentName", "极限解构"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "159_LOC_Description", "总攻期间<Pink_Regular_20>队长</>破韧伤害提高^C_5^%。"),
      ProperNoun = {},
      Location = {3, 2},
      LeftRight = 1,
      Type = 1,
      GroupID = 10,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200059},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {157}
        }
      }
    },
    {
      Name = "160",
      NodeID = 160,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "160_LOC_TalentName", "极限解构"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "160_LOC_Description", "总攻期间<Pink_Regular_20>己方全队</>破韧伤害提高^C_5^%。"),
      ProperNoun = {},
      Location = {3, 2},
      LeftRight = 1,
      Type = 1,
      GroupID = 10,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200060},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {157}
        }
      }
    },
    {
      Name = "161",
      NodeID = 161,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "161_LOC_TalentName", "汲能"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "161_LOC_Description", "总攻期间<Pink_Regular_20>队长</>破韧目标回复^C_1^点能量。"),
      ProperNoun = {},
      Location = {4, 2},
      LeftRight = 1,
      Type = 1,
      GroupID = 11,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200061},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {157}
        }
      }
    },
    {
      Name = "162",
      NodeID = 162,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "162_LOC_TalentName", "汲能"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "162_LOC_Description", "总攻期间<Pink_Regular_20>己方全队</>破韧目标回复^C_1^点能量。"),
      ProperNoun = {},
      Location = {4, 2},
      LeftRight = 1,
      Type = 1,
      GroupID = 11,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200062},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {157}
        }
      }
    },
    {
      Name = "163",
      NodeID = 163,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "163_LOC_TalentName", "反馈武装"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "163_LOC_Description", "<Pink_Regular_20>队长</>破韧时<Pink_Regular_20>全队</>提高^C_5^%防御（至多^C_20^层）。"),
      ProperNoun = {},
      Location = {3, 3},
      LeftRight = 1,
      Type = 1,
      GroupID = 12,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200063},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {159}
        },
        {
          values = {161}
        }
      }
    },
    {
      Name = "164",
      NodeID = 164,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "164_LOC_TalentName", "反馈武装"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "164_LOC_Description", "<Pink_Regular_20>己方全队</>破韧时<Pink_Regular_20>全队</>提高^C_5^%防御（至多^C_20^层）。"),
      ProperNoun = {},
      Location = {3, 3},
      LeftRight = 1,
      Type = 1,
      GroupID = 12,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200064},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {159}
        },
        {
          values = {161}
        }
      }
    },
    {
      Name = "165",
      NodeID = 165,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "165_LOC_TalentName", "自我强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "165_LOC_Description", "<Pink_Regular_20>队长</>造成【破韧】时，恢复^C_1.8^点能量。"),
      ProperNoun = {},
      Location = {3, 5},
      LeftRight = 1,
      Type = 1,
      GroupID = 13,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100013},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {151}
        }
      }
    },
    {
      Name = "166",
      NodeID = 166,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "166_LOC_TalentName", "自我强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "166_LOC_Description", "<Pink_Regular_20>己方全队</>造成【破韧】时，恢复^C_1.8^点能量。"),
      ProperNoun = {},
      Location = {3, 5},
      LeftRight = 1,
      Type = 1,
      GroupID = 13,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100014},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {151}
        }
      }
    },
    {
      Name = "167",
      NodeID = 167,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "167_LOC_TalentName", "脉冲立场"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "167_LOC_Description", "癔兽连战专属：<Pink_Regular_20>队长</>每^C_5^秒获得持续^C_1^秒的^C_20^%最大生命护盾。"),
      ProperNoun = {},
      Location = {4, 6},
      LeftRight = 1,
      Type = 2,
      GroupID = 14,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 7,
      AbilityIDs = {7200069},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {165}
        }
      }
    },
    {
      Name = "168",
      NodeID = 168,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "168_LOC_TalentName", "脉冲立场"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "168_LOC_Description", "癔兽连战专属：<Pink_Regular_20>己方全队</>每^C_5^秒获得持续^C_1^秒的^C_20^%最大生命护盾。"),
      ProperNoun = {},
      Location = {4, 6},
      LeftRight = 1,
      Type = 2,
      GroupID = 14,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200070},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {165}
        }
      }
    },
    {
      Name = "169",
      NodeID = 169,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "169_LOC_TalentName", "集火"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "169_LOC_Description", "总攻期间<Pink_Regular_20>队长</>技能有^C_100^%概率对命中敌人施加^C_1^层【<a Ulink=\"underline\">标记</>】。"),
      ProperNoun = {7},
      Location = {2, 0},
      LeftRight = 2,
      Type = 1,
      GroupID = 15,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 2,
      AbilityIDs = {7100029},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {}
    },
    {
      Name = "170",
      NodeID = 170,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "170_LOC_TalentName", "集火"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "170_LOC_Description", "总攻期间<Pink_Regular_20>己方全队</>技能有^C_100^%概率对命中敌人施加^C_1^层【<a Ulink=\"underline\">标记</>】。"),
      ProperNoun = {7},
      Location = {2, 0},
      LeftRight = 2,
      Type = 1,
      GroupID = 15,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100030},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {}
    },
    {
      Name = "171",
      NodeID = 171,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "171_LOC_TalentName", "攻击强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "171_LOC_Description", "每次进入总攻时，<Pink_Regular_20>队长</>攻击力提高^C_15^%，至多可叠加^C_2^层。"),
      ProperNoun = {},
      Location = {1, 1},
      LeftRight = 2,
      Type = 1,
      GroupID = 16,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100031},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {169}
        }
      }
    },
    {
      Name = "172",
      NodeID = 172,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "172_LOC_TalentName", "攻击强化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "172_LOC_Description", "每次进入总攻时，<Pink_Regular_20>己方全队</>攻击力提高^C_15^%，至多可叠加^C_2^层。"),
      ProperNoun = {},
      Location = {1, 1},
      LeftRight = 2,
      Type = 1,
      GroupID = 16,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100032},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {169}
        }
      }
    },
    {
      Name = "173",
      NodeID = 173,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "173_LOC_TalentName", "集火Ⅱ"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "173_LOC_Description", "<Pink_Regular_20>队长</>施加【<a Ulink=\"underline\">标记</>】的敌人对我方伤害降低^C_18^%。"),
      ProperNoun = {7},
      Location = {0, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 17,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100033},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {171}
        }
      }
    },
    {
      Name = "174",
      NodeID = 174,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "174_LOC_TalentName", "集火Ⅱ"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "174_LOC_Description", "<Pink_Regular_20>己方全队</>施加【<a Ulink=\"underline\">标记</>】的敌人对我方伤害降低^C_18^%。"),
      ProperNoun = {7},
      Location = {0, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 17,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100034},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {171}
        }
      }
    },
    {
      Name = "175",
      NodeID = 175,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "175_LOC_TalentName", "持续标记"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "175_LOC_Description", "<Pink_Regular_20>队长</>施加的【<a Ulink=\"underline\">标记</>】总攻结束也会存在。"),
      ProperNoun = {7},
      Location = {1, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 18,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100035},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {171}
        }
      }
    },
    {
      Name = "176",
      NodeID = 176,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "176_LOC_TalentName", "持续标记"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "176_LOC_Description", "<Pink_Regular_20>己方全队</>施加的【<a Ulink=\"underline\">标记</>】总攻结束也会存在。"),
      ProperNoun = {7},
      Location = {1, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 18,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100036},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {171}
        }
      }
    },
    {
      Name = "177",
      NodeID = 177,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "177_LOC_TalentName", "快速总攻"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "177_LOC_Description", "<Pink_Regular_20>队长</>使用特技获得^C_3^点总攻值。"),
      ProperNoun = {},
      Location = {1, 3},
      LeftRight = 2,
      Type = 1,
      GroupID = 19,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100037},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {173}
        },
        {
          values = {175}
        }
      }
    },
    {
      Name = "178",
      NodeID = 178,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "178_LOC_TalentName", "快速总攻"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "178_LOC_Description", "<Pink_Regular_20>己方全队</>使用特技获得^C_3^点总攻值。"),
      ProperNoun = {},
      Location = {1, 3},
      LeftRight = 2,
      Type = 1,
      GroupID = 19,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100038},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {173}
        },
        {
          values = {175}
        }
      }
    },
    {
      Name = "179",
      NodeID = 179,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "179_LOC_TalentName", "总攻蓄势"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "179_LOC_Description", "总攻期间<Pink_Regular_20>队长</>破韧伤害提高^C_50^%。"),
      ProperNoun = {},
      Location = {2, 4},
      LeftRight = 2,
      Type = 1,
      GroupID = 20,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 5,
      AbilityIDs = {7200079},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {177}
        },
        {
          values = {191}
        }
      }
    },
    {
      Name = "180",
      NodeID = 180,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "180_LOC_TalentName", "总攻蓄势"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "180_LOC_Description", "总攻期间<Pink_Regular_20>己方全队</>破韧伤害提高^C_50^%。"),
      ProperNoun = {},
      Location = {2, 4},
      LeftRight = 2,
      Type = 1,
      GroupID = 20,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200080},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {177}
        },
        {
          values = {191}
        }
      }
    },
    {
      Name = "181",
      NodeID = 181,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "181_LOC_TalentName", "生命补给"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "181_LOC_Description", "<Pink_Regular_20>队长</>进入总攻时，回复^C_25^%生命上限的生命值。"),
      ProperNoun = {},
      Location = {1, 5},
      LeftRight = 2,
      Type = 1,
      GroupID = 21,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100039},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {179}
        }
      }
    },
    {
      Name = "182",
      NodeID = 182,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "182_LOC_TalentName", "生命补给"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "182_LOC_Description", "<Pink_Regular_20>己方全队</>进入总攻时，回复^C_25^%生命上限的生命值。"),
      ProperNoun = {},
      Location = {1, 5},
      LeftRight = 2,
      Type = 1,
      GroupID = 21,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100040},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {179}
        }
      }
    },
    {
      Name = "183",
      NodeID = 183,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "183_LOC_TalentName", "泥潮回涌"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "183_LOC_Description", "癔兽连战专属：<Pink_Regular_20>队长</>每持有^C_1^张【<a Ulink=\"underline\">淤泥</>】牌，回能提高^C_50^点。"),
      ProperNoun = {10},
      Location = {0, 6},
      LeftRight = 2,
      Type = 2,
      GroupID = 22,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 7,
      AbilityIDs = {7200081},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {181}
        }
      }
    },
    {
      Name = "184",
      NodeID = 184,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "184_LOC_TalentName", "泥潮回涌"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "184_LOC_Description", "癔兽连战专属：<Pink_Regular_20>己方全队</>每持有^C_1^张【<a Ulink=\"underline\">淤泥</>】牌，回能提高^C_50^点。"),
      ProperNoun = {10},
      Location = {0, 6},
      LeftRight = 2,
      Type = 2,
      GroupID = 22,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200082},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {181}
        }
      }
    },
    {
      Name = "185",
      NodeID = 185,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "185_LOC_TalentName", "乘胜追击"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "185_LOC_Description", "总攻期间<Pink_Regular_20>队长</>击破敌人时延长^C_1^秒总攻时间。"),
      ProperNoun = {},
      Location = {3, 1},
      LeftRight = 2,
      Type = 1,
      GroupID = 23,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200071},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {169}
        }
      }
    },
    {
      Name = "186",
      NodeID = 186,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "186_LOC_TalentName", "乘胜追击"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "186_LOC_Description", "总攻期间<Pink_Regular_20>己方全队</>击破敌人时延长^C_1^秒总攻时间。"),
      ProperNoun = {},
      Location = {3, 1},
      LeftRight = 2,
      Type = 1,
      GroupID = 23,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200072},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {169}
        }
      }
    },
    {
      Name = "187",
      NodeID = 187,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "187_LOC_TalentName", "总攻汲能"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "187_LOC_Description", "总攻期间<Pink_Regular_20>队长</>回能提高^C_100^点。"),
      ProperNoun = {},
      Location = {3, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 24,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200073},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {185}
        }
      }
    },
    {
      Name = "188",
      NodeID = 188,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "188_LOC_TalentName", "总攻汲能"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "188_LOC_Description", "总攻期间<Pink_Regular_20>己方全队</>回能提高^C_100^点。"),
      ProperNoun = {},
      Location = {3, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 24,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200074},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {185}
        }
      }
    },
    {
      Name = "189",
      NodeID = 189,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "189_LOC_TalentName", "先发制韧"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "189_LOC_Description", "<Pink_Regular_20>队长</>进入总攻后首次出牌削韧提高^C_1^点。"),
      ProperNoun = {},
      Location = {4, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 25,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200075},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {185}
        }
      }
    },
    {
      Name = "190",
      NodeID = 190,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "190_LOC_TalentName", "先发制韧"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "190_LOC_Description", "<Pink_Regular_20>己方全队</>进入总攻后首次出牌削韧提高^C_1^点。"),
      ProperNoun = {},
      Location = {4, 2},
      LeftRight = 2,
      Type = 1,
      GroupID = 25,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200076},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {185}
        }
      }
    },
    {
      Name = "191",
      NodeID = 191,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "191_LOC_TalentName", "标记溢出"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "191_LOC_Description", "总攻期间<Pink_Regular_20>队长</>击破怪物则【<a Ulink=\"underline\">标记</>】层上限提高^C_5^层。"),
      ProperNoun = {7},
      Location = {3, 3},
      LeftRight = 2,
      Type = 1,
      GroupID = 26,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7200077},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {187}
        },
        {
          values = {189}
        }
      }
    },
    {
      Name = "192",
      NodeID = 192,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "192_LOC_TalentName", "标记溢出"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "192_LOC_Description", "总攻期间<Pink_Regular_20>己方全队</>击破怪物则【<a Ulink=\"underline\">标记</>】层上限提高^C_5^层。"),
      ProperNoun = {7},
      Location = {3, 3},
      LeftRight = 2,
      Type = 1,
      GroupID = 26,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200078},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {187}
        },
        {
          values = {189}
        }
      }
    },
    {
      Name = "193",
      NodeID = 193,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "193_LOC_TalentName", "总攻增幅"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "193_LOC_Description", "<Pink_Regular_20>队长</>处于总攻期间，造成伤害提高^C_80^%。"),
      ProperNoun = {},
      Location = {3, 5},
      LeftRight = 2,
      Type = 1,
      GroupID = 27,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 4,
      AbilityIDs = {7100041},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {179}
        }
      }
    },
    {
      Name = "194",
      NodeID = 194,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "194_LOC_TalentName", "总攻增幅"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "194_LOC_Description", "<Pink_Regular_20>己方全队</>处于总攻期间，造成伤害提高^C_80^%。"),
      ProperNoun = {},
      Location = {3, 5},
      LeftRight = 2,
      Type = 1,
      GroupID = 27,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7100042},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {179}
        }
      }
    },
    {
      Name = "195",
      NodeID = 195,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "195_LOC_TalentName", "破敌净化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "195_LOC_Description", "癔兽连战专属：<Pink_Regular_20>队长</>击破敌人时消除^C_1^张【<a Ulink=\"underline\">淤泥</>】牌，触发间隔^C_5^秒。"),
      ProperNoun = {10},
      Location = {4, 6},
      LeftRight = 2,
      Type = 2,
      GroupID = 28,
      Level = 1,
      CurrencyCost = {18, 1},
      CoinCost = 7,
      AbilityIDs = {7200083},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {193}
        }
      }
    },
    {
      Name = "196",
      NodeID = 196,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "196_LOC_TalentName", "破敌净化"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "196_LOC_Description", "癔兽连战专属：<Pink_Regular_20>己方全队</>击破敌人时消除^C_1^张【<a Ulink=\"underline\">淤泥</>】牌，触发间隔^C_5^秒。"),
      ProperNoun = {10},
      Location = {4, 6},
      LeftRight = 2,
      Type = 2,
      GroupID = 28,
      Level = 2,
      CurrencyCost = {19, 1},
      CoinCost = 5,
      AbilityIDs = {7200084},
      EffectID = 0,
      ConditionIDs = {},
      Icon = FGameAssetID(""),
      PreNodeIDs = {
        {
          values = {193}
        }
      }
    },
    {
      Name = "197",
      NodeID = 197,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "197_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "197_LOC_Description", "获得的巡游礼物代币数量提高^C_25^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 1,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 17,
      ConditionIDs = {1015013},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Zola.T_Dynamic_PlayerIcon_Zola"),
      PreNodeIDs = {}
    },
    {
      Name = "198",
      NodeID = 198,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "198_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "198_LOC_Description", "获得的巡游礼物代币数量提高^C_30^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 2,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 18,
      ConditionIDs = {1015014},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Zola.T_Dynamic_PlayerIcon_Zola"),
      PreNodeIDs = {}
    },
    {
      Name = "199",
      NodeID = 199,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "199_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "199_LOC_Description", "获得的巡游礼物代币数量提高^C_35^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 3,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 19,
      ConditionIDs = {1015015},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Zola.T_Dynamic_PlayerIcon_Zola"),
      PreNodeIDs = {}
    },
    {
      Name = "200",
      NodeID = 200,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "200_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "200_LOC_Description", "获得的巡游礼物代币数量提高^C_40^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 4,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 20,
      ConditionIDs = {1015016},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Zola.T_Dynamic_PlayerIcon_Zola"),
      PreNodeIDs = {}
    },
    {
      Name = "201",
      NodeID = 201,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "201_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "201_LOC_Description", "获得的巡游礼物代币数量提高^C_45^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 5,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 21,
      ConditionIDs = {1015017},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Zola.T_Dynamic_PlayerIcon_Zola"),
      PreNodeIDs = {}
    },
    {
      Name = "202",
      NodeID = 202,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "202_LOC_TalentName", "角色共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "202_LOC_Description", "获得的巡游礼物代币数量提高^C_50^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 1,
      Type = 3,
      GroupID = 29,
      Level = 6,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {},
      EffectID = 22,
      ConditionIDs = {1015018},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/CharaHead/Round/T_Dynamic_PlayerIcon_Zola.T_Dynamic_PlayerIcon_Zola"),
      PreNodeIDs = {}
    },
    {
      Name = "203",
      NodeID = 203,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "203_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "203_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_4^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 1,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000003},
      EffectID = 0,
      ConditionIDs = {1016011},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Zola.MI_CharList_Motor_Circle_Zola"),
      PreNodeIDs = {}
    },
    {
      Name = "204",
      NodeID = 204,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "204_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "204_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_8^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 2,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000004},
      EffectID = 0,
      ConditionIDs = {1016012},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Zola.MI_CharList_Motor_Circle_Zola"),
      PreNodeIDs = {}
    },
    {
      Name = "205",
      NodeID = 205,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "205_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "205_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_12^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 3,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000005},
      EffectID = 0,
      ConditionIDs = {1016013},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Zola.MI_CharList_Motor_Circle_Zola"),
      PreNodeIDs = {}
    },
    {
      Name = "206",
      NodeID = 206,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "206_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "206_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_16^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 4,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000006},
      EffectID = 0,
      ConditionIDs = {1016014},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Zola.MI_CharList_Motor_Circle_Zola"),
      PreNodeIDs = {}
    },
    {
      Name = "207",
      NodeID = 207,
      PeriodID = 10034,
      LOC_TalentName = FLocText("GWActivityTalentTreeCfgClient", "207_LOC_TalentName", "机车共鸣"),
      LOC_Description = FLocText("GWActivityTalentTreeCfgClient", "207_LOC_Description", "<Pink_Regular_20>巡游场域</>中<Pink_Regular_20>队长</>防御提高^C_20^%。"),
      ProperNoun = {},
      Location = {},
      LeftRight = 2,
      Type = 3,
      GroupID = 30,
      Level = 5,
      CurrencyCost = {},
      CoinCost = 0,
      AbilityIDs = {7000007},
      EffectID = 0,
      ConditionIDs = {1016015},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Materials/Dynamic/Motor/circle/MI_CharList_Motor_Circle_Zola.MI_CharList_Motor_Circle_Zola"),
      PreNodeIDs = {}
    }
  }
}
