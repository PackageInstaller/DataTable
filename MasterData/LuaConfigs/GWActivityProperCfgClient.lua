local FLocText = UE.FLocText
return {
  count = 10,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_ProperName = FLocText("GWActivityProperCfgClient", "1_LOC_ProperName", "破防"),
      LOC_Description = FLocText("GWActivityProperCfgClient", "1_LOC_Description", "<Pink_Regular_24>破防</>：防御降低^C_12^%，可叠加3层。")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_ProperName = FLocText("GWActivityProperCfgClient", "2_LOC_ProperName", "仇恨"),
      LOC_Description = FLocText("GWActivityProperCfgClient", "2_LOC_Description", "<Pink_Regular_24>仇恨</>：每层仇恨会使得鲸骸反击伤害提高。")
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_ProperName = FLocText("GWActivityProperCfgClient", "3_LOC_ProperName", "中毒"),
      LOC_Description = FLocText("GWActivityProperCfgClient", "3_LOC_Description", "<Pink_Regular_24>中毒</>：使目标受到自身^C_15^%攻击力的持续伤害,每^C_2^秒生效一次,持续^C_20^秒。")
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LOC_ProperName = FLocText("GWActivityProperCfgClient", "4_LOC_ProperName", "诅咒"),
      LOC_Description = FLocText("GWActivityProperCfgClient", "4_LOC_Description", "<Pink_Regular_24>诅咒</>：队伍持有指定层数诅咒,万径之王会获得攻击提高。")
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      LOC_ProperName = FLocText("GWActivityProperCfgClient", "5_LOC_ProperName", "虚弱"),
      LOC_Description = FLocText("GWActivityProperCfgClient", "5_LOC_Description", "<Pink_Regular_24>虚弱</>：自身受到的伤害提高^C_10^%。")
    },
    ["6"] = {
      Name = "6",
      ID = 6,
      LOC_ProperName = FLocText("GWActivityProperCfgClient", "6_LOC_ProperName", "抵挡"),
      LOC_Description = FLocText("GWActivityProperCfgClient", "6_LOC_Description", "<Pink_Regular_24>抵挡</>：持有对应减益状态时，消除^C_1^层并失去抵抗。")
    },
    ["7"] = {
      Name = "7",
      ID = 7,
      LOC_ProperName = FLocText("GWActivityProperCfgClient", "7_LOC_ProperName", "标记"),
      LOC_Description = FLocText("GWActivityProperCfgClient", "7_LOC_Description", "<Pink_Regular_24>标记</>：受到伤害提高^C_30^%，退出总攻时被移除，可叠加5层。")
    },
    ["8"] = {
      Name = "8",
      ID = 8,
      LOC_ProperName = FLocText("GWActivityProperCfgClient", "8_LOC_ProperName", "祝福"),
      LOC_Description = FLocText("GWActivityProperCfgClient", "8_LOC_Description", "<Pink_Regular_24>祝福</>：进入总攻时合一频率根据队伍祝福总层数扣除韧性。")
    },
    ["9"] = {
      Name = "9",
      ID = 9,
      LOC_ProperName = FLocText("GWActivityProperCfgClient", "9_LOC_ProperName", "充能"),
      LOC_Description = FLocText("GWActivityProperCfgClient", "9_LOC_Description", "<Pink_Regular_24>充能</>：拥有充能时消耗指定层数，不触发箱潜王的淤泥浆计数")
    },
    ["10"] = {
      Name = "10",
      ID = 10,
      LOC_ProperName = FLocText("GWActivityProperCfgClient", "10_LOC_ProperName", "淤泥"),
      LOC_Description = FLocText("GWActivityProperCfgClient", "10_LOC_Description", "<Pink_Regular_24>淤泥</>：箱潜王塞入手牌的限时卡牌，需在限时内打出，超时销毁并消耗能量。")
    }
  }
}
