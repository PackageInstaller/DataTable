using CSnap.Math;
using CSnapCheat;

namespace CustomGamePlay;

public struct BulletModel
{
	public bool UseEffectTeamColor;

	public int BulletEffectIndex;

	public float3 BulletEffectScale;

	public int MuzzleFlashEffectIndex;

	public bool MuzzleFlashUseBulletPosition;

	public bool MuzzleFlashUseFollow;

	public int BulletTrailEffectIndex;

	public int HitEffectIndex;

	public int DecalEffectIndex;

	public int EffectForwardType;

	public bool bIsCreateHitEffect;

	public float HitEffectCreateMaxDistance;

	public bool bIsCreateDecal;

	public float DecalCreateMaxDistance;

	public int HitMaterialEffectID;

	public float MaxDuration;

	public float3 Width;

	public float EnvironmentCollisionScale;

	public string SoundEffectFadein;

	public string SoundEffectFadeout;

	public string SoundEffectHit;

	public BDSource BDSource;

	public ObscuredFloat moveSpeed;

	public bool bIsOpenMaxMoveDistanceCheck;

	public ObscuredFloat MaxMoveDistance;

	public ObscuredInt maxSplitTimes;

	public ObscuredFloat BaseDamage;

	public RankFactor RankFactor;

	public float RankedDamage => RankFactor.Modify(BaseDamage);
}
