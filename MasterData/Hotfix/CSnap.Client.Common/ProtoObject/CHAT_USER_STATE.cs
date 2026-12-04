using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum CHAT_USER_STATE
{
	[OriginalName("CHAT_USER_STATE_NULL")]
	Null,
	[OriginalName("CHAT_USER_STATE_WATCHING_GAME")]
	WatchingGame
}
