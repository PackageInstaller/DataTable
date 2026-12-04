using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public abstract class AntiCheatEvent : IGameAntiCheatEventHandler, IResetable
{
	public ANTICHEAT_EVENT_TYPE EventType { get; protected set; }

	public virtual void Initialize()
	{
		EventType = ANTICHEAT_EVENT_TYPE.None;
	}

	public abstract void ProcessAntiEvent(World world, GameAntiCheatDetailComponent comp);

	public abstract void Reset();
}
