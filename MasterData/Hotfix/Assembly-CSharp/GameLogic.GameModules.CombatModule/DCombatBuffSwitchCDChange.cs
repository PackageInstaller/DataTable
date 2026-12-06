using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffSwitchCDChange : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		bool flag = _buffData.intParam[1] > 0;
		float num = _buffData.intParam[0].ToFloat10000();
		num += _core.Self.MaxSwitchCD * _buffData.floatParam[0].ToFloat10000();
		if (flag)
		{
			_core.Self.SwitchCD += num;
		}
		else
		{
			_core.Self.SwitchCD = num;
		}
		_core.Self.SwitchCD = _core.Self.SwitchCD.Between(0f, _core.Self.MaxSwitchCD);
	}
}
