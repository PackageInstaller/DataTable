using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.BJFramework.Runtime.UI;

[AddComponentMenu("UIExtend/ScrollViewEventHandler", 16)]
public class ScrollViewEventHandler : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	public event Action EventOnScrollViewClick;

	public void OnPointerDown(PointerEventData p1)
	{
		if (EventOnScrollViewClick != null)
		{
			EventOnScrollViewClick();
		}
	}
}
