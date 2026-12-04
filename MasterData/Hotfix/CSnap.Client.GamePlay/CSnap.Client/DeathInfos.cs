using System;
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Client;

[Serializable]
public struct DeathInfos
{
	[Flags]
	public enum DeadAnim
	{
		Anim = 1,
		Rag = 2,
		SkinVFXOnly = 4,
		SkinVFX = 8,
		AnimToRag = 0x10,
		RagVFXSkin = Rag | SkinVFX,
		AnimVFXSkin = Anim | SkinVFX
	}

	[Flags]
	public enum DeadState
	{
		Stand = 1,
		Crouch = 2,
		Jumping = 4
	}

	public bool HasHitFromDir;

	public bool IsVaild;

	public bool ForceRecover;

	public float3 RayDirNormalize;

	public float2 HitedPawnForward;

	public float2 HitedPawnRight;

	public EHitGroup HitGroup;

	public DeadState m_DeadState;

	public DeadAnim m_DeadAnim;

	public float TakedDamage;

	public uint KilledWeaponID;

	public bool isRoundLastKill;

	public int SkinKillVFX;

	public string SkinKillAudio;

	public string SkinKillCameraShakeAsset;

	public float SkinKillCameraShakeDelayTimes;

	public float SkinKillAmplitudeRange;

	public bool SkinKillAllowAnim;
}
