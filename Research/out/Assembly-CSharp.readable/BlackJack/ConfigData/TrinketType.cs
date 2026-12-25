using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TrinketType
{
	[OriginalName("TrinketType_None")]
	TrinketType_None,
	[OriginalName("TrinketType_PhysAtk")]
	TrinketType_PhysAtk,
	[OriginalName("TrinketType_MagicAtk")]
	TrinketType_MagicAtk,
	[OriginalName("TrinketType_Healing")]
	TrinketType_Healing,
	[OriginalName("TrinketType_PhysDef")]
	TrinketType_PhysDef,
	[OriginalName("TrinketType_MagicDef")]
	TrinketType_MagicDef,
	[OriginalName("TrinketType_HP")]
	TrinketType_HP,
	[OriginalName("TrinketType_Common")]
	TrinketType_Common
}
