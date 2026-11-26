using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskAreaToggleData : TaskActionBaseData
{
	[ProtoMember(3401)]
	public int operationType { get; set; }

	[ProtoMember(3402)]
	public List<int> areaConfigIds { get; set; }
}
