using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[RequireComponent(typeof(RectTransform))]
public class LAdaptiveSelectionGroup : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	[SerializeField]
	private bool autoCollectChildItems = true;

	[SerializeField]
	private int defaultSelectedIndex;

	[SerializeField]
	private bool selectDefaultOnEnable = true;

	[SerializeField]
	private bool limitVisibleItemCount = true;

	[SerializeField]
	private int maxVisibleItemCount = 5;

	[SerializeField]
	private float viewportPadding;

	[SerializeField]
	private float scrollBoundaryInset;

	[SerializeField]
	private float spacing = 20f;

	[SerializeField]
	private bool enableSwipe = true;

	[SerializeField]
	private bool centerSelectedItem = true;

	[SerializeField]
	private bool enableInertia = true;

	[SerializeField]
	private ScrollRect.MovementType movementType = ScrollRect.MovementType.Elastic;

	[SerializeField]
	private float elasticity = 0.1f;

	[SerializeField]
	private float decelerationRate = 0.135f;

	[SerializeField]
	private float minInertiaVelocity = 20f;

	[SerializeField]
	private float snapSpeed = 10f;

	[SerializeField]
	private List<LAdaptiveSelectionItem> items = new List<LAdaptiveSelectionItem>();

	private RectTransform rectTransform;

	private LAdaptiveSelectionItem selectedItem;

	private bool layoutDirty = true;

	private bool isDragging;

	private bool isInertiaScrolling;

	private bool suppressClick;

	private bool canScroll;

	private float dragOffsetX;

	private float targetDragOffsetX;

	private float minDragOffsetX;

	private float maxDragOffsetX;

	private float contentWidth;

	private float externalLayoutOffsetX;

	private float targetExternalLayoutOffsetX;

	private float originalViewportWidth = -1f;

	private float swipeVelocityX;

	private bool isSnappingToSelected;

	private bool isSnappingToExternalLayoutOffset;

	private Vector2 dragStartLocalCursor;

	private float dragStartOffsetX;

	private int pendingScrollToIndex = -1;

	private bool pendingScrollImmediate;

	private Action<int> onSelectedIndexChanged;

	public float OriginalViewportWidth
	{
		get
		{
			return originalViewportWidth;
		}
		set
		{
			originalViewportWidth = value;
		}
	}

	public bool CenterSelectedItem
	{
		get
		{
			return centerSelectedItem;
		}
		set
		{
			centerSelectedItem = value;
		}
	}

	public float ExternalLayoutOffsetX => externalLayoutOffsetX;

	public float HorizontalNormalizedPosition
	{
		get
		{
			if (!canScroll || Mathf.Approximately(maxDragOffsetX, minDragOffsetX))
			{
				return 0f;
			}
			return Mathf.InverseLerp(maxDragOffsetX, minDragOffsetX, dragOffsetX);
		}
		set
		{
			SetHorizontalNormalizedPosition(value);
		}
	}

	private void Awake()
	{
		rectTransform = GetComponent<RectTransform>();
		originalViewportWidth = rectTransform.rect.width;
		InitializeRectTransform();
	}

	private void OnEnable()
	{
		CacheOriginalViewportWidthIfNeeded();
		if (autoCollectChildItems)
		{
			RefreshItems();
		}
		if (selectDefaultOnEnable)
		{
			SelectIndex(defaultSelectedIndex, immediate: true);
		}
		MarkLayoutDirty();
	}

	private void LateUpdate()
	{
		if (!isDragging)
		{
			UpdateScrollMovement();
		}
		if (!isDragging && !isInertiaScrolling && isSnappingToSelected)
		{
			UpdateSnapToSelected();
		}
		else if (!centerSelectedItem && !isDragging && !isInertiaScrolling)
		{
			targetDragOffsetX = dragOffsetX;
		}
		if (!isDragging && isSnappingToExternalLayoutOffset)
		{
			UpdateExternalLayoutOffset();
		}
		if (layoutDirty || HasAnimatingItems() || !Mathf.Approximately(dragOffsetX, targetDragOffsetX) || !Mathf.Approximately(externalLayoutOffsetX, targetExternalLayoutOffsetX) || isInertiaScrolling)
		{
			UpdateLayout();
		}
	}

	public void RefreshItems()
	{
		items.Clear();
		for (int i = 0; i < transform.childCount; i++)
		{
			if (transform.GetChild(i).TryGetComponent<LAdaptiveSelectionItem>(out var component))
			{
				AddItemInternal(component);
			}
		}
		MarkLayoutDirty();
	}

	public void RegisterItem(LAdaptiveSelectionItem item)
	{
		if (!(item == null))
		{
			AddItemInternal(item);
		}
	}

	public void RegisterOnSelectedIndexChanged(Action<int> callback)
	{
		onSelectedIndexChanged = (Action<int>)Delegate.Combine(onSelectedIndexChanged, callback);
	}

	public void UnregisterOnSelectedIndexChanged(Action<int> callback)
	{
		onSelectedIndexChanged = (Action<int>)Delegate.Remove(onSelectedIndexChanged, callback);
	}

	public void UnregisterItem(LAdaptiveSelectionItem item)
	{
		if (!(item == null))
		{
			items.Remove(item);
			if (selectedItem == item)
			{
				selectedItem = null;
			}
			MarkLayoutDirty();
		}
	}

	public void SelectItem(LAdaptiveSelectionItem item, bool immediate = false)
	{
		if (!(item == null))
		{
			if (!items.Contains(item))
			{
				AddItemInternal(item);
			}
			bool flag = selectedItem != item;
			selectedItem = item;
			for (int i = 0; i < items.Count; i++)
			{
				items.get_Item(i).SetSelected(items.get_Item(i) == selectedItem, immediate);
			}
			if (centerSelectedItem)
			{
				float itemBaseCenterX = GetItemBaseCenterX(item);
				UpdateSnapTargetForSelectedItem(itemBaseCenterX, immediate);
			}
			if (flag)
			{
				onSelectedIndexChanged?.Invoke(items.IndexOf(selectedItem));
			}
			MarkLayoutDirty();
		}
	}

	public void SelectIndex(int index, bool immediate = false)
	{
		if (items.Count != 0 && index >= 0 && index < items.Count)
		{
			SelectItem(items.get_Item(index), immediate);
		}
	}

	public void ScrollItemToStart(int index, bool immediate = false)
	{
		if (index >= 0 && index < items.Count)
		{
			pendingScrollToIndex = index;
			pendingScrollImmediate = immediate;
			MarkLayoutDirty();
		}
	}

	public void ScrollItemToEnd(int index, bool immediate = false)
	{
		if (index >= 0 && index < items.Count)
		{
			int index2 = Mathf.Max(0, index - maxVisibleItemCount + 1);
			ScrollItemToStart(index2, immediate);
		}
	}

	public void SetExternalLayoutOffsetX(float offsetX, bool immediate = false)
	{
		targetExternalLayoutOffsetX = offsetX;
		isSnappingToExternalLayoutOffset = !immediate;
		if (immediate)
		{
			externalLayoutOffsetX = targetExternalLayoutOffsetX;
			isSnappingToExternalLayoutOffset = false;
		}
		MarkLayoutDirty();
	}

	public void ResetExternalLayoutOffsetX(bool immediate = false)
	{
		SetExternalLayoutOffsetX(0f, immediate);
	}

	private void AddItemInternal(LAdaptiveSelectionItem item)
	{
		if (!items.Contains(item))
		{
			items.Add(item);
			item.BindGroup(this);
			MarkLayoutDirty();
		}
	}

	public void MarkLayoutDirty()
	{
		layoutDirty = true;
	}

	public bool ShouldIgnoreItemClick()
	{
		return suppressClick;
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (enableSwipe && canScroll)
		{
			isDragging = true;
			isInertiaScrolling = false;
			isSnappingToSelected = false;
			swipeVelocityX = 0f;
			suppressClick = false;
			if (!Mathf.Approximately(externalLayoutOffsetX, 0f))
			{
				dragOffsetX += externalLayoutOffsetX;
				targetDragOffsetX = dragOffsetX;
			}
			ResetExternalLayoutOffsetX(immediate: true);
			dragStartOffsetX = dragOffsetX;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out dragStartLocalCursor);
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (enableSwipe && canScroll)
		{
			if (Mathf.Abs(eventData.delta.x) > 0.1f)
			{
				suppressClick = true;
			}
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out var localPoint))
			{
				float num = Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
				float position = dragStartOffsetX + localPoint.x - dragStartLocalCursor.x;
				position = ApplyMovementType(position);
				swipeVelocityX = (position - dragOffsetX) / num;
				dragOffsetX = position;
				targetDragOffsetX = dragOffsetX;
				layoutDirty = true;
			}
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (enableSwipe && canScroll)
		{
			isDragging = false;
			targetDragOffsetX = dragOffsetX;
			if (movementType == ScrollRect.MovementType.Elastic && Mathf.Abs(CalculateOffset(dragOffsetX)) > 0.01f)
			{
				swipeVelocityX = 0f;
				isInertiaScrolling = true;
			}
			else
			{
				isInertiaScrolling = enableInertia && Mathf.Abs(swipeVelocityX) > minInertiaVelocity;
			}
			suppressClick = false;
		}
	}

	private void InitializeRectTransform()
	{
		rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
		rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
		rectTransform.pivot = new Vector2(0.5f, 0.5f);
	}

	private void CacheOriginalViewportWidthIfNeeded()
	{
		if (originalViewportWidth <= 0f)
		{
			originalViewportWidth = rectTransform.rect.width;
		}
	}

	private bool HasAnimatingItems()
	{
		for (int i = 0; i < items.Count; i++)
		{
			if (items.get_Item(i) != null && items.get_Item(i).IsAnimating)
			{
				return true;
			}
		}
		return false;
	}

	private void UpdateLayout()
	{
		if (rectTransform == null)
		{
			return;
		}
		float num = 0f;
		int num2 = 0;
		for (int i = 0; i < items.Count; i++)
		{
			if (!(items.get_Item(i) == null) && items.get_Item(i).isActiveAndEnabled)
			{
				num += items.get_Item(i).CurrentWidth;
				num2++;
			}
		}
		if (num2 <= 0)
		{
			layoutDirty = false;
			return;
		}
		UpdateViewportWidth(num2);
		num = (contentWidth = num + spacing * (float)(num2 - 1));
		UpdateDragBounds();
		if (pendingScrollToIndex >= 0)
		{
			float num3 = 0f;
			for (int j = 0; j < pendingScrollToIndex && j < items.Count; j++)
			{
				if (!(items.get_Item(j) == null) && items.get_Item(j).isActiveAndEnabled)
				{
					num3 += items.get_Item(j).CurrentWidth + spacing;
				}
			}
			targetDragOffsetX = Mathf.Clamp(maxDragOffsetX - num3, minDragOffsetX, maxDragOffsetX);
			if (pendingScrollImmediate)
			{
				dragOffsetX = targetDragOffsetX;
			}
			pendingScrollToIndex = -1;
		}
		if (!isDragging && movementType == ScrollRect.MovementType.Clamped)
		{
			dragOffsetX = Mathf.Clamp(dragOffsetX, minDragOffsetX, maxDragOffsetX);
			targetDragOffsetX = Mathf.Clamp(targetDragOffsetX, minDragOffsetX, maxDragOffsetX);
		}
		float num4 = (0f - num) * 0.5f;
		for (int k = 0; k < items.Count; k++)
		{
			LAdaptiveSelectionItem lAdaptiveSelectionItem = items.get_Item(k);
			if (!(lAdaptiveSelectionItem == null) && lAdaptiveSelectionItem.isActiveAndEnabled)
			{
				float currentWidth = lAdaptiveSelectionItem.CurrentWidth;
				float currentHeight = lAdaptiveSelectionItem.CurrentHeight;
				float x = num4 + currentWidth * 0.5f + dragOffsetX + externalLayoutOffsetX;
				lAdaptiveSelectionItem.SetLayoutPosition(new Vector2(x, 0f));
				lAdaptiveSelectionItem.SetLayoutSize(currentWidth, currentHeight);
				num4 += currentWidth + spacing;
			}
		}
		layoutDirty = false;
	}

	public void SetMaxVisibleItemCount(int count)
	{
		maxVisibleItemCount = count;
	}

	private void UpdateViewportWidth(int validItemCount)
	{
		if (!limitVisibleItemCount)
		{
			if (originalViewportWidth > 0f)
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, originalViewportWidth);
			}
			return;
		}
		int num = Mathf.Clamp(maxVisibleItemCount, 1, validItemCount);
		float num2 = viewportPadding * 2f;
		int num3 = 0;
		for (int i = 0; i < items.Count; i++)
		{
			if (num3 >= num)
			{
				break;
			}
			LAdaptiveSelectionItem lAdaptiveSelectionItem = items.get_Item(i);
			if (!(lAdaptiveSelectionItem == null) && lAdaptiveSelectionItem.isActiveAndEnabled)
			{
				num2 += lAdaptiveSelectionItem.GetNormalWidthForViewport();
				num3++;
			}
		}
		if (num3 > 1)
		{
			num2 += spacing * (float)(num3 - 1);
		}
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num2);
	}

	private void UpdateDragBounds()
	{
		float num = Mathf.Max(0f, rectTransform.rect.width - viewportPadding * 2f);
		float num2 = Mathf.Max(0f, (contentWidth - num) * 0.5f - scrollBoundaryInset);
		canScroll = num2 > 0.01f;
		minDragOffsetX = 0f - num2;
		maxDragOffsetX = num2;
		if (!canScroll)
		{
			dragOffsetX = 0f;
			targetDragOffsetX = 0f;
			swipeVelocityX = 0f;
			isInertiaScrolling = false;
			isSnappingToSelected = false;
		}
	}

	private void UpdateScrollMovement()
	{
		if (!canScroll)
		{
			isInertiaScrolling = false;
			swipeVelocityX = 0f;
			return;
		}
		float num = Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
		float num2 = CalculateOffset(dragOffsetX);
		if (movementType == ScrollRect.MovementType.Elastic && Mathf.Abs(num2) > 0.01f)
		{
			float target = dragOffsetX + num2;
			dragOffsetX = Mathf.SmoothDamp(dragOffsetX, target, ref swipeVelocityX, elasticity, float.PositiveInfinity, num);
			targetDragOffsetX = dragOffsetX;
			isInertiaScrolling = true;
			layoutDirty = true;
		}
		else if (enableInertia && Mathf.Abs(swipeVelocityX) > minInertiaVelocity)
		{
			swipeVelocityX *= Mathf.Pow(decelerationRate, num);
			dragOffsetX += swipeVelocityX * num;
			if (movementType == ScrollRect.MovementType.Clamped)
			{
				dragOffsetX += CalculateOffset(dragOffsetX);
			}
			targetDragOffsetX = dragOffsetX;
			isInertiaScrolling = true;
			layoutDirty = true;
		}
		else
		{
			swipeVelocityX = 0f;
			isInertiaScrolling = false;
		}
	}

	private void UpdateSnapToSelected()
	{
		dragOffsetX = Mathf.Lerp(dragOffsetX, targetDragOffsetX, snapSpeed * Time.unscaledDeltaTime);
		if (Mathf.Abs(dragOffsetX - targetDragOffsetX) < 0.01f)
		{
			dragOffsetX = targetDragOffsetX;
			isSnappingToSelected = false;
		}
		layoutDirty = true;
	}

	private void UpdateExternalLayoutOffset()
	{
		externalLayoutOffsetX = Mathf.Lerp(externalLayoutOffsetX, targetExternalLayoutOffsetX, snapSpeed * Time.unscaledDeltaTime);
		if (Mathf.Abs(externalLayoutOffsetX - targetExternalLayoutOffsetX) < 0.01f)
		{
			externalLayoutOffsetX = targetExternalLayoutOffsetX;
			isSnappingToExternalLayoutOffset = false;
		}
		layoutDirty = true;
	}

	private float ApplyMovementType(float position)
	{
		if (movementType == ScrollRect.MovementType.Unrestricted)
		{
			return position;
		}
		float num = CalculateOffset(position);
		if (Mathf.Approximately(num, 0f))
		{
			return position;
		}
		if (movementType == ScrollRect.MovementType.Clamped)
		{
			return position + num;
		}
		return position + RubberDelta(num, GetViewportWidth());
	}

	private float CalculateOffset(float position)
	{
		if (movementType == ScrollRect.MovementType.Unrestricted)
		{
			return 0f;
		}
		if (position < minDragOffsetX)
		{
			return minDragOffsetX - position;
		}
		if (position > maxDragOffsetX)
		{
			return maxDragOffsetX - position;
		}
		return 0f;
	}

	private float GetViewportWidth()
	{
		return Mathf.Max(0f, rectTransform.rect.width - viewportPadding * 2f);
	}

	private static float RubberDelta(float overStretching, float viewSize)
	{
		if (viewSize <= 0f)
		{
			return 0f;
		}
		return (1f - 1f / (Mathf.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize * Mathf.Sign(overStretching);
	}

	private void SnapToClosestItem()
	{
		LAdaptiveSelectionItem closestItemToCenter = GetClosestItemToCenter();
		if (closestItemToCenter == null)
		{
			suppressClick = false;
			return;
		}
		SelectItem(closestItemToCenter);
		suppressClick = false;
	}

	private LAdaptiveSelectionItem GetClosestItemToCenter()
	{
		LAdaptiveSelectionItem result = null;
		float num = float.MaxValue;
		for (int i = 0; i < items.Count; i++)
		{
			LAdaptiveSelectionItem lAdaptiveSelectionItem = items.get_Item(i);
			if (!(lAdaptiveSelectionItem == null) && lAdaptiveSelectionItem.isActiveAndEnabled)
			{
				float num2 = Mathf.Abs(GetItemBaseCenterX(lAdaptiveSelectionItem) + dragOffsetX);
				if (num2 < num)
				{
					num = num2;
					result = lAdaptiveSelectionItem;
				}
			}
		}
		return result;
	}

	private float GetItemBaseCenterX(LAdaptiveSelectionItem targetItem, LAdaptiveSelectionItem selectedItemInLayout = null)
	{
		if (selectedItemInLayout == null)
		{
			selectedItemInLayout = targetItem;
		}
		float num = 0f;
		int num2 = 0;
		for (int i = 0; i < items.Count; i++)
		{
			LAdaptiveSelectionItem lAdaptiveSelectionItem = items.get_Item(i);
			if (!(lAdaptiveSelectionItem == null) && lAdaptiveSelectionItem.isActiveAndEnabled)
			{
				num += lAdaptiveSelectionItem.GetTargetWidthForLayout(lAdaptiveSelectionItem == selectedItemInLayout);
				num2++;
			}
		}
		if (num2 <= 0)
		{
			return 0f;
		}
		num += spacing * (float)(num2 - 1);
		float num3 = (0f - num) * 0.5f;
		for (int j = 0; j < items.Count; j++)
		{
			LAdaptiveSelectionItem lAdaptiveSelectionItem2 = items.get_Item(j);
			if (!(lAdaptiveSelectionItem2 == null) && lAdaptiveSelectionItem2.isActiveAndEnabled)
			{
				float targetWidthForLayout = lAdaptiveSelectionItem2.GetTargetWidthForLayout(lAdaptiveSelectionItem2 == selectedItemInLayout);
				float result = num3 + targetWidthForLayout * 0.5f;
				if (lAdaptiveSelectionItem2 == targetItem)
				{
					return result;
				}
				num3 += targetWidthForLayout + spacing;
			}
		}
		return 0f;
	}

	private void UpdateSnapTargetForSelectedItem(float selectedItemBaseCenterX, bool immediate)
	{
		float value = 0f - selectedItemBaseCenterX;
		targetDragOffsetX = Mathf.Clamp(value, minDragOffsetX, maxDragOffsetX);
		isSnappingToSelected = !immediate;
		if (immediate)
		{
			dragOffsetX = targetDragOffsetX;
			isSnappingToSelected = false;
		}
	}

	private void EnsureLayoutCalculated()
	{
		if (rectTransform == null)
		{
			rectTransform = GetComponent<RectTransform>();
		}
		CacheOriginalViewportWidthIfNeeded();
		float num = 0f;
		int num2 = 0;
		for (int i = 0; i < items.Count; i++)
		{
			if (!(items.get_Item(i) == null) && items.get_Item(i).isActiveAndEnabled)
			{
				num += items.get_Item(i).CurrentWidth;
				num2++;
			}
		}
		if (num2 <= 0)
		{
			contentWidth = 0f;
			canScroll = false;
			minDragOffsetX = 0f;
			maxDragOffsetX = 0f;
		}
		else
		{
			UpdateViewportWidth(num2);
			num += spacing * (float)(num2 - 1);
			contentWidth = num;
			UpdateDragBounds();
		}
	}

	private void SetHorizontalNormalizedPosition(float normalizedPosition, bool immediate = true)
	{
		normalizedPosition = Mathf.Clamp01(normalizedPosition);
		EnsureLayoutCalculated();
		if (!canScroll || Mathf.Approximately(maxDragOffsetX, minDragOffsetX))
		{
			dragOffsetX = 0f;
			targetDragOffsetX = 0f;
			isInertiaScrolling = false;
			isSnappingToSelected = false;
			MarkLayoutDirty();
			return;
		}
		float num = (targetDragOffsetX = Mathf.Lerp(maxDragOffsetX, minDragOffsetX, normalizedPosition));
		if (immediate)
		{
			dragOffsetX = num;
			isSnappingToSelected = false;
			isInertiaScrolling = false;
			swipeVelocityX = 0f;
		}
		else
		{
			isSnappingToSelected = true;
		}
		MarkLayoutDirty();
	}
}
