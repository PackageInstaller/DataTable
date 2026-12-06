namespace GameLogic.GameModules.CombatModule;

public class LevelClock : Clock
{
	private float accTime;

	public LevelClock(int in_id, float in_time, ClockType in_type)
	{
		id = in_id;
		type = in_type;
		accTime = 0f;
		curTime = 0f;
		tarTime = in_time;
	}

	public override bool Tick(float deltaTime)
	{
		curTime += deltaTime;
		accTime += deltaTime;
		if (accTime > 1f)
		{
			accTime--;
		}
		if (curTime >= tarTime)
		{
			return true;
		}
		return false;
	}
}
