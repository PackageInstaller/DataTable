using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GetTaskType
{
	[OriginalName("GetTaskType_Unknow")]
	GetTaskType_Unknow,
	[OriginalName("GetTaskType_Delegate")]
	GetTaskType_Delegate,
	[OriginalName("GetTaskType_BigMapRandomEvent")]
	GetTaskType_BigMapRandomEvent
}
