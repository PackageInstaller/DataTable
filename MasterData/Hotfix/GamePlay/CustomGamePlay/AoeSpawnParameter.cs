using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class AoeSpawnParameter : EntitySpawnParameters
{
	public float3 SpawnPosition;

	public quaternion SpawnRotation;

	public uint CasterEntityId;

	public uint OwnerEntityId;

	public uint ReferEntityId;

	public BDSource BDSource;

	public int AoeId;

	public float3 ForwardVector;

	public FAoeDynSpawnParameter AoeDynSpawnParameter;

	public AOECreateFromType CreateFromType;

	protected override void OnReset()
	{
		SpawnPosition = float3.zero;
		SpawnRotation = quaternion.identity;
		CasterEntityId = 0u;
		OwnerEntityId = 0u;
		ReferEntityId = 0u;
		AoeId = 0;
		BDSource = default;
		ForwardVector = float3.zero;
		CreateFromType = AOECreateFromType.Undefind;
		AoeDynSpawnParameter = default;
	}
}
