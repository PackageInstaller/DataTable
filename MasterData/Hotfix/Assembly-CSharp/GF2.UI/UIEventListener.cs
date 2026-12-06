using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GF2.UI;

[DisallowMultipleComponent]
public class UIEventListener : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler
{
	public event Action<PointerEventData> LMJPEMCENCC;

	public event Action<PointerEventData> JCFOHGPFPIK;

	public event Action<PointerEventData> NLKENMHHMMI;

	public event Action<PointerEventData> GNADAKIKALJ;

	public event Action<PointerEventData> BONEDDNPILJ;

	public event Action<PointerEventData> DIHJNMIPNJM;

	public event Action<PointerEventData> ILIGPCIKDAD;

	public event Action<PointerEventData> DAJMBBGLOEN;

	void IEndDragHandler.OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		DIHJNMIPNJM?.Invoke(IKDKPBFGCLO);
	}

	public UIEventListener()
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

	void IPointerEnterHandler.OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		ILIGPCIKDAD?.Invoke(IKDKPBFGCLO);
	}

	void IPointerExitHandler.OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		DAJMBBGLOEN?.Invoke(IKDKPBFGCLO);
	}

	void IPointerDownHandler.OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		JCFOHGPFPIK?.Invoke(IKDKPBFGCLO);
	}

	void IBeginDragHandler.OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		BONEDDNPILJ?.Invoke(IKDKPBFGCLO);
	}

	void IPointerClickHandler.OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		LMJPEMCENCC?.Invoke(IKDKPBFGCLO);
	}

	void IPointerUpHandler.OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		NLKENMHHMMI?.Invoke(IKDKPBFGCLO);
	}

	void IDragHandler.OnDrag(PointerEventData IKDKPBFGCLO)
	{
		GNADAKIKALJ?.Invoke(IKDKPBFGCLO);
	}
}
