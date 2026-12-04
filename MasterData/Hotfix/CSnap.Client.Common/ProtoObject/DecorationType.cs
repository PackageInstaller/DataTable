using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum DecorationType
{
	[OriginalName("DEC_TYPE_NULL")]
	DecTypeNull,
	[OriginalName("DEC_TYPE_HEAD")]
	DecTypeHead,
	[OriginalName("DEC_TYPE_FRAME")]
	DecTypeFrame,
	[OriginalName("DEC_TYPE_PROFILE_CARD")]
	DecTypeProfileCard,
	[OriginalName("DEC_TYPE_CHAT_BUBBLE")]
	DecTypeChatBubble,
	[OriginalName("DEC_TYPE_Honorific")]
	DecTypeHonorific,
	[OriginalName("DEC_TYPE_LoadingBorder")]
	DecTypeLoadingBorder,
	[OriginalName("DEC_TYPE_Nameplate")]
	DecTypeNameplate,
	[OriginalName("DEC_TYPE_PersonalizedGestures")]
	DecTypePersonalizedGestures
}
