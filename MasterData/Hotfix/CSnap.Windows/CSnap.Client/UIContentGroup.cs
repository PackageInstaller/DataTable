using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class UIContentGroup : LayoutGroup
{
	public int borderWidth;

	public int borderHeight;

	public bool matchCustomPivot;

	public Vector2 customPivot;

	protected UIContentGroup()
	{
	}

	public override void CalculateLayoutInputHorizontal()
	{
		base.CalculateLayoutInputHorizontal();
	}

	public override void CalculateLayoutInputVertical()
	{
		float num = 0f;
		float num2 = 0f;
		RectTransform rectTransform = base.rectTransform;
		int i = 0;
		for (int count = rectChildren.Count; i < count; i++)
		{
			RectTransform rectTransform2 = rectChildren.get_Item(i);
			if (rectTransform2.anchorMin == rectTransform2.anchorMax && ((matchCustomPivot && rectTransform2.pivot == customPivot) || rectTransform2.pivot == rectTransform.pivot))
			{
				num = Mathf.Max(num, rectTransform2.sizeDelta.y - rectTransform2.anchoredPosition.y);
				num2 = Mathf.Max(num2, rectTransform2.sizeDelta.x + rectTransform2.anchoredPosition.x);
			}
		}
		SetLayoutInputForAxis(num2, num2, 0f, 0);
		SetLayoutInputForAxis(num, num, 0f, 1);
		base.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num2 + (float)borderWidth);
		base.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num + (float)borderHeight);
	}

	public override void SetLayoutHorizontal()
	{
	}

	public override void SetLayoutVertical()
	{
	}
}
