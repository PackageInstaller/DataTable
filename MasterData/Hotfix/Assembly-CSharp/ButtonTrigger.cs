using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonTrigger : EventTrigger
{
	public delegate void NILEDECPDAH(GameObject PJIBLJBPEAO);

	public delegate void PKFENKJPCEH(GameObject PJIBLJBPEAO, bool DCNCKLOKFJM);

	public delegate void FAAGHLOJKPA(GameObject PJIBLJBPEAO, float LNMBPJHDCHD);

	public delegate void JEPOINFKKOO(GameObject PJIBLJBPEAO, Vector2 LNMBPJHDCHD);

	public delegate void MEOCLCMIGMP(GameObject PJIBLJBPEAO, GameObject BPNAMLNEDMJ);

	public delegate void EOJHLGJLIEF(GameObject PJIBLJBPEAO, KeyCode JJHIEGJDPCP);

	public NILEDECPDAH onClick;

	public NILEDECPDAH onPressDown;

	public NILEDECPDAH onEnter;

	public NILEDECPDAH onExit;

	public NILEDECPDAH onPressUp;

	public NILEDECPDAH onSelect;

	public NILEDECPDAH onUpdateSelect;

	public override void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if (onClick != null)
		{
			onClick(gameObject);
		}
	}

	public override void OnUpdateSelected(BaseEventData IKDKPBFGCLO)
	{
		if (onUpdateSelect != null)
		{
			onUpdateSelect(gameObject);
		}
	}

	public static ButtonTrigger FEFCMDCNIAL(GameObject PJIBLJBPEAO)
	{
		ButtonTrigger buttonTrigger = PJIBLJBPEAO.GetComponent<ButtonTrigger>();
		if (buttonTrigger == null)
		{
			buttonTrigger = PJIBLJBPEAO.AddComponent<ButtonTrigger>();
		}
		return buttonTrigger;
	}

	public override void OnSelect(BaseEventData IKDKPBFGCLO)
	{
		if (onSelect != null)
		{
			onSelect(gameObject);
		}
	}

	public static ButtonTrigger FEFCMDCNIAL(Transform PPJGFEAOAKE)
	{
		ButtonTrigger buttonTrigger = PPJGFEAOAKE.GetComponent<ButtonTrigger>();
		if (buttonTrigger == null)
		{
			buttonTrigger = PPJGFEAOAKE.gameObject.AddComponent<ButtonTrigger>();
		}
		return buttonTrigger;
	}

	public unsafe ButtonTrigger()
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

	public override void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (onPressDown != null)
		{
			onPressDown(gameObject);
		}
	}

	public override void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (onPressUp != null)
		{
			onPressUp(gameObject);
		}
	}

	public override void OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		if (onExit != null)
		{
			onExit(gameObject);
		}
	}

	public override void OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		if (onEnter != null)
		{
			onEnter(gameObject);
		}
	}
}
