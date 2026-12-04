using CSnap.Core;

namespace CustomGamePlay;

public class GameTaskEvent : GameEvent
{
	public int count { get; set; }

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.TaskSuccess;
	}

	public override void Reset()
	{
		count = 0;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		gameStaticsDetailComp.TaskCount += count;
	}
}
