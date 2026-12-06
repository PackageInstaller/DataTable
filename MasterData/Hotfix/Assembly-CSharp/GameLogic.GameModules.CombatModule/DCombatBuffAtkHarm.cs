using Framework.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffAtkHarm : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		int harm = new DCombatCalculator(_core.Self.SnapshotCombatContext(), _instigator).CalcHarm(0, 0, 1f, 0, 0f, -1, 1f).Harm;
		Misc.Clamp(_core.Hp - harm, 0L, _core.Self.MaxHp);
		_core.Self.ConfirmSpecialHarm(harm, this, fromBuff: true, Cycle > 0f);
	}
}
