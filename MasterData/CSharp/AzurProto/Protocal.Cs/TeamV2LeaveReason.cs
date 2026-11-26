using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TeamV2LeaveReason
{
	[ProtoEnum(Name = "T2LR_NONE")]
	T2lrNone,
	[ProtoEnum(Name = "T2LR_LEAVE")]
	T2lrLeave,
	[ProtoEnum(Name = "T2LR_KICK")]
	T2lrKick,
	[ProtoEnum(Name = "T2LR_DISMISS")]
	T2lrDismiss,
	[ProtoEnum(Name = "T2LR_OFFLINE")]
	T2lrOffline,
	[ProtoEnum(Name = "T2LR_SYNC")]
	T2lrSync,
	[ProtoEnum(Name = "T2LR_LOGIN")]
	T2lrLogin,
	[ProtoEnum(Name = "T2LR_PVP_REJECT")]
	T2lrPvpReject
}
