using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorFindFarthestGrid : FilterGridAction
{
	public SharedListOfGrid Input;

	public SharedBool SingleResult;

	public SharedListOfGrid Output;

	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = base.OnUpdate();
		if (taskStatus != TaskStatus.Success)
		{
			return taskStatus;
		}
		int num = int.MinValue;
		List<uint> foreachCache = GetForeachCache(Input);
		NCNLJOAEJGK gridPoint = m_BattleOwner.BHHDFGNPJGE;
		GetAndCache(ref Output, out var t);
		Output.Value.Clear();
		foreach (uint item2 in foreachCache)
		{
			ushort gridPoint2X = OEOECJDKKGM.PNLPOAPCPPF(item2);
			ushort gridPoint2Y = OEOECJDKKGM.MGPCLHCKCHA(item2);
			int num2 = FilterAction.CalculateGridPointLength(gridPoint, gridPoint2X, gridPoint2Y);
			if (num2 < num)
			{
				continue;
			}
			uint item = item2;
			if (num2 == num)
			{
				if (SingleResult.Value)
				{
					item = ((Output.Value.Count > 0) ? Output.Value.get_Item(0) : 0u);
					Output.Value.Clear();
					item = ((item2 > item) ? item2 : item);
				}
			}
			else if (SingleResult.Value)
			{
				Output.Value.Clear();
			}
			num = num2;
			Output.Value.Add(item);
		}
		return ReturnAndGetResult(ref Output, t);
	}
}
