using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__beHarm : DungeonContext_battleStatisticListener
{
	private long _beHarmValue;

	public DungeonContext_battleStatisticListener__beHarm()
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
		return (int)_beHarmValue;
	}

	private void sig_Combat__HpChange(DCombater in_combater, long in_oldHp, long in_newHp, int damageType)
	{
		if (in_newHp < in_oldHp && in_combater != null && in_combater.IsPlayer)
		{
			_beHarmValue += in_oldHp - in_newHp;
		}
	}
}
