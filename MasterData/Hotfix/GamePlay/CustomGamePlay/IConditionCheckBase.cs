using CSnap.Core;

namespace CustomGamePlay;

public interface IConditionCheckBase
{
	bool CheckCondition(World world, ConditionCheckContext context, int depth);
}
