using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public sealed class StackNumberLayoutData
{
	public int version = 1;

	public bool enabled;

	public RectTransform[] children;

	public int paddingLeft;

	public int paddingRight;

	public int paddingTop;

	public int paddingBottom;

	public float spacing;

	public TextAnchor alignment;

	public bool scaleWidth;

	public bool scaleHeight;

	public bool reverse;

	public bool Validate(SingleEffectNumberInfoComponent info, out string failure)
	{
		failure = null;
		if (version != 1 || !enabled || info == null || !(info.transform is RectTransform rectTransform) || children == null || children.Length < 7 || info.goList == null || info.goList.Length < 7 || info.numberList == null || info.numberList.Length < 7 || info.numberOutlineList == null || info.numberOutlineList.Length < 7)
		{
			failure = "预制数字布局描述或七位数字引用不完整。";
			return false;
		}
		for (int i = 0; i < children.Length; i++)
		{
			if (children[i] == null || children[i].parent != rectTransform)
			{
				failure = "预制布局child未映射到当前数字根。";
				return false;
			}
			for (int j = 0; j < i; j++)
			{
				if (children[j] == children[i])
				{
					failure = "预制布局child重复。";
					return false;
				}
			}
		}
		for (int k = 0; k < 7; k++)
		{
			if (info.goList[k] == null || info.numberList[k] == null || info.numberOutlineList[k] == null || Array.IndexOf(children, info.goList[k]) < 0)
			{
				failure = "预制布局遗漏数字cell或sprite引用。";
				return false;
			}
		}
		return true;
	}

	public void Apply(RectTransform root)
	{
		if (root == null || children == null)
		{
			return;
		}
		float num = paddingLeft + paddingRight;
		int num2 = 0;
		RectTransform[] array = children;
		foreach (RectTransform rectTransform in array)
		{
			if (!(rectTransform == null) && rectTransform.gameObject.activeSelf)
			{
				num += rectTransform.sizeDelta.x * (scaleWidth ? rectTransform.localScale.x : 1f) + spacing;
				num2++;
			}
		}
		if (num2 > 0)
		{
			num -= spacing;
		}
		root.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num);
		float num3 = paddingLeft;
		float num4 = (float)((int)alignment / 3) * 0.5f;
		float num5 = root.rect.height - (float)paddingTop - (float)paddingBottom;
		for (int j = 0; j < children.Length; j++)
		{
			RectTransform rectTransform2 = children[reverse ? (children.Length - j - 1) : j];
			if (!(rectTransform2 == null) && rectTransform2.gameObject.activeSelf)
			{
				float num6 = (scaleWidth ? rectTransform2.localScale.x : 1f);
				float num7 = (scaleHeight ? rectTransform2.localScale.y : 1f);
				float num8 = (float)paddingTop + (num5 - rectTransform2.sizeDelta.y * num7) * num4;
				Vector2 anchorMin = (rectTransform2.anchorMax = Vector2.up);
				rectTransform2.anchorMin = anchorMin;
				rectTransform2.anchoredPosition = new Vector2(num3 + rectTransform2.sizeDelta.x * rectTransform2.pivot.x * num6, 0f - num8 - rectTransform2.sizeDelta.y * (1f - rectTransform2.pivot.y) * num7);
				num3 += rectTransform2.sizeDelta.x * num6 + spacing;
			}
		}
	}
}
