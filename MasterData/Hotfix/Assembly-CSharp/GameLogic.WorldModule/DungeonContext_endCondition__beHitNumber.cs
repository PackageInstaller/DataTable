using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.WorldModule;

public class DungeonContext_endCondition__beHitNumber : DungeonContext_endCondition
{
	private int _counter;

	public DungeonContext_endCondition__beHitNumber()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__beHit>(callBack_Signal_BattleStatistic__beHit);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__beHit>(callBack_Signal_BattleStatistic__beHit);
	}

	public override void Init(int in_paramY, string in_paramZ)
	{
		base.Init(in_paramY, in_paramZ);
		Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__createStatistic>()?.Invoke(EnumBattleStatisticListenerType.BeHit, Singleton<PlayerManager>.Get().Master.UserID);
	}

	public override bool IsTrue()
	{
		return _counter >= getParamIntZ();
	}

	private void callBack_Signal_BattleStatistic__beHit(int in_userId, int in_totalValue)
	{
		if (in_userId == Singleton<PlayerManager>.Get().Master.UserID && !IsTrue())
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
