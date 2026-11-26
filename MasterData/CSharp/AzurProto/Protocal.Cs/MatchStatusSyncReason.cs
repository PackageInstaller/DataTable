using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MatchStatusSyncReason
{
	[ProtoEnum(Name = "MSSR_NONE")]
	MssrNone,
	[ProtoEnum(Name = "MSSR_OVERTIME")]
	MssrOvertime
}
