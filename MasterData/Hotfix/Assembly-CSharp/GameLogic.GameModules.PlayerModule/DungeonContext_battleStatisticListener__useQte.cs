using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__useQte : DungeonContext_battleStatisticListener
{
	private int _counter;

	public DungeonContext_battleStatisticListener__useQte()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__UseQte>(callBack_Signal_Combat__UseQte);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__UseQte>(callBack_Signal_Combat__UseQte);
	}

	public override int GetValue()
	{
		return _counter;
	}

	private void callBack_Signal_Combat__UseQte(DCombater in_combater)
	{
		if (in_combater != null && in_combater.InManual)
		{
			_counter++;
			Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__useQte>()?.Invoke(_counter);
		}
	}
}
