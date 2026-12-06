using System;
using System.Reflection;
using LogEngine;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public static class GFInput
{
	private static bool _nativeResolved;

	private static bool _nativeAvailable;

	private static Func<int> _fnCurrentInputSource;

	private static Func<int> _fnCurrentInputMode;

	private static Func<int> _fnPointerMode;

	private static Func<bool> _fnMousePresent;

	private static Func<Vector3> _fnMousePosition;

	private static Func<Vector2> _fnMouseScrollDelta;

	private static Func<bool> _fnTouchSupported;

	private static Func<int> _fnTouchCount;

	private static Func<Touch[]> _fnTouches;

	private static Func<int, bool> _fnGetMouseButtonDown;

	private static Func<int, bool> _fnGetMouseButton;

	private static Func<int, bool> _fnGetMouseButtonUp;

	private static Func<int, Touch> _fnGetTouch;

	private static Func<string, float> _fnGetAxisRaw;

	private static Func<string, bool> _fnGetButtonDown;

	private const int InputModeGamepad = 3;

	private static readonly Touch[] VirtualTouchArray = new Touch[1];

	private static int _virtualUpdateFrame = -1;

	private static bool _virtualTouchValid;

	private static float _touchLogNextTime = -1f;

	private static bool IsPcPlatform => true;

	private static bool IsVirtualGamepadTouchMode
	{
		get
		{
			if (!IsPcPlatform)
			{
				return currentInputMode == 3;
			}
			return false;
		}
	}

	public static int currentInputMode
	{
		get
		{
			ResolveNative();
			if (_fnCurrentInputMode != null)
			{
				return _fnCurrentInputMode();
			}
			return 0;
		}
	}

	public static bool mousePresent
	{
		get
		{
			if (_fnMousePresent == null)
			{
				return Input.mousePresent;
			}
			return _fnMousePresent();
		}
	}

	public static Vector3 mousePosition
	{
		get
		{
			if (_fnMousePosition == null)
			{
				return Input.mousePosition;
			}
			return _fnMousePosition();
		}
	}

	public static Vector2 mouseScrollDelta
	{
		get
		{
			if (_fnMouseScrollDelta == null)
			{
				return Input.mouseScrollDelta;
			}
			return _fnMouseScrollDelta();
		}
	}

	public static bool touchSupported
	{
		get
		{
			if (IsVirtualGamepadTouchMode)
			{
				return true;
			}
			if (_fnTouchSupported == null)
			{
				return Input.touchSupported;
			}
			return _fnTouchSupported();
		}
	}

	public static int touchCount
	{
		get
		{
			int num = 0;
			if (IsVirtualGamepadTouchMode)
			{
				EnsureVirtualTouchUpdated();
				return _virtualTouchValid ? 1 : 0;
			}
			return (_fnTouchCount != null) ? _fnTouchCount() : Input.touchCount;
		}
	}

	public static Touch[] touches
	{
		get
		{
			if (IsVirtualGamepadTouchMode)
			{
				EnsureVirtualTouchUpdated();
				if (!_virtualTouchValid)
				{
					return Array.Empty<Touch>();
				}
				return VirtualTouchArray;
			}
			if (_fnTouches == null)
			{
				return Input.touches;
			}
			return _fnTouches();
		}
	}

	private static void ResolveNative()
	{
		if (_nativeResolved)
		{
			return;
		}
		_nativeResolved = true;
		try
		{
			Type type = Type.GetType("GFInputNative, GameAOTMain");
			if (type == null)
			{
				LoggerHelper.Info("[GFInput] ResolveNative not exsist");
				return;
			}
			_fnCurrentInputSource = GetProp<int>(type, "get_currentInputSource");
			_fnCurrentInputMode = GetProp<int>(type, "get_currentInputMode");
			_fnPointerMode = GetProp<int>(type, "get_pointerMode");
			_fnMousePresent = GetProp<bool>(type, "get_mousePresent");
			_fnMousePosition = GetProp<Vector3>(type, "get_mousePosition");
			_fnMouseScrollDelta = GetProp<Vector2>(type, "get_mouseScrollDelta");
			_fnTouchSupported = GetProp<bool>(type, "get_touchSupported");
			_fnTouchCount = GetProp<int>(type, "get_touchCount");
			_fnTouches = GetProp<Touch[]>(type, "get_touches");
			_fnGetMouseButtonDown = GetMethod<Func<int, bool>>(type, "GetMouseButtonDown");
			_fnGetMouseButton = GetMethod<Func<int, bool>>(type, "GetMouseButton");
			_fnGetMouseButtonUp = GetMethod<Func<int, bool>>(type, "GetMouseButtonUp");
			_fnGetTouch = GetMethod<Func<int, Touch>>(type, "GetTouch");
			_fnGetAxisRaw = GetMethod<Func<string, float>>(type, "GetAxisRaw");
			_fnGetButtonDown = GetMethod<Func<string, bool>>(type, "GetButtonDown");
			if (_fnGetMouseButtonDown == null)
			{
				LoggerHelper.Info("[GFInput] _fnGetMouseButtonDown不存在");
			}
			if (_fnMousePosition == null)
			{
				LoggerHelper.Info("[GFInput] _fnMousePosition不存在");
			}
			if (_fnGetTouch == null)
			{
				LoggerHelper.Info("[GFInput] _fnGetTouch不存在");
			}
			if (_fnTouchCount == null)
			{
				LoggerHelper.Info("[GFInput] _fnTouchCount不存在");
			}
			if (_fnTouches == null)
			{
				LoggerHelper.Info("[GFInput] _fnTouches不存在");
			}
			_nativeAvailable = true;
		}
		catch (Exception arg)
		{
			_nativeAvailable = false;
			LoggerHelper.Info($"[ResolveNative] 错误,{arg}");
		}
	}

	private static Func<T> GetProp<T>(Type type, string getterName)
	{
		MethodInfo method = type.GetMethod(getterName, BindingFlags.Static | BindingFlags.Public);
		if (method == null)
		{
			return null;
		}
		return (Func<T>)Delegate.CreateDelegate(typeof(Func<T>), method);
	}

	private static TDelegate GetMethod<TDelegate>(Type type, string name) where TDelegate : Delegate
	{
		MethodInfo method = type.GetMethod(name, BindingFlags.Static | BindingFlags.Public);
		if (method == null)
		{
			return null;
		}
		return (TDelegate)Delegate.CreateDelegate(typeof(TDelegate), method);
	}

	private static void EnsureVirtualTouchUpdated()
	{
		if (Time.frameCount != _virtualUpdateFrame)
		{
			_virtualUpdateFrame = Time.frameCount;
			bool mouseButtonDown = GetMouseButtonDown(0);
			bool mouseButton = GetMouseButton(0);
			bool mouseButtonUp = GetMouseButtonUp(0);
			_virtualTouchValid = mouseButtonDown | mouseButton | mouseButtonUp;
			if (_virtualTouchValid)
			{
				Vector3 vector = mousePosition;
				TouchPhase phase = ((!mouseButtonDown) ? ((!mouseButtonUp) ? TouchPhase.Stationary : TouchPhase.Ended) : TouchPhase.Began);
				VirtualTouchArray[0] = new Touch
				{
					fingerId = 1000,
					position = new Vector2(vector.x, vector.y),
					rawPosition = new Vector2(vector.x, vector.y),
					deltaPosition = Vector2.zero,
					deltaTime = Time.unscaledDeltaTime,
					tapCount = 1,
					phase = phase
				};
			}
		}
	}

	public static bool GetMouseButtonDown(int button)
	{
		if (_fnGetMouseButtonDown == null)
		{
			return Input.GetMouseButtonDown(button);
		}
		return _fnGetMouseButtonDown(button);
	}

	public static bool GetMouseButton(int button)
	{
		if (_fnGetMouseButton == null)
		{
			return Input.GetMouseButton(button);
		}
		return _fnGetMouseButton(button);
	}

	public static bool GetMouseButtonUp(int button)
	{
		if (_fnGetMouseButtonUp == null)
		{
			return Input.GetMouseButtonUp(button);
		}
		return _fnGetMouseButtonUp(button);
	}

	public static Touch GetTouch(int index)
	{
		if (IsVirtualGamepadTouchMode)
		{
			EnsureVirtualTouchUpdated();
			if (index == 0 && _virtualTouchValid)
			{
				return VirtualTouchArray[0];
			}
			return default;
		}
		if (_fnGetTouch == null)
		{
			return Input.GetTouch(index);
		}
		return _fnGetTouch(index);
	}

	public static float GetAxisRaw(string axisName)
	{
		if (_fnGetAxisRaw == null)
		{
			return Input.GetAxisRaw(axisName);
		}
		return _fnGetAxisRaw(axisName);
	}

	public static bool GetButtonDown(string buttonName)
	{
		if (_fnGetButtonDown == null)
		{
			return Input.GetButtonDown(buttonName);
		}
		return _fnGetButtonDown(buttonName);
	}

	public static void EnsureVirtualCursor()
	{
		try
		{
			ResolveNative();
			Type type = Type.GetType("GFInputNative, GameAOTMain");
			if (type == null)
			{
				Console.WriteLine("[EnsureVirtualCursor] 错误,GFInputNative - GameAOTMain 不存在");
			}
			MethodInfo methodInfo = type?.GetMethod("InitInputDriver", BindingFlags.Static | BindingFlags.Public);
			methodInfo?.Invoke(null, null);
			if (methodInfo == null)
			{
				Console.WriteLine("[EnsureVirtualCursor] 错误,GFInputNative - InitInputDriver 不存在");
			}
			Type type2 = Type.GetType("GFVirtualMouse, GameAOTMain");
			if (type2 == null)
			{
				Console.WriteLine("[EnsureVirtualCursor] 错误,virtualMouseType - GameAOTMain 不存在");
			}
			if (type2 != null)
			{
				Texture2D texture2D = Resources.Load<Texture2D>("Cursor/Icon_Mouse");
				Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect);
				object obj = type2.GetMethod("Create", BindingFlags.Static | BindingFlags.Public)?.Invoke(null, new object[3] { sprite, null, true });
				type2.GetMethod("SetShowOnlyForGamepad", BindingFlags.Instance | BindingFlags.Public)?.Invoke(obj, new object[1] { true });
			}
		}
		catch (Exception arg)
		{
			Console.WriteLine($"[EnsureVirtualCursor] 错误,{arg}");
		}
	}
}
