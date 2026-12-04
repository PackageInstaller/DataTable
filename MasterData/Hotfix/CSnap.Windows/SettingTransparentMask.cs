using System.Collections.Generic;
using CSnap.Client;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingTransparentMask : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IDragHandler, IBeginDragHandler, IEndDragHandler
{
	[HideInInspector]
	public GameObject ClickMask;

	[HideInInspector]
	public GameObject TipsGO;

	[HideInInspector]
	public Transform ButtonTip;

	public float clickThreshold = 10f;

	public float dragEndDelay = 0.1f;

	private Vector2 pointerDownPosition;

	private bool isDragging;

	private bool isOnSlider;

	private Slider currentSlider;

	public void OnBeginDrag(PointerEventData eventData)
	{
		isDragging = true;
		PassEventToHandler(eventData, ExecuteEvents.beginDragHandler);
	}

	public void OnDrag(PointerEventData eventData)
	{
		PassEventToHandler(eventData, ExecuteEvents.dragHandler);
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		PassEventToHandler(eventData, ExecuteEvents.endDragHandler);
		isDragging = false;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		pointerDownPosition = eventData.position;
		PassEventToHandler(eventData, ExecuteEvents.pointerDownHandler);
		if (currentSlider == null)
		{
			CheckForSlider(eventData);
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		PassEventToHandler(eventData, ExecuteEvents.pointerUpHandler);
		if (isOnSlider)
		{
			CloseThis();
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		PassEventToHandler(eventData, ExecuteEvents.pointerEnterHandler);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		PassEventToHandler(eventData, ExecuteEvents.pointerExitHandler);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!isDragging && !(Vector2.Distance(eventData.position, pointerDownPosition) > clickThreshold))
		{
			PassEventToHandler(eventData, ExecuteEvents.pointerClickHandler);
			CloseThis();
		}
	}

	private void PassEventToHandler<T>(PointerEventData eventData, ExecuteEvents.EventFunction<T> function) where T : IEventSystemHandler
	{
		if (isOnSlider)
		{
			ExecuteEvents.Execute(currentSlider.gameObject, eventData, function);
			return;
		}
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(eventData, list);
		foreach (RaycastResult item in list)
		{
			if (!(item.gameObject == gameObject))
			{
				Slider componentInParent = item.gameObject.GetComponentInParent<Slider>();
				if (componentInParent != null)
				{
					isOnSlider = true;
					currentSlider = componentInParent;
					ExecuteEvents.Execute(componentInParent.gameObject, eventData, function);
					break;
				}
				Transform transform = FindNearestHandler<T>(item.gameObject.transform);
				if (transform != null && !(transform == ButtonTip))
				{
					ExecuteEvents.Execute(transform.gameObject, eventData, function);
					break;
				}
			}
		}
	}

	private Transform FindNearestHandler<T>(Transform target) where T : IEventSystemHandler
	{
		if (target == null)
		{
			return null;
		}
		Transform transform = target;
		while (transform != null)
		{
			if (transform.GetComponent<T>() != null)
			{
				return transform;
			}
			transform = transform.parent;
		}
		return null;
	}

	public void CloseThis()
	{
		isOnSlider = false;
		currentSlider = null;
		isDragging = false;
		ButtonTip = null;
		UIUtils.SetActive(gameObject, flag: false);
		TipsGO?.SetActive(value: false);
		ClickMask?.SetActive(value: false);
	}

	private void CheckForSlider(PointerEventData eventData)
	{
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(eventData, list);
		foreach (RaycastResult item in list)
		{
			Slider componentInParent = item.gameObject.GetComponentInParent<Slider>();
			if (componentInParent != null)
			{
				isOnSlider = true;
				currentSlider = componentInParent;
				TipsGO.SetActive(value: false);
				break;
			}
		}
	}
}
