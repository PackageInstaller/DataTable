using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskDisableTransferItem : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskDisableTransferItem;

	[ProtoMember(530086)]
	public int sceneId { get; set; }

	[ProtoMember(530087)]
	public int npcId { get; set; }
}
