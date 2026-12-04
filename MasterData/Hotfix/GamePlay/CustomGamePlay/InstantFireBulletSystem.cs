using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

public class InstantFireBulletSystem
{
	public World World;

	public List<InstantFireBullet> InstantBullets;

	private const int MAX_ITER_NUM = 10;

	public InstantFireBulletSystem(World world)
	{
		World = world;
		InstantBullets = new List<InstantFireBullet>();
	}

	public bool Execute(ref List<ImpactInfo> impactList)
	{
		bool result = false;
		for (int i = 0; i < InstantBullets.Count; i++)
		{
			if (ExecuteBullet(InstantBullets[i], ref impactList))
			{
				result = true;
			}
		}
		return result;
	}

	private bool ExecuteBullet(InstantFireBullet bullet, ref List<ImpactInfo> impactList)
	{
		int num = 0;
		bool result = false;
		while (!bullet.bIsNeedToRemove && num < 10)
		{
			if (HandleOneBulletOneTrace(World, bullet, ref impactList))
			{
				result = true;
			}
			num++;
		}
		InstantFireBulletFactory.RecycleBullet(ref bullet);
		return result;
	}

	private bool HandleOneBulletOneTrace(World world, InstantFireBullet bullet, ref List<ImpactInfo> impactList)
	{
		List<bool> list = CollectionPool<List<bool>, bool>.Get();
		HandleInitialCreation(bullet);
		bool flag = PerformLineTrace(world, bullet);
		if (flag)
		{
			HandleHitTriggers(world, bullet);
		}
		ProcessPenetration(world, bullet);
		if (flag)
		{
			ExecuteOnHitBehaviors(bullet, list);
		}
		UpdateImpactList(bullet, impactList);
		float weaponRange = GetWeaponRange(world, bullet.WeaponId);
		UpdateBulletPosition(bullet, weaponRange);
		if (DetermineIfBulletShouldBeDestroyed(list) || bullet.AccumulateDistance >= weaponRange)
		{
			ExecuteOnRemoveBehaviors(bullet);
			bullet.bIsNeedToRemove = true;
		}
		CollectionPool<List<bool>, bool>.Release(list);
		return flag;
	}

	private void HandleInitialCreation(InstantFireBullet bullet)
	{
		if (!bullet.bIsFirstCreate)
		{
			return;
		}
		bullet.bIsFirstCreate = false;
		if (bullet.FModel.OnCreateBehaviors == null)
		{
			return;
		}
		for (int i = 0; i < bullet.FModel.OnCreateBehaviors.Count; i++)
		{
			if (bullet.FModel.OnCreateBehaviors[i] != null)
			{
				bullet.FModel.OnCreateBehaviors[i].DoOnCreate();
			}
		}
	}

