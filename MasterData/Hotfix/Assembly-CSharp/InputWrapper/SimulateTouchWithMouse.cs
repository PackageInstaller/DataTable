using UnityEngine;

namespace InputWrapper;

internal class SimulateTouchWithMouse
{
	private static SimulateTouchWithMouse instance;

	private float lastUpdateTime;

	private Vector3 prevMousePos;

	private Touch? fakeTouch;

	public static SimulateTouchWithMouse Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new SimulateTouchWithMouse();
			}
			return instance;
		}
	}

	public Touch? FakeTouch
	{
		get
		{
			update();
			return fakeTouch;
		}
	}

	private void update()
	{
		if (Time.time != lastUpdateTime)
		{
			lastUpdateTime = Time.time;
			Vector3 mousePosition = UnityEngine.Input.mousePosition;
			Vector3 delta = mousePosition - prevMousePos;
			prevMousePos = mousePosition;
			fakeTouch = createTouch(getPhase(), delta);
		}
	}

	private static TouchPhase? getPhase()
	{
		if (UnityEngine.Input.GetMouseButtonDown(0))
		{
			return TouchPhase.Began;
		}
		if (UnityEngine.Input.GetMouseButton(0))
		{
			return TouchPhase.Moved;
		}
		if (UnityEngine.Input.GetMouseButtonUp(0))
		{
			return TouchPhase.Ended;
		}
		return null;
	}

	private static Touch? createTouch(TouchPhase? phase, Vector3 delta)
	{
		if (!phase.HasValue)
		{
			return null;
		}
		Vector3 mousePosition = UnityEngine.Input.mousePosition;
		return new Touch
		{
			phase = phase.Value,
			type = TouchType.Indirect,
			position = mousePosition,
			rawPosition = mousePosition,
			fingerId = 0,
			tapCount = 1,
			deltaTime = Time.deltaTime,
			deltaPosition = delta
		};
	}
}
