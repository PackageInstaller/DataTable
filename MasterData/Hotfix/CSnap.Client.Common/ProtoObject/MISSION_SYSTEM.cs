using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum MISSION_SYSTEM
{
	[OriginalName("MS_NONE")]
	MsNone,
	[OriginalName("MS_SHOP_OPEN")]
	MsShopOpen,
	[OriginalName("MS_SHOP_CLOSE")]
	MsShopClose,
	[OriginalName("MS_PRODUCT_SHOW")]
	MsProductShow,
	[OriginalName("MS_PRODUCT_BUY")]
	MsProductBuy,
	[OriginalName("MS_TREASURE_CHEST_TIMESLOT_UNLOCK")]
	MsTreasureChestTimeslotUnlock,
	[OriginalName("MS_MISSION_ROLE_BD_SKILL_GROUP")]
	MsMissionRoleBdSkillGroup,
	[OriginalName("MS_MISSION_DECORATION")]
	MsMissionDecoration,
	[OriginalName("MS_TOWER_UNLOCK")]
	MsTowerUnlock,
	[OriginalName("MS_MISSION_ACHIEVEMENT_COMPLETE")]
	MsMissionAchievementComplete,
	[OriginalName("MS_TOWER_MAIN_UNLOCK")]
	MsTowerMainUnlock,
	[OriginalName("MS_MISSION_OPEN_ACTIVITY")]
	MsMissionOpenActivity,
	[OriginalName("MS_MISSION_UNLOCK_ACTIVITY_TASK")]
	MsMissionUnlockActivityTask,
	[OriginalName("MS_MISSION_UNLOCK_ACTIVITY_TASK_COMPLETE")]
	MsMissionUnlockActivityTaskComplete,
	[OriginalName("MS_MISSION_FUNCTION_OPEN")]
	MsMissionFunctionOpen,
	[OriginalName("MS_MISSION_ACTIVITY_BP_UNLOCK")]
	MsMissionActivityBpUnlock
}
