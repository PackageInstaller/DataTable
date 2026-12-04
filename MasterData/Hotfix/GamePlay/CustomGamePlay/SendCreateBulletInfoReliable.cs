using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class SendCreateBulletInfoReliable : BaseReliableMsg
{
	public float3 spawnPosition;

	public float3 spawnRotation;

	public float3 forwardVector;

	public uint casterId;

	public uint ownerId;

	public int bulletId;

	public uint netOwnerId;

	public bool bIsClientEntity;

	public FBulletDynamicParam dynamicParam;

	public override void OnReset()
	{
		spawnPosition = float3.zero;
		spawnRotation = float3.zero;
		forwardVector = float3.zero;
		bIsClientEntity = true;
		casterId = 0u;
		ownerId = 0u;
		bulletId = 0;
		netOwnerId = 0u;
		dynamicParam = default;
	}
}
