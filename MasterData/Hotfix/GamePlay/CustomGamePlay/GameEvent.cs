using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public abstract class GameEvent : IGameEventHandler, IResetable
{
	public GAME_EVENT_TYPE EventType { get; protected set; }

	public virtual void Initialize()
	{
		EventType = GAME_EVENT_TYPE.None;
	}

	public abstract void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp);

	public abstract void Reset();
}
