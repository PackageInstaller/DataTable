using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__parry : DungeonContext_battleStatisticListener
{
	private int _counter;

	public DungeonContext_battleStatisticListener__parry()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__Shield>(callBack_Signal_Combat__Shield);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__Shield>(callBack_Signal_Combat__Shield);
	}

	public override int GetValue()
	{
		return _counter;
	}

	private void callBack_Signal_Combat__Shield(DCombater in_combater)
	{
		_counter++;
		Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__parry>()?.Invoke(_counter);
	}
}
