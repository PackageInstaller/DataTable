namespace GameLogic.GameModules.CombatModule;

public abstract class Clock
{
	public enum ClockType
	{
		Null,
		Level,
		Death
	}

	public int id;

	public ClockType type;

	public float tarTime;

	public float curTime;

	public abstract bool Tick(float deltaTime);
}
