using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum StoreCatConstId
{
	[OriginalName("StoreCatConstId_Unknow")]
	StoreCatConstId_Unknow,
	[OriginalName("StoreCatConstId_StoreCatDialogInterval")]
	StoreCatConstId_StoreCatDialogInterval,
	[OriginalName("StoreCatConstId_StoreCatDialogLoopLimit")]
	StoreCatConstId_StoreCatDialogLoopLimit,
	[OriginalName("StoreCatConstId_StoreCatEnterVoice")]
	StoreCatConstId_StoreCatEnterVoice
}
