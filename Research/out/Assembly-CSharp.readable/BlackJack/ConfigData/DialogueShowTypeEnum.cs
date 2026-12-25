using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DialogueShowTypeEnum
{
	[OriginalName("DialogueShowTypeEnum_Chat")]
	DialogueShowTypeEnum_Chat,
	[OriginalName("DialogueShowTypeEnum_Master")]
	DialogueShowTypeEnum_Master,
	[OriginalName("DialogueShowTypeEnum_Branch")]
	DialogueShowTypeEnum_Branch,
	[OriginalName("DialogueShowTypeEnum_Ask")]
	DialogueShowTypeEnum_Ask,
	[OriginalName("DialogueShowTypeEnum_Think")]
	DialogueShowTypeEnum_Think,
	[OriginalName("DialogueShowTypeEnum_LocalTimeLine")]
	DialogueShowTypeEnum_LocalTimeLine,
	[OriginalName("DialogueShowTypeEnum_Bubble")]
	DialogueShowTypeEnum_Bubble,
	[OriginalName("DialogueShowTypeEnum_Quest")]
	DialogueShowTypeEnum_Quest
}
