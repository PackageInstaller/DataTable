using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SkillEffectType
{
	[OriginalName("SkillEffectType_Damage")]
	SkillEffectType_Damage,
	[OriginalName("SkillEffectType_ExtraMove")]
	SkillEffectType_ExtraMove,
	[OriginalName("SkillEffectType_Heal")]
	SkillEffectType_Heal,
	[OriginalName("SkillEffectType_DirDamage")]
	SkillEffectType_DirDamage,
	[OriginalName("SkillEffectType_ExtraMoveHeal")]
	SkillEffectType_ExtraMoveHeal,
	[OriginalName("SkillEffectType_ExtraMoveDamage")]
	SkillEffectType_ExtraMoveDamage,
	[OriginalName("SkillEffectType_BounceDamage")]
	SkillEffectType_BounceDamage,
	[OriginalName("SkillEffectType_BounceHeal")]
	SkillEffectType_BounceHeal,
	[OriginalName("SkillEffectType_None")]
	SkillEffectType_None
}
