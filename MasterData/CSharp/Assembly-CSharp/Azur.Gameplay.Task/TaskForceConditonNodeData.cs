using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskForceConditonNodeData : TaskBaseNodeData
{
	[ProtoMember(30501)]
	public int selectType { get; set; }

	[ProtoMember(30502)]
	public int selectCount { get; set; }

	[ProtoMember(30503)]
	public List<int> specifiesNodeList { get; set; }

	[ProtoMember(30504)]
	public List<int> beforeCondIds { get; set; }
}
