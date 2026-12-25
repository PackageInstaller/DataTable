using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SelectCardSlider : MonoBehaviour, IDragHandler, IEventSystemHandler, IEndDragHandler, IBeginDragHandler
{
	public Action<float> onSlide;

	public Vector2 startDragPt;

	private void Awake()
	{
		if (GetComponent<Image>() == null)
		{
			gameObject.AddComponent<EmptyImage>();
		}
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		startDragPt = p1.position;
	}

	public void OnDrag(PointerEventData p1)
	{
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (onSlide != null)
		{
			onSlide(p1.position.x - startDragPt.x);
		}
	}
}
