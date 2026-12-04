using Entitas;

namespace CustomGamePlay;

public abstract class LogicTimelineEventInitArgs : IResetable
{
	public abstract void OnReset();

	public void Reset()
	{
	}
}
