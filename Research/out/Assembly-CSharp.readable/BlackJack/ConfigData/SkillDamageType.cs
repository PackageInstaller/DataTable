using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SkillDamageType
{
	[OriginalName("SkillDamageType_None")]
	SkillDamageType_None,
	[OriginalName("SkillDamageType_Physic")]
	SkillDamageType_Physic,
	[OriginalName("SkillDamageType_Magic")]
	SkillDamageType_Magic,
	[OriginalName("SkillDamageType_Absolute")]
	SkillDamageType_Absolute,
	[OriginalName("SkillDamageType_Heal")]
	SkillDamageType_Heal,
	[OriginalName("SkillDamageType_KillMe")]
	SkillDamageType_KillMe,
	[OriginalName("SkillDamageType_SpecialAbsolute")]
	SkillDamageType_SpecialAbsolute,
	[OriginalName("SkillDamageType_ShieldHeal")]
	SkillDamageType_ShieldHeal
}
