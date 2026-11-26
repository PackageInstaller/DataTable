using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class BeforBaseData
{
	[ProtoMember(520201)]
	public int taskId { get; set; }

	[ProtoMember(520202)]
	public int nodeId { get; set; }

	[ProtoMember(520203)]
	public List<TaskContentBaseData> conditions { get; set; }

	[ProtoMember(520204)]
	public List<TaskContentBaseData> actions { get; set; }
}
