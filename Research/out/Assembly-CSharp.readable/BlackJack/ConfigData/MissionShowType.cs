using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MissionShowType
{
	[OriginalName("MissionShowType_None")]
	MissionShowType_None,
	[OriginalName("MissionShowType_PrestigeLevel")]
	MissionShowType_PrestigeLevel,
	[OriginalName("MissionShowType_PlayerLevel")]
	MissionShowType_PlayerLevel
}
