using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CampSlotType
{
	[OriginalName("CampSlotType_Unknow")]
	CampSlotType_Unknow,
	[OriginalName("CampSlotType_Common")]
	CampSlotType_Common,
	[OriginalName("CampSlotType_MainRole")]
	CampSlotType_MainRole,
	[OriginalName("CampSlotType_HasTask")]
	CampSlotType_HasTask,
	[OriginalName("CampSlotType_HasTaskTimeline")]
	CampSlotType_HasTaskTimeline,
	[OriginalName("CampSlotType_ALiang")]
	CampSlotType_ALiang,
	[OriginalName("CampSlotType_YuXi")]
	CampSlotType_YuXi,
	[OriginalName("CampSlotType_YiYi")]
	CampSlotType_YiYi,
	[OriginalName("CampSlotType_Food")]
	CampSlotType_Food,
	[OriginalName("CampSlotType_Kite")]
	CampSlotType_Kite,
	[OriginalName("CampSlotType_Shrine")]
	CampSlotType_Shrine,
	[OriginalName("CampSlotType_DreamSeal")]
	CampSlotType_DreamSeal,
	[OriginalName("CampSlotType_ActivityEntry")]
	CampSlotType_ActivityEntry
}
