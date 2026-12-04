using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace IQIGame.Onigao.GamePlay;

public class UIDragRelay : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public Action<PointerEventData> onBeginDrag;

	public Action<PointerEventData> onDrag;

	public Action<PointerEventData> onEndDrag;

	public void OnBeginDrag(PointerEventData eventData)
	{
		onBeginDrag?.Invoke(eventData);
	}

	public void OnDrag(PointerEventData eventData)
	{
		onDrag?.Invoke(eventData);
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		onEndDrag?.Invoke(eventData);
	}
}
