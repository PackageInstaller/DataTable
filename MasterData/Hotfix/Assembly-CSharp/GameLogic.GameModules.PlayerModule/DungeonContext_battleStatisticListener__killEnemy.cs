using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__killEnemy : DungeonContext_battleStatisticListener
{
	private int _killNum;

	public DungeonContext_battleStatisticListener__killEnemy()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterDying>(callBack_Signal_Combat__CombaterDying);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterDying>(callBack_Signal_Combat__CombaterDying);
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
		_killNum = 0;
	}

	public override int GetValue()
	{
		return _killNum;
	}

	private void callBack_Signal_Combat__CombaterDying(DCombater in_combater, DCombater sourceCombater)
	{
		if (in_combater != null && !in_combater.InManual && in_combater.BindChar != null && in_combater.BindChar.Trait != null && in_combater.BindChar.Data != null && !in_combater.BindChar.Data.alias.LineSpliteContain_and("NotAddCount") && !in_combater.BindChar.Trait.Check(TagEnum.Object))
		{
			_killNum++;
			if (in_combater.Camp == Camp.Blue)
			{
				Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__killEnemy>()?.Invoke(_killNum);
			}
		}
	}
}
