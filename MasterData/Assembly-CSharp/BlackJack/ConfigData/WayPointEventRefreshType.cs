using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum WayPointEventRefreshType
{
	[OriginalName("WayPointEventRefreshType_None")]
	WayPointEventRefreshType_None,
	[OriginalName("WayPointEventRefreshType_Daily")]
	WayPointEventRefreshType_Daily,
	[OriginalName("WayPointEventRefreshType_Seconds")]
	WayPointEventRefreshType_Seconds
}
