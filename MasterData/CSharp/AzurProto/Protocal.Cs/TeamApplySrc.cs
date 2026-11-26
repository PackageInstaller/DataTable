using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TeamApplySrc
{
	[ProtoEnum(Name = "TAS_NONE")]
	TasNone,
	[ProtoEnum(Name = "TAS_Invite")]
	TASInvite,
	[ProtoEnum(Name = "TAS_Chat")]
	TASChat,
	[ProtoEnum(Name = "TAS_Team_Platform")]
	TASTeamPlatform
}
