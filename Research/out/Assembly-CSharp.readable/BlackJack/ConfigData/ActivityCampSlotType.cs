using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ActivityCampSlotType
{
	[OriginalName("ActivityCampSlotType_Unknow")]
	ActivityCampSlotType_Unknow,
	[OriginalName("ActivityCampSlotType_Common")]
	ActivityCampSlotType_Common,
	[OriginalName("ActivityCampSlotType_MainRole")]
	ActivityCampSlotType_MainRole,
	[OriginalName("ActivityCampSlotType_HasTask")]
	ActivityCampSlotType_HasTask,
	[OriginalName("ActivityCampSlotType_HasTaskTimeline")]
	ActivityCampSlotType_HasTaskTimeline,
	[OriginalName("ActivityCampSlotType_Npc1")]
	ActivityCampSlotType_Npc1,
	[OriginalName("ActivityCampSlotType_Npc2")]
	ActivityCampSlotType_Npc2,
	[OriginalName("ActivityCampSlotType_Npc3")]
	ActivityCampSlotType_Npc3,
	[OriginalName("ActivityCampSlotType_Npc4")]
	ActivityCampSlotType_Npc4,
	[OriginalName("ActivityCampSlotType_Npc5")]
	ActivityCampSlotType_Npc5,
	[OriginalName("ActivityCampSlotType_Npc6")]
	ActivityCampSlotType_Npc6,
	[OriginalName("ActivityCampSlotType_NpcChest")]
	ActivityCampSlotType_NpcChest
}
