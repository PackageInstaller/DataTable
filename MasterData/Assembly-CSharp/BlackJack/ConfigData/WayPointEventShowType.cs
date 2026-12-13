using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum WayPointEventShowType
{
	[OriginalName("WayPointEventShowType_UnKnown")]
	WayPointEventShowType_UnKnown,
	[OriginalName("WayPointEventShowType_Scenario")]
	WayPointEventShowType_Scenario,
	[OriginalName("WayPointEventShowType_Challlenge")]
	WayPointEventShowType_Challlenge,
	[OriginalName("WayPointEventShowType_Activity")]
	WayPointEventShowType_Activity
}
