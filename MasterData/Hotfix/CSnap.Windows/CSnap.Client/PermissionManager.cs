using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;
using UnityEngine.Android;

namespace CSnap.Client;

public class PermissionManager : MonoSingleton<PermissionManager>
{
	private const string ReadMediaImages = "android.permission.READ_MEDIA_IMAGES";

	private Dictionary<string, Action<bool>> _callbackMap = new Dictionary<string, Action<bool>>();

	private PermissionCallbacks _callbacks;

	private int _androidSdkLevel = -1;

	protected override void Init()
	{
		_callbacks = new PermissionCallbacks();
		_callbacks.PermissionDenied += CallbacksOnPermissionDenied;
		_callbacks.PermissionGranted += CallbacksPermissionGranted;
		_callbacks.PermissionDeniedAndDontAskAgain += CallbacksPermissionDeniedAndDontAskAgain;
		_androidSdkLevel = GetAndroidSDKLevel();
	}

	protected override void Dispose()
	{
		_callbackMap.Clear();
		_androidSdkLevel = -1;
	}

	private int GetAndroidSDKLevel()
	{
		using AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build$VERSION");
		return androidJavaClass.GetStatic<int>("SDK_INT");
	}

	public void RequestMicPermission(Action<bool> callback)
	{
		TryRequestPermission("android.permission.RECORD_AUDIO", callback);
	}

	public void RequestExternalReadPermission(Action<bool> callback)
	{
		if (_androidSdkLevel < 33)
		{
			TryRequestPermission("android.permission.READ_EXTERNAL_STORAGE", callback);
		}
		else
		{
			TryRequestPermission("android.permission.READ_MEDIA_IMAGES", callback);
		}
	}

	public void RequestExternalWritePermission(Action<bool> callback)
	{
		if (_androidSdkLevel < 33)
		{
			TryRequestPermission("android.permission.WRITE_EXTERNAL_STORAGE", callback);
		}
		else
		{
			callback(obj: true);
		}
	}

	private void TryRequestPermission(string type, Action<bool> callback)
	{
		if (Permission.HasUserAuthorizedPermission(type))
		{
			callback(obj: true);
			return;
		}
		_callbackMap.set_Item(type, callback);
		Permission.RequestUserPermission(type, _callbacks);
	}

	private void CallbacksOnPermissionDenied(string obj)
	{
		if (_callbackMap.Remove(obj, out var value))
		{
			value(obj: false);
		}
	}

	private void CallbacksPermissionGranted(string obj)
	{
		if (_callbackMap.Remove(obj, out var value))
		{
			value(obj: true);
		}
	}

	private void CallbacksPermissionDeniedAndDontAskAgain(string obj)
	{
		if (_callbackMap.Remove(obj, out var value))
		{
			value(obj: false);
		}
	}
}
