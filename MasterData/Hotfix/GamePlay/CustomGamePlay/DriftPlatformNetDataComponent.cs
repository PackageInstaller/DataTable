using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class DriftPlatformNetDataComponent : BaseComponent
{
	public string EventName;

	public int InstanceId;

	public float3 Scale;

	[DontSerialize]
	public int DoorStateOfStart;

	[DontSerialize]
	public int DoorStateOfStop;

	public override void OnReset()
	{
		EventName = string.Empty;
		InstanceId = -1;
		Scale = float3.zero;
		DoorStateOfStart = -1;
		DoorStateOfStop = -1;
	}
}
