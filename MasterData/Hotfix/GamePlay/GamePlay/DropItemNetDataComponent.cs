using CSnap.Core;
using CSnap.Math;

namespace GamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class DropItemNetDataComponent : BaseComponent
{
	public float3 StartPosition;

	public float3 Position;

	public quaternion Rotation;

	public int CheckRadius;

	public int DropItemId;

	public int VisibleEntityId = -1;

	public int ActualId;

	public override void OnReset()
	{
		StartPosition = float3.zero;
		Position = float3.zero;
		Rotation = quaternion.identity;
		DropItemId = 0;
		CheckRadius = 0;
		VisibleEntityId = -1;
		ActualId = 0;
	}
}
