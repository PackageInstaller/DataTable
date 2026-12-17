local FLocText = UE.FLocText
return {
  count = 41,
  rows = {
    ["310031"] = {
      Name = "310031",
      ID = 310031,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310031_LOC_Name", "耶格三千响"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310031_LOC_Desc", "每次来自于该RIDER的技能和绝技，命中一个欲念属性目标，该RIDER获得<Chara_Pink_Regular_20>1</>层增伤效果，持续<Chara_Pink_Regular_20>^C_10^</>秒。该效果最多叠^C_10^层，重复获得时刷新持续时间。\n{CharName}装配时，总攻期间此效果会作用于我方全体。"),
      AbilityID = 1030104,
      Type = 6
    },
    ["310711"] = {
      Name = "310711",
      ID = 310711,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310711_LOC_Name", "西格蒙德连续体"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310711_LOC_Desc", "骑乘者释放绝技后，场上处于破韧状态下的敌方单位受追击伤害提高<Chara_Pink_Regular_20>$Parameter_Buff0:[21071102]*100#1$%</>，持续<Chara_Pink_Regular_20>^C_30^</>秒。\n\n<VehicleStage$1073,1>S级车改造1解锁：骑乘者为{CharName}时，被<Chara_Pink_Regular_20>【蝶印】</>影响的敌方单位被击破后，有概率为一名随机敌方单位传染<Chara_Pink_Regular_20>【蝶印】</>。<VehicleStage/> \n\n<VehicleStage$1073,3>S级车改造3解锁：骑乘者为{CharName}时，拥有<Chara_Pink_Regular_20>【比翼】</>的队友攻击力提高<Chara_Pink_Regular_20>^C_10.7^%</>。<VehicleStage/>"),
      AbilityID = 1071102,
      Type = 6
    },
    ["310611"] = {
      Name = "310611",
      ID = 310611,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310611_LOC_Name", "拥护者的馈赠"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310611_LOC_Desc", "骑乘者释放绝技后，攻击力最高的队友获得<Chara_Pink_Regular_20>$Parameter_Buff0:[23106112]*100#1$%</>的暴击率增幅，持续<Chara_Pink_Regular_20>^C_30^</>秒。\n\n<VehicleStage$1063,1>S级车改造1解锁：骑乘者为{CharName}时，释放<Chara_Pink_Regular_20>【我们的意志】</>后，攻击力最高的队友会基于超过<Chara_Pink_Regular_20>^C_60^%</>的暴击率数值来增加暴击伤害，最多增加<Chara_Pink_Regular_20>$Parameter_1:[106111]*100#1$%</>，持续<Chara_Pink_Regular_20>^C_30^</>秒。<VehicleStage/>\n\n<VehicleStage$1063,3>S级车改造3解锁：骑乘者为{CharName}时，释放<Chara_Pink_Regular_20>【意识呼唤】</>后，己方全队攻击力提高<Chara_Pink_Regular_20>^C_11.1^%</>，持续<Chara_Pink_Regular_20>^C_10^</>秒，不可叠加。<VehicleStage/>"),
      AbilityID = 106111,
      Type = 6
    },
    ["3106111"] = {
      Name = "3106111",
      ID = 3106111,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "3106111_LOC_Name", ""),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "3106111_LOC_Desc", ""),
      AbilityID = 1061111,
      Type = 6
    },
    ["310511"] = {
      Name = "310511",
      ID = 310511,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310511_LOC_Name", "云地闪"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310511_LOC_Desc", "当骑乘者拥有多层增益效果时，每层增益效果的叠加，使队友暴击率提高<Chara_Pink_Regular_20>$Parameter_Buff0:[21051102]*100#1$%</>，最多可叠加<Chara_Pink_Regular_20>^C_4^</>层，持续<Chara_Pink_Regular_20>^C_30^</>秒。\n\n<VehicleStage$1053,1>S级车改造1解锁：骑乘者为{CharName}时，{CharName}自身暴击率提高<Chara_Pink_Regular_20>$Parameter_Buff0:[21051103]*100#1$%</>，上限增加至<Chara_Pink_Regular_20>^C_6^</>层，持续<Chara_Pink_Regular_20>^C_45^</>秒。<VehicleStage/>\n\n<VehicleStage$1053,3>S级车改造3解锁：骑乘者为{CharName}时，<Chara_Pink_Regular_20>【再接再厉】</>对处于破韧状态的敌方单位暴击率提高<Chara_Pink_Regular_20>^C_11.5^%</>，暴击伤害提高<Chara_Pink_Regular_20>^C_22.9^%</>。<VehicleStage/>"),
      AbilityID = 1051102,
      Type = 6
    },
    ["310811"] = {
      Name = "310811",
      ID = 310811,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310811_LOC_Name", "死亡赋格"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310811_LOC_Desc", "每当有敌方单位被击杀时，骑乘者绝技的能量消耗减少<Chara_Pink_Regular_20>1</>点，最多减少<Chara_Pink_Regular_20>$Parameter_0:[1080820]/10000#1$</>点。\n\n<VehicleStage$1083,3>S级车改造3解锁：骑乘者为{CharName}时，有<Chara_Pink_Regular_20>$Parameter_1:[1080820]*100#0$%</>概率额外召唤一个<Chara_Pink_Regular_20>影子</>。<VehicleStage/>"),
      AbilityID = 1080820,
      Type = 6
    },
    ["311011"] = {
      Name = "311011",
      ID = 311011,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "311011_LOC_Name", "不可以打兔兔"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "311011_LOC_Desc", "骑乘者释放特技或绝技能量消耗超过<Chara_Pink_Regular_20>^C_4^</>点时，使本次特技或绝技的暴击率提高<Chara_Pink_Regular_20>$Parameter_0:[1100106]*100#1$%</>，暴击伤害提高<Chara_Pink_Regular_20>$Parameter_1:[1100106]*100#1$%</>。\n\n<VehicleStage$1103,1>S级车改造1解锁：骑乘者为{CharName}时，自身每层<Chara_Pink_Regular_20>【孩子气】</>使伤害提高<Chara_Pink_Regular_20>$Parameter_Buff0:[23110111]*100#1$%</>。<VehicleStage/>\n\n<VehicleStage$1103,3>S级车改造3解锁：骑乘者为{CharName}时，自身每层<Chara_Pink_Regular_20>【孩子气】</>使暴击率提高<Chara_Pink_Regular_20>^C_0.6^%</>，暴击伤害提高<Chara_Pink_Regular_20>^C_1.3^%</>。<VehicleStage/>"),
      AbilityID = 1100106,
      Type = 6
    },
    ["310111"] = {
      Name = "310111",
      ID = 310111,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310111_LOC_Name", "福尔图娜的微笑"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310111_LOC_Desc", "骑乘者治疗效率提高<Chara_Pink_Regular_20>$Parameter_Buff0:[21011101]*100#1$%</>。\n\n<VehicleStage$1013,1>S级车改造1解锁：骑乘者为{CharName}时，<Chara_Pink_Regular_20>【聚光】</>效果增强，额外获得<Chara_Pink_Regular_20>$Parameter_Buff0:[21011102]*100#1$%</>防御力提升。<VehicleStage/>\n\n<VehicleStage$1013,3>S级车改造3解锁：骑乘者为{CharName}时，每<Chara_Pink_Regular_20>^C_30^</>秒，基于当前累计产生的治疗量的<Chara_Pink_Regular_20>^C_4^%</>，对敌方全体造成一次伤害，造成伤害后计数清空；单次伤害最多不超过自身生命上限的<Chara_Pink_Regular_20>^C_5^%</>。<VehicleStage/>"),
      AbilityID = 1011101,
      Type = 6
    },
    ["310311"] = {
      Name = "310311",
      ID = 310311,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310311_LOC_Name", "纠正法"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310311_LOC_Desc", "骑乘者的一次特技或绝技对单个敌方单位造成多次伤害时，后续的每次伤害额外增加<Chara_Pink_Regular_20>$Parameter_0:[1031102]*100#0$%</>。\n\n<VehicleStage$1033,3>S级车改造3解锁：骑乘者为{CharName}时，进入总攻后额外获得^C_100^点【群狼精魄】及其上限。<VehicleStage/>"),
      AbilityID = 1031102,
      Type = 6
    },
    ["311511"] = {
      Name = "311511",
      ID = 311511,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "311511_LOC_Name", "送给你的幸运"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "311511_LOC_Desc", "每当骑乘者为其他己方队友提供<Chara_Pink_Regular_20>^C_10^</>层<Chara_Pink_Regular_20>增益效果</>时，己方全体暴击率提高<Chara_Pink_Regular_20>$Parameter_Buff0:[21151107]*100#1$%</>，持续<Chara_Pink_Regular_20>^C_15^</>秒。\n\n<VehicleStage$1153,1>S级车改造1解锁：骑乘者为{CharName}时，释放<Chara_Pink_Regular_20>【才不是弱者】</>使己方全队攻击力提高<Chara_Pink_Regular_20>$Parameter_Buff0:[21151106]*100#1$%</>，持续<Chara_Pink_Regular_20>^C_40^</>秒，不可叠加。<VehicleStage/>\n\n<VehicleStage$1153,3>S级车改造3解锁：骑乘者为{CharName}时，自身每拥有<Chara_Pink_Regular_20>^C_1^</>层<Chara_Pink_Regular_20>【努力】</>，己方全队造成的伤害提高<Chara_Pink_Regular_20>^C_0.9^%</>。<VehicleStage/>"),
      AbilityID = 1151102,
      Type = 6
    },
    ["310211"] = {
      Name = "310211",
      ID = 310211,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310211_LOC_Name", "狂欢不眠夜"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310211_LOC_Desc", "骑乘者绝技伤害提高<Chara_Pink_Regular_20>$Parameter_Buff0:[23102111]*100#1$%</>，总攻期间，每点<Chara_Pink_Regular_20>【过载】</>使骑乘者暴击率提高<Chara_Pink_Regular_20>$Parameter_Buff0:[23102112]*100#1$%</>，最多可提高<Chara_Pink_Regular_20>$Parameter_Buff0:[23102112]*100*14#1$%</>。\n\n<VehicleStage$1023,1>S级车改造1解锁：骑乘者为{CharName}时，当自身技能触发<Chara_Pink_Regular_20>【回手】</><Chara_Pink_Regular_20>【燃烧中永生的范塔玛】</>的暴击伤害提高<Chara_Pink_Regular_20>$Parameter_Buff0:[23102113]*100#1$%</>，最多可叠加<Chara_Pink_Regular_20>^C_2^</>层。<VehicleStage/>\n\n<VehicleStage$1023,3>S级车改造3解锁：骑乘者为{CharName}时，自身<Chara_Pink_Regular_20>【溅射】</>伤害提高<Chara_Pink_Regular_20>^C_10^%</>；<Chara_Pink_Regular_20>【溅射】</>伤害每击杀<Chara_Pink_Regular_20>^C_1^</>名敌方，本场战斗内自身攻击力提高<Chara_Pink_Regular_20>^C_3^%</>，最多提高<Chara_Pink_Regular_20>^C_15^%</>。<VehicleStage/>"),
      AbilityID = 1021103,
      Type = 6
    },
    ["310411"] = {
      Name = "310411",
      ID = 310411,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310411_LOC_Name", "耶格三千响"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310411_LOC_Desc", "当骑乘者的特技或绝技命中一名<Chara_Pink_Regular_20>【热情】</>弱点的目标时，骑乘者会获得<Chara_Pink_Regular_20>$Parameter_Buff0:[21041102]*100#1$%</>的额外伤害，持续<Chara_Pink_Regular_20>^C_15^</>秒，最多能叠加<Chara_Pink_Regular_20>^C_8^</>层。\n\n<VehicleStage$1043,1>S级车改造1解锁：骑乘者为{CharName}时，总攻持续期间，该效果的生效范围会扩展至所有队友。<VehicleStage/>\n\n<VehicleStage$1043,3>S级车改造3解锁：骑乘者为{CharName}时，对敌方施加<Chara_Pink_Regular_20>【爆爆锁定】</>时，额外对其施加<Chara_Pink_Regular_20>【大爆爆】</>。\n<Chara_Pink_Regular_20>【大爆爆】</>：使该敌方受到伤害提高<Chara_Pink_Regular_20>^C_41^%</>，永久生效。<VehicleStage/>"),
      AbilityID = 1041102,
      Type = 6
    },
    ["312011"] = {
      Name = "312011",
      ID = 312011,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "312011_LOC_Name", "特装剥离"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "312011_LOC_Desc", "骑乘者释放护盾时，对敌方全体施加<Chara_Pink_Regular_20>$Parameter_Buff0:[21201103]*100#1$%</>的易伤倍率提高，持续<Chara_Pink_Regular_20>^C_30^</>秒，可以叠加<Chara_Pink_Regular_20>^C_3^</>层。\n\n<VehicleStage$1203,1>S级车改造1解锁：骑乘者为{CharName}时，易伤倍率提高至<Chara_Pink_Regular_20>$Parameter_Buff0:[21201104]*100#1$%</>。<VehicleStage/>\n\n<VehicleStage$1203,3>S级车改造3解锁：骑乘者为{CharName}时，使<Chara_Pink_Regular_20>【间瞄射击】</>或<Chara_Pink_Regular_20>【绝对命令】</>护盾保护下的队友，攻击力提高<Chara_Pink_Regular_20>^C_5.3^%</>，造成的伤害提高<Chara_Pink_Regular_20>^C_5.3^%</>。<VehicleStage/>"),
      AbilityID = 1201102,
      Type = 6
    },
    ["311711"] = {
      Name = "311711",
      ID = 311711,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "311711_LOC_Name", "闪耀和声"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "311711_LOC_Desc", "每当己方队友释放特技或绝技后，骑乘者的下次被动技能伤害会获得己方攻击力最高队员的<Chara_Pink_Regular_20>$Parameter_0:[1171102]*100#2$%</>攻击力加成。\n\n<VehicleStage$1173,3>S级车改造3解锁：骑乘者为{CharName}时，总攻持续期间，每次被动结算会使自身获得<Chara_Pink_Regular_20>$Parameter_Buff0:[21171102]*100#1$%</>的增伤，可叠加^C_20^层，持续至总攻结束，并使自身获得生命上限<Chara_Pink_Regular_20>$Parameter_Buff1:[21171102]*100#0$%</>的生命恢复，最多^C_20^次。<VehicleStage/>"),
      AbilityID = 1171102,
      Type = 6
    },
    ["310021"] = {
      Name = "310021",
      ID = 310021,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310021_LOC_Name", "涓流"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310021_LOC_Desc", "骑乘者的能量恢复增加<Chara_Pink_Regular_20>$Parameter_Buff0*100#0$%</>"),
      AbilityID = 3100211,
      Type = 6
    },
    ["310121"] = {
      Name = "310121",
      ID = 310121,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310121_LOC_Name", "狂躁"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310121_LOC_Desc", "骑乘者的暴击伤害增加<Chara_Pink_Regular_20>$Parameter_Buff0*100#0$%</>"),
      AbilityID = 3101211,
      Type = 6
    },
    ["310221"] = {
      Name = "310221",
      ID = 310221,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310221_LOC_Name", "锐利"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310221_LOC_Desc", "骑乘者的伤害增加<Chara_Pink_Regular_20>$Parameter_Buff0*100#0$%</>"),
      AbilityID = 3102211,
      Type = 6
    },
    ["310321"] = {
      Name = "310321",
      ID = 310321,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310321_LOC_Name", "医者"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310321_LOC_Desc", "骑乘者的治疗效率增加<Chara_Pink_Regular_20>$Parameter_Buff0*100#0$%</>"),
      AbilityID = 3103211,
      Type = 6
    },
    ["310421"] = {
      Name = "310421",
      ID = 310421,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310421_LOC_Name", "钢化"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310421_LOC_Desc", "骑乘者的防御力增加<Chara_Pink_Regular_20>$Parameter_Buff0*100#0$%</>"),
      AbilityID = 3104211,
      Type = 6
    },
    ["310521"] = {
      Name = "310521",
      ID = 310521,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310521_LOC_Name", "突击"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310521_LOC_Desc", "骑乘者的攻击力增加<Chara_Pink_Regular_20>$Parameter_Buff0*100#0$%</>"),
      AbilityID = 3105211,
      Type = 6
    },
    ["310621"] = {
      Name = "310621",
      ID = 310621,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310621_LOC_Name", "会心"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310621_LOC_Desc", "骑乘者的暴击率增加<Chara_Pink_Regular_20>$Parameter_Buff0*100#0$%</>"),
      AbilityID = 3106211,
      Type = 6
    },
    ["310721"] = {
      Name = "310721",
      ID = 310721,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310721_LOC_Name", "铁幕"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310721_LOC_Desc", "骑乘者的护盾效率增加<Chara_Pink_Regular_20>$Parameter_Buff0*100#0$%</>"),
      AbilityID = 3107211,
      Type = 6
    },
    ["39921"] = {
      Name = "39921",
      ID = 39921,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "39921_LOC_Name", "无特殊效果"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "39921_LOC_Desc", "无特殊效果"),
      AbilityID = 0,
      Type = 6
    },
    ["310911"] = {
      Name = "310911",
      ID = 310911,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310911_LOC_Name", "潮与焰"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310911_LOC_Desc", "骑乘者的每次技能施放后，都会使对应技能的伤害增加<Chara_Pink_Regular_20>$Parameter_0:[1090601]*100#1$%</>，最多可叠加<Chara_Pink_Regular_20>^C_6^</>层。\n\n<VehicleStage$1093,1>S级车改造1解锁：骑乘者为{CharName}时，每层额外增加<Chara_Pink_Regular_20>$Parameter_1:[1090601]*100#1$%</>的暴击率。<VehicleStage/>\n\n<VehicleStage$1093,3>S级车改造3解锁：骑乘者为{CharName}时，<Chara_Pink_Regular_20>【BPM193！】</>造成的伤害提高<Chara_Pink_Regular_20>^C_8.6^%</>。该技能具有<Chara_Pink_Regular_20>^C_1^</>点<Chara_Pink_Regular_20>【穿透】</>，对<Chara_Pink_Regular_20>【穿透】</>目标造成本次攻击<Chara_Pink_Regular_20>^C_30^%</>的伤害。<VehicleStage/>"),
      AbilityID = 1090601,
      Type = 6
    },
    ["311911"] = {
      Name = "311911",
      ID = 311911,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "311911_LOC_Name", "飨宴"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "311911_LOC_Desc", "当骑乘者受到攻击前，会使进攻的敌方攻击力下降<Chara_Pink_Regular_20>$Parameter_0:[119060]*100#0$%</>，持续^C_15^秒。\n\n<VehicleStage$1193,3>S级车改造3解锁：骑乘者为{CharName}时，绝技创造的护盾存在期间，护盾保护的己方队友防御力增加<Chara_Pink_Regular_20>$Parameter_1:[119060]*100#0$%</>。<VehicleStage/>"),
      AbilityID = 119060,
      Type = 6
    },
    ["311611"] = {
      Name = "311611",
      ID = 311611,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "311611_LOC_Name", "基本演绎"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "311611_LOC_Desc", "当骑乘者拥有<Chara_Pink_Regular_20>增益效果</>时，每次对敌方单位施加<Chara_Pink_Regular_20>减益效果</>，都会有<Chara_Pink_Regular_20>$Parameter_0:[3116111]*100#0$%</>的概率恢复1点能量，每^C_5^秒只会生效一次。\n\n<VehicleStage$1163,3>S级车改造3解锁：骑乘者为{CharName}时，每^C_20^秒会额外获得一层<Chara_Pink_Regular_20>【名侦探的直觉】</>。<VehicleStage/>"),
      AbilityID = 3116111,
      Type = 6
    },
    ["311211"] = {
      Name = "311211",
      ID = 311211,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "311211_LOC_Name", "诱发型攻击行动"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "311211_LOC_Desc", "骑乘者的技能造成克制伤害后，会基于目标敌人身上的<Chara_Pink_Regular_20>减益效果</>层数提高己方全队最多<Chara_Pink_Regular_20>$Parameter_Buff0:[23112113]*800#0$%</>的攻击力，持续<Chara_Pink_Regular_20>^C_30^</>秒。\n\n<VehicleStage$1123,1>S级车改造1解锁：骑乘者为{CharName}时，攻击力提高的幅度最多能达到<Chara_Pink_Regular_20>$Parameter_Buff0:[23112114]*100*10#1$%</>。<VehicleStage/>"),
      AbilityID = 3112111,
      Type = 6
    },
    ["39121"] = {
      Name = "39121",
      ID = 39121,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "39121_LOC_Name", "判断"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "39121_LOC_Desc", "骑乘者的理智属性伤害增加<Chara_Pink_Regular_20>$Parameter_Buff0:[2391211]*100#1$%</>。"),
      AbilityID = 391211,
      Type = 6
    },
    ["39221"] = {
      Name = "39221",
      ID = 39221,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "39221_LOC_Name", "活力"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "39221_LOC_Desc", "骑乘者的热情属性伤害增加<Chara_Pink_Regular_20>$Parameter_Buff0:[2392211]*100#1$%</>。"),
      AbilityID = 392211,
      Type = 6
    },
    ["39321"] = {
      Name = "39321",
      ID = 39321,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "39321_LOC_Name", "集中"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "39321_LOC_Desc", "骑乘者的信念属性伤害增加<Chara_Pink_Regular_20>$Parameter_Buff0:[2393211]*100#1$%</>。"),
      AbilityID = 393211,
      Type = 6
    },
    ["39421"] = {
      Name = "39421",
      ID = 39421,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "39421_LOC_Name", "沉稳"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "39421_LOC_Desc", "骑乘者的宁静属性伤害增加<Chara_Pink_Regular_20>$Parameter_Buff0:[2394211]*100#1$%</>。"),
      AbilityID = 394211,
      Type = 6
    },
    ["310821"] = {
      Name = "310821",
      ID = 310821,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310821_LOC_Name", ""),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310821_LOC_Desc", ""),
      AbilityID = 3108211,
      Type = 6
    },
    ["310921"] = {
      Name = "310921",
      ID = 310921,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "310921_LOC_Name", ""),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "310921_LOC_Desc", ""),
      AbilityID = 3109211,
      Type = 6
    },
    ["311021"] = {
      Name = "311021",
      ID = 311021,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "311021_LOC_Name", ""),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "311021_LOC_Desc", ""),
      AbilityID = 3110211,
      Type = 6
    },
    ["311111"] = {
      Name = "311111",
      ID = 311111,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "311111_LOC_Name", "古老桎梏"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "311111_LOC_Desc", "每当骑乘者为敌方单位施加减益效果时，己方全体的暴击伤害提高<Chara_Pink_Regular_20>$Parameter_Buff0:[23111111]*100#1$%</>，最多叠加^C_20^次。\n\n<VehicleStage$1113,3>S级车改造3解锁：骑乘者为{CharName}时，<Chara_Pink_Regular_20>【撕裂】</>效果的传染间隔减少<Chara_Pink_Regular_20>1</>秒。<VehicleStage/>"),
      AbilityID = 3111111,
      Type = 6
    },
    ["312411"] = {
      Name = "312411",
      ID = 312411,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "312411_LOC_Name", "自动冲印"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "312411_LOC_Desc", "当骑乘者特技不在手牌中时，己方全队攻击力提高<Chara_Pink_Regular_20>$Parameter_Buff0:[32124113]*100#1$%</>；当骑乘者特技不在牌库中时，己方全队伤害提高<Chara_Pink_Regular_20>$Parameter_Buff0:[32124114]*100#1$%</>。\n\n<VehicleStage$1243,1>S级车改造1解锁：骑乘者为{CharName}时，每消耗一层<Chara_Pink_Regular_20>【曝光时刻】</>，使己方攻击力最高的队友攻击力提高<Chara_Pink_Regular_20>$Parameter_Buff0:[32124115]*100#1$%</>，持续<Chara_Pink_Regular_20>^C_15^</>秒，最多可叠加<Chara_Pink_Regular_20>^C_3^</>层。<VehicleStage/>\n\n<VehicleStage$1243,3>S级车改造3解锁：骑乘者为{CharName}时，自身进入<Chara_Pink_Regular_20>【吟唱】</>后，己方全队每<Chara_Pink_Regular_20>^C_5^</>秒攻击力提高<Chara_Pink_Regular_20>^C_2.4^%</>，最多提高至<Chara_Pink_Regular_20>^C_14.4^%</>；<Chara_Pink_Regular_20>【吟唱】</>结束时，该效果随之结束。<VehicleStage/>"),
      AbilityID = 3124111,
      Type = 6
    },
    ["312311"] = {
      Name = "312311",
      ID = 312311,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "312311_LOC_Name", "手风正顺"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "312311_LOC_Desc", "当骑乘者造成持续伤害时，自身攻击力提高<Chara_Pink_Regular_20>$Parameter_Buff0:[31231111]*100#1$%</>，最多可叠加<Chara_Pink_Regular_20>^C_20^</>层。\n\n<VehicleStage$1233,1>S级车改造1解锁：骑乘者为{CharName}时，当敌方单位身上的减益效果超过<Chara_Pink_Regular_20>^C_4^</>层时，自身对其造成的伤害额外提高<Chara_Pink_Regular_20>$Parameter_0:[3123111]*100#1$%</>。<VehicleStage/>\n\n<VehicleStage$1233,3>S级车改造3解锁：骑乘者为{CharName}时，敌方每拥有<Chara_Pink_Regular_20>^C_1^</>层减益效果，自身造成的持续伤害的暴击伤害提高<Chara_Pink_Regular_20>^C_4.6^%</>，最多提高<Chara_Pink_Regular_20>^C_46^%</>。<VehicleStage/>"),
      AbilityID = 3123111,
      Type = 6
    },
    ["312511"] = {
      Name = "312511",
      ID = 312511,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "312511_LOC_Name", "倒数归零"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "312511_LOC_Desc", "骑乘者的攻击力提高<Chara_Pink_Regular_20>$Parameter_Buff0:[23125111]*100#1$%</>，当自身的减益效果减少时，伤害提高<Chara_Pink_Regular_20>$Parameter_Buff0:[23125112]*100#1$%</>，持续<Chara_Pink_Regular_20>^C_20^</>秒，最多叠加<Chara_Pink_Regular_20>^C_5^</>次。\n\n<VehicleStage$1253,1>S级车改造1解锁：骑乘者为{CharName}时，<Chara_Pink_Regular_20>【BUG】</>减少会使自身的克制伤害提高<Chara_Pink_Regular_20>$Parameter_Buff0:[23125113]*100#1$%</>，持续<Chara_Pink_Regular_20>^C_20^</>秒，最多叠加<Chara_Pink_Regular_20>^C_15^</>次。<VehicleStage/>\n\n<VehicleStage$1253,3>S级车改造3解锁：骑乘者为{CharName}时，<Chara_Pink_Regular_20>【模块叠加】</>攻击生命值低于<Chara_Pink_Regular_20>^C_50^%</>的敌方时，自身辅助机器人的攻击会额外造成<Chara_Pink_Regular_20>^C_30^%</>的<Chara_Pink_Regular_20>【溅射】</>伤害。<VehicleStage/>"),
      AbilityID = 3125111,
      Type = 6
    },
    ["312211"] = {
      Name = "312211",
      ID = 312211,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "312211_LOC_Name", "千冬机车被动"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "312211_LOC_Desc", "每当骑乘者被动技能造成伤害时，命中对象身上的每层减益效果会让骑乘者自身攻击力提高^C_5^%，最多提高^C_50^%，每层效果独立计时，持续^C_15^S。\n\n<VehicleStage$1223,3>S级车改造3解锁：骑乘者为{CharName}时，敌方单位在死亡后，会有<Chara_Pink_Regular_20>$Parameter_0*100#0$%</>概率将自身的【星蚀】传递给另一个敌方单位。<VehicleStage/>"),
      AbilityID = 3122111,
      Type = 6
    },
    ["312711"] = {
      Name = "312711",
      ID = 312711,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "312711_LOC_Name", "海上泡沫"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "312711_LOC_Desc", "每当骑乘者获得治疗时，己方全队会获得<Chara_Pink_Regular_20>$Parameter_Buff0:[32127111]*100#1$%</>的伤害提高，每<Chara_Pink_Regular_20>^C_2^</>秒最多可叠加一次，每层独立计时，最多可叠加<Chara_Pink_Regular_20>^C_8^</>层。\n\n<VehicleStage$1273,1>S级车改造1解锁：骑乘者为{CharName}时，治疗效率提高<Chara_Pink_Regular_20>$Parameter_0:[3127111]*100#1$%</>，自身能存储的生命值上限额外提高<Chara_Pink_Regular_20>$Parameter_1:[3127111]*100#1$%</>生命上限。<VehicleStage/>\n\n<VehicleStage$1273,3>S级车改造3解锁：骑乘者为{CharName}时，<Chara_Pink_Regular_20>【溺毙之人的苏生】</>命中至多<Chara_Pink_Regular_20>^C_2^</>名克制目标时，对其额外削减<Chara_Pink_Regular_20>^C_2^</>点韧性，并造成自身生命上限<Chara_Pink_Regular_20>^C_6.6^%</>的伤害。<VehicleStage/>"),
      AbilityID = 3127111,
      Type = 6
    },
    ["312111"] = {
      Name = "312111",
      ID = 312111,
      LOC_Name = FLocText("VehiclePassiveSkillCfgClient", "312111_LOC_Name", "赫与卡"),
      LOC_Desc = FLocText("VehiclePassiveSkillCfgClient", "312111_LOC_Desc", "每当绝技从牌库中抵达手牌时，骑乘者的攻击力提高<Chara_Pink_Regular_20>$Parameter_Buff0:[23121111]*100#1$%</>，持续<Chara_Pink_Regular_20>^C_15^</>秒，当此效果叠加至<Chara_Pink_Regular_20>^C_2^</>层时，骑乘者的攻击力提高<Chara_Pink_Regular_20>$Parameter_Buff0:[23121111]*100+Parameter_Buff1:[23121111]*100#1$%</>。\n\n<VehicleStage$1213,1>S级车改造1解锁：骑乘者为{CharName}时，<Chara_Pink_Regular_20>【爆裂弹】</>与<Chara_Pink_Regular_20>【爆裂弹+】</>会随机对一名敌人造成<Chara_Pink_Regular_20>$Parameter_0:[3121112]*100#1$%</>攻击力的伤害，优先攻击可造成克制伤害的敌方单位。<VehicleStage/>\n\n<VehicleStage$1213,3>S级车改造3解锁：骑乘者为{CharName}时，<Chara_Pink_Regular_20>【爆裂弹】</>与<Chara_Pink_Regular_20>【爆裂弹+】</>的暴击伤害提高<Chara_Pink_Regular_20>^C_22.9^%</>。<VehicleStage/>"),
      AbilityID = 3121111,
      Type = 6
    }
  }
}
