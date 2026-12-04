using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

internal class AOI_GatherRelevantEntitiesSystem : SystemBase, IInitializeSystem, ISystem, IPostExecuteSystem
{
	private World _world;

	private IMatcher _connectedMatcher;

	private Context _context;

	private AOI_ReplicationGraph _replicationGraph;

	public void Initialize()
	{
		_world = GetWorld();
		_connectedMatcher = Matcher<Meta>.AllOf<ReplicatedSessionComponent>();
		_context = _world.GetContexts().GetContext<Meta>();
		_replicationGraph = _world.ReplicationGraph as AOI_ReplicationGraph;
		_replicationGraph.AddReplicationEntity(_world, _world.GetSingletonEntity());
	}

	public void PostExecute()
	{
		Entity[] entities = _context.GetEntities(_connectedMatcher);
		foreach (Entity sessionEntity in entities)
		{
			_replicationGraph.GatherRelevantEntities(_world, sessionEntity);
		}
	}
}
