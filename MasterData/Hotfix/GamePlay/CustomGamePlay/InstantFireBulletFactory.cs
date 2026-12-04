#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class InstantFireBulletFactory
{
	public static InstantFireBullet InitBullet(World world, ref InstantFireBulletSpawnParameter spawnParameter)
	{
		InstantFireBullet oneObject = CommonObjectPool.Instance().GetOneObject<InstantFireBullet>();
		InitBulletData(world, oneObject, spawnParameter);
		return oneObject;
	}

	public static void RecycleBullet(ref InstantFireBullet bullet)
	{
		CommonObjectPool.Instance().RecycleToPool(ref bullet);
	}

	private static void InitBulletData(World world, InstantFireBullet bullet, InstantFireBulletSpawnParameter spawnParameter)
	{
		RealInitBulletData(world, bullet, spawnParameter);
	}

	private static void RealInitBulletData(World world, InstantFireBullet bullet, InstantFireBulletSpawnParameter spawnParameter)
	{
		bullet.bIsNeedToRemove = false;
		bullet.TraceOrigin = spawnParameter.SpawnPosition;
		bullet.TraceDirection = spawnParameter.SpawnDirection;
		bullet.OwnerEntityId = spawnParameter.OwnerEntityId;
		bullet.CasterEntityId = spawnParameter.CasterEntityId;
		bullet.WeaponId = spawnParameter.WeaponId;
		bullet.BulletId = spawnParameter.BulletId;
		bullet.TeamGroupID = spawnParameter.TeamGroupID;
		bullet.bIsFirstCreate = true;
		bullet.AccumulateDistance = 0f;
		bullet.HitResults.Clear();
		FInstantFireBulletModel fInstantFireBulletModel = GetBulletModel(world, bullet, spawnParameter);
		AddBDBehaviorToInstantFireBullet(world, bullet, ref fInstantFireBulletModel);
		bullet.FModel = fInstantFireBulletModel;
	}

	private static FInstantFireBulletModel GetBulletModel(World world, InstantFireBullet bullet, InstantFireBulletSpawnParameter spawnParameter)
	{
		FInstantFireBulletModel fInstantFireBulletModel = new FInstantFireBulletModel();
		if (!world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbInstantFireBullet.DataMap.ContainsKey(spawnParameter.BulletId))
		{
			Log.Error("[InstantFireBullet]子弹表中没有ID:" + spawnParameter.BulletId + "请检查前置逻辑");
			return fInstantFireBulletModel;
		}
		int behaviorGroupId = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbInstantFireBullet.DataMap[spawnParameter.BulletId].BehaviorGroupId;
		if (behaviorGroupId != 0)
		{
			AddInstantFireBehaviorGroupToModel(world, bullet, ref fInstantFireBulletModel, behaviorGroupId);
		}
		return fInstantFireBulletModel;
	}

	private static void AddBDBehaviorToInstantFireBullet(World world, InstantFireBullet bullet, ref FInstantFireBulletModel fInstantFireBulletModel)
	{
		Entity entity = world.GetEntity(bullet.OwnerEntityId);
		if (entity == null)
		{
			return;
		}
		PropertyComponent component = entity.GetComponent<PropertyComponent, Game>();
		if (component == null)
		{
			return;
		}
		for (int i = 0; i < component.InstantFireBehaviorModifyInfoList.Count; i++)
		{
			FInstantFireBehaviorModifyInfo value = component.InstantFireBehaviorModifyInfoList[i];
			if (value.ApplyTimes == 0)
			{
				continue;
			}
			value.ApplyTimes--;
			if (!(RandomUtil.worldRandomFloat(0f, 1f) > value.ApplyRate))
			{
				int behaviorGroupID = value.BehaviorGroupID;
				if (value.ModifyType == EBehaviorGroupModifyType.Add)
				{
					AddInstantFireBehaviorGroupToModel(world, bullet, ref fInstantFireBulletModel, behaviorGroupID);
				}
				else
				{
					Log.Warning($"[InstantFireBullet] 无效的ModifyType={value.ModifyType}: 移除功能未实装 无事发生");
				}
				component.InstantFireBehaviorModifyInfoList[i] = value;
			}
		}
	}

	private static void AddInstantFireBehaviorGroupToModel(World world, InstantFireBullet bullet, ref FInstantFireBulletModel fInstantFireBulletModel, int behaviorGroupId)
	{
		cfg.common.InstantFireBehaviorGroup instantFireBehaviorGroup = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbInstantFireBehaviorGroup.Get(behaviorGroupId);
		if (instantFireBehaviorGroup != null)
		{
			AssembleInstantFireBulletBehavior(world, bullet, ref fInstantFireBulletModel, fInstantFireBulletModel.OnCreateBehaviors, instantFireBehaviorGroup.OnCreateList, EInstantFireBehaviorType.EInstantBulletOnCreate);
			AssembleInstantFireBulletBehavior(world, bullet, ref fInstantFireBulletModel, fInstantFireBulletModel.OnHitBehaviors, instantFireBehaviorGroup.OnHitList, EInstantFireBehaviorType.EInstantBulletOnHit);
			AssembleInstantFireBulletBehavior(world, bullet, ref fInstantFireBulletModel, fInstantFireBulletModel.OnRemoveBehaviors, instantFireBehaviorGroup.OnRemoveList, EInstantFireBehaviorType.EInstantBulletOnRemove);
		}
		else
		{
			Log.Error("[InstantFireBullet] 找不到配置的行为ID：" + behaviorGroupId);
		}
	}

	private static void AssembleInstantFireBulletBehavior<T>(World world, InstantFireBullet bullet, ref FInstantFireBulletModel fInstantFireBulletModel, List<T> targetList, List<int> sourceList, EInstantFireBehaviorType behaviorType) where T : InstantFireBehaviorBase
	{
		TbInstantFireBehavior tbInstantFireBehavior = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbInstantFireBehavior;
		for (int i = 0; i < sourceList.Count; i++)
		{
			InstantFireBehavior instantFireBehavior = tbInstantFireBehavior.Get(sourceList[i]);
			if (instantFireBehavior == null)
			{
				Log.Error("[InstantFireBullet] behavior ID：" + sourceList[i] + " not exist");
			}
			else if (instantFireBehavior.BehaviorIndex != 0)
			{
				InstantFireBehaviorBase instantFireBehaviorBase = InstantFireBehaviorLibrary.SpawnNewBehaviorClassWithParamAndInit(world, bullet, ref fInstantFireBulletModel, behaviorType, instantFireBehavior.BehaviorIndex, instantFireBehavior.ParamA, instantFireBehavior.ParamB);
				if (instantFireBehaviorBase != null)
				{
					targetList.Add((T)instantFireBehaviorBase);
				}
				else
				{
					Log.Error("[InstantFireBullet] 射线检测子弹行为组装失败,行为" + behaviorType.ToString() + " FuncType:" + instantFireBehavior.BehaviorIndex);
				}
			}
		}
	}
}
