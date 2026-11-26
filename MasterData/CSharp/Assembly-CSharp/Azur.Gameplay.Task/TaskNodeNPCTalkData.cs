using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskNodeNPCTalkData : TaskNodeStaticBaseData
{
	[ProtoMember(540041)]
	public List<TaskValueTuple> coverDatas { get; set; }

	[ProtoMember(540042)]
	public List<int> taskKeepList { get; set; }
}
