using System;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public static class UIAdaptation
{
	public const float StandardWidth = 2340f;

	public const float StandardHeight = 1080f;

	public const float StandardRatio = 2.1666667f;

	public const float BackgroundRatio = 2f;

	private static readonly string[] TargetDevice = new string[4] { "Huawei", "Xiaomi", "Oppo", "Vivo" };

	public static float ScreenRatio => (float)Screen.width / (float)Screen.height;

	public static bool HasNotch
	{
		get
		{
			Rect safeArea = Screen.safeArea;
			if (!((float)Screen.width > safeArea.width) && !((float)Screen.height > safeArea.height))
			{
				return GetAndroidNotch();
			}
			return true;
		}
	}

	public static float AdaptationCanvasScaler()
	{
		return (ScreenRatio > 2.1666667f) ? 1 : 0;
	}

	public static Vector2 GenerateBackgroundCullSize(Vector2 referenceResolution)
	{
		if (ScreenRatio > 2f)
		{
			float x = referenceResolution.x;
			return new Vector2(x, x / 2f);
		}
		float y = referenceResolution.y;
		return new Vector2(y * 2f, y);
	}

	public static Vector2 GenerateMovieCullSize(Vector2 referenceResolution)
	{
		if (ScreenRatio > 2.1666667f)
		{
			float x = referenceResolution.x;
			return new Vector2(x, x / 2.1666667f);
		}
		float y = referenceResolution.y;
		return new Vector2(y * 2.1666667f, y);
	}

	public static Vector2 GenerateBackgroundStretchSize(Vector2 referenceResolution)
	{
		float screenRatio = ScreenRatio;
		if (screenRatio > 2.1666667f)
		{
			float y = referenceResolution.y;
			return new Vector2(y * screenRatio, y);
		}
		float x = referenceResolution.x;
		return new Vector2(x, x / screenRatio);
	}

	public static float GetDefaultNotchLeftOrTop()
	{
		if (HasNotch)
		{
			_ = Screen.safeArea;
			return GetAndroidStatusHeight() / (float)Screen.width * 100f;
		}
		return 0f;
	}

	public static float GetDefaultNotchRightOrBottom()
	{
		if (HasNotch)
		{
			_ = Screen.safeArea;
			return GetAndroidStatusHeight() / (float)Screen.width * 100f;
		}
		return 0f;
	}

	public static float GetAndroidStatusHeight()
	{
		return AndroidInterface.GetStatusHeight();
	}

	public static bool GetAndroidNotch()
	{
		string text = DeviceModel();
		if (!string.IsNullOrEmpty(text))
		{
			return AndroidInterface.CallStatic_FuncBool($"HasNotchIn{text}");
		}
		return false;
	}

	private static string DeviceModel()
	{
		string deviceModel = SystemInfo.deviceModel;
		string[] targetDevice = TargetDevice;
		foreach (string text in targetDevice)
		{
			if (deviceModel.Contains(text, StringComparison.OrdinalIgnoreCase))
			{
				return text;
			}
		}
		return null;
	}
}
