using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MatchTeamOptionType
{
	[ProtoEnum(Name = "CREATE_TEAM")]
	CreateTeam = 1,
	[ProtoEnum(Name = "LEAVE_TEAM")]
	LeaveTeam,
	[ProtoEnum(Name = "KICKOUT_TEAM")]
	KickoutTeam,
	[ProtoEnum(Name = "INVITE_TEAM")]
	InviteTeam,
	[ProtoEnum(Name = "CANCEL_INVITE_TEAM")]
	CancelInviteTeam,
	[ProtoEnum(Name = "ACCEPT_INVITE")]
	AcceptInvite,
	[ProtoEnum(Name = "REJECT_INVITE")]
	RejectInvite,
	[ProtoEnum(Name = "START_MATCH")]
	StartMatch,
	[ProtoEnum(Name = "STOP_MATCH")]
	StopMatch,
	[ProtoEnum(Name = "READY_MATCH")]
	ReadyMatch,
	[ProtoEnum(Name = "UNREADY_MATCH")]
	UnreadyMatch,
	[ProtoEnum(Name = "DESTROY_TEAM")]
	DestroyTeam,
	[ProtoEnum(Name = "SYNC_DATA")]
	SyncData,
	[ProtoEnum(Name = "TRANS_PROTO")]
	TransProto,
	[ProtoEnum(Name = "CHANGE_CAPTAIN")]
	ChangeCaptain
}
