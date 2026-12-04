#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CSnapCheat;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class BulletEntityFactory : EntityFactory
{
	public BulletEntityFactory()
	{
		SpawnParametersType = typeof(BulletSpawnParameter);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("Bullet");
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		base.OnInitComponent_Common(world, entity);
		EntityIdentity entityIdentity = entity.ID;
		if ((entityIdentity.Usage == EEntityUsage.Replicated && (world.IsRunningDedicatedServer() || world.IsStandalone)) || (entityIdentity.Usage == EEntityUsage.ClientOnly && world.IsRunningClient()))
		{
			BulletSpawnParameter bulletSpawnParameter = (BulletSpawnParameter)m_SpawnParameter;
			entity.AddComponent<BulletNetDataComponent, Game>(1).paramStruct = bulletSpawnParameter.paramStruct;
		}
		InitCombatActorBulletComponent(world, entity);
		InitBulletNetComponent(world, entity);
		InitBulletNetRoleComponent(world, entity);
		InitBulletDataComponent(world, entity);
	}

	protected override void OnInitComponent_OnlyClient(World world, Entity entity)
	{
		base.OnInitComponent_OnlyClient(world, entity);
		InitBulletPositionLerpComponent(world, entity);
	}

	private void InitCombatActorBulletComponent(World world, Entity entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = entity.AddComponent<BaseCombatActorComponent>(1);
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new CombatActorBullet(world, entity);
		}
	}

	private void InitBulletNetComponent(World world, Entity entity)
	{
		BulletNetDataComponent component = entity.GetComponent<BulletNetDataComponent>();
		entity.AddComponent<BulletNetOwnerComponent>(1).NetOwnerID = component.paramStruct.NetOwnerId;
	}

	private void InitBulletNetRoleComponent(World world, Entity entity)
	{
		EntityIdentity entityIdentity = entity.ID;
		if (entityIdentity.Usage == EEntityUsage.Replicated)
		{
			entity.AddComponent<BulletReplicatedMarkComponent, Game>(1);
		}
		else if (entityIdentity.Usage == EEntityUsage.ClientOnly)
		{
			entity.AddComponent<BulletClientOnlyMarkComponent, Game>(1);
		}
	}

	private void InitBulletDataComponent(World world, Entity entity)
	{
		RealInitBulletDynDataComponent(world, entity);
		RealInitBulletDataComponent(world, entity);
	}

	private void InitBulletPositionLerpComponent(World world, Entity entity)
	{
		BulletNetDataComponent component = entity.GetComponent<BulletNetDataComponent>();
		BulletTransformLerpComponent bulletTransformLerpComponent = entity.AddComponent<BulletTransformLerpComponent, Game>(1);
		float3 spawnPosition = component.paramStruct.SpawnPosition;
		if (math.isnan(spawnPosition.x) || math.isnan(spawnPosition.y) || math.isnan(spawnPosition.z))
		{
			Log.Error($"[BulletEntityFactory][InitBulletPositionLerpComponent][exception] spawn position nan : {spawnPosition}, bullet id:{component.paramStruct.BulletId}");
		}
		bulletTransformLerpComponent.CurrentPosition = component.paramStruct.SpawnPosition;
		bulletTransformLerpComponent.LastLogicPosition = component.paramStruct.SpawnPosition;
		bulletTransformLerpComponent.CurrentLogicPosition = component.paramStruct.SpawnPosition;
		bulletTransformLerpComponent.ElapsedTime = 0f;
	}

	private void RealInitBulletDataComponent(World world, Entity entity)
	{
		entity.AddTag(1007);
		BulletNetDataComponent component = entity.GetComponent<BulletNetDataComponent>();
		BulletDataComponent bulletDataComponent = entity.AddComponent<BulletDataComponent, Game>(1);
		bulletDataComponent.Position = component.paramStruct.SpawnPosition;
		bulletDataComponent.Rotation = component.paramStruct.SpawnRotation;
		bulletDataComponent.LastPosition = component.paramStruct.SpawnPosition;
		bulletDataComponent.ForwardVector = component.paramStruct.ForwardVector;
		bulletDataComponent.SpawnForwardVector = component.paramStruct.ForwardVector;
		bulletDataComponent.OwnerEntityId = component.paramStruct.OwnerEntityId;
		bulletDataComponent.OwnerTeamId = (int)TeamUtils.GetTeamGroupId(world, component.paramStruct.OwnerEntityId);
		bulletDataComponent.CasterEntityId = component.paramStruct.CasterEntityId;
		bulletDataComponent.BulletId = component.paramStruct.BulletId;
		bulletDataComponent.bIsFirstCreate = true;
		bulletDataComponent.AccumulateDistance = 0f;
		bulletDataComponent.hitResultList = new List<ImpactInfo>();
		bulletDataComponent.existTime = 0f;
		bulletDataComponent.bIsNeedToRemove = false;
		bulletDataComponent.FireIndex = component.paramStruct.DynamicParam.FireIndex;
		BulletModelDataComponent bulletModelDataComponent = entity.AddComponent<BulletModelDataComponent, Game>(1);
		bulletModelDataComponent.Initialize();
		bulletModelDataComponent.Model = GetBulletModel(world, entity, bulletModelDataComponent.bulletModelBehavior, ref component.paramStruct);
		AddBdExtraBasePropertyToBullet(world, entity, bulletModelDataComponent.bulletModelBehavior.bulletAttribute.BulletTags, ref bulletModelDataComponent.Model, ref component.paramStruct);
		AddBDBehaviorToBullet(world, entity, bulletModelDataComponent.bulletModelBehavior, ref bulletModelDataComponent.Model, ref component.paramStruct);
	}

	private void RealInitBulletDynDataComponent(World world, Entity entity)
	{
		BulletNetDataComponent component = entity.GetComponent<BulletNetDataComponent>();
		BulletDynamicParamComponent bulletDynamicParamComponent = entity.AddComponent<BulletDynamicParamComponent, Game>(1);
		bulletDynamicParamComponent.TargetEntityId = component.paramStruct.DynamicParam.TargetEntityId;
		bulletDynamicParamComponent.EndPosition = component.paramStruct.DynamicParam.EndPosition;
		bulletDynamicParamComponent.ProjectilePitchAngle = component.paramStruct.DynamicParam.ProjectilePitchAngle;
		bulletDynamicParamComponent.ProjectileGravity = component.paramStruct.DynamicParam.ProjectileGravity;
		bulletDynamicParamComponent.ProjectileInitVelocity = component.paramStruct.DynamicParam.ProjectileInitVelocity;
		bulletDynamicParamComponent.InitialForwardVector = component.paramStruct.DynamicParam.InitialForwardVector;
	}

	private BulletModel GetBulletModel(World world, Entity bulletEntity, BulletModelBehavior bulletModelBehavior, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		if (!world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBullet.DataMap.TryGetValue(bulletSpawnParameterStruct.BulletId, out var value))
		{
			Log.Error("[Bullet]子弹表中没有ID:" + bulletSpawnParameterStruct.BulletId + "请检查前置逻辑");
			return default;
		}
		bulletModelBehavior.bulletAttribute = BulletUtil.PopulateBulletAttribute(value);
		BulletModel bulletModel = default;
		BulletUtil.PopulateBulletModel(value, bulletSpawnParameterStruct.DynamicParam.BDSource, bulletSpawnParameterStruct.DynamicParam.RankFactorThousand, ref bulletModel);
		AddBulletBehaviorGroupToModel(world, bulletEntity, bulletModelBehavior, ref bulletModel, value.BehaviorIndex, ref bulletSpawnParameterStruct);
		return bulletModel;
	}

	private void AddBdExtraBasePropertyToBullet(World world, Entity bullet, List<int> bulletTags, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		if (world.GetEntity(bulletSpawnParameterStruct.OwnerEntityId) != null)
		{
			uint ownerEntityId = bulletSpawnParameterStruct.OwnerEntityId;
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, ownerEntityId, EPropertyEnum.BulletExtraDamage);
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(world, ownerEntityId, EPropertyEnum.BulletExtraDamageRaisePercent);
			finalPropertyValue = GamePlayStaticUtils.GetBulletPropertyModifyByTag(world, ownerEntityId, bulletTags, finalPropertyValue, EPropertyEnum.BulletExtraDamage);
			finalPropertyValue2 = GamePlayStaticUtils.GetBulletPropertyModifyByTag(world, ownerEntityId, bulletTags, finalPropertyValue2, EPropertyEnum.BulletExtraDamageRaisePercent);
			ref ObscuredFloat baseDamage = ref bulletModel.BaseDamage;
			baseDamage = (float)baseDamage + finalPropertyValue;
			ref ObscuredFloat baseDamage2 = ref bulletModel.BaseDamage;
			baseDamage2 = (float)baseDamage2 * (1f + finalPropertyValue2);
		}
	}

	private void AddBDBehaviorToBullet(World world, Entity bullet, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		Entity entity = world.GetEntity(bulletSpawnParameterStruct.OwnerEntityId);
		if (entity == null)
		{
			return;
		}
		PropertyComponent component = entity.GetComponent<PropertyComponent, Game>();
		if (component == null)
		{
			return;
		}
		for (int i = 0; i < component.bulletModifyBehaviorList.Count; i++)
		{
			FBulletBehaviorModifyInfo value = component.bulletModifyBehaviorList[i];
			if (value.ApplyTimes == 0)
			{
				continue;
			}
			value.ApplyTimes--;
			if (RandomUtil.worldRandomFloat(0f, 1f) >= value.ApplyRate)
			{
				continue;
			}
			int behaviorGroupID = value.BehaviorGroupID;
			if (value.ModifyType == EBehaviorGroupModifyType.Add)
			{
				bool flag = false;
				for (int j = 0; j < bulletModelBehavior.bulletAttribute.BulletTags.Count; j++)
				{
					int item = bulletModelBehavior.bulletAttribute.BulletTags[j];
					if (value.ModifyBulletTags.Contains(item))
					{
						flag = true;
						break;
					}
				}
				if ((value.ModifyBulletTags.Count == 0) | flag)
				{
					AddBulletBehaviorGroupToModel(world, bullet, bulletModelBehavior, ref bulletModel, behaviorGroupID, ref bulletSpawnParameterStruct);
				}
			}
			component.bulletModifyBehaviorList[i] = value;
		}
	}

	private void AddBulletBehaviorGroupToModel(World world, Entity bulletEntity, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, int groupBehaviorId, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		BulletBehaviorGroup bulletBehaviorGroup = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBulletBehaviorGroup.Get(groupBehaviorId);
		if (bulletBehaviorGroup != null)
		{
			AssembleBulletBehavior(world, bulletEntity, bulletModelBehavior, ref bulletModel, bulletModelBehavior.OnBulletTweenBehaviorList, bulletBehaviorGroup.OnBulletTweenList, EBulletBehaviorType.EBulletOnTween, ref bulletSpawnParameterStruct);
			AssembleBulletBehavior(world, bulletEntity, bulletModelBehavior, ref bulletModel, bulletModelBehavior.OnBulletCheckHitBehaviorList, bulletBehaviorGroup.OnCheckHitList, EBulletBehaviorType.EBulletCheckHit, ref bulletSpawnParameterStruct);
			AssembleBulletBenchMarkBehavior(world, bulletEntity, bulletModelBehavior, ref bulletModel, ref bulletSpawnParameterStruct, bulletBehaviorGroup);
		}
		else
		{
			Log.Error("[Bullet]找不到配置的行为ID：" + groupBehaviorId);
		}
	}

	private void AssembleBulletBehavior<T>(World world, Entity bulletEntity, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, List<T> targetList, List<int> sourceList, EBulletBehaviorType behaviorType, ref BulletSpawnParameterStruct bulletSpawnParameterStruct) where T : BulletBehaviorBase
	{
		TbBulletBehavior tbBulletBehavior = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBulletBehavior;
		for (int i = 0; i < sourceList.Count; i++)
		{
			BulletBehavior bulletBehavior = tbBulletBehavior.Get(sourceList[i]);
			if (bulletBehavior == null)
			{
				Log.Error("[Bullet]行为ID：" + sourceList[i] + " 不存在,请检查配置表");
			}
			else if (bulletBehavior.BehaviorIndex != 0)
			{
				BulletBehaviorBase bulletBehaviorBase = BulletBehaviorLibrary.SpawnNewBehaviorClassWithParamAndInit(world, bulletEntity, bulletModelBehavior, ref bulletModel, behaviorType, bulletBehavior.BehaviorIndex, bulletBehavior.ParamA, bulletBehavior.ParamB, bulletBehavior.ParamC, bulletBehavior.ParamD, ref bulletSpawnParameterStruct);
				if (bulletBehaviorBase != null)
				{
					targetList.Add((T)bulletBehaviorBase);
					continue;
				}
				Log.Error("[Bullet]子弹行为组装失败,行为" + behaviorType.ToString() + " Index:" + bulletBehavior.BehaviorIndex + " 行为ID：" + sourceList[i]);
			}
		}
	}

	private void AssembleBulletBenchMarkBehavior(World world, Entity bulletEntity, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct, BulletBehaviorGroup bulletBehaviorGroup)
	{
		TbBulletBehavior tbBulletBehavior = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBulletBehavior;
		List<int> benchMarkBehaviorList = bulletBehaviorGroup.BenchMarkBehaviorList;
		for (int i = 0; i < benchMarkBehaviorList.Count; i++)
		{
			if (tbBulletBehavior.DataMap.TryGetValue(benchMarkBehaviorList[i], out var value))
			{
				BulletBenchMarkBehaviorBase bulletBenchMarkBehaviorBase = BulletUtil.SpawnNewBenchMarkBehavior((EBulletBenchMarkBehaviorType)value.BehaviorIndex);
				if (bulletBenchMarkBehaviorBase != null)
				{
					EBulletBehaviorType behaviorType = (EBulletBehaviorType)value.BehaviorType;
					bulletBenchMarkBehaviorBase.Init(bulletEntity, bulletModelBehavior.bulletAttribute.BulletTags, ref bulletModel, world);
					bulletBenchMarkBehaviorBase.SetBehaviorType(behaviorType);
					bulletBenchMarkBehaviorBase.AnalysisLogicParam(bulletEntity, ref bulletModel, ref bulletSpawnParameterStruct, behaviorType, value.LogicParamA, value.LogicParamB, value.LogicParamC, value.LogicParamD);
					bulletBenchMarkBehaviorBase.AnalysisParam(bulletEntity, value.ParamA, value.ParamB, value.ParamC, value.ParamD, bulletModelBehavior, ref bulletModel, ref bulletSpawnParameterStruct);
					if (!bulletModelBehavior.BulletBehaviorDic.ContainsKey(behaviorType))
					{
						List<BulletBenchMarkBehaviorBase> value2 = CollectionPool<List<BulletBenchMarkBehaviorBase>, BulletBenchMarkBehaviorBase>.Get();
						bulletModelBehavior.BulletBehaviorDic.TryAdd(behaviorType, value2);
					}
					bulletModelBehavior.BulletBehaviorDic[behaviorType].Add(bulletBenchMarkBehaviorBase);
				}
			}
			else
			{
				Log.Error($"[Bullet] id:{bulletSpawnParameterStruct.BulletId} tbBulletBehavior Don't Contains behavior {benchMarkBehaviorList[i]}");
			}
		}
	}
}
