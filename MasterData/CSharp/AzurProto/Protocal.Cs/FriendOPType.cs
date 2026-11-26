using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FriendOPType
{
	[ProtoEnum(Name = "FOL_None")]
	FOLNone,
	[ProtoEnum(Name = "FOL_Friend")]
	FOLFriend,
	[ProtoEnum(Name = "FOL_Apply")]
	FOLApply,
	[ProtoEnum(Name = "FOL_Ban")]
	FOLBan
}
