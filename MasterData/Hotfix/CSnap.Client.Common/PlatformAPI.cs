using System;
using UnityEngine;

public static class PlatformAPI
{
	public static void Restart()
	{
		RestartAndroid();
	}

	private static void RestartAndroid()
	{
		using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getPackageManager", Array.Empty<object>()).Call<AndroidJavaObject>("getLaunchIntentForPackage", new object[1] { Application.identifier });
		androidJavaObject2.Call<AndroidJavaObject>("setFlags", new object[1] { 268468224 });
		androidJavaObject.Call("startActivity", androidJavaObject2);
		androidJavaObject.Call("finish");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("android.os.Process");
		int num = androidJavaClass2.CallStatic<int>("myPid", Array.Empty<object>());
		androidJavaClass2.CallStatic("killProcess", num);
	}

	public static void QuitApp()
	{
		Debug.LogError("QuitApp");
		Application.Quit();
	}

	public static void OpenWeb(string URL)
	{
		Application.OpenURL(URL);
	}
}
