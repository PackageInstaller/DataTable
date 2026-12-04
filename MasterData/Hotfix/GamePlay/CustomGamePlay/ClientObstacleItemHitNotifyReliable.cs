using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class ClientObstacleItemHitNotifyReliable : BaseReliableMsg
{
	public uint entityId;

	public float3 position;

	public override void OnReset()
	{
		entityId = 0u;
		position = float3.zero;
	}
}
