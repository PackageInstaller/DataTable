#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class ObstacleItemEntityFactory : EntityFactory
{
	public ObstacleItemEntityFactory()
	{
		SpawnParametersType = typeof(ObstacleItemSpawnParameter);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("ObstacleItem");
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		base.OnInitComponent_Common(world, entity);
		InitCombatActorObstacleItemComponent(world, entity);
		entity.AddTag(1023);
		entity.AddComponent<RepPropertyComponent, Game>(1);
	}

	protected override void OnInitComponent_OnlyServer(World world, Entity entity)
	{
		base.OnInitComponent_OnlyServer(world, entity);
		ObstacleItemSpawnParameter obstacleItemSpawnParameter = m_SpawnParameter as ObstacleItemSpawnParameter;
		InitTableInfo(world, entity, obstacleItemSpawnParameter.ObstacleItemId);
		ObstacleItemDataInfo oneObject = CommonObjectPool.Instance().GetOneObject<ObstacleItemDataInfo>();
		oneObject.CasterId = obstacleItemSpawnParameter.CasterEntityId;
		oneObject.OwnerId = obstacleItemSpawnParameter.OwnerEntityId;
		oneObject.OwnerTeamId = (int)TeamUtils.GetGenericTeamId(world, obstacleItemSpawnParameter.OwnerEntityId).TeamId;
		oneObject.Position = obstacleItemSpawnParameter.SpawnPosition;
		oneObject.Rotation = obstacleItemSpawnParameter.SpawnRotation;
		ObstacleItem obstacleItemConfig = entity.GetComponent<ObstacleItemInfoComponent>().obstacleItemConfig;
		oneObject.ObstacleItemId = obstacleItemConfig.Id;
		if (obstacleItemConfig.Size.Count >= 3)
		{
			oneObject.Size.x = (float)obstacleItemConfig.Size[0] * 0.001f;
			oneObject.Size.y = (float)obstacleItemConfig.Size[1] * 0.001f;
			oneObject.Size.z = (float)obstacleItemConfig.Size[2] * 0.001f;
		}
		oneObject.Duration = (float)obstacleItemConfig.Time / 1000f;
		oneObject.RankFactor = new RankFactor(obstacleItemSpawnParameter.RankFactorThousand);
		oneObject.BDSource = obstacleItemSpawnParameter.BDSource;
		world.GetSingletonComponent<AllObstacleItemDataComponent>().AddObstacleItemDataInfoWithEntity(entity.ID, oneObject);
		entity.AddComponent<PropertyComponent, Game>(0, (PropertyComponent comp) =>
		{
			comp.OwnerId = entity.ID;
		}).Initialize(world);
		InitAttackTag(world, entity);
	}

	protected override void OnInitComponent_OnlyClient(World world, Entity entity)
	{
		base.OnInitComponent_OnlyClient(world, entity);
		PropertyComponent component = entity.GetComponent<PropertyComponent>();
		if (component != null)
		{
			component.Initialize(world);
		}
		else
		{
			Log.Error($"Entity {entity.ID} not have PropertyComponent");
		}
		entity.AddComponent<ObstacleItemTransformLerpComponent, Game>(1);
		if (!world.IsStandalone)
		{
			ObstacleItemNetDataComponent component2 = entity.GetComponent<ObstacleItemNetDataComponent>();
			InitTableInfo(world, entity, component2.ObstacleItemId);
			InitAttackTag(world, entity);
		}
	}

	private void InitAttackTag(World world, Entity entity)
	{
		if (entity.GetComponent<ObstacleItemInfoComponent>().obstacleItemConfig.IgnoreDamage == 0)
		{
			entity.AddTag(36);
		}
	}

	protected override void OnInitComponent_Authority(World world, Entity entity)
	{
		base.OnInitComponent_Authority(world, entity);
		ObstacleItemSpawnParameter ObstacleItemSpawnParameter = m_SpawnParameter as ObstacleItemSpawnParameter;
		entity.AddComponent<TransformPositionComponent, Game>(0, (TransformPositionComponent comp) =>
		{
			comp.LogicPosition = ((ObstacleItemSpawnParameter != null) ? ObstacleItemSpawnParameter.SpawnPosition : float3.zero);
			comp.EnableInterpolate = true;
		});
		InitObstacleItemNetDataComponent(world, entity);
	}

	private void InitCombatActorObstacleItemComponent(World world, Entity entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = entity.GetComponent<BaseCombatActorComponent>();
		if (baseCombatActorComponent == null)
		{
			baseCombatActorComponent = entity.AddComponent<BaseCombatActorComponent>(1);
		}
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new CombatActorObstacleItem(world, entity);
		}
	}

	private void InitObstacleItemNetDataComponent(World world, Entity entity)
	{
		ObstacleItemSpawnParameter ObstacleItemSpawnParameter = m_SpawnParameter as ObstacleItemSpawnParameter;
		world.GetSingletonComponent<AllObstacleItemDataComponent>();
		if (!world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbObstacleItem.DataMap.ContainsKey(ObstacleItemSpawnParameter.ObstacleItemId))
		{
			Log.Error("[ObstacleItem]ObstacleItem配置错误，表中没有ObstacleItem字段ID:" + ObstacleItemSpawnParameter.ObstacleItemId);
		}
		ObstacleItem ObstacleItemInfo = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbObstacleItem.DataMap[ObstacleItemSpawnParameter.ObstacleItemId];
		entity.AddComponent(0, (ObstacleItemNetDataComponent comp) =>
		{
			comp.Position = ObstacleItemSpawnParameter.SpawnPosition;
			comp.Rotation = ObstacleItemSpawnParameter.SpawnRotation;
			comp.LeftTime = ((ObstacleItemInfo != null) ? ((float)ObstacleItemInfo.Time * 0.001f) : 0f);
			comp.ObstacleItemId = ObstacleItemSpawnParameter.ObstacleItemId;
			comp.CasterEntityId = ObstacleItemSpawnParameter.CasterEntityId;
			comp.OwnerEntityId = ObstacleItemSpawnParameter.OwnerEntityId;
			comp.TeamId = TeamUtils.GetGenericTeamId(world, ObstacleItemSpawnParameter.OwnerEntityId).TeamId;
			comp.Camp = (uint)TeamUtils.GetTeamCamp(world, ObstacleItemSpawnParameter.OwnerEntityId);
		});
	}

	private void InitTableInfo(World world, Entity entity, int instanceId)
	{
		ObstacleItemInfoComponent obstacleItemInfoComponent = entity.AddComponent<ObstacleItemInfoComponent, Game>(1);
		world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		if (!world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbObstacleItem.DataMap.TryGetValue(instanceId, out var value))
		{
			Log.Error("[ObstacleItem]ObstacleItem配置错误，表中没有ObstacleItem字段ID:" + instanceId);
		}
		else
		{
			obstacleItemInfoComponent.obstacleItemConfig = value;
		}
	}
}
