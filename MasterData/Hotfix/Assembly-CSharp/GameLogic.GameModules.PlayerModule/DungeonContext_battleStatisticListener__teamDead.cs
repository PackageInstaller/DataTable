using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__teamDead : DungeonContext_battleStatisticListener
{
	private int _counter;

	public DungeonContext_battleStatisticListener__teamDead()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterDying>(callBack_Signal_Combat__CombaterDying);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterDying>(callBack_Signal_Combat__CombaterDying);
	}

	public override int GetValue()
	{
		return _counter;
	}

	private void callBack_Signal_Combat__CombaterDying(DCombater in_combater, DCombater sourceCombater)
	{
		if (in_combater != null && in_combater.InManual)
		{
			_counter++;
			Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__teamDead>()?.Invoke(_counter);
		}
	}
}
