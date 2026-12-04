using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public abstract class BulletBenchMarkBehaviorBase : BulletBehaviorBase
{
	public EBulletBehaviorType BulletBehaviorType;

	public float TickTime;

	public float TickTimeHandle;

	protected EBulletHitHandleType BulletHitHandleType;

	public void DoExecute(EBulletBehaviorType bulletBehaviorType)
	{
		if (bulletBehaviorType != EBulletBehaviorType.EBulletOnHit || CheckHitLegal())
		{
			OnDoExecute(bulletBehaviorType);
		}
	}

	public abstract void OnDoExecute(EBulletBehaviorType bulletBehaviorType);

	protected virtual void OnUpdate()
	{
	}

	public void Update()
	{
		OnUpdate();
	}

	public void SetBehaviorType(EBulletBehaviorType bulletBehaviorType)
	{
		BulletBehaviorType = bulletBehaviorType;
	}

	public void AnalysisLogicParam(Entity bulletEntity, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameter, EBulletBehaviorType behaviorType, List<int> logicParamA, List<int> logicParamB, List<int> logicParamC, List<int> logicParamD)
	{
		switch (behaviorType)
		{
		case EBulletBehaviorType.EBulletTick:
			TickTime = ((logicParamA.Count > 0) ? ((float)logicParamA[0] / 1000f) : 0f);
			TickTimeHandle = 0f;
			break;
		case EBulletBehaviorType.EBulletOnHit:
			BulletHitHandleType = (EBulletHitHandleType)logicParamA.GetByIndex(0);
			break;
		}
		OnAnalysisLogicParam(bulletEntity, ref bulletModel, ref bulletSpawnParameter, behaviorType, logicParamA, logicParamB, logicParamC, logicParamD);
	}

	public virtual void OnAnalysisLogicParam(Entity bulletEntity, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameter, EBulletBehaviorType behaviorType, List<int> logicParamA, List<int> logicParamB, List<int> logicParamC, List<int> logicParamD)
	{
	}

	protected bool CheckHitLegal()
	{
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		entity.GetComponent<BulletModelDataComponent, Game>();
		if (component.hitResultList.Count == 0)
		{
			return false;
		}
		ImpactInfo impactInfo = component.hitResultList[0];
		if (BulletHitHandleType == EBulletHitHandleType.All)
		{
			return true;
		}
		if (BulletHitHandleType == EBulletHitHandleType.Pawn)
		{
			if ((uint)impactInfo.HitEntityId == 0)
			{
				return false;
			}
			Entity entity2 = OwnerWorld.GetEntity(impactInfo.HitEntityId);
			if (entity2 == null || entity2.HasTag(1023))
			{
				return false;
			}
			return true;
		}
		if (BulletHitHandleType == EBulletHitHandleType.Environment)
		{
			return (uint)impactInfo.HitEntityId == 0;
		}
		if (BulletHitHandleType == EBulletHitHandleType.ObstacleItem)
		{
			if ((uint)impactInfo.HitEntityId == 0)
			{
				return false;
			}
			Entity entity3 = OwnerWorld.GetEntity(impactInfo.HitEntityId);
			if (entity3 == null || !entity3.HasTag(1023))
			{
				return false;
			}
			return true;
		}
		return true;
	}
}
