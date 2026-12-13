using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SkillFlag
{
	[OriginalName("SkillFlag_Unknow")]
	SkillFlag_Unknow = 0,
	[OriginalName("SkillFlag_DoubleHitEnable")]
	SkillFlag_DoubleHitEnable = 1,
	[OriginalName("SkillFlag_ChasingStrikeEnable")]
	SkillFlag_ChasingStrikeEnable = 2,
	[OriginalName("SkillFlag_DodgeEnable")]
	SkillFlag_DodgeEnable = 4,
	[OriginalName("SkillFlag_Vampire")]
	SkillFlag_Vampire = 8,
	[OriginalName("SkillFlag_HealByVampire")]
	SkillFlag_HealByVampire = 16,
	[OriginalName("SkillFlag_ProtectIgnore")]
	SkillFlag_ProtectIgnore = 32,
	[OriginalName("SkillFlag_DamageReboundIgnore")]
	SkillFlag_DamageReboundIgnore = 64,
	[OriginalName("SkillFlag_SilentEnable")]
	SkillFlag_SilentEnable = 128,
	[OriginalName("SkillFlag_DoubleHitInevitable")]
	SkillFlag_DoubleHitInevitable = 256,
	[OriginalName("SkillFlag_ChasingStrikeInevitable")]
	SkillFlag_ChasingStrikeInevitable = 512,
	[OriginalName("SkillFlag_FightBackDisableTarget")]
	SkillFlag_FightBackDisableTarget = 1024,
	[OriginalName("SkillFlag_Face2Face")]
	SkillFlag_Face2Face = 2048,
	[OriginalName("SkillFlag_DamageShare")]
	SkillFlag_DamageShare = 4096,
	[OriginalName("SkillFlag_NormalStandard")]
	SkillFlag_NormalStandard = 2055,
	[OriginalName("SkillFlag_NormalStandardPro")]
	SkillFlag_NormalStandardPro = 2087,
	[OriginalName("SkillFlag_NormalStandardNoFace2Face")]
	SkillFlag_NormalStandardNoFace2Face = 7,
	[OriginalName("SkillFlag_SkillStandard")]
	SkillFlag_SkillStandard = 2208,
	[OriginalName("SkillFlag_NoDamageOrAreaStandard")]
	SkillFlag_NoDamageOrAreaStandard = 160,
	[OriginalName("SkillFlag_NormaDoubleHit")]
	SkillFlag_NormaDoubleHit = 2309,
	[OriginalName("SkillFlag_NormalChasingStrike")]
	SkillFlag_NormalChasingStrike = 2566,
	[OriginalName("SkillFlag_AreaShare")]
	SkillFlag_AreaShare = 4256
}
