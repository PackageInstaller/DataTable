using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum FRIEND_OP
{
	[OriginalName("FRIEND_OP_APPLY")]
	Apply = 0,
	[OriginalName("FRIEND_OP_APPLY_AGREE")]
	ApplyAgree = 1,
	[OriginalName("FRIEND_OP_DELETE")]
	Delete = 3,
	[OriginalName("FRIEND_OP_BLACK")]
	Black = 4,
	[OriginalName("FRIEND_OP_INVITE")]
	Invite = 5,
	[OriginalName("FRIEND_OP_INVITE_AGREE")]
	InviteAgree = 6,
	[OriginalName("FRIEND_OP_ADD_IMMEDIATELY")]
	AddImmediately = 7
}
