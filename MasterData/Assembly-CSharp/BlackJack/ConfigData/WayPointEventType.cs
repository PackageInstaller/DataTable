using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum WayPointEventType
{
	[OriginalName("WayPointEventType_Unknow")]
	WayPointEventType_Unknow,
	[OriginalName("WayPointEventType_Master")]
	WayPointEventType_Master,
	[OriginalName("WayPointEventType_Branch")]
	WayPointEventType_Branch,
	[OriginalName("WayPointEventType_Fortuitous")]
	WayPointEventType_Fortuitous
}
