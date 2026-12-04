using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum CHAT_CHANNEL_TYPE
{
	[OriginalName("CHAT_CHANNEL_TYPE_NULL")]
	Null = 0,
	[OriginalName("CHAT_CHANNEL_TYPE_WORLD")]
	World = 1,
	[OriginalName("CHAT_CHANNEL_TYPE_TEAM")]
	Team = 2,
	[OriginalName("CHAT_CHANNEL_TYPE_FRIEND")]
	Friend = 4,
	[OriginalName("CHAT_CHANNEL_TYPE_ROOM")]
	Room = 5,
	[OriginalName("CHAT_CHANNEL_TYPE_DS")]
	Ds = 6,
	[OriginalName("CHAT_CHANNEL_TYPE_CAMP")]
	Camp = 7,
	[OriginalName("CHAT_CHANNEL_TYPE_GUILD")]
	Guild = 8
}
