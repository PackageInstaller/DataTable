using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Math;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIScrollViewEx : ScrollRect, ISelectScrollHandler
{
	protected class ScrollItemWithRect
	{
		public bool isVirtual;

		public AUISelectLoopCell loopCell;

		public Vector2 realPos;

		public Vector2 realSize;

		public Vector2 leftTopPos;

		public float scale;

		public bool rectDirty = true;
	}

	public enum ePivotType
	{
		Center,
		Top,
		Bottom
	}

	public enum eChangeType
	{
		None,
		JustCenter,
		Geometric
	}

	private bool initialized;

	protected Action<int, AUILoopCell> updateFunc;

	protected Action<int, int> onSelectChange;

	protected readonly List<ScrollItemWithRect> managedItems = new List<ScrollItemWithRect>();

	protected float centerPosY;

	protected Vector2 _startPos;

	protected Vector2 defaultItemSize;

	private float centerPosX;

	private float contentCenterPosX;

	[Tooltip("item的模板")]
	public RectTransform itemTemplate;

	public ePivotType itemPivotType;

	[SerializeField]
	public UIScrollView.ItemLayoutType layoutType = UIScrollView.ItemLayoutType.Vertical;

	public float left;

	public float right;

	public float top;

	public float bottom;

	public Vector2 spacing;

	public eChangeType changeType;

	public float minScale;

	public float maxScale;

	public float scaleFactor;

	public bool isLoop;

	protected IList _dataList;

	private int selectIndex = -1;

	private int centerIndex = -1;

	private int onDragIndex = -1;

	private uint timerToken;

	public virtual void SetUpdateFunc(Action<int, AUILoopCell> func)
	{
		updateFunc = func;
	}

	public virtual void SetSelectChangeCallback(Action<int, int> func)
	{
		onSelectChange = func;
	}

	public virtual void UpdateScrollView(IList dataList)
	{
		_dataList = dataList;
		InternalUpdateData();
	}

	public virtual int GetSelectIndex()
	{
		if (!isLoop)
		{
			return selectIndex - 1;
		}
		return selectIndex;
	}

	public AUISelectLoopCell GetItem(int index)
	{
		if (!isLoop)
		{
			if (index >= 0 && managedItems.Count - 2 > index)
			{
				int itemIndex = GetItemIndex(index);
				if (managedItems.get_Item(itemIndex).loopCell != null)
				{
					return managedItems.get_Item(itemIndex).loopCell;
				}
			}
		}
		else if (index >= 0 && managedItems.Count > index && managedItems.get_Item(index).loopCell != null)
		{
			return managedItems.get_Item(index).loopCell;
		}
		return null;
	}

	public virtual void Clear()
	{
		SetUpdateFunc(null);
		SetSelectChangeCallback(null);
		for (int i = 0; i < managedItems.Count; i++)
		{
			if (managedItems.get_Item(i).loopCell != null)
			{
				RemoveCell(managedItems.get_Item(i).loopCell);
			}
		}
		managedItems.Clear();
	}

	public bool CheckSelect(int value)
	{
		return true;
	}

	public void SetSelect(int value)
	{
		SetSelectItemIndex(GetItemIndex(value));
		AutoScrollToIndex(selectIndex);
	}

	public void SetSelectWithoutAni(int value)
	{
		SetSelectItemIndex(GetItemIndex(value));
		AutoScrollToIndex(selectIndex, needAni: false);
	}

	public bool CheckIsSelect(int value)
	{
		return selectIndex == GetItemIndex(value);
	}

	protected override void OnDestroy()
	{
		Clear();
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		base.OnBeginDrag(eventData);
		MonoSingleton<TimerManager>.Instance.RemoveTimer(timerToken);
		timerToken = 0u;
		if (eventData.pointerPress != null)
		{
			AUISelectLoopCell componentInParent = eventData.pointerPress.GetComponentInParent<AUISelectLoopCell>();
			if (componentInParent != null)
			{
				onDragIndex = GetItemIndex(componentInParent.Index);
			}
		}
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		base.OnEndDrag(eventData);
		_ = selectIndex;
		int selectItemIndex = GetSelectItemIndex();
		SetSelectItemIndex(selectItemIndex);
		onDragIndex = -1;
		RefreshSortingOrder();
		AutoScrollToIndex(selectIndex);
	}

	protected override void SetContentAnchoredPosition(Vector2 position)
	{
		base.SetContentAnchoredPosition(position);
		RefreshItemsRect();
	}

	protected override void SetNormalizedPosition(float value, int axis)
	{
		base.SetNormalizedPosition(value, axis);
		RefreshItemsRect();
	}

	protected virtual void InitScrollView()
	{
		initialized = true;
		vertical = false;
		horizontal = true;
	}

	protected void InternalUpdateData()
	{
		if (!initialized)
		{
			InitScrollView();
		}
		itemTemplate.pivot = new Vector2(0.5f, 0.5f);
		_startPos = new Vector2(left, 0f - top);
		scaleFactor = maxScale - minScale;
		defaultItemSize = itemTemplate.sizeDelta;
		centerPosX = viewRect.rect.width / 2f;
		centerPosY = viewRect.rect.height / 2f;
		InitManagedItems();
	}

	protected void InitManagedItems()
	{
		content.localPosition = Vector3.zero;
		CheckDataCountChange();
		CalcuCenterPos();
		for (int i = 0; i < managedItems.Count; i++)
		{
			ScrollItemWithRect scrollItemWithRect = managedItems.get_Item(i);
			if (!isLoop && (i == 0 || i == managedItems.Count - 1))
			{
				if (scrollItemWithRect.loopCell != null)
				{
					RemoveCell(scrollItemWithRect.loopCell);
					scrollItemWithRect.loopCell = null;
				}
				EnsureItemRect(i);
			}
			else
			{
				if (scrollItemWithRect.loopCell == null)
				{
					scrollItemWithRect.loopCell = AddCellByIndex(i);
				}
				SetDataForItemAtIndex(i);
			}
		}
		SetSelectItemIndex(GetSelectItemIndex());
		centerIndex = selectIndex;
		RefreshSortingOrder();
		ScrollItemWithRect scrollItemWithRect2 = managedItems.LastOrDefault();
		Vector2 sizeDelta = new Vector2(scrollItemWithRect2.leftTopPos.x + defaultItemSize.x * scrollItemWithRect2.scale + right, defaultItemSize.y * maxScale + bottom + top);
		content.sizeDelta = sizeDelta;
	}

	protected virtual void CheckDataCountChange()
	{
		int num = 0;
		if (_dataList != null)
		{
			num = _dataList.Count;
		}
		if (!isLoop)
		{
			num += 2;
		}
		if (num != managedItems.Count)
		{
			if (managedItems.Count < num)
			{
				foreach (ScrollItemWithRect managedItem in managedItems)
				{
					managedItem.rectDirty = true;
				}
				while (managedItems.Count < num)
				{
					managedItems.Add(new ScrollItemWithRect());
				}
				return;
			}
			for (int num2 = managedItems.Count - 1; num2 >= 0; num2--)
			{
				if (num2 < num)
				{
					managedItems.get_Item(num2).rectDirty = true;
				}
				else if (num2 >= num)
				{
					if (managedItems.get_Item(num2).loopCell != null)
					{
						RemoveCell(managedItems.get_Item(num2).loopCell);
					}
					managedItems.RemoveAt(num2);
				}
			}
		}
		else
		{
			int i = 0;
			for (int count = managedItems.Count; i < count; i++)
			{
				managedItems.get_Item(i).rectDirty = true;
			}
		}
	}

	private void SetDataForItemAtIndex(int index)
	{
		AUISelectLoopCell loopCell = managedItems.get_Item(index).loopCell;
		SetPosForItemAtIndex(loopCell.transform as RectTransform, index);
		int cellIndex = GetCellIndex(index);
		if (updateFunc != null)
		{
			updateFunc(cellIndex, loopCell);
		}
		loopCell.UpdateCell(_dataList, cellIndex);
	}

	protected void SetPosForItemAtIndex(RectTransform item, int index)
	{
		EnsureItemRect(index);
		item.localPosition = managedItems.get_Item(index).realPos;
		item.localScale = Vector2.one * managedItems.get_Item(index).scale;
	}

	protected virtual void EnsureItemRect(int index)
	{
		if (!managedItems.get_Item(index).rectDirty)
		{
			return;
		}
		ScrollItemWithRect scrollItemWithRect = managedItems.get_Item(0);
		if (scrollItemWithRect.rectDirty)
		{
			CalcuItemRect(0, _startPos.x);
			scrollItemWithRect.rectDirty = false;
		}
		int num = 0;
		for (int num2 = index; num2 >= 0; num2--)
		{
			if (!managedItems.get_Item(num2).rectDirty)
			{
				num = num2;
				break;
			}
		}
		ScrollItemWithRect scrollItemWithRect2 = managedItems.get_Item(num);
		Vector2 pos = scrollItemWithRect2.leftTopPos;
		MovePos(ref pos, scrollItemWithRect2.realSize);
		for (int i = num + 1; i <= index; i++)
		{
			CalcuItemRect(i, pos.x);
			managedItems.get_Item(i).rectDirty = false;
			MovePos(ref pos, managedItems.get_Item(i).realSize);
		}
		pos.x += right;
		pos.y += top;
	}

	protected void CalcuItemRect(int index, float posX)
	{
		ScrollItemWithRect scrollItemWithRect = managedItems.get_Item(index);
		scrollItemWithRect.scale = CalcuScaleFactor(posX);
		scrollItemWithRect.realSize = defaultItemSize * scrollItemWithRect.scale;
		switch (itemPivotType)
		{
		case ePivotType.Top:
			scrollItemWithRect.leftTopPos = new Vector2(posX, _startPos.y);
			scrollItemWithRect.realPos = new Vector2(scrollItemWithRect.leftTopPos.x + scrollItemWithRect.realSize.x / 2f, scrollItemWithRect.leftTopPos.y - scrollItemWithRect.realSize.y / 2f);
			break;
		case ePivotType.Bottom:
			scrollItemWithRect.leftTopPos = new Vector2(posX, 0f - viewRect.rect.height + scrollItemWithRect.realSize.y + bottom);
			scrollItemWithRect.realPos = new Vector2(scrollItemWithRect.leftTopPos.x + scrollItemWithRect.realSize.x / 2f, scrollItemWithRect.leftTopPos.y - scrollItemWithRect.realSize.y / 2f);
			break;
		default:
			scrollItemWithRect.leftTopPos = new Vector2(posX, 0f - centerPosY + scrollItemWithRect.realSize.y / 2f);
			scrollItemWithRect.realPos = new Vector2(scrollItemWithRect.leftTopPos.x + scrollItemWithRect.realSize.x / 2f, 0f - centerPosY);
			break;
		}
	}

	private void CalcuCenterPos()
	{
		contentCenterPosX = centerPosX - content.localPosition.x - defaultItemSize.x * maxScale / 2f;
	}

	private float CalcuScaleFactor(float posX)
	{
		float result = minScale;
		float x = spacing.x;
		float num = contentCenterPosX - posX;
		x = ((!(num >= 0f)) ? (x + defaultItemSize.x * maxScale) : (x + defaultItemSize.x * minScale));
		float num2 = math.abs(num);
		if (num2 < x)
		{
			result = maxScale - num2 / x * scaleFactor;
		}
		return result;
	}

	protected void MovePos(ref Vector2 pos, Vector2 size)
	{
		pos.x += size.x;
		pos.x += spacing.x;
	}

	protected int GetSelectItemIndex()
	{
		int result = 0;
		float num = 0f;
		for (int i = 0; i < managedItems.Count; i++)
		{
			if (managedItems.get_Item(i).scale > num)
			{
				result = i;
				num = managedItems.get_Item(i).scale;
			}
		}
		return result;
	}

	protected void SetSelectItemIndex(int index)
	{
		int num = selectIndex;
		if (!isLoop)
		{
			if (index == 0)
			{
				selectIndex = 1;
			}
			else if (index == managedItems.Count - 1)
			{
				selectIndex = index - 1;
			}
			else
			{
				selectIndex = index;
			}
		}
		else
		{
			selectIndex = index;
		}
		if (num != selectIndex)
		{
			SetSelectCell(num, isSelect: false);
			SetSelectCell(selectIndex, isSelect: true);
			int num2 = num;
			int num3 = selectIndex;
			if (!isLoop)
			{
				num2--;
				num3--;
			}
			onSelectChange?.Invoke(num2, num3);
		}
	}

	protected int GetCellIndex(int index)
	{
		if (!isLoop)
		{
			if (index == 0)
			{
				return 0;
			}
			if (index == managedItems.Count - 1)
			{
				return index - 2;
			}
			return index - 1;
		}
		return index;
	}

	protected int GetItemIndex(int index)
	{
		if (!isLoop)
		{
			return index + 1;
		}
		return index;
	}

	protected void RefreshItemsRect()
	{
		CalcuCenterPos();
		bool flag = false;
		int num = 0;
		float num2 = 0f;
		for (int i = 0; i < managedItems.Count; i++)
		{
			ScrollItemWithRect scrollItemWithRect = managedItems.get_Item(i);
			float num3 = CalcuScaleFactor(scrollItemWithRect.leftTopPos.x);
			if (num3 > num2)
			{
				num2 = num3;
				num = i;
			}
			flag = true;
			scrollItemWithRect.rectDirty = true;
			if (scrollItemWithRect.loopCell != null)
			{
				SetPosForItemAtIndex(scrollItemWithRect.loopCell.transform as RectTransform, i);
			}
			else
			{
				EnsureItemRect(i);
			}
		}
		if (flag)
		{
			centerIndex = num;
			RefreshSortingOrder();
		}
	}

	protected void RefreshSortingOrder()
	{
		int num = centerIndex;
		SetAsFirstSibling(num);
		int num2 = 1;
		bool flag = true;
		bool flag2 = true;
		while (flag | flag2)
		{
			if (flag2)
			{
				int num3 = num + num2;
				if (num3 < managedItems.Count - 1)
				{
					SetAsFirstSibling(num3);
				}
				else
				{
					flag2 = false;
				}
			}
			if (flag)
			{
				int num4 = num - num2;
				if (num4 > 0)
				{
					SetAsFirstSibling(num4);
				}
				else
				{
					flag = false;
				}
			}
			num2++;
		}
	}

	private void SetAsFirstSibling(int index)
	{
		if (managedItems.Count > index && managedItems.get_Item(index).loopCell != null)
		{
			managedItems.get_Item(index).loopCell.transform.SetAsFirstSibling();
		}
	}

	private void AutoScrollToIndex(int index, bool needAni = true)
	{
		if (timerToken != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerToken);
			timerToken = 0u;
		}
		index = Mathf.Clamp(index, 0, managedItems.Count - 1);
		if (index != selectIndex)
		{
			selectIndex = index;
		}
		float num = centerPosX - defaultItemSize.x * (minScale * (float)index + maxScale / 2f) - spacing.x * (float)index;
		if (needAni)
		{
			timerToken = MonoSingleton<TimerManager>.Instance.AddTimer(CoScrollTo(num));
			return;
		}
		float num2 = (0f - num) / (content.sizeDelta.x - viewport.rect.width);
		if (num2 < 0f && num2 > 1f)
		{
			num2 = Mathf.Clamp01(num2);
		}
		horizontalNormalizedPosition = num2;
	}

	private IEnumerator CoScrollTo(float end)
	{
		bool isExcute = true;
		while (isExcute)
		{
			Vector3 localPosition = content.localPosition;
			float num = (end - localPosition.x) / 3f;
			float num2;
			if (num > 0f)
			{
				num = Mathf.Clamp(num, 2f, 20f);
				num2 = localPosition.x + num;
				if (num2 > end)
				{
					num2 = end;
					isExcute = false;
				}
			}
			else
			{
				num = Mathf.Clamp(0f - num, 2f, 20f);
				num2 = localPosition.x - num;
				if (num2 < end)
				{
					num2 = end;
					isExcute = false;
				}
			}
			float num3 = (0f - num2) / (content.sizeDelta.x - viewport.rect.width);
			if (num3 < 0f || num3 > 1f)
			{
				num3 = Mathf.Clamp01(num3);
				horizontalNormalizedPosition = num3;
				break;
			}
			horizontalNormalizedPosition = num3;
			yield return 0;
		}
		timerToken = 0u;
	}

	private void SetSelectCell(int index, bool isSelect)
	{
		if (index > 0 && index < managedItems.Count && managedItems.get_Item(index).loopCell != null)
		{
			managedItems.get_Item(index).loopCell.OnSelected(isSelect);
		}
	}

	private AUISelectLoopCell AddCellByIndex(int index)
	{
		AUISelectLoopCell aUISelectLoopCell = CreateCell();
		aUISelectLoopCell.name = "cell" + index;
		RectTransform rectTransform = aUISelectLoopCell.transform as RectTransform;
		switch (itemPivotType)
		{
		case ePivotType.Center:
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			break;
		case ePivotType.Top:
			rectTransform.pivot = new Vector2(0.5f, 1f);
			break;
		case ePivotType.Bottom:
			rectTransform.pivot = new Vector2(0.5f, 0f);
			break;
		}
		return aUISelectLoopCell;
	}

	private AUISelectLoopCell CreateCell()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(itemTemplate.gameObject);
		AUISelectLoopCell aUISelectLoopCell = gameObject.GetComponent<AUISelectLoopCell>();
		if (aUISelectLoopCell == null)
		{
			aUISelectLoopCell = gameObject.AddComponent<UISelectLoopCell>();
		}
		aUISelectLoopCell.transform.SetParent(content, worldPositionStays: false);
		aUISelectLoopCell.gameObject.SetActive(value: true);
		aUISelectLoopCell.InitCell(this);
		return aUISelectLoopCell;
	}

	private void RemoveCell(AUISelectLoopCell cell)
	{
		cell.ReleaseCell();
		UnityEngine.Object.Destroy(cell.gameObject);
	}

	public int GetListCount()
	{
		if (_dataList != null)
		{
			return _dataList.Count;
		}
		return 0;
	}
}
