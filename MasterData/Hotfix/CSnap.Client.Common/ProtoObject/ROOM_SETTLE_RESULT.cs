using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum ROOM_SETTLE_RESULT
{
	[OriginalName("VICTORY")]
	Victory,
	[OriginalName("DEFEAT")]
	Defeat,
	[OriginalName("DRAW")]
	Draw
}
