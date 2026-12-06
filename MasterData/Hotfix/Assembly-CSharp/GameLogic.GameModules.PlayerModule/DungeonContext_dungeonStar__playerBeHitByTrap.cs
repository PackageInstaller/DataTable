using Framework.Helper;
using Framework.Signal;
using GameLogic.WorldModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_dungeonStar__playerBeHitByTrap : DungeonContext_dungeonStar
{
	private int _counter;

	public DungeonContext_dungeonStar__playerBeHitByTrap()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__beHitByTrap>(callBack_Signal_BattleStatistic__beHitByTrap);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__beHitByTrap>(callBack_Signal_BattleStatistic__beHitByTrap);
	}

	public override int GetResult()
	{
		return _counter;
	}

	public override void Init(int in_id, int in_type, int in_param1, int in_param2)
	{
		base.Init(in_id, in_type, in_param1, in_param2);
		Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__createStatistic>()?.Invoke(EnumBattleStatisticListenerType.BeHitByTrap, -1);
	}

	private void callBack_Signal_BattleStatistic__beHitByTrap(int in_totalValue)
	{
		int counter = _counter;
		_counter = in_totalValue;
		int counter2 = _counter;
		if (counter < _param1 && counter2 > counter)
		{
			string text = string.Format(Localization.Get("Code_LevelContext_battleInfoType__notify12"), counter2 + "/" + _param1);
			if (counter2 >= _param1)
			{
				text = Localization.Get("Code_LevelContext_battleInfoType__fail") + text;
			}
			addNotify(text, counter, counter2, counter2 >= _param1);
		}
	}
}
