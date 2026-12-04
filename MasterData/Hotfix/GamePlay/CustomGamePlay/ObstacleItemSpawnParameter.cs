using CSnap.Core;
using CSnap.Math;
using CSnapCheat;

namespace CustomGamePlay;

public class ObstacleItemSpawnParameter : EntitySpawnParameters
{
	public float3 SpawnPosition;

	public quaternion SpawnRotation;

	public uint CasterEntityId;

	public uint OwnerEntityId;

	public int ObstacleItemId;

	public BDSource BDSource;

	public ObscuredInt RankFactorThousand;

	protected override void OnReset()
	{
		SpawnPosition = float3.zero;
		SpawnRotation = quaternion.identity;
		CasterEntityId = 0u;
		OwnerEntityId = 0u;
		ObstacleItemId = 0;
		BDSource = default;
		RankFactorThousand = 0;
	}
}
