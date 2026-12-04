using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class SendCreateAoeInfoReliable : BaseReliableMsg
{
	public float3 spawnPosition;

	public quaternion spawnRotation;

	public float3 forwardVector;

	public uint casterId;

	public uint ownerId;

	public uint referId;

	public BDSource BDSource;

	public int aoeId;

	public float delayCreateTime;

	public int CreateFromType;

	public int CreateAOEType;

	public FAoeDynSpawnParameter AoeDynSpawnParameter;

	public override void OnReset()
	{
		spawnPosition = float3.zero;
		spawnRotation = quaternion.identity;
		forwardVector = float3.forward;
		casterId = 0u;
		ownerId = 0u;
		referId = 0u;
		aoeId = 0;
		CreateFromType = 0;
		CreateAOEType = 0;
		delayCreateTime = 0f;
		BDSource = default;
		AoeDynSpawnParameter = default;
	}
}
