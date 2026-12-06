using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
[TaskDescription("输出的高地或者低地格子")]
internal class FilterUplandGrid : FilterAction
{
	public SharedListOfGrid InputGrids;

	[Tooltip("true: 只留下高地的格子  false:留下平地的格子")]
	public bool LeaveHigh = true;

	public SharedListOfGrid OutputGrids;

	public override TaskStatus OnUpdate()
	{
		List<uint> foreachCache = GetForeachCache(InputGrids);
		GetAndCache(ref OutputGrids, out var t);
		OutputGrids.Value.Clear();
		foreach (uint item in foreachCache)
		{
			NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(item, FODJKFKLDMF: false);
			if (nCNLJOAEJGK != null && nCNLJOAEJGK.BEKHOLNEJPB == LeaveHigh)
			{
				OutputGrids.Value.Add(item);
			}
		}
		return ReturnAndGetResult(ref OutputGrids, t);
	}
}
