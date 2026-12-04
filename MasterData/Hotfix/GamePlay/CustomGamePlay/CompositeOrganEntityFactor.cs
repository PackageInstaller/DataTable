using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class CompositeOrganEntityFactor : EntityFactory
{
	public CompositeOrganEntityFactor()
	{
		SpawnParametersType = typeof(CompositeOrganSpawnParameters);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("CompositeOrgan");
	}

	protected override void OnInitComponent_Common(World _world, Entity _entity)
	{
		base.OnInitComponent_Common(_world, _entity);
		_entity.AddComponent<CompositeOrganNetDataComponent>(1);
		_entity.AddComponent<CompositeOrganModeDataComponent>(1);
		_entity.AddComponent<SceneChildManageComponent>(1);
		_entity.AddTag(1019);
		CreateCombatActor(_world, _entity);
	}

	private void CreateCombatActor(World _world, Entity _entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = _entity.GetComponent<BaseCombatActorComponent>() ?? _entity.AddComponent<BaseCombatActorComponent>(1);
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new CombatActorCompositeOrgan(_world, _entity);
		}
	}

	protected override void OnInitComponent_Authority(World _world, Entity _entity)
	{
		base.OnInitComponent_Authority(_world, _entity);
		(_entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor as CombatActorCompositeOrgan).InitAuthority(_world, _entity, in ((CompositeOrganSpawnParameters)m_SpawnParameter).SpawnInfo);
	}
}
