using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffWeightChange : DCombatBuff
{
	private int _weightChange;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		int num = _buffData.intParam[0];
		float mul = _buffData.floatParam[0].ToFloat10000();
		if (_core?.BindChar?.Data != null)
		{
			_weightChange = num + _core.BindChar.Data.weight.Multi(mul);
		}
		int num2 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_CHARACTER_WEIGHT_MIN);
		if (_core.Self.weight + _weightChange < num2)
		{
			_weightChange = num2 - _core.Self.weight;
		}
		_core.Self.AddWeight(_weightChange);
	}

	public override void Cancel()
	{
		_core.Self.AddWeight(-_weightChange);
		_weightChange = 0;
	}
}
