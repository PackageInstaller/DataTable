using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SystemMessageId
{
	[OriginalName("SystemMessageId_Invalid")]
	SystemMessageId_Invalid,
	[OriginalName("SystemMessageId_SelectCardCharacter")]
	SystemMessageId_SelectCardCharacter,
	[OriginalName("SystemMessageId_SelectCardEquipment")]
	SystemMessageId_SelectCardEquipment,
	[OriginalName("SystemMessageId_ChasmProgress")]
	SystemMessageId_ChasmProgress,
	[OriginalName("SystemMessageId_ChasmSpecialProgress")]
	SystemMessageId_ChasmSpecialProgress
}
