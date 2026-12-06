using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__breakArmor : DungeonContext_battleStatisticListener
{
	private int _counter;

	public DungeonContext_battleStatisticListener__breakArmor()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__BreakArmor>(callBack_Signal_Combat__BreakArmor);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__BreakArmor>(callBack_Signal_Combat__BreakArmor);
	}

	public override int GetValue()
	{
		return _counter;
	}

	private void callBack_Signal_Combat__BreakArmor(DCombater in_foot, DCombater in_ass)
	{
		if (in_foot != null && in_foot.InManual)
		{
			_counter++;
			Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__breakArmor>()?.Invoke(_counter);
		}
	}
}
