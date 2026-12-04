using CSnap.Core;
using CSnap.Math;

namespace GamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class LaserNetDataComponent : BaseComponent
{
	public int LaserId;

	public float3 StartPosition;

	public float3 EndPosition;

	public float3 Width;

	public override void OnReset()
	{
		LaserId = 0;
		StartPosition = float3.zero;
		EndPosition = float3.zero;
		Width = float3.zero;
	}
}
