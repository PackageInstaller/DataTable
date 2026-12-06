using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.WorldModule;

public class DungeonContext_endCondition__comboNumber : DungeonContext_endCondition
{
	private int _max;

	public DungeonContext_endCondition__comboNumber()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__combo>(callBack_Signal_BattleStatistic__combo);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__combo>(callBack_Signal_BattleStatistic__combo);
	}

	public override void Init(int in_paramY, string in_paramZ)
	{
		base.Init(in_paramY, in_paramZ);
		Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__createStatistic>()?.Invoke(EnumBattleStatisticListenerType.Combo, Singleton<PlayerManager>.Get().Master.UserID);
	}

	public override bool IsTrue()
	{
		return _max >= getParamIntZ();
	}

	private void callBack_Signal_BattleStatistic__combo(int in_userId, int in_Max, int in_thisTime)
	{
		if (in_userId == Singleton<PlayerManager>.Get().Master.UserID && !IsTrue())
		{
			int max = _max;
			_max = in_Max;
			int max2 = _max;
			if (max < getParamIntZ() && max2 > max && IsTrue())
			{
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndConditionCheck>()?.Invoke();
			}
		}
	}
}
