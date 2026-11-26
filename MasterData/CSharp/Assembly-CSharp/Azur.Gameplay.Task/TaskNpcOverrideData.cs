using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskNpcOverrideData : TaskBaseOverrideData
{
	public override ETaskEntityDataProto dataType
	{
		get
		{
			if (objType == 70)
			{
				return ETaskEntityDataProto.TaskAirWallOverrideData;
			}
			return ETaskEntityDataProto.TaskNpcOverrideData;
		}
	}
}
