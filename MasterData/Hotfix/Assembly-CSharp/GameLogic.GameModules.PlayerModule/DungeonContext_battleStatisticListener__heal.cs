using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__heal : DungeonContext_battleStatisticListener
{
	private long _healValue;

	public DungeonContext_battleStatisticListener__heal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HpChange>(sig_Combat__HpChange);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HpChange>(sig_Combat__HpChange);
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
	}

	public override int GetValue()
	{
		return (int)_healValue;
	}

	private void sig_Combat__HpChange(DCombater in_combater, long in_oldHp, long in_newHp, int damageType)
	{
		if (in_newHp > in_oldHp && in_oldHp > 0 && in_combater != null && in_combater.IsPlayer)
		{
			_healValue += in_newHp - in_oldHp;
		}
	}
}
