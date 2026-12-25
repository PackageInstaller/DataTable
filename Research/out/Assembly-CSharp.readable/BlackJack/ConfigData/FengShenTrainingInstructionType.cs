using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FengShenTrainingInstructionType
{
	[OriginalName("FengShenTrainingInstructionType_None")]
	FengShenTrainingInstructionType_None,
	[OriginalName("FengShenTrainingInstructionType_Normal")]
	FengShenTrainingInstructionType_Normal,
	[OriginalName("FengShenTrainingInstructionType_Morale")]
	FengShenTrainingInstructionType_Morale,
	[OriginalName("FengShenTrainingInstructionType_Random")]
	FengShenTrainingInstructionType_Random
}
