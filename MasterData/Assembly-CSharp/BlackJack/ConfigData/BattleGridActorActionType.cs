using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleGridActorActionType
{
	[OriginalName("BattleGridActorActionType_MakeSelfDead")]
	BattleGridActorActionType_MakeSelfDead,
	[OriginalName("BattleGridActorActionType_CastSkill")]
	BattleGridActorActionType_CastSkill,
	[OriginalName("BattleGridActorActionType_TerrainBufAttach")]
	BattleGridActorActionType_TerrainBufAttach,
	[OriginalName("BattleGridActorActionType_TerrainBufDetach")]
	BattleGridActorActionType_TerrainBufDetach,
	[OriginalName("BattleGridActorActionType_GridTypeOverwrite")]
	BattleGridActorActionType_GridTypeOverwrite
}
