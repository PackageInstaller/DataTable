local FLocText = UE.FLocText
return {
  count = 25,
  rows = {
    ["1"] = {
      Name = "1",
      ID = "1",
      LOC_Name = FLocText("GeneralEffectCfgClient", "1_LOC_Name", "【回手】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "1_LOC_Desc", "使用后的卡牌将立即回到手牌中。")
    },
    ["2"] = {
      Name = "2",
      ID = "2",
      LOC_Name = FLocText("GeneralEffectCfgClient", "2_LOC_Name", "【属性伤害】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "2_LOC_Desc", "当己方队友的卡蕾多属性与敌方弱点一致时，角色的技能会造成更高的克制伤害，并附加对应的削韧效果。")
    },
    ["3"] = {
      Name = "3",
      ID = "3",
      LOC_Name = FLocText("GeneralEffectCfgClient", "3_LOC_Name", "【点燃】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "3_LOC_Desc", "持续造成伤害。")
    },
    ["4"] = {
      Name = "4",
      ID = "4",
      LOC_Name = FLocText("GeneralEffectCfgClient", "4_LOC_Name", "【共鸣】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "4_LOC_Desc", "提升游希的攻击力。")
    },
    ["5"] = {
      Name = "5",
      ID = "5",
      LOC_Name = FLocText("GeneralEffectCfgClient", "5_LOC_Name", "【多米诺推手】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "5_LOC_Desc", "攻击叶月标记的目标会造成克制伤害。")
    },
    ["6"] = {
      Name = "6",
      ID = "6",
      LOC_Name = FLocText("GeneralEffectCfgClient", "6_LOC_Name", "【名侦探的直觉】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "6_LOC_Desc", "增加攻击力，最多叠加10层。")
    },
    ["7"] = {
      Name = "7",
      ID = "7",
      LOC_Name = FLocText("GeneralEffectCfgClient", "7_LOC_Name", "【梦境】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "7_LOC_Desc", "获得支付生命值以及露茜最大生命值一定比例的护盾。")
    },
    ["8"] = {
      Name = "8",
      ID = "8",
      LOC_Name = FLocText("GeneralEffectCfgClient", "8_LOC_Name", "【努力】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "8_LOC_Desc", "<Chara_Pink_Regular_20>【努力】</>效果期间，己方全队任意队员技能造成克制伤害或命中处于破韧状态的敌方时，会额外叠加<Chara_Pink_Regular_20>^C_1^</>层。")
    },
    ["9"] = {
      Name = "9",
      ID = "9",
      LOC_Name = FLocText("GeneralEffectCfgClient", "9_LOC_Name", "【时间回溯】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "9_LOC_Desc", "持续时间内，每2秒使拥有者身上所有其他减益效果延长增加2秒。")
    },
    ["10"] = {
      Name = "10",
      ID = "10",
      LOC_Name = FLocText("GeneralEffectCfgClient", "10_LOC_Name", "【慢热选手】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "10_LOC_Desc", "每层使<Chara_Pink_Regular_20>【追加一发子弹】</>造成的伤害提高，同时<Chara_Pink_Regular_20>【弹射】</>次数提高<Chara_Pink_Regular_20>^C_1^</>次。")
    },
    ["11"] = {
      Name = "11",
      ID = "11",
      LOC_Name = FLocText("GeneralEffectCfgClient", "11_LOC_Name", "【影子】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "11_LOC_Desc", "视为一名敌方单位，在本体受到伤害时会算作一次击杀，并提供额外总攻值。")
    },
    ["12"] = {
      Name = "12",
      ID = "12",
      LOC_Name = FLocText("GeneralEffectCfgClient", "12_LOC_Name", "【属性伤害】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "12_LOC_Desc", "当己方角色的卡蕾多属性与敌方弱点一致时，角色的技能会造成更高的克制伤害，并附加对应的削韧效果")
    },
    ["13"] = {
      Name = "13",
      ID = "13",
      LOC_Name = FLocText("GeneralEffectCfgClient", "13_LOC_Name", "【相片】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "13_LOC_Desc", "释放绝技时消耗，能够延长绝技效果持续时间。")
    },
    ["14"] = {
      Name = "14",
      ID = "14",
      LOC_Name = FLocText("GeneralEffectCfgClient", "14_LOC_Name", "【嘲讽】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "14_LOC_Desc", "处于嘲讽状态下的敌人，攻击会优先集中在释放嘲讽的目标上")
    },
    ["15"] = {
      Name = "15",
      ID = "15",
      LOC_Name = FLocText("GeneralEffectCfgClient", "15_LOC_Name", "【韧性消解】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "15_LOC_Desc", "降低敌方单位的韧性值，但不会获得总攻值。")
    },
    ["16"] = {
      Name = "16",
      ID = "16",
      LOC_Name = FLocText("GeneralEffectCfgClient", "16_LOC_Name", "【聚核】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "16_LOC_Desc", "技能选中目标越少，伤害越高。")
    },
    ["17"] = {
      Name = "17",
      ID = "17",
      LOC_Name = FLocText("GeneralEffectCfgClient", "17_LOC_Name", "【反制】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "17_LOC_Desc", "在遭受攻击后仍处于存活状态，则对目标造成伤害或应用效果。")
    },
    ["18"] = {
      Name = "18",
      ID = "18",
      LOC_Name = FLocText("GeneralEffectCfgClient", "18_LOC_Name", "【溅射】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "18_LOC_Desc", "对技能选中目标以外的所有敌方单位造成本次攻击<Chara_Pink_Regular_20>^C_25^%</>的伤害。")
    },
    ["19"] = {
      Name = "19",
      ID = "19",
      LOC_Name = FLocText("GeneralEffectCfgClient", "19_LOC_Name", "【创造】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "19_LOC_Desc", "使用该技能后直接消耗，不返回牌库中。")
    },
    ["20"] = {
      Name = "20",
      ID = "20",
      LOC_Name = FLocText("GeneralEffectCfgClient", "20_LOC_Name", "【最终伤害】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "20_LOC_Desc", "技能结算完增益、减益、技能倍率与机车增幅等所有效果后得出的伤害。提高最终伤害，会在此基础上再放大本次伤害，且与其他伤害提高效果分别计算。")
    },
    ["21"] = {
      Name = "21",
      ID = "21",
      LOC_Name = FLocText("GeneralEffectCfgClient", "21_LOC_Name", "【穿透】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "21_LOC_Desc", "对处于破韧状态的敌方造成伤害时，除当前目标外，根据【穿透】层数对其他处于破韧状态的敌方造成额外伤害；满足条件的敌方多于【穿透】层数时，按生命值百分比从低到高选取。")
    },
    ["22"] = {
      Name = "22",
      ID = "22",
      LOC_Name = FLocText("GeneralEffectCfgClient", "22_LOC_Name", "【爆裂弹+】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "22_LOC_Desc", "对<Chara_Pink_Regular_20>^C_1^</>名敌方造成伤害，并拥有<Chara_Pink_Regular_20>^C_2^</>点<Chara_Pink_Regular_21>【穿透】##&21</>。\n具有<Chara_Pink_Regular_21>【创造】##&19</>效果。")
    },
    ["23"] = {
      Name = "23",
      ID = "23",
      LOC_Name = FLocText("GeneralEffectCfgClient", "23_LOC_Name", "【弹射】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "23_LOC_Desc", "在不同的敌方之间进行攻击，初始造成<Chara_Pink_Regular_20>^C_80^%</>攻击力的伤害，优先选择<Chara_Pink_Regular_20>理智属性</>的敌方；最多可<Chara_Pink_Regular_20>【弹射】^C_6^</>次，每次<Chara_Pink_Regular_20>【弹射】</>造成的伤害降低。")
    },
    ["24"] = {
      Name = "24",
      ID = "24",
      LOC_Name = FLocText("GeneralEffectCfgClient", "24_LOC_Name", "【蝶印】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "24_LOC_Desc", "施加时对敌方造成<Chara_Pink_Regular_20>^C_1^</>点<Chara_Pink_Regular_21>【韧性消解】##&15</>，持续<Chara_Pink_Regular_20>^C_25^</>秒，重复施加时刷新持续时间。")
    },
    ["25"] = {
      Name = "25",
      ID = "25",
      LOC_Name = FLocText("GeneralEffectCfgClient", "25_LOC_Name", "【比翼】"),
      LOC_Desc = FLocText("GeneralEffectCfgClient", "25_LOC_Desc", "持有者对带有<Chara_Pink_Regular_20>【蝶印】</>的敌方释放特技或绝技时，若对这些敌方均造成克制伤害，则本次技能期间造成的伤害提高；若存在未造成克制伤害的敌方，则消耗该敌方<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【蝶印】</>，使本次技能对其视为克制伤害。")
    }
  }
}
