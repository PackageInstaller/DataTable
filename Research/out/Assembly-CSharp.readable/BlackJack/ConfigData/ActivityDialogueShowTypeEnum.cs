using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ActivityDialogueShowTypeEnum
{
	[OriginalName("ActivityDialogueShowTypeEnum_Chat")]
	ActivityDialogueShowTypeEnum_Chat,
	[OriginalName("ActivityDialogueShowTypeEnum_Master")]
	ActivityDialogueShowTypeEnum_Master,
	[OriginalName("ActivityDialogueShowTypeEnum_Branch")]
	ActivityDialogueShowTypeEnum_Branch,
	[OriginalName("ActivityDialogueShowTypeEnum_Ask")]
	ActivityDialogueShowTypeEnum_Ask,
	[OriginalName("ActivityDialogueShowTypeEnum_Think")]
	ActivityDialogueShowTypeEnum_Think,
	[OriginalName("ActivityDialogueShowTypeEnum_LocalTimeLine")]
	ActivityDialogueShowTypeEnum_LocalTimeLine,
	[OriginalName("ActivityDialogueShowTypeEnum_Bubble")]
	ActivityDialogueShowTypeEnum_Bubble,
	[OriginalName("ActivityDialogueShowTypeEnum_Quest")]
	ActivityDialogueShowTypeEnum_Quest
}
