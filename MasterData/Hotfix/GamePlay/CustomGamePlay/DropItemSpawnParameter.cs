using CSnap.Core;
using CSnap.Math;
using cfg.common;

namespace CustomGamePlay;

public class DropItemSpawnParameter : EntitySpawnParameters
{
	public float3 StartPosition;

	public float3 SpawnPosition;

	public quaternion SpawnRotation;

	public uint CasterEntityId;

	public uint OwnerEntityId;

	public int VisibleEntityId = -1;

	public int DropItemId;

	public int ActualId;

	public EDropItemWayEnum dropItemWay;

	protected override void OnReset()
	{
		SpawnPosition = float3.zero;
		SpawnRotation = quaternion.identity;
		CasterEntityId = 0u;
		OwnerEntityId = 0u;
		VisibleEntityId = -1;
		DropItemId = 0;
		ActualId = 0;
		dropItemWay = EDropItemWayEnum.None;
	}
}
