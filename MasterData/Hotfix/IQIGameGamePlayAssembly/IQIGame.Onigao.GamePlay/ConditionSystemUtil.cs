using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class ConditionSystemUtil
{
	public static (bool, int) Check(int conditionCid)
	{
		if (conditionCid == 0)
		{
			return (true, 0);
		}
		CfgCondition cfgCondition = TableCenter.condition.Get(conditionCid);
		if (cfgCondition == null)
		{
			return (false, 0);
		}
		ConditionPropFetcherType type = (ConditionPropFetcherType)cfgCondition.Type;
		if (type != ConditionPropFetcherType.None && type != ConditionPropFetcherType.Environment && type != ConditionPropFetcherType.CurPlayer)
		{
			LogGame.LogError("系统条件只支持类型(Condition.Type == 1 || Condition.Type == 2)");
			return (false, 0);
		}
		ConditionBlackboard conditionBlackboard = ClassPool<ConditionBlackboard>.Get();
		conditionBlackboard.enviroment = Singleton<GameEnvConditionFetcher>.Instance;
		conditionBlackboard.curPlayer = Singleton<GamePlayerCondFetcher>.Instance;
		(bool, int) result = Singleton<ConditionModule>.Instance.Check(conditionCid, conditionBlackboard);
		ClassPool<ConditionBlackboard>.Put(conditionBlackboard);
		return result;
	}
}
