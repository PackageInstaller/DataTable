using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FengShenTrainingInstructionTag
{
	[OriginalName("FengShenTrainingInstructionTag_None")]
	FengShenTrainingInstructionTag_None,
	[OriginalName("FengShenTrainingInstructionTag_Command")]
	FengShenTrainingInstructionTag_Command,
	[OriginalName("FengShenTrainingInstructionTag_Intellect")]
	FengShenTrainingInstructionTag_Intellect,
	[OriginalName("FengShenTrainingInstructionTag_Force")]
	FengShenTrainingInstructionTag_Force,
	[OriginalName("FengShenTrainingInstructionTag_Charm")]
	FengShenTrainingInstructionTag_Charm,
	[OriginalName("FengShenTrainingInstructionTag_Morale")]
	FengShenTrainingInstructionTag_Morale,
	[OriginalName("FengShenTrainingInstructionTag_Composite")]
	FengShenTrainingInstructionTag_Composite
}
