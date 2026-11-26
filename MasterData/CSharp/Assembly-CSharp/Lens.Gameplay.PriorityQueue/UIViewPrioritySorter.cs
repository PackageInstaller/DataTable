using Azur.Gameplay.Table;

namespace Lens.Gameplay.PriorityQueue;

public class UIViewPrioritySorter : ISortProvider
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
