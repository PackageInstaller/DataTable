using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EBattlePropertyTag
{
	[Description("[属性Tag]无Tag")]
	None = 0,
	[Description("[属性Tag]普攻")]
	NormalAttack = 300,
	[Description("[属性Tag]重击")]
	Skill1 = 301,
	[Description("[属性Tag]技能")]
	Skill2 = 302,
	[Description("[属性Tag]大招")]
	UltraSkill = 303,
	[Description("[属性Tag]闪A")]
	EvadeAttack = 304,
	[Description("[属性Tag]弹反反击")]
	ReboundCounterattack = 305,
	[Description("[属性Tag]极限反击")]
	EvadeBoostAttack = 306,
	[Description("[属性Tag]Overdrive")]
	Overdrive = 307,
	[Description("[属性Tag]调谐伤害")]
	Disorder = 308,
	[Description("[属性Tag]宠物技能")]
	PetSkill = 309,
	[Description("[属性Tag]宠物大招")]
	PetUltraSkill = 310,
	[Description("[属性Tag]宠物合击")]
	PetJointStrikeSkill = 311,
	[Description("[属性Tag]Dot伤害")]
	DotDamage = 312,
	[Description("[属性Tag]真实伤害")]
	RealDamage = 313,
	[Description("[属性Tag]下落攻击")]
	AerialAttack = 314,
	[Description("[属性Tag]入场技能")]
	EnterSkill = 315,
	[Description("[属性Tag]留场技能")]
	ExitSkill = 316,
	[Description("[属性Tag]治疗")]
	Heal = 21,
	[Description("火属性")]
	Fire = 31,
	[Description("风属性")]
	Wind = 32,
	[Description("地属性")]
	Earth = 33,
	[Description("木属性")]
	Wood = 34,
	[Description("冰属性")]
	Ice = 35,
	[Description("水属性")]
	Aqua = 36,
	[Description("雷属性")]
	Thunder = 37,
	[Description("光属性")]
	Lumiere = 38,
	[Description("暗属性")]
	Dark = 39,
	[Description("雷电球")]
	ThunderBall = 317,
	[Description("[属性Tag]攻城")]
	Siege = 318
}
