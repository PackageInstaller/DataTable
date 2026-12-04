using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public interface IConditionPlayerPropFetcher
{
	int FetchConditionProp(ConditionBlackboard blackboard, ConditionCurPlayerPropType type, IReadOnlyList<int> curValueParams);
}
