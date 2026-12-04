using System.Collections.Generic;

namespace CustomGamePlay;

public struct AoeModel
{
	public bool isInit;

	public int AoeId;

	public int AoeEffectIndex;

	public int AoeHitEffectIndex;

	public int HitEffectSocketNameIndex;

	public float Radius;

	public float LifeTime;

	public float TickTime;

	public float MoveSpeed;

	public bool bIsNeedCreateOnGround;

	public List<int> AoeTags;

	public bool bIsDestroyWithOwner;

	public bool bIsDestroyWithCaster;

	public bool bIsDestroyWhenPoiJump;

	public List<AoeCheckRangeBehaviorBase> AoeCheckRangeFuncList;

	public List<AoeTweenBehaviorBase> AoeOnTweenFuncList;

	public Dictionary<EAoeBehaviorType, List<AoeBenchMarkBehavior>> AoeBehaviorDic;

	public string SoundEffectFadein;

	public string SoundEffectFadeout;

	public string SoundEffectHit;

	public int SpawnNumLimit;

	public RankFactor RankFactor;

	public bool bIsNeedSyncInRangeList;

	public bool bIsNeedSyncCreateInRangeList;
}
