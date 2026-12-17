local FLocText = UE.FLocText
return {
  count = 210,
  rows = {
    ["10140"] = {
      Name = "10140",
      CharId = "101",
      Quality = "4",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "10140_LOC_Name", "A级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10140_LOC_Desc", ""),
      EffectID = "",
      ItemCost = {},
      StageReward = {}
    },
    ["10141"] = {
      Name = "10141",
      CharId = "101",
      Quality = "4",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "10141_LOC_Name", "A级·花阶1效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10141_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>生命值上限</>提高<Chara_Pink_Regular_20>^C_80^</>，<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_10^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300101, Count = 30}
      },
      StageReward = {}
    },
    ["10142"] = {
      Name = "10142",
      CharId = "101",
      Quality = "4",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "10142_LOC_Name", "A级·花阶2效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10142_LOC_Desc", "★ 职业特性解锁\n{CharName}觉醒职业特性<Chara_Pink_Regular_20>【援护】</>。\n\n<Chara_Pink_Regular_20>【援护】</>效果\n为己方队友提供保护，提升^C_10^%全队防御力来保障输出环境。"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300101, Count = 30}
      },
      StageReward = {}
    },
    ["10143"] = {
      Name = "10143",
      CharId = "101",
      Quality = "4",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "10143_LOC_Name", "A级·花阶3效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10143_LOC_Desc", "★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "101502",
      ItemCost = {
        {ItemId = 1300101, Count = 60}
      },
      StageReward = {}
    },
    ["10144"] = {
      Name = "10144",
      CharId = "101",
      Quality = "4",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "10144_LOC_Name", "A级·花阶4效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10144_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>治疗效率</>提高<Chara_Pink_Regular_20>^C_4^%</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300101, Count = 90}
      },
      StageReward = {}
    },
    ["10145"] = {
      Name = "10145",
      CharId = "101",
      Quality = "4",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "10145_LOC_Name", "A级·花阶5效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10145_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>理智属性伤害</>提高<CHARA_PINK_REGULAR_20>^C_3^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_15^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300101, Count = 120}
      },
      StageReward = {}
    },
    ["10150"] = {
      Name = "10150",
      CharId = "101",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "10150_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10150_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的基础属性与属性成长提升。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "101501|101503",
      ItemCost = {
        {ItemId = 1300101, Count = 120},
        {ItemId = 1190101, Count = 10}
      },
      StageReward = {}
    },
    ["10151"] = {
      Name = "10151",
      CharId = "101",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "10151_LOC_Name", "未完成的预言诗"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10151_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "101511|101503",
      ItemCost = {
        {ItemId = 1300101, Count = 120},
        {ItemId = 1190101, Count = 10}
      },
      StageReward = {
        {ID = 1130101, Count = 1}
      }
    },
    ["10152"] = {
      Name = "10152",
      CharId = "101",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "10152_LOC_Name", "她走入无物之阵"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10152_LOC_Desc", "★ 绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【繁星热舞】</>的持续时间延长<Chara_Pink_Regular_20>^C_3^</>秒；释放<Chara_Pink_Regular_20>【命运之轮】</>时立即为己方全队回复相当于{CharName}生命上限<Chara_Pink_Regular_20>^C_9.2^%</>的生命值。<:/>"),
      EffectID = "10152.0",
      ItemCost = {
        {ItemId = 1300101, Count = 150},
        {ItemId = 1190101, Count = 12}
      },
      StageReward = {}
    },
    ["10153"] = {
      Name = "10153",
      CharId = "101",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "10153_LOC_Name", "月船冠冕的眼泪"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10153_LOC_Desc", "★ 绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【繁星热舞】</>生效期间，处于满生命值的己方队友可持续回复能量。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>治疗效率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "10153.0",
      ItemCost = {
        {ItemId = 1300101, Count = 210},
        {ItemId = 1190101, Count = 18}
      },
      StageReward = {}
    },
    ["10154"] = {
      Name = "10154",
      CharId = "101",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "10154_LOC_Name", "第一千七百二十次可能性"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10154_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "101541|101503",
      ItemCost = {
        {ItemId = 1300101, Count = 240},
        {ItemId = 1190101, Count = 20}
      },
      StageReward = {}
    },
    ["10155"] = {
      Name = "10155",
      CharId = "101",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "10155_LOC_Name", "少女啊，化身为光吧"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10155_LOC_Desc", "★ 绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【命运之轮】</>每次造成治疗效果时，使该目标攻击力提高相当于{CharName}防御力的<Chara_Pink_Regular_20>^C_4.5^%</>，最多可叠加<Chara_Pink_Regular_20>^C_5^</>层，持续<Chara_Pink_Regular_20>^C_30^</>秒，每层独立计时。<:/>"),
      EffectID = "10155.0",
      ItemCost = {
        {ItemId = 1300101, Count = 240},
        {ItemId = 1190101, Count = 20}
      },
      StageReward = {}
    },
    ["10240"] = {
      Name = "10240",
      CharId = "102",
      Quality = "4",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "10240_LOC_Name", "A级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10240_LOC_Desc", ""),
      EffectID = "",
      ItemCost = {},
      StageReward = {}
    },
    ["10241"] = {
      Name = "10241",
      CharId = "102",
      Quality = "4",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "10241_LOC_Name", "A级·花阶1效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10241_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>生命值上限</>提高<Chara_Pink_Regular_20>^C_40^</>，<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_20^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300102, Count = 30}
      },
      StageReward = {}
    },
    ["10242"] = {
      Name = "10242",
      CharId = "102",
      Quality = "4",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "10242_LOC_Name", "A级·花阶2效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10242_LOC_Desc", "★ 职业特性解锁\n{CharName}觉醒职业特性<Chara_Pink_Regular_20>【主攻】</>。\n\n<Chara_Pink_Regular_20>【主攻】</>效果\n队伍中的主要输出角色，能提升自身造成的^C_30^%的最终伤害。"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300102, Count = 30}
      },
      StageReward = {}
    },
    ["10243"] = {
      Name = "10243",
      CharId = "102",
      Quality = "4",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "10243_LOC_Name", "A级·花阶3效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10243_LOC_Desc", "★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "102502",
      ItemCost = {
        {ItemId = 1300102, Count = 60}
      },
      StageReward = {}
    },
    ["10244"] = {
      Name = "10244",
      CharId = "102",
      Quality = "4",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "10244_LOC_Name", "A级·花阶4效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10244_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_4^%</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300102, Count = 90}
      },
      StageReward = {}
    },
    ["10245"] = {
      Name = "10245",
      CharId = "102",
      Quality = "4",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "10245_LOC_Name", "A级·花阶5效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10245_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>热情属性伤害</>提高<CHARA_PINK_REGULAR_20>^C_3^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_10^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300102, Count = 120}
      },
      StageReward = {}
    },
    ["10250"] = {
      Name = "10250",
      CharId = "102",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "10250_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10250_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的基础属性与属性成长提升。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "102501|102503",
      ItemCost = {
        {ItemId = 1300102, Count = 120},
        {ItemId = 1190102, Count = 10}
      },
      StageReward = {}
    },
    ["10251"] = {
      Name = "10251",
      CharId = "102",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "10251_LOC_Name", "有害失真"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10251_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "102511|102503",
      ItemCost = {
        {ItemId = 1300102, Count = 120},
        {ItemId = 1190102, Count = 10}
      },
      StageReward = {
        {ID = 1130102, Count = 1}
      }
    },
    ["10252"] = {
      Name = "10252",
      CharId = "102",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "10252_LOC_Name", "火写的字"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10252_LOC_Desc", "★ 被动加强\n<PassiveEnhance><Chara_Pink_Regular_20>【雨夜与烈火】</>或<Chara_Pink_Regular_20>【燃烧中永生的范塔玛】</>造成暴击时，自身获得<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【激奏】</>效果。\n<Chara_Pink_Regular_20>【激奏】</>：使自身造成的伤害提高<Chara_Pink_Regular_20>^C_15^%</>，最多可叠加<Chara_Pink_Regular_20>^C_3^</>层，持续<Chara_Pink_Regular_20>^C_15^</>秒，每层独立计时。<:/>"),
      EffectID = "10252.0",
      ItemCost = {
        {ItemId = 1300102, Count = 150},
        {ItemId = 1190102, Count = 12}
      },
      StageReward = {}
    },
    ["10253"] = {
      Name = "10253",
      CharId = "102",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "10253_LOC_Name", "不协和音程"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10253_LOC_Desc", "★ 被动加强\n<PassiveEnhance>总攻期间，<Chara_Pink_Regular_20>【雨夜与烈火】</>或<Chara_Pink_Regular_20>【燃烧中永生的范塔玛】</>命中主目标时，会对其施加<Chara_Pink_Regular_20>【低音】</>效果。\n<Chara_Pink_Regular_20>【低音】</>：使其防御力降低<Chara_Pink_Regular_20>^C_8^%</>，最多可叠加<Chara_Pink_Regular_20>^C_3^</>层，持续<Chara_Pink_Regular_20>^C_15^</>秒。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "10253.0",
      ItemCost = {
        {ItemId = 1300102, Count = 210},
        {ItemId = 1190102, Count = 18}
      },
      StageReward = {}
    },
    ["10254"] = {
      Name = "10254",
      CharId = "102",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "10254_LOC_Name", "只待天明"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10254_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "102541|102503",
      ItemCost = {
        {ItemId = 1300102, Count = 240},
        {ItemId = 1190102, Count = 20}
      },
      StageReward = {}
    },
    ["10255"] = {
      Name = "10255",
      CharId = "102",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "10255_LOC_Name", "其名用火铸写于天空"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10255_LOC_Desc", "★ 被动加强\n<PassiveEnhance>当<Chara_Pink_Regular_20>【过载】</>不少于<Chara_Pink_Regular_20>^C_8^</>点时，{CharName}的暴击率提高<Chara_Pink_Regular_20>^C_12^%</>，暴击伤害提高<Chara_Pink_Regular_20>^C_36^%</>。<:/>\n"),
      EffectID = "10255.0",
      ItemCost = {
        {ItemId = 1300102, Count = 240},
        {ItemId = 1190102, Count = 20}
      },
      StageReward = {}
    },
    ["10350"] = {
      Name = "10350",
      CharId = "103",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "10350_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10350_LOC_Desc", "\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "103501|103502|103503",
      ItemCost = {},
      StageReward = {}
    },
    ["10351"] = {
      Name = "10351",
      CharId = "103",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "10351_LOC_Name", "归途的暗卫"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10351_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "103511|103503",
      ItemCost = {
        {ItemId = 1300103, Count = 80}
      },
      StageReward = {
        {ID = 1130103, Count = 1}
      }
    },
    ["10352"] = {
      Name = "10352",
      CharId = "103",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "10352_LOC_Name", "黎明前变格"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10352_LOC_Desc", "★ 被动加强\n<PassiveEnhance>{CharName}每次使用绝技后，<Chara_Pink_Regular_20>【群狼精魄】</>上限提高<Chara_Pink_Regular_20>^C_100^</>，最多累计<Chara_Pink_Regular_20>^C_6^</>次，持续到战斗结束。<:/>"),
      EffectID = "10352.0",
      ItemCost = {
        {ItemId = 1300103, Count = 100}
      },
      StageReward = {}
    },
    ["10353"] = {
      Name = "10353",
      CharId = "103",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "10353_LOC_Name", "灯塔立于雨夜"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10353_LOC_Desc", "★ 特技加强\n<SpecialEnhance><Chara_Pink_Regular_20>【猎人印记】</>的持续时间提高至<Chara_Pink_Regular_20>^C_24^</>秒；特技仅命中<Chara_Pink_Regular_20>^C_1^</>名敌方单位时，额外为该敌方单位施加<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【猎人印记】</>。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "10353.0",
      ItemCost = {
        {ItemId = 1300103, Count = 140}
      },
      StageReward = {}
    },
    ["10354"] = {
      Name = "10354",
      CharId = "103",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "10354_LOC_Name", "见寒光一瞬闪动"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10354_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "103541|103503",
      ItemCost = {
        {ItemId = 1300103, Count = 160}
      },
      StageReward = {}
    },
    ["10355"] = {
      Name = "10355",
      CharId = "103",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "10355_LOC_Name", "日落后守望"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10355_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>\t\n{CharName}绝技每次造成伤害时，给目标施加一层<Chara_Pink_Regular_20>【猎物】</>，持续到绝技结束。\n\n<Chara_Pink_Regular_20>【猎物】</>：受到暴击伤害提高<Chara_Pink_Regular_20>^C_10^%</>。目标死亡时，{CharName}获得<Chara_Pink_Regular_20>^C_50^</>点<Chara_Pink_Regular_20>【群狼精魄】</>。<:/>"),
      EffectID = "10355.0",
      ItemCost = {
        {ItemId = 1300103, Count = 160}
      },
      StageReward = {}
    },
    ["10440"] = {
      Name = "10440",
      CharId = "104",
      Quality = "4",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "10440_LOC_Name", "A级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10440_LOC_Desc", ""),
      EffectID = "",
      ItemCost = {},
      StageReward = {}
    },
    ["10441"] = {
      Name = "10441",
      CharId = "104",
      Quality = "4",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "10441_LOC_Name", "A级·花阶1效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10441_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>生命值上限</>提高<Chara_Pink_Regular_20>^C_60^</>，<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_15^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300104, Count = 30}
      },
      StageReward = {}
    },
    ["10442"] = {
      Name = "10442",
      CharId = "104",
      Quality = "4",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "10442_LOC_Name", "A级·花阶2效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10442_LOC_Desc", "★ 职业特性解锁\n{CharName}觉醒职业特性<Chara_Pink_Regular_20>【协击】</>。\n\n<Chara_Pink_Regular_20>【协击】</>效果\n提升^C_10^%的能量恢复以协助队友的攻击，提高队伍的整体水平。"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300104, Count = 30}
      },
      StageReward = {}
    },
    ["10443"] = {
      Name = "10443",
      CharId = "104",
      Quality = "4",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "10443_LOC_Name", "A级·花阶3效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10443_LOC_Desc", "★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "104502",
      ItemCost = {
        {ItemId = 1300104, Count = 60}
      },
      StageReward = {}
    },
    ["10444"] = {
      Name = "10444",
      CharId = "104",
      Quality = "4",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "10444_LOC_Name", "A级·花阶4效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10444_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_4^%</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300104, Count = 90}
      },
      StageReward = {}
    },
    ["10445"] = {
      Name = "10445",
      CharId = "104",
      Quality = "4",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "10445_LOC_Name", "A级·花阶5效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10445_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>热情属性伤害</>提高<CHARA_PINK_REGULAR_20>^C_3^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_12^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300104, Count = 120}
      },
      StageReward = {}
    },
    ["10450"] = {
      Name = "10450",
      CharId = "104",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "10450_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10450_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的基础属性与属性成长提升。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "104501|104503",
      ItemCost = {
        {ItemId = 1300104, Count = 120},
        {ItemId = 1190104, Count = 10}
      },
      StageReward = {}
    },
    ["10451"] = {
      Name = "10451",
      CharId = "104",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "10451_LOC_Name", "别当胆小鬼!"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10451_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "104511|104503",
      ItemCost = {
        {ItemId = 1300104, Count = 120},
        {ItemId = 1190104, Count = 10}
      },
      StageReward = {
        {ID = 1130104, Count = 1}
      }
    },
    ["10452"] = {
      Name = "10452",
      CharId = "104",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "10452_LOC_Name", "炮轰全世界"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10452_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>释放<Chara_Pink_Regular_20>【宇宙大爆炸】</>时，会对命中的敌方单位追加施加<Chara_Pink_Regular_20>【爆爆锁定】</>效果。<:/>\n\n★ 特技加强\n<SpecialEnhance><Chara_Pink_Regular_20>【PUNK！PANG！】</>命中有<Chara_Pink_Regular_20>【爆爆锁定】</>的敌方单位时，获得<Chara_Pink_Regular_20>^C_1^</>点<Chara_Pink_Regular_20>【过载】</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>总攻期间，带有<Chara_Pink_Regular_20>【爆爆锁定】</>的敌方单位受到的克制伤害提高<Chara_Pink_Regular_20>^C_25^%</>。<:/>"),
      EffectID = "104521|104522",
      ItemCost = {
        {ItemId = 1300104, Count = 150},
        {ItemId = 1190104, Count = 12}
      },
      StageReward = {}
    },
    ["10453"] = {
      Name = "10453",
      CharId = "104",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "10453_LOC_Name", "自由火药厂"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10453_LOC_Desc", "★ 绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【宇宙大爆炸】</>技能结束后，{CharName}基于当前<Chara_Pink_Regular_20>【过载】</>点数，对技能目标额外造成一次伤害，每点<Chara_Pink_Regular_20>【过载】</>造成<Chara_Pink_Regular_20>^C_4.6^%</>攻击力的伤害。<:/>\n\n★ 特技加强\n<SpecialEnhance><Chara_Pink_Regular_20>【PUNK！PANG！】</>技能结束后，{CharName}基于当前<Chara_Pink_Regular_20>【过载】</>点数，对技能目标额外造成一次伤害，每点<Chara_Pink_Regular_20>【过载】</>造成<Chara_Pink_Regular_20>^C_4.6^%</>攻击力的伤害。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "10453.0",
      ItemCost = {
        {ItemId = 1300104, Count = 210},
        {ItemId = 1190104, Count = 18}
      },
      StageReward = {}
    },
    ["10454"] = {
      Name = "10454",
      CharId = "104",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "10454_LOC_Name", "不稳定的因子"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10454_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "104541|104503",
      ItemCost = {
        {ItemId = 1300104, Count = 240},
        {ItemId = 1190104, Count = 20}
      },
      StageReward = {}
    },
    ["10455"] = {
      Name = "10455",
      CharId = "104",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "10455_LOC_Name", "超·究极大炸弹!"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10455_LOC_Desc", "★ 被动加强\n<PassiveEnhance>总攻期间，我方单位使用技能前，技能拥有者获得<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【超温】</>；<Chara_Pink_Regular_20>【超温】</>：攻击力提高<Chara_Pink_Regular_20>^C_9^%</>，造成的伤害提高<Chara_Pink_Regular_20>^C_9^%</>，最多可叠加<Chara_Pink_Regular_20>^C_3^</>层，每层独立计时。<:/>"),
      EffectID = "10455|104552",
      ItemCost = {
        {ItemId = 1300104, Count = 240},
        {ItemId = 1190104, Count = 20}
      },
      StageReward = {}
    },
    ["10550"] = {
      Name = "10550",
      CharId = "105",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "10550_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10550_LOC_Desc", "★ 绝技加强\n普罗米的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。\n\n★ 特技加强\n普罗米的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。\n\n★ 被动加强\n普罗米的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。"),
      EffectID = "105501|105502|105503",
      ItemCost = {},
      StageReward = {}
    },
    ["10551"] = {
      Name = "10551",
      CharId = "105",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "10551_LOC_Name", "无言悲悯之姿"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10551_LOC_Desc", "◎ 属性加成\n普罗米的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30%^</>。\n\n★ 特技加强\n普罗米的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。\n\n★ 被动加强\n普罗米的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。"),
      EffectID = "105511|105503",
      ItemCost = {
        {ItemId = 1300105, Count = 80}
      },
      StageReward = {
        {ID = 1130105, Count = 1}
      }
    },
    ["10552"] = {
      Name = "10552",
      CharId = "105",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "10552_LOC_Name", "盗火者无需自救"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10552_LOC_Desc", "★ 绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【弹射】</>可以重复选择同一名敌方，每名敌方最多可被弹射<Chara_Pink_Regular_20>^C_2^</>次；弹射伤害降低后，最低不低于初始弹射伤害的<Chara_Pink_Regular_20>^C_50^%</>。<:/>"),
      EffectID = "10552.0",
      ItemCost = {
        {ItemId = 1300105, Count = 100}
      },
      StageReward = {}
    },
    ["10553"] = {
      Name = "10553",
      CharId = "105",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "10553_LOC_Name", "愚者梦中所见"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10553_LOC_Desc", "★ 被动加强\n<PassiveEnhance>己方全队造成的克制伤害提高<Chara_Pink_Regular_20>^C_15^%</>。<:/>\n\n◎ 属性加成\n{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。"),
      EffectID = "10553.0",
      ItemCost = {
        {ItemId = 1300105, Count = 140}
      },
      StageReward = {}
    },
    ["10554"] = {
      Name = "10554",
      CharId = "105",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "10554_LOC_Name", "独自一人的狂宴"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10554_LOC_Desc", "◎ 属性加成\n普罗米的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。\n\n★ 绝技加强\n普罗米的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。\n\n★ 被动加强\n普罗米的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。"),
      EffectID = "105541|105503",
      ItemCost = {
        {ItemId = 1300105, Count = 160}
      },
      StageReward = {}
    },
    ["10555"] = {
      Name = "10555",
      CharId = "105",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "10555_LOC_Name", "因那火与硫磺尚未降下"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10555_LOC_Desc", "★ 绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【弹射】</>的初始伤害提高<Chara_Pink_Regular_20>^C_80^%</>；每次<Chara_Pink_Regular_20>【弹射】</>时，有<Chara_Pink_Regular_20>^C_5^%</>的基础概率不消耗<Chara_Pink_Regular_20>【弹射】</>次数，当前每拥有<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【慢热选手】</>，该概率额外提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "10555.0",
      ItemCost = {
        {ItemId = 1300105, Count = 160}
      },
      StageReward = {}
    },
    ["10650"] = {
      Name = "10650",
      CharId = "106",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "10650_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10650_LOC_Desc", "\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "106501|106502|106503",
      ItemCost = {},
      StageReward = {}
    },
    ["10651"] = {
      Name = "10651",
      CharId = "106",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "10651_LOC_Name", "星期一!整理仪容"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10651_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30%^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "106511|106503",
      ItemCost = {
        {ItemId = 1300106, Count = 80}
      },
      StageReward = {
        {ID = 1130106, Count = 1}
      }
    },
    ["10652"] = {
      Name = "10652",
      CharId = "106",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "10652_LOC_Name", "撕去错误的引言"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10652_LOC_Desc", "★ 特技加强\n<SpecialEnhance><Chara_Pink_Regular_20>【意识呼唤】</>强化效果追加提高<Chara_Pink_Regular_20>^C_10^%</>暴击率，同时伤害提高<Chara_Pink_Regular_20>^C_14^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【我们的意志】</>强化效果追加能量消耗 <Chara_Pink_Regular_20>-^C_1^</>。<:/>"),
      EffectID = "106521|106522",
      ItemCost = {
        {ItemId = 1300106, Count = 100}
      },
      StageReward = {}
    },
    ["10653"] = {
      Name = "10653",
      CharId = "106",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "10653_LOC_Name", "流数术与无穷级数"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10653_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>{CharName}释放<Chara_Pink_Regular_20>【我们的意志】</>后，己方队友的技能牌强化扩展至后<Chara_Pink_Regular_20>^C_3^</>张。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "10653.0",
      ItemCost = {
        {ItemId = 1300106, Count = 140}
      },
      StageReward = {}
    },
    ["10654"] = {
      Name = "10654",
      CharId = "106",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "10654_LOC_Name", "入夜后的希望论"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10654_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "106541|106503",
      ItemCost = {
        {ItemId = 1300106, Count = 160}
      },
      StageReward = {}
    },
    ["10655"] = {
      Name = "10655",
      CharId = "106",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "10655_LOC_Name", "哦，船长，我的船长"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10655_LOC_Desc", "★ 被动加强\n<PassiveEnhance>受到{CharName}特技和绝技强化的我方单位，强化期间累计<Chara_Pink_Regular_20>暴击率</>超过<Chara_Pink_Regular_20>^C_50^%</>的部分，双倍转化为<Chara_Pink_Regular_20>暴击伤害</>加成。<:/>"),
      EffectID = "10655.0",
      ItemCost = {
        {ItemId = 1300106, Count = 160}
      },
      StageReward = {}
    },
    ["10740"] = {
      Name = "10740",
      CharId = "107",
      Quality = "4",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "10740_LOC_Name", "A级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10740_LOC_Desc", ""),
      EffectID = "",
      ItemCost = {},
      StageReward = {}
    },
    ["10741"] = {
      Name = "10741",
      CharId = "107",
      Quality = "4",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "10741_LOC_Name", "A级·花阶1效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10741_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>生命值上限</>提高<Chara_Pink_Regular_20>^C_60^</>，<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_13^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300107, Count = 30}
      },
      StageReward = {}
    },
    ["10742"] = {
      Name = "10742",
      CharId = "107",
      Quality = "4",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "10742_LOC_Name", "A级·花阶2效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10742_LOC_Desc", "★ 职业特性解锁\n{CharName}觉醒职业特性<Chara_Pink_Regular_20>【协击】</>。\n\n<Chara_Pink_Regular_20>【协击】</>效果\n提升^C_10^%的能量恢复以协助队友的攻击，提高队伍的整体水平。"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300107, Count = 30}
      },
      StageReward = {}
    },
    ["10743"] = {
      Name = "10743",
      CharId = "107",
      Quality = "4",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "10743_LOC_Name", "A级·花阶3效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10743_LOC_Desc", "★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "107502",
      ItemCost = {
        {ItemId = 1300107, Count = 60}
      },
      StageReward = {}
    },
    ["10744"] = {
      Name = "10744",
      CharId = "107",
      Quality = "4",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "10744_LOC_Name", "A级·花阶4效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10744_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_4^%</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300107, Count = 90}
      },
      StageReward = {}
    },
    ["10745"] = {
      Name = "10745",
      CharId = "107",
      Quality = "4",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "10745_LOC_Name", "A级·花阶5效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10745_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>理智属性伤害</>提高<CHARA_PINK_REGULAR_20>^C_3^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_12^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300107, Count = 120}
      },
      StageReward = {}
    },
    ["10750"] = {
      Name = "10750",
      CharId = "107",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "10750_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10750_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的基础属性与属性成长提升。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "107501|107503",
      ItemCost = {
        {ItemId = 1300107, Count = 120},
        {ItemId = 1190107, Count = 10}
      },
      StageReward = {}
    },
    ["10751"] = {
      Name = "10751",
      CharId = "107",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "10751_LOC_Name", "蝴蝶效应"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10751_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "107511|107503",
      ItemCost = {
        {ItemId = 1300107, Count = 120},
        {ItemId = 1190107, Count = 10}
      },
      StageReward = {
        {ID = 1130107, Count = 1}
      }
    },
    ["10752"] = {
      Name = "10752",
      CharId = "107",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "10752_LOC_Name", "跳出框架吧"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10752_LOC_Desc", "★ 被动加强\n<PassiveEnhance><Chara_Pink_Regular_20>【比翼】</>持有者对带有<Chara_Pink_Regular_20>【蝶印】</>的敌方造成克制伤害时，该敌方身上每层<Chara_Pink_Regular_20>【蝶印】</>使持有者造成的伤害额外提高<Chara_Pink_Regular_20>^C_9.6^%</>，最多计算<Chara_Pink_Regular_20>^C_3^</>层。<:/>"),
      EffectID = "10752.0",
      ItemCost = {
        {ItemId = 1300107, Count = 150},
        {ItemId = 1190107, Count = 12}
      },
      StageReward = {}
    },
    ["10753"] = {
      Name = "10753",
      CharId = "107",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "10753_LOC_Name", "永恒的活火"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10753_LOC_Desc", "★ 绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【动态世界】</>额外施加<Chara_Pink_Regular_20>^C_2^</>层<Chara_Pink_Regular_20>【蝶印】</>；<Chara_Pink_Regular_20>【蝶印】</>溢出时，每溢出<Chara_Pink_Regular_20>^C_1^</>层，对该敌方额外造成一次<Chara_Pink_Regular_20>^C_94.5^%</>攻击力的伤害。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "10753.0",
      ItemCost = {
        {ItemId = 1300107, Count = 210},
        {ItemId = 1190107, Count = 18}
      },
      StageReward = {}
    },
    ["10754"] = {
      Name = "10754",
      CharId = "107",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "10754_LOC_Name", "流变不歇"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10754_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "107541|107503",
      ItemCost = {
        {ItemId = 1300107, Count = 240},
        {ItemId = 1190107, Count = 20}
      },
      StageReward = {}
    },
    ["10755"] = {
      Name = "10755",
      CharId = "107",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "10755_LOC_Name", "人之所以为人"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10755_LOC_Desc", "★ 被动加强\n<PassiveEnhance>{CharName}每施加<Chara_Pink_Regular_20>^C_2^</>层<Chara_Pink_Regular_20>【蝶印】</>，会额外为敌方全体施加<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【残翼】</>。\n<Chara_Pink_Regular_20>【残翼】</>：使该敌方受到的伤害提高<Chara_Pink_Regular_20>^C_8^%</>，最多可叠加<Chara_Pink_Regular_20>^C_2^</>层；每层独立计时，持续<Chara_Pink_Regular_20>^C_30^</>秒。<:/>\n"),
      EffectID = "10755.0",
      ItemCost = {
        {ItemId = 1300107, Count = 240},
        {ItemId = 1190107, Count = 20}
      },
      StageReward = {}
    },
    ["10850"] = {
      Name = "10850",
      CharId = "108",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "10850_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10850_LOC_Desc", "\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "108501|108502|108503",
      ItemCost = {},
      StageReward = {}
    },
    ["10851"] = {
      Name = "10851",
      CharId = "108",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "10851_LOC_Name", "如朝露之坠地"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10851_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "108511|108503",
      ItemCost = {
        {ItemId = 1300108, Count = 80}
      },
      StageReward = {}
    },
    ["10852"] = {
      Name = "10852",
      CharId = "108",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "10852_LOC_Name", "旅人啊，你所寻何处?"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10852_LOC_Desc", "★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>影子</>被击杀后，还会降低敌方单位本体的防御力。<:/>"),
      EffectID = "10852.0",
      ItemCost = {
        {ItemId = 1300108, Count = 100}
      },
      StageReward = {}
    },
    ["10853"] = {
      Name = "10853",
      CharId = "108",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "10853_LOC_Name", "行至久远之光"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10853_LOC_Desc", "特殊能力待开放。\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "10853.0",
      ItemCost = {
        {ItemId = 1300108, Count = 140}
      },
      StageReward = {}
    },
    ["10854"] = {
      Name = "10854",
      CharId = "108",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "10854_LOC_Name", "钟摆啊，你为谁停驻?"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10854_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "108541|108503",
      ItemCost = {
        {ItemId = 1300108, Count = 160}
      },
      StageReward = {}
    },
    ["10855"] = {
      Name = "10855",
      CharId = "108",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "10855_LOC_Name", "神明啊，你因何叹息?"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10855_LOC_Desc", "★ 被动加强\n<PassiveEnhance>{CharName}每制造一个<Chara_Pink_Regular_20>影子</>，都会在短时间内大幅提升回能属性。<:/>"),
      EffectID = "10855.0",
      ItemCost = {
        {ItemId = 1300108, Count = 160}
      },
      StageReward = {}
    },
    ["10950"] = {
      Name = "10950",
      CharId = "109",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "10950_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10950_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "109501|109502|109503",
      ItemCost = {},
      StageReward = {}
    },
    ["10951"] = {
      Name = "10951",
      CharId = "109",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "10951_LOC_Name", "她开始欺骗黑夜"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10951_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "109511|109503",
      ItemCost = {
        {ItemId = 1300109, Count = 80}
      },
      StageReward = {
        {ID = 1130109, Count = 1}
      }
    },
    ["10952"] = {
      Name = "10952",
      CharId = "109",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "10952_LOC_Name", "以太阳为名的星辰"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10952_LOC_Desc", "★绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【十六分冲击】</>的<Chara_Pink_Regular_21>【回手】##&1</>次数提高 <Chara_Pink_Regular_20>^C_1^</> 次。<:/>\n\n★ 被动加强\n<PassiveEnhance><Chara_Pink_Regular_20>【锤击同一处】</>单次最多消耗<Chara_Pink_Regular_20>^C_3^</> 层<Chara_Pink_Regular_20>【重拍】</>，伤害按消耗层数 <Chara_Pink_Regular_20>+^C_1^ </>层结算；没有<Chara_Pink_Regular_20>【重拍】 </>时也按 <Chara_Pink_Regular_20>^C_1^ </>层结算。<:/>"),
      EffectID = "10952.0",
      ItemCost = {
        {ItemId = 1300109, Count = 100}
      },
      StageReward = {}
    },
    ["10953"] = {
      Name = "10953",
      CharId = "109",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "10953_LOC_Name", "直到蜡翼融化"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10953_LOC_Desc", "★绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【十六分冲击】</>释放后，对除主目标以外生命值最低的 <Chara_Pink_Regular_20>^C_1^</> 名敌方造成 <Chara_Pink_Regular_20>^C_120^%</> 攻击力的伤害。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "10953.0",
      ItemCost = {
        {ItemId = 1300109, Count = 140}
      },
      StageReward = {}
    },
    ["10954"] = {
      Name = "10954",
      CharId = "109",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "10954_LOC_Name", "这里的黎明静悄悄"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10954_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "109541|109503",
      ItemCost = {
        {ItemId = 1300109, Count = 160}
      },
      StageReward = {}
    },
    ["10955"] = {
      Name = "10955",
      CharId = "109",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "10955_LOC_Name", "所余唯这滂沱的雨"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "10955_LOC_Desc", "★ 被动加强\n<PassiveEnhance>{CharName}的特技或绝技命中同一名敌方时，获得 <Chara_Pink_Regular_20>^C_1^</> 层<Chara_Pink_Regular_20>【连打】</>，命中其他敌方时移除所有<Chara_Pink_Regular_20>【连打】</>。\n<Chara_Pink_Regular_20>【连打】</>：每层使{CharName}的攻击力提高<Chara_Pink_Regular_20>^C_12^%</>，同时追击伤害提高<Chara_Pink_Regular_20>^C_12^%</>，每层独立计时，最多可叠加<Chara_Pink_Regular_20>^C_6^</>层。<:/>"),
      EffectID = "10955.0",
      ItemCost = {
        {ItemId = 1300109, Count = 160}
      },
      StageReward = {}
    },
    ["11040"] = {
      Name = "11040",
      CharId = "110",
      Quality = "4",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "11040_LOC_Name", "A级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11040_LOC_Desc", ""),
      EffectID = "",
      ItemCost = {},
      StageReward = {}
    },
    ["11041"] = {
      Name = "11041",
      CharId = "110",
      Quality = "4",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "11041_LOC_Name", "A级·花阶1效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11041_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>生命值上限</>提高<Chara_Pink_Regular_20>^C_40^</>，<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_20^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300110, Count = 30}
      },
      StageReward = {}
    },
    ["11042"] = {
      Name = "11042",
      CharId = "110",
      Quality = "4",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "11042_LOC_Name", "A级·花阶2效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11042_LOC_Desc", "★ 职业特性解锁\n{CharName}觉醒职业特性<Chara_Pink_Regular_20>【主攻】</>。\n\n<Chara_Pink_Regular_20>【主攻】</>效果\n队伍中的主要输出角色，能提升自身造成的^C_30^%的最终伤害。"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300110, Count = 30}
      },
      StageReward = {}
    },
    ["11043"] = {
      Name = "11043",
      CharId = "110",
      Quality = "4",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "11043_LOC_Name", "A级·花阶3效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11043_LOC_Desc", "★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "110502",
      ItemCost = {
        {ItemId = 1300110, Count = 60}
      },
      StageReward = {}
    },
    ["11044"] = {
      Name = "11044",
      CharId = "110",
      Quality = "4",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "11044_LOC_Name", "A级·花阶4效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11044_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_4^%</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300110, Count = 90}
      },
      StageReward = {}
    },
    ["11045"] = {
      Name = "11045",
      CharId = "110",
      Quality = "4",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "11045_LOC_Name", "A级·花阶5效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11045_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>信念属性伤害</>提高<CHARA_PINK_REGULAR_20>^C_3^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_10^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300110, Count = 120}
      },
      StageReward = {}
    },
    ["11050"] = {
      Name = "11050",
      CharId = "110",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "11050_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11050_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的基础属性与属性成长提升。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "110501|110503",
      ItemCost = {
        {ItemId = 1300110, Count = 120},
        {ItemId = 1190110, Count = 10}
      },
      StageReward = {}
    },
    ["11051"] = {
      Name = "11051",
      CharId = "110",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "11051_LOC_Name", "跳上比邻星"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11051_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "110511|110503",
      ItemCost = {
        {ItemId = 1300110, Count = 120},
        {ItemId = 1190110, Count = 10}
      },
      StageReward = {}
    },
    ["11052"] = {
      Name = "11052",
      CharId = "110",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "11052_LOC_Name", "向光年外呼唤"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11052_LOC_Desc", "★ 绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【宇宙大爆走】</>的能量消耗 <Chara_Pink_Regular_20>-^C_1^</>。当<Chara_Pink_Regular_20>【孩子气】</>层数为 <Chara_Pink_Regular_20>^C_0^</> 时，立即获得 <Chara_Pink_Regular_20>^C_1^</> 层<Chara_Pink_Regular_20>【孩子气】</>；释放<Chara_Pink_Regular_20>【宇宙大爆走】</>时，若<Chara_Pink_Regular_20>【孩子气】</>达到最大层数，则本次绝技造成的伤害提高 <Chara_Pink_Regular_20>^C_35.1^%</>。<:/>"),
      EffectID = "11052.0",
      ItemCost = {
        {ItemId = 1300110, Count = 150},
        {ItemId = 1190110, Count = 12}
      },
      StageReward = {}
    },
    ["11053"] = {
      Name = "11053",
      CharId = "110",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "11053_LOC_Name", "那日，银河熄灭"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11053_LOC_Desc", "★ 特技加强\n<SpecialEnhance><Chara_Pink_Regular_20>【冲！击！钻！】</>获得 <Chara_Pink_Regular_20>^C_1^</>点<Chara_Pink_Regular_21>【穿透】##&21</>。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "11053.0",
      ItemCost = {
        {ItemId = 1300110, Count = 210},
        {ItemId = 1190110, Count = 18}
      },
      StageReward = {}
    },
    ["11054"] = {
      Name = "11054",
      CharId = "110",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "11054_LOC_Name", "澄澈透明的孤独航线"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11054_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "110541|110503",
      ItemCost = {
        {ItemId = 1300110, Count = 240},
        {ItemId = 1190110, Count = 20}
      },
      StageReward = {}
    },
    ["11055"] = {
      Name = "11055",
      CharId = "110",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "11055_LOC_Name", "回声如今抵达"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11055_LOC_Desc", "★ 被动加强\n<PassiveEnhance>每层<Chara_Pink_Regular_20>【孩子气】</>使{CharName}的克制伤害提高 <Chara_Pink_Regular_20>^C_6^%</>。<Chara_Pink_Regular_20>【{CharName}也是会生气的！】</>获得<Chara_Pink_Regular_21>【聚核】##&16</>效果，命中目标数少于 <Chara_Pink_Regular_20>^C_4^</> 时开始强化，最多强化 <Chara_Pink_Regular_20>^C_3^</> 次，每次使<Chara_Pink_Regular_21>【最终伤害】##&20</>提高 <Chara_Pink_Regular_20>^C_25^%</>。<:/>"),
      EffectID = "110551|110552",
      ItemCost = {
        {ItemId = 1300110, Count = 240},
        {ItemId = 1190110, Count = 20}
      },
      StageReward = {}
    },
    ["11250"] = {
      Name = "11250",
      CharId = "112",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "11250_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11250_LOC_Desc", "\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "112501|112502|112503",
      ItemCost = {},
      StageReward = {}
    },
    ["11251"] = {
      Name = "11251",
      CharId = "112",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "11251_LOC_Name", "贴纸满钻化妆镜"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11251_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "112511|112503",
      ItemCost = {
        {ItemId = 1300112, Count = 80}
      },
      StageReward = {
        {ID = 1130112, Count = 1}
      }
    },
    ["11252"] = {
      Name = "11252",
      CharId = "112",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "11252_LOC_Name", "要更喜欢你了"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11252_LOC_Desc", "★ 被动加强\n<PassiveEnhance>当敌方身上的减益效果总层数达到<Chara_Pink_Regular_20>^C_6^</>层时，{CharName}对其施加<Chara_Pink_Regular_20>【忘记我】</>。\n<Chara_Pink_Regular_20>【忘记我】</>：受到的伤害提高<Chara_Pink_Regular_20>^C_20^%</>；敌方身上的减益效果总层数低于<Chara_Pink_Regular_20>^C_6^</>层时，自动移除。<:/>"),
      EffectID = "11252.0",
      ItemCost = {
        {ItemId = 1300112, Count = 100}
      },
      StageReward = {}
    },
    ["11253"] = {
      Name = "11253",
      CharId = "112",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "11253_LOC_Name", "爱和痛的同源渴求"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11253_LOC_Desc", "★ 被动加强\n<PassiveEnhance>{CharName}所施加的减益效果，每隔<Chara_Pink_Regular_20>^C_10^</>秒对所在敌方造成持续伤害，每层造成<Chara_Pink_Regular_20>^C_5.1^%</>攻击力的伤害。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "11253.0",
      ItemCost = {
        {ItemId = 1300112, Count = 140}
      },
      StageReward = {}
    },
    ["11254"] = {
      Name = "11254",
      CharId = "112",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "11254_LOC_Name", "8天25小时~全面占有"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11254_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "112541|112503",
      ItemCost = {
        {ItemId = 1300112, Count = 160}
      },
      StageReward = {}
    },
    ["11255"] = {
      Name = "11255",
      CharId = "112",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "11255_LOC_Name", "电子甜心绝对恋爱指令"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11255_LOC_Desc", "★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>【爱意过载崩坏警报】</>触发合体技时，己方全队克制伤害提高<Chara_Pink_Regular_20>^C_60^%</>，持续<Chara_Pink_Regular_20>^C_15^</>秒；若丢弃的手牌属于队友，则使其能量消耗 <Chara_Pink_Regular_20>-^C_1^</>，释放后恢复。<:/>"),
      EffectID = "11255.0",
      ItemCost = {
        {ItemId = 1300112, Count = 160}
      },
      StageReward = {}
    },
    ["11540"] = {
      Name = "11540",
      CharId = "115",
      Quality = "4",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "11540_LOC_Name", "A级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11540_LOC_Desc", ""),
      EffectID = "",
      ItemCost = {},
      StageReward = {}
    },
    ["11541"] = {
      Name = "11541",
      CharId = "115",
      Quality = "4",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "11541_LOC_Name", "A级·花阶1效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11541_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>生命值上限</>提高<Chara_Pink_Regular_20>^C_60^</>，<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_15^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300115, Count = 30}
      },
      StageReward = {}
    },
    ["11542"] = {
      Name = "11542",
      CharId = "115",
      Quality = "4",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "11542_LOC_Name", "A级·花阶2效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11542_LOC_Desc", "★ 职业特性解锁\n{CharName}觉醒职业特性<Chara_Pink_Regular_20>【协击】</>。\n\n<Chara_Pink_Regular_20>【协击】</>效果\n提升^C_10^%的能量恢复以协助队友的攻击，提高队伍的整体水平。"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300115, Count = 30}
      },
      StageReward = {}
    },
    ["11543"] = {
      Name = "11543",
      CharId = "115",
      Quality = "4",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "11543_LOC_Name", "A级·花阶3效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11543_LOC_Desc", "★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "115502",
      ItemCost = {
        {ItemId = 1300115, Count = 60}
      },
      StageReward = {}
    },
    ["11544"] = {
      Name = "11544",
      CharId = "115",
      Quality = "4",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "11544_LOC_Name", "A级·花阶4效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11544_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_4^%</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300115, Count = 90}
      },
      StageReward = {}
    },
    ["11545"] = {
      Name = "11545",
      CharId = "115",
      Quality = "4",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "11545_LOC_Name", "A级·花阶5效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11545_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>宁静属性伤害</>提高<CHARA_PINK_REGULAR_20>^C_3^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_12^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300115, Count = 120}
      },
      StageReward = {}
    },
    ["11550"] = {
      Name = "11550",
      CharId = "115",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "11550_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11550_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的基础属性与属性成长提升。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "115501|115503",
      ItemCost = {
        {ItemId = 1300115, Count = 120},
        {ItemId = 1190115, Count = 10}
      },
      StageReward = {}
    },
    ["11551"] = {
      Name = "11551",
      CharId = "115",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "11551_LOC_Name", "速食冷饭团"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11551_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "115511|115503",
      ItemCost = {
        {ItemId = 1300115, Count = 120},
        {ItemId = 1190115, Count = 10}
      },
      StageReward = {
        {ID = 1130115, Count = 1}
      }
    },
    ["11552"] = {
      Name = "11552",
      CharId = "115",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "11552_LOC_Name", "请交给我吧"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11552_LOC_Desc", "★ 特技加强\n<SpecialEnhance><Chara_Pink_Regular_20>【努力】</>达到层数上限后继续叠加时，新获取的<Chara_Pink_Regular_20>【努力】</>将转换为<Chara_Pink_Regular_20>【专注】</>。\n<Chara_Pink_Regular_20>【专注】</>：每层使伤害提高<Chara_Pink_Regular_20>^C_11^%</>，最多可叠加<Chara_Pink_Regular_20>^C_3^</>层，每层独立计时。<:/>"),
      EffectID = "11552.0",
      ItemCost = {
        {ItemId = 1300115, Count = 150},
        {ItemId = 1190115, Count = 12}
      },
      StageReward = {}
    },
    ["11553"] = {
      Name = "11553",
      CharId = "115",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "11553_LOC_Name", "人生:404"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11553_LOC_Desc", "★ 特技加强\n<SpecialEnhance>进入战斗时，己方全队获得<Chara_Pink_Regular_20>^C_3^</>层<Chara_Pink_Regular_20>【努力】</>；<Chara_Pink_Regular_20>【努力】</>层数不高于<Chara_Pink_Regular_20>^C_8^</>层时，层数不会随时间降低。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "11553.0",
      ItemCost = {
        {ItemId = 1300115, Count = 210},
        {ItemId = 1190115, Count = 18}
      },
      StageReward = {}
    },
    ["11554"] = {
      Name = "11554",
      CharId = "115",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "11554_LOC_Name", "抗拒恐惧的连祷文"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11554_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "115541|115503",
      ItemCost = {
        {ItemId = 1300115, Count = 240},
        {ItemId = 1190115, Count = 20}
      },
      StageReward = {}
    },
    ["11555"] = {
      Name = "11555",
      CharId = "115",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "11555_LOC_Name", "一如雨中之泪"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11555_LOC_Desc", "★ 特技加强\n<SpecialEnhance>{CharName}身上的<Chara_Pink_Regular_20>【努力】</>达到层数上限后，敌方处于<Chara_Pink_Regular_20>【努力】</>或<Chara_Pink_Regular_20>【专注】</>时将被标记<Chara_Pink_Regular_20>【链刃】</>，己方全队攻击力最高的队友释放绝技或特技命中被标记<Chara_Pink_Regular_20>【链刃】</>的敌方时，将引爆并消耗场上所有敌方身上的<Chara_Pink_Regular_20>【链刃】</>，每层造成该队友当前攻击力<Chara_Pink_Regular_20>^C_100^%</>的伤害。\n<Chara_Pink_Regular_20>【链刃】</>：防御力降低<Chara_Pink_Regular_20>^C_10^%</>，最多可叠加<Chara_Pink_Regular_20>^C_2^</>层。<:/>"),
      EffectID = "11555.0",
      ItemCost = {
        {ItemId = 1300115, Count = 240},
        {ItemId = 1190115, Count = 20}
      },
      StageReward = {}
    },
    ["11650"] = {
      Name = "11650",
      CharId = "116",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "11650_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11650_LOC_Desc", "\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "116501|116502|116503",
      ItemCost = {},
      StageReward = {}
    },
    ["11651"] = {
      Name = "11651",
      CharId = "116",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "11651_LOC_Name", "“谁是凶手”"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11651_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "116511|116503",
      ItemCost = {
        {ItemId = 1300116, Count = 80}
      },
      StageReward = {}
    },
    ["11652"] = {
      Name = "11652",
      CharId = "116",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "11652_LOC_Name", "到未来的车票"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11652_LOC_Desc", "★ 被动加强\n<PassiveEnhance>消耗<Chara_Pink_Regular_20>【名侦探的直觉】</>释放小技能时，强化所有减益效果，并额外附加<Chara_Pink_Regular_20>【时间回溯】</>，持续<Chara_Pink_Regular_20>^C_20^</>秒。\n<Chara_Pink_Regular_20>【防御力下降-强化】</>：防御力下降<Chara_Pink_Regular_20>^C_20^%</>，最多可叠加<Chara_Pink_Regular_20>^C_5^</>层。\n<Chara_Pink_Regular_20>【易伤-强化】</>：受到伤害提升<Chara_Pink_Regular_20>^C_20^%</>，最多可叠加<Chara_Pink_Regular_20>^C_5^</>层。\n<Chara_Pink_Regular_20>【攻击力-强化】</>：攻击力下降<Chara_Pink_Regular_20>^C_20^%</>，最多可叠加<Chara_Pink_Regular_20>^C_5^</>层。\n<Chara_Pink_Regular_20>【时间回溯】</>：每x秒使其他减益效果持续时间提升<Chara_Pink_Regular_20>^C_20^%</>。<:/>"),
      EffectID = "11652.0",
      ItemCost = {
        {ItemId = 1300116, Count = 100}
      },
      StageReward = {}
    },
    ["11653"] = {
      Name = "11653",
      CharId = "116",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "11653_LOC_Name", "给我一把安乐椅"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11653_LOC_Desc", "特殊能力待开放。\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "11653.0",
      ItemCost = {
        {ItemId = 1300116, Count = 140}
      },
      StageReward = {}
    },
    ["11654"] = {
      Name = "11654",
      CharId = "116",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "11654_LOC_Name", "防止击穿的糖纸"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11654_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "116541|116503",
      ItemCost = {
        {ItemId = 1300116, Count = 160}
      },
      StageReward = {}
    },
    ["11655"] = {
      Name = "11655",
      CharId = "116",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "11655_LOC_Name", "向邪恶追索"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11655_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>{CharName}在释放<Chara_Pink_Regular_20>【在此揭穿一切诡计】</>时会消耗<Chara_Pink_Regular_20>^C_2^</>层<Chara_Pink_Regular_20>【名侦探的直觉】</>来获得额外伤害，并在技能结束后再次获得<Chara_Pink_Regular_20>^C_6^</>层<Chara_Pink_Regular_20>【名侦探的直觉】</>。\n\n\t\n强化<Chara_Pink_Regular_20>【世上没有巧合】</>所需的<Chara_Pink_Regular_20>【名侦探的直觉】</>层数<Chara_Pink_Regular_20>-^C_1^</>。<Chara_Pink_Regular_20>【名侦探的直觉】</>叠加上限无限。\n每次消耗<Chara_Pink_Regular_20>【名侦探的直觉】</>时，使我方全体单位获得<Chara_Pink_Regular_20>【鼓舞】</>效果。\n<Chara_Pink_Regular_20>【鼓舞】</>：对拥有减益效果的目标造成伤害提升，每层减益效果增加x%，持续x秒，最大提升至x%。<:/>"),
      EffectID = "11655.0",
      ItemCost = {
        {ItemId = 1300116, Count = 160}
      },
      StageReward = {}
    },
    ["11750"] = {
      Name = "11750",
      CharId = "117",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "11750_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11750_LOC_Desc", "\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "117501|117502|117503",
      ItemCost = {},
      StageReward = {}
    },
    ["11751"] = {
      Name = "11751",
      CharId = "117",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "11751_LOC_Name", "刹那的休止"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11751_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "117511|117503",
      ItemCost = {
        {ItemId = 1300117, Count = 80}
      },
      StageReward = {
        {ID = 1130117, Count = 1}
      }
    },
    ["11752"] = {
      Name = "11752",
      CharId = "117",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "11752_LOC_Name", "游荡的恩古斯之歌"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11752_LOC_Desc", "★ 被动加强\n<PassiveEnhance>总攻期间，<Chara_Pink_Regular_20>【黄金时代的回响】</>的追加攻击必定触发<Chara_Pink_Regular_20>【或为歌词】</>。<:/>"),
      EffectID = "11752.0",
      ItemCost = {
        {ItemId = 1300117, Count = 100}
      },
      StageReward = {}
    },
    ["11753"] = {
      Name = "11753",
      CharId = "117",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "11753_LOC_Name", "万物静默如谜"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11753_LOC_Desc", "特殊能力待开放。\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "11753.0",
      ItemCost = {
        {ItemId = 1300117, Count = 140}
      },
      StageReward = {}
    },
    ["11754"] = {
      Name = "11754",
      CharId = "117",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "11754_LOC_Name", "D.C.al Coda"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11754_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "117541|117503",
      ItemCost = {
        {ItemId = 1300117, Count = 160}
      },
      StageReward = {}
    },
    ["11755"] = {
      Name = "11755",
      CharId = "117",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "11755_LOC_Name", "四分之一世纪的长梦"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11755_LOC_Desc", "★ 被动加强\n<PassiveEnhance>总攻结束时，将会返还<Chara_Pink_Regular_20>^C_40^</>点总攻值。<:/>"),
      EffectID = "11755.0",
      ItemCost = {
        {ItemId = 1300117, Count = 160}
      },
      StageReward = {}
    },
    ["11840"] = {
      Name = "11840",
      CharId = "118",
      Quality = "4",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "11840_LOC_Name", "A级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11840_LOC_Desc", ""),
      EffectID = "",
      ItemCost = {},
      StageReward = {}
    },
    ["11841"] = {
      Name = "11841",
      CharId = "118",
      Quality = "4",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "11841_LOC_Name", "A级·花阶1效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11841_LOC_Desc", ""),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300118, Count = 30}
      },
      StageReward = {}
    },
    ["11842"] = {
      Name = "11842",
      CharId = "118",
      Quality = "4",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "11842_LOC_Name", "A级·花阶2效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11842_LOC_Desc", "越狱犯的一段星链描述的一段星链描述的一段星链描述的一段星链描述的一段星链描述2"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300118, Count = 30}
      },
      StageReward = {}
    },
    ["11843"] = {
      Name = "11843",
      CharId = "118",
      Quality = "4",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "11843_LOC_Name", "A级·花阶3效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11843_LOC_Desc", "越狱犯的一段星链描述的一段星链描述的一段星链描述的一段星链描述的一段星链描述3"),
      EffectID = "118502",
      ItemCost = {
        {ItemId = 1300118, Count = 60}
      },
      StageReward = {}
    },
    ["11844"] = {
      Name = "11844",
      CharId = "118",
      Quality = "4",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "11844_LOC_Name", "A级·花阶4效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11844_LOC_Desc", "越狱犯的一段星链描述的一段星链描述的一段星链描述的一段星链描述的一段星链描述的一段星链描述4"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300118, Count = 90}
      },
      StageReward = {}
    },
    ["11845"] = {
      Name = "11845",
      CharId = "118",
      Quality = "4",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "11845_LOC_Name", "A级·花阶5效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11845_LOC_Desc", "越狱犯的一段星链描述的一段星链描述的一段星链描述的一段星链描述的一段星链描述的一段星链描述5"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300118, Count = 120}
      },
      StageReward = {}
    },
    ["11950"] = {
      Name = "11950",
      CharId = "119",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "11950_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11950_LOC_Desc", "\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "119501|119502|119503",
      ItemCost = {},
      StageReward = {}
    },
    ["11951"] = {
      Name = "11951",
      CharId = "119",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "11951_LOC_Name", "良夜沉降"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11951_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "119511|119503",
      ItemCost = {
        {ItemId = 1300119, Count = 80}
      },
      StageReward = {
        {ID = 1130119, Count = 1}
      }
    },
    ["11952"] = {
      Name = "11952",
      CharId = "119",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "11952_LOC_Name", "鸩吻"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11952_LOC_Desc", "★ 被动加强\n<PassiveEnhance>{CharName}进入战斗后，所有队友立刻获得自身<Chara_Pink_Regular_20>^C_50^%</>生命上限的护盾，持续<Chara_Pink_Regular_20>^C_30^</>秒；释放特技或绝技造成伤害时，恢复鸩吻<Chara_Pink_Regular_20>^C_20^%</>的护盾值，鸩吻提供的护盾最大不超过自身<Chara_Pink_Regular_20>^C_100^%</>生命值。<:/>"),
      EffectID = "11952.0",
      ItemCost = {
        {ItemId = 1300119, Count = 100}
      },
      StageReward = {}
    },
    ["11953"] = {
      Name = "11953",
      CharId = "119",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "11953_LOC_Name", "帷幕之下"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11953_LOC_Desc", "特殊能力待开放。\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>护盾效率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "11953.0",
      ItemCost = {
        {ItemId = 1300119, Count = 140}
      },
      StageReward = {}
    },
    ["11954"] = {
      Name = "11954",
      CharId = "119",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "11954_LOC_Name", "复制意识的碎片"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11954_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "119541|119503",
      ItemCost = {
        {ItemId = 1300119, Count = 160}
      },
      StageReward = {}
    },
    ["11955"] = {
      Name = "11955",
      CharId = "119",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "11955_LOC_Name", "沉溺于爱与欲编织之渊"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11955_LOC_Desc", "★ 被动加强\n<PassiveEnhance>{CharName}为己方全体队友提供基于已损生命值的伤害加成，若处于<Chara_Pink_Regular_20>【梦境】</>效果下，则伤害加成额外提升<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "11955.0",
      ItemCost = {
        {ItemId = 1300119, Count = 160}
      },
      StageReward = {}
    },
    ["12040"] = {
      Name = "12040",
      CharId = "120",
      Quality = "4",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "12040_LOC_Name", "A级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12040_LOC_Desc", ""),
      EffectID = "",
      ItemCost = {},
      StageReward = {}
    },
    ["12041"] = {
      Name = "12041",
      CharId = "120",
      Quality = "4",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "12041_LOC_Name", "A级·花阶1效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12041_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>生命值上限</>提高<Chara_Pink_Regular_20>^C_80^</>，<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_10^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300120, Count = 30}
      },
      StageReward = {}
    },
    ["12042"] = {
      Name = "12042",
      CharId = "120",
      Quality = "4",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "12042_LOC_Name", "A级·花阶2效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12042_LOC_Desc", "★ 职业特性解锁\n{CharName}觉醒职业特性<Chara_Pink_Regular_20>【援护】</>。\n\n<Chara_Pink_Regular_20>【援护】</>效果\n为己方队友提供保护，提升^C_10^%全队防御力来保障输出环境。"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300120, Count = 30}
      },
      StageReward = {}
    },
    ["12043"] = {
      Name = "12043",
      CharId = "120",
      Quality = "4",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "12043_LOC_Name", "A级·花阶3效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12043_LOC_Desc", "★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "120502",
      ItemCost = {
        {ItemId = 1300120, Count = 60}
      },
      StageReward = {}
    },
    ["12044"] = {
      Name = "12044",
      CharId = "120",
      Quality = "4",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "12044_LOC_Name", "A级·花阶4效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12044_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>护盾效率</>提高<Chara_Pink_Regular_20>^C_4^%</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300120, Count = 90}
      },
      StageReward = {}
    },
    ["12045"] = {
      Name = "12045",
      CharId = "120",
      Quality = "4",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "12045_LOC_Name", "A级·花阶5效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12045_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>宁静属性伤害</>提高<CHARA_PINK_REGULAR_20>^C_3^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_15^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300120, Count = 120}
      },
      StageReward = {}
    },
    ["12050"] = {
      Name = "12050",
      CharId = "120",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "12050_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12050_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的基础属性与属性成长提升。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "120501|120503",
      ItemCost = {
        {ItemId = 1300120, Count = 120},
        {ItemId = 1190120, Count = 10}
      },
      StageReward = {}
    },
    ["12051"] = {
      Name = "12051",
      CharId = "120",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "12051_LOC_Name", "甜食料理模组"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12051_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "120511|120503",
      ItemCost = {
        {ItemId = 1300120, Count = 120},
        {ItemId = 1190120, Count = 10}
      },
      StageReward = {
        {ID = 1130120, Count = 1}
      }
    },
    ["12052"] = {
      Name = "12052",
      CharId = "120",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "12052_LOC_Name", "尽职尽责"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12052_LOC_Desc", "★ 被动加强\n<PassiveEnhance>{CharName}的护盾值提高<Chara_Pink_Regular_20>^C_15^%</>；每隔<Chara_Pink_Regular_20>^C_30^</>秒，{CharName}会为己方低于<Chara_Pink_Regular_20>^C_50^%</>生命上限的队友提供一个护盾。<:/>"),
      EffectID = "12052.0",
      ItemCost = {
        {ItemId = 1300120, Count = 150},
        {ItemId = 1190120, Count = 12}
      },
      StageReward = {}
    },
    ["12053"] = {
      Name = "12053",
      CharId = "120",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "12053_LOC_Name", "新版本!"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12053_LOC_Desc", "★ 被动加强\n<PassiveEnhance>{CharName}每次释放<Chara_Pink_Regular_20>【间瞄射击】</>或<Chara_Pink_Regular_20>【绝对命令】</>时，自身获得等同于自身<Chara_Pink_Regular_20>^C_4.8^%</>生命上限的护盾，持续<Chara_Pink_Regular_20>^C_30^</>秒；并对命中的敌方单位施加<Chara_Pink_Regular_20>^C_5^</>秒的<Chara_Pink_Regular_20>【嘲讽】</>。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>护盾效率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "12053.0",
      ItemCost = {
        {ItemId = 1300120, Count = 210},
        {ItemId = 1190120, Count = 18}
      },
      StageReward = {}
    },
    ["12054"] = {
      Name = "12054",
      CharId = "120",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "12054_LOC_Name", "情感绝缘体"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12054_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "120541|120503",
      ItemCost = {
        {ItemId = 1300120, Count = 240},
        {ItemId = 1190120, Count = 20}
      },
      StageReward = {}
    },
    ["12055"] = {
      Name = "12055",
      CharId = "120",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "12055_LOC_Name", "现在开始清扫"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12055_LOC_Desc", "★ 被动加强\n<PassiveEnhance>当敌方攻击{CharName}提供的护盾时，敌方陷入<Chara_Pink_Regular_20>【虚弱】</>状态，持续<Chara_Pink_Regular_20> ^C_20^</>秒，虚弱状态下敌方的攻击力降低<Chara_Pink_Regular_20>^C_6%^</>，防御力降低<Chara_Pink_Regular_20>^C_15%^</>。<:/>"),
      EffectID = "12055.0",
      ItemCost = {
        {ItemId = 1300120, Count = 240},
        {ItemId = 1190120, Count = 20}
      },
      StageReward = {}
    },
    ["11150"] = {
      Name = "11150",
      CharId = "111",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "11150_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11150_LOC_Desc", "\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "111501|111502|111503",
      ItemCost = {},
      StageReward = {}
    },
    ["11151"] = {
      Name = "11151",
      CharId = "111",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "11151_LOC_Name", "聚光灯下"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11151_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "111511|111503",
      ItemCost = {
        {ItemId = 1300111, Count = 80}
      },
      StageReward = {
        {ID = 1130111, Count = 1}
      }
    },
    ["11152"] = {
      Name = "11152",
      CharId = "111",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "11152_LOC_Name", "以同一张面容"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11152_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>{CharName}释放<Chara_Pink_Regular_20>【着迷】</>后，会使全部我方单位暴击伤害提升<Chara_Pink_Regular_20>^C_20%^</>。敌方每拥有<Chara_Pink_Regular_20>^C_1^</>层减益效果加成额外提升<Chara_Pink_Regular_20>^C_0.5%^</>，持续<Chara_Pink_Regular_20>^C_30^</>秒。<:/>"),
      EffectID = "11152.0",
      ItemCost = {
        {ItemId = 1300111, Count = 100}
      },
      StageReward = {}
    },
    ["11153"] = {
      Name = "11153",
      CharId = "111",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "11153_LOC_Name", "欢歌的俄狄浦斯"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11153_LOC_Desc", "★ 被动加强\n<PassiveEnhance>敌方单位身上的<Chara_Pink_Regular_20>【撕裂】</>达到<Chara_Pink_Regular_20>^C_2^</>层时，对其造成一次伤害。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "11153.0",
      ItemCost = {
        {ItemId = 1300111, Count = 140}
      },
      StageReward = {}
    },
    ["11154"] = {
      Name = "11154",
      CharId = "111",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "11154_LOC_Name", "帘幕染血之后"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11154_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "111541|111503",
      ItemCost = {
        {ItemId = 1300111, Count = 160}
      },
      StageReward = {}
    },
    ["11155"] = {
      Name = "11155",
      CharId = "111",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "11155_LOC_Name", "白猫，黑猫，猩红的皮毛"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "11155_LOC_Desc", "★ 被动加强\n<PassiveEnhance>被<Chara_Pink_Regular_20>传染</>的目标受到伤害提升<Chara_Pink_Regular_20>^C_12%^</>，持续<Chara_Pink_Regular_20>^C_30^</>秒。\n当有敌方单位被<Chara_Pink_Regular_20>传染</>导致破韧时，该单位拥有的所有<Chara_Pink_Regular_20>【撕裂】</>会随机<Chara_Pink_Regular_20>传染</>至另一名敌方单位。<:/>"),
      EffectID = "11155.0",
      ItemCost = {
        {ItemId = 1300111, Count = 160}
      },
      StageReward = {}
    },
    ["12150"] = {
      Name = "12150",
      CharId = "121",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "12150_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12150_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "121501|121502|121503",
      ItemCost = {},
      StageReward = {}
    },
    ["12151"] = {
      Name = "12151",
      CharId = "121",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "12151_LOC_Name", "冬日降临"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12151_LOC_Desc", "◎ 属性加成\n<AttrBonus>吉塞尔的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "121511|121503",
      ItemCost = {
        {ItemId = 1300121, Count = 80}
      },
      StageReward = {}
    },
    ["12152"] = {
      Name = "12152",
      CharId = "121",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "12152_LOC_Name", "风雪侵吞白昼"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12152_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>有精英及以上敌方进入破韧状态时，立即将<Chara_Pink_Regular_20>^C_1^</>张<Chara_Pink_Regular_21>【爆裂弹+】##&22</>置入牌库顶，并使其能量消耗 <Chara_Pink_Regular_20>-^C_1^</>。该效果触发后冷却<Chara_Pink_Regular_20>^C_45^</>秒。<:/>"),
      EffectID = "12152.0",
      ItemCost = {
        {ItemId = 1300121, Count = 100}
      },
      StageReward = {}
    },
    ["12153"] = {
      Name = "12153",
      CharId = "121",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "12153_LOC_Name", "身后空无一物"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12153_LOC_Desc", "★ 特技加强\n<SpecialEnhance><Chara_Pink_Regular_20>【穿通血肉的谢幕】</>仅命中<Chara_Pink_Regular_20>^C_1^</>名敌方时，本次伤害提高<Chara_Pink_Regular_20>^C_60^%</>，若该敌方为克制目标，额外削减<Chara_Pink_Regular_20>^C_1^</>点韧性。<:/>\n\n◎ 属性加成\n<AttrBonus>吉塞尔的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "12153.0",
      ItemCost = {
        {ItemId = 1300121, Count = 140}
      },
      StageReward = {}
    },
    ["12154"] = {
      Name = "12154",
      CharId = "121",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "12154_LOC_Name", "业已解体的旧幻象"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12154_LOC_Desc", "◎ 属性加成\n<AttrBonus>吉塞尔的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "121541|121503",
      ItemCost = {
        {ItemId = 1300121, Count = 160}
      },
      StageReward = {}
    },
    ["12155"] = {
      Name = "12155",
      CharId = "121",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "12155_LOC_Name", "她驾着太阳车的赝品"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12155_LOC_Desc", "★ 被动加强\n<PassiveEnhance>每释放一次<Chara_Pink_Regular_20>【爆裂弹】</>或<Chara_Pink_Regular_21>【爆裂弹+】##&22</>时，{CharName}获得<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【校准】</>；<Chara_Pink_Regular_20>【校准】</>：追击伤害提高<Chara_Pink_Regular_20>^C_18^%</>，最多可叠加<Chara_Pink_Regular_20>^C_4^</>层，持续至战斗结束。<:/>"),
      EffectID = "12155.0",
      ItemCost = {
        {ItemId = 1300121, Count = 160}
      },
      StageReward = {}
    },
    ["12250"] = {
      Name = "12250",
      CharId = "122",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "12250_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12250_LOC_Desc", "\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "122501|122502|122503",
      ItemCost = {},
      StageReward = {}
    },
    ["12251"] = {
      Name = "12251",
      CharId = "122",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "12251_LOC_Name", "还是外面好"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12251_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "122511|122503",
      ItemCost = {
        {ItemId = 1300122, Count = 80}
      },
      StageReward = {}
    },
    ["12252"] = {
      Name = "12252",
      CharId = "122",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "12252_LOC_Name", "爱看热闹？"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12252_LOC_Desc", "★ 被动加强\n<PassiveEnhance>特技/绝技/被动释放时，x%概率为目标添加<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【星蚀】</>。<:/>"),
      EffectID = "11152.0",
      ItemCost = {
        {ItemId = 1300122, Count = 100}
      },
      StageReward = {}
    },
    ["12253"] = {
      Name = "12253",
      CharId = "122",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "12253_LOC_Name", "从来不用热身"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12253_LOC_Desc", "特殊能力待开放。\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "12253.0",
      ItemCost = {
        {ItemId = 1300122, Count = 140}
      },
      StageReward = {}
    },
    ["12254"] = {
      Name = "12254",
      CharId = "122",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "12254_LOC_Name", "哪来的大道理"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12254_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "122541|122503",
      ItemCost = {
        {ItemId = 1300122, Count = 160}
      },
      StageReward = {}
    },
    ["12255"] = {
      Name = "12255",
      CharId = "122",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "12255_LOC_Name", "罪名总是难以洗脱"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12255_LOC_Desc", "★ 特技加强\n<SpecialEnhance>被施加<Chara_Pink_Regular_20>【星蚀】</>的目标在状态结束后生成<Chara_Pink_Regular_20>【星之烙印】</>，直到被击败。\n\n<Chara_Pink_Regular_20>【星之烙印】</>：永久记录该目标曾被累计施加的<Chara_Pink_Regular_20>【星蚀】</>层数。每层受到{CharName}特技/绝技/被动追击的伤害提升x%，最大提升至x%。<:/>"),
      EffectID = "11155.0",
      ItemCost = {
        {ItemId = 1300122, Count = 160}
      },
      StageReward = {}
    },
    ["12350"] = {
      Name = "12350",
      CharId = "123",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "12350_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12350_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "123501|123502|123503",
      ItemCost = {},
      StageReward = {}
    },
    ["12351"] = {
      Name = "12351",
      CharId = "123",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "12351_LOC_Name", "单衣试酒"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12351_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "123511|123503",
      ItemCost = {
        {ItemId = 1300123, Count = 80}
      },
      StageReward = {
        {ID = 1130123, Count = 1}
      }
    },
    ["12352"] = {
      Name = "12352",
      CharId = "123",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "12352_LOC_Name", "二分尘土"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12352_LOC_Desc", "★ 绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【岭上开花】</>额外伤害的上限提高到<Chara_Pink_Regular_20>^C_600^%</>攻击力的伤害。<:/>\n\n★ 特技加强\n<SpecialEnhance><Chara_Pink_Regular_20>【海底捞月】</>的层数降低时，有<Chara_Pink_Regular_20>^C_60^%</>的概率立即再叠加一层。<:/>"),
      EffectID = "123521|123522",
      ItemCost = {
        {ItemId = 1300123, Count = 100}
      },
      StageReward = {}
    },
    ["12353"] = {
      Name = "12353",
      CharId = "123",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "12353_LOC_Name", "试玉三日满"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12353_LOC_Desc", "★ 特技加强\n<SpecialEnhance>{CharName}的特技仅命中<Chara_Pink_Regular_20>^C_1^</>名敌方单位时，额外为该敌方单位施加<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【海底捞月】</>。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "12353.0",
      ItemCost = {
        {ItemId = 1300123, Count = 140}
      },
      StageReward = {}
    },
    ["12354"] = {
      Name = "12354",
      CharId = "123",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "12354_LOC_Name", "四时不谢花"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12354_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "123541|123503",
      ItemCost = {
        {ItemId = 1300123, Count = 160}
      },
      StageReward = {}
    },
    ["12355"] = {
      Name = "12355",
      CharId = "123",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "12355_LOC_Name", "天地不可无和气"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12355_LOC_Desc", "★ 特技加强\n<SpecialEnhance><Chara_Pink_Regular_20>【海底捞月】</>提供的持续伤害最大可叠层数增加一层，被影响的敌方单位死亡时，该效果会转移给当前生命值最低的敌方单位，转移后<Chara_Pink_Regular_20>【海底捞月】</>的层数保留，时间重置。<:/>"),
      EffectID = "123551|123552",
      ItemCost = {
        {ItemId = 1300123, Count = 160}
      },
      StageReward = {}
    },
    ["12440"] = {
      Name = "12440",
      CharId = "124",
      Quality = "4",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "12440_LOC_Name", "A级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12440_LOC_Desc", ""),
      EffectID = "",
      ItemCost = {},
      StageReward = {}
    },
    ["12441"] = {
      Name = "12441",
      CharId = "124",
      Quality = "4",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "12441_LOC_Name", "A级·花阶1效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12441_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>生命值上限</>提高<Chara_Pink_Regular_20>^C_60^</>，<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_15^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300124, Count = 30}
      },
      StageReward = {}
    },
    ["12442"] = {
      Name = "12442",
      CharId = "124",
      Quality = "4",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "12442_LOC_Name", "A级·花阶2效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12442_LOC_Desc", "★ 职业特性解锁\n{CharName}觉醒职业特性<Chara_Pink_Regular_20>【协击】</>。\n\n<Chara_Pink_Regular_20>【协击】</>效果\n提升^C_10^%的能量恢复以协助队友的攻击，提高队伍的整体水平。"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300124, Count = 30}
      },
      StageReward = {}
    },
    ["12443"] = {
      Name = "12443",
      CharId = "124",
      Quality = "4",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "12443_LOC_Name", "A级·花阶3效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12443_LOC_Desc", "★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "124502",
      ItemCost = {
        {ItemId = 1300124, Count = 60}
      },
      StageReward = {}
    },
    ["12444"] = {
      Name = "12444",
      CharId = "124",
      Quality = "4",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "12444_LOC_Name", "A级·花阶4效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12444_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_4^%</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300124, Count = 90}
      },
      StageReward = {}
    },
    ["12445"] = {
      Name = "12445",
      CharId = "124",
      Quality = "4",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "12445_LOC_Name", "A级·花阶5效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12445_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>热情属性伤害</>提高<CHARA_PINK_REGULAR_20>^C_3^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_12^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300124, Count = 120}
      },
      StageReward = {}
    },
    ["12450"] = {
      Name = "12450",
      CharId = "124",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "12450_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12450_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的基础属性与属性成长提升。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "124501|124503",
      ItemCost = {
        {ItemId = 1300124, Count = 120},
        {ItemId = 1190124, Count = 10}
      },
      StageReward = {}
    },
    ["12451"] = {
      Name = "12451",
      CharId = "124",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "12451_LOC_Name", "突发时追逐"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12451_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "124511|124503",
      ItemCost = {
        {ItemId = 1300124, Count = 120},
        {ItemId = 1190124, Count = 10}
      },
      StageReward = {
        {ID = 1130124, Count = 1}
      }
    },
    ["12452"] = {
      Name = "12452",
      CharId = "124",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "12452_LOC_Name", "谎言中寻找"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12452_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>释放<Chara_Pink_Regular_20>【本台记者，在台风中！】</>时，使当前攻击力最高的己方队友成为<Chara_Pink_Regular_20>【主角】</>。本次<Chara_Pink_Regular_20>【吟唱】</>期间，该队友通过<Chara_Pink_Regular_20>【曝光时刻】</>获得的伤害提高和克制伤害提高效果各额外提高<Chara_Pink_Regular_20>^C_15^%</>。<:/>"),
      EffectID = "12452.0",
      ItemCost = {
        {ItemId = 1300124, Count = 150},
        {ItemId = 1190124, Count = 12}
      },
      StageReward = {}
    },
    ["12453"] = {
      Name = "12453",
      CharId = "124",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "12453_LOC_Name", "掩埋前高举"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12453_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>进入<Chara_Pink_Regular_20>【吟唱】</>时，恢复<Chara_Pink_Regular_20>^C_1^</>点能量。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "12453.0",
      ItemCost = {
        {ItemId = 1300124, Count = 210},
        {ItemId = 1190124, Count = 18}
      },
      StageReward = {}
    },
    ["12454"] = {
      Name = "12454",
      CharId = "124",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "12454_LOC_Name", "毁灭后书写"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12454_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "124541|124503",
      ItemCost = {
        {ItemId = 1300124, Count = 240},
        {ItemId = 1190124, Count = 20}
      },
      StageReward = {}
    },
    ["12455"] = {
      Name = "12455",
      CharId = "124",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "12455_LOC_Name", "至高无上的真实"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12455_LOC_Desc", "★ 被动加强\n<PassiveEnhance>每消耗<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【曝光时刻】</>，本次<Chara_Pink_Regular_20>【吟唱】</>内后续提供的克制伤害提高效果额外提高<Chara_Pink_Regular_20>^C_3^%</>，退出<Chara_Pink_Regular_20>【吟唱】</>后重置。最后<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【曝光时刻】</>被消耗时，对敌方全体造成伤害，伤害相当于{CharName}<Chara_Pink_Regular_20>^C_24.6^%</>攻击力乘以本次<Chara_Pink_Regular_20>【吟唱】</>期间已消耗的<Chara_Pink_Regular_20>【曝光时刻】</>层数。<:/>"),
      EffectID = "12455.0",
      ItemCost = {
        {ItemId = 1300124, Count = 240},
        {ItemId = 1190124, Count = 20}
      },
      StageReward = {}
    },
    ["12540"] = {
      Name = "12540",
      CharId = "125",
      Quality = "4",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "12540_LOC_Name", "A级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12540_LOC_Desc", ""),
      EffectID = "",
      ItemCost = {},
      StageReward = {}
    },
    ["12541"] = {
      Name = "12541",
      CharId = "125",
      Quality = "4",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "12541_LOC_Name", "A级·花阶1效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12541_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>生命值上限</>提高<Chara_Pink_Regular_20>^C_40^</>，<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_20^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300125, Count = 30}
      },
      StageReward = {}
    },
    ["12542"] = {
      Name = "12542",
      CharId = "125",
      Quality = "4",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "12542_LOC_Name", "A级·花阶2效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12542_LOC_Desc", "★ 职业特性解锁\n{CharName}觉醒职业特性<Chara_Pink_Regular_20>【主攻】</>。\n\n<Chara_Pink_Regular_20>【主攻】</>效果\n队伍中的主要输出角色，能提升自身造成的^C_30^%的最终伤害。"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300125, Count = 30}
      },
      StageReward = {}
    },
    ["12543"] = {
      Name = "12543",
      CharId = "125",
      Quality = "4",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "12543_LOC_Name", "A级·花阶3效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12543_LOC_Desc", "★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "125502",
      ItemCost = {
        {ItemId = 1300125, Count = 60}
      },
      StageReward = {}
    },
    ["12544"] = {
      Name = "12544",
      CharId = "125",
      Quality = "4",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "12544_LOC_Name", "A级·花阶4效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12544_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_4^%</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300125, Count = 90}
      },
      StageReward = {}
    },
    ["12545"] = {
      Name = "12545",
      CharId = "125",
      Quality = "4",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "12545_LOC_Name", "A级·花阶5效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12545_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>宁静属性伤害</>提高<CHARA_PINK_REGULAR_20>^C_3^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_10^</>。<:/>"),
      EffectID = "",
      ItemCost = {
        {ItemId = 1300125, Count = 120}
      },
      StageReward = {}
    },
    ["12550"] = {
      Name = "12550",
      CharId = "125",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "12550_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12550_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的基础属性与属性成长提升。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "125501|125503",
      ItemCost = {
        {ItemId = 1300125, Count = 120},
        {ItemId = 1190125, Count = 10}
      },
      StageReward = {}
    },
    ["12551"] = {
      Name = "12551",
      CharId = "125",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "12551_LOC_Name", "从入门到精通"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12551_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "125511|125503",
      ItemCost = {
        {ItemId = 1300125, Count = 120},
        {ItemId = 1190125, Count = 10}
      },
      StageReward = {
        {ID = 1130125, Count = 1}
      }
    },
    ["12552"] = {
      Name = "12552",
      CharId = "125",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "12552_LOC_Name", "最好写点注释"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12552_LOC_Desc", "★ 被动加强\n<PassiveEnhance>释放<Chara_Pink_Regular_20>【模块叠加】</>时，辅助机器人<Chara_Pink_Regular_20>【骇入攻击】</>的攻击次数增加<Chara_Pink_Regular_20>1</>次；强力攻击的同时{CharName}会获得<Chara_Pink_Regular_20>1</>层<Chara_Pink_Regular_20>【超频！】</>。\n<Chara_Pink_Regular_20>【超频！】</>：造成的伤害提高<Chara_Pink_Regular_20>^C_14.5^%</>，最多可叠加<Chara_Pink_Regular_20>^C_5^</>层，持续至<Chara_Pink_Regular_20>【骇入攻击】</>全部攻击结束。<:/>"),
      EffectID = "12552.0",
      ItemCost = {
        {ItemId = 1300125, Count = 150},
        {ItemId = 1190125, Count = 12}
      },
      StageReward = {}
    },
    ["12553"] = {
      Name = "12553",
      CharId = "125",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "12553_LOC_Name", "安全性屏蔽"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12553_LOC_Desc", "★ 被动加强\n<PassiveEnhance>{CharName}每降低<Chara_Pink_Regular_20>^C_1^</>点<Chara_Pink_Regular_20>【BUG】</>时，为己方全队施加<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【调试】</>效果。\n<Chara_Pink_Regular_20>【调试】</>：暴击率提高<Chara_Pink_Regular_20>^C_0.3^%</>，暴击伤害提高<Chara_Pink_Regular_20>^C_0.7^%</>，持续<Chara_Pink_Regular_20>^C_9^</>秒，最多可叠加<Chara_Pink_Regular_20>^C_15^</>层，每层独立计时。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "12553.0",
      ItemCost = {
        {ItemId = 1300125, Count = 210},
        {ItemId = 1190125, Count = 18}
      },
      StageReward = {}
    },
    ["12554"] = {
      Name = "12554",
      CharId = "125",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "12554_LOC_Name", "已经接入万维网"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12554_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>生命值上限</>提高<Chara_Pink_Regular_20>^C_30^%</>，<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "125541|125503",
      ItemCost = {
        {ItemId = 1300125, Count = 240},
        {ItemId = 1190125, Count = 20}
      },
      StageReward = {}
    },
    ["12555"] = {
      Name = "12555",
      CharId = "125",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "12555_LOC_Name", "和你协作很愉快：）"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12555_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>有敌方单位进入破韧状态时，{CharName}降低的<Chara_Pink_Regular_20>【BUG】</>点数提高至<Chara_Pink_Regular_20>^C_9^</>点；当<Chara_Pink_Regular_20>【BUG】</>首次降为<Chara_Pink_Regular_20>^C_0^</>点时，{CharName}获得<Chara_Pink_Regular_20>【完美兼容】</>效果。\n<Chara_Pink_Regular_20>【完美兼容】</>：造成的伤害提高<Chara_Pink_Regular_20>^C_7.8^%</>，追击伤害提高<Chara_Pink_Regular_20>^C_7.8^%</>，持续至战斗结束。<:/>"),
      EffectID = "125551|125552",
      ItemCost = {
        {ItemId = 1300125, Count = 240},
        {ItemId = 1190125, Count = 20}
      },
      StageReward = {}
    },
    ["12650"] = {
      Name = "12650",
      CharId = "126",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "12650_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12650_LOC_Desc", "\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "126501|126502|126503",
      ItemCost = {},
      StageReward = {}
    },
    ["12651"] = {
      Name = "12651",
      CharId = "126",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "12651_LOC_Name", "S级·花阶1效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12651_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "126511|126503",
      ItemCost = {
        {ItemId = 1300126, Count = 80}
      },
      StageReward = {}
    },
    ["12652"] = {
      Name = "12652",
      CharId = "126",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "12652_LOC_Name", "S级·花阶2效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12652_LOC_Desc", "★ 特技加强\n<SpecialEnhance>{CharName}释放<Chara_Pink_Regular_20>【绝技】</>后，总攻持续时间增加<Chara_Pink_Regular_20>^C_2^</>秒，最多延长<Chara_Pink_Regular_20>^C_10^</>次。<:/>"),
      EffectID = "12552.0",
      ItemCost = {
        {ItemId = 1300126, Count = 100}
      },
      StageReward = {}
    },
    ["12653"] = {
      Name = "12653",
      CharId = "126",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "12653_LOC_Name", "S级·花阶3效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12653_LOC_Desc", "特殊能力待开放。\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "12653.0",
      ItemCost = {
        {ItemId = 1300126, Count = 140}
      },
      StageReward = {}
    },
    ["12654"] = {
      Name = "12654",
      CharId = "126",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "12654_LOC_Name", "S级·花阶4效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12654_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "126541|126503",
      ItemCost = {
        {ItemId = 1300126, Count = 160}
      },
      StageReward = {}
    },
    ["12655"] = {
      Name = "12655",
      CharId = "126",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "12655_LOC_Name", "S级·花阶5效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12655_LOC_Desc", "★ 绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【{CharName}绝技】</>进入手牌时，获得<Chara_Pink_Regular_20>^C_3^</>层<Chara_Pink_Regular_20>【意】</>。{CharName}使用大招时，消耗所有<Chara_Pink_Regular_20>【意】</>，每层提高本次技能<Chara_Pink_Regular_20>^C_10^%</>暴击率与<Chara_Pink_Regular_20>^C_10^%</>克制增伤。\n<Chara_Pink_Regular_20>【意】</>每<Chara_Pink_Regular_20>^C_2^</>秒掉<Chara_Pink_Regular_20>^C_1^</>层。<:/>"),
      EffectID = "12555.0",
      ItemCost = {
        {ItemId = 1300126, Count = 160}
      },
      StageReward = {}
    },
    ["12750"] = {
      Name = "12750",
      CharId = "127",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "12750_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12750_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "127501|127502|127503",
      ItemCost = {
        {ItemId = 1300127, Count = 0}
      },
      StageReward = {}
    },
    ["12751"] = {
      Name = "12751",
      CharId = "127",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "12751_LOC_Name", "聆听，寂静的海浪"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12751_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "127511|127503",
      ItemCost = {
        {ItemId = 1300127, Count = 80}
      },
      StageReward = {}
    },
    ["12752"] = {
      Name = "12752",
      CharId = "127",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "12752_LOC_Name", "注视，无色的砂砾"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12752_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>每<Chara_Pink_Regular_20>^C_60^</>秒，使绝技的能量消耗 <Chara_Pink_Regular_20>-^C_2^</>。若没有可用的绝技，则将绝技置入牌库顶。<:/>"),
      EffectID = "12752.0",
      ItemCost = {
        {ItemId = 1300127, Count = 100}
      },
      StageReward = {}
    },
    ["12753"] = {
      Name = "12753",
      CharId = "127",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "12753_LOC_Name", "触摸，流动的倒影"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12753_LOC_Desc", "★ 被动加强\n<PassiveEnhance>{CharName}拥有储存的治疗量时，除自身外的己方队友每次受到治疗，会对<Chara_Pink_Regular_20>^C_1^</>名随机敌方造成等同于本次治疗量<Chara_Pink_Regular_20>^C_30^%</>的伤害。<:/>\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>治疗效率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "12753.0",
      ItemCost = {
        {ItemId = 1300127, Count = 140}
      },
      StageReward = {}
    },
    ["12754"] = {
      Name = "12754",
      CharId = "127",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "12754_LOC_Name", "打捞，液态的希冀"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12754_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "127541|127503",
      ItemCost = {
        {ItemId = 1300127, Count = 160}
      },
      StageReward = {}
    },
    ["12755"] = {
      Name = "12755",
      CharId = "127",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "12755_LOC_Name", "再生：绵长徒劳的旅途"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12755_LOC_Desc", "★ 绝技加强\n<UltimateEnhance><Chara_Pink_Regular_20>【暖意】</>的持续时间增加<Chara_Pink_Regular_20>^C_15^</>秒，拥有<Chara_Pink_Regular_20>【暖意】</>的队友绝技/特技造成伤害提升<Chara_Pink_Regular_20>^C_60^%</>。<:/>"),
      EffectID = "12755.0",
      ItemCost = {
        {ItemId = 1300127, Count = 160}
      },
      StageReward = {}
    },
    ["12850"] = {
      Name = "12850",
      CharId = "128",
      Quality = "5",
      Stage = "0",
      LOC_Name = FLocText("CharacterStageCfgClient", "12850_LOC_Name", "S级·花阶效果"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12850_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>\n"),
      EffectID = "127501|127502|127503",
      ItemCost = {
        {ItemId = 1300127, Count = 120},
        {ItemId = 10823, Count = 10}
      },
      StageReward = {}
    },
    ["12851"] = {
      Name = "12851",
      CharId = "128",
      Quality = "5",
      Stage = "1",
      LOC_Name = FLocText("CharacterStageCfgClient", "12851_LOC_Name", "聆听，寂静的海浪"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12851_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>攻击力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 特技加强\n<SpecialEnhance>{CharName}的<Chara_Pink_Regular_20>特技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "127511|127503",
      ItemCost = {
        {ItemId = 1300127, Count = 120},
        {ItemId = 10823, Count = 10}
      },
      StageReward = {}
    },
    ["12852"] = {
      Name = "12852",
      CharId = "128",
      Quality = "5",
      Stage = "2",
      LOC_Name = FLocText("CharacterStageCfgClient", "12852_LOC_Name", "注视，无色的砂砾"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12852_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>主动通过<Chara_Pink_Regular_20>【支付】</>消耗生命值时，根据当次消耗的生命值获得一个等同于消耗值<Chara_Pink_Regular_20>^C_50^%</>的护盾，持续<Chara_Pink_Regular_20>^C_50^</>秒。\n处于改护盾中时，{CharName}对拥有<Chara_Pink_Regular_20>【刻印】</>的单位造成伤害提升<Chara_Pink_Regular_20>^C_50^%</>。<:/>"),
      EffectID = "12852.0",
      ItemCost = {
        {ItemId = 1300127, Count = 150},
        {ItemId = 10823, Count = 12}
      },
      StageReward = {}
    },
    ["12853"] = {
      Name = "12853",
      CharId = "128",
      Quality = "5",
      Stage = "3",
      LOC_Name = FLocText("CharacterStageCfgClient", "12853_LOC_Name", "触摸，流动的倒影"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12853_LOC_Desc", "特殊能力待开放。\n\n◎ 属性加成\n<AttrBonus>{CharName}的<Chara_Pink_Regular_20>治疗效率</>提高<Chara_Pink_Regular_20>^C_5^%</>。<:/>"),
      EffectID = "12753.0",
      ItemCost = {
        {ItemId = 1300127, Count = 210},
        {ItemId = 10823, Count = 18}
      },
      StageReward = {}
    },
    ["12854"] = {
      Name = "12854",
      CharId = "128",
      Quality = "5",
      Stage = "4",
      LOC_Name = FLocText("CharacterStageCfgClient", "12854_LOC_Name", "打捞，液态的希冀"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12854_LOC_Desc", "◎ 属性加成\n<AttrBonus>{CharName}的<CHARA_PINK_REGULAR_20>生命值上限</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>，<CHARA_PINK_REGULAR_20>防御力</>提高<CHARA_PINK_REGULAR_20>^C_30^%</>。<:/>\n\n★ 绝技加强\n<UltimateEnhance>{CharName}的<Chara_Pink_Regular_20>绝技</>技能等级额外加<Chara_Pink_Regular_20>^C_4^</>。<:/>\n\n★ 被动加强\n<PassiveEnhance>{CharName}的<Chara_Pink_Regular_20>被动</>技能等级额外加<Chara_Pink_Regular_20>^C_2^</>。<:/>"),
      EffectID = "127541|127503",
      ItemCost = {
        {ItemId = 1300127, Count = 240},
        {ItemId = 10823, Count = 20}
      },
      StageReward = {}
    },
    ["12855"] = {
      Name = "12855",
      CharId = "128",
      Quality = "5",
      Stage = "5",
      LOC_Name = FLocText("CharacterStageCfgClient", "12855_LOC_Name", "再生：绵长徒劳的旅途"),
      LOC_Desc = FLocText("CharacterStageCfgClient", "12855_LOC_Desc", "★ 绝技加强\n<UltimateEnhance>自身每次<Chara_Pink_Regular_20>【支付】</>生命值时，自身获得x层<Chara_Pink_Regular_20>【同步率】</>。\n自身每次使用特技/绝技造成伤害时，目标每有<Chara_Pink_Regular_20>^C_1^</>类减益效果，自身获得x层<Chara_Pink_Regular_20>【同步率】</>。当同步率达到x层时：消耗全部<Chara_Pink_Regular_20>【同步率】</>，对敌方全体造成一次自身攻击力<Chara_Pink_Regular_20>^C_150^%</>的额外攻击。本场战斗中每触发<Chara_Pink_Regular_20>^C_1^</>次此效果，永久提升本次额外攻击伤害<Chara_Pink_Regular_20>^C_30^%</>（最大叠加至x%）。<:/>"),
      EffectID = "12855.0",
      ItemCost = {
        {ItemId = 1300127, Count = 240},
        {ItemId = 10823, Count = 20}
      },
      StageReward = {}
    }
  }
}
