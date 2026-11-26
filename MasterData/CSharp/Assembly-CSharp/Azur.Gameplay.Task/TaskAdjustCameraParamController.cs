using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskAdjustCameraParamController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskAdjustCameraParamController;

	[ProtoMember(530951)]
	public bool overrideFov { get; set; }

	[ProtoMember(530952)]
	public float fov { get; set; }

	[ProtoMember(530953)]
	public bool overrideDistance { get; set; }

	[ProtoMember(530954)]
	public float distance { get; set; }

	[ProtoMember(530955)]
	public bool overrideMinDistance { get; set; }

	[ProtoMember(530956)]
	public float minDistance { get; set; }

	[ProtoMember(530957)]
	public bool overrideMaxDistance { get; set; }

	[ProtoMember(530958)]
	public float maxDistance { get; set; }
}
