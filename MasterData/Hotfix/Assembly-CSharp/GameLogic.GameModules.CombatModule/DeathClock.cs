using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.CombatModule;

public class DeathClock : Clock
{
	private int lastTime;

	private int targetTime;

	public DeathClock(int in_id, float in_time, ClockType in_type)
	{
		id = in_id;
		type = in_type;
		curTime = 0f;
		lastTime = 0;
		tarTime = in_time;
		targetTime = (int)tarTime;
	}

	public override bool Tick(float deltaTime)
	{
		curTime += deltaTime;
		if ((int)curTime > lastTime)
		{
			lastTime = (int)curTime;
			Singleton<SignalManager>.Get().Find<Signal_Play__RespawnTimer>()?.Invoke(id, curTime);
		}
		if (curTime >= tarTime)
		{
			return true;
		}
		return false;
	}
}
