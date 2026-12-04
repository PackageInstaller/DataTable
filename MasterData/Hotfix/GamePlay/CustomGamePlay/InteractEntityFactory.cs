#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class InteractEntityFactory : EntityFactory
{
	private InteractSpawnParameters m_SpawnInfo;

	private uint currentMapId;

	private uint commandFrame;

	protected virtual InteractSpawnParameters RealSpawnInfo => m_SpawnInfo;

	public InteractEntityFactory()
	{
		SpawnParametersType = typeof(InteractSpawnParameters);
	}

	protected override void OnPreInitializeEntity(World world, Entity entity)
	{
		m_SpawnInfo = m_SpawnParameter as InteractSpawnParameters;
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("Interact");
	}

	protected override void OnInitComponent_Common(World _world, Entity _entity)
	{
		base.OnInitComponent_Common(_world, _entity);
		_entity.AddComponent<RepPropertyComponent>(1);
		_entity.AddComponent<InteractNetDataComponent>(1);
		_entity.AddComponent<InteractModelDataComponent>(1);
		_entity.AddComponent<InteractHandleStateComponent>(1);
		_entity.AddComponent<BoundaryListenerComponent>(1);
		_entity.AddTag(1009);
		CreateCombatActor(_world, _entity);
	}

	protected override void OnInitComponent_OnlyServer(World world, Entity entity)
	{
		base.OnInitComponent_OnlyServer(world, entity);
		entity.AddComponent<PropertyComponent, Game>(0, (PropertyComponent comp) =>
		{
			comp.OwnerId = entity.ID;
		}).Initialize(world);
	}

	private void CreateCombatActor(World _world, Entity _entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = _entity.GetComponent<BaseCombatActorComponent>() ?? _entity.AddComponent<BaseCombatActorComponent>(1);
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new CombatActorInteract(_world, _entity);
		}
	}

	protected override void OnInitComponent_OnlyClient(World _world, Entity _entity)
	{
		base.OnInitComponent_OnlyClient(_world, _entity);
		_entity.AddComponent<Interact3DUIDataComponent>(1);
		_entity.AddComponent<RenderSettingComponent, Game>(1);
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
		(_entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor as CombatActorInteract).InitAuthority(_world, _entity, in RealSpawnInfo.SpawnInfo);
	}

	protected override void OnPostInitializeEntity(World _world, Entity _entity)
	{
		base.OnPostInitializeEntity(_world, _entity);
		if (!_world.IsRunningClient() || _world.IsStandalone)
		{
			LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Interact>(_world, EModuleCfgType.Interact).RegisterEntity(_entity);
		}
	}
}
