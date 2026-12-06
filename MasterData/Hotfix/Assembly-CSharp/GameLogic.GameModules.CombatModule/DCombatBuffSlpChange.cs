using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffSlpChange : DCombatBuff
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
		int maxSlp = _core.Self.MaxSlp;
		int x = _buffData.intParam[0] + (int)((float)maxSlp * _buffData.floatParam[0].ToFloat10000());
		x = x.Multi(GetCountBonus);
		_core.Self.EarnSlp(x);
	}
}
