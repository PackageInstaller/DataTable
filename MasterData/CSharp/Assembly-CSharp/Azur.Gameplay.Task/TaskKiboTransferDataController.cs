using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskKiboTransferDataController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskKiboTransferController;

	[ProtoMember(530301)]
	public int monsterId { get; set; }

	[ProtoMember(530302)]
	public bool useServerHpLogic { get; set; }
}
