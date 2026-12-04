#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[AddComponentMenu("UI/UIScrollView", 58)]
[RequireComponent(typeof(ScrollView))]
[DisallowMultipleComponent]
public class UIScrollView : UIComponentBase
{
	public enum ItemLayoutType
	{
		Vertical = 1,
		Horizontal = 2,
		VerticalThenHorizontal = 4,
		HorizontalThenVertical = 5
	}

	protected static class CriticalItemType
	{
		public static byte UpToHide = 0;

		public static byte DownToHide = 1;

		public static byte UpToShow = 2;

		public static byte DownToShow = 3;
	}

	protected class ScrollItemWithRect
	{
		public AUILoopCell loopCell;

		public Rect rect;

		public bool rectDirty = true;

		public bool isFirstShow = true;
	}

	public ScrollView scrollView;

	[Tooltip("item的模板")]
	public RectTransform itemTemplate;

	[SerializeField]
	public ItemLayoutType layoutType = ItemLayoutType.Vertical;

	public float left;

	public float right;

	public float top;

	public float bottom;

	public Vector2 spacing;

	public bool isHorizontalCenter;

	public bool isVerticalCenter;

	public float progressiveShowTime;

	[SerializeField]
	protected bool m_ChildForceExpandWidth;

	[SerializeField]
	protected bool m_ChildForceExpandHeight;

	protected Vector2 defaultItemSize;

	protected const int flagScrollDirection = 1;

	protected int[] criticalItemIndex = new int[4];

	protected Action<int, AUILoopCell> updateFunc;

	protected Func<int, Vector2> itemSizeFunc;

	protected readonly List<ScrollItemWithRect> managedItems = new List<ScrollItemWithRect>();

	protected Rect refRect;

	protected bool resetContent = true;

	protected int dataCount;

	private bool initialized;

	private int m_willUpdateData;

	private bool _isDrag;

	private Action onBeginDrag;

	private Action onEndDrag;

	private Vector3[] viewWorldConers = new Vector3[4];

	private Vector3[] rectCorners = new Vector3[2];

	protected IList _dataList;

	protected Vector2 _startPos;

	protected Vector2 _endPos;

	protected Vector2 _realRect;

	protected Vector2 _offset = Vector2.zero;

	private bool dontRecycle;

	protected uint moveTimerId;

	private bool isBindCanvas;

	private bool rectDirty;

	private int _lastScreenWidth;

	private int _lastScreenHeight;

	private uint a_timerId;

	private List<int> a_createList = new List<int>();

	private bool delayScroll;

	private int targetIndex;

	private Transform _poolNode;

	private Stack<AUILoopCell> _cellStack;

	private RectTransform viewport => scrollView.viewport;

	protected RectTransform content => scrollView.content;

	public bool childForceExpandWidth
	{
		get
		{
			return m_ChildForceExpandWidth;
		}
		set
		{
			m_ChildForceExpandWidth = value;
		}
	}

	public bool childForceExpandHeight
	{
		get
		{
			return m_ChildForceExpandHeight;
		}
		set
		{
			m_ChildForceExpandWidth = value;
		}
	}

	public int[] CriticalItemIndex
	{
		get
		{
			return criticalItemIndex;
		}
		set
		{
			criticalItemIndex = value;
		}
	}

	public int DataCount => dataCount;

	public int willUpdateData
	{
		get
		{
			return m_willUpdateData;
		}
		set
		{
			m_willUpdateData = value;
			if (scrollView != null)
			{
				scrollView.inRefresh = m_willUpdateData > 0;
			}
		}
	}

