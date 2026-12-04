using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class BattleCondition_HurtEnemy : BattleCondition
{
	private int _targetCid;

	private LFloat _rate;

	public override EBattleCheckType checkType => EBattleCheckType.Damage;

	protected override void OnInitialize(IReadOnlyList<int> param)
	{
		base.OnInitialize(param);
		_targetCid = param.get_Item(0);
		_rate = new LFloat(isUseRawVal: true, param.get_Item(1));
	}

	protected override bool OnCheck(Battle battle, Unit unit, object param1, object param2)
	{
		foreach (Unit unit2 in battle.playCtrl.unitCtrl.units)
		{
			if (unit2.configID == _targetCid)
			{
				AttributeComponent component = unit2.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
				if (component == null)
				{
					return false;
				}
				return component.Get(EAttributeType.Hp) / component.Get(EAttributeType.MaxHp) <= _rate;
			}
		}
		return false;
	}
}
