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

	public void OnBeginDrag(PointerEventData _1)
	{
		startDragPt = _1.position;
	}

	public void OnDrag(PointerEventData _1)
	{
	}

	public void OnEndDrag(PointerEventData _1)
	{
		if (onSlide != null)
		{
			onSlide(_1.position.x - startDragPt.x);
		}
	}
}
