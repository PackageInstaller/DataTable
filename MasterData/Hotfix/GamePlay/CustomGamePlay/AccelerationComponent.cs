using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class AccelerationComponent : BaseComponent
{
	[SerializeAsHalf]
	public float3 DesiredAcceleration;

	[DontSerialize]
	public float3 ActualAcceleration;

	public override void OnReset()
	{
		DesiredAcceleration = float3.zero;
		ActualAcceleration = float3.zero;
	}
}
