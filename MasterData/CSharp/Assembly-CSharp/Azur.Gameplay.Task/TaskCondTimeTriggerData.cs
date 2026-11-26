using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondTimeTriggerData : TaskConditionBaseData
{
	[ProtoMember(15601)]
	public int checkNameType { get; set; }

	[ProtoMember(15602)]
	public int startTime { get; set; }

	[ProtoMember(15603)]
	public int endTime { get; set; }

	[ProtoMember(15604)]
	public bool isJumpDay { get; set; }

	[ProtoMember(15605)]
	public int jumpDay { get; set; }

	[ProtoMember(15606)]
	public int delayTime { get; set; }
}
