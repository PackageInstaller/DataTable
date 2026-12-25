using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum EthnicType
{
	[OriginalName("EthnicType_Human")]
	EthnicType_Human,
	[OriginalName("EthnicType_Beast")]
	EthnicType_Beast,
	[OriginalName("EthnicType_Demon")]
	EthnicType_Demon,
	[OriginalName("EthnicType_Monster")]
	EthnicType_Monster
}
