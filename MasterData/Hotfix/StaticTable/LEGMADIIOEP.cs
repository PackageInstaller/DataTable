using Google.Protobuf.Reflection;

public enum LEGMADIIOEP
{
	[OriginalName("DarkzoneTargetType_none")]
	None,
	[OriginalName("enemy_kill")]
	EnemyKill,
	[OriginalName("loot_collect")]
	LootCollect,
	[OriginalName("interact_success_by_id")]
	InteractSuccessById,
	[OriginalName("interact_success_by_type")]
	InteractSuccessByType,
	[OriginalName("theme_room_clear")]
	ThemeRoomClear,
	[OriginalName("loot_collect_dynamic")]
	LootCollectDynamic,
	[OriginalName("get_chest_by_id")]
	GetChestById,
	[OriginalName("get_chest_by_type")]
	GetChestByType
}
