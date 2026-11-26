using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LScaleAwareTableView")]
public class LScaleAwareTableView : LTableView
{
	private struct LayoutItem
	{
		public int usingIndex;

		public RectTransform rect;

		public RectTransform displayRect;

		public float baseSize;

		public float naturalStart;

		public float naturalEnd;

		public float center;

		public float ratio;

		public float scale;
	}

	private static readonly Vector2 CenterAnchor = new Vector2(0.5f, 0.5f);

	private const int RootSolveSteps = 24;

	private const int MaxScaleSampleCount = 32;

	private const float LayoutEpsilon = 0.1f;

	[SerializeField]
	[Tooltip("是否让缩放参与排版后的中心Cell显示在最上层")]
	private bool m_ScaleAwareBringCenterCellToFront;

	[SerializeField]
	[Tooltip("缩放参与排版中心Cell的sortingOrder")]
	private int m_ScaleAwareCenterCellSortingOrder = 1;

	[SerializeField]
	[Tooltip("缩放参与排版普通Cell的sortingOrder")]
	private int m_ScaleAwareNormalCellSortingOrder;

	private bool m_NeedInitialSnap = true;

	private int m_InitialSnapTargetIndex;

	private readonly List<LayoutItem> m_LayoutItems = new List<LayoutItem>();

	protected override void Awake()
	{
		base.Awake();
		EnsureCenterSnapAlign();
	}

	protected override void Update()
	{
		bool flag = m_NeedReload;
		if (flag)
		{
			m_InitialSnapTargetIndex = m_ReloadParam_Offset;
		}
		base.Update();
		if (flag)
		{
			m_NeedInitialSnap = true;
		}
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		TryApplyInitialSnap();
	}

	protected override bool ShouldRefreshLegacyScaleEffect()
	{
		return false;
	}

	public override void CheckLayout()
	{
		EnsureCenterSnapAlign();
		DisableContentAutoLayout();
	}

	protected override void BeforeUpdateBounds()
	{
		base.BeforeUpdateBounds();
		RefreshLayout();
	}

	protected override bool ShouldUpdateDisplay()
	{
		return false;
	}

	protected override Vector2 AdjustOffsetBeforeScrollPhysics(Vector2 offset)
	{
		int index = (int)direction;
		Vector2 vector = velocity;
		if (Mathf.Abs(offset.get_Item(index)) <= 0.1f && Mathf.Abs(vector.get_Item(index)) <= 1f)
		{
			offset.set_Item(index, 0f);
			vector.set_Item(index, 0f);
			velocity = vector;
		}
		return offset;
	}

	protected override RectTransform GetBoundsRectForItem(int offset)
	{
		if (offset >= 0 && offset < usingCells.Count)
		{
			RectTransform rectTransform = usingCells.get_Item(offset).content;
			if (rectTransform != null)
			{
				return rectTransform;
			}
		}
		return base.GetBoundsRectForItem(offset);
	}

	protected override float GetCenterSnapBoundsExpandSize(float viewSize, float itemSize)
	{
		if (!TryGetSnapIndexRange(out var minIndex, out var maxIndex) || content == null)
		{
			return 0f;
		}
		float num = content.rect.size.get_Item((int)direction);
		float num2 = viewSize * 0.5f;
		float a = 0f;
		float b = 0f;
		if (itemTypeStart <= minIndex && itemTypeEnd > minIndex)
		{
			float naturalCenterByLoadedIndex = GetNaturalCenterByLoadedIndex(minIndex);
			a = Mathf.Max(0f, num2 - naturalCenterByLoadedIndex);
		}
		if (itemTypeStart <= maxIndex && itemTypeEnd > maxIndex && itemTypeEnd >= totalCount)
		{
			float naturalCenterByLoadedIndex2 = GetNaturalCenterByLoadedIndex(maxIndex);
			b = Mathf.Max(0f, num2 - (num - naturalCenterByLoadedIndex2));
		}
		return Mathf.Max(a, b) * 2f;
	}

