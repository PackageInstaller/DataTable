using System;
using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
public class DragEvent : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public event Action<PointerEventData> BONEDDNPILJ;

	public event Action<PointerEventData> GNADAKIKALJ;

	public event Action<PointerEventData> DIHJNMIPNJM;

	public static DragEvent PPBAKLHFIGG(Component IEELGIJIDAL, Action<PointerEventData> HNHGEIBBBEJ)
	{
		if (IEELGIJIDAL == null)
		{
			Debug.LogError("[DragEvent] RegisterEndDrag failed: target is null.");
			return null;
		}
		if (HNHGEIBBBEJ == null)
		{
			return null;
		}
		DragEvent dragEvent = IEELGIJIDAL.gameObject.GGIKAPJFCNL<DragEvent>();
		dragEvent.DIHJNMIPNJM += HNHGEIBBBEJ;
		return dragEvent;
	}

	void IBeginDragHandler.OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		BONEDDNPILJ?.Invoke(IKDKPBFGCLO);
	}

	void IEndDragHandler.OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		DIHJNMIPNJM?.Invoke(IKDKPBFGCLO);
	}

	public static DragEvent BDCEEBIHCBA(Component IEELGIJIDAL, Action<PointerEventData> HOIFFIIGKMB)
	{
		if (IEELGIJIDAL == null)
		{
			Debug.LogError("[DragEvent] RegisterDrag failed: target is null.");
			return null;
		}
		if (HOIFFIIGKMB == null)
		{
			return null;
		}
		DragEvent dragEvent = IEELGIJIDAL.gameObject.GGIKAPJFCNL<DragEvent>();
		dragEvent.GNADAKIKALJ += HOIFFIIGKMB;
		return dragEvent;
	}

	public static void AHNCOIIHDKB(Component IEELGIJIDAL, Action<PointerEventData> HNHGEIBBBEJ)
	{
		if (!(IEELGIJIDAL == null) && HNHGEIBBBEJ != null)
		{
			DragEvent component = IEELGIJIDAL.GetComponent<DragEvent>();
			if (!(component == null))
			{
				component.DIHJNMIPNJM -= HNHGEIBBBEJ;
			}
		}
	}

	public DragEvent()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static DragEvent CBAPMKICOIB(Component IEELGIJIDAL, Action<PointerEventData> KCBJEEABHAM)
	{
		if (IEELGIJIDAL == null)
		{
			Debug.LogError("[DragEvent] RegisterBeginDrag failed: target is null.");
			return null;
		}
		if (KCBJEEABHAM == null)
		{
			return null;
		}
		DragEvent dragEvent = IEELGIJIDAL.gameObject.GGIKAPJFCNL<DragEvent>();
		dragEvent.BONEDDNPILJ += KCBJEEABHAM;
		return dragEvent;
	}

	void IDragHandler.OnDrag(PointerEventData IKDKPBFGCLO)
	{
		GNADAKIKALJ?.Invoke(IKDKPBFGCLO);
	}

	public static void CAFAOKLFGFE(Component IEELGIJIDAL, Action<PointerEventData> KCBJEEABHAM)
	{
		if (!(IEELGIJIDAL == null) && KCBJEEABHAM != null)
		{
			DragEvent component = IEELGIJIDAL.GetComponent<DragEvent>();
			if (!(component == null))
			{
				component.BONEDDNPILJ -= KCBJEEABHAM;
			}
		}
	}

	public static void LLAIBANDHAA(Component IEELGIJIDAL, Action<PointerEventData> HOIFFIIGKMB)
	{
		if (!(IEELGIJIDAL == null) && HOIFFIIGKMB != null)
		{
			DragEvent component = IEELGIJIDAL.GetComponent<DragEvent>();
			if (!(component == null))
			{
				component.GNADAKIKALJ -= HOIFFIIGKMB;
			}
		}
	}
}
