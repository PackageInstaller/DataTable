using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class InteractJumpPlanComponent : BaseComponent
{
	public float JumpDuration;

	public float3 JumpScale;

	public override void OnReset()
	{
		JumpDuration = 1f;
		JumpScale = new float3(1f, 1f, 1f);
	}
}
