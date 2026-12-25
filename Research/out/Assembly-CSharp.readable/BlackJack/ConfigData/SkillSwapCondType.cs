using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SkillSwapCondType
{
	[OriginalName("SkillSwapCondType_Unknow")]
	SkillSwapCondType_Unknow,
	[OriginalName("SkillSwapCondType_KillTarget")]
	SkillSwapCondType_KillTarget,
	[OriginalName("SkillSwapCondType_Damage")]
	SkillSwapCondType_Damage,
	[OriginalName("SkillSwapCondType_Wait")]
	SkillSwapCondType_Wait,
	[OriginalName("SkillSwapCondType_CooperateDefend")]
	SkillSwapCondType_CooperateDefend,
	[OriginalName("SkillSwapCondType_CooperateAttack")]
	SkillSwapCondType_CooperateAttack,
	[OriginalName("SkillSwapCondType_DoubleHit")]
	SkillSwapCondType_DoubleHit,
	[OriginalName("SkillSwapCondType_AttackFast")]
	SkillSwapCondType_AttackFast,
	[OriginalName("SkillSwapCondType_FightBack")]
	SkillSwapCondType_FightBack,
	[OriginalName("SkillSwapCondType_ChasingStrike")]
	SkillSwapCondType_ChasingStrike,
	[OriginalName("SkillSwapCondType_UseSkill")]
	SkillSwapCondType_UseSkill,
	[OriginalName("SkillSwapCondType_BufTrigger")]
	SkillSwapCondType_BufTrigger,
	[OriginalName("SkillSwapCondType_BufAttach")]
	SkillSwapCondType_BufAttach,
	[OriginalName("SkillSwapCondType_BufDetach")]
	SkillSwapCondType_BufDetach
}
