using System;
using LogEngine;
using UnityEngine;

namespace UI.MultiPlatform;

[Serializable]
public class UIResizeElement
{
	private enum OAFBEAIHMPJ
	{
		PosX,
		PosY,
		Width,
		Height,
		Left,
		Top,
		Right,
		Bottom,
		AnchorMin,
		AnchorMax,
		Pivot,
		Scale
	}

	public GameObject Element;

	[HideInInspector]
	public RectTransCopy PCRectTransform;

	[HideInInspector]
	public RectTransCopy MobileRectTransform;

	[HideInInspector]
	public RectTransCopy NSRectTransform;

	[HideInInspector]
	public RectTransCopy PSRectTransform;

	[SerializeField]
	private OAFBEAIHMPJ fieldType;

	public UIResizeElement()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void GGKJCGLJEKO(JNPNBDMGFKB.JEJPLLIPMBJ NNFMDDGKCDD)
	{
		JFHDBHCDIMH(BILDNKGENJJ(NNFMDDGKCDD));
	}

	private void JFHDBHCDIMH(RectTransCopy EHBNHFPIOKD)
	{
		if (Element == null)
		{
			LoggerHelper.Error("Element is null!");
			return;
		}
		RectTransform component = Element.GetComponent<RectTransform>();
		if (component == null)
		{
			LoggerHelper.Error("rectTrans is null!");
			return;
		}
		switch (fieldType)
		{
		case OAFBEAIHMPJ.PosX:
			component.anchoredPosition = new Vector2(EHBNHFPIOKD.anchoredPosition.x, component.anchoredPosition.y);
			break;
		case OAFBEAIHMPJ.PosY:
			component.anchoredPosition = new Vector2(component.anchoredPosition.x, EHBNHFPIOKD.anchoredPosition.y);
			break;
		case OAFBEAIHMPJ.Width:
			component.sizeDelta = new Vector2(EHBNHFPIOKD.sizeDelta.x, component.sizeDelta.y);
			break;
		case OAFBEAIHMPJ.Height:
			component.sizeDelta = new Vector2(component.sizeDelta.x, EHBNHFPIOKD.sizeDelta.y);
			break;
		case OAFBEAIHMPJ.Left:
			component.offsetMin = new Vector2(EHBNHFPIOKD.offsetMin.x, component.offsetMin.y);
			break;
		case OAFBEAIHMPJ.Top:
			component.offsetMax = new Vector2(component.offsetMax.x, EHBNHFPIOKD.offsetMax.y);
			break;
		case OAFBEAIHMPJ.Right:
			component.offsetMax = new Vector2(EHBNHFPIOKD.offsetMax.x, component.offsetMax.y);
			break;
		case OAFBEAIHMPJ.Bottom:
			component.offsetMin = new Vector2(component.offsetMin.x, EHBNHFPIOKD.offsetMin.y);
			break;
		case OAFBEAIHMPJ.AnchorMin:
			component.anchorMin = new Vector2(EHBNHFPIOKD.anchorMin.x, EHBNHFPIOKD.anchorMin.y);
			break;
		case OAFBEAIHMPJ.AnchorMax:
			component.anchorMax = new Vector2(EHBNHFPIOKD.anchorMax.x, EHBNHFPIOKD.anchorMax.y);
			break;
		case OAFBEAIHMPJ.Pivot:
			component.pivot = new Vector2(EHBNHFPIOKD.pivot.x, EHBNHFPIOKD.pivot.y);
			break;
		case OAFBEAIHMPJ.Scale:
			component.localScale = new Vector3(EHBNHFPIOKD.localScale.x, EHBNHFPIOKD.localScale.y, EHBNHFPIOKD.localScale.z);
			break;
		}
	}

	private RectTransCopy BILDNKGENJJ(JNPNBDMGFKB.JEJPLLIPMBJ NNFMDDGKCDD)
	{
		return NNFMDDGKCDD switch
		{
			JNPNBDMGFKB.JEJPLLIPMBJ.Mobile => MobileRectTransform, 
			JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation => PSRectTransform, 
			JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch => NSRectTransform, 
			JNPNBDMGFKB.JEJPLLIPMBJ.PC => PCRectTransform, 
			_ => PCRectTransform, 
		};
	}
}
