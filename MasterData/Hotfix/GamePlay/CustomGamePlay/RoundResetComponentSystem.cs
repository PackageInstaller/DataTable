#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class RoundResetComponentSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, ILeaveStateSystem
{
	private bool mWaitOneFrame;

	private bool isExecuted;

	public void EnterState()
	{
		mWaitOneFrame = false;
		isExecuted = false;
		IAllOfMatcher matcher = Matcher<Game>.AllOf<BotPerceptionComponent>();
		Entity[] entities = _context.GetGroup(matcher).GetEntities();
		foreach (Entity entity in entities)
		{
			if (entity.HasTag(46))
			{
				(entity.GetEntityActor<IEntityActor>() as IBrain)?.Stop();
			}
		}
	}

	public void LeaveState()
	{
		if (GetWorld().IsRunningDedicatedServer() || GetWorld().IsStandalone)
		{
			Log.Publish("[RoundResetComponentSystem] Reset All SingleComponent");
			GameModeUtils.ResetSingletonRoundEntity(GetWorld());
			GetWorld().IsKeyFrame = true;
		}
	}
}
