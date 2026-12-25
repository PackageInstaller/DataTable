using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateConditionType
{
	[OriginalName("TearlessGateConditionType_None")]
	TearlessGateConditionType_None,
	[OriginalName("TearlessGateConditionType_CompleteEvent")]
	TearlessGateConditionType_CompleteEvent,
	[OriginalName("TearlessGateConditionType_CompleteEventWithType")]
	TearlessGateConditionType_CompleteEventWithType,
	[OriginalName("TearlessGateConditionType_CompleteEventLessThan")]
	TearlessGateConditionType_CompleteEventLessThan,
	[OriginalName("TearlessGateConditionType_CompleteEventCurLevel")]
	TearlessGateConditionType_CompleteEventCurLevel,
	[OriginalName("TearlessGateConditionType_CompleteEventWithTypeCurLevel")]
	TearlessGateConditionType_CompleteEventWithTypeCurLevel,
	[OriginalName("TearlessGateConditionType_PlaceEvent")]
	TearlessGateConditionType_PlaceEvent,
	[OriginalName("TearlessGateConditionType_CompleteAllEventWithTypeCurGrids")]
	TearlessGateConditionType_CompleteAllEventWithTypeCurGrids,
	[OriginalName("TearlessGateConditionType_ItemCount")]
	TearlessGateConditionType_ItemCount,
	[OriginalName("TearlessGateConditionType_FabaoLevel")]
	TearlessGateConditionType_FabaoLevel,
	[OriginalName("TearlessGateConditionType_CarryFabao")]
	TearlessGateConditionType_CarryFabao,
	[OriginalName("TearlessGateConditionType_Mission")]
	TearlessGateConditionType_Mission
}
