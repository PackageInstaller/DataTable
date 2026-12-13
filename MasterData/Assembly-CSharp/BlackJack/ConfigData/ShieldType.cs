using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ShieldType
{
	[OriginalName("ShieldType_HpShield")]
	ShieldType_HpShield,
	[OriginalName("ShieldType_SpecialShield")]
	ShieldType_SpecialShield
}
