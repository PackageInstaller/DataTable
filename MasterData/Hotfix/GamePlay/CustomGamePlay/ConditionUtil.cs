using CSnap.Core;

namespace CustomGamePlay;

public static class ConditionUtil
{
	public static bool CheckCondition(World world, int conditionGroupId, ConditionCheckContext context)
	{
		if (!world.GetSingletonComponent<ConditionPrototypeComponent>().ConditionCheckPrototypeDict.TryGetValue(conditionGroupId, out IConditionCheckBase value))
		{
			return false;
		}
		return value.CheckCondition(world, context, 0);
	}
}
