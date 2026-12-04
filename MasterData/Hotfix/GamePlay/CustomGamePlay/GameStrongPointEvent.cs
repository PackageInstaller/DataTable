using CSnap.Core;

namespace CustomGamePlay;

public class GameStrongPointEvent : GameEvent
{
	public int count { get; set; }

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.StrongPoint;
	}

	public override void Reset()
	{
		count = 0;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		gameStaticsDetailComp.StrongPointCount += count;
	}
}
