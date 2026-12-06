using UnityEngine;
using UnityEngine.UI;

internal class AutoAnchor
{
	private static float spaceY;

	public static Vector2 GetBoundsOffset(Bounds parentBounds, Bounds childBounds, UGUISide side)
	{
		Vector2 zero = Vector2.zero;
		switch (side)
		{
		case UGUISide.Bottom:
			zero.y = 0f - childBounds.extents.y - parentBounds.extents.y - spaceY;
			break;
		case UGUISide.Left:
			zero.x = 0f - childBounds.extents.x - parentBounds.extents.x;
			break;
		case UGUISide.Right:
			zero.x = childBounds.extents.x + parentBounds.extents.x;
			break;
		case UGUISide.Top:
			zero.y = childBounds.extents.y + parentBounds.extents.y + spaceY;
			break;
		}
		return zero;
	}

	public static void SetAutoAnchor(RectTransform anchorParent, RectTransform anchorChildren, UGUISide relativeLocation)
	{
		if (!(null == anchorParent) && !(anchorParent == anchorChildren) && !(anchorChildren == null))
		{
			Bounds parentBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(UIRootCtrl.inst.defaultCanvas.transform, anchorParent);
			Bounds childBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(UIRootCtrl.inst.defaultCanvas.transform, anchorChildren);
			Vector2 boundsOffset = GetBoundsOffset(parentBounds, childBounds, relativeLocation);
			Vector2 vector = parentBounds.center;
			anchorChildren.anchoredPosition = vector + boundsOffset;
			SetOppositeIfAdjustFail(anchorParent, anchorChildren, relativeLocation, 0);
		}
	}

	public static void SetOppositeIfAdjustFail(RectTransform anchorParent, RectTransform anchorChildren, UGUISide orignalSide, int deep)
	{
		Rect rect = new Rect((float)(-Screen.width) / 2f, (float)(-Screen.height) / 2f, Screen.width, Screen.height);
		CanvasScaler component = UIRootCtrl.inst.defaultCanvas.GetComponent<CanvasScaler>();
		float num = ((component.matchWidthOrHeight != 1f) ? (component.referenceResolution.x / (float)Screen.width) : (component.referenceResolution.y / (float)Screen.height));
		rect = new Rect(rect.x * num, rect.y * num, rect.width * num, rect.height * num);
		Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(UIRootCtrl.inst.defaultPanel.transform, anchorChildren);
		Vector2 zero = Vector2.zero;
		if (bounds.center.x - bounds.extents.x < rect.x)
		{
			zero.x += Mathf.Abs(bounds.center.x - bounds.extents.x - rect.x);
		}
		else if (bounds.center.x + bounds.extents.x > rect.width / 2f)
		{
			zero.x -= Mathf.Abs(bounds.center.x + bounds.extents.x - rect.width / 2f);
		}
		if (bounds.center.y - bounds.extents.y < rect.y)
		{
			zero.y += Mathf.Abs(bounds.center.y - bounds.extents.y - rect.y);
		}
		else if (bounds.center.y + bounds.extents.y > rect.height / 2f)
		{
			zero.y -= Mathf.Abs(bounds.center.y + bounds.extents.y - rect.height / 2f);
		}
		if (deep == 3)
		{
			anchorChildren.anchoredPosition += zero;
		}
		else if ((orignalSide == UGUISide.Top && zero.y < 0f) || (orignalSide == UGUISide.Bottom && zero.y > 0f))
		{
			UGUISide nextSide = getNextSide(orignalSide, deep);
			Bounds parentBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(UIRootCtrl.inst.defaultCanvas.transform, anchorParent);
			Bounds childBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(UIRootCtrl.inst.defaultCanvas.transform, anchorChildren);
			Vector2 boundsOffset = GetBoundsOffset(parentBounds, childBounds, nextSide);
			Vector2 vector = parentBounds.center;
			anchorChildren.anchoredPosition = vector + boundsOffset;
			SetOppositeIfAdjustFail(anchorParent, anchorChildren, nextSide, deep + 1);
		}
		else if ((orignalSide == UGUISide.Left && zero.x > 0f) || (orignalSide == UGUISide.Right && zero.x < 0f))
		{
			UGUISide nextSide2 = getNextSide(orignalSide, deep);
			Bounds parentBounds2 = RectTransformUtility.CalculateRelativeRectTransformBounds(UIRootCtrl.inst.defaultCanvas.transform, anchorParent);
			Bounds childBounds2 = RectTransformUtility.CalculateRelativeRectTransformBounds(UIRootCtrl.inst.defaultCanvas.transform, anchorChildren);
			Vector2 boundsOffset2 = GetBoundsOffset(parentBounds2, childBounds2, nextSide2);
			Vector2 vector2 = parentBounds2.center;
			anchorChildren.anchoredPosition = vector2 + boundsOffset2;
			SetOppositeIfAdjustFail(anchorParent, anchorChildren, nextSide2, deep + 1);
		}
		else
		{
			anchorChildren.anchoredPosition += zero;
		}
	}

	private static UGUISide getNextSide(UGUISide side, int deep)
	{
		switch (side)
		{
		case UGUISide.Top:
			switch (deep)
			{
			case 0:
			case 2:
				return UGUISide.Bottom;
			case 1:
				return UGUISide.Left;
			}
			break;
		case UGUISide.Bottom:
			switch (deep)
			{
			case 0:
			case 2:
				return UGUISide.Top;
			case 1:
				return UGUISide.Left;
			}
			break;
		case UGUISide.Left:
			switch (deep)
			{
			case 0:
			case 2:
				return UGUISide.Right;
			case 1:
				return UGUISide.Top;
			}
			break;
		case UGUISide.Right:
			switch (deep)
			{
			case 0:
			case 2:
				return UGUISide.Left;
			case 1:
				return UGUISide.Top;
			}
			break;
		}
		return UGUISide.Top;
	}
}
