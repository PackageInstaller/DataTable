using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateGridFilterType
{
	[OriginalName("TearlessGateGridFilterType_None")]
	TearlessGateGridFilterType_None,
	[OriginalName("TearlessGateGridFilterType_Target")]
	TearlessGateGridFilterType_Target,
	[OriginalName("TearlessGateGridFilterType_TargetAdjacent")]
	TearlessGateGridFilterType_TargetAdjacent,
	[OriginalName("TearlessGateGridFilterType_TargetSurround")]
	TearlessGateGridFilterType_TargetSurround,
	[OriginalName("TearlessGateGridFilterType_SpecificEventType")]
	TearlessGateGridFilterType_SpecificEventType,
	[OriginalName("TearlessGateGridFilterType_All")]
	TearlessGateGridFilterType_All,
	[OriginalName("TearlessGateGridFilterType_SkillFormType")]
	TearlessGateGridFilterType_SkillFormType
}
