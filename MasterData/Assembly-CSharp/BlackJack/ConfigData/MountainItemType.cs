using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MountainItemType
{
	[OriginalName("MountainItemType_None")]
	MountainItemType_None,
	[OriginalName("MountainItemType_Coin")]
	MountainItemType_Coin,
	[OriginalName("MountainItemType_Event")]
	MountainItemType_Event,
	[OriginalName("MountainItemType_Resurgence")]
	MountainItemType_Resurgence,
	[OriginalName("MountainItemType_EnhanceCharacter")]
	MountainItemType_EnhanceCharacter,
	[OriginalName("MountainItemType_AssistReplace")]
	MountainItemType_AssistReplace,
	[OriginalName("MountainItemType_EnhanceBattle")]
	MountainItemType_EnhanceBattle,
	[OriginalName("MountainItemType_AssistAdd")]
	MountainItemType_AssistAdd
}
