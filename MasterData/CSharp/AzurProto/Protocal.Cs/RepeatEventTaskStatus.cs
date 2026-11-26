using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum RepeatEventTaskStatus
{
	[ProtoEnum(Name = "RepeatEventTask_Running")]
	RepeatEventTaskRunning,
	[ProtoEnum(Name = "RepeatEventTask_Done")]
	RepeatEventTaskDone,
	[ProtoEnum(Name = "RepeatEventTask_End")]
	RepeatEventTaskEnd
}
