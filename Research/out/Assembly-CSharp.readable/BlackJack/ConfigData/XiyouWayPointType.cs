using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum XiyouWayPointType
{
	[OriginalName("XiyouWayPointType_None")]
	XiyouWayPointType_None,
	[OriginalName("XiyouWayPointType_Shop")]
	XiyouWayPointType_Shop,
	[OriginalName("XiyouWayPointType_Chest")]
	XiyouWayPointType_Chest,
	[OriginalName("XiyouWayPointType_Rest")]
	XiyouWayPointType_Rest,
	[OriginalName("XiyouWayPointType_NormalBattle")]
	XiyouWayPointType_NormalBattle,
	[OriginalName("XiyouWayPointType_EliteBattle")]
	XiyouWayPointType_EliteBattle,
	[OriginalName("XiyouWayPointType_BossBattle")]
	XiyouWayPointType_BossBattle,
	[OriginalName("XiyouWayPointType_Mystery")]
	XiyouWayPointType_Mystery
}
