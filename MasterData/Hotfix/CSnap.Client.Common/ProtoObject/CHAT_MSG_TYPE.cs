using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum CHAT_MSG_TYPE
{
	[OriginalName("CHAT_MSG_TYPE_NULL")]
	Null,
	[OriginalName("CHAT_MSG_TYPE_TEXT")]
	Text,
	[OriginalName("CHAT_MSG_TYPE_EMOJI")]
	Emoji,
	[OriginalName("CHAT_MSG_TYPE_TEAM_INVITATION")]
	TeamInvitation,
	[OriginalName("CHAT_MSG_TYPE_QUICK_MESSAGE")]
	QuickMessage,
	[OriginalName("CHAT_MSG_TYPE_ITEM_OBTAINED_BROADCAST")]
	ItemObtainedBroadcast,
	[OriginalName("CHAT_MSG_TYPE_VOICE_CHAT_SWITCH")]
	VoiceChatSwitch
}
