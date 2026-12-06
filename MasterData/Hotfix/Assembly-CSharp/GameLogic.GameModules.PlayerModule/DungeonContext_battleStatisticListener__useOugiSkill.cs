using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__useOugiSkill : DungeonContext_battleStatisticListener
{
	private int _counter;

	public DungeonContext_battleStatisticListener__useOugiSkill()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__UseOugi>(callBack_Signal_Combat__UseOugi);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__UseOugi>(callBack_Signal_Combat__UseOugi);
	}

	public override int GetValue()
	{
		return _counter;
	}

	private void callBack_Signal_Combat__UseOugi(DCombater in_combater)
	{
		_counter++;
		Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__useOugiSkill>()?.Invoke(_counter);
	}
}
