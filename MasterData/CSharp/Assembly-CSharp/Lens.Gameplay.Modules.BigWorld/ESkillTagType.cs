using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ESkillTagType
{
	None = 0,
	[Description("角色普攻")]
	NormalAttack = 1,
	[Description("角色重击")]
	WhackAttack = 2,
	[Description("角色小技能")]
	NormalSkill = 3,
	[Description("角色大招")]
	UltraSkill = 4,
	[Description("角色指挥技能")]
	PetCommandSkill = 5,
	[Description("角色闪避")]
	Dodge = 6,
	[Description("角色跳跃")]
	Jump = 7,
	[Description("角色流场技")]
	ExitSkill = 8,
	[Description("角色下落攻击")]
	AerialAttack = 9,
	[Description("角色闪击")]
	FlashSkill = 10,
	[Description("角色极限反击")]
	ExtremityAttack = 11,
	[Description("角色完美闪避")]
	PerfectDodge = 12,
	[Description("宠物小技能")]
	PetNormalSkill = 13,
	[Description("宠物大招")]
	PetUltraSkill = 14,
	[Description("宠物合击技能")]
	PetJointStrikeSkill = 15,
	[Description("宠物break技能")]
	PetBreakSkill = 16,
	[Description("宠物特性技能")]
	PetPassiveSkill = 21,
	[Description("角色合击技能")]
	HeroJointStrikeSkill = 17,
	[Description("反制技-精准防御")]
	CountermeasuresDefenseSkill = 18,
	[Description("反制技-完美招架")]
	CountermeasuresPerfectDefenseSkill = 19,
	[Description("反制技-集中闪避")]
	CountermeasuresDodge = 20,
	[Description("角色入场技")]
	EntrySkill = 22,
	[Description("角色蓄力")]
	ChargeSkill = 23,
	[Description("元素属性-无")]
	DamageElementalTypeNone = 100,
	[Description("元素属性-火")]
	DamageElementalTypeFire = 101,
	[Description("元素属性-风")]
	DamageElementalTypeWind = 102,
	[Description("元素属性-地")]
	DamageElementalTypeEarth = 103,
	[Description("元素属性-木")]
	DamageElementalTypeWood = 104,
	[Description("元素属性-冰")]
	DamageElementalTypeIce = 105,
	[Description("元素属性-水")]
	DamageElementalTypeAqua = 106,
	[Description("元素属性-雷")]
	DamageElementalTypeThunder = 107,
	[Description("元素属性-光")]
	DamageElementalTypeLumiere = 108,
	[Description("元素属性-暗")]
	DamageElementalTypeDark = 109,
	[Description("元素触发")]
	ElementTriggerSkill = 200,
	[Description("长按预瞄轨迹")]
	TrajectoryPreview = 201,
	[Description("装备技能")]
	EquipmentSkill = 202,
	[Description("boss关键技能")]
	BossKeySkill = 900,
	[Description("boss无敌技能")]
	BossInvincibleSkill = 901,
	[Description("boss召唤技能")]
	BossSummonSkill = 902,
	[Description("boss切换形态")]
	BossChangeState = 903
}