	private float GetWeaponRange(World world, uint weaponId)
	{
		float result = 200f;
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId);
		if (weaponPersistenceConfigData != null)
		{
			result = weaponPersistenceConfigData.WeaponRange;
		}
		return result;
	}

	private bool PerformLineTrace(World world, InstantFireBullet bullet)
	{
		bullet.HitResults.Clear();
		WeaponFireUtil.CacheIgnoreEntityIds.Clear();
		WeaponFireUtil.CacheIgnoreEntityIds.Add(bullet.OwnerEntityId);
		if (bullet.LastHitEntityId != 0)
		{
			WeaponFireUtil.CacheIgnoreEntityIds.Add(bullet.LastHitEntityId);
		}
		bool flag = WeaponFireUtil.StartCalcWeaponFire_LineTrace(world, bullet.CasterEntityId, bullet.WeaponId, bullet.OwnerEntityId, bullet.TeamGroupID, bullet.TraceOrigin, bullet.TraceDirection, bullet.PenetratedTimes, ref bullet.HitResults, withDetailPenetration: true, withDamage: true, WeaponFireUtil.CacheIgnoreEntityIds);
		for (int i = 0; i < bullet.HitResults.Count; i++)
		{
			ImpactInfo value = bullet.HitResults[i];
			value.BulletId = bullet.BulletId;
			bullet.HitResults[i] = value;
		}
		bullet.LastHitEntityId = 0u;
		if (flag && bullet.HitResults.Count > 0)
		{
			bullet.LastHitEntityId = bullet.HitResults[0].HitEntityId;
		}
		return flag;
	}

	private void HandleHitTriggers(World world, InstantFireBullet bullet)
	{
		foreach (ImpactInfo hitResult in bullet.HitResults)
		{
			Entity entity = world.GetEntity(hitResult.HitEntityId);
			if (entity != null)
			{
				IEntityActor entityActor = world.GetEntityActor<IEntityActor>(entity);
				if (entityActor != null && entityActor is IBeHitTriggerAble beHitTriggerAble)
				{
					beHitTriggerAble.OnHit(world, hitResult);
				}
			}
		}
	}

	private void ProcessPenetration(World world, InstantFireBullet bullet)
	{
		int penetrateLevel = bullet.PenetrateLevel;
		world.GetService<IPhysicsService>(EServiceType.PhysicsService).FilterCannotPenetrateColliders(world, penetrateLevel, ref bullet.HitResults);
		if (!bullet.CanPenetrate)
		{
			for (int num = bullet.HitResults.Count - 1; num >= 1; num--)
			{
				bullet.HitResults.RemoveAt(num);
			}
		}
	}

	private void ExecuteOnHitBehaviors(InstantFireBullet bullet, List<bool> onHitNeedDestroyList)
	{
		if (bullet.FModel.OnHitBehaviors == null)
		{
			return;
		}
		for (int i = 0; i < bullet.FModel.OnHitBehaviors.Count; i++)
		{
			if (bullet.FModel.OnHitBehaviors[i] != null)
			{
				FInstantFireOnHitResult fInstantFireOnHitResult = bullet.FModel.OnHitBehaviors[i].DoHit();
				onHitNeedDestroyList.Add(fInstantFireOnHitResult.bIsNeedDestroyThisHit);
				if (fInstantFireOnHitResult.bIsInterruptOnHit)
				{
					break;
				}
			}
		}
	}

	private void UpdateImpactList(InstantFireBullet bullet, List<ImpactInfo> impactList)
	{
		int penetratedTimes = bullet.PenetratedTimes;
		for (int i = 0; i < bullet.HitResults.Count; i++)
		{
			ImpactInfo value = bullet.HitResults[i];
			value.BulletId = bullet.BulletId;
			if (penetratedTimes > 0)
			{
				value.bAlreadyPenetrated = true;
			}
			else if (i > 0)
			{
				value.bAlreadyPenetrated = true;
			}
			bullet.HitResults[i] = value;
		}
		impactList.AddRange(bullet.HitResults);
	}

	private void UpdateBulletPosition(InstantFireBullet bullet, float weaponRange)
	{
		if (bullet.HitResults.Count > 0)
		{
			int index = bullet.HitResults.Count - 1;
			float3 hitLocation = bullet.HitResults[index].HitLocation;
			float3 traceOrigin = bullet.TraceOrigin;
			bullet.AccumulateDistance = math.distance(hitLocation, traceOrigin);
			bullet.TraceOrigin = hitLocation;
		}
		else
		{
			bullet.AccumulateDistance = weaponRange;
		}
	}

	private bool DetermineIfBulletShouldBeDestroyed(List<bool> onHitNeedDestroyList)
	{
		if (onHitNeedDestroyList.Count != 0)
		{
			if (onHitNeedDestroyList.Count > 0)
			{
				return !onHitNeedDestroyList.Contains(item: false);
			}
			return false;
		}
		return true;
	}

	private void ExecuteOnRemoveBehaviors(InstantFireBullet bullet)
	{
		if (bullet.FModel.OnRemoveBehaviors == null)
		{
			return;
		}
		for (int i = 0; i < bullet.FModel.OnRemoveBehaviors.Count; i++)
		{
			if (bullet.FModel.OnRemoveBehaviors[i] != null)
			{
				bullet.FModel.OnRemoveBehaviors[i].DoOnRemove();
			}
		}
	}
}
