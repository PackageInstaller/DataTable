#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using cfg.common;

namespace GamePlay;

public class LaserEntityFactory : EntityFactory
{
	public LaserEntityFactory()
	{
		SpawnParametersType = typeof(LaserSpawnParameter);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("Laser");
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		base.OnInitComponent_Common(world, entity);
		InitNetRoleComponent(world, entity);
		InitCombatActorLaserComponent(world, entity);
		InitDataComponent(world, entity);
	}

	protected override void OnInitComponent_Authority(World world, Entity entity)
	{
		base.OnInitComponent_Authority(world, entity);
		LaserSpawnParameter laserSpawnParameter = (LaserSpawnParameter)m_SpawnParameter;
		int laserID = laserSpawnParameter.LaserID;
		LaserConfig laserConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLaserConfig.Get(laserID);
		entity.AddComponent<LaserNetDataComponent, Game>(0, (LaserNetDataComponent comp) =>
		{
			comp.LaserId = laserSpawnParameter.LaserID;
			comp.EndPosition = laserSpawnParameter.EndPosition;
			comp.StartPosition = laserSpawnParameter.StartPosition;
			comp.Width = new float3((float)laserConfig.Width[0] / 1000f, (float)laserConfig.Width[1] / 1000f, (float)laserConfig.Width[2] / 1000f);
		});
	}

	private void InitCombatActorLaserComponent(World world, Entity entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = entity.GetComponent<BaseCombatActorComponent>();
		if (baseCombatActorComponent == null)
		{
			baseCombatActorComponent = entity.AddComponent<BaseCombatActorComponent>(1);
		}
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new LaserCombatActor(world, entity);
		}
	}

	private void InitNetRoleComponent(World world, Entity entity)
	{
		EntityIdentity entityIdentity = entity.ID;
		if (entityIdentity.Usage == EEntityUsage.Replicated)
		{
			entity.AddComponent<LaserReplicatedMarkComponent, Game>(1);
		}
		else if (entityIdentity.Usage == EEntityUsage.ClientOnly)
		{
			entity.AddComponent<LaserClientOnlyMarkComponent, Game>(1);
		}
	}

	private void InitDataComponent(World world, Entity entity)
	{
		EntityIdentity entityIdentity = entity.ID;
		if ((entityIdentity.Usage != EEntityUsage.Replicated || !world.IsRunningDedicatedServer()) && (entityIdentity.Usage != EEntityUsage.ClientOnly || !world.IsRunningClient()))
		{
			return;
		}
		LaserSpawnParameter laserSpawnParameter = (LaserSpawnParameter)m_SpawnParameter;
		int laserId = laserSpawnParameter.LaserID;
		LaserConfig laserConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLaserConfig.Get(laserId);
		if (laserConfig == null)
		{
			Log.Error("LaserConfig表缺失ID：" + laserId + " 请检查");
			return;
		}
		entity.AddComponent<LaserDataComponent, Game>(0, (LaserDataComponent comp) =>
		{
			comp.LaserId = laserId;
			comp.StartPosition = laserSpawnParameter.StartPosition;
			comp.EndPosition = laserSpawnParameter.EndPosition;
			comp.LogicPosition = laserSpawnParameter.LogicPosition;
			comp.LogicRotation = quaternion.identity;
			comp.Width = new float3((float)laserConfig.Width[0] / 1000f, (float)laserConfig.Width[1] / 1000f, (float)laserConfig.Width[2] / 1000f);
			comp.CasterId = laserSpawnParameter.CasterID;
			comp.OwnerId = laserSpawnParameter.OwnerID;
			comp.TickTime = (float)laserConfig.TickTime / 1000f;
			comp.LifeTime = (float)laserConfig.LifeTime / 1000f;
			comp.LifeTimeType = laserConfig.LifeTimeType;
			comp.ExistTime = 0f;
			comp.bIsNeedRemove = false;
			comp.LaserCheckList = new List<LaserCheckBehaviorBase>();
			int checkBehavior = laserConfig.CheckBehavior;
			LaserCheckBehaviorBase laserCheckBehaviorBase = LaserBehaviorLibrary.AllocLaserBehavior<LaserCheckBehaviorBase>(ELaserBehaviorType.CheckBehavior, checkBehavior);
			if (laserCheckBehaviorBase != null)
			{
				laserCheckBehaviorBase.InitOwner(world, entity);
				laserCheckBehaviorBase.SetCheckParam(laserConfig.CheckParamA, laserConfig.CheckParamB, laserConfig.CheckParamC);
				comp.LaserCheckList.Add(laserCheckBehaviorBase);
			}
			comp.LaserTickList = new List<LaserTickBehaviorBase>();
			int tickBehavior = laserConfig.TickBehavior;
			LaserTickBehaviorBase laserTickBehaviorBase = LaserBehaviorLibrary.AllocLaserBehavior<LaserTickBehaviorBase>(ELaserBehaviorType.TickBehavior, tickBehavior);
			if (laserTickBehaviorBase != null)
			{
				laserTickBehaviorBase.InitOwner(world, entity);
				laserTickBehaviorBase.SetTickParam(laserConfig.TickBehaviorA, laserConfig.TickBehaviorB, laserConfig.TickBehaviorC);
				comp.LaserTickList.Add(laserTickBehaviorBase);
			}
		});
	}
}
