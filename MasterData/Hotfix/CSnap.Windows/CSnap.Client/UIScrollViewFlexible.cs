using UnityEngine;

namespace CSnap.Client;

public class UIScrollViewFlexible : UIScrollView
{
	protected override Vector2 GetItemSize(int index)
	{
		if (index < 0 && index >= dataCount)
		{
			return Vector2.zero;
		}
		ScrollItemWithRect scrollItemWithRect = managedItems.get_Item(index);
		if (scrollItemWithRect.loopCell != null)
		{
			return scrollItemWithRect.loopCell.GetItemSize();
		}
		if (!scrollItemWithRect.isFirstShow)
		{
			return scrollItemWithRect.rect.size;
		}
		return defaultItemSize;
	}

	protected override void SetDataForItemAtIndex(AUILoopCell cell, int index, bool playUpdateAnim = true)
	{
		if (updateFunc != null)
		{
			updateFunc(index, cell);
		}
		cell.UpdateCell(_dataList, index);
		RefreshItemSize(index, cell.GetItemSize());
		SetPosForItemAtIndex(cell.transform as RectTransform, index);
	}

	private void RefreshItemSize(int index, Vector2 size)
	{
		Rect rect = managedItems.get_Item(index).rect;
		ItemLayoutType num = layoutType & ItemLayoutType.Vertical;
		bool flag = false;
		if ((num != ItemLayoutType.Vertical) ? (Mathf.Abs(rect.size.x - size.x) > 1f) : (Mathf.Abs(rect.size.y - size.y) > 1f))
		{
			Vector2 vector = rect.size - size;
			rect.size = size;
			rect.position += vector;
			managedItems.get_Item(index).rect = rect;
		}
	}
}
