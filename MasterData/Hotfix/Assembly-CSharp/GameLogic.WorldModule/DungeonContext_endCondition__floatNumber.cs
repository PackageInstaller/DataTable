using Framework.Helper;
using Framework.Signal;

namespace GameLogic.WorldModule;

public class DungeonContext_endCondition__floatNumber : DungeonContext_endCondition
{
	private int _max;

	public DungeonContext_endCondition__floatNumber()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__hitWithFly>(callBack_Signal_BattleStatistic__hitWithFly);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__hitWithFly>(callBack_Signal_BattleStatistic__hitWithFly);
	}

	public override void Init(int in_paramY, string in_paramZ)
	{
		base.Init(in_paramY, in_paramZ);
		Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__createStatistic>()?.Invoke(EnumBattleStatisticListenerType.HitWithFly, -1);
	}

	public override bool IsTrue()
	{
		return _max >= getParamIntZ();
	}

	private void callBack_Signal_BattleStatistic__hitWithFly(int in_Max)
	{
		if (!IsTrue())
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
