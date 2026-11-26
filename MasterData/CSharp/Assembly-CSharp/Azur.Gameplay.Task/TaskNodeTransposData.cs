using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskNodeTransposData : TaskNodeStaticBaseData
{
	[ProtoMember(540021)]
	public int transPoint { get; set; }

	[ProtoMember(540022)]
	public List<int> taskKeepList { get; set; }

	[ProtoMember(540023)]
	public int showType { get; set; }
}
