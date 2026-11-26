using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
[ProtoInclude(540020, typeof(TaskNodeTransposData))]
[ProtoInclude(540040, typeof(TaskNodeNPCTalkData))]
public class TaskNodeStaticBaseData
{
	[ProtoMember(540001)]
	public int dataStaticType { get; set; }
}
