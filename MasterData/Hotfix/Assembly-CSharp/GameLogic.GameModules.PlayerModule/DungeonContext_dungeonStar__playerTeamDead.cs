using Framework.Helper;
using Framework.Signal;
using GameLogic.WorldModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_dungeonStar__playerTeamDead : DungeonContext_dungeonStar
{
	private int _counter;

	public DungeonContext_dungeonStar__playerTeamDead()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__teamDead>(callBack_Signal_BattleStatistic__teamDead);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__teamDead>(callBack_Signal_BattleStatistic__teamDead);
	}

	public override int GetResult()
	{
		return _counter;
	}

	public override void Init(int in_id, int in_type, int in_param1, int in_param2)
	{
		base.Init(in_id, in_type, in_param1, in_param2);
		Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__createStatistic>()?.Invoke(EnumBattleStatisticListenerType.TeamDead, -1);
	}

	private void callBack_Signal_BattleStatistic__teamDead(int in_totalValue)
	{
		_counter = in_totalValue;
		int num = in_totalValue;
		if (in_totalValue < _param1 && num > in_totalValue)
		{
			string text = string.Format(Localization.Get("Code_LevelContext_battleInfoType__notify2"), num + "/" + _param1);
			if (num >= _param1)
			{
				text = Localization.Get("Code_LevelContext_battleInfoType__fail") + text;
			}
			addNotify(text, in_totalValue, num, num >= _param1);
		}
	}
}
