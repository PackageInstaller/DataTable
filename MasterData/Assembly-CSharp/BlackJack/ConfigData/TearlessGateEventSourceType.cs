using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateEventSourceType
{
	[OriginalName("TearlessGateEventSourceType_None")]
	TearlessGateEventSourceType_None,
	[OriginalName("TearlessGateEventSourceType_Grid")]
	TearlessGateEventSourceType_Grid,
	[OriginalName("TearlessGateEventSourceType_Item")]
	TearlessGateEventSourceType_Item,
	[OriginalName("TearlessGateEventSourceType_Choose")]
	TearlessGateEventSourceType_Choose,
	[OriginalName("TearlessGateEventSourceType_Place")]
	TearlessGateEventSourceType_Place,
	[OriginalName("TearlessGateEventSourceType_Summon")]
	TearlessGateEventSourceType_Summon,
	[OriginalName("TearlessGateEventSourceType_Fabao")]
	TearlessGateEventSourceType_Fabao
}
