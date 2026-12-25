using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum AISkillCastType
{
	[OriginalName("AISkillCastType_Null")]
	AISkillCastType_Null,
	[OriginalName("AISkillCastType_Normal")]
	AISkillCastType_Normal,
	[OriginalName("AISkillCastType_Ougi")]
	AISkillCastType_Ougi,
	[OriginalName("AISkillCastType_Predict")]
	AISkillCastType_Predict
}
