using System;
using UnityEngine;

namespace IQIGame.Onigao.GameAOT;

public static class AndroidInterface
{
	private static AndroidJavaObject _gameActivity;

	private static AndroidJavaClass _androidUtil;

	public static AndroidJavaObject GameActivity
	{
		get
		{
			if (_gameActivity == null)
			{
				_gameActivity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
			}
			return _gameActivity;
		}
	}

	public static AndroidJavaClass AndroidUtil
	{
		get
		{
			if (_androidUtil == null)
			{
				_androidUtil = new AndroidJavaClass("com.iqigame.IQIGameUtil");
			}
			return _androidUtil;
		}
	}

	public static int GetStatusHeight(int defaultValue = 0)
	{
		try
		{
			return AndroidUtil.CallStatic<int>("GetStatusHeight", Array.Empty<object>());
		}
		catch
		{
			return defaultValue;
		}
	}

	public static bool CallStatic_FuncBool(string method, bool defaultValue = false)
	{
		try
		{
			return AndroidUtil.CallStatic<bool>(method, Array.Empty<object>());
		}
		catch
		{
			return defaultValue;
		}
	}
}
