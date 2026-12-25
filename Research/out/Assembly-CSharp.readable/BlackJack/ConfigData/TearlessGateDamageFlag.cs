using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateDamageFlag
{
	[OriginalName("TearlessGateDamageFlag_Unknow")]
	TearlessGateDamageFlag_Unknow = 0,
	[OriginalName("TearlessGateDamageFlag_Absolute")]
	TearlessGateDamageFlag_Absolute = 1,
	[OriginalName("TearlessGateDamageFlag_Random")]
	TearlessGateDamageFlag_Random = 2,
	[OriginalName("TearlessGateDamageFlag_ChasingStrike")]
	TearlessGateDamageFlag_ChasingStrike = 4,
	[OriginalName("TearlessGateDamageFlag_MaxHpPercent")]
	TearlessGateDamageFlag_MaxHpPercent = 8
}
