using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__hitWithFly : DungeonContext_battleStatisticListener
{
	private int _thisTime;

	private int _max;

	private int _floatEnemyCounter;

	public DungeonContext_battleStatisticListener__hitWithFly()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HitByFloat>(callBack_Signal_Combat__HitByFloat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FloatBuffStart>(callback_FloatBuffStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FloatBuffFinish>(callback_FloatBuffFinish);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HitByFloat>(callBack_Signal_Combat__HitByFloat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FloatBuffStart>(callback_FloatBuffStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FloatBuffFinish>(callback_FloatBuffFinish);
	}

	public override int GetValue()
	{
		return _max;
	}

	private void callBack_Signal_Combat__HitByFloat(DCombater in_foot, DCombater in_ass)
	{
		if (in_foot != null && in_foot.InManual && in_ass.Valid && in_ass.Alive)
		{
			_thisTime++;
			if (_thisTime > _max)
			{
				_max = _thisTime;
				Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__hitWithFly>()?.Invoke(_max);
			}
		}
	}

	private void callback_FloatBuffStart(DCombater in_combater)
	{
		if (in_combater != null && !in_combater.InManual)
		{
			_floatEnemyCounter++;
		}
	}

	private void callback_FloatBuffFinish(DCombater in_combater)
	{
		if (in_combater != null && !in_combater.InManual)
		{
			_floatEnemyCounter--;
			if (_floatEnemyCounter <= 0)
			{
				_floatEnemyCounter = 0;
				_thisTime = 0;
			}
		}
	}
}
