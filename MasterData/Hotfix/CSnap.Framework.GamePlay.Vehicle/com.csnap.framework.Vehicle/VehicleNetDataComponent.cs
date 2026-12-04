using CSnap.Core;
using CSnap.Math;

namespace com.csnap.framework.Vehicle;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class VehicleNetDataComponent : BaseComponent
{
	public int InstanceId;

	public float3 Scale;

	public override void OnReset()
	{
		InstanceId = -1;
		Scale = float3.zero;
	}
}
