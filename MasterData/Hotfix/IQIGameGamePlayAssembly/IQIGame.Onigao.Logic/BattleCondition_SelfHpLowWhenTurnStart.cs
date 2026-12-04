using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class BattleCondition_SelfHpLowWhenTurnStart : BattleCondition
{
	private LFloat _rate;

	public override EBattleCheckType checkType => EBattleCheckType.TurnStart;

	protected override void OnInitialize(IReadOnlyList<int> param)
	{
		base.OnInitialize(param);
		_rate = new LFloat(isUseRawVal: true, param.get_Item(0));
	}

	protected override bool OnCheck(Battle battle, Unit unit, object param1, object param2)
	{
		if (unit != null)
		{
			AttributeComponent component = unit.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
			if (component == null)
			{
				return false;
			}
			return component.Get(EAttributeType.Hp) / component.Get(EAttributeType.MaxHp) <= _rate;
		}
		return false;
	}
}
