using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum KiboDuelArenaStingerStage
{
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_STINGER_STAGE_INVALID")]
	KiboDuelArenaStingerStageInvalid,
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_STINGER_STAGE_START")]
	KiboDuelArenaStingerStageStart,
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_STINGER_STAGE_FIRST")]
	KiboDuelArenaStingerStageFirst,
	[ProtoEnum(Name = "KIBO_DUEL_ARENA_STINGER_STAGE_FINISH")]
	KiboDuelArenaStingerStageFinish
}
