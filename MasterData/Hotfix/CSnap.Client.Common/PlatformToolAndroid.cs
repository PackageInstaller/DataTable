using System;
using UnityEngine;

public class PlatformToolAndroid : PlatformTool
{
	public override string GetOSName()
	{
		return "Android";
	}

	public override string GetAndroidId()
	{
		if (_androidId.Length == 0)
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity").Call<AndroidJavaObject>("getContentResolver", Array.Empty<object>());
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.provider.Settings$Secure");
			_androidId = androidJavaClass.CallStatic<string>("getString", new object[2] { androidJavaObject, "android_id" });
		}
		return _androidId;
	}

	public override string GetDeviceId()
	{
		if (_deviceId.Length == 0)
		{
			if (!string.IsNullOrEmpty(GetOaid()))
			{
				_deviceId = _oaid;
				return _deviceId;
			}
			if (!string.IsNullOrEmpty(GetAndroidId()))
			{
				_deviceId = _androidId;
				return _deviceId;
			}
			_deviceId = SystemInfo.deviceUniqueIdentifier;
		}
		return _deviceId;
	}
}
