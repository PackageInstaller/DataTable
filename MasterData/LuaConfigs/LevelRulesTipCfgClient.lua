local FLocText = UE.FLocText
return {
  count = 8,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_LevelRulesTip = FLocText("LevelRulesTipCfgClient", "1_LOC_LevelRulesTip", "我方角色不进行普通攻击")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_LevelRulesTip = FLocText("LevelRulesTipCfgClient", "2_LOC_LevelRulesTip", "我方角色造成的伤害不会暴击")
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_LevelRulesTip = FLocText("LevelRulesTipCfgClient", "3_LOC_LevelRulesTip", "起始便可发起总攻")
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LOC_LevelRulesTip = FLocText("LevelRulesTipCfgClient", "4_LOC_LevelRulesTip", "无法发起总攻")
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      LOC_LevelRulesTip = FLocText("LevelRulesTipCfgClient", "5_LOC_LevelRulesTip", "能量恢复速度提升")
    },
    ["6"] = {
      Name = "6",
      ID = 6,
      LOC_LevelRulesTip = FLocText("LevelRulesTipCfgClient", "6_LOC_LevelRulesTip", "能量恢复速度降低")
    },
    ["7"] = {
      Name = "7",
      ID = 7,
      LOC_LevelRulesTip = FLocText("LevelRulesTipCfgClient", "7_LOC_LevelRulesTip", "总攻值获取效率提升")
    },
    ["8"] = {
      Name = "8",
      ID = 8,
      LOC_LevelRulesTip = FLocText("LevelRulesTipCfgClient", "8_LOC_LevelRulesTip", "总攻值获取效率降低")
    }
  }
}
