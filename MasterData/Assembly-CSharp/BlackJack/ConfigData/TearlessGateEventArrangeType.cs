using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateEventArrangeType
{
	[OriginalName("TearlessGateEventArrangeType_None")]
	TearlessGateEventArrangeType_None = 0,
	[OriginalName("TearlessGateEventArrangeType_Border")]
	TearlessGateEventArrangeType_Border = 1,
	[OriginalName("TearlessGateEventArrangeType_StraightLineWithEventId")]
	TearlessGateEventArrangeType_StraightLineWithEventId = 2,
	[OriginalName("TearlessGateEventArrangeType_SquareAreaWithEventId")]
	TearlessGateEventArrangeType_SquareAreaWithEventId = 3,
	[OriginalName("TearlessGateEventArrangeType_SpecificPosition")]
	TearlessGateEventArrangeType_SpecificPosition = 4,
	[OriginalName("TearlessGateEventArrangeType_NoEventSurround")]
	TearlessGateEventArrangeType_NoEventSurround = 100
}
