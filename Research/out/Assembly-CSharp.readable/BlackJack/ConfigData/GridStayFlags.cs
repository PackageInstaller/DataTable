using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GridStayFlags
{
	[OriginalName("GridStayFlags_None")]
	GridStayFlags_None = 0,
	[OriginalName("GridStayFlags_Walk")]
	GridStayFlags_Walk = 1,
	[OriginalName("GridStayFlags_Fly")]
	GridStayFlags_Fly = 2,
	[OriginalName("GridStayFlags_BlockTeleportToFar")]
	GridStayFlags_BlockTeleportToFar = 4
}
