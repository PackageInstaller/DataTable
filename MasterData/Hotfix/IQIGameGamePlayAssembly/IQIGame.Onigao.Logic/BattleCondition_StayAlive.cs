using System.Collections.Generic;

namespace IQIGame.Onigao.Logic;

public class BattleCondition_StayAlive : BattleCondition
{
	private int _roundNum;

	public override EBattleCheckType checkType => EBattleCheckType.RoundEnd;

	protected override void OnInitialize(IReadOnlyList<int> param)
	{
		base.OnInitialize(param);
		_roundNum = param.get_Item(0);
	}

	protected override bool OnCheck(Battle battle, Unit unit, object param1, object param2)
	{
		return battle.playCtrl.roundNum >= _roundNum;
	}
}
