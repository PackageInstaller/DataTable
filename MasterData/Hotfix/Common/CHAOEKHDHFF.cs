using System.ComponentModel;

public enum CHAOEKHDHFF
{
	eNone = 0,
	[Description("属性百分比")]
	ePropPercent = 1,
	[Description("是否在掩体内")]
	eIsInCover = 2,
	[Description("是否在高地")]
	eIsInHighland = 3,
	[Description("是否拥有类型buff")]
	eHasTypeBuff = 4,
	[Description("是否拥有特定buff")]
	eHasBuff = 5,
	[Description("友军数量")]
	eAlliesCount = 6,
	[Description("敌人数量")]
	eEnemyCount = 7,
	[Description("距离")]
	eDistance = 8,
	[Description("检查template id")]
	eCheckTemplateId = 9,
	[Description("检测死亡")]
	eCheckDeath = 10,
	[Description("检测区域内敌人数量（原creation特定使用")]
	eCheckAreaEnemy = 11,
	[Description("阵营")]
	eStageSide = 12,
	[Description("属性克制")]
	eElementRestraint = 13,
	[Description("召唤物检测")]
	eSummonedCheck = 14,
	[Description("召唤物数量检测")]
	eSummonedCount = 15,
	[Description("检测角色元素属性")]
	eElement = 16,
	[Description("检测角色职业属性")]
	eDuty = 17,
	[Description("是否在同一平面")]
	eIsInSameLand = 18,
	[Description("检测导染值")]
	ePotential = 19,
	[Description("检测掩体数量")]
	eCoverDetected = 21,
	[Description("角色属性与具体值比较")]
	ePropFixed = 22,
	[Description("检测法术场")]
	eMagicFieldDetected = 23,
	[Description("百分比属性比较")]
	ePropCompare = 24,
	[Description("飞行状态检测")]
	eFlyStateDetected = 25,
	[Description("技能cd检测")]
	eSkillCdDetected = 26,
	[Description("属性差值比较")]
	ePropDiffCompare = 27,
	[Description("怪物和召唤物阵营检测")]
	eEnemyCampDetected = 28,
	[Description("元素弱点检测")]
	eHasWeakElement = 29,
	[Description("指定阵营buff检测")]
	eStageBuff = 30,
	[Description("是否拥有指定class的buff")]
	eHasClassBuff = 31,
	[Description("武器元素弱点检测")]
	eHasWeaponWeakElement = 32,
	[Description("检测周围是否无掩体")]
	eCheckHasCover = 33,
	[Description("检测方向")]
	eTargetDirection = 34,
	[Description("判断敌人级别")]
	eEnemyRank = 35,
	[Description("检测父子结构")]
	eDetectMultiAndBody = 36,
	[Description("判断剩余特攻次数(弃用)")]
	eLastAtkCount = 37,
	[Description("检查单位类型")]
	eCheckRoleType = 38,
	[Description("肉鸽流派类型")]
	eRougeBattleStyle = 39,
	[Description("回合数判定")]
	eCampTurnCompare = 40,
	[Description("检测延迟伤害量")]
	eCheckDivideDmg = 41,
	[Description("判断目标枪种")]
	eTargetGunType = 42,
	[Description("判定敌方类型")]
	eEnemyType = 43,
	[Description("判定单位元素数量")]
	eSpecificObjectsByElement = 44,
	[Description("目标所在战场")]
	TargetBattlefield = 45,
	[Description("是否拥有特定Tag")]
	HasSpecifyTag = 46,
	[Description("判断目标自定义怪物类型")]
	eEnemyTypeCustomize = 47,
	[Description("判断技能的已使用次数")]
	eAbilityCastCountInRound = 48,
	[Description("是否为特定魂技人形")]
	IsSpecificSoulGun = 49,
	eMax = 50
}
