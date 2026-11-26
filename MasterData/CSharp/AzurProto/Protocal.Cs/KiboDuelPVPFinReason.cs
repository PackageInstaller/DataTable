using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum KiboDuelPVPFinReason
{
	[ProtoEnum(Name = "KIBO_DUEL_FIN_REASON_INVALID")]
	KiboDuelFinReasonInvalid,
	[ProtoEnum(Name = "KIBO_DUEL_FIN_REASON_DESTROY_CLAM")]
	KiboDuelFinReasonDestroyClam,
	[ProtoEnum(Name = "KIBO_DUEL_FIN_REASON_TIMEOUT")]
	KiboDuelFinReasonTimeout,
	[ProtoEnum(Name = "KIBO_DUEL_FIN_REASON_PLAYER_QUIT")]
	KiboDuelFinReasonPlayerQuit
}
