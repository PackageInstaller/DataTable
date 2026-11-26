using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum KiboDuelArenaFinReason
{
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_FIN_REASON_INVALID")]
	KiboDuelArenaFinReasonInvalid,
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_FIN_REASON_BATTLE")]
	KiboDuelArenaFinReasonBattle,
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_FIN_REASON_TIMEOUT")]
	KiboDuelArenaFinReasonTimeout,
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_FIN_REASON_PLAYER_QUIT")]
	KiboDuelArenaFinReasonPlayerQuit
}
