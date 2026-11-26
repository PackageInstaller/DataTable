using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LWrapHorizontalLayoutGroup : HorizontalOrVerticalLayoutGroup
{
	private struct ChildLayoutInfo
	{
		public RectTransform rect;

		public float x;

		public float y;

		public float width;

		public float height;

		public int rowIndex;
	}

	private struct RowInfo
	{
		public int startIndex;

		public int endIndex;

		public float width;

		public float height;

		public float y;
	}

	[SerializeField]
	private float maxRowWidth = 500f;

	[SerializeField]
	private float horizontalSpacing;

	[SerializeField]
	private float verticalSpacing;

	private readonly List<ChildLayoutInfo> childLayouts = new List<ChildLayoutInfo>();

	private readonly List<RowInfo> rows = new List<RowInfo>();

	private float totalHeight;

	private float totalWidth;

	public float MaxRowWidth
	{
		get
		{
			return maxRowWidth;
		}
		set
		{
			SetProperty(ref maxRowWidth, value);
		}
	}

	public float HorizontalSpacing
	{
		get
		{
			return horizontalSpacing;
		}
		set
		{
			SetProperty(ref horizontalSpacing, value);
		}
	}

	public float VerticalSpacing
	{
		get
		{
			return verticalSpacing;
		}
		set
		{
			SetProperty(ref verticalSpacing, value);
		}
	}

	public override void CalculateLayoutInputHorizontal()
	{
		base.CalculateLayoutInputHorizontal();
		CalculateLayout();
	}

	public override void CalculateLayoutInputVertical()
	{
		CalculateLayout();
	}

	public override void SetLayoutHorizontal()
	{
		SetChildrenAlongAxis();
	}

	public override void SetLayoutVertical()
	{
		SetChildrenAlongAxis();
	}

	private void CalculateLayout()
	{
		childLayouts.Clear();
		rows.Clear();
		float b = rectTransform.rect.width - (float)padding.left - (float)padding.right;
		b = Mathf.Max(0f, b);
		float num = ((maxRowWidth > 0f) ? maxRowWidth : b);
		if (num <= 0f)
		{
			num = float.PositiveInfinity;
		}
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		float width = 0f;
		int startIndex = 0;
		int num5 = 0;
		for (int i = 0; i < rectChildren.Count; i++)
		{
			RectTransform rect = rectChildren.get_Item(i);
			float preferredSize = LayoutUtility.GetPreferredSize(rect, 0);
			float preferredSize2 = LayoutUtility.GetPreferredSize(rect, 1);
			if (num2 > 0f && num2 + preferredSize > num)
			{
				rows.Add(new RowInfo
				{
					startIndex = startIndex,
					endIndex = childLayouts.Count - 1,
					width = width,
					height = num4,
					y = num3
				});
				num3 += num4 + verticalSpacing;
				num2 = 0f;
				num4 = 0f;
				width = 0f;
				startIndex = childLayouts.Count;
				num5++;
			}
			childLayouts.Add(new ChildLayoutInfo
			{
				rect = rect,
				x = num2,
				y = num3,
				width = preferredSize,
				height = preferredSize2,
				rowIndex = num5
			});
			num2 += preferredSize + horizontalSpacing;
			num4 = Mathf.Max(num4, preferredSize2);
			width = ((num2 > 0f) ? (num2 - horizontalSpacing) : 0f);
		}
		if (childLayouts.Count > 0)
		{
			rows.Add(new RowInfo
			{
				startIndex = startIndex,
				endIndex = childLayouts.Count - 1,
				width = width,
				height = num4,
				y = num3
			});
		}
		totalWidth = 0f;
		foreach (RowInfo row in rows)
		{
			totalWidth = Mathf.Max(totalWidth, row.width);
		}
		totalWidth += padding.left + padding.right;
		totalHeight = ((rows.Count > 0) ? (rows.get_Item(rows.Count - 1).y + rows.get_Item(rows.Count - 1).height + (float)padding.top + (float)padding.bottom) : ((float)(padding.top + padding.bottom)));
		ApplyChildAlignment(b);
		SetLayoutInputForAxis(totalWidth, totalWidth, -1f, 0);
		SetLayoutInputForAxis(totalHeight, totalHeight, -1f, 1);
	}

	private void ApplyChildAlignment(float alignmentWidth)
	{
		float num = totalHeight - (float)padding.top - (float)padding.bottom;
		float b = rectTransform.rect.height - (float)padding.top - (float)padding.bottom;
		b = Mathf.Max(0f, b);
		float num2 = 0f;
		switch (childAlignment)
		{
		case TextAnchor.MiddleLeft:
		case TextAnchor.MiddleCenter:
		case TextAnchor.MiddleRight:
			num2 = Mathf.Max((b - num) * 0.5f, 0f);
			break;
		case TextAnchor.LowerLeft:
		case TextAnchor.LowerCenter:
		case TextAnchor.LowerRight:
			num2 = Mathf.Max(b - num, 0f);
			break;
		}
		for (int i = 0; i < rows.Count; i++)
		{
			RowInfo rowInfo = rows.get_Item(i);
			float num3 = 0f;
			switch (childAlignment)
			{
			case TextAnchor.UpperCenter:
			case TextAnchor.MiddleCenter:
			case TextAnchor.LowerCenter:
				num3 = Mathf.Max((alignmentWidth - rowInfo.width) * 0.5f, 0f);
				break;
			case TextAnchor.UpperRight:
			case TextAnchor.MiddleRight:
			case TextAnchor.LowerRight:
				num3 = Mathf.Max(alignmentWidth - rowInfo.width, 0f);
				break;
			}
			for (int j = rowInfo.startIndex; j <= rowInfo.endIndex; j++)
			{
				ChildLayoutInfo value = childLayouts.get_Item(j);
				value.x += (float)padding.left + num3;
				value.y += (float)padding.top + num2;
				childLayouts.set_Item(j, value);
			}
		}
	}

	private void SetChildrenAlongAxis()
	{
		for (int i = 0; i < childLayouts.Count; i++)
		{
			ChildLayoutInfo childLayoutInfo = childLayouts.get_Item(i);
			SetChildAlongAxis(childLayoutInfo.rect, 0, childLayoutInfo.x, childLayoutInfo.width);
			SetChildAlongAxis(childLayoutInfo.rect, 1, childLayoutInfo.y, childLayoutInfo.height);
		}
	}
}
