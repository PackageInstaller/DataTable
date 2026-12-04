using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class StaticLayoutGroup : MonoBehaviour
{
	public LayoutType layoutType = LayoutType.Vertical;

	public RectOffset padding = new RectOffset();

	public LayoutAlignment alignment;

	[SerializeField]
	private ChildControls controlChildSize;

	[SerializeField]
	private ChildControls useChildScale;

	[SerializeField]
	private ChildControls childForceExpand;

	[SerializeField]
	private ChildSize cellSize;

	[SerializeField]
	private ChildSize cellSpacing;

	public LayoutCorner startCorner;

	public LayoutStartAxis startAxis;

	public LayoutConstraint constraint;

	[SerializeField]
	public int constraintCount = 2;

	public float spacing;

	public bool reverseArrangement;

	[SerializeField]
	private ChildControls reBuildRectSize;

	public bool ControlChildWidth
	{
		get
		{
			return controlChildSize.width;
		}
		set
		{
			controlChildSize.width = value;
		}
	}

	public bool ControlChildHeight
	{
		get
		{
			return controlChildSize.height;
		}
		set
		{
			controlChildSize.height = value;
		}
	}

	public bool UseChildScaleWidth
	{
		get
		{
			return useChildScale.width;
		}
		set
		{
			useChildScale.width = value;
		}
	}

	public bool UseChildScaleHeight
	{
		get
		{
			return useChildScale.height;
		}
		set
		{
			useChildScale.height = value;
		}
	}

	public bool ChildForceExpandWidth
	{
		get
		{
			return childForceExpand.width;
		}
		set
		{
			childForceExpand.width = value;
		}
	}

	public bool ChildForceExpandHeight
	{
		get
		{
			return childForceExpand.height;
		}
		set
		{
			childForceExpand.height = value;
		}
	}

	public float cellSizeX
	{
		get
		{
			return cellSize.x;
		}
		set
		{
			cellSize.x = value;
		}
	}

	public float cellSizeY
	{
		get
		{
			return cellSize.y;
		}
		set
		{
			cellSize.y = value;
		}
	}

	public float cellSpacingX
	{
		get
		{
			return cellSpacing.x;
		}
		set
		{
			cellSpacing.x = value;
		}
	}

	public float cellSpacingY
	{
		get
		{
			return cellSpacing.y;
		}
		set
		{
			cellSpacing.y = value;
		}
	}

	public bool ReBuildRectSizeWidth
	{
		get
		{
			return reBuildRectSize.width;
		}
		set
		{
			reBuildRectSize.width = value;
		}
	}

	public bool ReBuildRectSizeHeight
	{
		get
		{
			return reBuildRectSize.height;
		}
		set
		{
			reBuildRectSize.height = value;
		}
	}

	public void RefreshLayout()
	{
		switch (layoutType)
		{
		case LayoutType.Horizontal:
			ArrangeHorizontally();
			break;
		case LayoutType.Vertical:
			ArrangeVertically();
			break;
		case LayoutType.All:
			ArrangeAll();
			break;
		}
	}

	private void ArrangeHorizontally()
	{
		RectTransform rectTransform = transform as RectTransform;
		List<RectTransform> list = new List<RectTransform>();
		for (int i = 0; i < transform.childCount; i++)
		{
			RectTransform rectTransform2 = transform.GetChild(i) as RectTransform;
			bool flag = false;
			if (rectTransform2.TryGetComponent<UILayoutElement>(out var component))
			{
				flag = component.ignoreLayout;
			}
			if (rectTransform2 != null && rectTransform2.gameObject.activeSelf && !flag)
			{
				list.Add(rectTransform2);
			}
		}
		int count = list.Count;
		float num = (float)(count - 1) * spacing;
		List<float> list2 = new List<float>();
		float num2 = padding.left + padding.right;
		float num3 = padding.top + padding.bottom;
		float num4 = 0f;
		for (int j = 0; j < count; j++)
		{
			RectTransform child = list.get_Item(j);
			float num5 = CalculateChildWidth(child);
			num4 = Mathf.Max(num4, CalculateChildHeight(child));
			list2.Add(num5);
			num2 += num5;
			if (j < count - 1)
			{
				num2 += spacing;
			}
		}
		num3 += num4;
		RebuildRect(num2, num3);
		float width = rectTransform.rect.width;
		float height = rectTransform.rect.height;
		float num6 = width - num - (float)padding.left - (float)padding.right;
		float num7 = 0f;
		float num8 = 0f;
		if (ChildForceExpandWidth)
		{
			if (ControlChildWidth)
			{
				float num9 = num6;
				int num10 = count;
				for (int k = 0; k < count; k++)
				{
					list2.set_Item(k, -1f);
				}
				bool flag2;
				do
				{
					flag2 = false;
					float num11 = num9 / (float)num10;
					for (int l = 0; l < count; l++)
					{
						if (list2.get_Item(l) >= 0f)
						{
							continue;
						}
						UILayoutElement component2 = list.get_Item(l).GetComponent<UILayoutElement>();
						if (!(component2 == null))
						{
							float minWidth = component2.minWidth;
							float num12 = ((component2.maxWidth > 0f) ? component2.maxWidth : float.PositiveInfinity);
							if (num11 < minWidth)
							{
								list2.set_Item(l, minWidth);
								num9 -= minWidth;
								num10--;
								flag2 = true;
							}
							else if (num11 > num12)
							{
								list2.set_Item(l, num12);
								num9 -= num12;
								num10--;
								flag2 = true;
							}
						}
					}
					if (flag2)
					{
						continue;
					}
					for (int m = 0; m < count; m++)
					{
						if (!(list2.get_Item(m) >= 0f))
						{
							list2.set_Item(m, num11);
						}
					}
				}
				while (flag2 && num10 > 0);
				for (int n = 0; n < count; n++)
				{
					list2.set_Item(n, Mathf.Max(list2.get_Item(n), 0f));
				}
				num8 = list2.Sum();
			}
			else
			{
				num8 = list2.Sum();
				num7 = (num6 - num8) / (float)count;
			}
		}
		else
		{
			num8 = list2.Sum();
		}
		float num13 = ((!ChildForceExpandWidth) ? CalculateStartXPosition(width, num8 + num, num) : ((float)padding.left + ExpandStartXPosition(num7)));
		float availableHeight = height - (float)padding.top - (float)padding.bottom;
		for (int num14 = 0; num14 < count; num14++)
		{
			int index = (reverseArrangement ? (count - 1 - num14) : num14);
			RectTransform rectTransform3 = list.get_Item(index);
			if (!(rectTransform3 == null))
			{
				float num15 = list2.get_Item(index);
				float num16 = CalculateChildHeight(rectTransform3);
				float num17 = 0f;
				if (UseChildScaleWidth)
				{
					num15 *= rectTransform3.localScale.x;
				}
				if (UseChildScaleHeight)
				{
					num16 *= rectTransform3.localScale.y;
				}
				rectTransform3.anchorMin = new Vector2(0f, 1f);
				rectTransform3.anchorMax = new Vector2(0f, 1f);
				rectTransform3.pivot = new Vector2(0f, 1f);
				if (ControlChildWidth)
				{
					rectTransform3.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num15);
				}
				if (ChildForceExpandHeight && ControlChildHeight)
				{
					num17 = CheckElementHeight(rectTransform3, availableHeight);
					rectTransform3.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num17);
				}
				else if (ControlChildHeight)
				{
					rectTransform3.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num16);
				}
				float y = ((!ChildForceExpandHeight || !ControlChildHeight) ? CalculateChildYPosition(num16, height, num4) : CalculateChildYPosition(num17, height, num4));
				rectTransform3.anchoredPosition = new Vector2(num13, y);
				num13 += num15 + spacing + num7;
			}
		}
	}

	private float CalculateChildWidth(RectTransform child)
	{
		if (!ControlChildWidth)
		{
			return child.sizeDelta.x;
		}
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		bool flag = false;
		if (child.TryGetComponent<UILayoutElement>(out var component))
		{
			num2 = component.maxWidth;
			num = component.minWidth;
			num3 = component.preferredWidth;
		}
		if (child.TryGetComponent<TextMeshProUGUI>(out var component2))
		{
			flag = true;
			num3 = component2.GetPreferredValues().x;
		}
		bool flag2 = num <= 0f;
		bool flag3 = num2 <= 0f;
		bool flag4 = num3 <= 0f && !flag;
		if (flag2 & flag3 & flag4)
		{
			return child.sizeDelta.x;
		}
		if (!flag4)
		{
			if (!flag2 && num3 < num)
			{
				return num;
			}
			if (!flag3 && num3 > num2)
			{
				return num2;
			}
			return num3;
		}
		float num4 = child.sizeDelta.x;
		if (!flag2 && !flag3)
		{
			num4 = Mathf.Clamp(num4, num, num2);
		}
		else if (!flag2)
		{
			num4 = Mathf.Max(num4, num);
		}
		else if (!flag3)
		{
			num4 = Mathf.Min(num4, num2);
		}
		return num4;
	}

	private float CheckElementWidth(RectTransform child, float availableWidth)
	{
		float num = (ControlChildWidth ? LayoutUtility.GetMinWidth(child) : 0f);
		float num2 = num;
		if (child.TryGetComponent<UILayoutElement>(out var component))
		{
			num2 = component.maxWidth;
			num = component.minWidth;
		}
		float b = ((num2 > 0f) ? Mathf.Min(num2, availableWidth) : availableWidth);
		return Mathf.Max(num, b);
	}

	private float CalculateChildHeight(RectTransform child)
	{
		if (!ControlChildHeight)
		{
			return child.sizeDelta.y;
		}
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		bool flag = false;
		if (child.TryGetComponent<UITextMeshPro>(out var component))
		{
			flag = true;
			num3 = component.GetPreferredValues().y;
		}
		if (child.TryGetComponent<UILayoutElement>(out var component2))
		{
			num2 = component2.maxHeight;
			num = component2.minHeight;
		}
		bool flag2 = num <= 0f;
		bool flag3 = num2 <= 0f;
		bool flag4 = num3 <= 0f && !flag;
		if (flag2 & flag3 & flag4)
		{
			return child.sizeDelta.y;
		}
		if (!flag4)
		{
			if (!flag2 && num3 < num)
			{
				return num;
			}
			if (!flag3 && num3 > num2)
			{
				return num2;
			}
			return num3;
		}
		float num4 = child.sizeDelta.y;
		if (!flag2 && !flag3)
		{
			num4 = Mathf.Clamp(num4, num, num2);
		}
		else if (!flag2)
		{
			num4 = Mathf.Max(num4, num);
		}
		else if (!flag3)
		{
			num4 = Mathf.Min(num4, num2);
		}
		return num4;
	}

	private float CheckElementHeight(RectTransform child, float availableHeight)
	{
		float num = (ControlChildHeight ? LayoutUtility.GetMinHeight(child) : 0f);
		float num2 = num;
		if (child.TryGetComponent<UILayoutElement>(out var component))
		{
			num2 = component.maxHeight;
			num = component.minHeight;
		}
		float b = ((num2 > 0f) ? Mathf.Min(num2, availableHeight) : availableHeight);
		return Mathf.Max(num, b);
	}

	private float CalculateStartXPosition(float totalWidth, float totalPreferredWidth, float totalSpacing)
	{
		switch (alignment)
		{
		case LayoutAlignment.UpperLeft:
		case LayoutAlignment.MiddleLeft:
		case LayoutAlignment.LowerLeft:
			return padding.left;
		case LayoutAlignment.UpperCenter:
		case LayoutAlignment.MiddleCenter:
		case LayoutAlignment.LowerCenter:
			return (float)padding.left + (totalWidth - (float)padding.horizontal - totalPreferredWidth) / 2f;
		case LayoutAlignment.UpperRight:
		case LayoutAlignment.MiddleRight:
		case LayoutAlignment.LowerRight:
			return totalWidth - (float)padding.right - totalPreferredWidth;
		default:
			return padding.left;
		}
	}

	private float ExpandStartXPosition(float expandSpacing)
	{
		switch (alignment)
		{
		case LayoutAlignment.UpperLeft:
		case LayoutAlignment.MiddleLeft:
		case LayoutAlignment.LowerLeft:
			return 0f;
		case LayoutAlignment.UpperCenter:
		case LayoutAlignment.MiddleCenter:
		case LayoutAlignment.LowerCenter:
			return expandSpacing / 2f;
		case LayoutAlignment.UpperRight:
		case LayoutAlignment.MiddleRight:
		case LayoutAlignment.LowerRight:
			return expandSpacing;
		default:
			return 0f;
		}
	}

	private float CalculateChildYPosition(float childHeight, float totalHeight, float maxChildHeight)
	{
		switch (alignment)
		{
		case LayoutAlignment.UpperLeft:
		case LayoutAlignment.UpperCenter:
		case LayoutAlignment.UpperRight:
			return -padding.top;
		case LayoutAlignment.MiddleLeft:
		case LayoutAlignment.MiddleCenter:
		case LayoutAlignment.MiddleRight:
			return 0f - ((totalHeight - maxChildHeight) / 2f + (float)padding.top) - (maxChildHeight - childHeight) / 2f;
		case LayoutAlignment.LowerLeft:
		case LayoutAlignment.LowerCenter:
		case LayoutAlignment.LowerRight:
			return 0f - (totalHeight - (float)padding.bottom - childHeight);
		default:
			return -padding.top;
		}
	}

	private void ArrangeVertically()
	{
		RectTransform rectTransform = transform as RectTransform;
		List<RectTransform> list = new List<RectTransform>();
		for (int i = 0; i < transform.childCount; i++)
		{
			RectTransform rectTransform2 = transform.GetChild(i) as RectTransform;
			bool flag = false;
			if (rectTransform2.TryGetComponent<UILayoutElement>(out var component))
			{
				flag = component.ignoreLayout;
			}
			if (rectTransform2 != null && rectTransform2.gameObject.activeSelf && !flag)
			{
				list.Add(rectTransform2);
			}
		}
		int count = list.Count;
		float num = (float)(count - 1) * spacing;
		List<float> list2 = new List<float>();
		float num2 = padding.top + padding.bottom;
		float num3 = padding.left + padding.right;
		float num4 = 0f;
		for (int j = 0; j < count; j++)
		{
			RectTransform child = list.get_Item(j);
			float num5 = CalculateChildHeight(child);
			num4 = Mathf.Max(num4, CalculateChildWidth(child));
			list2.Add(num5);
			num2 += num5;
			if (j < count - 1)
			{
				num2 += spacing;
			}
		}
		num3 += num4;
		RebuildRect(num3, num2);
		float width = rectTransform.rect.width;
		float height = rectTransform.rect.height;
		float num6 = height - num - (float)padding.top - (float)padding.bottom;
		float num7 = 0f;
		float num8 = 0f;
		if (ChildForceExpandHeight)
		{
			if (ControlChildHeight)
			{
				float num9 = num6;
				int num10 = count;
				for (int k = 0; k < count; k++)
				{
					list2.set_Item(k, -1f);
				}
				bool flag2;
				do
				{
					flag2 = false;
					float num11 = num9 / (float)num10;
					for (int l = 0; l < count; l++)
					{
						if (list2.get_Item(l) >= 0f)
						{
							continue;
						}
						UILayoutElement component2 = list.get_Item(l).GetComponent<UILayoutElement>();
						if (!(component2 == null))
						{
							float minHeight = component2.minHeight;
							float num12 = ((component2.maxHeight > 0f) ? component2.maxHeight : float.PositiveInfinity);
							if (num11 < minHeight)
							{
								list2.set_Item(l, minHeight);
								num9 -= minHeight;
								num10--;
								flag2 = true;
							}
							else if (num11 > num12)
							{
								list2.set_Item(l, num12);
								num9 -= num12;
								num10--;
								flag2 = true;
							}
						}
					}
					if (flag2)
					{
						continue;
					}
					for (int m = 0; m < count; m++)
					{
						if (!(list2.get_Item(m) >= 0f))
						{
							list2.set_Item(m, num11);
						}
					}
				}
				while (flag2 && num10 > 0);
				for (int n = 0; n < count; n++)
				{
					list2.set_Item(n, Mathf.Max(list2.get_Item(n), 0f));
				}
				num8 = list2.Sum();
			}
			else
			{
				num8 = list2.Sum();
				num7 = (num6 - num8) / (float)count;
			}
		}
		else
		{
			num8 = list2.Sum();
		}
		float num13 = ((!ChildForceExpandHeight) ? CalculateStarYPosition(height, num8 + num, num) : ((float)(-padding.top) - ExpandStartYPosition(num7)));
		float availableWidth = width - (float)padding.left - (float)padding.right;
		for (int num14 = 0; num14 < count; num14++)
		{
			int index = (reverseArrangement ? (count - 1 - num14) : num14);
			RectTransform rectTransform3 = list.get_Item(index);
			if (!(rectTransform3 == null))
			{
				float num15 = CalculateChildWidth(rectTransform3);
				float num16 = list2.get_Item(index);
				float num17 = 0f;
				if (UseChildScaleWidth)
				{
					num15 *= rectTransform3.localScale.x;
				}
				if (UseChildScaleHeight)
				{
					num16 *= rectTransform3.localScale.y;
				}
				rectTransform3.anchorMin = new Vector2(0f, 1f);
				rectTransform3.anchorMax = new Vector2(0f, 1f);
				rectTransform3.pivot = new Vector2(0f, 1f);
				if (ControlChildHeight)
				{
					rectTransform3.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num16);
				}
				if (ChildForceExpandWidth && ControlChildWidth)
				{
					num17 = CheckElementWidth(rectTransform3, availableWidth);
					rectTransform3.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num17);
				}
				else if (ControlChildWidth)
				{
					rectTransform3.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num15);
				}
				float x = ((!ChildForceExpandWidth || !ControlChildWidth) ? CalculateChildXPosition(num15, width, num4) : CalculateChildXPosition(num17, width, num4));
				rectTransform3.anchoredPosition = new Vector2(x, num13);
				num13 -= num16 + spacing + num7;
			}
		}
	}

	private float CalculateStarYPosition(float totalHeight, float totalPreferredHeight, float totalSpacing)
	{
		switch (alignment)
		{
		case LayoutAlignment.UpperLeft:
		case LayoutAlignment.UpperCenter:
		case LayoutAlignment.UpperRight:
			return -padding.top;
		case LayoutAlignment.MiddleLeft:
		case LayoutAlignment.MiddleCenter:
		case LayoutAlignment.MiddleRight:
			return (float)(-padding.top) - (totalHeight - (float)padding.vertical - totalPreferredHeight) / 2f;
		case LayoutAlignment.LowerLeft:
		case LayoutAlignment.LowerCenter:
		case LayoutAlignment.LowerRight:
			return 0f - totalHeight + (float)padding.bottom + totalPreferredHeight;
		default:
			return -padding.top;
		}
	}

	private float ExpandStartYPosition(float expandSpacing)
	{
		switch (alignment)
		{
		case LayoutAlignment.UpperLeft:
		case LayoutAlignment.UpperCenter:
		case LayoutAlignment.UpperRight:
			return 0f;
		case LayoutAlignment.MiddleLeft:
		case LayoutAlignment.MiddleCenter:
		case LayoutAlignment.MiddleRight:
			return expandSpacing / 2f;
		case LayoutAlignment.LowerLeft:
		case LayoutAlignment.LowerCenter:
		case LayoutAlignment.LowerRight:
			return expandSpacing;
		default:
			return 0f;
		}
	}

	private float CalculateChildXPosition(float childWidth, float totalWidth, float maxChildWidth)
	{
		switch (alignment)
		{
		case LayoutAlignment.UpperLeft:
		case LayoutAlignment.MiddleLeft:
		case LayoutAlignment.LowerLeft:
			return padding.left;
		case LayoutAlignment.UpperCenter:
		case LayoutAlignment.MiddleCenter:
		case LayoutAlignment.LowerCenter:
			return (float)padding.left + (totalWidth - (float)padding.horizontal - maxChildWidth) / 2f + (maxChildWidth - childWidth) / 2f;
		case LayoutAlignment.UpperRight:
		case LayoutAlignment.MiddleRight:
		case LayoutAlignment.LowerRight:
			return totalWidth - (float)padding.right - childWidth;
		default:
			return padding.left;
		}
	}

	private void ArrangeAll()
	{
		RectTransform rectTransform = transform as RectTransform;
		List<RectTransform> list = new List<RectTransform>();
		for (int i = 0; i < transform.childCount; i++)
		{
			RectTransform rectTransform2 = transform.GetChild(i) as RectTransform;
			bool flag = false;
			if (rectTransform2.TryGetComponent<UILayoutElement>(out var component))
			{
				flag = component.ignoreLayout;
			}
			if (rectTransform2 != null && rectTransform2.gameObject.activeSelf && !flag)
			{
				list.Add(rectTransform2);
			}
		}
		int count = list.Count;
		if (count == 0)
		{
			return;
		}
		int num;
		int num2;
		switch (constraint)
		{
		case LayoutConstraint.FixedColumnCount:
			num = constraintCount;
			num2 = Mathf.CeilToInt((float)count / (float)num);
			break;
		case LayoutConstraint.FixedRowCount:
			num2 = constraintCount;
			num = Mathf.CeilToInt((float)count / (float)num2);
			break;
		default:
			if (startAxis == LayoutStartAxis.Horizontal)
			{
				num = Mathf.Max(1, Mathf.FloorToInt((rectTransform.rect.width - (float)padding.horizontal + cellSpacing.x) / (cellSize.x + cellSpacing.x)));
				num2 = Mathf.CeilToInt((float)count / (float)num);
			}
			else
			{
				num2 = Mathf.Max(1, Mathf.FloorToInt((rectTransform.rect.height - (float)padding.vertical + cellSpacing.y) / (cellSize.y + cellSpacing.y)));
				num = Mathf.CeilToInt((float)count / (float)num2);
			}
			break;
		}
		float width = (float)padding.horizontal + (float)num * cellSize.x + (float)(num - 1) * cellSpacing.x;
		float height = (float)padding.vertical + (float)num2 * cellSize.y + (float)(num2 - 1) * cellSpacing.y;
		RebuildRect(width, height);
		float availableWidth = rectTransform.rect.width - (float)padding.horizontal;
		float availableHeight = rectTransform.rect.height - (float)padding.vertical;
		Vector2 vector = CalculateStartOffset(availableWidth, availableHeight, num, num2);
		for (int j = 0; j < count; j++)
		{
			int num3;
			int num4;
			if (startAxis == LayoutStartAxis.Horizontal)
			{
				num3 = j / num;
				num4 = j % num;
			}
			else
			{
				num4 = j / num2;
				num3 = j % num2;
			}
			if (startCorner == LayoutCorner.UpperRight || startCorner == LayoutCorner.LowerRight)
			{
				num4 = num - 1 - num4;
			}
			if (startCorner == LayoutCorner.LowerLeft || startCorner == LayoutCorner.LowerRight)
			{
				num3 = num2 - 1 - num3;
			}
			RectTransform rectTransform3 = list.get_Item(j);
			rectTransform3.anchorMin = new Vector2(0f, 1f);
			rectTransform3.anchorMax = new Vector2(0f, 1f);
			rectTransform3.pivot = new Vector2(0f, 1f);
			rectTransform3.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, cellSize.x);
			rectTransform3.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, cellSize.y);
			float x = vector.x + (float)num4 * (cellSize.x + cellSpacing.x);
			float y = vector.y - (float)num3 * (cellSize.y + cellSpacing.y);
			rectTransform3.anchoredPosition = new Vector2(x, y);
		}
	}

	private Vector2 CalculateStartOffset(float availableWidth, float availableHeight, int columns, int rows)
	{
		Vector2 result = new Vector2(padding.left, -padding.top);
		float num = (float)columns * cellSize.x + (float)(columns - 1) * cellSpacing.x;
		float num2 = (float)rows * cellSize.y + (float)(rows - 1) * cellSpacing.y;
		switch (alignment)
		{
		case LayoutAlignment.UpperCenter:
		case LayoutAlignment.MiddleCenter:
		case LayoutAlignment.LowerCenter:
			result.x += (availableWidth - num) * 0.5f;
			break;
		case LayoutAlignment.UpperRight:
		case LayoutAlignment.MiddleRight:
		case LayoutAlignment.LowerRight:
			result.x += availableWidth - num;
			break;
		}
		switch (alignment)
		{
		case LayoutAlignment.MiddleLeft:
		case LayoutAlignment.MiddleCenter:
		case LayoutAlignment.MiddleRight:
			result.y -= (availableHeight - num2) * 0.5f;
			break;
		case LayoutAlignment.LowerLeft:
		case LayoutAlignment.LowerCenter:
		case LayoutAlignment.LowerRight:
			result.y -= availableHeight - num2;
			break;
		}
		return result;
	}

	private void RebuildRect(float width, float height)
	{
		if (!ReBuildRectSizeWidth && !ReBuildRectSizeHeight)
		{
			return;
		}
		RectTransform rectTransform = transform as RectTransform;
		if (rectTransform != null)
		{
			Vector2 sizeDelta = rectTransform.sizeDelta;
			if (ReBuildRectSizeWidth)
			{
				sizeDelta.x = CheckElementWidth(rectTransform, width);
			}
			if (ReBuildRectSizeHeight)
			{
				sizeDelta.y = CheckElementHeight(rectTransform, height);
			}
			rectTransform.sizeDelta = sizeDelta;
		}
	}
}
