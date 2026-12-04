using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class DynMainCityPlayer : IConditionPlayerPropFetcher
{
	public int FetchConditionProp(ConditionBlackboard blackboard, ConditionCurPlayerPropType type, IReadOnlyList<int> curValueParams)
	{
		return Singleton<GamePlayerCondFetcher>.Instance.FetchConditionProp(blackboard, type, curValueParams);
	}
}
