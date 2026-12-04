using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public static class ConditionLevelLogicUtil
{
	public static (bool, int) Check(int conditionId, LevelRegion region, LevelPlayer player, LevelEntity curEntity = null)
	{
		ConditionBlackboard conditionBlackboard = ClassPool<ConditionBlackboard>.Get();
		conditionBlackboard.enviroment = region;
		conditionBlackboard.curPlayer = player;
		conditionBlackboard.curEntity = curEntity;
		(bool, int) result = Singleton<ConditionModule>.Instance.Check(conditionId, conditionBlackboard);
		ClassPool<ConditionBlackboard>.Put(conditionBlackboard);
		return result;
	}
}
