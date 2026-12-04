using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIDragable : UIComponentBase, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerDownHandler
{
	[Header("保持拖拽点击位置")]
	public bool isPrecision = true;

	[Header("控制在屏幕范围内")]
	public bool isLimitedByScreen;

	private Vector3 _offect;

	private RectTransform _rectTransform;

	private bool _isDraging;

	private Button _btn;

	protected override void Awake()
	{
		base.Awake();
		_rectTransform = transform as RectTransform;
		TryGetComponent<Button>(out _btn);
	}

	public Rect GetCurScreenRect(Camera camera)
	{
		Rect rect = _rectTransform.rect;
		Vector3 worldPoint = _rectTransform.localToWorldMatrix.MultiplyPoint3x4(rect.min);
		Vector3 worldPoint2 = _rectTransform.localToWorldMatrix.MultiplyPoint3x4(rect.max);
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(camera, worldPoint);
		Vector2 vector2 = RectTransformUtility.WorldToScreenPoint(camera, worldPoint2);
		return new Rect(vector.x, vector.y, vector2.x - vector.x, vector2.y - vector.y);
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (isPrecision)
		{
			RectTransformUtility.ScreenPointToWorldPointInRectangle(_rectTransform, eventData.position, eventData.pressEventCamera, out var worldPoint);
			_offect = transform.position - worldPoint;
		}
		else
		{
			_offect = Vector3.zero;
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (!_isDraging)
		{
			OnPointerDown(eventData);
		}
		_isDraging = true;
		if (_btn != null)
		{
			_btn.enabled = false;
		}
		SetDraggedPosition(eventData);
	}

	public void OnDrag(PointerEventData eventData)
	{
		SetDraggedPosition(eventData);
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		SetDraggedPosition(eventData);
		if (_btn != null)
		{
			_btn.enabled = true;
		}
		_isDraging = false;
		_offect = default;
	}

	private void SetDraggedPosition(PointerEventData eventData)
	{
		if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(_rectTransform, eventData.position, eventData.pressEventCamera, out var worldPoint))
		{
			return;
		}
		_rectTransform.position = worldPoint + _offect;
		if (isLimitedByScreen)
		{
			Rect curScreenRect = GetCurScreenRect(eventData.pressEventCamera);
			Vector2 position = curScreenRect.position;
			if (curScreenRect.xMin < 0f)
			{
				position.x = 0f;
			}
			else if (curScreenRect.xMax > (float)Screen.width)
			{
				position.x = (float)Screen.width - curScreenRect.width;
			}
			if (curScreenRect.yMin < 0f)
			{
				position.y = 0f;
			}
			else if (curScreenRect.yMax > (float)Screen.height)
			{
				position.y = (float)Screen.height - curScreenRect.height;
			}
			if (position != curScreenRect.position)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(_rectTransform.parent as RectTransform, position, eventData.pressEventCamera, out var localPoint);
				Vector2 vector = _rectTransform.rect.size * _rectTransform.localScale;
				Vector2 pivot = _rectTransform.pivot;
				Vector2 vector2 = new Vector2(pivot.x * vector.x, pivot.y * vector.y);
				localPoint += vector2;
				_rectTransform.localPosition = localPoint;
			}
		}
	}
}
