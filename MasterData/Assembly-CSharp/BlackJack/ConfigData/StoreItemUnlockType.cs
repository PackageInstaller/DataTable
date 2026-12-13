using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum StoreItemUnlockType
{
	[OriginalName("StoreItemUnlockType_None")]
	StoreItemUnlockType_None = 0,
	[OriginalName("StoreItemUnlockType_PrestigeLevel")]
	StoreItemUnlockType_PrestigeLevel = 1,
	[OriginalName("StoreItemUnlockType_PlayerLevel")]
	StoreItemUnlockType_PlayerLevel = 2,
	[OriginalName("StoreItemUnlockType_WayPointEvent")]
	StoreItemUnlockType_WayPointEvent = 4,
	[OriginalName("StoreItemUnlockType_BuildingLevel")]
	StoreItemUnlockType_BuildingLevel = 5,
	[OriginalName("StoreItemUnlockType_Rift")]
	StoreItemUnlockType_Rift = 6,
	[OriginalName("StoreItemUnlockType_SpiritLight")]
	StoreItemUnlockType_SpiritLight = 7,
	[OriginalName("StoreItemUnlockType_NewPlayer")]
	StoreItemUnlockType_NewPlayer = 8
}
