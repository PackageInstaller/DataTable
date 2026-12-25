using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GetTaskResult
{
	[OriginalName("GetTaskResult_Failed")]
	GetTaskResult_Failed,
	[OriginalName("GetTaskResult_Succ")]
	GetTaskResult_Succ,
	[OriginalName("GetTaskResult_GetToPending")]
	GetTaskResult_GetToPending
}
