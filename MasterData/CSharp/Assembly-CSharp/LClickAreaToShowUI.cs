using System.Collections.Generic;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.EventSystems;

[AddComponentMenu("LUI/LClickAreaToShowUI", 12)]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class LClickAreaToShowUI : UIBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerUpHandler
{
	public GameObject targetUI;

	public GameObject inverseUI;

	public GameObject dragEventUI;

	public bool fixedPosition;

	private RectTransform joyRect;

	private List<IBeginDragHandler> beginDragHandlerEvents = new List<IBeginDragHandler>();

	private List<IDragHandler> dragHandlerEvents = new List<IDragHandler>();

	private List<IEndDragHandler> endDragHandlerEvents = new List<IEndDragHandler>();

	private List<IPointerDownHandler> pointDownHandlerEvents = new List<IPointerDownHandler>();

	private List<IPointerUpHandler> pointUpHandlerEvents = new List<IPointerUpHandler>();

	private new void Start()
	{
		if (!(targetUI != null))
		{
			return;
		}
		targetUI.gameObject.SetActive(value: false);
		if (dragEventUI != null)
		{
			IBeginDragHandler[] components = dragEventUI.gameObject.GetComponents<IBeginDragHandler>();
			IDragHandler[] components2 = dragEventUI.gameObject.GetComponents<IDragHandler>();
			IEndDragHandler[] components3 = dragEventUI.gameObject.GetComponents<IEndDragHandler>();
			IPointerDownHandler[] components4 = dragEventUI.gameObject.GetComponents<IPointerDownHandler>();
			IPointerUpHandler[] components5 = dragEventUI.gameObject.GetComponents<IPointerUpHandler>();
			IBeginDragHandler[] array = components;
			foreach (IBeginDragHandler item in array)
			{
				beginDragHandlerEvents.Add(item);
			}
			IDragHandler[] array2 = components2;
			foreach (IDragHandler item2 in array2)
			{
				dragHandlerEvents.Add(item2);
			}
			IEndDragHandler[] array3 = components3;
			foreach (IEndDragHandler item3 in array3)
			{
				endDragHandlerEvents.Add(item3);
			}
			IPointerDownHandler[] array4 = components4;
			foreach (IPointerDownHandler item4 in array4)
			{
				pointDownHandlerEvents.Add(item4);
			}
			IPointerUpHandler[] array5 = components5;
			foreach (IPointerUpHandler item5 in array5)
			{
				pointUpHandlerEvents.Add(item5);
			}
		}
		joyRect = targetUI.GetComponent<RectTransform>();
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		ShowUIAtPosition(eventData.position);
		foreach (IPointerDownHandler pointDownHandlerEvent in pointDownHandlerEvents)
		{
			pointDownHandlerEvent.OnPointerDown(eventData);
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		foreach (IPointerUpHandler pointUpHandlerEvent in pointUpHandlerEvents)
		{
			pointUpHandlerEvent.OnPointerUp(eventData);
		}
		HideUI();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		HideUI();
	}

	private void ShowUIAtPosition(Vector2 screenPosition)
	{
		if (!(joyRect == null))
		{
			if (!fixedPosition)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(transform as RectTransform, screenPosition, CameraManager.uiCamera, out var localPoint);
				joyRect.anchoredPosition = localPoint;
			}
			joyRect.gameObject.SetActive(value: true);
			if (inverseUI != null)
			{
				inverseUI.gameObject.SetActive(value: false);
			}
		}
	}

	private void HideUI()
	{
		if (targetUI != null)
		{
			targetUI.gameObject.SetActive(value: false);
		}
		if (inverseUI != null)
		{
			inverseUI.gameObject.SetActive(value: true);
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		foreach (IBeginDragHandler beginDragHandlerEvent in beginDragHandlerEvents)
		{
			beginDragHandlerEvent.OnBeginDrag(eventData);
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		foreach (IDragHandler dragHandlerEvent in dragHandlerEvents)
		{
			dragHandlerEvent.OnDrag(eventData);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		foreach (IEndDragHandler endDragHandlerEvent in endDragHandlerEvents)
		{
			endDragHandlerEvent.OnEndDrag(eventData);
		}
	}
}
