local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 312,
  rows = {
    ["101010"] = {
      Name = "101010",
      ID = 101010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 101011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "101010_LOC_Name", "行奇迹者"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "101010_LOC_Desc", "释放<Chara_Pink_Regular_20>【命运之轮】</>时，<Chara_Pink_Regular_21>【创造】##&19</>一张<Chara_Pink_Regular_20>【无常戏法】</>加入手牌，并且能量消耗<Chara_Pink_Regular_20>-^C_2^</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Nana_01.T_Chara_Icon_Nana_01"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["101011"] = {
      Name = "101011",
      ID = 101011,
      TalentType = 2,
      PreTalent = 101010,
      PostTalent = 101012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "101011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "101011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["101012"] = {
      Name = "101012",
      ID = 101012,
      TalentType = 2,
      PreTalent = 101011,
      PostTalent = 101013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "101012_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "101012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["101013"] = {
      Name = "101013",
      ID = 101013,
      TalentType = 2,
      PreTalent = 101012,
      PostTalent = 101020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "101013_LOC_Name", "治疗效率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "101013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>治疗效率</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_005.T_Buff_Icon_005"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["101020"] = {
      Name = "101020",
      ID = 101020,
      TalentType = 1,
      PreTalent = 101013,
      PostTalent = 101021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "101020_LOC_Name", "一次瞥视 "),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "101020_LOC_Desc", "<Chara_Pink_Regular_20>【聚光】</>效果额外使其受到伤害降低<Chara_Pink_Regular_20>^C_2.7^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Nana_02.T_Chara_Icon_Nana_02"),
      ItemCost = {
        {ItemId = 1200012, Count = 20},
        {ItemId = 1200015, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["101021"] = {
      Name = "101021",
      ID = 101021,
      TalentType = 2,
      PreTalent = 101020,
      PostTalent = 101022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "101021_LOC_Name", "理智伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "101021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>理智</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["101022"] = {
      Name = "101022",
      ID = 101022,
      TalentType = 2,
      PreTalent = 101021,
      PostTalent = 101023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "101022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "101022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["101023"] = {
      Name = "101023",
      ID = 101023,
      TalentType = 2,
      PreTalent = 101022,
      PostTalent = 101030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "101023_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "101023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["101030"] = {
      Name = "101030",
      ID = 101030,
      TalentType = 1,
      PreTalent = 101023,
      PostTalent = 101031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "101030_LOC_Name", "于因果定理中"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "101030_LOC_Desc", "<Chara_Pink_Regular_20>【聚光】</>效果最多可叠加<Chara_Pink_Regular_20>^C_2^</>层。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Nana_03.T_Chara_Icon_Nana_03"),
      ItemCost = {
        {ItemId = 1200013, Count = 20},
        {ItemId = 1200016, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["101031"] = {
      Name = "101031",
      ID = 101031,
      TalentType = 2,
      PreTalent = 101030,
      PostTalent = 101032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "101031_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "101031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["101032"] = {
      Name = "101032",
      ID = 101032,
      TalentType = 2,
      PreTalent = 101031,
      PostTalent = 101033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "101032_LOC_Name", "治疗效率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "101032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>治疗效率</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_005.T_Buff_Icon_005"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["101033"] = {
      Name = "101033",
      ID = 101033,
      TalentType = 2,
      PreTalent = 101032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "101033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "101033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["102010"] = {
      Name = "102010",
      ID = 102010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 102011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "102010_LOC_Name", "最强音"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "102010_LOC_Desc", "总攻期间，当<Chara_Pink_Regular_20>【过载】</>不少于<Chara_Pink_Regular_20>^C_8^</>点时，<Chara_Pink_Regular_20>【燃烧中永生的范塔玛】</><Chara_Pink_Regular_21>【回手】##&1</>次数提高<Chara_Pink_Regular_20>^C_1^</>次。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_UC_01.T_Chara_Icon_UC_01"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["102011"] = {
      Name = "102011",
      ID = 102011,
      TalentType = 2,
      PreTalent = 102010,
      PostTalent = 102012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "102011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "102011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["102012"] = {
      Name = "102012",
      ID = 102012,
      TalentType = 2,
      PreTalent = 102011,
      PostTalent = 102013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "102012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "102012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["102013"] = {
      Name = "102013",
      ID = 102013,
      TalentType = 2,
      PreTalent = 102012,
      PostTalent = 102020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "102013_LOC_Name", "暴击伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "102013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击伤害</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_014.T_Buff_Icon_014"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["102020"] = {
      Name = "102020",
      ID = 102020,
      TalentType = 1,
      PreTalent = 102013,
      PostTalent = 102021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "102020_LOC_Name", "阳极音乐"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "102020_LOC_Desc", "总攻期间，{CharName}的暴击伤害提高<Chara_Pink_Regular_20>^C_16.4^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_UC_02.T_Chara_Icon_UC_02"),
      ItemCost = {
        {ItemId = 1200002, Count = 20},
        {ItemId = 1200005, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["102021"] = {
      Name = "102021",
      ID = 102021,
      TalentType = 2,
      PreTalent = 102020,
      PostTalent = 102022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "102021_LOC_Name", "热情伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "102021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>热情</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["102022"] = {
      Name = "102022",
      ID = 102022,
      TalentType = 2,
      PreTalent = 102021,
      PostTalent = 102023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "102022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "102022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["102023"] = {
      Name = "102023",
      ID = 102023,
      TalentType = 2,
      PreTalent = 102022,
      PostTalent = 102030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "102023_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "102023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["102030"] = {
      Name = "102030",
      ID = 102030,
      TalentType = 1,
      PreTalent = 102023,
      PostTalent = 102031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "102030_LOC_Name", "付与怒浪，付与落日"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "102030_LOC_Desc", "<Chara_Pink_Regular_20>【躁动与喧闹】</>在非总攻期间也能触发，提供的攻击力提高效果降低为总攻期间的<Chara_Pink_Regular_20>^C_50^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_UC_03.T_Chara_Icon_UC_03"),
      ItemCost = {
        {ItemId = 1200003, Count = 20},
        {ItemId = 1200006, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["102031"] = {
      Name = "102031",
      ID = 102031,
      TalentType = 2,
      PreTalent = 102030,
      PostTalent = 102032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "102031_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "102031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["102032"] = {
      Name = "102032",
      ID = 102032,
      TalentType = 2,
      PreTalent = 102031,
      PostTalent = 102033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "102032_LOC_Name", "暴击伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "102032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击伤害</>提高<Chara_Pink_Regular_20>^C_9^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_014.T_Buff_Icon_014"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["102033"] = {
      Name = "102033",
      ID = 102033,
      TalentType = 2,
      PreTalent = 102032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "102033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "102033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["103010"] = {
      Name = "103010",
      ID = 103010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 103011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "103010_LOC_Name", "首恶必诛"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "103010_LOC_Desc", "总攻期间，持续获得<Chara_Pink_Regular_20>【群狼精魄】</>，并将上限提高至<Chara_Pink_Regular_20>^C_500^</>，若绝技不在手牌，将其移动到牌库顶。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Zola_01.T_Chara_Icon_Zola_01"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["103011"] = {
      Name = "103011",
      ID = 103011,
      TalentType = 2,
      PreTalent = 103010,
      PostTalent = 103012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "103011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "103011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["103012"] = {
      Name = "103012",
      ID = 103012,
      TalentType = 2,
      PreTalent = 103011,
      PostTalent = 103013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "103012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "103012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["103013"] = {
      Name = "103013",
      ID = 103013,
      TalentType = 2,
      PreTalent = 103012,
      PostTalent = 103020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "103013_LOC_Name", "暴击伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "103013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击伤害</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_014.T_Buff_Icon_014"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["103020"] = {
      Name = "103020",
      ID = 103020,
      TalentType = 1,
      PreTalent = 103013,
      PostTalent = 103021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "103020_LOC_Name", "黎明前变格"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "103020_LOC_Desc", "总攻期间，{CharName}额外获得<Chara_Pink_Regular_20>^C_10^%</>增伤。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Zola_02.T_Chara_Icon_Zola_02"),
      ItemCost = {
        {ItemId = 1200022, Count = 20},
        {ItemId = 1200025, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["103021"] = {
      Name = "103021",
      ID = 103021,
      TalentType = 2,
      PreTalent = 103020,
      PostTalent = 103022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "103021_LOC_Name", "宁静伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "103021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>宁静</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["103022"] = {
      Name = "103022",
      ID = 103022,
      TalentType = 2,
      PreTalent = 103021,
      PostTalent = 103023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "103022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "103022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["103023"] = {
      Name = "103023",
      ID = 103023,
      TalentType = 2,
      PreTalent = 103022,
      PostTalent = 103030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "103023_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "103023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["103030"] = {
      Name = "103030",
      ID = 103030,
      TalentType = 1,
      PreTalent = 103023,
      PostTalent = 103031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "103030_LOC_Name", "灯塔立于雨夜"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "103030_LOC_Desc", "进入总攻时，{CharName}获得<Chara_Pink_Regular_20>^C_50^</><Chara_Pink_Regular_20>【群狼精魄】</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Zola_03.T_Chara_Icon_Zola_03"),
      ItemCost = {
        {ItemId = 1200023, Count = 20},
        {ItemId = 1200026, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["103031"] = {
      Name = "103031",
      ID = 103031,
      TalentType = 2,
      PreTalent = 103030,
      PostTalent = 103032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "103031_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "103031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["103032"] = {
      Name = "103032",
      ID = 103032,
      TalentType = 2,
      PreTalent = 103031,
      PostTalent = 103033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "103032_LOC_Name", "暴击伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "103032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击伤害</>提高<Chara_Pink_Regular_20>^C_9^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_014.T_Buff_Icon_014"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["103033"] = {
      Name = "103033",
      ID = 103033,
      TalentType = 2,
      PreTalent = 103032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "103033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "103033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["104010"] = {
      Name = "104010",
      ID = 104010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 104011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "104010_LOC_Name", "你也来！"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "104010_LOC_Desc", "开启总攻时，{CharName}获得<Chara_Pink_Regular_20>^C_2^</>点<Chara_Pink_Regular_20>【过载】</>；若此时<Chara_Pink_Regular_20>【过载】</>达到<Chara_Pink_Regular_20>^C_6^</>点，己方全队暴击伤害提高<Chara_Pink_Regular_20>^C_32^%</>，持续到总攻结束。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Adodol_01.T_Chara_Icon_Adodol_01"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["104011"] = {
      Name = "104011",
      ID = 104011,
      TalentType = 2,
      PreTalent = 104010,
      PostTalent = 104012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "104011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "104011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["104012"] = {
      Name = "104012",
      ID = 104012,
      TalentType = 2,
      PreTalent = 104011,
      PostTalent = 104013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "104012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "104012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["104013"] = {
      Name = "104013",
      ID = 104013,
      TalentType = 2,
      PreTalent = 104012,
      PostTalent = 104020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "104013_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "104013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["104020"] = {
      Name = "104020",
      ID = 104020,
      TalentType = 1,
      PreTalent = 104013,
      PostTalent = 104021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "104020_LOC_Name", "炸烂一切假象"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "104020_LOC_Desc", "<Chara_Pink_Regular_20>【爆爆锁定】</>效果的持续时间提高<Chara_Pink_Regular_20>^C_10^</>秒。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Adodol_02.T_Chara_Icon_Adodol_02"),
      ItemCost = {
        {ItemId = 1200002, Count = 20},
        {ItemId = 1200005, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["104021"] = {
      Name = "104021",
      ID = 104021,
      TalentType = 2,
      PreTalent = 104020,
      PostTalent = 104022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "104021_LOC_Name", "热情伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "104021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>热情</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["104022"] = {
      Name = "104022",
      ID = 104022,
      TalentType = 2,
      PreTalent = 104021,
      PostTalent = 104023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "104022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "104022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["104023"] = {
      Name = "104023",
      ID = 104023,
      TalentType = 2,
      PreTalent = 104022,
      PostTalent = 104030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "104023_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "104023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["104030"] = {
      Name = "104030",
      ID = 104030,
      TalentType = 1,
      PreTalent = 104023,
      PostTalent = 104031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "104030_LOC_Name", "前进！前进！全体前进！"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "104030_LOC_Desc", "主攻队友的生命值低于<Chara_Pink_Regular_20>^C_30^%</>时，{CharName}消耗<Chara_Pink_Regular_20>^C_1^</>点<Chara_Pink_Regular_20>【过载】</>，为其回复相当于其生命上限<Chara_Pink_Regular_20>^C_4.2^%</>的生命值；该效果有<Chara_Pink_Regular_20>^C_15^</>秒触发冷却。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Adodol_03.T_Chara_Icon_Adodol_03"),
      ItemCost = {
        {ItemId = 1200003, Count = 20},
        {ItemId = 1200006, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["104031"] = {
      Name = "104031",
      ID = 104031,
      TalentType = 2,
      PreTalent = 104030,
      PostTalent = 104032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "104031_LOC_Name", "持续伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "104031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>持续伤害</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_120.T_Buff_Icon_120"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["104032"] = {
      Name = "104032",
      ID = 104032,
      TalentType = 2,
      PreTalent = 104031,
      PostTalent = 104033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "104032_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "104032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["104033"] = {
      Name = "104033",
      ID = 104033,
      TalentType = 2,
      PreTalent = 104032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "104033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "104033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["105010"] = {
      Name = "105010",
      ID = 105010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 105011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "105010_LOC_Name", "名单要更新了？"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "105010_LOC_Desc", "己方全队释放特技或绝技造成克制伤害时，{CharName}获得<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【慢热选手】</>，最多可叠加<Chara_Pink_Regular_20>^C_4^</>层。\n释放<Chara_Pink_Regular_20>【追加一发子弹】</>后，{CharName}消耗所有<Chara_Pink_Regular_20>【慢热选手】</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Prome_01.T_Chara_Icon_Prome_01"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["105011"] = {
      Name = "105011",
      ID = 105011,
      TalentType = 2,
      PreTalent = 105010,
      PostTalent = 105012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "105011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "105011_LOC_Desc", "普罗米<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["105012"] = {
      Name = "105012",
      ID = 105012,
      TalentType = 2,
      PreTalent = 105011,
      PostTalent = 105013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "105012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "105012_LOC_Desc", "普罗米<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["105013"] = {
      Name = "105013",
      ID = 105013,
      TalentType = 2,
      PreTalent = 105012,
      PostTalent = 105020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "105013_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "105013_LOC_Desc", "普罗米<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_3^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["105020"] = {
      Name = "105020",
      ID = 105020,
      TalentType = 1,
      PreTalent = 105013,
      PostTalent = 105021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "105020_LOC_Name", "因情感而生的触动"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "105020_LOC_Desc", "{CharName}每消耗<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【慢热选手】</>，<Chara_Pink_Regular_20>【追加一发子弹】</>造成的伤害提高<Chara_Pink_Regular_20>^C_4.8^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Prome_02.T_Chara_Icon_Prome_02"),
      ItemCost = {
        {ItemId = 1200012, Count = 20},
        {ItemId = 1200015, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["105021"] = {
      Name = "105021",
      ID = 105021,
      TalentType = 2,
      PreTalent = 105020,
      PostTalent = 105022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "105021_LOC_Name", "理智伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "105021_LOC_Desc", "普罗米<Chara_Pink_Regular_20>理智</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["105022"] = {
      Name = "105022",
      ID = 105022,
      TalentType = 2,
      PreTalent = 105021,
      PostTalent = 105023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "105022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "105022_LOC_Desc", "普罗米<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["105023"] = {
      Name = "105023",
      ID = 105023,
      TalentType = 2,
      PreTalent = 105022,
      PostTalent = 105030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "105023_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "105023_LOC_Desc", "普罗米<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["105030"] = {
      Name = "105030",
      ID = 105030,
      TalentType = 1,
      PreTalent = 105023,
      PostTalent = 105031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "105030_LOC_Name", "停滞日落的进程"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "105030_LOC_Desc", "场上每存在<Chara_Pink_Regular_20>^C_1^</>名<Chara_Pink_Regular_20>理智属性</>的敌方单位，自身攻击力提高<Chara_Pink_Regular_20>^C_5.3^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Prome_03.T_Chara_Icon_Prome_03"),
      ItemCost = {
        {ItemId = 1200013, Count = 20},
        {ItemId = 1200016, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["105031"] = {
      Name = "105031",
      ID = 105031,
      TalentType = 2,
      PreTalent = 105030,
      PostTalent = 105032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "105031_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "105031_LOC_Desc", "普罗米<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["105032"] = {
      Name = "105032",
      ID = 105032,
      TalentType = 2,
      PreTalent = 105031,
      PostTalent = 105033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "105032_LOC_Name", "暴击伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "105032_LOC_Desc", "普罗米<Chara_Pink_Regular_20>暴击伤害</>提高<Chara_Pink_Regular_20>^C_9^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_014.T_Buff_Icon_014"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["105033"] = {
      Name = "105033",
      ID = 105033,
      TalentType = 2,
      PreTalent = 105032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "105033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "105033_LOC_Desc", "普罗米<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["106010"] = {
      Name = "106010",
      ID = 106010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 106011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "106010_LOC_Name", "重复上述过程"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "106010_LOC_Desc", "己方全队的暴击率提高<Chara_Pink_Regular_20>^C_11^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Akiko_01.T_Chara_Icon_Akiko_01"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["106011"] = {
      Name = "106011",
      ID = 106011,
      TalentType = 2,
      PreTalent = 106010,
      PostTalent = 106012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "106011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "106011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["106012"] = {
      Name = "106012",
      ID = 106012,
      TalentType = 2,
      PreTalent = 106011,
      PostTalent = 106013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "106012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "106012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["106013"] = {
      Name = "106013",
      ID = 106013,
      TalentType = 2,
      PreTalent = 106012,
      PostTalent = 106020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "106013_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "106013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_3^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["106020"] = {
      Name = "106020",
      ID = 106020,
      TalentType = 1,
      PreTalent = 106013,
      PostTalent = 106021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "106020_LOC_Name", "自由庇护之旗"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "106020_LOC_Desc", "战斗开始时，全队获得<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【振奋】</>效果。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Akiko_02.T_Chara_Icon_Akiko_02"),
      ItemCost = {
        {ItemId = 1200012, Count = 20},
        {ItemId = 1200015, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["106021"] = {
      Name = "106021",
      ID = 106021,
      TalentType = 2,
      PreTalent = 106020,
      PostTalent = 106022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "106021_LOC_Name", "理智伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "106021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>理智</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["106022"] = {
      Name = "106022",
      ID = 106022,
      TalentType = 2,
      PreTalent = 106021,
      PostTalent = 106023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "106022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "106022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["106023"] = {
      Name = "106023",
      ID = 106023,
      TalentType = 2,
      PreTalent = 106022,
      PostTalent = 106030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "106023_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "106023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["106030"] = {
      Name = "106030",
      ID = 106030,
      TalentType = 1,
      PreTalent = 106023,
      PostTalent = 106031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "106030_LOC_Name", "组织代号：桃！"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "106030_LOC_Desc", "<Chara_Pink_Regular_20>【振奋】</>最大层数额外增加<Chara_Pink_Regular_20>^C_2^</>层。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Akiko_03.T_Chara_Icon_Akiko_03"),
      ItemCost = {
        {ItemId = 1200013, Count = 20},
        {ItemId = 1200016, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["106031"] = {
      Name = "106031",
      ID = 106031,
      TalentType = 2,
      PreTalent = 106030,
      PostTalent = 106032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "106031_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "106031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["106032"] = {
      Name = "106032",
      ID = 106032,
      TalentType = 2,
      PreTalent = 106031,
      PostTalent = 106033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "106032_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "106032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["106033"] = {
      Name = "106033",
      ID = 106033,
      TalentType = 2,
      PreTalent = 106032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "106033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "106033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["107010"] = {
      Name = "107010",
      ID = 107010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 107011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "107010_LOC_Name", "静止的相对性"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "107010_LOC_Desc", "敌方获得<Chara_Pink_Regular_20>【蝶印】</>时，同时获得相同层数的<Chara_Pink_Regular_20>【振翅】</>；失去<Chara_Pink_Regular_20>【蝶印】</>时，同时失去相同层数的<Chara_Pink_Regular_20>【振翅】</>。\n<Chara_Pink_Regular_20>【振翅】</>：每层使该敌方受到的伤害提高<Chara_Pink_Regular_20>^C_2.6^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Hazuki_01.T_Chara_Icon_Hazuki_01"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["107011"] = {
      Name = "107011",
      ID = 107011,
      TalentType = 2,
      PreTalent = 107010,
      PostTalent = 107012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "107011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "107011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["107012"] = {
      Name = "107012",
      ID = 107012,
      TalentType = 2,
      PreTalent = 107011,
      PostTalent = 107013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "107012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "107012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["107013"] = {
      Name = "107013",
      ID = 107013,
      TalentType = 2,
      PreTalent = 107012,
      PostTalent = 107020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "107013_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "107013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_3^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["107020"] = {
      Name = "107020",
      ID = 107020,
      TalentType = 1,
      PreTalent = 107013,
      PostTalent = 107021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "107020_LOC_Name", "注意动摇"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "107020_LOC_Desc", "<Chara_Pink_Regular_20>【蝶印】</>的持续时间延长<Chara_Pink_Regular_20>^C_5^</>秒。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Hazuki_02.T_Chara_Icon_Hazuki_02"),
      ItemCost = {
        {ItemId = 1200012, Count = 20},
        {ItemId = 1200015, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["107021"] = {
      Name = "107021",
      ID = 107021,
      TalentType = 2,
      PreTalent = 107020,
      PostTalent = 107022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "107021_LOC_Name", "理智伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "107021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>理智</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["107022"] = {
      Name = "107022",
      ID = 107022,
      TalentType = 2,
      PreTalent = 107021,
      PostTalent = 107023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "107022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "107022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["107023"] = {
      Name = "107023",
      ID = 107023,
      TalentType = 2,
      PreTalent = 107022,
      PostTalent = 107030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "107023_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "107023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["107030"] = {
      Name = "107030",
      ID = 107030,
      TalentType = 1,
      PreTalent = 107023,
      PostTalent = 107031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "107030_LOC_Name", "感知世界的态度"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "107030_LOC_Desc", "<Chara_Pink_Regular_20>【动态世界】</>额外施加<Chara_Pink_Regular_20>^C_2^</>层<Chara_Pink_Regular_20>【蝶印】</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Hazuki_03.T_Chara_Icon_Hazuki_03"),
      ItemCost = {
        {ItemId = 1200013, Count = 20},
        {ItemId = 1200016, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["107031"] = {
      Name = "107031",
      ID = 107031,
      TalentType = 2,
      PreTalent = 107030,
      PostTalent = 107032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "107031_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "107031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["107032"] = {
      Name = "107032",
      ID = 107032,
      TalentType = 2,
      PreTalent = 107031,
      PostTalent = 107033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "107032_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "107032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["107033"] = {
      Name = "107033",
      ID = 107033,
      TalentType = 2,
      PreTalent = 107032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "107033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "107033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["108010"] = {
      Name = "108010",
      ID = 108010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 108011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "108010_LOC_Name", "决定字"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "108010_LOC_Desc", "<Chara_Pink_Regular_20>月下对饮，悠远之息</>选中正确的下阙时，全队额外提高攻击力。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_028.T_Buff_Icon_028"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["108011"] = {
      Name = "108011",
      ID = 108011,
      TalentType = 2,
      PreTalent = 108010,
      PostTalent = 108012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "108011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "108011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["108012"] = {
      Name = "108012",
      ID = 108012,
      TalentType = 2,
      PreTalent = 108011,
      PostTalent = 108013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "108012_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "108012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["108013"] = {
      Name = "108013",
      ID = 108013,
      TalentType = 2,
      PreTalent = 108012,
      PostTalent = 108020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "108013_LOC_Name", "理智伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "108013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>理智</>属性伤害提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200012, Count = 5},
        {ItemId = 1200015, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["108020"] = {
      Name = "108020",
      ID = 108020,
      TalentType = 1,
      PreTalent = 108013,
      PostTalent = 108021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "108020_LOC_Name", "隐约雷鸣"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "108020_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_021.T_Buff_Icon_021"),
      ItemCost = {
        {ItemId = 1200012, Count = 20},
        {ItemId = 1200015, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["108021"] = {
      Name = "108021",
      ID = 108021,
      TalentType = 2,
      PreTalent = 108020,
      PostTalent = 108022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "108021_LOC_Name", "理智伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "108021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>理智</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["108022"] = {
      Name = "108022",
      ID = 108022,
      TalentType = 2,
      PreTalent = 108021,
      PostTalent = 108023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "108022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "108022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["108023"] = {
      Name = "108023",
      ID = 108023,
      TalentType = 2,
      PreTalent = 108022,
      PostTalent = 108030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "108023_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "108023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200012, Count = 10},
        {ItemId = 1200015, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["108030"] = {
      Name = "108030",
      ID = 108030,
      TalentType = 1,
      PreTalent = 108023,
      PostTalent = 108031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "108030_LOC_Name", "夜何其广漠"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "108030_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_038.T_Buff_Icon_038"),
      ItemCost = {
        {ItemId = 1200013, Count = 20},
        {ItemId = 1200016, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["108031"] = {
      Name = "108031",
      ID = 108031,
      TalentType = 2,
      PreTalent = 108030,
      PostTalent = 108032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "108031_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "108031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["108032"] = {
      Name = "108032",
      ID = 108032,
      TalentType = 2,
      PreTalent = 108031,
      PostTalent = 108033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "108032_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "108032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["108033"] = {
      Name = "108033",
      ID = 108033,
      TalentType = 2,
      PreTalent = 108032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "108033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "108033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200013, Count = 10},
        {ItemId = 1200016, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["109010"] = {
      Name = "109010",
      ID = 109010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 109011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "109010_LOC_Name", "火与雨"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "109010_LOC_Desc", "{CharName}的技能触发<Chara_Pink_Regular_21>【回手】##&1</>时，获得 <Chara_Pink_Regular_20>^C_1^</> 层<Chara_Pink_Regular_20>【重拍】</>效果。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Mista_03.T_Chara_Icon_Mista_03"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["109011"] = {
      Name = "109011",
      ID = 109011,
      TalentType = 2,
      PreTalent = 109010,
      PostTalent = 109012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "109011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "109011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["109012"] = {
      Name = "109012",
      ID = 109012,
      TalentType = 2,
      PreTalent = 109011,
      PostTalent = 109013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "109012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "109012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["109013"] = {
      Name = "109013",
      ID = 109013,
      TalentType = 2,
      PreTalent = 109012,
      PostTalent = 109020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "109013_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "109013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_3^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["109020"] = {
      Name = "109020",
      ID = 109020,
      TalentType = 1,
      PreTalent = 109013,
      PostTalent = 109021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "109020_LOC_Name", "是时候了"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "109020_LOC_Desc", "<Chara_Pink_Regular_20>【重拍】</>最多可叠加层数提高 <Chara_Pink_Regular_20>^C_2^</> 层。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Mista_01.T_Chara_Icon_Mista_01"),
      ItemCost = {
        {ItemId = 1200002, Count = 20},
        {ItemId = 1200005, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["109021"] = {
      Name = "109021",
      ID = 109021,
      TalentType = 2,
      PreTalent = 109020,
      PostTalent = 109022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "109021_LOC_Name", "热情伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "109021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>热情</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["109022"] = {
      Name = "109022",
      ID = 109022,
      TalentType = 2,
      PreTalent = 109021,
      PostTalent = 109023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "109022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "109022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["109023"] = {
      Name = "109023",
      ID = 109023,
      TalentType = 2,
      PreTalent = 109022,
      PostTalent = 109030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "109023_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "109023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["109030"] = {
      Name = "109030",
      ID = 109030,
      TalentType = 1,
      PreTalent = 109023,
      PostTalent = 109031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "109030_LOC_Name", "让历史运动"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "109030_LOC_Desc", "战斗开始时，获得 <Chara_Pink_Regular_20>^C_2^</> 层<Chara_Pink_Regular_20>【重拍】</>效果。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Mista_02.T_Chara_Icon_Mista_02"),
      ItemCost = {
        {ItemId = 1200003, Count = 20},
        {ItemId = 1200006, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["109031"] = {
      Name = "109031",
      ID = 109031,
      TalentType = 2,
      PreTalent = 109030,
      PostTalent = 109032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "109031_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "109031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["109032"] = {
      Name = "109032",
      ID = 109032,
      TalentType = 2,
      PreTalent = 109031,
      PostTalent = 109033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "109032_LOC_Name", "暴击伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "109032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击伤害</>提高<Chara_Pink_Regular_20>^C_9^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_014.T_Buff_Icon_014"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["109033"] = {
      Name = "109033",
      ID = 109033,
      TalentType = 2,
      PreTalent = 109032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "109033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "109033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["110010"] = {
      Name = "110010",
      ID = 110010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 110011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "110010_LOC_Name", "草食性的愤怒…？"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "110010_LOC_Desc", "己方队友释放绝技时，{CharName}获得 <Chara_Pink_Regular_20>^C_1^</> 层<Chara_Pink_Regular_20>【孩子气】</>。<Chara_Pink_Regular_20>【孩子气】</>达到 <Chara_Pink_Regular_20>^C_4^</>层时，<Chara_Pink_Regular_20>【宇宙大爆走】</>获得<Chara_Pink_Regular_21>【聚核】##&16</>效果：命中敌方不足<Chara_Pink_Regular_20>^C_4^</> 名时，每少命中<Chara_Pink_Regular_20>^C_1^</>名，该技能的<Chara_Pink_Regular_21>【最终伤害】##&20</>提高<Chara_Pink_Regular_20>^C_10^%</>，最多强化<Chara_Pink_Regular_20>^C_3^</>次。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Haru_01.T_Chara_Icon_Haru_01"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["110011"] = {
      Name = "110011",
      ID = 110011,
      TalentType = 2,
      PreTalent = 110010,
      PostTalent = 110012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "110011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "110011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["110012"] = {
      Name = "110012",
      ID = 110012,
      TalentType = 2,
      PreTalent = 110011,
      PostTalent = 110013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "110012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "110012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["110013"] = {
      Name = "110013",
      ID = 110013,
      TalentType = 2,
      PreTalent = 110012,
      PostTalent = 110020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "110013_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "110013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_3^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["110020"] = {
      Name = "110020",
      ID = 110020,
      TalentType = 1,
      PreTalent = 110013,
      PostTalent = 110021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "110020_LOC_Name", "太空奥德赛"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "110020_LOC_Desc", "<Chara_Pink_Regular_20>【{CharName}也是会生气的！】</>的伤害提高效果最多提高至 <Chara_Pink_Regular_20>^C_80^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Haru_02.T_Chara_Icon_Haru_02"),
      ItemCost = {
        {ItemId = 1200032, Count = 20},
        {ItemId = 1200035, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["110021"] = {
      Name = "110021",
      ID = 110021,
      TalentType = 2,
      PreTalent = 110020,
      PostTalent = 110022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "110021_LOC_Name", "信念伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "110021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>信念</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["110022"] = {
      Name = "110022",
      ID = 110022,
      TalentType = 2,
      PreTalent = 110021,
      PostTalent = 110023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "110022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "110022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["110023"] = {
      Name = "110023",
      ID = 110023,
      TalentType = 2,
      PreTalent = 110022,
      PostTalent = 110030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "110023_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "110023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["110030"] = {
      Name = "110030",
      ID = 110030,
      TalentType = 1,
      PreTalent = 110023,
      PostTalent = 110031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "110030_LOC_Name", "将宇宙随身携带"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "110030_LOC_Desc", "每层<Chara_Pink_Regular_20>【孩子气】</>使<Chara_Pink_Regular_20>【宇宙大爆走】</>造成的伤害提高 <Chara_Pink_Regular_20>^C_9^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Haru_03.T_Chara_Icon_Haru_03"),
      ItemCost = {
        {ItemId = 1200033, Count = 20},
        {ItemId = 1200036, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["110031"] = {
      Name = "110031",
      ID = 110031,
      TalentType = 2,
      PreTalent = 110030,
      PostTalent = 110032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "110031_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "110031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["110032"] = {
      Name = "110032",
      ID = 110032,
      TalentType = 2,
      PreTalent = 110031,
      PostTalent = 110033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "110032_LOC_Name", "暴击伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "110032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击伤害</>提高<Chara_Pink_Regular_20>^C_9^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_014.T_Buff_Icon_014"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["110033"] = {
      Name = "110033",
      ID = 110033,
      TalentType = 2,
      PreTalent = 110032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "110033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "110033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["111010"] = {
      Name = "111010",
      ID = 111010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 111011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "111010_LOC_Name", "无辜"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "111010_LOC_Desc", "<Chara_Pink_Regular_20>【撕裂】</>效果 <Chara_Pink_Regular_20>传染</>时，使被<Chara_Pink_Regular_20>传染</>的目标韧性值立刻减少<Chara_Pink_Regular_20>^C_1^</>点。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Jormungia_01.T_Chara_Icon_Jormungia_01"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["111011"] = {
      Name = "111011",
      ID = 111011,
      TalentType = 2,
      PreTalent = 111010,
      PostTalent = 111012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "111011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "111011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["111012"] = {
      Name = "111012",
      ID = 111012,
      TalentType = 2,
      PreTalent = 111011,
      PostTalent = 111013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "111012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "111012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["111013"] = {
      Name = "111013",
      ID = 111013,
      TalentType = 2,
      PreTalent = 111012,
      PostTalent = 111020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "111013_LOC_Name", "暴击伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "111013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击伤害</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_014.T_Buff_Icon_014"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["111020"] = {
      Name = "111020",
      ID = 111020,
      TalentType = 1,
      PreTalent = 111013,
      PostTalent = 111021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "111020_LOC_Name", "月迷彼埃罗"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "111020_LOC_Desc", "全部敌方单位都受到<Chara_Pink_Regular_20>【撕裂】</>时，己方全队获得攻击力提高。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Jormungia_02.T_Chara_Icon_Jormungia_02"),
      ItemCost = {
        {ItemId = 1200032, Count = 20},
        {ItemId = 1200035, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["111021"] = {
      Name = "111021",
      ID = 111021,
      TalentType = 2,
      PreTalent = 111020,
      PostTalent = 111022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "111021_LOC_Name", "信念伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "111021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>信念</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["111022"] = {
      Name = "111022",
      ID = 111022,
      TalentType = 2,
      PreTalent = 111021,
      PostTalent = 111023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "111022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "111022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["111023"] = {
      Name = "111023",
      ID = 111023,
      TalentType = 2,
      PreTalent = 111022,
      PostTalent = 111030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "111023_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "111023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["111030"] = {
      Name = "111030",
      ID = 111030,
      TalentType = 1,
      PreTalent = 111023,
      PostTalent = 111031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "111030_LOC_Name", "狐步舞曲"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "111030_LOC_Desc", "拥有<Chara_Pink_Regular_20>^C_2^</>层及以上<Chara_Pink_Regular_20>【撕裂】</>的单位死亡时，将<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【撕裂】</>随机传染给<Chara_Pink_Regular_20>^C_1^</>个敌方单位。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Jormungia_03.T_Chara_Icon_Jormungia_03"),
      ItemCost = {
        {ItemId = 1200033, Count = 20},
        {ItemId = 1200036, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["111031"] = {
      Name = "111031",
      ID = 111031,
      TalentType = 2,
      PreTalent = 111030,
      PostTalent = 111032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "111031_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "111031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["111032"] = {
      Name = "111032",
      ID = 111032,
      TalentType = 2,
      PreTalent = 111031,
      PostTalent = 111033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "111032_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "111032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["111033"] = {
      Name = "111033",
      ID = 111033,
      TalentType = 2,
      PreTalent = 111032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "111033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "111033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["112010"] = {
      Name = "112010",
      ID = 112010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 112011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "112010_LOC_Name", "人人都爱莫利哀"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "112010_LOC_Desc", "当精英及以上的敌方未持有<Chara_Pink_Regular_20>【注视我】</>时，{CharName}对其施加<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【注视我】</>；未持有<Chara_Pink_Regular_20>【爱上我】</>时，{CharName}对其施加<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【爱上我】</>。\n所施加的<Chara_Pink_Regular_20>【注视我】</>等级与{CharName}的特技等级一致，<Chara_Pink_Regular_20>【爱上我】</>等级与被动等级一致。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Moliere_01.T_Chara_Icon_Moliere_01"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["112011"] = {
      Name = "112011",
      ID = 112011,
      TalentType = 2,
      PreTalent = 112010,
      PostTalent = 112012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "112011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "112011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["112012"] = {
      Name = "112012",
      ID = 112012,
      TalentType = 2,
      PreTalent = 112011,
      PostTalent = 112013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "112012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "112012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["112013"] = {
      Name = "112013",
      ID = 112013,
      TalentType = 2,
      PreTalent = 112012,
      PostTalent = 112020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "112013_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "112013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_3^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["112020"] = {
      Name = "112020",
      ID = 112020,
      TalentType = 1,
      PreTalent = 112013,
      PostTalent = 112021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "112020_LOC_Name", "缓存清空与独占写入"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "112020_LOC_Desc", "{CharName}施加的<Chara_Pink_Regular_20>【注视我】</>持续时间延长<Chara_Pink_Regular_20>^C_5^</>秒。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Moliere_02.T_Chara_Icon_Moliere_02"),
      ItemCost = {
        {ItemId = 1200002, Count = 20},
        {ItemId = 1200005, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["112021"] = {
      Name = "112021",
      ID = 112021,
      TalentType = 2,
      PreTalent = 112020,
      PostTalent = 112022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "112021_LOC_Name", "热情伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "112021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>热情</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["112022"] = {
      Name = "112022",
      ID = 112022,
      TalentType = 2,
      PreTalent = 112021,
      PostTalent = 112023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "112022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "112022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["112023"] = {
      Name = "112023",
      ID = 112023,
      TalentType = 2,
      PreTalent = 112022,
      PostTalent = 112030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "112023_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "112023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["112030"] = {
      Name = "112030",
      ID = 112030,
      TalentType = 1,
      PreTalent = 112023,
      PostTalent = 112031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "112030_LOC_Name", "同步率100%！心跳劫持"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "112030_LOC_Desc", "{CharName}的<Chara_Pink_Regular_20>【爱意过载崩坏警报】</>发动合体技时，若丢弃的手牌属于队友，则为{CharName}和该队友回复<Chara_Pink_Regular_20>^C_5.4^%</>生命上限的生命值。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Moliere_03.T_Chara_Icon_Moliere_03"),
      ItemCost = {
        {ItemId = 1200003, Count = 20},
        {ItemId = 1200006, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["112031"] = {
      Name = "112031",
      ID = 112031,
      TalentType = 2,
      PreTalent = 112030,
      PostTalent = 112032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "112031_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "112031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["112032"] = {
      Name = "112032",
      ID = 112032,
      TalentType = 2,
      PreTalent = 112031,
      PostTalent = 112033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "112032_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "112032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["112033"] = {
      Name = "112033",
      ID = 112033,
      TalentType = 2,
      PreTalent = 112032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "112033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "112033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["115010"] = {
      Name = "115010",
      ID = 115010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 115011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "115010_LOC_Name", "下……下班了？"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "115010_LOC_Desc", "开启总攻时，{CharName}每拥有<Chara_Pink_Regular_20>^C_2^</>层<Chara_Pink_Regular_20>【努力】</>，则获得<Chara_Pink_Regular_20>^C_1^</>点<Chara_Pink_Regular_20>【过载】</>，单次最多获得<Chara_Pink_Regular_20>^C_4^</>点<Chara_Pink_Regular_20>【过载】</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Siro_01.T_Chara_Icon_Siro_01"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["115011"] = {
      Name = "115011",
      ID = 115011,
      TalentType = 2,
      PreTalent = 115010,
      PostTalent = 115012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "115011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "115011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["115012"] = {
      Name = "115012",
      ID = 115012,
      TalentType = 2,
      PreTalent = 115011,
      PostTalent = 115013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "115012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "115012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["115013"] = {
      Name = "115013",
      ID = 115013,
      TalentType = 2,
      PreTalent = 115012,
      PostTalent = 115020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "115013_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "115013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["115020"] = {
      Name = "115020",
      ID = 115020,
      TalentType = 1,
      PreTalent = 115013,
      PostTalent = 115021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "115020_LOC_Name", "一朵小花儿"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "115020_LOC_Desc", "{CharName}释放<Chara_Pink_Regular_20>【才不是弱者】</>后，己方全队的暴击伤害提高<Chara_Pink_Regular_20>^C_14.5^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Siro_02.T_Chara_Icon_Siro_02"),
      ItemCost = {
        {ItemId = 1200022, Count = 20},
        {ItemId = 1200025, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["115021"] = {
      Name = "115021",
      ID = 115021,
      TalentType = 2,
      PreTalent = 115020,
      PostTalent = 115022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "115021_LOC_Name", "宁静伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "115021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>宁静</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["115022"] = {
      Name = "115022",
      ID = 115022,
      TalentType = 2,
      PreTalent = 115021,
      PostTalent = 115023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "115022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "115022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["115023"] = {
      Name = "115023",
      ID = 115023,
      TalentType = 2,
      PreTalent = 115022,
      PostTalent = 115030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "115023_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "115023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["115030"] = {
      Name = "115030",
      ID = 115030,
      TalentType = 1,
      PreTalent = 115023,
      PostTalent = 115031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "115030_LOC_Name", "小小的喜剧"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "115030_LOC_Desc", "总攻期间，每点<Chara_Pink_Regular_20>【过载】</>，使己方全队的攻击力提高<Chara_Pink_Regular_20>^C_1.7^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Siro_03.T_Chara_Icon_Siro_03"),
      ItemCost = {
        {ItemId = 1200023, Count = 20},
        {ItemId = 1200026, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["115031"] = {
      Name = "115031",
      ID = 115031,
      TalentType = 2,
      PreTalent = 115030,
      PostTalent = 115032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "115031_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "115031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["115032"] = {
      Name = "115032",
      ID = 115032,
      TalentType = 2,
      PreTalent = 115031,
      PostTalent = 115033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "115032_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "115032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["115033"] = {
      Name = "115033",
      ID = 115033,
      TalentType = 2,
      PreTalent = 115032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "115033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "115033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["116010"] = {
      Name = "116010",
      ID = 116010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 116011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "116010_LOC_Name", "你的动机太社会派了"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "116010_LOC_Desc", "进入战斗后，立刻获得<Chara_Pink_Regular_20>^C_4^</>层<Chara_Pink_Regular_20>【名侦探的直觉】</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Rico_01.T_Chara_Icon_Rico_01"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["116011"] = {
      Name = "116011",
      ID = 116011,
      TalentType = 2,
      PreTalent = 116010,
      PostTalent = 116012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "116011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "116011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["116012"] = {
      Name = "116012",
      ID = 116012,
      TalentType = 2,
      PreTalent = 116011,
      PostTalent = 116013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "116012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "116012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["116013"] = {
      Name = "116013",
      ID = 116013,
      TalentType = 2,
      PreTalent = 116012,
      PostTalent = 116020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "116013_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "116013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_3^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["116020"] = {
      Name = "116020",
      ID = 116020,
      TalentType = 1,
      PreTalent = 116013,
      PostTalent = 116021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "116020_LOC_Name", "解体诸因"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "116020_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Rico_02.T_Chara_Icon_Rico_02"),
      ItemCost = {
        {ItemId = 1200022, Count = 20},
        {ItemId = 1200025, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["116021"] = {
      Name = "116021",
      ID = 116021,
      TalentType = 2,
      PreTalent = 116020,
      PostTalent = 116022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "116021_LOC_Name", "宁静伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "116021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>宁静</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["116022"] = {
      Name = "116022",
      ID = 116022,
      TalentType = 2,
      PreTalent = 116021,
      PostTalent = 116023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "116022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "116022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["116023"] = {
      Name = "116023",
      ID = 116023,
      TalentType = 2,
      PreTalent = 116022,
      PostTalent = 116030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "116023_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "116023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["116030"] = {
      Name = "116030",
      ID = 116030,
      TalentType = 1,
      PreTalent = 116023,
      PostTalent = 116031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "116030_LOC_Name", "虚构的证明"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "116030_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Rico_03.T_Chara_Icon_Rico_03"),
      ItemCost = {
        {ItemId = 1200023, Count = 20},
        {ItemId = 1200026, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["116031"] = {
      Name = "116031",
      ID = 116031,
      TalentType = 2,
      PreTalent = 116030,
      PostTalent = 116032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "116031_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "116031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["116032"] = {
      Name = "116032",
      ID = 116032,
      TalentType = 2,
      PreTalent = 116031,
      PostTalent = 116033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "116032_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "116032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["116033"] = {
      Name = "116033",
      ID = 116033,
      TalentType = 2,
      PreTalent = 116032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "116033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "116033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["117010"] = {
      Name = "117010",
      ID = 117010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 117011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "117010_LOC_Name", "永恒的金带"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "117010_LOC_Desc", "总攻期间，己方队友的特技也能触发<Chara_Pink_Regular_20>黄金时代的回响</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Hakurei_01.T_Chara_Icon_Hakurei_01"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["117011"] = {
      Name = "117011",
      ID = 117011,
      TalentType = 2,
      PreTalent = 117010,
      PostTalent = 117012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "117011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "117011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["117012"] = {
      Name = "117012",
      ID = 117012,
      TalentType = 2,
      PreTalent = 117011,
      PostTalent = 117013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "117012_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "117012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["117013"] = {
      Name = "117013",
      ID = 117013,
      TalentType = 2,
      PreTalent = 117012,
      PostTalent = 117020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "117013_LOC_Name", "信念伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "117013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>信念</>属性伤害提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["117020"] = {
      Name = "117020",
      ID = 117020,
      TalentType = 1,
      PreTalent = 117013,
      PostTalent = 117021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "117020_LOC_Name", "非此尘世所有"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "117020_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Hakurei_02.T_Chara_Icon_Hakurei_02"),
      ItemCost = {
        {ItemId = 1200032, Count = 20},
        {ItemId = 1200035, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["117021"] = {
      Name = "117021",
      ID = 117021,
      TalentType = 2,
      PreTalent = 117020,
      PostTalent = 117022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "117021_LOC_Name", "信念伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "117021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>信念</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["117022"] = {
      Name = "117022",
      ID = 117022,
      TalentType = 2,
      PreTalent = 117021,
      PostTalent = 117023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "117022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "117022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["117023"] = {
      Name = "117023",
      ID = 117023,
      TalentType = 2,
      PreTalent = 117022,
      PostTalent = 117030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "117023_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "117023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["117030"] = {
      Name = "117030",
      ID = 117030,
      TalentType = 1,
      PreTalent = 117023,
      PostTalent = 117031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "117030_LOC_Name", "迈向明日的世界"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "117030_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Hakurei_03.T_Chara_Icon_Hakurei_03"),
      ItemCost = {
        {ItemId = 1200033, Count = 20},
        {ItemId = 1200036, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["117031"] = {
      Name = "117031",
      ID = 117031,
      TalentType = 2,
      PreTalent = 117030,
      PostTalent = 117032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "117031_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "117031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["117032"] = {
      Name = "117032",
      ID = 117032,
      TalentType = 2,
      PreTalent = 117031,
      PostTalent = 117033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "117032_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "117032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["117033"] = {
      Name = "117033",
      ID = 117033,
      TalentType = 2,
      PreTalent = 117032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "117033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "117033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["118010"] = {
      Name = "118010",
      ID = 118010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 118011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "118010_LOC_Name", ""),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "118010_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_92.T_Buff_Icon_92"),
      ItemCost = {
        {ItemId = 1040005, Count = 5},
        {ItemId = 1040015, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 5000}
      }
    },
    ["118011"] = {
      Name = "118011",
      ID = 118011,
      TalentType = 2,
      PreTalent = 118010,
      PostTalent = 118012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "118011_LOC_Name", ""),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "118011_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1040004, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 1000}
      }
    },
    ["118012"] = {
      Name = "118012",
      ID = 118012,
      TalentType = 2,
      PreTalent = 118011,
      PostTalent = 118013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "118012_LOC_Name", ""),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "118012_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1040004, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 2000}
      }
    },
    ["118013"] = {
      Name = "118013",
      ID = 118013,
      TalentType = 2,
      PreTalent = 118012,
      PostTalent = 118020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "118013_LOC_Name", ""),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "118013_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1040004, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 3000}
      }
    },
    ["118020"] = {
      Name = "118020",
      ID = 118020,
      TalentType = 1,
      PreTalent = 118013,
      PostTalent = 118021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "118020_LOC_Name", ""),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "118020_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_98.T_Buff_Icon_98"),
      ItemCost = {
        {ItemId = 1040005, Count = 5},
        {ItemId = 1040015, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 5000}
      }
    },
    ["118021"] = {
      Name = "118021",
      ID = 118021,
      TalentType = 2,
      PreTalent = 118020,
      PostTalent = 118022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "118021_LOC_Name", ""),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "118021_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1040004, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 1000}
      }
    },
    ["118022"] = {
      Name = "118022",
      ID = 118022,
      TalentType = 2,
      PreTalent = 118021,
      PostTalent = 118023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "118022_LOC_Name", ""),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "118022_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1040004, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 2000}
      }
    },
    ["118023"] = {
      Name = "118023",
      ID = 118023,
      TalentType = 2,
      PreTalent = 118022,
      PostTalent = 118030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "118023_LOC_Name", ""),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "118023_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1040004, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 3000}
      }
    },
    ["118030"] = {
      Name = "118030",
      ID = 118030,
      TalentType = 1,
      PreTalent = 118023,
      PostTalent = 118031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "118030_LOC_Name", ""),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "118030_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_79.T_Buff_Icon_79"),
      ItemCost = {
        {ItemId = 1040005, Count = 5},
        {ItemId = 1040015, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 5000}
      }
    },
    ["118031"] = {
      Name = "118031",
      ID = 118031,
      TalentType = 2,
      PreTalent = 118030,
      PostTalent = 118032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "118031_LOC_Name", ""),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "118031_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1040004, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 1000}
      }
    },
    ["118032"] = {
      Name = "118032",
      ID = 118032,
      TalentType = 2,
      PreTalent = 118031,
      PostTalent = 118033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "118032_LOC_Name", ""),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "118032_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1040004, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 2000}
      }
    },
    ["118033"] = {
      Name = "118033",
      ID = 118033,
      TalentType = 2,
      PreTalent = 118032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "118033_LOC_Name", ""),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "118033_LOC_Desc", ""),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1040004, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 3000}
      }
    },
    ["119010"] = {
      Name = "119010",
      ID = 119010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 119011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "119010_LOC_Name", "恐惧死亡的瞬间"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "119010_LOC_Desc", "拥有<Chara_Pink_Regular_20>【梦境】</>的队友在释放特技或绝技时，会获得基于{CharName}最大体力值的治疗效果。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Ruci_01.T_Chara_Icon_Ruci_01"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["119011"] = {
      Name = "119011",
      ID = 119011,
      TalentType = 2,
      PreTalent = 119010,
      PostTalent = 119012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "119011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "119011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["119012"] = {
      Name = "119012",
      ID = 119012,
      TalentType = 2,
      PreTalent = 119011,
      PostTalent = 119013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "119012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "119012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["119013"] = {
      Name = "119013",
      ID = 119013,
      TalentType = 2,
      PreTalent = 119012,
      PostTalent = 119020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "119013_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "119013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["119020"] = {
      Name = "119020",
      ID = 119020,
      TalentType = 1,
      PreTalent = 119013,
      PostTalent = 119021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "119020_LOC_Name", "噩梦罗织"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "119020_LOC_Desc", "我方全队<Chara_Pink_Regular_20>【梦境】</>消失时，立刻获得基于{CharName}最大体力值的治疗效果。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Ruci_02.T_Chara_Icon_Ruci_02"),
      ItemCost = {
        {ItemId = 1200002, Count = 20},
        {ItemId = 1200005, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["119021"] = {
      Name = "119021",
      ID = 119021,
      TalentType = 2,
      PreTalent = 119020,
      PostTalent = 119022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "119021_LOC_Name", "热情伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "119021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>热情</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["119022"] = {
      Name = "119022",
      ID = 119022,
      TalentType = 2,
      PreTalent = 119021,
      PostTalent = 119023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "119022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "119022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["119023"] = {
      Name = "119023",
      ID = 119023,
      TalentType = 2,
      PreTalent = 119022,
      PostTalent = 119030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "119023_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "119023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["119030"] = {
      Name = "119030",
      ID = 119030,
      TalentType = 1,
      PreTalent = 119023,
      PostTalent = 119031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "119030_LOC_Name", "一千个蝴蝶的骸骨"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "119030_LOC_Desc", "除自身外的任意队员每损失<Chara_Pink_Regular_20>^C_10^%</>生命值，{CharName}提高一次本场战斗内护盾效率，有最大提高上限。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Ruci_03.T_Chara_Icon_Ruci_03"),
      ItemCost = {
        {ItemId = 1200003, Count = 20},
        {ItemId = 1200006, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["119031"] = {
      Name = "119031",
      ID = 119031,
      TalentType = 2,
      PreTalent = 119030,
      PostTalent = 119032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "119031_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "119031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["119032"] = {
      Name = "119032",
      ID = 119032,
      TalentType = 2,
      PreTalent = 119031,
      PostTalent = 119033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "119032_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "119032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["119033"] = {
      Name = "119033",
      ID = 119033,
      TalentType = 2,
      PreTalent = 119032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "119033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "119033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["120010"] = {
      Name = "120010",
      ID = 120010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 120011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "120010_LOC_Name", "服务升级"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "120010_LOC_Desc", "当有队友的生命值低于<Chara_Pink_Regular_20>^C_50^%</>时，{CharName}会获得一次不消耗能量释放特技的机会，每<Chara_Pink_Regular_20>^C_35^</>秒可生效<Chara_Pink_Regular_20>^C_1^</>次。若触发此效果时，手牌中没有{CharName}的特技，则立刻将{CharName}的特技置于牌堆顶端。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Mehaya_01.T_Chara_Icon_Mehaya_01"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["120011"] = {
      Name = "120011",
      ID = 120011,
      TalentType = 2,
      PreTalent = 120010,
      PostTalent = 120012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "120011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "120011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["120012"] = {
      Name = "120012",
      ID = 120012,
      TalentType = 2,
      PreTalent = 120011,
      PostTalent = 120013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "120012_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "120012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["120013"] = {
      Name = "120013",
      ID = 120013,
      TalentType = 2,
      PreTalent = 120012,
      PostTalent = 120020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "120013_LOC_Name", "护盾效率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "120013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>护盾效率</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_118.T_Buff_Icon_118"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["120020"] = {
      Name = "120020",
      ID = 120020,
      TalentType = 1,
      PreTalent = 120013,
      PostTalent = 120021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "120020_LOC_Name", "具身智能"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "120020_LOC_Desc", "当{CharName}特技与绝技施加的护盾受到损伤时，持续时间会延长<Chara_Pink_Regular_20>^C_5^</>秒，延长后的时间不会超过护盾的最大持续时间。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Mehaya_02.T_Chara_Icon_Mehaya_02"),
      ItemCost = {
        {ItemId = 1200022, Count = 20},
        {ItemId = 1200025, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["120021"] = {
      Name = "120021",
      ID = 120021,
      TalentType = 2,
      PreTalent = 120020,
      PostTalent = 120022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "120021_LOC_Name", "宁静伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "120021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>宁静</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["120022"] = {
      Name = "120022",
      ID = 120022,
      TalentType = 2,
      PreTalent = 120021,
      PostTalent = 120023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "120022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "120022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["120023"] = {
      Name = "120023",
      ID = 120023,
      TalentType = 2,
      PreTalent = 120022,
      PostTalent = 120030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "120023_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "120023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["120030"] = {
      Name = "120030",
      ID = 120030,
      TalentType = 1,
      PreTalent = 120023,
      PostTalent = 120031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "120030_LOC_Name", "战术同步协议"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "120030_LOC_Desc", "天赋<Chara_Pink_Regular_20>【服务升级】</>的生效阈值提高为<Chara_Pink_Regular_20>^C_70^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Mehaya_03.T_Chara_Icon_Mehaya_03"),
      ItemCost = {
        {ItemId = 1200023, Count = 20},
        {ItemId = 1200026, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["120031"] = {
      Name = "120031",
      ID = 120031,
      TalentType = 2,
      PreTalent = 120030,
      PostTalent = 120032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "120031_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "120031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["120032"] = {
      Name = "120032",
      ID = 120032,
      TalentType = 2,
      PreTalent = 120031,
      PostTalent = 120033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "120032_LOC_Name", "护盾效率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "120032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>护盾效率</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_118.T_Buff_Icon_118"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["120033"] = {
      Name = "120033",
      ID = 120033,
      TalentType = 2,
      PreTalent = 120032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "120033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "120033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["121010"] = {
      Name = "121010",
      ID = 121010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 121011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "121010_LOC_Name", "风向判别"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "121010_LOC_Desc", "手牌中同时存在<Chara_Pink_Regular_20>^C_3^</>张<Chara_Pink_Regular_20>【爆裂弹】</>时，移除<Chara_Pink_Regular_20>^C_2^</>张<Chara_Pink_Regular_20>【爆裂弹】</>，并将<Chara_Pink_Regular_20>^C_1^</>张<Chara_Pink_Regular_21>【爆裂弹+】##&22</>置入牌库顶。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_046.T_Buff_Icon_046"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["121011"] = {
      Name = "121011",
      ID = 121011,
      TalentType = 2,
      PreTalent = 121010,
      PostTalent = 121012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "121011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "121011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["121012"] = {
      Name = "121012",
      ID = 121012,
      TalentType = 2,
      PreTalent = 121011,
      PostTalent = 121013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "121012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "121012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["121013"] = {
      Name = "121013",
      ID = 121013,
      TalentType = 2,
      PreTalent = 121012,
      PostTalent = 121020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "121013_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "121013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_3^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["121020"] = {
      Name = "121020",
      ID = 121020,
      TalentType = 1,
      PreTalent = 121013,
      PostTalent = 121021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "121020_LOC_Name", "卡宾枪手"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "121020_LOC_Desc", "进入战斗时，{CharName}获得<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【装填】</>效果。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_045.T_Buff_Icon_045"),
      ItemCost = {
        {ItemId = 1200032, Count = 20},
        {ItemId = 1200035, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["121021"] = {
      Name = "121021",
      ID = 121021,
      TalentType = 2,
      PreTalent = 121020,
      PostTalent = 121022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "121021_LOC_Name", "信念伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "121021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>信念</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["121022"] = {
      Name = "121022",
      ID = 121022,
      TalentType = 2,
      PreTalent = 121021,
      PostTalent = 121023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "121022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "121022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["121023"] = {
      Name = "121023",
      ID = 121023,
      TalentType = 2,
      PreTalent = 121022,
      PostTalent = 121030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "121023_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "121023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["121030"] = {
      Name = "121030",
      ID = 121030,
      TalentType = 1,
      PreTalent = 121023,
      PostTalent = 121031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "121030_LOC_Name", "黄金原野"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "121030_LOC_Desc", "有精英及以上敌方进入破韧状态时，{CharName}造成的伤害提高<Chara_Pink_Regular_20>^C_11.5^%</>，持续<Chara_Pink_Regular_20>^C_20^</>秒。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_052.T_Buff_Icon_052"),
      ItemCost = {
        {ItemId = 1200033, Count = 20},
        {ItemId = 1200036, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["121031"] = {
      Name = "121031",
      ID = 121031,
      TalentType = 2,
      PreTalent = 121030,
      PostTalent = 121032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "121031_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "121031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["121032"] = {
      Name = "121032",
      ID = 121032,
      TalentType = 2,
      PreTalent = 121031,
      PostTalent = 121033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "121032_LOC_Name", "暴击伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "121032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击伤害</>提高<Chara_Pink_Regular_20>^C_9^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_014.T_Buff_Icon_014"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["121033"] = {
      Name = "121033",
      ID = 121033,
      TalentType = 2,
      PreTalent = 121032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "121033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "121033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["122010"] = {
      Name = "122010",
      ID = 122010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 122011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "122010_LOC_Name", "说你呢"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "122010_LOC_Desc", "{CharName}对拥有<Chara_Pink_Regular_20>【星蚀】</>的目标造成伤害时，无视目标<Chara_Pink_Regular_20>^C_x^%</>防御力。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_046.T_Buff_Icon_046"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["122011"] = {
      Name = "122011",
      ID = 122011,
      TalentType = 2,
      PreTalent = 122010,
      PostTalent = 122012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "122011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "122011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["122012"] = {
      Name = "122012",
      ID = 122012,
      TalentType = 2,
      PreTalent = 122011,
      PostTalent = 122013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "122012_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "122012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["122013"] = {
      Name = "122013",
      ID = 122013,
      TalentType = 2,
      PreTalent = 122012,
      PostTalent = 122020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "122013_LOC_Name", "治疗效率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "122013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>治疗效率</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_005.T_Buff_Icon_005"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["122020"] = {
      Name = "122020",
      ID = 122020,
      TalentType = 1,
      PreTalent = 122013,
      PostTalent = 122021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "122020_LOC_Name", "大力出奇迹"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "122020_LOC_Desc", "每次触发追击，自身攻击力提高<Chara_Pink_Regular_20>^C_x^%</>，最大提高至<Chara_Pink_Regular_20>^C_x^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_045.T_Buff_Icon_045"),
      ItemCost = {
        {ItemId = 1200032, Count = 20},
        {ItemId = 1200035, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["122021"] = {
      Name = "122021",
      ID = 122021,
      TalentType = 2,
      PreTalent = 122020,
      PostTalent = 122022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "122021_LOC_Name", "信念伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "122021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>信念</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["122022"] = {
      Name = "122022",
      ID = 122022,
      TalentType = 2,
      PreTalent = 122021,
      PostTalent = 122023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "122022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "122022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["122023"] = {
      Name = "122023",
      ID = 122023,
      TalentType = 2,
      PreTalent = 122022,
      PostTalent = 122030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "122023_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "122023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["122030"] = {
      Name = "122030",
      ID = 122030,
      TalentType = 1,
      PreTalent = 122023,
      PostTalent = 122031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "122030_LOC_Name", "千冬天赋三"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "122030_LOC_Desc", "敌方目标进入战斗时，{CharName}对其添加<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【星蚀】</>。每个波次开始时，对<Chara_Pink_Regular_20>^C_1^</>个随机单位添加<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【星蚀】</>，优先精英以上目标。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_052.T_Buff_Icon_052"),
      ItemCost = {
        {ItemId = 1200033, Count = 20},
        {ItemId = 1200036, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["122031"] = {
      Name = "122031",
      ID = 122031,
      TalentType = 2,
      PreTalent = 122030,
      PostTalent = 122032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "122031_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "122031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["122032"] = {
      Name = "122032",
      ID = 122032,
      TalentType = 2,
      PreTalent = 122031,
      PostTalent = 122033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "122032_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "122032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["122033"] = {
      Name = "122033",
      ID = 122033,
      TalentType = 2,
      PreTalent = 122032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "122033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "122033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["123010"] = {
      Name = "123010",
      ID = 123010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 123011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "123010_LOC_Name", "一气通贯"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "123010_LOC_Desc", "敌方目标获得来自队友的减益效果时，每一层有<Chara_Pink_Regular_20>^C_35^%</>概率使目标身上<Chara_Pink_Regular_20>【海底捞月】</>的剩余时间延长<Chara_Pink_Regular_20>^C_2^</>秒。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Yang_01.T_Chara_Icon_Yang_01"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["123011"] = {
      Name = "123011",
      ID = 123011,
      TalentType = 2,
      PreTalent = 123010,
      PostTalent = 123012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "123011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "123011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["123012"] = {
      Name = "123012",
      ID = 123012,
      TalentType = 2,
      PreTalent = 123011,
      PostTalent = 123013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "123012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "123012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["123013"] = {
      Name = "123013",
      ID = 123013,
      TalentType = 2,
      PreTalent = 123012,
      PostTalent = 123020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "123013_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "123013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_3^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["123020"] = {
      Name = "123020",
      ID = 123020,
      TalentType = 1,
      PreTalent = 123013,
      PostTalent = 123021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "123020_LOC_Name", "不为而成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "123020_LOC_Desc", "<Chara_Pink_Regular_20>【海底捞月】</>提供的持续伤害结算速度提高<Chara_Pink_Regular_20>^C_21.4^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Yang_02.T_Chara_Icon_Yang_02"),
      ItemCost = {
        {ItemId = 1200022, Count = 20},
        {ItemId = 1200025, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["123021"] = {
      Name = "123021",
      ID = 123021,
      TalentType = 2,
      PreTalent = 123020,
      PostTalent = 123022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "123021_LOC_Name", "宁静伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "123021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>宁静</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["123022"] = {
      Name = "123022",
      ID = 123022,
      TalentType = 2,
      PreTalent = 123021,
      PostTalent = 123023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "123022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "123022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["123023"] = {
      Name = "123023",
      ID = 123023,
      TalentType = 2,
      PreTalent = 123022,
      PostTalent = 123030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "123023_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "123023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["123030"] = {
      Name = "123030",
      ID = 123030,
      TalentType = 1,
      PreTalent = 123023,
      PostTalent = 123031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "123030_LOC_Name", "大成若缺"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "123030_LOC_Desc", "<Chara_Pink_Regular_20>【一气通贯】</>延长持续伤害剩余时间的效果，生效概率提高至<Chara_Pink_Regular_20>^C_55^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Yang_03.T_Chara_Icon_Yang_03"),
      ItemCost = {
        {ItemId = 1200023, Count = 20},
        {ItemId = 1200026, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["123031"] = {
      Name = "123031",
      ID = 123031,
      TalentType = 2,
      PreTalent = 123030,
      PostTalent = 123032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "123031_LOC_Name", "持续伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "123031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>持续伤害</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_120.T_Buff_Icon_120"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["123032"] = {
      Name = "123032",
      ID = 123032,
      TalentType = 2,
      PreTalent = 123031,
      PostTalent = 123033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "123032_LOC_Name", "暴击伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "123032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击伤害</>提高<Chara_Pink_Regular_20>^C_9^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_014.T_Buff_Icon_014"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["123033"] = {
      Name = "123033",
      ID = 123033,
      TalentType = 2,
      PreTalent = 123032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "123033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "123033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["124010"] = {
      Name = "124010",
      ID = 124010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 124011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "124010_LOC_Name", "太阳底下无新事"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "124010_LOC_Desc", "进入<Chara_Pink_Regular_20>【吟唱】</>时，对场上所有热情属性的敌方单位造成<Chara_Pink_Regular_20>^C_155.5^%</>攻击力的伤害，并削减<Chara_Pink_Regular_20>^C_2^</>点韧性。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Riyuko_01.T_Chara_Icon_Riyuko_01"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["124011"] = {
      Name = "124011",
      ID = 124011,
      TalentType = 2,
      PreTalent = 124010,
      PostTalent = 124012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "124011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "124011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["124012"] = {
      Name = "124012",
      ID = 124012,
      TalentType = 2,
      PreTalent = 124011,
      PostTalent = 124013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "124012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "124012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["124013"] = {
      Name = "124013",
      ID = 124013,
      TalentType = 2,
      PreTalent = 124012,
      PostTalent = 124020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "124013_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "124013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_3^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200002, Count = 5},
        {ItemId = 1200005, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["124020"] = {
      Name = "124020",
      ID = 124020,
      TalentType = 1,
      PreTalent = 124013,
      PostTalent = 124021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "124020_LOC_Name", "新闻学魅力时刻"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "124020_LOC_Desc", "<Chara_Pink_Regular_20>【曝光时刻】</>为队友提供的伤害提高和克制伤害提高效果各额外提高<Chara_Pink_Regular_20>^C_10.2^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Riyuko_02.T_Chara_Icon_Riyuko_02"),
      ItemCost = {
        {ItemId = 1200002, Count = 20},
        {ItemId = 1200005, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["124021"] = {
      Name = "124021",
      ID = 124021,
      TalentType = 2,
      PreTalent = 124020,
      PostTalent = 124022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "124021_LOC_Name", "热情伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "124021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>热情</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["124022"] = {
      Name = "124022",
      ID = 124022,
      TalentType = 2,
      PreTalent = 124021,
      PostTalent = 124023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "124022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "124022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["124023"] = {
      Name = "124023",
      ID = 124023,
      TalentType = 2,
      PreTalent = 124022,
      PostTalent = 124030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "124023_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "124023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200002, Count = 10},
        {ItemId = 1200005, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["124030"] = {
      Name = "124030",
      ID = 124030,
      TalentType = 1,
      PreTalent = 124023,
      PostTalent = 124031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "124030_LOC_Name", "媒介即烧烤！ "),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "124030_LOC_Desc", "进入<Chara_Pink_Regular_20>【吟唱】</>时，自身额外获得<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【曝光时刻】</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Riyuko_03.T_Chara_Icon_Riyuko_03"),
      ItemCost = {
        {ItemId = 1200003, Count = 20},
        {ItemId = 1200006, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["124031"] = {
      Name = "124031",
      ID = 124031,
      TalentType = 2,
      PreTalent = 124030,
      PostTalent = 124032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "124031_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "124031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["124032"] = {
      Name = "124032",
      ID = 124032,
      TalentType = 2,
      PreTalent = 124031,
      PostTalent = 124033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "124032_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "124032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["124033"] = {
      Name = "124033",
      ID = 124033,
      TalentType = 2,
      PreTalent = 124032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "124033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "124033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200003, Count = 10},
        {ItemId = 1200006, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["125010"] = {
      Name = "125010",
      ID = 125010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 125011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "125010_LOC_Name", "可读性优化"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "125010_LOC_Desc", "当有敌方单位进入破韧状态时，控制辅助机器人立即对其发动一次不消耗能量的<Chara_Pink_Regular_20>【骇入攻击】</>，本次攻击造成的伤害提高<Chara_Pink_Regular_20>^C_135^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Lucinia_01.T_Chara_Icon_Lucinia_01"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["125011"] = {
      Name = "125011",
      ID = 125011,
      TalentType = 2,
      PreTalent = 125010,
      PostTalent = 125012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "125011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "125011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["125012"] = {
      Name = "125012",
      ID = 125012,
      TalentType = 2,
      PreTalent = 125011,
      PostTalent = 125013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "125012_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "125012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["125013"] = {
      Name = "125013",
      ID = 125013,
      TalentType = 2,
      PreTalent = 125012,
      PostTalent = 125020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "125013_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "125013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_3^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200022, Count = 5},
        {ItemId = 1200025, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["125020"] = {
      Name = "125020",
      ID = 125020,
      TalentType = 1,
      PreTalent = 125013,
      PostTalent = 125021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "125020_LOC_Name", "系统补完计划"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "125020_LOC_Desc", "战斗开始时，{CharName}获得的<Chara_Pink_Regular_20>【BUG】</>降低<Chara_Pink_Regular_20>^C_5^</>点。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Lucinia_03.T_Chara_Icon_Lucinia_03"),
      ItemCost = {
        {ItemId = 1200022, Count = 20},
        {ItemId = 1200025, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["125021"] = {
      Name = "125021",
      ID = 125021,
      TalentType = 2,
      PreTalent = 125020,
      PostTalent = 125022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "125021_LOC_Name", "宁静伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "125021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>宁静</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["125022"] = {
      Name = "125022",
      ID = 125022,
      TalentType = 2,
      PreTalent = 125021,
      PostTalent = 125023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "125022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "125022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["125023"] = {
      Name = "125023",
      ID = 125023,
      TalentType = 2,
      PreTalent = 125022,
      PostTalent = 125030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "125023_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "125023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200022, Count = 10},
        {ItemId = 1200025, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["125030"] = {
      Name = "125030",
      ID = 125030,
      TalentType = 1,
      PreTalent = 125023,
      PostTalent = 125031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "125030_LOC_Name", "同步完毕"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "125030_LOC_Desc", "敌方单位进入破韧状态时，{CharName}额外降低<Chara_Pink_Regular_20>^C_1^</>点<Chara_Pink_Regular_20>【BUG】</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_Lucinia_02.T_Chara_Icon_Lucinia_02"),
      ItemCost = {
        {ItemId = 1200023, Count = 20},
        {ItemId = 1200026, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["125031"] = {
      Name = "125031",
      ID = 125031,
      TalentType = 2,
      PreTalent = 125030,
      PostTalent = 125032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "125031_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "125031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["125032"] = {
      Name = "125032",
      ID = 125032,
      TalentType = 2,
      PreTalent = 125031,
      PostTalent = 125033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "125032_LOC_Name", "暴击伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "125032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击伤害</>提高<Chara_Pink_Regular_20>^C_9^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_014.T_Buff_Icon_014"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["125033"] = {
      Name = "125033",
      ID = 125033,
      TalentType = 2,
      PreTalent = 125032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "125033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "125033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200023, Count = 10},
        {ItemId = 1200026, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["126010"] = {
      Name = "126010",
      ID = 126010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 126011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "126010_LOC_Name", "行奇迹者"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "126010_LOC_Desc", "技能会同时治疗我方体力值最低友方。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_SeiAsama_01.T_Chara_Icon_SeiAsama_01"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["126011"] = {
      Name = "126011",
      ID = 126011,
      TalentType = 2,
      PreTalent = 126010,
      PostTalent = 126012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "126011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "126011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["126012"] = {
      Name = "126012",
      ID = 126012,
      TalentType = 2,
      PreTalent = 126011,
      PostTalent = 126013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "126012_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "126012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["126013"] = {
      Name = "126013",
      ID = 126013,
      TalentType = 2,
      PreTalent = 126012,
      PostTalent = 126020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "126013_LOC_Name", "治疗效率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "126013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>治疗效率</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_005.T_Buff_Icon_005"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["126020"] = {
      Name = "126020",
      ID = 126020,
      TalentType = 1,
      PreTalent = 126013,
      PostTalent = 126021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "126020_LOC_Name", "娜娜技能天赋20"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "126020_LOC_Desc", "<Chara_Pink_Regular_20>【本台记者，在台风中！】</>升至<Chara_Pink_Regular_20>^C_3^</>级后，己方全队额外提升暴击率。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_SeiAsama_02.T_Chara_Icon_SeiAsama_02"),
      ItemCost = {
        {ItemId = 1200032, Count = 20},
        {ItemId = 1200035, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["126021"] = {
      Name = "126021",
      ID = 126021,
      TalentType = 2,
      PreTalent = 126020,
      PostTalent = 126022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "126021_LOC_Name", "信念伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "126021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>信念</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["126022"] = {
      Name = "126022",
      ID = 126022,
      TalentType = 2,
      PreTalent = 126021,
      PostTalent = 126023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "126022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "126022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["126023"] = {
      Name = "126023",
      ID = 126023,
      TalentType = 2,
      PreTalent = 126022,
      PostTalent = 126030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "126023_LOC_Name", "暴击率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "126023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>暴击率</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["126030"] = {
      Name = "126030",
      ID = 126030,
      TalentType = 1,
      PreTalent = 126023,
      PostTalent = 126031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "126030_LOC_Name", "娜娜技能天赋30"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "126030_LOC_Desc", "{CharName}的生命值低于<Chara_Pink_Regular_20>^C_40^%</>时，受到的伤害降低。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Chara_Icon/T_Chara_Icon_SeiAsama_03.T_Chara_Icon_SeiAsama_03"),
      ItemCost = {
        {ItemId = 1200033, Count = 20},
        {ItemId = 1200036, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["126031"] = {
      Name = "126031",
      ID = 126031,
      TalentType = 2,
      PreTalent = 126030,
      PostTalent = 126032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "126031_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "126031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["126032"] = {
      Name = "126032",
      ID = 126032,
      TalentType = 2,
      PreTalent = 126031,
      PostTalent = 126033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "126032_LOC_Name", "攻击力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "126032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>攻击力</>提高<Chara_Pink_Regular_20>^C_1^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_002.T_Buff_Icon_002"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["126033"] = {
      Name = "126033",
      ID = 126033,
      TalentType = 2,
      PreTalent = 126032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "126033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "126033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_015.T_Buff_Icon_015"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["127010"] = {
      Name = "127010",
      ID = 127010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 127011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "127010_LOC_Name", "漫随流水"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "127010_LOC_Desc", "{CharName}获得过量治疗时，多余的治疗量将被存储。储存的治疗量最多不超过自身最大体力值的<Chara_Pink_Regular_20>^C_20^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_046.T_Buff_Icon_046"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["127011"] = {
      Name = "127011",
      ID = 127011,
      TalentType = 2,
      PreTalent = 127010,
      PostTalent = 127012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "127011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "127011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["127012"] = {
      Name = "127012",
      ID = 127012,
      TalentType = 2,
      PreTalent = 127011,
      PostTalent = 127013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "127012_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "127012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["127013"] = {
      Name = "127013",
      ID = 127013,
      TalentType = 2,
      PreTalent = 127012,
      PostTalent = 127020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "127013_LOC_Name", "治疗效率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "127013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>治疗效率</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_005.T_Buff_Icon_005"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["127020"] = {
      Name = "127020",
      ID = 127020,
      TalentType = 1,
      PreTalent = 127013,
      PostTalent = 127021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "127020_LOC_Name", "无根之雨"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "127020_LOC_Desc", "{CharName}自身生命值低于<Chara_Pink_Regular_20>^C_50^%</>时，自身获得的治疗量提高<Chara_Pink_Regular_20>^C_21.4^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_045.T_Buff_Icon_045"),
      ItemCost = {
        {ItemId = 1200032, Count = 20},
        {ItemId = 1200035, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["127021"] = {
      Name = "127021",
      ID = 127021,
      TalentType = 2,
      PreTalent = 127020,
      PostTalent = 127022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "127021_LOC_Name", "信念伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "127021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>信念</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["127022"] = {
      Name = "127022",
      ID = 127022,
      TalentType = 2,
      PreTalent = 127021,
      PostTalent = 127023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "127022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "127022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["127023"] = {
      Name = "127023",
      ID = 127023,
      TalentType = 2,
      PreTalent = 127022,
      PostTalent = 127030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "127023_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "127023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["127030"] = {
      Name = "127030",
      ID = 127030,
      TalentType = 1,
      PreTalent = 127023,
      PostTalent = 127031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "127030_LOC_Name", "浪潮永不复焉"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "127030_LOC_Desc", "{CharName}自身可存储的治疗量额外提高至<Chara_Pink_Regular_20>^C_40^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_052.T_Buff_Icon_052"),
      ItemCost = {
        {ItemId = 1200033, Count = 20},
        {ItemId = 1200036, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["127031"] = {
      Name = "127031",
      ID = 127031,
      TalentType = 2,
      PreTalent = 127030,
      PostTalent = 127032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "127031_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "127031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["127032"] = {
      Name = "127032",
      ID = 127032,
      TalentType = 2,
      PreTalent = 127031,
      PostTalent = 127033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "127032_LOC_Name", "治疗效率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "127032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>治疗效率</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_005.T_Buff_Icon_005"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["127033"] = {
      Name = "127033",
      ID = 127033,
      TalentType = 2,
      PreTalent = 127032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "127033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "127033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["128010"] = {
      Name = "128010",
      ID = 128010,
      TalentType = 1,
      PreTalent = 0,
      PostTalent = 128011,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "128010_LOC_Name", "漫随流水"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "128010_LOC_Desc", "{CharName}攻击拥有减益效果的单位时，额外无视其防御力。\n每层减益效果无视其<Chara_Pink_Regular_20>^C_1^%</>。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_046.T_Buff_Icon_046"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 70400}
      }
    },
    ["128011"] = {
      Name = "128011",
      ID = 128011,
      TalentType = 2,
      PreTalent = 128010,
      PostTalent = 128012,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "128011_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "128011_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["128012"] = {
      Name = "128012",
      ID = 128012,
      TalentType = 2,
      PreTalent = 128011,
      PostTalent = 128013,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "128012_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "128012_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["128013"] = {
      Name = "128013",
      ID = 128013,
      TalentType = 2,
      PreTalent = 128012,
      PostTalent = 128020,
      LimitFavLevel = 2,
      LimitLevel = 20,
      LOC_Name = FLocText("CharacterTalentCfgClient", "128013_LOC_Name", "治疗效率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "128013_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>治疗效率</>提高<Chara_Pink_Regular_20>^C_4^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_005.T_Buff_Icon_005"),
      ItemCost = {
        {ItemId = 1200032, Count = 5},
        {ItemId = 1200035, Count = 5},
        {ItemId = 1200000, Count = 1}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 35200}
      }
    },
    ["128020"] = {
      Name = "128020",
      ID = 128020,
      TalentType = 1,
      PreTalent = 128013,
      PostTalent = 128021,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "128020_LOC_Name", "无根之雨"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "128020_LOC_Desc", "自身生命值低于x%时，受到治疗量提升。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_045.T_Buff_Icon_045"),
      ItemCost = {
        {ItemId = 1200032, Count = 20},
        {ItemId = 1200035, Count = 20},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 183200}
      }
    },
    ["128021"] = {
      Name = "128021",
      ID = 128021,
      TalentType = 2,
      PreTalent = 128020,
      PostTalent = 128022,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "128021_LOC_Name", "信念伤害加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "128021_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>信念</>属性伤害提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_035.T_Buff_Icon_035"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["128022"] = {
      Name = "128022",
      ID = 128022,
      TalentType = 2,
      PreTalent = 128021,
      PostTalent = 128023,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "128022_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "128022_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["128023"] = {
      Name = "128023",
      ID = 128023,
      TalentType = 2,
      PreTalent = 128022,
      PostTalent = 128030,
      LimitFavLevel = 6,
      LimitLevel = 50,
      LOC_Name = FLocText("CharacterTalentCfgClient", "128023_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "128023_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_5^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200032, Count = 10},
        {ItemId = 1200035, Count = 10},
        {ItemId = 1200000, Count = 2}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 91600}
      }
    },
    ["128030"] = {
      Name = "128030",
      ID = 128030,
      TalentType = 1,
      PreTalent = 128023,
      PostTalent = 128031,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "128030_LOC_Name", "浪潮永不复焉"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "128030_LOC_Desc", "敌方单位每次被添加减益效果时，自身攻击力提升x%，持续x秒。最大提升至x%。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_052.T_Buff_Icon_052"),
      ItemCost = {
        {ItemId = 1200033, Count = 20},
        {ItemId = 1200036, Count = 20},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 332800}
      }
    },
    ["128031"] = {
      Name = "128031",
      ID = 128031,
      TalentType = 2,
      PreTalent = 128030,
      PostTalent = 128032,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "128031_LOC_Name", "防御力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "128031_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>防御力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_003.T_Buff_Icon_003"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["128032"] = {
      Name = "128032",
      ID = 128032,
      TalentType = 2,
      PreTalent = 128031,
      PostTalent = 128033,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "128032_LOC_Name", "治疗效率加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "128032_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>治疗效率</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_005.T_Buff_Icon_005"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    },
    ["128033"] = {
      Name = "128033",
      ID = 128033,
      TalentType = 2,
      PreTalent = 128032,
      PostTalent = 0,
      LimitFavLevel = 10,
      LimitLevel = 70,
      LOC_Name = FLocText("CharacterTalentCfgClient", "128033_LOC_Name", "生命力加成"),
      LOC_Desc = FLocText("CharacterTalentCfgClient", "128033_LOC_Desc", "{CharName}<Chara_Pink_Regular_20>生命力</>提高<Chara_Pink_Regular_20>^C_6^%</>"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Buff/1230/T_Buff_Icon_001.T_Buff_Icon_001"),
      ItemCost = {
        {ItemId = 1200033, Count = 10},
        {ItemId = 1200036, Count = 10},
        {ItemId = 1200000, Count = 3}
      },
      CurrencyCost = {
        {CurrencyId = 1, Count = 166400}
      }
    }
  }
}
