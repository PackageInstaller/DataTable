using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class InstantFireBullet : IResetable
{
	public float3 TraceOrigin;

	public float3 TraceDirection;

	public uint OwnerEntityId;

	public uint CasterEntityId;

	public uint WeaponId;

	public int BulletId;

	public bool bIsFirstCreate;

	public float AccumulateDistance;

	public bool bIsNeedToRemove;

	public int PenetrateLevel;

	public int PenetratedTimes;

	public uint LastHitEntityId;

	public ETeam TeamGroupID;

	public List<ImpactInfo> HitResults = new List<ImpactInfo>(10);

	public FInstantFireBulletModel FModel;

	public bool CanPenetrate => PenetrateLevel > 0;

	public void Reset()
	{
		ResetBehaviorList(ref FModel, FModel.OnCreateBehaviors);
		ResetBehaviorList(ref FModel, FModel.OnHitBehaviors);
		ResetBehaviorList(ref FModel, FModel.OnRemoveBehaviors);
		TeamGroupID = ETeam.NoTeam;
		TraceOrigin = float3.zero;
		TraceDirection = float3.zero;
		OwnerEntityId = 0u;
		CasterEntityId = 0u;
		WeaponId = 0u;
		BulletId = 0;
		bIsFirstCreate = true;
		AccumulateDistance = 0f;
		bIsNeedToRemove = false;
		LastHitEntityId = 0u;
		PenetrateLevel = 0;
		FModel = default;
		PenetratedTimes = 0;
		HitResults.Clear();
	}

	private void ResetBehaviorList<T>(ref FInstantFireBulletModel model, List<T> behaviorList) where T : InstantFireBehaviorBase
	{
		if (behaviorList != null)
		{
			CommonObjectPool.Instance().RecycleContainerAllToPool(behaviorList);
			CollectionPool<List<T>, T>.Release(behaviorList);
		}
	}
}
