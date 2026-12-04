using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class InteractStandaloneEntityFactory : InteractEntityFactory
{
	private InteractStandaloneSpawnParameters m_StandaloneSpawnInfo;

	protected override InteractSpawnParameters RealSpawnInfo => m_StandaloneSpawnInfo;

	public InteractStandaloneEntityFactory()
	{
		SpawnParametersType = typeof(InteractStandaloneSpawnParameters);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("InteractStandalone");
	}

	protected override void OnPreInitializeEntity(World world, Entity entity)
	{
		m_StandaloneSpawnInfo = m_SpawnParameter as InteractStandaloneSpawnParameters;
	}

	protected override void OnInitComponent_OnlyClient(World _world, Entity _entity)
	{
		base.OnInitComponent_OnlyClient(_world, _entity);
		(_entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor as CombatActorInteract).InitStandalone(_world, _entity, in RealSpawnInfo.SpawnInfo);
	}
}
