using Azur.Gameplay.Table;

namespace Lens.Gameplay.PriorityQueue;

public class UIViewPriorityChecker : IEnqueueCheckProvider
{
	public bool CheckEnqueueable(PriorityQueue queue, string name)
	{
		if (TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(name, out var _))
		{
			return true;
		}
		return false;
	}
}
