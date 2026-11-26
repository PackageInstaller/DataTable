namespace Azur.Gameplay.GM.AzurDJ;

public enum EAzurDJItemType
{
	[AzurDJItem("总控", EAzurDJGroupType.MasterControl)]
	MasterControl,
	[AzurDJItem("BRG", EAzurDJGroupType.SceneStreaming)]
	BRG,
	[AzurDJItem("HLOD", EAzurDJGroupType.SceneStreaming)]
	HLOD,
	[AzurDJItem("地形", EAzurDJGroupType.SceneStreaming)]
	Terrain,
	[AzurDJItem("植被", EAzurDJGroupType.SceneStreaming)]
	Plant,
	[AzurDJItem("预制", EAzurDJGroupType.SceneStreaming)]
	Prefab,
	[AzurDJItem("反射", EAzurDJGroupType.SceneStreaming)]
	Reflection,
	[AzurDJItem("光照", EAzurDJGroupType.SceneStreaming)]
	Light,
	[AzurDJItem("音效", EAzurDJGroupType.SceneStreaming)]
	Sound,
	[AzurDJItem("GI", EAzurDJGroupType.SceneStreaming)]
	GI,
	[AzurDJItem("寻路AStar", EAzurDJGroupType.Navigation)]
	PathFinderAStar,
	[AzurDJItem("寻路Space", EAzurDJGroupType.Navigation)]
	PathFinderSpace,
	[AzurDJItem("怪物组", EAzurDJGroupType.WorldMap)]
	WorldMap_MonsterGroup,
	[AzurDJItem("NPC", EAzurDJGroupType.WorldMap)]
	WorldMap_NPC,
	[AzurDJItem("物件", EAzurDJGroupType.WorldMap)]
	WorldMap_Object,
	[AzurDJItem("玩法", EAzurDJGroupType.WorldMap)]
	WorldMap_Playable,
	[AzurDJItem("其他", EAzurDJGroupType.WorldMap)]
	WorldMap_Other
}
