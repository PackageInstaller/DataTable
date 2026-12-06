using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffShieldPointChange : DCombatBuff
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
		int x = _buffData.intParam[0] + (int)(_buffData.floatParam[0].ToFloat10000() * (float)_core.Self.MaxShieldPoint);
		x = x.Multi(GetCountBonus);
		_core.Self.EarnShieldPoint(x);
	}
}
