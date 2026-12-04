using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class DriftPlatformEntityFactory : EntityFactory
{
	public DriftPlatformEntityFactory()
	{
		SpawnParametersType = typeof(DriftPlatformSpawnParameters);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("DriftPlatform");
	}

	protected override void OnInitComponent_Common(World _world, Entity _entity)
	{
		base.OnInitComponent_Common(_world, _entity);
		_entity.AddComponent<DriftPlatformNetDataComponent>(1);
		_entity.AddComponent<TransformPositionComponent>(1);
		_entity.AddComponent<TransformRotationComponent>(1);
		_entity.AddComponent<DriftPlatformModeDataComponent>(1);
		_entity.AddComponent<BoundaryListenerComponent>(1);
		_entity.AddComponent<MoveRoadTargetComponent>(1);
		_entity.AddComponent<DriftCarrierComponent>(1);
		_entity.AddComponent<HandlingInteractComponent>(1);
		_entity.AddComponent<SceneChildManageComponent>(1);
		_entity.AddTag(1013);
		_entity.AddTag(20);
		_entity.AddTag(41);
		CreateCombatActor(_world, _entity);
	}

	private void CreateCombatActor(World _world, Entity _entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = _entity.GetComponent<BaseCombatActorComponent>() ?? _entity.AddComponent<BaseCombatActorComponent>(1);
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new CombatActorDriftPlatform(_world, _entity);
		}
	}

	protected override void OnInitComponent_Authority(World _world, Entity _entity)
	{
		base.OnInitComponent_Authority(_world, _entity);
		(_entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor as CombatActorDriftPlatform).InitAuthority(_world, _entity, in ((DriftPlatformSpawnParameters)m_SpawnParameter).SpawnInfo);
	}

	protected override void OnPostInitializeEntity(World _world, Entity _entity)
	{
		base.OnPostInitializeEntity(_world, _entity);
		if (!_world.IsRunningClient() || _world.IsStandalone)
		{
			LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_DriftPlatform>(_world, EModuleCfgType.DriftPlatform).RegisterEntity(_entity);
		}
	}
}
