using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UGUIEventListener : EventTrigger
{
	public delegate void ALOCPEKGLEM(GameObject PJIBLJBPEAO);

	public delegate void EEEFDHGIMEE(GameObject PJIBLJBPEAO, bool CPJFAHMMJPD);

	public delegate void ANMMGNEEFOA(GameObject PJIBLJBPEAO, float ODPFPADGONN);

	public delegate void EEBEACCGPMB(GameObject PJIBLJBPEAO, int OLFKFLJDKDC);

	public delegate void AKBHMOAMPMK(GameObject PJIBLJBPEAO, string ECPLHGFCHKH);

	public ALOCPEKGLEM onSubmit;

	public ALOCPEKGLEM onClick;

	public EEEFDHGIMEE onHover;

	public EEEFDHGIMEE onToggleChanged;

	public ANMMGNEEFOA onSliderChanged;

	public ANMMGNEEFOA onScrollbarChanged;

	public EEBEACCGPMB onDrapDownChanged;

	public AKBHMOAMPMK onInputFieldChanged;

	public override void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if (onClick != null)
		{
			onClick(gameObject);
		}
		if (onToggleChanged != null)
		{
			onToggleChanged(gameObject, gameObject.GetComponent<Toggle>().isOn);
		}
	}

	public override void OnSelect(BaseEventData IKDKPBFGCLO)
	{
		if (onDrapDownChanged != null)
		{
			onDrapDownChanged(gameObject, gameObject.GetComponent<Dropdown>().value);
		}
	}

	public static UGUIEventListener GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		UGUIEventListener uGUIEventListener = PJIBLJBPEAO.GetComponent<UGUIEventListener>();
		if (uGUIEventListener == null)
		{
			uGUIEventListener = PJIBLJBPEAO.AddComponent<UGUIEventListener>();
		}
		return uGUIEventListener;
	}

	public override void OnSubmit(BaseEventData IKDKPBFGCLO)
	{
		if (onSubmit != null)
		{
			onSubmit(gameObject);
		}
	}

	public override void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (onSliderChanged != null)
		{
			onSliderChanged(gameObject, gameObject.GetComponent<Slider>().value);
		}
		if (onScrollbarChanged != null)
		{
			onScrollbarChanged(gameObject, gameObject.GetComponent<Scrollbar>().value);
		}
	}

	public override void OnDeselect(BaseEventData IKDKPBFGCLO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE9*/;
	}

	public unsafe UGUIEventListener()
	{
		//IL_0004: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)(*(IntPtr*)2))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void OnUpdateSelected(BaseEventData IKDKPBFGCLO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE9*/;
	}

	public override void OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		if (onHover != null)
		{
			onHover(gameObject, CPJFAHMMJPD: false);
		}
	}

	public override void OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		if (onHover != null)
		{
			onHover(gameObject, CPJFAHMMJPD: true);
		}
	}
}
