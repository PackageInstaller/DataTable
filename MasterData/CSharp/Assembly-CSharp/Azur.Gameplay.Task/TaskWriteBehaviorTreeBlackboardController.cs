using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskWriteBehaviorTreeBlackboardController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskWriteBehaviorTreeBlackboardController;

	[ProtoMember(530601)]
	public int npcType { get; set; }

	[ProtoMember(530602)]
	public int mapId { get; set; }

	[ProtoMember(530603)]
	public long npcId { get; set; }

	[ProtoMember(530604)]
	public List<TaskWriteBehaviorTreeBlackboardEntry> entries { get; set; }

	[ProtoMember(530605)]
	public int targetType { get; set; }

	[ProtoMember(530606)]
	public int behaviorTreeId { get; set; }
}
