using UnityEngine;

namespace IQIGame.Onigao.Game;

public class ListScrollAdapter<T> : BaseUILinearIncreasingList<T> where T : UIBaseNode, new()
{
	private UIItemPool<T> poolItem;

	public ListScrollAdapter(GameObject cellGo, UIBaseWindow baseWindow, UIListRefreshCallack<T> onNodeRefresh)
		: base(cellGo.transform.parent?.gameObject, onNodeRefresh)
	{
		RegisterItem(cellGo);
		poolItem = new UIItemPool<T>(cellGo, baseWindow);
	}

	protected override T CreateNode()
	{
		return poolItem.GetOne();
	}

	protected override void OnHideAll()
	{
		_activeNodes.Clear();
		poolItem.HideAll();
	}

	public override void Dispose()
	{
		base.Dispose();
		poolItem.Dispose();
		poolItem = null;
	}
}
