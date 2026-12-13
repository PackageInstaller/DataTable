using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MountainNodeType
{
	[OriginalName("MountainNodeType_Unknow")]
	MountainNodeType_Unknow,
	[OriginalName("MountainNodeType_Battle")]
	MountainNodeType_Battle,
	[OriginalName("MountainNodeType_Event")]
	MountainNodeType_Event
}