	protected override bool ApplyCustomRefreshContentSize(int axis)
	{
		if (content == null)
		{
			return false;
		}
		float loadedCellsContentSize = GetLoadedCellsContentSize();
		if (Mathf.Abs(content.rect.size.get_Item(axis) - loadedCellsContentSize) <= 0.01f)
		{
			return true;
		}
		RectTransform.Axis axis2 = ((axis != 0) ? RectTransform.Axis.Vertical : RectTransform.Axis.Horizontal);
		content.SetSizeWithCurrentAnchors(axis2, loadedCellsContentSize);
		return true;
	}

	protected override float GetExtraFillSize()
	{
		bool isHorizontal = direction == Direction.Horizontal;
		float maxScale = GetMaxScale(isHorizontal);
		float minScale = GetMinScale(isHorizontal);
		float referenceSize = GetReferenceSize();
		float virtualReferenceSize = GetVirtualReferenceSize();
		float num = referenceSize * Mathf.Max(0f, maxScale - 1f) * 2f;
		float num2 = referenceSize * minScale + contentSpacing;
		float num3 = ((num2 > 0f) ? (viewRect.rect.size.get_Item((int)direction) * Mathf.Max(0f, virtualReferenceSize / num2 - 1f)) : 0f);
		return num + num3;
	}

	protected override void GetUpdateItemsThreshold(out float deleteThreshold, out float addThreshold)
	{
		float extraFillSize = GetExtraFillSize();
		deleteThreshold = threshold + extraFillSize;
		addThreshold = extraFillSize;
	}

	protected override int AdjustSnapTargetIndex(int index)
	{
		if (!TryGetSnapIndexRange(out var minIndex, out var maxIndex))
		{
			return index;
		}
		return Mathf.Clamp(index, minIndex, maxIndex);
	}

	protected override bool ShouldContinueScrollToCellAfterMove(int index, SnapAlign snapAlign, float extraOffset, bool hasExtraOffset)
	{
		BeforeUpdateBounds();
		if (TryGetOffsetToAlignIndex(index, snapAlign, out var offset, hasExtraOffset ? extraOffset : 0f))
		{
			return Mathf.Abs(offset) > 0.1f;
		}
		return false;
	}

