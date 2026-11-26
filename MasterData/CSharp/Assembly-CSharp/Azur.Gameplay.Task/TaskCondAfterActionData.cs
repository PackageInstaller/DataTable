using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondAfterActionData
{
	[ProtoMember(520351)]
	public int coditionIndex { get; set; }

	[ProtoMember(520352)]
	public List<TaskActionBaseData> conditionAfterAction { get; set; }
}
