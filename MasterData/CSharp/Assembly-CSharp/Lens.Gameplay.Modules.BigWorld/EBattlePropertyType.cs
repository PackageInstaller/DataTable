using System;
using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EBattlePropertyType
{
	None = 0,
	[Description("攻击")]
	ATK = 1,
	[Description("-")]
	[Obsolete]
	MATK = 2,
	[Description("防御")]
	DEF = 3,
	[Description("-")]
	[Obsolete]
	MDEF = 4,
	[Description("生命上限")]
	MAXHP = 5,
	[Description("能量上限")]
	MAXSP = 6,
	[Description("暴击率")]
	CRI = 7,
	[Description("暴击伤害")]
	CRI_DMG = 8,
	[Description("伤害增幅")]
	SHOOT_DMGUP = 21,
	[Description("受伤减免")]
	SUFFER_DMGDOWN = 22,
	[Description("治疗加成")]
	SHOOT_HEALUP = 23,
	[Description("受到治疗加成")]
	SUFFER_HEALUP = 24,
	[Description("-")]
	[Obsolete]
	PHYSICAL_SHOOTDMGUP = 25,
	[Description("-")]
	[Obsolete]
	PHYSICAL_SUFFERDMGDOWN = 26,
	[Description("-")]
	[Obsolete]
	MAGIC_SHOOTDMGDUP = 27,
	[Description("-")]
	[Obsolete]
	MAGIC_SUFFERDMGDOWN = 28,
	[Description("防御百分比穿透")]
	PERPIERCING = 29,
	[Description("-")]
	[Obsolete]
	PERMPIERCING = 30,
	[Description("吸血系数")]
	LEECH = 31,
	[Description("反弹系数")]
	REBOUND = 32,
	[Description("冷却减少")]
	COLDDOWN = 33,
	[Description("重量")]
	MASS = 34,
	[Description("战斗外走路速度")]
	WALK_SPEED_WORLD = 35,
	[Description("疾跑速度")]
	FASTRUN_SPEEDFACTOR = 36,
	[Description("战斗中跑步速度")]
	RUN_SPEED_BATTLE = 37,
	[Description("engage速度")]
	ENGAGE_SPEED = 38,
	[Description("坐骑跳跃高度")]
	MOUNT_JUMP_HEIGHT = 39,
	[Description("坐骑跳跃距离")]
	MOUNT_JUMP_DISTANCE = 40,
	[Description("战斗中走路速度")]
	WALK_SPEED_BATTLE = 41,
	[Description("战斗外跑步速度")]
	RUN_SPEED_WORLD = 42,
	[Description("坐骑能否跳跃")]
	PET_MOUNT_OPERATEJUMPSTATE = 43,
	[Description("坐骑能否冲刺")]
	PET_MOUNT_DODGE = 44,
	[Description("移动速度修正属性")]
	SPEED_RATIO = 45,
	[Description("坐骑地面移动速度百分比")]
	PER_SPEED_RUN = 46,
	[Description("坐骑飞行移动速度百分比")]
	PER_SPEED_FLY = 47,
	[Description("坐骑游泳移动速度百分比")]
	PER_SPEED_SWIM = 48,
	[Description("坐骑潜水移动速度百分比")]
	PER_SPEED_DIVE = 49,
	[Description("无属性伤害增幅")]
	NORMAL_SHOOTDMGUP = 51,
	[Description("火属性伤害增幅")]
	FIRE_SHOOTDMGUP = 52,
	[Description("风属性伤害增幅")]
	WIND_SHOOTDMGUP = 53,
	[Description("地属性伤害增幅")]
	EARTH_SHOOTDMGUP = 54,
	[Description("木属性伤害增幅")]
	WOOD_SHOOTDMGUP = 55,
	[Description("冰属性伤害增幅")]
	ICE_SHOOTDMGUP = 56,
	[Description("水属性伤害增幅")]
	WATER_SHOOTDMGUP = 57,
	[Description("雷属性伤害增幅")]
	ELEC_SHOOTDMGUP = 58,
	[Description("光属性伤害增幅")]
	LIGHT_SHOOTDMGUP = 59,
	[Description("暗属性伤害增幅")]
	DARK_SHOOTDMGUP = 60,
	[Description("无属性伤害减免")]
	NORMAL_DEFENSE = 61,
	[Description("火属性伤害减免")]
	FIRE_DEFENSE = 62,
	[Description("风属性伤害减免")]
	WIND_DEFENSE = 63,
	[Description("地属性伤害减免")]
	EARTH_DEFENSE = 64,
	[Description("木属性伤害减免")]
	WOOD_DEFENSE = 65,
	[Description("冰属性伤害减免")]
	ICE_DEFENSE = 66,
	[Description("水属性伤害减免")]
	WATER_DEFENSE = 67,
	[Description("雷属性伤害减免")]
	ELEC_DEFENSE = 68,
	[Description("光属性伤害减免")]
	LIGHT_DEFENSE = 69,
	[Description("暗属性伤害减免")]
	DARK_DEFENSE = 70,
	[Description("爆伤减免")]
	CRI_SUFFERDMGDOWN = 101,
	[Description("减暴率")]
	CRI_DEFENSE = 102,
	[Description("转向速度")]
	STEERINGSPEED = 103,
	[Description("轻型投掷物格挡率")]
	BLOCKTHROWS = 104,
	[Description("能量回复增幅")]
	SPGETUP = 105,
	[Description("士兵群体伤害减免")]
	SOLDIER_SUFFERAOEDMGDOWN = 106,
	[Description("物理防御固定穿透")]
	PIERCING = 107,
	[Description("魔法防御固定穿透")]
	[Obsolete]
	MPIERCING = 108,
	[Description("每秒生命回复")]
	HPR_SEC = 109,
	[Description("每秒能量回复")]
	SPR_SEC = 110,
	[Description("护盾值")]
	SHIELD = 111,
	[Description("威胁值")]
	THREAT = 112,
	[Description("基础打断优先级")]
	InterruptionLevel = 113,
	[Description("进攻token")]
	ATTACK_TOKEN = 114,
	[Description("冷却缩减_全技能")]
	CD_SKILL = 115,
	[Description("冷却缩减_普攻")]
	CD_SKILL_1 = 116,
	[Description("冷却缩减_重击")]
	CD_SKILL_2 = 117,
	[Description("冷却缩减_E技能")]
	CD_SKILL_3 = 118,
	[Description("冷却缩减_大招")]
	CD_SKILL_4 = 119,
	[Description("冷却缩减_槽位5")]
	CD_SKILL_5 = 120,
	[Description("反击阈值")]
	COUNTER_THRESHOLD = 121,
	[Description("施加护盾系数")]
	SHOOT_SHIELDUP = 122,
	[Description("受护盾系数")]
	SUFFER_SHIELDUP = 123,
	[Description("护盾强效")]
	SHIELD_DEFENSE = 124,
	[Description("普通攻击伤害系数")]
	ATTACK_SHOOTDMGUP = 125,
	[Description("受普通攻击伤害系数")]
	ATTACK_SUFFERDMGDOWN = 126,
	[Description("重击伤害系数")]
	CHARGEDATTACK_SHOOTDMGUP = 127,
	[Description("受重击伤害系数")]
	CHARGEDATTACK_SUFFERDMGDOWN = 128,
	[Description("技能伤害系数")]
	SKILL_SHOOTDMGUP = 129,
	[Description("受技能伤害系数")]
	SKILL_SUFFERDMGDOWN = 130,
	[Description("下落攻击伤害系数")]
	AERIALATTACK_SHOOTDMGUP = 131,
	[Description("受下落攻击伤害系数")]
	AERIALATTACK_SUFFERDMGDOWN = 132,
	[Description("大招伤害系数")]
	ULTRAATTACK_SHOOTDMGUP = 133,
	[Description("受大招伤害系数")]
	ULTRAATTACK_SUFFERDMGDOWN = 134,
	[Description("急速能量")]
	SWITCHENERGY = 135,
	[Description("急速能量上限")]
	SWITCHENERGY_LIMIT = 136,
	[Description("急速能量回复速率")]
	SWITCHENERGY_RECOVERYRATE = 137,
	[Description("火属性残响抗性")]
	FIRE_REVERBERATIONDEFENSE = 138,
	[Description("风属性残响抗性")]
	WIND_REVERBERATIONDEFENSE = 139,
	[Description("地属性残响抗性")]
	EARTH_REVERBERATIONDEFENSE = 140,
	[Description("木属性残响抗性")]
	WOOD_REVERBERATIONDEFENSE = 141,
	[Description("冰属性残响抗性")]
	ICE_REVERBERATIONDEFENSE = 142,
	[Description("水属性残响抗性")]
	WATER_REVERBERATIONDEFENSE = 143,
	[Description("雷属性残响抗性")]
	ELEC_REVERBERATIONDEFENSE = 144,
	[Description("光属性残响抗性")]
	LIGHT_REVERBERATIONDEFENSE = 145,
	[Description("暗属性残响抗性")]
	DARK_REVERBERATIONDEFENSE = 146,
	[Description("全属性残响抗性")]
	ALL_REVERBERATIONDEFENSE = 147,
	[Description("火属性残响穿透系数")]
	FIRE_REVERBERATIONPIERCING = 148,
	[Description("风属性残响穿透系数")]
	WIND_REVERBERATIONPIERCING = 149,
	[Description("地属性残响穿透系数")]
	EARTH_REVERBERATIONPIERCING = 150,
	[Description("木属性残响穿透系数")]
	WOOD_REVERBERATIONPIERCING = 151,
	[Description("冰属性残响穿透系数")]
	ICE_REVERBERATIONPIERCING = 152,
	[Description("水属性残响穿透系数")]
	WATER_REVERBERATIONPIERCING = 153,
	[Description("雷属性残响穿透系数")]
	ELEC_REVERBERATIONPIERCING = 154,
	[Description("光属性残响穿透系数")]
	LIGHT_REVERBERATIONPIERCING = 155,
	[Description("暗属性残响穿透系数")]
	DARK_REVERBERATIONPIERCING = 156,
	[Description("全属性残响穿透系数")]
	ALL_REVERBERATIONPIERCING = 157,
	[Description("冷却缩减_槽位206")]
	CD_SKILL_206 = 158,
	[Description("弱点值上限")]
	WEAKNESS_POINT_MAX = 201,
	[Description("break吸收率")]
	WDM_PHYSICAL = 202,
	[Description("-")]
	[Obsolete]
	WDM_MAGIC = 203,
	[Description("弱点伤害倍率_治疗")]
	WDM_HEAL = 204,
	[Description("弱点伤害倍率_无属性")]
	WDM_NORMAL = 205,
	[Description("弱点伤害倍率_火")]
	WDM_FIRE = 206,
	[Description("弱点伤害倍率_风")]
	WDM_WIND = 207,
	[Description("弱点伤害倍率_地")]
	WDM_EARTH = 208,
	[Description("弱点伤害倍率_木")]
	WDM_WOOD = 209,
	[Description("弱点伤害倍率_冰")]
	WDM_ICE = 210,
	[Description("弱点伤害倍率_水")]
	WDM_WATER = 211,
	[Description("弱点伤害倍率_雷")]
	WDM_ELEC = 212,
	[Description("弱点伤害倍率_光")]
	WDM_LIGHT = 213,
	[Description("弱点伤害倍率_暗")]
	WDM_DARK = 214,
	[Description("弱点伤害_最小值")]
	WDM_MIN = 215,
	[Description("弱点伤害_最大值")]
	WDM_MAX = 216,
	[Description("弱点复原延迟")]
	WP_RECOVERY_DELAY = 217,
	[Description("复原弱点的速率")]
	WP_RECOVERY_RATE = 218,
	[Description("弱点持续时间")]
	WP_BREAK_TIME = 219,
	[Description("弱点结束状态持续时间")]
	WP_BREAK_END_TIME = 220,
	[Description("break受伤增幅")]
	WP_BREAK_DMGUP = 221,
	[Description("break效率")]
	WDM_TAG_HEAVYATTACK = 222,
	[Description("弱点击破万分比")]
	WP_BREAK_PERCENT = 223,
	[Description("弱点韧性")]
	WP_BREAK_TOUGH = 224,
	[Description("全闪避")]
	DODGE = 225,
	[Description("能量自动回复值（后台）")]
	SPR_SEC_BACK = 226,
	[Description("能量自动回复增幅")]
	SPRET_AUTO = 227,
	[Description("能量攻击回复增幅")]
	SPGETUP_ATK = 228,
	[Description("超限强度")]
	MASTERY = 229,
	[Description("破韧值")]
	BREAK_VALUE = 230,
	[Description("超限会心率")]
	MASTERY_INC = 231,
	[Description("克制伤害倍率")]
	RESTRAINT_DAMAGE_RATE = 232,
	[Description("被克制伤害倍率")]
	BE_RESTRAINT_DAMAGE_RATE = 233,
	[Description("Break受到非超限伤害增幅")]
	WP_BREAK_DIRECT_DMGUP = 234,
	[Description("普攻间隔")]
	SKILL1_CD = 301,
	[Description("宠物重整时间")]
	PET_REBORN = 302,
	[Description("宠物解谜属性")]
	PET_PUZZLETYPE = 303,
	[Description("cost值")]
	KIBO_COST = 304,
	[Description("cost最大值")]
	KIBO_MAX = 305,
	[Description("cost增长速率（S）")]
	KIBO_RECOVERY_SPEED = 306,
	[Description("关卡初始COST值")]
	KIBO_COST_INIT = 307,
	[Description("反击值增长持续时间(s)")]
	AICA_VALUE_INCDURATION = 401,
	[Description("反击值维持持续时间(s)")]
	AICA_VALUE_KEEPDURATION = 402,
	[Description("反击值减少速度(s)")]
	AICA_VALUE_DECSPEED = 403,
	[Description("反击阈值浮动百分比")]
	AICA_RANDOMRANGE = 404,
	[Description("勇武")]
	ROGUE_IMPLEMENTATION = 501,
	[Description("聪颖")]
	ROGUE_PERCEPTION = 502,
	[Description("共情")]
	ROGUE_APPERCEIVE = 503,
	[Description("熵值获取调整值")]
	ROGUE_TURBULENCEGET = 504,
	[Description("闭弦获取率")]
	ROGUE_VOIDGOLDGET = 505,
	[Description("购买道具折扣")]
	ROGUE_DISCOUNT = 506,
	[Description("选择数量")]
	ROGUE_CHOICENUM = 507,
	[Description("重投次数")]
	ROGUE_REROLLNUM = 508,
	[Description("经验获取调整值")]
	ROGUE_INFOFLOWGET = 509,
	[Description("虚金数量")]
	ROGUE_VOIDGOLD = 510,
	[Description("信息流数量")]
	ROGUE_INFOFLOW = 511,
	[Description("扰动率数量")]
	ROGUE_TURBULENCE = 512,
	[Description("极限反击伤害")]
	ROGUE_DODGEATTACK = 513,
	[Description("奇波特技冷却缩减")]
	ROGUE_KIBO_SKILLCD = 514,
	[Description("奇波攻击")]
	ROGUE_KIBO_ATK = 515,
	[Description("奇波生命上限")]
	ROGUE_KIBO_MAXHP = 516,
	[Description("奇波暴击率")]
	ROGUE_KIBO_CRI = 517,
	[Description("奇波暴击伤害")]
	ROGUE_KIBO_CRI_DMG = 518,
	[Description("坐骑饱食度消耗地面")]
	MOUNT_MOVECOST_RUN = 601,
	[Description("坐骑饱食度消耗飞行")]
	MOUNT_MOVECOST_FLY = 602,
	[Description("坐骑饱食度消耗游泳")]
	MOUNT_MOVECOST_SWIM = 603,
	[Description("坐骑饱食度消耗潜水")]
	MOUNT_MOVECOST_DIVE = 604,
	[Description("坐骑饱食度消耗滑翔")]
	MOUNT_MOVECOST_GLIDE = 605,
	[Description("闪光奇波")]
	PET_SPECIAL = 997,
	[Description("击飞等级")]
	FLY_LEVEL = 998,
	[Description("抗冲击力")]
	IMPACT_RESISTANCE = 999,
	[Description("攻击_百分比")]
	PER_ATK = 1001,
	[Description("-")]
	PER_MATK = 1002,
	[Description("防御_百分比")]
	PER_DEF = 1003,
	[Description("-")]
	PER_MDEF = 1004,
	[Description("生命上限_百分比")]
	PER_MAXHP = 1005,
	[Description("重量_百分比")]
	PER_MASS = 1006,
	[Description("移动速度_百分比")]
	PER_SPEED = 1007,
	[Description("攻击_额外值")]
	EXTRA_ATK = 2001,
	[Description("-")]
	EXTRA_MATK = 2002,
	[Description("防御_额外值")]
	EXTRA_DEF = 2003,
	[Description("-")]
	EXTRA_MDEF = 2004,
	[Description("生命上限_额外值")]
	EXTRA_MAXHP = 2005,
	[Description("重量_额外值")]
	EXTRA_MASS = 2006,
	[Description("移动速度_额外值")]
	EXTRA_SPEED = 2007
}