	public bool IsDrag
	{
		get
		{
			return _isDrag;
		}
		set
		{
			_isDrag = value;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (scrollView == null)
		{
			scrollView = GetComponent<ScrollView>();
		}
		scrollView.enabled = true;
		if (!isBindCanvas)
		{
			isBindCanvas = true;
			Canvas.willRenderCanvases += onWillRenderCanvases;
		}
	}

	protected void onWillRenderCanvases()
	{
		if (!initialized || this == null)
		{
			return;
		}
		if (!isActiveAndEnabled)
		{
			rectDirty = true;
		}
		else if (viewport != null && refRect.width > 0f && refRect.height > 0f && ((float)Mathf.Abs(_lastScreenWidth - Screen.width) > 0.1f || (float)Mathf.Abs(_lastScreenHeight - Screen.height) > 0.1f))
		{
			UpdateRefRect();
			if (_dataList != null && _dataList.Count > 0)
			{
				UpdateData();
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (isBindCanvas)
		{
			isBindCanvas = false;
			Canvas.willRenderCanvases -= onWillRenderCanvases;
		}
		if (scrollView != null)
		{
			scrollView.enabled = false;
		}
		ClearTimer();
		StopMoveAniCo();
	}

	public virtual void UpdateScrollView(IList dataList, bool playUpdateAnim = true)
	{
		_dataList = dataList;
		resetContent = true;
		UpdateData(immediately: true, playUpdateAnim);
	}

	public void UpdateScrollViewWithoutPos(IList dataList, bool playUpdateAnim = true)
	{
		_dataList = dataList;
		resetContent = false;
		UpdateData(progressiveShowTime < 0.01f, playUpdateAnim);
	}

	public virtual void UpdateData(bool immediately = true, bool playUpdateAnim = true)
	{
		if (immediately)
		{
			willUpdateData |= 3;
			InternalUpdateData(playUpdateAnim);
			return;
		}
		if (willUpdateData == 0 && IsActive())
		{
			StartCoroutine(DelayUpdateData());
		}
		willUpdateData |= 3;
	}

	public virtual void UpdateDataIncrementally(bool immediately = true, bool playUpdateAnim = true)
	{
		if (immediately)
		{
			willUpdateData |= 1;
			InternalUpdateData(playUpdateAnim);
			return;
		}
		if (willUpdateData == 0)
		{
			StartCoroutine(DelayUpdateData());
		}
		willUpdateData |= 1;
	}

	public void UpdateItem(int index, bool playUpdateAnim = true)
	{
		if (index > -1 && managedItems.Count > index && managedItems.get_Item(index).loopCell != null)
		{
			SetDataForItemAtIndex(managedItems.get_Item(index).loopCell, index, playUpdateAnim);
		}
	}

	public AUILoopCell GetItem(int index)
	{
		if (index >= 0 && managedItems.Count > index && managedItems.get_Item(index).loopCell != null)
		{
			return managedItems.get_Item(index).loopCell;
		}
		return null;
	}

	public int GetCenterIndex()
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		if (layoutType == ItemLayoutType.Horizontal || layoutType == ItemLayoutType.HorizontalThenVertical)
		{
			num = itemTemplate.rect.width + spacing.x;
			num3 = GetComponent<RectTransform>().rect.width;
			num2 = 0f - scrollView.content.localPosition.x - left;
		}
		else if (layoutType == ItemLayoutType.Vertical || layoutType == ItemLayoutType.VerticalThenHorizontal)
		{
			num = itemTemplate.rect.height + spacing.y;
			num3 = GetComponent<RectTransform>().rect.height;
			num2 = scrollView.content.localPosition.y - left;
		}
		float num4 = num3 / 2f;
		return Mathf.FloorToInt((num2 + num4) / num);
	}

	public virtual void SetUpdateFunc(Action<int, AUILoopCell> func)
	{
		updateFunc = func;
	}

	public virtual void SetItemSizeFunc(Func<int, Vector2> func)
	{
		itemSizeFunc = func;
	}

	public void SetRecycleMode(bool needRecycle)
	{
		dontRecycle = !needRecycle;
	}

	public virtual void Clear()
	{
		if (!initialized)
		{
			InitScrollView();
		}
		willUpdateData = 0;
		ClearTimer();
		SetUpdateFunc(null);
		SetItemSizeFunc(null);
		_dataList = null;
		CheckDataCountChange();
		foreach (ScrollItemWithRect managedItem in managedItems)
		{
			managedItem.isFirstShow = true;
		}
	}

	public void SetScrollTo(int index)
	{
		if (index == 0)
		{
			ScrollToBegin();
		}
		else
		{
			ScrollTo(index);
		}
	}

	public void ScrollTo(int index, bool playAni = false)
	{
		InternalScrollTo(index, playAni);
	}

	public void ScrollToCenter(int index, bool playAni = false, bool update = false)
	{
		InternalScrollToCenter(index, playAni);
		if (update)
		{
			ResetCriticalItems();
		}
	}

	public void ScrollToCenterWithEasingAnim(int index, float time)
	{
		InternalScrollToCenterWithEasingAni(index, time);
	}

	public void ScrollToNext(bool isForward, bool playAni = false)
	{
		int num = 0;
		num = ((!isForward) ? (criticalItemIndex[CriticalItemType.UpToHide] - 1) : (criticalItemIndex[CriticalItemType.UpToHide] + 1));
		InternalScrollTo(num, playAni);
	}

	public void ScrollToBegin()
	{
		if ((layoutType & ItemLayoutType.Vertical) == ItemLayoutType.Vertical)
		{
			scrollView.verticalNormalizedPosition = 1f;
		}
		else
		{
			scrollView.horizontalNormalizedPosition = 0f;
		}
	}

	public void ScrollToEnd()
	{
		if ((layoutType & ItemLayoutType.Vertical) == ItemLayoutType.Vertical)
		{
			scrollView.verticalNormalizedPosition = 0f;
		}
		else
		{
			scrollView.horizontalNormalizedPosition = 1f;
		}
	}

	public void ResetView()
	{
		Clear();
		if (_poolNode != null)
		{
			_cellStack = null;
			UnityEngine.Object.DestroyImmediate(_poolNode.gameObject);
		}
		initialized = false;
	}

	public void SetDragCallback(Action beginDragCallback, Action endDragCallback)
	{
		onBeginDrag = beginDragCallback;
		onEndDrag = endDragCallback;
	}

	public bool NeedScrollbar(bool isVertical)
	{
		if (isVertical)
		{
			return viewport.rect.height < content.rect.height;
		}
		return viewport.rect.width < content.rect.width;
	}

	public virtual void InitScrollView()
	{
		initialized = true;
		scrollView = GetComponent<ScrollView>();
		if (scrollView == null)
		{
			if (gameObject != null)
			{
				CSnapLogInstance.Error(gameObject.name + " 缺少 ScrollView 组件！");
			}
			return;
		}
		int num = (int)(layoutType & ItemLayoutType.Vertical);
		scrollView.InitScrollView(num == 1, UpdateCriticalItems);
		scrollView.SetDragCallback(OnBeginDrag, OnEndDrag);
		if (!CanvasUpdateRegistry.IsRebuildingLayout())
		{
			Canvas.ForceUpdateCanvases();
		}
		InitPool();
		UpdateRefRect();
	}

	private void UpdateRefRect()
	{
		_lastScreenWidth = Screen.width;
		_lastScreenHeight = Screen.height;
		if (viewport != null)
		{
			refRect = viewport.rect;
		}
		else
		{
			refRect = ((RectTransform)transform).rect;
		}
		_startPos = new Vector2(left, 0f - top);
		_endPos = new Vector2(refRect.xMax - right, refRect.yMin + bottom);
		new Vector2(_endPos.x - _startPos.x, _startPos.y - _endPos.y);
		_realRect = new Vector2(_endPos.x - _startPos.x, _startPos.y - _endPos.y);
		defaultItemSize = itemTemplate.sizeDelta;
		switch (layoutType)
		{
		case ItemLayoutType.Vertical:
			if (m_ChildForceExpandWidth)
			{
				defaultItemSize.x = refRect.width;
			}
			break;
		case ItemLayoutType.Horizontal:
			if (m_ChildForceExpandHeight)
			{
				defaultItemSize.y = refRect.height;
			}
			break;
		}
	}

	private IEnumerator DelayUpdateData(bool playUpdateAnim = true)
	{
		yield return null;
		InternalUpdateData(playUpdateAnim);
	}

	protected void InternalUpdateData(bool playUpdateAnim)
	{
		if (!IsActive())
		{
			willUpdateData |= 3;
			return;
		}
		if (!initialized)
		{
			InitScrollView();
		}
		if (resetContent && (willUpdateData & 2) == 2)
		{
			content.localPosition = Vector2.zero;
		}
		bool flag = progressiveShowTime > 0.005f;
		if (flag)
		{
			a_createList.Clear();
			ClearTimer();
		}
		CheckDataCountChange();
		ResetCriticalItems(flag, playUpdateAnim);
		if (!flag)
		{
			willUpdateData = 0;
		}
	}

	protected virtual void CheckDataCountChange()
	{
		int num = 0;
		if (_dataList != null)
		{
			num = _dataList.Count;
		}
		bool flag = (willUpdateData & 2) == 0;
		if (num != managedItems.Count)
		{
			if (managedItems.Count < num)
			{
				if (!flag)
				{
					foreach (ScrollItemWithRect managedItem in managedItems)
					{
						managedItem.rectDirty = true;
					}
				}
				while (managedItems.Count < num)
				{
					managedItems.Add(new ScrollItemWithRect());
				}
			}
			else
			{
				int i = 0;
				for (int count = managedItems.Count; i < count; i++)
				{
					if (i < num)
					{
						if (!flag)
						{
							managedItems.get_Item(i).rectDirty = true;
						}
						if (i == num - 1)
						{
							managedItems.get_Item(i).rectDirty = true;
						}
					}
					if (i >= num)
					{
						managedItems.get_Item(i).rectDirty = true;
						if (managedItems.get_Item(i).loopCell != null)
						{
							RecycleOldItem(managedItems.get_Item(i).loopCell);
							managedItems.get_Item(i).loopCell = null;
						}
					}
				}
			}
		}
		else if (!flag)
		{
			int j = 0;
			for (int count2 = managedItems.Count; j < count2; j++)
			{
				managedItems.get_Item(j).rectDirty = true;
			}
		}
		dataCount = num;
	}

	protected virtual void ResetCriticalItems(bool isAsync = false, bool playUpdateAnim = true)
	{
		int num = -1;
		int num2 = -1;
		CaculateContentRange();
		for (int i = 0; i < dataCount; i++)
		{
			bool flag = managedItems.get_Item(i).loopCell != null;
			bool flag2 = ShouldItemSeenAtIndex(i);
			if (flag2)
			{
				if (num == -1)
				{
					num = i;
				}
				num2 = i;
			}
			if (flag & flag2)
			{
				SetDataForItemAtIndex(managedItems.get_Item(i).loopCell, i, playUpdateAnim);
			}
			else
			{
				if (flag == flag2)
				{
					continue;
				}
				if (flag && !flag2)
				{
					RecycleOldItem(managedItems.get_Item(i).loopCell);
					managedItems.get_Item(i).loopCell = null;
				}
				else if (flag2 && !flag)
				{
					if (isAsync && managedItems.get_Item(i).isFirstShow)
					{
						a_createList.Add(i);
						continue;
					}
					AUILoopCell newItem = GetNewItem(i);
					managedItems.get_Item(i).loopCell = newItem;
					OnGetItemForDataIndex(newItem, i, playUpdateAnim);
				}
			}
		}
		if (isAsync)
		{
			AsyncCreateItems(progressiveShowTime);
		}
		criticalItemIndex[CriticalItemType.UpToHide] = num;
		criticalItemIndex[CriticalItemType.DownToHide] = num2;
		criticalItemIndex[CriticalItemType.UpToShow] = Mathf.Max(num - 1, 0);
		criticalItemIndex[CriticalItemType.DownToShow] = Mathf.Min(num2 + 1, dataCount - 1);
		if (num == -1 && dataCount > 0)
		{
			Warning("ResetCriticalItems", "当前列表无法展示Item，请检查ViewPort区域。");
		}
	}

	private void ClearTimer()
	{
		if (a_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(a_timerId);
			a_timerId = 0u;
		}
	}

	private void AsyncCreateItems(float interval)
	{
		ClearTimer();
		if (a_createList.Count == 0)
		{
			willUpdateData = 0;
		}
		else
		{
			a_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(AsyncCreateItem(), progressiveShowTime);
		}
	}

	private IEnumerator AsyncCreateItem()
	{
		for (int i = 0; i < a_createList.Count; i++)
		{
			int index = a_createList.get_Item(i);
			managedItems.get_Item(index).isFirstShow = false;
			AUILoopCell newItem = GetNewItem(index);
			OnGetItemForDataIndex(newItem, index);
			managedItems.get_Item(index).loopCell = newItem;
			managedItems.get_Item(index).loopCell.PlayAudio();
			PlayItemAnimation(managedItems.get_Item(index).loopCell.gameObject);
			yield return null;
			if (delayScroll)
			{
				InternalScrollTo(targetIndex, playAni: true);
			}
		}
		willUpdateData = 0;
		a_timerId = 0u;
	}

	private void PlayItemAnimation(GameObject go)
	{
		if (go != null)
		{
			Animation component = go.GetComponent<Animation>();
			if (component != null)
			{
				component.Play();
			}
		}
	}

	protected virtual void CaculateContentRange()
	{
		_offset = Vector2.zero;
		Vector2 zero = Vector2.zero;
		switch (layoutType)
		{
		case ItemLayoutType.Vertical:
		{
			zero.x = defaultItemSize.x;
			if (itemSizeFunc == null)
			{
				zero.y = defaultItemSize.y * (float)dataCount + spacing.y * (float)(dataCount - 1);
				break;
			}
			float num8 = spacing.y * (float)(dataCount - 1);
			for (int j = 0; j < dataCount; j++)
			{
				num8 += itemSizeFunc(j).y;
			}
			zero.y = num8;
			break;
		}
		case ItemLayoutType.Horizontal:
		{
			zero.y = defaultItemSize.y;
			if (itemSizeFunc == null)
			{
				zero.x = defaultItemSize.x * (float)dataCount + spacing.x * (float)(dataCount - 1);
				break;
			}
			float num7 = spacing.x * (float)(dataCount - 1);
			for (int i = 0; i < dataCount; i++)
			{
				num7 += itemSizeFunc(i).x;
			}
			zero.x = num7;
			break;
		}
		case ItemLayoutType.VerticalThenHorizontal:
		{
			float num4 = defaultItemSize.y + spacing.y;
			int num5 = Mathf.FloorToInt((_realRect.y + spacing.y) / num4);
			if (num4 * (float)num5 + defaultItemSize.y < refRect.y)
			{
				num5++;
			}
			int num6 = Mathf.CeilToInt((float)dataCount / (float)num5);
			num5 = ((num6 > 1) ? num5 : dataCount);
			zero.x = defaultItemSize.x * (float)num6 + spacing.x * (float)(num6 - 1);
			zero.y = defaultItemSize.y * (float)num5 + spacing.y * (float)(num5 - 1);
			break;
		}
		case ItemLayoutType.HorizontalThenVertical:
		{
			float num = defaultItemSize.x + spacing.x;
			int num2 = Mathf.FloorToInt((_realRect.x + spacing.x) / num);
			if (num * (float)num2 + defaultItemSize.x < _realRect.x)
			{
				num2++;
			}
			int num3 = Mathf.CeilToInt((float)dataCount / (float)num2);
			num2 = ((num3 > 1) ? num2 : dataCount);
			zero.y = defaultItemSize.y * (float)num3 + spacing.y * (float)(num3 - 1);
			zero.x = defaultItemSize.x * (float)num2 + spacing.x * (float)(num2 - 1);
			break;
		}
		}
		content.sizeDelta = new Vector2(zero.x + left + right, zero.y + top + bottom);
		if (!_isDrag)
		{
			if ((layoutType & ItemLayoutType.Vertical) == ItemLayoutType.Vertical)
			{
				float num9 = content.sizeDelta.y - refRect.height;
				if (num9 > 0f && content.anchoredPosition.y > num9)
				{
					content.anchoredPosition = new Vector2(content.anchoredPosition.x, num9);
				}
			}
			else
			{
				float num10 = refRect.width - content.sizeDelta.x;
				if (num10 < 0f && content.anchoredPosition.x < num10)
				{
					content.anchoredPosition = new Vector2(num10, content.anchoredPosition.y);
				}
			}
		}
		if (isVerticalCenter || isHorizontalCenter)
		{
			if (isVerticalCenter && zero.y < _realRect.y)
			{
				_offset.y = (zero.y - _realRect.y) / 2f;
			}
			if (isHorizontalCenter && zero.x < _realRect.x)
			{
				_offset.x = (_realRect.x - zero.x) / 2f;
			}
		}
	}

	private bool ShouldItemSeenAtIndex(int index)
	{
		if (index < 0 || index >= dataCount)
		{
			return false;
		}
		if (dontRecycle)
		{
			return true;
		}
		EnsureItemRect(index);
		return new Rect(refRect.position - content.anchoredPosition, refRect.size).Overlaps(managedItems.get_Item(index).rect);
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
			Vector2 itemSize = GetItemSize(0);
			scrollItemWithRect.rect = CreateWithLeftTopAndSize(_startPos + _offset, itemSize);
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
		Rect rect = managedItems.get_Item(num).rect;
		Vector2 pos = GetLeftTop(rect);
		Vector2 size = rect.size;
		MovePos(ref pos, size);
		for (int i = num + 1; i <= index; i++)
		{
			size = GetItemSize(i);
			managedItems.get_Item(i).rect = CreateWithLeftTopAndSize(pos, size);
			managedItems.get_Item(i).rectDirty = false;
			MovePos(ref pos, size);
		}
		new Vector2(Mathf.Abs(pos.x + size.x), Mathf.Abs(pos.y));
	}

	protected virtual Vector2 GetItemSize(int index)
	{
		if (index < 0 && index >= dataCount)
		{
			return Vector2.zero;
		}
		if (itemSizeFunc != null)
		{
			return itemSizeFunc(index);
		}
		return defaultItemSize;
	}

	private AUILoopCell GetNewItem(int index)
	{
		AUILoopCell cell = GetCell();
		cell.name = "cell" + index;
		return cell;
	}

	protected virtual void SetDataForItemAtIndex(AUILoopCell cell, int index, bool playUpdateAnim = true)
	{
		if (updateFunc != null)
		{
			updateFunc(index, cell);
		}
		SetPosForItemAtIndex(cell.transform as RectTransform, index);
		cell.UpdateCell(_dataList, index, playUpdateAnim);
	}

	protected void SetPosForItemAtIndex(RectTransform item, int index)
	{
		EnsureItemRect(index);
		Rect rect = managedItems.get_Item(index).rect;
		item.localPosition = rect.position;
		item.sizeDelta = rect.size;
	}

	protected void MovePos(ref Vector2 pos, Vector2 size)
	{
		switch (layoutType)
		{
		case ItemLayoutType.Vertical:
			pos.y -= size.y;
			pos.y -= spacing.y;
			break;
		case ItemLayoutType.Horizontal:
			pos.x += size.x;
			pos.x += spacing.x;
			break;
		case ItemLayoutType.VerticalThenHorizontal:
			pos.y -= size.y;
			pos.y -= spacing.y;
			if (pos.y - size.y < _endPos.y)
			{
				pos.y = 0f - top + _offset.y;
				pos.x += size.x;
				pos.x += spacing.x;
			}
			break;
		case ItemLayoutType.HorizontalThenVertical:
			pos.x += size.x;
			pos.x += spacing.x;
			if (pos.x + size.x > _endPos.x)
			{
				pos.x = left + _offset.x;
				pos.y -= size.y;
				pos.y -= spacing.y;
			}
			break;
		case (ItemLayoutType)3:
			break;
		}
	}

	private void RecycleOldItem(AUILoopCell cell)
	{
		RecycleCell(cell);
	}

	protected virtual void OnGetItemForDataIndex(AUILoopCell cell, int index, bool playUpdateAnim = true)
	{
		SetDataForItemAtIndex(cell, index, playUpdateAnim);
		cell.transform.SetParent(content, worldPositionStays: false);
	}

	protected virtual void InternalScrollTo(int index, bool playAni = false)
	{
		int num = (int)(layoutType & ItemLayoutType.Vertical);
		if (_dataList.Count <= 0)
		{
			if (num == 1)
			{
				scrollView.verticalNormalizedPosition = 0f;
			}
			else
			{
				scrollView.horizontalNormalizedPosition = 0f;
			}
			return;
		}
		index = Mathf.Clamp(index, 0, _dataList.Count - 1);
		targetIndex = index;
		if (managedItems.Count == 0)
		{
			delayScroll = true;
			return;
		}
		if (targetIndex >= managedItems.Count)
		{
			delayScroll = true;
			index = managedItems.Count - 1;
		}
		EnsureItemRect(index);
		Rect rect = managedItems.get_Item(index).rect;
		if (num == 1)
		{
			if (!(content.sizeDelta.y <= refRect.height))
			{
				float value = 1f - (0f - rect.yMax) / (content.sizeDelta.y - refRect.height);
				value = Mathf.Clamp01(value);
				if (playAni)
				{
					PlayMoveAniCo(1, scrollView.verticalNormalizedPosition, value);
				}
				else
				{
					scrollView.verticalNormalizedPosition = value;
				}
			}
		}
		else if (!(content.sizeDelta.x <= refRect.width))
		{
			float value2 = rect.xMin / (content.sizeDelta.x - refRect.width + left);
			value2 = Mathf.Clamp01(value2);
			if (playAni)
			{
				PlayMoveAniCo(0, scrollView.horizontalNormalizedPosition, value2);
			}
			else
			{
				scrollView.horizontalNormalizedPosition = value2;
			}
		}
	}

	protected virtual void InternalScrollToCenter(int index, bool playAni = false)
	{
		if (dataCount == 0)
		{
			return;
		}
		index = Mathf.Clamp(index, 0, dataCount - 1);
		EnsureItemRect(index);
		Rect rect = managedItems.get_Item(index).rect;
		if ((layoutType & ItemLayoutType.Vertical) == ItemLayoutType.Vertical)
		{
			if (!(content.sizeDelta.y <= refRect.height))
			{
				float num = 0f;
				if (rect.center.y != refRect.height / 2f)
				{
					num = 1f - (0f - rect.center.y - refRect.height / 2f) / (content.sizeDelta.y - refRect.height);
					num = Mathf.Clamp01(num);
				}
				if (playAni)
				{
					PlayMoveAniCo(1, scrollView.verticalNormalizedPosition, num);
				}
				else
				{
					scrollView.verticalNormalizedPosition = num;
				}
			}
		}
		else if (!(content.sizeDelta.x <= refRect.width))
		{
			float num2 = 0f;
			if (rect.center.x != refRect.width / 2f)
			{
				num2 = (rect.center.x - refRect.width / 2f) / (content.sizeDelta.x - refRect.width);
				num2 = Mathf.Clamp01(num2);
			}
			if (playAni)
			{
				PlayMoveAniCo(0, scrollView.horizontalNormalizedPosition, num2);
			}
			else
			{
				scrollView.horizontalNormalizedPosition = num2;
			}
		}
	}

	protected virtual void InternalScrollToCenterWithEasingAni(int index, float time)
	{
		if (dataCount == 0)
		{
			return;
		}
		index = Mathf.Clamp(index, 0, dataCount - 1);
		EnsureItemRect(index);
		Rect rect = managedItems.get_Item(index).rect;
		if ((layoutType & ItemLayoutType.Vertical) == ItemLayoutType.Vertical)
		{
			if (!(content.sizeDelta.y <= refRect.height))
			{
				float end = 0f;
				if (rect.center.y != refRect.height / 2f)
				{
					end = 1f - (0f - rect.center.y - refRect.height / 2f) / (content.sizeDelta.y - refRect.height);
					end = Mathf.Clamp01(end);
				}
				PlayMoveEasingAniCo(1, scrollView.verticalNormalizedPosition, end, time);
			}
		}
		else if (!(content.sizeDelta.x <= refRect.width))
		{
			float end2 = 0f;
			if (rect.center.x != refRect.width / 2f)
			{
				end2 = (rect.center.x - refRect.width / 2f) / (content.sizeDelta.x - refRect.width);
				end2 = Mathf.Clamp01(end2);
			}
			PlayMoveEasingAniCo(0, scrollView.horizontalNormalizedPosition, end2, time);
		}
	}

	protected static Vector2 GetLeftTop(Rect rect)
	{
		Vector2 position = rect.position;
		position.y += rect.size.y;
		return position;
	}

	protected static Rect CreateWithLeftTopAndSize(Vector2 leftTop, Vector2 size)
	{
		return new Rect(leftTop - new Vector2(0f, size.y), size);
	}

	private void OnBeginDrag()
	{
		_isDrag = true;
		StopMoveAniCo();
		onBeginDrag?.Invoke();
	}

	private void OnEndDrag()
	{
		_isDrag = false;
		onEndDrag?.Invoke();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (willUpdateData != 0)
		{
			StartCoroutine(DelayUpdateData());
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		ClearTimer();
		StopMoveAniCo();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Close();
		ClearTimer();
		StopMoveAniCo();
		for (int i = 0; i < managedItems.Count; i++)
		{
			if (managedItems.get_Item(i).loopCell != null)
			{
				managedItems.get_Item(i).loopCell.ReleaseCell();
			}
		}
		managedItems.Clear();
		if (_cellStack != null)
		{
			while (_cellStack.Count > 0)
			{
				_cellStack.Pop().ReleaseCell();
			}
		}
		_cellStack = null;
		if (_poolNode != null)
		{
			UnityEngine.Object.Destroy(_poolNode);
			_poolNode = null;
		}
	}

	private void InitPool()
	{
		if (!(_poolNode == null))
		{
			return;
		}
		Transform transform = base.transform.Find("POOL");
		if (transform != null)
		{
			_poolNode = transform;
			foreach (Transform item in _poolNode)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		else
		{
			GameObject gameObject = new GameObject("POOL");
			_poolNode = gameObject.transform;
			_poolNode.SetParent(base.transform, worldPositionStays: false);
			CanvasGroup canvasGroup = _poolNode.gameObject.AddComponent<CanvasGroup>();
			canvasGroup.alpha = 0f;
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
		}
		_cellStack = new Stack<AUILoopCell>();
		itemTemplate.pivot = new Vector2(0f, 0f);
		itemTemplate.gameObject.SetActive(value: false);
	}

	private AUILoopCell GetCell()
	{
		AUILoopCell aUILoopCell;
		if (_cellStack.Count == 0)
		{
			aUILoopCell = CreateCell();
			if (this is ISelectScrollHandler)
			{
				aUILoopCell.InitCell(this as ISelectScrollHandler);
			}
			else
			{
				aUILoopCell.InitCell(null);
			}
		}
		else
		{
			aUILoopCell = _cellStack.Pop();
		}
		aUILoopCell.transform.SetParent(content, worldPositionStays: false);
		aUILoopCell.gameObject.SetActive(value: true);
		return aUILoopCell;
	}

	private void RecycleCell(AUILoopCell cell)
	{
		cell.RecycleCell();
		cell.transform.SetParent(_poolNode, worldPositionStays: false);
		_cellStack.Push(cell);
	}

	protected virtual AUILoopCell CreateCell()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(itemTemplate.gameObject);
		AUILoopCell aUILoopCell = gameObject.GetComponent<AUILoopCell>();
		if (aUILoopCell == null)
		{
			aUILoopCell = gameObject.AddComponent<UILoopCell>();
		}
		return aUILoopCell;
	}

	protected virtual void UpdateCriticalItems()
	{
		if (willUpdateData != 0)
		{
			return;
		}
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = CriticalItemType.UpToHide; i <= CriticalItemType.DownToShow; i++)
			{
				flag = ((i > CriticalItemType.DownToHide) ? (flag || CheckAndShowItem(i)) : (flag || CheckAndHideItem(i)));
			}
		}
	}

	protected bool CheckAndHideItem(int criticalItemType)
	{
		AUILoopCell criticalItem = GetCriticalItem(criticalItemType);
		int num = criticalItemIndex[criticalItemType];
		if (criticalItem != null && !ShouldItemSeenAtIndex(num))
		{
			RecycleOldItem(criticalItem);
			managedItems.get_Item(num).loopCell = null;
			if (criticalItemType == CriticalItemType.UpToHide)
			{
				criticalItemIndex[criticalItemType + 2] = Mathf.Max(num, criticalItemIndex[criticalItemType + 2]);
				criticalItemIndex[criticalItemType]++;
			}
			else
			{
				criticalItemIndex[criticalItemType + 2] = Mathf.Min(num, criticalItemIndex[criticalItemType + 2]);
				criticalItemIndex[criticalItemType]--;
			}
			criticalItemIndex[criticalItemType] = Mathf.Clamp(criticalItemIndex[criticalItemType], 0, dataCount - 1);
			if (criticalItemIndex[CriticalItemType.UpToHide] >= criticalItemIndex[CriticalItemType.DownToHide])
			{
				ResetCriticalItems();
				return false;
			}
			return true;
		}
		return false;
	}

	protected bool CheckAndShowItem(int criticalItemType)
	{
		AUILoopCell criticalItem = GetCriticalItem(criticalItemType);
		int num = criticalItemIndex[criticalItemType];
		if (managedItems.Count > num && criticalItem == null && ShouldItemSeenAtIndex(num))
		{
			AUILoopCell newItem = GetNewItem(num);
			OnGetItemForDataIndex(newItem, num);
			managedItems.get_Item(num).loopCell = newItem;
			if (criticalItemType == CriticalItemType.UpToShow)
			{
				criticalItemIndex[criticalItemType - 2] = Mathf.Min(num, criticalItemIndex[criticalItemType - 2]);
				criticalItemIndex[criticalItemType]--;
			}
			else
			{
				criticalItemIndex[criticalItemType - 2] = Mathf.Max(num, criticalItemIndex[criticalItemType - 2]);
				criticalItemIndex[criticalItemType]++;
			}
			criticalItemIndex[criticalItemType] = Mathf.Clamp(criticalItemIndex[criticalItemType], 0, dataCount - 1);
			if (criticalItemIndex[CriticalItemType.UpToShow] >= criticalItemIndex[CriticalItemType.DownToShow])
			{
				ResetCriticalItems();
				return false;
			}
			return true;
		}
		return false;
	}

	private AUILoopCell GetCriticalItem(int type)
	{
		int num = criticalItemIndex[type];
		if (num >= 0 && num < dataCount)
		{
			return managedItems.get_Item(num).loopCell;
		}
		return null;
	}

	private void PlayMoveAniCo(int dir, float start, float end, int speed = 3)
	{
		StopMoveAniCo();
		moveTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(PlayMoveAni(dir, start, end, speed));
	}

	private void StopMoveAniCo()
	{
		if (moveTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(moveTimerId);
			moveTimerId = 0u;
		}
	}

	private void PlayMoveEasingAniCo(int dir, float start, float end, float time)
	{
		StopMoveEasingAniCo();
		moveTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(PlayUniformDecelerationAniExact(dir, start, end, time));
	}

	private void StopMoveEasingAniCo()
	{
		if (moveTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(moveTimerId);
			moveTimerId = 0u;
		}
	}

	public IEnumerator PlayUniformDecelerationAniExact(int dir, float start, float end, float totalTime)
	{
		float num = (end - start) / totalTime;
		float initialSpeed = 2f * num;
		float acceleration = (0f - initialSpeed) / totalTime;
		float elapsedTime = 0f;
		while (elapsedTime < totalTime)
		{
			elapsedTime += Time.deltaTime;
			float num2 = Mathf.Min(elapsedTime, totalTime);
			float num3 = initialSpeed * num2 + 0.5f * acceleration * num2 * num2;
			float num4 = start + num3;
			if (dir == 1)
			{
				scrollView.verticalNormalizedPosition = num4;
			}
			else
			{
				scrollView.horizontalNormalizedPosition = num4;
			}
			yield return null;
		}
		if (dir == 1)
		{
			scrollView.verticalNormalizedPosition = end;
		}
		else
		{
			scrollView.horizontalNormalizedPosition = end;
		}
	}

	private IEnumerator PlayMoveAni(int dir, float start, float end, int speed = 1)
	{
		float duration = 1f / (float)speed;
		float elapsedTime = 0f;
		while (elapsedTime < duration)
		{
			float t = elapsedTime / duration;
			float num = Mathf.Lerp(start, end, SmoothStep(t));
			if (dir == 1)
			{
				scrollView.verticalNormalizedPosition = num;
			}
			else
			{
				scrollView.horizontalNormalizedPosition = num;
			}
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		if (dir == 1)
		{
			scrollView.verticalNormalizedPosition = end;
		}
		else
		{
			scrollView.horizontalNormalizedPosition = end;
		}
		StopMoveAniCo();
	}

	private float SmoothStep(float t)
	{
		return t * t * (3f - 2f * t);
	}

	public int GetCriticalItemIndex(int type)
	{
		return criticalItemIndex[type];
	}

	public void ForceResetAllCellTransform()
	{
		foreach (ScrollItemWithRect managedItem in managedItems)
		{
			managedItem.rectDirty = true;
		}
	}

	public bool CanItemSeen(int index)
	{
		return ShouldItemSeenAtIndex(index);
	}

	private void Warning(string funName, string str)
	{
		if (Application.isPlaying)
		{
			CSnapLogInstance.Warning("<color=yellow><b>##### " + gameObject.name + " " + funName + " : " + str + "</b></color>");
		}
		else
		{
			UnityEngine.Debug.LogWarning("<color=yellow><b>##### " + gameObject.name + " " + funName + " : " + str + "</b></color>");
		}
	}

	[Conditional("UIScrollView_Debug")]
	private void Debug(string funName, string str)
	{
		if (!Application.isPlaying)
		{
			UnityEngine.Debug.Log("<color=yellow><b>##### " + gameObject.name + " " + funName + " : " + str + "</b></color>");
		}
	}
}
