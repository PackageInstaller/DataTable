using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum AttackStrengthType
{
	[OriginalName("AttackStrengthType_None")]
	AttackStrengthType_None,
	[OriginalName("AttackStrengthType_Lit")]
	AttackStrengthType_Lit,
	[OriginalName("AttackStrengthType_Med")]
	AttackStrengthType_Med,
	[OriginalName("AttackStrengthType_Hvy")]
	AttackStrengthType_Hvy
}
