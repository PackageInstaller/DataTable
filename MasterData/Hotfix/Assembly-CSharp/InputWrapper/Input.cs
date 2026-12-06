using UnityEngine;

namespace InputWrapper;

public static class Input
{
	public static int touchCount => UnityEngine.Input.touchCount;

	private static Touch? fakeTouch => SimulateTouchWithMouse.Instance.FakeTouch;

	public static Touch[] touches => UnityEngine.Input.touches;

	public static bool GetButton(string buttonName)
	{
		return UnityEngine.Input.GetButton(buttonName);
	}

	public static bool GetButtonDown(string buttonName)
	{
		return UnityEngine.Input.GetButtonDown(buttonName);
	}

	public static bool GetButtonUp(string buttonName)
	{
		return UnityEngine.Input.GetButtonUp(buttonName);
	}

	public static bool GetMouseButton(int button)
	{
		return UnityEngine.Input.GetMouseButton(button);
	}

	public static bool GetMouseButtonDown(int button)
	{
		return UnityEngine.Input.GetMouseButtonDown(button);
	}

	public static bool GetMouseButtonUp(int button)
	{
		return UnityEngine.Input.GetMouseButtonUp(button);
	}

	public static Touch GetTouch(int index)
	{
		return UnityEngine.Input.GetTouch(index);
	}
}
