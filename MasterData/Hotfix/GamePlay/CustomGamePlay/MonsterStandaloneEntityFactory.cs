using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class MonsterStandaloneEntityFactory : MonsterEntityFactory
{
	private MonsterStandaloneSpawnParameters m_StandaloneSpawnInfo;

	protected override MonsterSpawnParameters RealSpawnInfo => m_StandaloneSpawnInfo;

	public MonsterStandaloneEntityFactory()
	{
		SpawnParametersType = typeof(MonsterStandaloneSpawnParameters);
		m_ShouldInitComponents = new List<MonsterBaseComponent>();
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("MonsterStandalone");
	}

	protected override void OnPreInitializeEntity(World world, Entity entity)
	{
		base.OnPreInitializeEntity(world, entity);
		m_StandaloneSpawnInfo = m_SpawnParameter as MonsterStandaloneSpawnParameters;
		m_ShouldInitComponents.Clear();
	}

	protected override void OnInitComponent_OnlyClient(World world, Entity entity)
	{
		base.OnInitComponent_OnlyClient(world, entity);
		entity.AddTag(49);
	}
}
