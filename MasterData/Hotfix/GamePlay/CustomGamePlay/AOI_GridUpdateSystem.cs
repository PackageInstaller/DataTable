using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

internal class AOI_GridUpdateSystem : ReactiveSystemBase<Game>, IInitializeSystem, ISystem
{
	private World _world;

	private Context _context;

	private AOI_ReplicationGraph _replicationGraph;

	protected IMatcher _posMatcher;

	public void Initialize()
	{
		_world = GetWorld();
		_context = _world.GetContexts().GetContext<Game>();
		_replicationGraph = _world.ReplicationGraph as AOI_ReplicationGraph;
		_posMatcher = Matcher.AllOf(ComponentIndex<Game, TransformPositionComponent>.value);
	}

	protected override void OnCreate()
	{
		monitors += GetContext<Game>().GetGroup(Matcher.AllOf(ComponentIndex<Game, TransformPositionComponent>.value)).OnModified(ProcessPositionChange);
	}

	private void ProcessPositionChange(List<Entity> entities)
	{
		foreach (Entity entity in entities)
		{
			TransformPositionComponent component = entity.GetComponent<TransformPositionComponent, Game>();
			if (component != null)
			{
				EntityReplicationDataComponent component2 = entity.GetComponent<EntityReplicationDataComponent, Game>();
				if (component2 != null && (component2.ReplicationTypeMask & 8) != 0)
				{
					_replicationGraph.GetGridManager().MoveEntity(entity.ID, component.LogicPosition, component2.GridLevel);
				}
			}
		}
	}
}
