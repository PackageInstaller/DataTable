using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public abstract class SectionBodyBase : UIModule
{
	private float m_maxBodyHeight = -1f;

	protected abstract LayoutElement SectionLayout { get; }

	protected abstract RectTransform ContentRect { get; }

	public float BodyPreferredHeight => SectionLayout?.preferredHeight ?? 0f;

	public void ResetContentPosition()
	{
		if (ContentRect != null)
		{
			ContentRect.anchoredPosition = new Vector2(ContentRect.anchoredPosition.x, 0f);
		}
	}

	protected static float CalcGridListHeight(GridLayoutGroup grid, int itemCount)
	{
		if (grid == null || itemCount <= 0)
		{
			return 0f;
		}
		int num = Mathf.Max(1, grid.constraintCount);
		int num2 = (itemCount + num - 1) / num;
		return (float)num2 * grid.cellSize.y + (float)Mathf.Max(0, num2 - 1) * grid.spacing.y + (float)(grid.padding.top + grid.padding.bottom);
	}

	protected static float CalcVerticalListHeight(VerticalLayoutGroup vlg, int itemCount, float itemHeight)
	{
		if (vlg == null || itemCount <= 0)
		{
			return 0f;
		}
		return (float)itemCount * itemHeight + (float)Mathf.Max(0, itemCount - 1) * vlg.spacing + (float)(vlg.padding.top + vlg.padding.bottom);
	}

	protected static float CalcListHeight(RectTransform listRect, int itemCount, float verticalItemHeight = 0f)
	{
		if (listRect == null || itemCount <= 0)
		{
			return 0f;
		}
		GridLayoutGroup component = listRect.GetComponent<GridLayoutGroup>();
		if (component != null)
		{
			return CalcGridListHeight(component, itemCount);
		}
		VerticalLayoutGroup component2 = listRect.GetComponent<VerticalLayoutGroup>();
		if (component2 != null)
		{
			return CalcVerticalListHeight(component2, itemCount, verticalItemHeight);
		}
		return 0f;
	}

	protected void ApplyBodyHeight(LayoutGroup contentLayout, RectTransform listRect, int itemCount, float verticalItemHeight = 0f)
	{
		float num = CalcListHeight(listRect, itemCount, verticalItemHeight);
		if (listRect != null)
		{
			listRect.sizeDelta = new Vector2(listRect.sizeDelta.x, num);
		}
		float num2 = num;
		if (contentLayout != null)
		{
			num2 += (float)(contentLayout.padding.top + contentLayout.padding.bottom);
		}
		ApplySizeToContainers(num2);
	}

	protected void ApplyDualListBodyHeight(LayoutGroup contentLayout, bool showTitle, float titleHeight, RectTransform list1Rect, int list1Count, RectTransform list2Rect, int list2Count, float verticalItemHeight1 = 0f, float verticalItemHeight2 = 0f)
	{
		float num = CalcListHeight(list1Rect, list1Count, verticalItemHeight1);
		float num2 = CalcListHeight(list2Rect, list2Count, verticalItemHeight2);
		if (list1Rect != null)
		{
			list1Rect.sizeDelta = new Vector2(list1Rect.sizeDelta.x, num);
		}
		if (list2Rect != null)
		{
			list2Rect.sizeDelta = new Vector2(list2Rect.sizeDelta.x, num2);
		}
		float num3 = 0f;
		float num4 = 0f;
		if (contentLayout != null)
		{
			num4 += (float)contentLayout.padding.top;
			if (contentLayout is HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup)
			{
				num3 = horizontalOrVerticalLayoutGroup.spacing;
			}
		}
		int num5 = 0;
		if (list1Count > 0)
		{
			num5++;
		}
		if (showTitle)
		{
			num5++;
		}
		if (list2Count > 0)
		{
			num5++;
		}
		if (list1Count > 0)
		{
			num4 += num;
		}
		if (showTitle)
		{
			num4 += titleHeight;
		}
		if (list2Count > 0)
		{
			num4 += num2;
		}
		if (num5 > 1)
		{
			num4 += (float)(num5 - 1) * num3;
		}
		if (contentLayout != null)
		{
			num4 += (float)contentLayout.padding.bottom;
		}
		ApplySizeToContainers(num4);
	}

	private void ApplySizeToContainers(float totalH)
	{
		if (m_maxBodyHeight < 0f && SectionLayout != null)
		{
			m_maxBodyHeight = SectionLayout.preferredHeight;
		}
		if (ContentRect != null)
		{
			ContentRect.sizeDelta = new Vector2(ContentRect.sizeDelta.x, totalH);
		}
		float num = ((m_maxBodyHeight > 0f) ? Mathf.Min(totalH, m_maxBodyHeight) : totalH);
		if (gameObject != null && gameObject.transform is RectTransform rectTransform)
		{
			rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, num);
		}
		if (SectionLayout != null)
		{
			SectionLayout.preferredHeight = num;
		}
	}
}
