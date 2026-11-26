using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskForbidHeroController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskForbidHeroController;

	[ProtoMember(530651)]
	public List<int> forbidHeroIds { get; set; }
}
