using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public interface IConditionEntityPropTypeFetcher
{
	int FetchConditionProp(ConditionBlackboard blackboard, ConditionEntityPropType type, IReadOnlyList<int> curValueParams);
}
