using Framework.Helper;
using Framework.Signal;
using GameLogic.WorldModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_dungeonStar__playerBeHit : DungeonContext_dungeonStar
{
	private int _counter;

	public DungeonContext_dungeonStar__playerBeHit()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__beHit>(callBack_Signal_BattleStatistic__beHit);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__beHit>(callBack_Signal_BattleStatistic__beHit);
	}

	public override int GetResult()
	{
		return _counter;
	}

	public override void Init(int in_id, int in_type, int in_param1, int in_param2)
	{
		base.Init(in_id, in_type, in_param1, in_param2);
		Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__createStatistic>()?.Invoke(EnumBattleStatisticListenerType.BeHit, Singleton<PlayerManager>.Get().Master.UserID);
	}

	private void callBack_Signal_BattleStatistic__beHit(int in_userId, int in_totalValue)
	{
		if (in_userId != Singleton<PlayerManager>.Get().Master.UserID)
		{
			return;
		}
		int counter = _counter;
		_counter = in_totalValue;
		int counter2 = _counter;
		if (counter <= _param1 && counter2 > counter)
		{
			string text = string.Format(Localization.Get("Code_LevelContext_battleInfoType__notify3"), counter2 + "/" + _param1);
			if (counter2 > _param1)
			{
				text = Localization.Get("Code_LevelContext_battleInfoType__fail") + text;
			}
			addNotify(text, counter, counter2, counter2 > _param1);
		}
	}
}
