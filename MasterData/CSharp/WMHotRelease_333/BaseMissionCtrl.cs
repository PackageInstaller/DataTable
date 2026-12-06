using UnityEngine;
using UnityEngine.UI;

public class BaseMissionCtrl : HotBehaviour
{
	public RectTransform ItemParent;

	public GridLayoutGroup ItemGrid;

	protected Vector2 _itemGridSize;

	protected void InitGridSize()
	{
		_itemGridSize = ItemParent.sizeDelta;
	}

	protected void SetGridSize()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(ItemParent);
		_itemGridSize.y = ItemGrid.preferredHeight + 1f;
		ItemParent.sizeDelta = _itemGridSize;
	}
}
