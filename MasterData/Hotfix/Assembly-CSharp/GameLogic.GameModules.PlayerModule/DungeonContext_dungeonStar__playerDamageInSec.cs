using Framework.Helper;
using Framework.Signal;
using GameLogic.WorldModule;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_dungeonStar__playerDamageInSec : DungeonContext_dungeonStar
{
	private int _max;

	public DungeonContext_dungeonStar__playerDamageInSec()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__damageInSec>(callBack_Signal_BattleStatistic__damageInSec);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__damageInSec>(callBack_Signal_BattleStatistic__damageInSec);
	}

	public override int GetResult()
	{
		return _max;
	}

	public override void Init(int in_id, int in_type, int in_param1, int in_param2)
	{
		base.Init(in_id, in_type, in_param1, in_param2);
		Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__createStatistic>()?.Invoke(EnumBattleStatisticListenerType.DamageInSec, in_param2);
	}

	private void callBack_Signal_BattleStatistic__damageInSec(int in_Max)
	{
		int max = _max;
		_max = Mathf.Max(_max, in_Max);
		int max2 = _max;
		if (max < _param1 && max2 > max)
		{
			string text = string.Format(Localization.Get("Code_LevelContext_battleInfoType__notify7"), max2 + "/" + _param1, _param2);
			if (max2 >= _param1)
			{
				text = Localization.Get("Code_LevelContext_battleInfoType__complete") + text;
			}
			addNotify(text, max, max2, max2 >= _param1);
		}
	}
}
