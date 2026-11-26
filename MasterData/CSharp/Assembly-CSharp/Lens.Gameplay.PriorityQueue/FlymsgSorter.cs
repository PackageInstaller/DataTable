using Azur.Gameplay.Table;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.PriorityQueue;

public class FlymsgSorter : ISortProvider
{
	public int Compare(PriorityItem item1, PriorityItem item2)
	{
		if (item1.priority == 0 && TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(item1.name, out var uiView))
		{
			item1.priority = uiView.queue;
		}
		if (item2.priority == 0 && TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(item2.name, out var uiView2))
		{
			item2.priority = uiView2.queue;
		}
		if (item1.name == item2.name && item1.name == "rewardMsg_flyMsg")
		{
			CellRewardParamOptions cellRewardParamOptions = item1.args as CellRewardParamOptions;
			CellRewardParamOptions cellRewardParamOptions2 = item2.args as CellRewardParamOptions;
			if (cellRewardParamOptions == null || cellRewardParamOptions2 == null || cellRewardParamOptions.quality == cellRewardParamOptions2.quality)
			{
				return 0;
			}
			if (cellRewardParamOptions.quality >= cellRewardParamOptions2.quality)
			{
				return -1;
			}
			return 1;
		}
		if (item1.priority != item2.priority)
		{
			if (item1.priority <= item2.priority)
			{
				return -1;
			}
			return 1;
		}
		if (item1.UUID <= item2.UUID)
		{
			return -1;
		}
		return 1;
	}
}
