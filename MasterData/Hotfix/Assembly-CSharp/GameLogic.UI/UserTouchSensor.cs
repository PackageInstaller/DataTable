using System;
using UnityEngine;

namespace GameLogic.UI;

public abstract class UserTouchSensor : MonoBehaviour
{
	private static readonly float _EDGE_SCALE_CHANGE_DISTANCE = 10f;

	private static readonly float _LONG_PRESS_TIMEINTERVAL = 0.6f;

	public float thresholdX = 20f;

	public float thresholdY = 20f;

	public float dragThreshold = 5f;

	protected bool pressed;

	protected bool longPressed;

	protected bool dragging;

	protected bool swipping;

	protected bool idle = true;

	private float _last2TouchDistance;

	private Vector2 _touchPos = Vector2.zero;

	private Vector2 _oriPos = Vector2.zero;

	private Vector2 _startPos = Vector2.zero;

	private float _pressTime;

	private bool _once;

	private float _idleTime;

	private float _idleHold;

	private bool _sunk;

	private Action _press;

	private Action _longPress;

	private Action _release;

	private Action _click;

	private Action<float> _swipeX;

	private Action<float> _swipeY;

	private Action<Vector2> _drag;

	private Action _dragStart;

	private Action<float> _scale;

	private Action<bool> _pressDown;

	private Action _recover;

	private Action _sink;

	protected virtual void Update()
	{
		if (Input.touchCount < 2)
		{
			_last2TouchDistance = 0f;
			if (pressed && Time.realtimeSinceStartup - _pressTime > _LONG_PRESS_TIMEINTERVAL)
			{
				if (!longPressed)
				{
					longPressed = true;
					_longPress?.Invoke();
					if (_once)
					{
						_pressTime = 0f;
						pressed = false;
						longPressed = false;
					}
				}
			}
			else if (dragging)
			{
				longPressed = true;
			}
		}
		else
		{
			Touch touch = Input.GetTouch(0);
			Touch touch2 = Input.GetTouch(1);
			float num = Vector2.Distance(touch.position, touch2.position);
			if (_last2TouchDistance == 0f)
			{
				_last2TouchDistance = num;
			}
			else if (Mathf.Abs(num - _last2TouchDistance) > _EDGE_SCALE_CHANGE_DISTANCE)
			{
				float obj = (num - _last2TouchDistance) / _EDGE_SCALE_CHANGE_DISTANCE;
				_scale?.Invoke(obj);
				_last2TouchDistance = num;
			}
		}
		if (!pressed && !longPressed && !dragging && !swipping)
		{
			if (!idle)
			{
				idle = true;
				_idleTime = Time.realtimeSinceStartup;
			}
			else if (Time.realtimeSinceStartup - _idleTime > _idleHold && !_sunk)
			{
				_sink?.Invoke();
				_sunk = true;
			}
		}
		else if (idle)
		{
			idle = false;
			_sunk = false;
			_recover?.Invoke();
		}
	}

	private void OnDrag(Vector2 delta)
	{
		if (Input.touchCount > 1)
		{
			return;
		}
		if (delta.magnitude > 0.2f && !swipping)
		{
			if (Mathf.Abs(UICamera.currentTouch.pos.x - _startPos.x) >= dragThreshold)
			{
				_dragStart?.Invoke();
			}
			dragging = true;
			_drag?.Invoke(delta);
		}
		else
		{
			dragging = false;
		}
		_oriPos = _touchPos;
		_touchPos = UICamera.currentTouch.pos;
	}

	private void OnPress(bool isPressed)
	{
		if (pressed != isPressed)
		{
			_pressDown?.Invoke(isPressed);
			if (isPressed)
			{
				_press?.Invoke();
			}
			else
			{
				if (!longPressed)
				{
					_click?.Invoke();
				}
				_release?.Invoke();
			}
			pressed = isPressed;
		}
		if (pressed)
		{
			_pressTime = Time.realtimeSinceStartup;
			_touchPos = UICamera.currentTouch.pos;
			_oriPos = _touchPos;
			_startPos = _touchPos;
			return;
		}
		if (!swipping && _pressTime > 0f)
		{
			Vector2 vector = UICamera.currentTouch.pos - _oriPos;
			if (Mathf.Abs(vector.x) > thresholdX && _swipeX != null)
			{
				swipping = true;
				_swipeX(vector.x);
			}
			if (Mathf.Abs(vector.y) > thresholdY && _swipeY != null)
			{
				swipping = true;
				_swipeY(vector.y);
			}
		}
		_pressTime = 0f;
		_startPos = Vector2.zero;
		dragging = false;
		longPressed = false;
	}

	public void RegisterIdleAction(float idleHold, Action sink, Action recover)
	{
		_idleHold = idleHold;
		_sink = sink;
		_recover = recover;
	}

	public void RegisterPressAction(Action press)
	{
		_press = press;
	}

	public void RegisterLongPressAction(Action press, bool once = false)
	{
		_longPress = press;
		_once = once;
	}

	public void RegisterReleaseAction(Action release)
	{
		_release = release;
	}

	public void RegisterClickAction(Action click)
	{
		_click = click;
	}

	public void RegisterDragAction(Action<Vector2> drag)
	{
		_drag = drag;
	}

	public void RegisterDragStartAction(Action dragStart)
	{
		_dragStart = dragStart;
	}

	public void RegisterScaleAction(Action<float> scale)
	{
		_scale = scale;
	}

	public void RegisterSwipeAction(Action<float> swipeX, Action<float> swipeY)
	{
		_swipeX = swipeX;
		_swipeY = swipeY;
	}

	public void RegisterPressSwitch(Action<bool> pressDown)
	{
		_pressDown = pressDown;
	}

	public void DoClick()
	{
		_click?.Invoke();
	}

	public void DoSwipe(float x, float y)
	{
		_swipeX?.Invoke(x);
		_swipeY?.Invoke(y);
	}
}
