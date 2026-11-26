using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskDeleteNPCExportData : TaskActionBaseData
{
	[ProtoMember(1601)]
	public int checkNameType { get; set; }

	[ProtoMember(1602)]
	public List<TaskValueTuple> npcIdList { get; set; }

	[ProtoMember(1603)]
	public bool isList { get; set; }

	[ProtoMember(1604)]
	public long npcId { get; set; }

	[ProtoMember(1605)]
	public long npcSceneId { get; set; }

	[ProtoMember(1606)]
	public bool nowDelete { get; set; }
}
