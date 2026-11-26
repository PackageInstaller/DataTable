using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum KiboDuelArenaStatus
{
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_STATUS_NONE")]
	KiboDuelArenaStatusNone,
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_STATUS_READY")]
	KiboDuelArenaStatusReady,
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_STATUS_START")]
	KiboDuelArenaStatusStart,
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_STATUS_FIRST")]
	KiboDuelArenaStatusFirst,
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_STATUS_REGULAR")]
	KiboDuelArenaStatusRegular,
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_STATUS_FINISH")]
	KiboDuelArenaStatusFinish,
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_STATUS_STINGER")]
	KiboDuelArenaStatusStinger,
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_STATUS_EXIT")]
	KiboDuelArenaStatusExit
}
