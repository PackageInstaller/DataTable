#define LOG_PUBLISH
using System;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class SystemScreenShotListenerProxyAndroid : ISystemScreenShotListenerProxy
{
	private class ScreenShotListener : AndroidJavaProxy
	{
		private Action _callback;

		public ScreenShotListener()
			: base("com.blackt.share.OnScreenShotListener")
		{
		}

		public void SetCallback(Action callback)
		{
			_callback = callback;
		}

		private void handleMediaContentChange()
		{
			_callback?.Invoke();
		}
	}

	private const string LibPackageName = "com.blackt.share";

	private Action<string> _findNewScreenShotCallback;

	private bool _doRequestPermissionFlag;

	private bool _doFindScreenShotFlag;

	private ScreenShotListener _screenShotListener;

	private AndroidJavaObject _screenShotListenManager;

	public void Init()
	{
		if (_screenShotListenManager != null)
		{
			CSnapLogInstance.Error("android_screenShotListenManager init repeated!");
			return;
		}
		using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		using (AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
		{
			using AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.blackt.share.ScreenShotListenManager");
			_screenShotListener = new ScreenShotListener();
			_screenShotListenManager = androidJavaClass2.CallStatic<AndroidJavaObject>("newInstance", new object[1] { androidJavaObject });
			_screenShotListener.SetCallback(HandleMediaDataChanged);
		}
		_screenShotListenManager.Call("setListener", _screenShotListener);
		_screenShotListenManager.Call("startListen");
	}

	public void Dispose()
	{
		if (_screenShotListenManager != null)
		{
			StopListen();
			_screenShotListenManager.Dispose();
			_screenShotListenManager = null;
			_screenShotListener = null;
		}
	}

	public void OnApplicationPause(bool pauseStatus)
	{
		if (pauseStatus)
		{
			StopListen();
		}
		else
		{
			StartListen();
		}
	}

	public void MonoUpdate()
	{
		if (_doRequestPermissionFlag)
		{
			_doRequestPermissionFlag = false;
			MonoSingleton<PermissionManager>.Instance.RequestExternalReadPermission(OnPermissionResult);
		}
		if (_doFindScreenShotFlag)
		{
			_doFindScreenShotFlag = false;
			string text = _screenShotListenManager.Call<string>("DoFindScreenShot", Array.Empty<object>());
			if (!string.IsNullOrEmpty(text))
			{
				_findNewScreenShotCallback?.Invoke(text);
			}
		}
	}

	private void OnPermissionResult(bool enable)
	{
		if (enable)
		{
			_doFindScreenShotFlag = true;
		}
	}

	public void StartListen()
	{
		if (_screenShotListenManager != null)
		{
			_screenShotListenManager.Call("setListener", _screenShotListener);
			_screenShotListenManager.Call("startListen");
		}
	}

	public void StopListen()
	{
		if (_screenShotListenManager != null)
		{
			_screenShotListenManager.Call("stopListen");
		}
	}

	public void SetListenCallback(Action<string> callback)
	{
		_findNewScreenShotCallback = callback;
	}

	private void HandleMediaDataChanged()
	{
		lock (this)
		{
			_doRequestPermissionFlag = true;
		}
	}
}
