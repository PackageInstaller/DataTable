using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SkillAngerRaiseCondType
{
	[OriginalName("SkillAngerRaiseCondType_Unknow")]
	SkillAngerRaiseCondType_Unknow,
	[OriginalName("SkillAngerRaiseCondType_KillTarget")]
	SkillAngerRaiseCondType_KillTarget,
	[OriginalName("SkillAngerRaiseCondType_Damage")]
	SkillAngerRaiseCondType_Damage,
	[OriginalName("SkillAngerRaiseCondType_Wait")]
	SkillAngerRaiseCondType_Wait,
	[OriginalName("SkillAngerRaiseCondType_CooperateDefend")]
	SkillAngerRaiseCondType_CooperateDefend,
	[OriginalName("SkillAngerRaiseCondType_CooperateAttack")]
	SkillAngerRaiseCondType_CooperateAttack,
	[OriginalName("SkillAngerRaiseCondType_DoubleHit")]
	SkillAngerRaiseCondType_DoubleHit,
	[OriginalName("SkillAngerRaiseCondType_AttackFast")]
	SkillAngerRaiseCondType_AttackFast,
	[OriginalName("SkillAngerRaiseCondType_FightBack")]
	SkillAngerRaiseCondType_FightBack,
	[OriginalName("SkillAngerRaiseCondType_ChasingStrike")]
	SkillAngerRaiseCondType_ChasingStrike,
	[OriginalName("SkillAngerRaiseCondType_ActorDead")]
	SkillAngerRaiseCondType_ActorDead,
	[OriginalName("SkillAngerRaiseCondType_Injured")]
	SkillAngerRaiseCondType_Injured,
	[OriginalName("SkillAngerRaiseCondType_Treat")]
	SkillAngerRaiseCondType_Treat,
	[OriginalName("SkillAngerRaiseCondType_NoDirectDamage")]
	SkillAngerRaiseCondType_NoDirectDamage,
	[OriginalName("SkillAngerRaiseCondType_Critical")]
	SkillAngerRaiseCondType_Critical,
	[OriginalName("SkillAngerRaiseCondType_AtSPLandform")]
	SkillAngerRaiseCondType_AtSPLandform,
	[OriginalName("SkillAngerRaiseCondType_CombatWithTargetHasSpecialBuff")]
	SkillAngerRaiseCondType_CombatWithTargetHasSpecialBuff,
	[OriginalName("SkillAngerRaiseCondType_Dodge")]
	SkillAngerRaiseCondType_Dodge
}