	private void DisableContentAutoLayout()
	{
		if (!(content == null))
		{
			LayoutGroup[] components = content.GetComponents<LayoutGroup>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].enabled = false;
			}
			ContentSizeFitter component = content.GetComponent<ContentSizeFitter>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
	}

	private void EnsureCenterSnapAlign()
	{
		snapToCenter = true;
	}

	private void RefreshLayout()
	{
		if (m_usingCells.Count == 0 || viewport == null || content == null)
		{
			return;
		}
		bool flag = direction == Direction.Horizontal;
		float num = (flag ? viewport.rect.width : viewport.rect.height);
		if (num <= 0f)
		{
			return;
		}
		DisableContentAutoLayout();
		BuildLayoutItems();
		if (m_LayoutItems.Count != 0)
		{
			float viewportCenterProgress = GetViewportCenterProgress(flag);
			FillNaturalCenters();
			int anchorIndex = GetAnchorIndex(viewportCenterProgress, out var anchorPosition, out var anchorRatio);
			SolveLayout(anchorIndex, anchorPosition, anchorRatio, viewportCenterProgress, num, flag);
			int centerIndex = GetCenterIndex(viewportCenterProgress);
			ApplyLayout(flag);
			if (m_ScaleAwareBringCenterCellToFront)
			{
				RefreshCellSortingOrder(m_LayoutItems.get_Item(centerIndex).usingIndex);
			}
		}
	}

	private void BuildLayoutItems()
	{
		m_LayoutItems.Clear();
		int axis = (int)direction;
		for (int i = 0; i < m_usingCells.Count; i++)
		{
			LTableViewCell lTableViewCell = m_usingCells.get_Item(i);
			if (lTableViewCell == null)
			{
				continue;
			}
			RectTransform rectTransform = lTableViewCell.transform as RectTransform;
			if (!(rectTransform == null))
			{
				NormalizeCellRect(rectTransform);
				RectTransform displayRect = ((lTableViewCell.content != null) ? lTableViewCell.content : rectTransform);
				float baseSize = GetBaseSize(lTableViewCell, rectTransform, displayRect, axis);
				if (!(baseSize <= 0f))
				{
					LayoutItem item = new LayoutItem
					{
						usingIndex = i,
						rect = rectTransform,
						displayRect = displayRect,
						baseSize = baseSize,
						center = 0f,
						ratio = 0.5f,
						scale = 1f
					};
					m_LayoutItems.Add(item);
				}
			}
		}
	}

	private float GetBaseSize(LTableViewCell cell, RectTransform cellRect, RectTransform displayRect, int axis)
	{
		if (displayRect != cellRect)
		{
			return Mathf.Abs(displayRect.rect.size.get_Item(axis));
		}
		Vector3 localScale = cellRect.localScale;
		cellRect.localScale = new Vector3(1f, 1f, localScale.z);
		float num = Mathf.Max(0f, GetCellLayoutSize(cell) - contentSpacing);
		cellRect.localScale = localScale;
		if (num <= 0f)
		{
			num = Mathf.Abs(cellRect.rect.size.get_Item(axis));
		}
		return num;
	}

	private void NormalizeCellRect(RectTransform cellRect)
	{
		cellRect.anchorMin = CenterAnchor;
		cellRect.anchorMax = CenterAnchor;
		cellRect.pivot = CenterAnchor;
		Vector3 localPosition = cellRect.localPosition;
		if (direction == Direction.Horizontal)
		{
			localPosition.y = 0f;
		}
		else
		{
			localPosition.x = 0f;
		}
		cellRect.localPosition = localPosition;
	}

	private float GetViewportCenterProgress(bool isHorizontal)
	{
		Vector3 position = viewport.TransformPoint(viewport.rect.center);
		Vector3 vector = content.InverseTransformPoint(position);
		if (!isHorizontal)
		{
			return 0f - vector.y;
		}
		return vector.x;
	}

	private void FillNaturalCenters()
	{
		float num = GetPaddingStart();
		for (int i = 0; i < m_LayoutItems.Count; i++)
		{
			LayoutItem value = m_LayoutItems.get_Item(i);
			value.naturalStart = num;
			value.naturalEnd = num + value.baseSize;
			value.center = (value.naturalStart + value.naturalEnd) * 0.5f;
			value.scale = 1f;
			m_LayoutItems.set_Item(i, value);
			num += value.baseSize + cellSpacing;
		}
	}

	private int GetCenterIndex(float viewportCenter)
	{
		int result = 0;
		float num = float.MaxValue;
		for (int i = 0; i < m_LayoutItems.Count; i++)
		{
			float num2 = Mathf.Abs(m_LayoutItems.get_Item(i).center - viewportCenter);
			if (num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	private int GetAnchorIndex(float viewportCenter, out float anchorPosition, out float anchorRatio)
	{
		anchorPosition = viewportCenter;
		anchorRatio = 0.5f;
		int result = m_LayoutItems.Count - 1;
		for (int i = 0; i < m_LayoutItems.Count; i++)
		{
			LayoutItem layoutItem = m_LayoutItems.get_Item(i);
			if (viewportCenter < layoutItem.naturalStart)
			{
				int num = Mathf.Max(0, i - 1);
				if (i > 0 && cellSpacing > 0f)
				{
					float num2 = Mathf.Clamp01((viewportCenter - m_LayoutItems.get_Item(num).naturalEnd) / cellSpacing);
					anchorPosition = viewportCenter - num2 * cellSpacing;
					anchorRatio = 1f;
				}
				else
				{
					anchorPosition = viewportCenter;
					anchorRatio = 0f;
				}
				return num;
			}
			if (viewportCenter <= layoutItem.naturalEnd)
			{
				anchorRatio = ((layoutItem.baseSize > 0f) ? Mathf.Clamp01((viewportCenter - layoutItem.naturalStart) / layoutItem.baseSize) : 0.5f);
				return i;
			}
		}
		anchorRatio = 1f;
		return result;
	}

	private void SolveLayout(int anchorIndex, float anchorPosition, float anchorRatio, float viewportCenter, float viewSize, bool isHorizontal)
	{
		float maxScale = GetMaxScale(isHorizontal);
		float center = SolveCenterFromAnchor(anchorPosition, anchorRatio, m_LayoutItems.get_Item(anchorIndex).baseSize, viewportCenter, viewSize, isHorizontal, maxScale);
		SolveLayoutFromCenter(anchorIndex, center, viewportCenter, viewSize, isHorizontal, maxScale);
	}

	private float SolveCenterFromAnchor(float anchorPosition, float anchorRatio, float baseSize, float viewportCenter, float viewSize, bool isHorizontal, float maxScale)
	{
		float num = anchorRatio - 0.5f;
		if (Mathf.Abs(num) <= 0.001f)
		{
			return anchorPosition;
		}
		float num2 = ((num > 0f) ? (anchorPosition - baseSize * maxScale * num) : anchorPosition);
		float num3 = ((num > 0f) ? anchorPosition : (anchorPosition - baseSize * maxScale * num));
		for (int i = 0; i < 24; i++)
		{
			float num4 = (num2 + num3) * 0.5f;
			float displayRatio = GetDisplayRatio(num4, viewportCenter, viewSize, isHorizontal);
			float num5 = EvaluateScale(displayRatio, isHorizontal);
			float num6 = anchorPosition - baseSize * num5 * num;
			if (num4 < num6)
			{
				num2 = num4;
			}
			else
			{
				num3 = num4;
			}
		}
		return (num2 + num3) * 0.5f;
	}

	private void SolveLayoutFromCenter(int centerIndex, float center, float viewportCenter, float viewSize, bool isHorizontal, float maxScale)
	{
		LayoutItem value = m_LayoutItems.get_Item(centerIndex);
		value.center = center;
		value.ratio = GetDisplayRatio(value.center, viewportCenter, viewSize, isHorizontal);
		value.scale = EvaluateScale(value.ratio, isHorizontal);
		m_LayoutItems.set_Item(centerIndex, value);
		for (int i = centerIndex + 1; i < m_LayoutItems.Count; i++)
		{
			LayoutItem layoutItem = m_LayoutItems.get_Item(i - 1);
			LayoutItem value2 = m_LayoutItems.get_Item(i);
			float prevHalfSize = layoutItem.baseSize * layoutItem.scale * 0.5f;
			value2.center = SolveRightCenter(layoutItem.center, prevHalfSize, value2.baseSize, viewportCenter, viewSize, isHorizontal, maxScale);
			value2.ratio = GetDisplayRatio(value2.center, viewportCenter, viewSize, isHorizontal);
			value2.scale = EvaluateScale(value2.ratio, isHorizontal);
			m_LayoutItems.set_Item(i, value2);
		}
		for (int num = centerIndex - 1; num >= 0; num--)
		{
			LayoutItem layoutItem2 = m_LayoutItems.get_Item(num + 1);
			LayoutItem value3 = m_LayoutItems.get_Item(num);
			float nextHalfSize = layoutItem2.baseSize * layoutItem2.scale * 0.5f;
			value3.center = SolveLeftCenter(layoutItem2.center, nextHalfSize, value3.baseSize, viewportCenter, viewSize, isHorizontal, maxScale);
			value3.ratio = GetDisplayRatio(value3.center, viewportCenter, viewSize, isHorizontal);
			value3.scale = EvaluateScale(value3.ratio, isHorizontal);
			m_LayoutItems.set_Item(num, value3);
		}
	}

	private float SolveRightCenter(float prevCenter, float prevHalfSize, float baseSize, float viewportCenter, float viewSize, bool isHorizontal, float maxScale)
	{
		float leftEdge = prevCenter + prevHalfSize + cellSpacing;
		return SolveCenterFromLeftEdge(leftEdge, baseSize, viewportCenter, viewSize, isHorizontal, maxScale);
	}

	private float SolveCenterFromLeftEdge(float leftEdge, float baseSize, float viewportCenter, float viewSize, bool isHorizontal, float maxScale)
	{
		float num = leftEdge;
		float num2 = leftEdge + baseSize * maxScale * 0.5f;
		for (int i = 0; i < 24; i++)
		{
			float num3 = (num + num2) * 0.5f;
			float displayRatio = GetDisplayRatio(num3, viewportCenter, viewSize, isHorizontal);
			float num4 = EvaluateScale(displayRatio, isHorizontal);
			float num5 = leftEdge + baseSize * num4 * 0.5f;
			if (num3 < num5)
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
		}
		return (num + num2) * 0.5f;
	}

	private float SolveLeftCenter(float nextCenter, float nextHalfSize, float baseSize, float viewportCenter, float viewSize, bool isHorizontal, float maxScale)
	{
		float num = nextCenter - nextHalfSize - cellSpacing;
		float num2 = num - baseSize * maxScale * 0.5f;
		float num3 = num;
		for (int i = 0; i < 24; i++)
		{
			float num4 = (num2 + num3) * 0.5f;
			float displayRatio = GetDisplayRatio(num4, viewportCenter, viewSize, isHorizontal);
			float num5 = EvaluateScale(displayRatio, isHorizontal);
			float num6 = num - baseSize * num5 * 0.5f;
			if (num4 < num6)
			{
				num2 = num4;
			}
			else
			{
				num3 = num4;
			}
		}
		return (num2 + num3) * 0.5f;
	}

	private float GetDisplayRatio(float center, float viewportCenter, float viewSize, bool isHorizontal)
	{
		float num = (center - viewportCenter) / viewSize;
		return Mathf.Clamp01(isHorizontal ? (0.5f + num) : (0.5f - num));
	}

	private float EvaluateScale(float ratio, bool isHorizontal)
	{
		return Mathf.Max(0f, GetDisplayScale(ratio, isHorizontal));
	}

	private float GetDisplayScale(float ratio, bool isHorizontal)
	{
		if (base.displayData == null)
		{
			return 1f;
		}
		EDisplayType eDisplayType = (isHorizontal ? EDisplayType.ScaleX : EDisplayType.ScaleY);
		Vector3 displayScrollSize = GetDisplayScrollSize();
		for (int i = 0; i < base.displayData.Count; i++)
		{
			DisplayData displayData = base.displayData.get_Item(i);
			if (displayData != null && displayData.Type == eDisplayType && displayData.TryGetDisplayValue(ratio, displayScrollSize, out var value))
			{
				return value;
			}
		}
		return 1f;
	}

	private Vector3 GetDisplayScrollSize()
	{
		if (viewport == null)
		{
			return Vector3.zero;
		}
		return new Vector3(viewport.rect.width, viewport.rect.height, 0f);
	}

	private void ApplyLayout(bool isHorizontal)
	{
		Vector3 displayScrollSize = GetDisplayScrollSize();
		for (int i = 0; i < m_LayoutItems.Count; i++)
		{
			ApplyItem(isHorizontal, m_LayoutItems.get_Item(i), displayScrollSize);
		}
	}

	private void ApplyItem(bool isHorizontal, LayoutItem item, Vector3 scrollSize)
	{
		Vector3 localScale = item.rect.localScale;
		item.rect.localScale = new Vector3(1f, 1f, localScale.z);
		if (item.displayRect != null)
		{
			SetDisplay(item.displayRect, item.ratio, scrollSize);
		}
		Vector3 localPosition = item.rect.localPosition;
		float displayCenterOffset = GetDisplayCenterOffset(item, isHorizontal);
		if (isHorizontal)
		{
			localPosition.x = item.center - displayCenterOffset;
			localPosition.y = 0f;
		}
		else
		{
			localPosition.x = 0f;
			localPosition.y = 0f - item.center + displayCenterOffset;
		}
		item.rect.localPosition = localPosition;
	}

	private float GetDisplayCenterOffset(LayoutItem item, bool isHorizontal)
	{
		if (item.displayRect == null || item.displayRect == item.rect)
		{
			return 0f;
		}
		Vector3 position = item.displayRect.TransformPoint(item.displayRect.rect.center);
		Vector3 vector = item.rect.InverseTransformPoint(position);
		if (!isHorizontal)
		{
			return 0f - vector.y;
		}
		return vector.x;
	}

	private float GetPaddingStart()
	{
		return (direction == Direction.Horizontal) ? padding.left : padding.top;
	}

	private float GetNaturalCenterByLoadedIndex(int index)
	{
		float referenceSize = GetReferenceSize();
		float virtualReferenceSize = GetVirtualReferenceSize();
		int num = Mathf.Max(0, index - itemTypeStart);
		return GetPaddingStart() + virtualReferenceSize * (float)num + referenceSize * 0.5f;
	}

	private int GetDefaultStartSnapIndex()
	{
		return 0;
	}

	private int GetDefaultEndSnapIndex()
	{
		if (totalCount <= 0)
		{
			return 0;
		}
		return totalCount - 1;
	}

	private bool TryGetSnapIndexRange(out int minIndex, out int maxIndex)
	{
		minIndex = 0;
		maxIndex = totalCount - 1;
		if (totalCount <= 0)
		{
			return false;
		}
		int num = Mathf.Max(0, m_StartSnapOffsetIndex);
		int num2 = Mathf.Max(0, m_EndSnapOffsetIndex);
		if (reverseDirection)
		{
			minIndex = ((num2 > 0) ? Mathf.Clamp(totalCount - num2, 0, totalCount - 1) : GetDefaultStartSnapIndex());
			maxIndex = ((num > 0) ? Mathf.Clamp(totalCount - 1 - num, 0, totalCount - 1) : GetDefaultEndSnapIndex());
		}
		else
		{
			minIndex = ((num > 0) ? Mathf.Clamp(num, 0, totalCount - 1) : GetDefaultStartSnapIndex());
			maxIndex = ((num2 > 0) ? Mathf.Clamp(num2 - 1, 0, totalCount - 1) : GetDefaultEndSnapIndex());
		}
		if (minIndex > maxIndex)
		{
			maxIndex = (minIndex = Mathf.Clamp(Mathf.RoundToInt((float)(minIndex + maxIndex) * 0.5f), 0, totalCount - 1));
		}
		return true;
	}

	private bool TryGetNaturalCenterForIndex(int index, out float center)
	{
		center = 0f;
		FillNaturalCenters();
		for (int i = 0; i < m_LayoutItems.Count; i++)
		{
			LayoutItem layoutItem = m_LayoutItems.get_Item(i);
			if (layoutItem.usingIndex >= 0 && layoutItem.usingIndex < m_usingCells.Count && m_usingCells.get_Item(layoutItem.usingIndex).id == index)
			{
				center = layoutItem.center;
				return true;
			}
		}
		return false;
	}

	private void TryApplyInitialSnap()
	{
		if (!m_NeedInitialSnap || !Application.isPlaying || IsReloadingOrRefreshing() || content == null || viewport == null || m_usingCells.Count == 0 || viewport.rect.size.get_Item((int)direction) <= 0f)
		{
			return;
		}
		if (!TryGetSnapIndexRange(out var minIndex, out var maxIndex))
		{
			m_NeedInitialSnap = false;
			return;
		}
		BeforeUpdateBounds();
		int index = Mathf.Clamp(m_InitialSnapTargetIndex, minIndex, maxIndex);
		if (TryGetNaturalCenterForIndex(index, out var center))
		{
			StopMovement();
			bool isHorizontal = direction == Direction.Horizontal;
			float viewportCenterProgress = GetViewportCenterProgress(isHorizontal);
			float num = center - viewportCenterProgress;
			if (Mathf.Abs(num) > 0.1f)
			{
				Vector2 vector = content.anchoredPosition + GetVector(num);
				SetContentAnchoredPosition(vector);
				RefreshLayout();
			}
			m_NeedInitialSnap = false;
		}
	}

	private float GetMaxScale(bool isHorizontal)
	{
		float num = 1f;
		for (int i = 0; i <= 32; i++)
		{
			float ratio = (float)i / 32f;
			num = Mathf.Max(num, EvaluateScale(ratio, isHorizontal));
		}
		return Mathf.Max(0f, num);
	}

	private float GetMinScale(bool isHorizontal)
	{
		float num = 1f;
		for (int i = 0; i <= 32; i++)
		{
			float ratio = (float)i / 32f;
			num = Mathf.Min(num, EvaluateScale(ratio, isHorizontal));
		}
		return Mathf.Max(0.01f, num);
	}

	private float GetReferenceSize()
	{
		LTableViewCell[] tableViewCellList = TableViewCellList;
		if (tableViewCellList == null)
		{
			return 0f;
		}
		int index = (int)direction;
		float num = 0f;
		foreach (LTableViewCell lTableViewCell in tableViewCellList)
		{
			if (!(lTableViewCell == null))
			{
				num = ((!(lTableViewCell.content != null)) ? Mathf.Max(num, lTableViewCell.GetSize(this).get_Item(index)) : Mathf.Max(num, Mathf.Abs(lTableViewCell.content.rect.size.get_Item(index))));
			}
		}
		return num;
	}

	private float GetVirtualReferenceSize()
	{
		LTableViewCell[] tableViewCellList = TableViewCellList;
		if (tableViewCellList == null)
		{
			return 0f;
		}
		int index = (int)direction;
		float num = 0f;
		foreach (LTableViewCell lTableViewCell in tableViewCellList)
		{
			if (!(lTableViewCell == null))
			{
				num = Mathf.Max(num, lTableViewCell.GetSize(this).get_Item(index) + contentSpacing);
			}
		}
		return num;
	}

	private float GetLoadedCellsContentSize()
	{
		float num = ((direction == Direction.Horizontal) ? (padding.left + padding.right) : (padding.top + padding.bottom));
		float num2 = 0f;
		int num3 = 0;
		for (int i = 0; i < m_usingCells.Count; i++)
		{
			num2 = Mathf.Max(num2, GetCellLayoutSize(m_usingCells.get_Item(i)));
			num3++;
			if (num3 >= contentConstraintCount)
			{
				num += num2;
				num2 = 0f;
				num3 = 0;
			}
		}
		if (num3 > 0)
		{
			num += num2;
		}
		return num;
	}

	private void RefreshCellSortingOrder(int closestIndex)
	{
		for (int i = 0; i < m_usingCells.Count; i++)
		{
			LTableViewCell lTableViewCell = m_usingCells.get_Item(i);
			if (!(lTableViewCell == null))
			{
				Canvas componentInChildren = lTableViewCell.GetComponentInChildren<Canvas>();
				if (!(componentInChildren == null))
				{
					componentInChildren.overrideSorting = true;
					componentInChildren.sortingOrder = ((i == closestIndex) ? m_ScaleAwareCenterCellSortingOrder : m_ScaleAwareNormalCellSortingOrder);
				}
			}
		}
	}
}
