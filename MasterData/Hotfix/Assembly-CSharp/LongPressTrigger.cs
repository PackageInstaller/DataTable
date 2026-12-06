using GameLogic.Helper;
using UnityEngine;

public class LongPressTrigger : MonoBehaviour
{
	public static readonly float LONG_PRESS_THRESHOLD = 1f;

	public static readonly float LONG_PRESS_RATE_CHANGE = 0.05f;

	public static readonly float LONG_PRESS_RATE_START = 0.4f;

	public static readonly float LONG_PRESS_RATE_LIMIT = 0.05f;

	private float _pressTime;

	private float _tick;

	private float _rate = LONG_PRESS_RATE_START;

	public EventDelegate longPressAction;

	private UIEventTrigger _uieventTrigger;

	private void Awake()
	{
		_uieventTrigger = gameObject.SafeAddComponent<UIEventTrigger>();
		_uieventTrigger.onClick.Add(new EventDelegate(OnRelease));
		_uieventTrigger.onPress.Add(new EventDelegate(OnPress));
		_uieventTrigger.onHoverOut.Add(new EventDelegate(OnRelease));
		_uieventTrigger.onHoverOver.Add(new EventDelegate(OnRelease));
		_uieventTrigger.onRelease.Add(new EventDelegate(OnRelease));
	}

	private void Update()
	{
		if (_pressTime != 0f && Time.realtimeSinceStartup - _pressTime >= LONG_PRESS_THRESHOLD)
		{
			if (Time.realtimeSinceStartup - _tick >= _rate)
			{
				DoLongPress();
				_tick = Time.realtimeSinceStartup;
				_rate -= LONG_PRESS_RATE_CHANGE;
				_rate = Mathf.Max(_rate, LONG_PRESS_RATE_LIMIT);
			}
		}
		else
		{
			_tick = 0f;
			_rate = LONG_PRESS_RATE_START;
		}
	}

	private void DoLongPress()
	{
		longPressAction?.Execute();
	}

	private void DoPress()
	{
	}

	private void DoClick()
	{
	}

	private void DoRelease()
	{
	}

	public void OnPress()
	{
		_pressTime = Time.realtimeSinceStartup;
		DoPress();
	}

	public void OnRelease()
	{
		if (_pressTime != 0f && Time.realtimeSinceStartup - _pressTime < LONG_PRESS_THRESHOLD)
		{
			DoClick();
		}
		DoRelease();
		_pressTime = 0f;
	}
}
