using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIPassEvent : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[Flags]
	public enum DIAPKFOIEMM
	{
		PointerClick = 1
	}

	public DIAPKFOIEMM passEventFlag = DIAPKFOIEMM.PointerClick;

	public void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if ((passEventFlag & DIAPKFOIEMM.PointerClick) != 0)
		{
			OOFLHONFNPA(IKDKPBFGCLO, ExecuteEvents.pointerClickHandler);
		}
	}

	private GameObject OOFLHONFNPA<T>(BaseEventData DMLAAAJAFLL, ExecuteEvents.EventFunction<T> EPCOOECJFFH) where T : IEventSystemHandler
	{
		if (!(DMLAAAJAFLL is PointerEventData { pointerCurrentRaycast: var pointerCurrentRaycast } pointerEventData))
		{
			return null;
		}
		GameObject gameObject = (pointerCurrentRaycast.gameObject ? pointerEventData.pointerCurrentRaycast.gameObject : pointerEventData.pointerDrag);
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		list.Sort((RaycastResult hit1, RaycastResult hit2) => hit1.distance.CompareTo(hit2.distance));
		foreach (RaycastResult item in list)
		{
			GameObject gameObject2 = item.gameObject;
			if (!(gameObject2 == null) && !(gameObject2 == gameObject) && !(gameObject2 == base.gameObject))
			{
				GameObject eventHandler = ExecuteEvents.GetEventHandler<T>(gameObject2);
				if ((bool)eventHandler && !(eventHandler == base.gameObject) && !eventHandler.TryGetComponent<TouchPad>(out var _))
				{
					ExecuteEvents.Execute(eventHandler, DMLAAAJAFLL, EPCOOECJFFH);
					return eventHandler;
				}
			}
		}
		return null;
	}
}
