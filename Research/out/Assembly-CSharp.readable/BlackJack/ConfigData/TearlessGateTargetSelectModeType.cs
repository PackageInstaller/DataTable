using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateTargetSelectModeType
{
	[OriginalName("TearlessGateTargetSelectModeType_None")]
	TearlessGateTargetSelectModeType_None,
	[OriginalName("TearlessGateTargetSelectModeType_Specific")]
	TearlessGateTargetSelectModeType_Specific,
	[OriginalName("TearlessGateTargetSelectModeType_NoSelect")]
	TearlessGateTargetSelectModeType_NoSelect,
	[OriginalName("TearlessGateTargetSelectModeType_Random")]
	TearlessGateTargetSelectModeType_Random,
	[OriginalName("TearlessGateTargetSelectModeType_EveryTimeRandom")]
	TearlessGateTargetSelectModeType_EveryTimeRandom,
	[OriginalName("TearlessGateTargetSelectModeType_Grid")]
	TearlessGateTargetSelectModeType_Grid
}
