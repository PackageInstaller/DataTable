using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CliqueMissionType
{
	[OriginalName("CliqueMissionType_Unknow")]
	CliqueMissionType_Unknow,
	[OriginalName("CliqueMissionType_SpiritLight")]
	CliqueMissionType_SpiritLight,
	[OriginalName("CliqueMissionType_CreateLife")]
	CliqueMissionType_CreateLife,
	[OriginalName("CliqueMissionType_Mission")]
	CliqueMissionType_Mission,
	[OriginalName("CliqueMissionType_CampDialogue")]
	CliqueMissionType_CampDialogue
}
