using Framework.Helper;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffElementDamage : DCombatBuff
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
		DCombatDefine.CombatContext in_defender = _core.Self.SnapshotCombatContext();
		float num = 0f;
		num = ((!_buffData.stringParam[0].IsNullOrEmpty()) ? (GetAuxParam(_buffData.stringParam[0]).Item1.ToFloat() * _buffData.floatParam[0].ToFloat10000()) : _buffData.floatParam[0].ToFloat10000());
		if (num != 0f)
		{
			HarmValue harmValue = DCombatCalculator.CalcBuffHarm_element(_buffData.intParam[0], in_defender, _instigator, num, _buffData.intParam[1]);
			harmValue.BuffBonus = GetCountBonus;
			_core.Self.ConfirmSpecialHarm2(harmValue, this, fromBuff: true, continueBuff: false);
		}
	}
}
