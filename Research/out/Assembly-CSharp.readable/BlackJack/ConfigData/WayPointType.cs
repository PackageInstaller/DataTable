using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum WayPointType
{
	[OriginalName("WayPointType_Unknow")]
	WayPointType_Unknow = 0,
	[OriginalName("WayPointType_Event")]
	WayPointType_Event = 1,
	[OriginalName("WayPointType_Empty")]
	WayPointType_Empty = 2,
	[OriginalName("WayPointType_Fortuitous")]
	WayPointType_Fortuitous = 3,
	[OriginalName("WayPointType_Mirror")]
	WayPointType_Mirror = 7
}
