using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

internal class AOI_EntityReplicationDataChangeDetectSystem : ReactiveSystemBase<Game>, IInitializeSystem, ISystem
{
	private World _world;

	public void Initialize()
	{
		_world = GetWorld();
	}

	protected override void OnCreate()
	{
		monitors += GetContext<Game>().GetGroup(Matcher.AllOf(ComponentIndex<Game, EntityReplicationDataComponent>.value)).OnModified(OnReplicationDataModified);
		monitors += GetContext<Meta>().GetGroup(Matcher.AllOf(ComponentIndex<Meta, EntityReplicationDataComponent>.value)).OnModified(OnReplicationDataModified);
	}

	protected void OnReplicationDataModified(List<Entity> entities)
	{
		foreach (Entity entity in entities)
		{
			if (entity.GetComponent<EntityReplicationDataComponent>() != null)
			{
				_world.ReplicationGraph.CheckDependentEntityOwner(_world, entity);
			}
		}
	}
}
