using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class BulletDebugPosDataComponent : BaseComponent
{
	public float3 Position;

	public float3 Forward;

	public override void OnReset()
	{
		Position = float3.zero;
		Forward = float3.zero;
	}
}
