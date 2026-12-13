using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TerrainActionType
{
	[OriginalName("TerrainActionType_MakeSelfDead")]
	TerrainActionType_MakeSelfDead,
	[OriginalName("TerrainActionType_CastSkill")]
	TerrainActionType_CastSkill,
	[OriginalName("TerrainActionType_TerrainBufAttach")]
	TerrainActionType_TerrainBufAttach,
	[OriginalName("TerrainActionType_TerrainBufDetach")]
	TerrainActionType_TerrainBufDetach,
	[OriginalName("TerrainActionType_GridTypeOverwrite")]
	TerrainActionType_GridTypeOverwrite
}
