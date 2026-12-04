using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public interface IConditionEnviromentPropFetcher
{
	int FetchConditionProp(ConditionBlackboard blackboard, ConditionEnviromentPropType type, IReadOnlyList<int> curValueParams);

	IConditionEntityPropTypeFetcher GetPropFetcherById(int id);
}
