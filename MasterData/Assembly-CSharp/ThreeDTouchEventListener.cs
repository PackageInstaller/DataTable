using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ThreeDTouchEventListener : MonoBehaviour, IUpdateSelectedHandler, IEventSystemHandler, IPointerExitHandler
{
	public float ThreeDTouchThreshhold = 5f;

	public bool IsThreeDTouchTriggered;

	public event Action EventOnThreeDTouchTriggered;

	public void OnDisable()
	{
		IsThreeDTouchTriggered = false;
	}

	public void OnUpdateSelected(BaseEventData p1)
	{
		if (Input.touchCount > 0)
		{
			if (Input.touchPressureSupported)
			{
				Touch touch = Input.GetTouch(0);
				Debug.Log("Touch Pressure -- " + touch.pressure);
				if (touch.pressure > 5f && EventOnThreeDTouchTriggered != null && !IsThreeDTouchTriggered)
				{
					Debug.Log("3D touch on UI triggered!");
					IsThreeDTouchTriggered = true;
					EventOnThreeDTouchTriggered();
				}
				if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled || touch.phase == TouchPhase.Began)
				{
					Debug.Log("ThreeDTouchEventListener 3D touch ended");
					IsThreeDTouchTriggered = false;
				}
			}
		}
		else
		{
			IsThreeDTouchTriggered = false;
		}
	}

	public void OnPointerExit(PointerEventData p1)
	{
		Debug.Log("ThreeDTouchEventListener -- OnPointerExit");
		IsThreeDTouchTriggered = false;
	}
}
