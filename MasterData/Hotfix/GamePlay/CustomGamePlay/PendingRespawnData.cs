using CSnap.Math;

namespace CustomGamePlay;

public struct PendingRespawnData
{
	public uint KilledCommandFrame;

	public uint RespawnAtFrame;

	public uint DeadCameraAtFrame;

	public int RespawnHp;

	public int RespawnArmor;

	public int InvincibleBuffId;

	public int SkillID;

	public float3 Position;

	public float3 Rotation;

	public uint EntityId;

	public void OnReset()
	{
		SkillID = 0;
		InvincibleBuffId = 0;
		DeadCameraAtFrame = 0u;
		KilledCommandFrame = 0u;
		RespawnAtFrame = 0u;
		RespawnHp = 0;
		RespawnArmor = 0;
		Position = float3.zero;
		Rotation = float3.zero;
		EntityId = 0u;
	}
}
