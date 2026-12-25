using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum StoreItemShowType
{
	[OriginalName("StoreItemShowType_None")]
	StoreItemShowType_None,
	[OriginalName("StoreItemShowType_PrestigeLevel")]
	StoreItemShowType_PrestigeLevel,
	[OriginalName("StoreItemShowType_PlayerLevel")]
	StoreItemShowType_PlayerLevel,
	[OriginalName("StoreItemShowType_WayPointEvent")]
	StoreItemShowType_WayPointEvent,
	[OriginalName("StoreItemShowType_BuildingLevel")]
	StoreItemShowType_BuildingLevel,
	[OriginalName("StoreItemShowType_NewPlayer")]
	StoreItemShowType_NewPlayer,
	[OriginalName("StoreItemShowType_BackFlowOfflineDays")]
	StoreItemShowType_BackFlowOfflineDays
}
