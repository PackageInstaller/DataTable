using Framework.Helper;
using Framework.Signal;
using GameLogic.WorldModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_dungeonStar__playerUseOugiSkill : DungeonContext_dungeonStar
{
	private int _counter;

	public DungeonContext_dungeonStar__playerUseOugiSkill()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__useOugiSkill>(callBack_Signal_BattleStatistic__useOugiSkill);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__useOugiSkill>(callBack_Signal_BattleStatistic__useOugiSkill);
	}

	public override int GetResult()
	{
		return _counter;
	}

	public override void Init(int in_id, int in_type, int in_param1, int in_param2)
	{
		base.Init(in_id, in_type, in_param1, in_param2);
		Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__createStatistic>()?.Invoke(EnumBattleStatisticListenerType.UseOugiSkill, -1);
	}

	private void callBack_Signal_BattleStatistic__useOugiSkill(int in_totalValue)
	{
		int counter = _counter;
		_counter = in_totalValue;
		int counter2 = _counter;
		if (counter < _param1 && counter2 > counter)
		{
			string text = string.Format(Localization.Get("Code_LevelContext_battleInfoType__notify10"), counter2 + "/" + _param1);
			if (counter2 >= _param1)
			{
				text = Localization.Get("Code_LevelContext_battleInfoType__complete") + text;
			}
			addNotify(text, counter, counter2, counter2 >= _param1);
		}
	}
}
