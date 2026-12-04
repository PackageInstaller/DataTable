using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum FRIEND_INVITE_TYPE
{
	[OriginalName("INVITE_TEAM")]
	InviteTeam,
	[OriginalName("INVITE_ROOM")]
	InviteRoom
}
