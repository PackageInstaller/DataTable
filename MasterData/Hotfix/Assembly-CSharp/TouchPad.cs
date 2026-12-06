using System.Runtime.CompilerServices;
using CommonFrameWork;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TouchPad : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IDragHandler, IPointerEnterHandler, IPointerExitHandler
{
	public OKLFCMFKKDP PointerDownHandler;

	[CompilerGenerated]
	private bool BKGFKBGDJBG__BackingField;

	public bool IHLGGKCOBDF
	{
		[CompilerGenerated]
		get
		{
			return BKGFKBGDJBG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BKGFKBGDJBG__BackingField = value;
		}
	}

	private GameObject OOFLHONFNPA<T>(BaseEventData DMLAAAJAFLL, ExecuteEvents.EventFunction<T> EPCOOECJFFH) where T : IEventSystemHandler
	{
		PointerEventData pointerEventData = DMLAAAJAFLL as PointerEventData;
		GameObject gameObject = pointerEventData.pointerCurrentRaycast.gameObject ?? pointerEventData.pointerDrag;
		if (Camera.main == null)
		{
			return null;
		}
		RaycastHit[] array = Physics.RaycastAll(Camera.main.ScreenPointToRay(pointerEventData.position), 5000f);
		array.Sort((RaycastHit hit1, RaycastHit hit2) => hit1.distance.CompareTo(hit2.distance));
		RaycastHit[] array2 = array;
		foreach (RaycastHit raycastHit in array2)
		{
			GameObject gameObject2 = raycastHit.collider.gameObject;
			if (!(gameObject2 != null) || !(gameObject2 != gameObject))
			{
				continue;
			}
			GameObject eventHandler = ExecuteEvents.GetEventHandler<T>(gameObject2);
			if ((bool)eventHandler)
			{
				if (eventHandler.TryGetComponent<TouchPad>(out var _))
				{
					return null;
				}
				ExecuteEvents.Execute(eventHandler, DMLAAAJAFLL, EPCOOECJFFH);
				return eventHandler;
			}
			if (gameObject2.TryGetComponent<Graphic>(out var component2) && component2.raycastTarget)
			{
				return null;
			}
		}
		return null;
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Right)
		{
			Singleton<KCKFAOPPOGK>.Instance.HMKAPIPMIPJ(IKDKPBFGCLO.position);
		}
		else if (IKDKPBFGCLO.button != PointerEventData.InputButton.Middle)
		{
			Singleton<KCKFAOPPOGK>.Instance.LPJJHDJELFO(IKDKPBFGCLO.position);
		}
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Right)
		{
			Singleton<KCKFAOPPOGK>.Instance.LIFMAKIDOIC(IKDKPBFGCLO.position);
		}
		else if (IKDKPBFGCLO.button != PointerEventData.InputButton.Middle)
		{
			Singleton<KCKFAOPPOGK>.Instance.PMKOKONONOB(IKDKPBFGCLO.position);
			OOFLHONFNPA(IKDKPBFGCLO, ExecuteEvents.pointerDownHandler);
		}
		PointerDownHandler?.Invoke(IKDKPBFGCLO);
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Right)
		{
			Singleton<KCKFAOPPOGK>.Instance.MPGHEACPBPN(IKDKPBFGCLO.position);
		}
		else if (IKDKPBFGCLO.button != PointerEventData.InputButton.Middle)
		{
			Singleton<KCKFAOPPOGK>.Instance.OnDrag(IKDKPBFGCLO.position);
		}
	}

	public TouchPad()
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

	public void OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		IHLGGKCOBDF = true;
	}

	public void OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		IHLGGKCOBDF = false;
	}

	public void DEMGDPBGADO(float HGHHDEFCNAF)
	{
		Singleton<KCKFAOPPOGK>.Instance.DJKKOBENJEK(this);
	}
}
