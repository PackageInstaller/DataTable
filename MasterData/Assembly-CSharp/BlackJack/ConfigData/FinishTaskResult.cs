using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FinishTaskResult
{
	[OriginalName("FinishTaskResult_Failed")]
	FinishTaskResult_Failed,
	[OriginalName("FinishTaskResult_Succ")]
	FinishTaskResult_Succ,
	[OriginalName("FinishTaskResult_CanGetReward")]
	FinishTaskResult_CanGetReward,
	[OriginalName("FinishTaskResult_ReceivedReward")]
	FinishTaskResult_ReceivedReward,
	[OriginalName("FinishTaskResult_TimeOutMiss")]
	FinishTaskResult_TimeOutMiss,
	[OriginalName("FinishTaskResult_GiveUpFromProcessing")]
	FinishTaskResult_GiveUpFromProcessing,
	[OriginalName("FinishTaskResult_GiveUpFromPending")]
	FinishTaskResult_GiveUpFromPending
}
