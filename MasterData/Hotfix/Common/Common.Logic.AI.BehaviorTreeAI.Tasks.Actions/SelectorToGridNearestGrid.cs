using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorToGridNearestGrid : FilterAction
{
	public SharedListOfGrid InputTargetGrid;

	public SharedListOfGrid InputGrid;

	public SharedBool SingleResult;

	public SharedListOfGrid OutputGrid;

	public override TaskStatus OnUpdate()
	{
		if (InputTargetGrid.Value.Count > 1)
		{
			NKPCJIMOOLG.HCACLDKOOCC("InputTargetGrid.Value.Count > 1");
			return TaskStatus.Failure;
		}
		int minLength = int.MaxValue;
		List<uint> foreachCache = GetForeachCache(InputGrid);
		GetAndCache(ref OutputGrid, out var t);
		OutputGrid.Value.Clear();
		foreach (uint item in InputTargetGrid.Value)
		{
			foreach (uint item2 in foreachCache)
			{
				int currentLength = OEOECJDKKGM.MKPBIDFIDEH(OEOECJDKKGM.PNLPOAPCPPF(item), OEOECJDKKGM.MGPCLHCKCHA(item), OEOECJDKKGM.PNLPOAPCPPF(item2), OEOECJDKKGM.MGPCLHCKCHA(item2));
				SetValue(ref minLength, currentLength, item2);
			}
		}
		return ReturnAndGetResult(ref OutputGrid, t);
	}

	private void SetValue(ref int minLength, int currentLength, uint gridID)
	{
		if (minLength < currentLength)
		{
			return;
		}
		uint item = gridID;
		if (minLength == currentLength)
		{
			if (SingleResult.Value)
			{
				item = ((OutputGrid.Value.Count > 0) ? OutputGrid.Value.get_Item(0) : 0u);
				OutputGrid.Value.Clear();
				item = ((gridID > item) ? gridID : item);
			}
		}
		else if (SingleResult.Value)
		{
			OutputGrid.Value.Clear();
		}
		OutputGrid.Value.Add(item);
		minLength = currentLength;
	}
}
