using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class ActionGetCrossGrid : FilterAction
{
	public SharedListOfGrid InputGrids;

	public SharedListOfGrid MovableGrids;

	public SharedListOfGrid OutputGrids;

	public override TaskStatus OnUpdate()
	{
		if (InputGrids.IsNone || OutputGrids.IsNone)
		{
			return TaskStatus.Failure;
		}
		List<uint> foreachCache = GetForeachCache(MovableGrids);
		GetAndCache(ref OutputGrids, out var t);
		foreach (uint item in InputGrids.Value)
		{
			if (foreachCache.Contains(item) && !OutputGrids.Value.Contains(item))
			{
				OutputGrids.Value.Add(item);
			}
		}
		return ReturnAndGetResult(ref OutputGrids, t);
	}
}
