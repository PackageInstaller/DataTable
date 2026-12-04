using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

public class IOSPermissionManager : MonoSingleton<IOSPermissionManager>
{
	private Queue<Action> _callbackQueue = new Queue<Action>();

	private void Update()
	{
		Action action = default;
		while (_callbackQueue.TryDequeue(ref action))
		{
			action?.Invoke();
		}
	}

	private string GetPermissionString(IOSPermissionType type)
	{
		switch (type)
		{
		case IOSPermissionType.Microphone:
			return "microphone";
		case IOSPermissionType.Photos:
			return "photos";
		default:
			Debug.LogError($"[iOSPermissionManager] invalid type = {type}");
			return "microphone";
		}
	}

	private IOSPermissionType GetPermissionType(string typeStr)
	{
		if (!(typeStr == "microphone"))
		{
			if (typeStr == "photos")
			{
				return IOSPermissionType.Photos;
			}
			Debug.LogError("[iOSPermissionManager] invalid typeStr = " + typeStr);
			return IOSPermissionType.Microphone;
		}
		return IOSPermissionType.Microphone;
	}

	public void TryRequestPermission(IOSPermissionType iosPermissionType, Action<bool> callback)
	{
		AuthorizationStatus authorizationStatus = CheckPermission(iosPermissionType);
		if (authorizationStatus == AuthorizationStatus.NotDetermined)
		{
			RequestPermission(iosPermissionType, callback);
		}
		else
		{
			callback(authorizationStatus == AuthorizationStatus.Authorized);
		}
	}

	private void RequestPermission(IOSPermissionType type, Action<bool> callback)
	{
	}

	private AuthorizationStatus CheckPermission(IOSPermissionType type)
	{
		return AuthorizationStatus.Authorized;
	}

	protected override void Dispose()
	{
		_callbackQueue.Clear();
	}
}
