using System.Collections.Generic;

namespace IQIGame.Onigao.Logic;

public interface IBattleCondition
{
	EBattleCheckType checkType { get; }

	void Initialize(IReadOnlyList<int> param);

	bool Check(Battle battle, Unit unit, EBattleCheckType checkType, object param1, object param2);
}
