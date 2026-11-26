using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.UI.Scenario;

public class DragCompleteDetector : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IDragHandler
{
	[SerializeField]
	private float _completeDistance = 100f;

	private Vector2 _beginPos;

	private float _maxDistance;

	private bool _pressed;

	public event Action OnDragComplete;

	public event Action OnStartDrag;

	public event Action OnDragFail;

	public void OnPointerDown(PointerEventData eventData)
	{
		_beginPos = eventData.position;
		_maxDistance = 0f;
		_pressed = true;
		OnStartDrag?.Invoke();
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (_pressed)
		{
			float num = Vector2.Distance(_beginPos, eventData.position);
			if (num > _maxDistance)
			{
				_maxDistance = num;
			}
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (_pressed)
		{
			_pressed = false;
			float num = Vector2.Distance(_beginPos, eventData.position);
			if (num > _maxDistance)
			{
				_maxDistance = num;
			}
			if (_maxDistance >= _completeDistance)
			{
				OnDragComplete?.Invoke();
			}
			else
			{
				OnDragFail?.Invoke();
			}
		}
	}
}
