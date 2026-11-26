using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum InviteSyncReason
{
	[ProtoEnum(Name = "ISR_INVALID")]
	IsrInvalid,
	[ProtoEnum(Name = "ISR_LOGIN")]
	IsrLogin,
	[ProtoEnum(Name = "ISR_INVITING")]
	IsrInviting,
	[ProtoEnum(Name = "ISR_INVITED")]
	IsrInvited,
	[ProtoEnum(Name = "ISR_INVITING_CANCEL")]
	IsrInvitingCancel,
	[ProtoEnum(Name = "ISR_INVITED_CANCEL")]
	IsrInvitedCancel,
	[ProtoEnum(Name = "ISR_INVITING_REJECT")]
	IsrInvitingReject,
	[ProtoEnum(Name = "ISR_INVITED_REJECT")]
	IsrInvitedReject,
	[ProtoEnum(Name = "ISR_INVITING_ACCEPT")]
	IsrInvitingAccept,
	[ProtoEnum(Name = "ISR_INVITED_ACCEPT")]
	IsrInvitedAccept,
	[ProtoEnum(Name = "ISR_INVITED_JOIN_TEAM")]
	IsrInvitedJoinTeam,
	[ProtoEnum(Name = "ISR_INVITE_JOIN_TEAM_REJECT")]
	IsrInviteJoinTeamReject
}
