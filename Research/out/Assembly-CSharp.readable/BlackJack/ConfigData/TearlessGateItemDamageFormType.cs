using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateItemDamageFormType
{
	[OriginalName("TearlessGateItemDamageFormType_None")]
	TearlessGateItemDamageFormType_None,
	[OriginalName("TearlessGateItemDamageFormType_Single")]
	TearlessGateItemDamageFormType_Single,
	[OriginalName("TearlessGateItemDamageFormType_All")]
	TearlessGateItemDamageFormType_All,
	[OriginalName("TearlessGateItemDamageFormType_Line")]
	TearlessGateItemDamageFormType_Line,
	[OriginalName("TearlessGateItemDamageFormType_Square")]
	TearlessGateItemDamageFormType_Square,
	[OriginalName("TearlessGateItemDamageFormType_Rhombus")]
	TearlessGateItemDamageFormType_Rhombus,
	[OriginalName("TearlessGateItemDamageFormType_Cross")]
	TearlessGateItemDamageFormType_Cross
}
