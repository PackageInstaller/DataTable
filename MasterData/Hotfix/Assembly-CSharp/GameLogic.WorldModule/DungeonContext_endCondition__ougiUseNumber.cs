using Framework.Helper;
using Framework.Signal;

namespace GameLogic.WorldModule;

public class DungeonContext_endCondition__ougiUseNumber : DungeonContext_endCondition
{
	private int _counter;

	public DungeonContext_endCondition__ougiUseNumber()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__useOugiSkill>(callBack_Signal_BattleStatistic__useOugiSkill);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__useOugiSkill>(callBack_Signal_BattleStatistic__useOugiSkill);
	}

	public override void Init(int in_paramY, string in_paramZ)
	{
		base.Init(in_paramY, in_paramZ);
		Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__createStatistic>()?.Invoke(EnumBattleStatisticListenerType.UseOugiSkill, -1);
	}

	public override bool IsTrue()
	{
		return _counter >= getParamIntZ();
	}

	private void callBack_Signal_BattleStatistic__useOugiSkill(int in_totalValue)
	{
		if (!IsTrue())
		{
			int counter = _counter;
			_counter = in_totalValue;
			int counter2 = _counter;
			if (counter < getParamIntZ() && counter2 > counter && IsTrue())
			{
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndConditionCheck>()?.Invoke();
			}
		}
	}
}
