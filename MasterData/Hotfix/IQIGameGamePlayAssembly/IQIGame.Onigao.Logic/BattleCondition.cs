using System.Collections.Generic;

namespace IQIGame.Onigao.Logic;

public abstract class BattleCondition : IBattleCondition
{
	public abstract EBattleCheckType checkType { get; }

	public void Initialize(IReadOnlyList<int> param)
	{
		OnInitialize(param);
	}

	public bool Check(Battle battle, Unit unit, EBattleCheckType checkType, object param1, object param2)
	{
		if ((checkType & this.checkType) != 0)
		{
			return OnCheck(battle, unit, param1, param2);
		}
		return false;
	}

	protected virtual bool OnCheck(Battle battle, Unit unit, object param1, object param2)
	{
		return false;
	}

	protected virtual void OnInitialize(IReadOnlyList<int> param)
	{
	}
}
