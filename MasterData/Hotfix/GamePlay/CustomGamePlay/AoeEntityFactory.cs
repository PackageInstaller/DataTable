using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class AoeEntityFactory : EntityFactory
{
	public AoeEntityFactory()
	{
		SpawnParametersType = typeof(AoeSpawnParameter);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("Aoe");
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		base.OnInitComponent_Common(world, entity);
		InitCombatActorAoeComponent(world, entity);
		InitAoePositionLerpComponent(world, entity);
		InitGamePlayTagComponent(world, entity);
		entity.AddTag(1005);
	}

	protected override void OnInitComponent_OnlyServer(World world, Entity entity)
	{
		base.OnInitComponent_OnlyServer(world, entity);
		AoeSpawnParameter aoeSpawnParameter = (AoeSpawnParameter)m_SpawnParameter;
		AoeDataInfo oneObject = CommonObjectPool.Instance().GetOneObject<AoeDataInfo>();
		oneObject.CasterId = aoeSpawnParameter.CasterEntityId;
		oneObject.OwnerId = aoeSpawnParameter.OwnerEntityId;
		oneObject.ReferId = aoeSpawnParameter.ReferEntityId;
		oneObject.OwnerTeamId = (int)TeamUtils.GetGenericTeamId(world, aoeSpawnParameter.OwnerEntityId).TeamId;
		oneObject.TimePassed = 0f;
		oneObject.TickTimes = 0;
		oneObject.ForwardVector = aoeSpawnParameter.ForwardVector;
		oneObject.Position = aoeSpawnParameter.SpawnPosition;
		oneObject.Rotation = aoeSpawnParameter.SpawnRotation;
		oneObject.LastFramePosition = aoeSpawnParameter.SpawnPosition;
		oneObject.bIsNeedForceRemove = false;
		oneObject.EntityInRange = new List<uint>();
		oneObject.Duration = 0f;
		oneObject.bIsNewCreate = true;
		world.GetSingletonComponent<AllAoeDataComponent>().AddAoeDataInfoWithEntity(entity.ID, oneObject);
		AoeModel aoeModel = AoeUtils.GetAoeModel_Factory(world, aoeSpawnParameter.AoeId, entity, aoeSpawnParameter);
		if (aoeModel.AoeId != 0)
		{
			AddBDExtraProperty(world, aoeSpawnParameter, ref aoeModel);
			world.GetSingletonComponent<AllAoeDataComponent>().AddAoeModelInfoWithEntity(entity.ID, aoeModel);
			world.GetSingletonComponent<AllAoeDataComponent>().GetAoeDataInfoWithEntity(entity.ID).Duration = aoeModel.LifeTime;
		}
	}

	protected override void OnInitComponent_OnlyClient(World world, Entity entity)
	{
		base.OnInitComponent_OnlyClient(world, entity);
	}

	protected override void OnInitComponent_Authority(World world, Entity entity)
	{
		base.OnInitComponent_Authority(world, entity);
		InitAoeNetDataComponent(world, entity);
	}

	private void InitCombatActorAoeComponent(World world, Entity entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = entity.AddComponent<BaseCombatActorComponent>(1);
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new CombatActorAoe(world, entity);
		}
	}

	private void InitAoePositionLerpComponent(World world, Entity entity)
	{
		AoeSpawnParameter aoeSpawnParameter = (AoeSpawnParameter)m_SpawnParameter;
		AoeTransformLerpComponent aoeTransformLerpComponent = entity.AddComponent<AoeTransformLerpComponent, Game>(1);
		aoeTransformLerpComponent.CurrentLogicPosition = aoeSpawnParameter.SpawnPosition;
		aoeTransformLerpComponent.LastLogicPosition = aoeSpawnParameter.SpawnPosition;
		aoeTransformLerpComponent.ElapsedTime = 0f;
	}

	private void InitGamePlayTagComponent(World world, Entity entity)
	{
		AoeSpawnParameter aoeSpawnParameter = (AoeSpawnParameter)m_SpawnParameter;
		GamePlayTagComponent gamePlayTagComponent = entity.AddComponent<GamePlayTagComponent, Game>(1);
		if (world.IsRunningDedicatedServer())
		{
			Aoe aoe = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoe.DataMap[aoeSpawnParameter.AoeId];
			for (int i = 0; i < aoe.AoeTagList.Count; i++)
			{
				gamePlayTagComponent.m_GamePlayTagContainer.AddTag(world, aoe.AoeTagList[i]);
			}
		}
	}

	private void InitAoeNetDataComponent(World world, Entity entity)
	{
		AoeSpawnParameter aoeSpawnParameter = (AoeSpawnParameter)m_SpawnParameter;
		float radius = world.GetSingletonComponent<AllAoeDataComponent>().GetAoeModelInfoWithEntity(entity.ID).Radius;
		AoeNetDataComponent aoeNetDataComponent = entity.AddComponent<AoeNetDataComponent, Game>(1);
		aoeNetDataComponent.Position = aoeSpawnParameter.SpawnPosition;
		aoeNetDataComponent.Rotation = aoeSpawnParameter.SpawnRotation;
		aoeNetDataComponent.ForwardVector = aoeSpawnParameter.ForwardVector;
		aoeNetDataComponent.Radius = radius;
		aoeNetDataComponent.AoeId = aoeSpawnParameter.AoeId;
		aoeNetDataComponent.OwnerEntityId = aoeSpawnParameter.OwnerEntityId;
		aoeNetDataComponent.OwnerTeamId = (int)TeamUtils.GetGenericTeamId(world, aoeSpawnParameter.OwnerEntityId).TeamId;
		aoeNetDataComponent.BDSource = aoeSpawnParameter.BDSource;
	}

	private void AddBDExtraProperty(World world, AoeSpawnParameter aoeSpawnParameter, ref AoeModel aoeModel)
	{
		float num = 1f;
		float num2 = 1f;
		float num3 = 1f;
		float num4 = 1f;
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.AddTagListToContainer(world, aoeModel.AoeTags);
		num = 1f + GamePlayStaticUtils.GetFinalPropertyValue(world, aoeSpawnParameter.OwnerEntityId, EPropertyEnum.AoeExtraRadiusPercent, obj);
		num2 = 1f + GamePlayStaticUtils.GetFinalPropertyValue(world, aoeSpawnParameter.OwnerEntityId, EPropertyEnum.AoeExtraMoveSpeedPercent, obj);
		num3 = 1f + GamePlayStaticUtils.GetFinalPropertyValue(world, aoeSpawnParameter.OwnerEntityId, EPropertyEnum.AoeTickExtraPercent, obj);
		num4 = 1f + GamePlayStaticUtils.GetFinalPropertyValue(world, aoeSpawnParameter.OwnerEntityId, EPropertyEnum.AoeLifeTimeExtraPercent, obj);
		aoeModel.Radius *= num;
		aoeModel.MoveSpeed *= num2;
		aoeModel.TickTime *= num3;
		aoeModel.LifeTime *= num4;
		aoeModel.Radius = GamePlayStaticUtils.ApplyPropertyModifier(world, EPropertyEnum.AoeRadius, aoeModel.Radius, aoeSpawnParameter.OwnerEntityId, obj);
		CommonObjectPool.Instance().RecycleToPool(ref obj);
	}
}
