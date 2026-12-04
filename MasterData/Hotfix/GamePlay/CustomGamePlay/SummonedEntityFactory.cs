#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

public class SummonedEntityFactory : EntityFactory
{
	private SummonedSpawnParameters mSpawnParameters;

	private List<SummonedBaseComponent> mShouldInitComponents;

	public SummonedEntityFactory()
	{
		SpawnParametersType = typeof(SummonedSpawnParameters);
		mShouldInitComponents = new List<SummonedBaseComponent>();
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("Summoned");
	}

	protected override void OnPreInitializeEntity(World _world, Entity _entity)
	{
		mSpawnParameters = m_SpawnParameter as SummonedSpawnParameters;
		mShouldInitComponents.Clear();
	}

	protected override void OnInitComponent_Common(World _world, Entity _entity)
	{
		base.OnInitComponent_Common(_world, _entity);
		_entity.AddComponent<SubordinationComponent>(1);
		_entity.AddComponent<RepPropertyComponent>(1);
		_entity.AddComponent<HandlingInteractComponent>(1);
		MoveUtil.InitMovementFSMComponent(_world, _entity);
		_entity.AddTag(1004);
		_entity.AddTag(36);
		CreateCombatActor(_world, _entity);
	}

	private void CreateCombatActor(World _world, Entity _entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = _entity.GetComponent<BaseCombatActorComponent>() ?? _entity.AddComponent<BaseCombatActorComponent>(1);
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new CombatActorSummoned(_world, _entity);
		}
	}

	protected override void OnInitComponent_OnlyServer(World _world, Entity _entity)
	{
		base.OnInitComponent_OnlyServer(_world, _entity);
		InitTableInfo_Server(_world, _entity);
		_entity.AddComponent<PropertyComponent, Game>(0, (PropertyComponent comp) =>
		{
			comp.OwnerId = _entity.ID;
		}).Initialize(_world);
	}

	protected override void OnInitComponent_OnlyClient(World _world, Entity _entity)
	{
		base.OnInitComponent_OnlyClient(_world, _entity);
		InitTableInfo_Client(_world, _entity);
		PropertyComponent component = _entity.GetComponent<PropertyComponent>();
		if (component != null)
		{
			component.Initialize(_world);
		}
		else
		{
			Log.Error($"Entity {_entity.ID} not have PropertyComponent");
		}
	}

	protected override void OnInitComponent_Authority(World _world, Entity _entity)
	{
		base.OnInitComponent_Authority(_world, _entity);
		SummonedInstanceIdComponent summonedInstanceIdComponent = _entity.AddComponent<SummonedInstanceIdComponent>(1);
		summonedInstanceIdComponent.InstanceId = mSpawnParameters.SpawnInfo.SummonedInstanceId;
		summonedInstanceIdComponent.SummonerEntityId = mSpawnParameters.SpawnInfo.SummonerEntityId;
		if (mSpawnParameters.SpawnInfo.BindBullet)
		{
			summonedInstanceIdComponent.MoveBindOther = true;
			summonedInstanceIdComponent.MoveBindOtherId = mSpawnParameters.SpawnInfo.CasterEntityId;
			_entity.AddTag(19);
		}
		_entity.AddComponent<TransformPositionComponent, Game>(0, (TransformPositionComponent comp) =>
		{
			comp.LogicPosition = ((mSpawnParameters != null) ? mSpawnParameters.SpawnInfo.SpawnPos : float3.zero);
			comp.EnableInterpolate = true;
		});
		_entity.AddComponent<TransformRotationComponent, Game>(0, (TransformRotationComponent comp) =>
		{
			comp.LogicRotation = ((mSpawnParameters != null) ? mSpawnParameters.SpawnInfo.SpawnEuler : float3.zero);
			comp.EnableInterpolate = true;
		});
		mShouldInitComponents.Add(_entity.AddComponent<SummonedRotationDataComponent>(1));
		mShouldInitComponents.Add(_entity.AddComponent<SummonedMovementDataComponent>(1));
		_entity.AddComponent<VelocityComponent, Game>(1);
		_entity.AddComponent<AccelerationComponent, Game>(1);
		_entity.AddComponent<ActorEventComponent>(1);
		SummonedInfoComponent component = _entity.GetComponent<SummonedInfoComponent>();
		if (!component.SpawnInfo.BindBullet && component.InstanceInfo.SurviveTime > 0)
		{
			LifeTimingComponent lifeTimingComponent = _entity.AddComponent<LifeTimingComponent>(1);
			lifeTimingComponent.CreateTime = _world.ConstantCommandFrameInterval * (float)_world.CommandFrame;
			lifeTimingComponent.LifeTime = (float)component.InstanceInfo.SurviveTime * 0.001f;
			_entity.AddTag(14);
		}
	}

	protected override void OnPostInitializeEntity(World _world, Entity _entity)
	{
		if (_world.IsRunningDedicatedServer())
		{
			SummonedInfoComponent component = _entity.GetComponent<SummonedInfoComponent>();
			if (component.HasInitialized)
			{
				foreach (SummonedBaseComponent mShouldInitComponent in mShouldInitComponents)
				{
					mShouldInitComponent?.Init(component);
				}
			}
		}
		InitSubordination(_world, _entity);
		base.OnPostInitializeEntity(_world, _entity);
	}

	protected virtual void InitTableInfo_Server(World _world, Entity _entity)
	{
		int summonedInstanceId = mSpawnParameters.SpawnInfo.SummonedInstanceId;
		InitTableInfo_Internal(_world, _entity, summonedInstanceId);
	}

	protected virtual void InitTableInfo_Client(World _world, Entity _entity)
	{
		int instanceId = _entity.GetComponent<SummonedInstanceIdComponent>().InstanceId;
		InitTableInfo_Internal(_world, _entity, instanceId);
	}

	private void InitTableInfo_Internal(World _world, Entity _entity, int _instanceId)
	{
		SummonedInfoComponent summonedInfoComponent = _entity.AddComponent<SummonedInfoComponent>(1);
		Tables tables = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		SummonedInstance summonedInstance = tables.TbSummonedInstance.Get(_instanceId);
		if (summonedInstance == null)
		{
			Log.Error($"[Summoned]召唤物实例Id错误,无法根据{_instanceId}找到实例配置");
			return;
		}
		_ = summonedInstance.BasePropInitType;
		MonsterProperty monsterProperty = tables.TbMonsterProperty.Get(summonedInstance.BasePropParam);
		if (monsterProperty == null)
		{
			Log.Error($"[Summoned]召唤物属性Id错误,无法根据{summonedInstance.BasePropParam}找到属性配置，实例Id{_instanceId}");
			return;
		}
		MonsterType byId = tables.TbMonsterType.GetById(summonedInstance.MonsterTypeId);
		if (byId == null)
		{
			Log.Error($"[Summoned]召唤物类型Id错误,无法根据{summonedInstance.MonsterTypeId}找到类型配置，实例Id{_instanceId}");
			return;
		}
		summonedInfoComponent.TypeInfo = byId;
		summonedInfoComponent.BaseProperty = monsterProperty;
		summonedInfoComponent.InstanceInfo = summonedInstance;
		BodyPartConfig bodyPartConfig = tables.TbBodyPartConfig.Get(byId.BodyPartConfigIndex);
		if (bodyPartConfig == null)
		{
			Log.Error($"[Summoned]无法根据召唤物部位配置索引:{byId.BodyPartConfigIndex} 找到对应部位配置，实例Id{_instanceId}");
			return;
		}
		summonedInfoComponent.BodyPartConfig = bodyPartConfig;
		if (_world.IsRunningClient())
		{
			HitEffectConfig hitEffectConfig = tables.TbHitEffectConfig.Get(bodyPartConfig.HitEffectConfigIndex);
			if (hitEffectConfig == null)
			{
				Log.Error($"[Summoned]召唤物受击配置Id错误,无法根据{bodyPartConfig.HitEffectConfigIndex}找到受击配置，实例Id{_instanceId}");
				return;
			}
			summonedInfoComponent.HitConfig = hitEffectConfig;
		}
		else if (_world.IsRunningDedicatedServer())
		{
			summonedInfoComponent.SpawnInfo = mSpawnParameters.SpawnInfo;
		}
		summonedInfoComponent.HasInitialized = true;
	}

	private void InitSummonedFSMComponent(World _world, Entity _entity)
	{
	}

	private void InitMovementFSMComponent(World _world, Entity _entity)
	{
		if (_entity.GetComponent<MovementFSMComponent>() == null)
		{
			_entity.AddComponent<MovementFSMComponent>(1);
		}
	}

	private void InitBuffAndSkill(World _world, Entity _entity)
	{
	}

	private void InitSubordination(World _world, Entity _entity)
	{
		SummonedInstanceIdComponent component = _entity.GetComponent<SummonedInstanceIdComponent>();
		Entity entity = _world.GetEntity(component.SummonerEntityId);
		SubordinationUtil.AddEntityToSubordination(_entity, entity);
	}
}
