using System.Collections.Generic;

namespace IQIGame.Onigao.Logic;

public class BattleCondition_Guide : BattleCondition
{
	private int _guideCid;

	public override EBattleCheckType checkType => EBattleCheckType.Guide;

	protected override void OnInitialize(IReadOnlyList<int> param)
	{
		base.OnInitialize(param);
		_guideCid = param.get_Item(0);
	}

	protected override bool OnCheck(Battle battle, Unit unit, object param1, object param2)
	{
		return battle.playCtrl.guideCid == _guideCid;
	}
}
