using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum BATTLE_GAME_WAY
{
	[OriginalName("GAME_WAY_NORMAL")]
	GameWayNormal,
	[OriginalName("GAME_WAY_WARM")]
	GameWayWarm,
	[OriginalName("GAME_WAY_EXPERIENCE")]
	GameWayExperience
}
