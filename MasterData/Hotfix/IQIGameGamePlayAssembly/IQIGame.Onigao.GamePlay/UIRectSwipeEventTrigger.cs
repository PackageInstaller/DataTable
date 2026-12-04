using System;
using IQIGame.Onigao.Game;
using Lean.Touch;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIRectSwipeEventTrigger : MonoBehaviour
{
	[SerializeField]
	private float minSwipeDistance = 300f;

	private Action _onSwipeLeft;

	private Action _onSwipeRight;

	private Action<float> _onDragRatioChanged;

	private RectTransform _rectTransform;

	private LeanFinger _activeFinger;

	private bool _isDragStarted;

	private RectTransform RectTransform
	{
		get
		{
			if (_rectTransform == null)
			{
				_rectTransform = transform as RectTransform;
			}
			return _rectTransform;
		}
	}

	private Camera EventCamera => ManagerCenter.UI.UICamera;

	public void RegisterSwipe(Action onSwipeLeft, Action onSwipeRight)
	{
		_onSwipeLeft = (Action)Delegate.Combine(_onSwipeLeft, onSwipeLeft);
		_onSwipeRight = (Action)Delegate.Combine(_onSwipeRight, onSwipeRight);
	}

	public void UnRegisterSwipe(Action onSwipeLeft, Action onSwipeRight)
	{
		_onSwipeLeft = (Action)Delegate.Remove(_onSwipeLeft, onSwipeLeft);
		_onSwipeRight = (Action)Delegate.Remove(_onSwipeRight, onSwipeRight);
	}

	public void RegisterDragRatio(Action<float> onDragRatioChanged)
	{
		_onDragRatioChanged = (Action<float>)Delegate.Combine(_onDragRatioChanged, onDragRatioChanged);
	}

	public void UnRegisterDragRatio(Action<float> onDragRatioChanged)
	{
		_onDragRatioChanged = (Action<float>)Delegate.Remove(_onDragRatioChanged, onDragRatioChanged);
	}

	private void OnEnable()
	{
		LeanTouch.OnFingerDown += OnFingerDown;
		LeanTouch.OnFingerUpdate += OnFingerUpdate;
		LeanTouch.OnFingerUp += OnFingerUp;
	}

	private void OnDisable()
	{
		LeanTouch.OnFingerDown -= OnFingerDown;
		LeanTouch.OnFingerUpdate -= OnFingerUpdate;
		LeanTouch.OnFingerUp -= OnFingerUp;
		ResetPointer();
	}

	private void OnFingerDown(LeanFinger finger)
	{
		if (_activeFinger == null && ContainsScreenPoint(finger.ScreenPosition))
		{
			_activeFinger = finger;
			_isDragStarted = false;
		}
	}

	private void OnFingerUpdate(LeanFinger finger)
	{
		if (finger == _activeFinger)
		{
			UpdatePointer(finger);
		}
	}

	private void OnFingerUp(LeanFinger finger)
	{
		if (finger == _activeFinger)
		{
			EndPointer(finger);
		}
	}

	private void UpdatePointer(LeanFinger finger)
	{
		if (CheckDragStarted(finger) && _onDragRatioChanged != null)
		{
			_onDragRatioChanged(GetDragRatio(finger.ScreenPosition));
		}
	}

	private void EndPointer(LeanFinger finger)
	{
		if (!CheckDragStarted(finger))
		{
			ResetPointer();
			return;
		}
		Vector2 vector = finger.ScreenPosition - finger.StartScreenPosition;
		_onDragRatioChanged?.Invoke(GetDragRatio(finger.ScreenPosition));
		if (vector.x > 0f)
		{
			_onSwipeLeft?.Invoke();
		}
		else
		{
			_onSwipeRight?.Invoke();
		}
		_onDragRatioChanged?.Invoke(0f);
		ResetPointer();
	}

	private void OnDestroy()
	{
		_onSwipeLeft = null;
		_onSwipeRight = null;
		_onDragRatioChanged = null;
		ResetPointer();
	}

	private float GetDragRatio(Vector2 position)
	{
		RectTransform rectTransform = RectTransform;
		if (rectTransform == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, position, EventCamera, out var localPoint))
		{
			return 0f;
		}
		Rect rect = rectTransform.rect;
		if (rect.width <= 0f)
		{
			return 0f;
		}
		return Mathf.InverseLerp(rect.xMin, rect.xMax, localPoint.x);
	}

	private bool CheckDragStarted(LeanFinger finger)
	{
		if (!_isDragStarted)
		{
			_isDragStarted = Mathf.Abs(finger.ScreenPosition.x - finger.StartScreenPosition.x) > minSwipeDistance;
		}
		return _isDragStarted;
	}

	private bool ContainsScreenPoint(Vector2 position)
	{
		RectTransform rectTransform = RectTransform;
		if (rectTransform != null)
		{
			return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, position, EventCamera);
		}
		return false;
	}

	private void ResetPointer()
	{
		_activeFinger = null;
		_isDragStarted = false;
	}
}
