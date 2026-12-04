using CSnap.Core;
using CSnap.Math;
using cfg.common;

namespace CustomGamePlay;

public class SendCreateDropItemInfoReliable : BaseReliableMsg
{
	public float3 SpawnPosition;

	public quaternion SpawnRotation;

	public int DropItemId;

	public uint CasterId;

	public uint OwnerId;

	public EDropItemWayEnum DropItemWay;

	public override void OnReset()
	{
		SpawnPosition = float3.zero;
		SpawnRotation = quaternion.identity;
		DropItemId = 0;
		CasterId = 0u;
		OwnerId = 0u;
		DropItemWay = EDropItemWayEnum.None;
	}
}
