using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MajorBattleFieldRouteConnectivityConfig
{
	[OriginalName("MajorBattleFieldRouteConnectivityConfig_Unknow")]
	MajorBattleFieldRouteConnectivityConfig_Unknow,
	[OriginalName("MajorBattleFieldRouteConnectivityConfig_Both")]
	MajorBattleFieldRouteConnectivityConfig_Both,
	[OriginalName("MajorBattleFieldRouteConnectivityConfig_FromTo")]
	MajorBattleFieldRouteConnectivityConfig_FromTo,
	[OriginalName("MajorBattleFieldRouteConnectivityConfig_ToFrom")]
	MajorBattleFieldRouteConnectivityConfig_ToFrom
}
