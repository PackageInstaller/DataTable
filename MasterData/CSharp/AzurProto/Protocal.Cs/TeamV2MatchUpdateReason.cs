using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TeamV2MatchUpdateReason
{
	[ProtoEnum(Name = "T2MR_NONE")]
	T2mrNone,
	[ProtoEnum(Name = "T2MR_LOGIN")]
	T2mrLogin,
	[ProtoEnum(Name = "T2MR_CANCEL")]
	T2mrCancel,
	[ProtoEnum(Name = "T2MR_TIMEOUT")]
	T2mrTimeout,
	[ProtoEnum(Name = "T2MR_START")]
	T2mrStart,
	[ProtoEnum(Name = "T2MR_SUCCESS")]
	T2mrSuccess
}
