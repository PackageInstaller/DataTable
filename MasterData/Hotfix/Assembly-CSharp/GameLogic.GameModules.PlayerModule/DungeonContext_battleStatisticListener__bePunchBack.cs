using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__bePunchBack : DungeonContext_battleStatisticListener
{
	private int _counter;

	public DungeonContext_battleStatisticListener__bePunchBack()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HitByLaunch>(callBack_Signal_Combat__HitByLaunch);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HitByLaunch>(callBack_Signal_Combat__HitByLaunch);
	}

	public override int GetValue()
	{
		return _counter;
	}

	private void callBack_Signal_Combat__HitByLaunch(DCombater in_foot, DCombater in_ass)
	{
		if (in_ass != null && in_ass.InManual)
		{
			_counter++;
			Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__bePunchBack>()?.Invoke(_counter);
		}
	}
}
