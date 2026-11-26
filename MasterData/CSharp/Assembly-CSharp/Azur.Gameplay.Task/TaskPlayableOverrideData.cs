using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskPlayableOverrideData : TaskBaseOverrideData
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskPlayableOverrideData;
}
