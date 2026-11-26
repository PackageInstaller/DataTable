using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskTeamController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskTeamController;

	[ProtoMember(530254)]
	public List<int> stateScene { get; set; }

	[ProtoMember(530255)]
	public List<AreaCheckData> areaDatas { get; set; }

	[ProtoMember(530256)]
	public int trialsId { get; set; }
}
