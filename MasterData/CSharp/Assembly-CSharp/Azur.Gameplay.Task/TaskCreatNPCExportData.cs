using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCreatNPCExportData : TaskActionBaseData
{
	[ProtoMember(1401)]
	public int checkNameType { get; set; }

	[ProtoMember(1402)]
	public List<int> npcIdList { get; set; }

	[ProtoMember(1403)]
	public bool isList { get; set; }

	[ProtoMember(1404)]
	public long npcSceneId { get; set; }
}
