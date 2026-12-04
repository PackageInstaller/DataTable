using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class AdditiveMovementComponent : BaseComponent
{
	public float3 AdditiveVelocity;

	public float3 ActualAdditiveVelocity;

	[DontSerialize]
	public float3 LastFrameAdditiveVelocity;

	[DontSerialize]
	public float3 LastFrameActualAdditiveVelocity;

	[DontSerialize]
	public bool3 OverrideSetting;

	public override void OnReset()
	{
		AdditiveVelocity = float3.zero;
		ActualAdditiveVelocity = float3.zero;
		LastFrameActualAdditiveVelocity = float3.zero;
		LastFrameAdditiveVelocity = float3.zero;
		OverrideSetting = default;
	}
}
