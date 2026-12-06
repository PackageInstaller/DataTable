using System;
using UnityEngine;

public class LoginNeteaseHelper
{
	private static string sdkLang;

	public static string questionUUID;

	public static string SdkLang
	{
		get
		{
			if (LoginNeteaseNoHot.Oversea.Equals("3"))
			{
				return "jp";
			}
			return "chs";
		}
	}

	private static void Log(string msg)
	{
		Debug.Log("netease auth ----------- " + msg);
	}

	public static bool CheckIsRoot()
	{
		return callJava<bool>("checkIsRoot", Array.Empty<object>());
	}

	public static string EngineVer()
	{
		return callJava<string>("engineVer", Array.Empty<object>());
	}

	private static T callJava<T>(string apiName, params object[] args)
	{
		Log("call java code: " + apiName);
		using AndroidJavaClass androidJavaClass = new AndroidJavaClass(LoginNeteaseNoHot.MainJavaClass);
		return androidJavaClass.CallStatic<T>(apiName, args);
	}
}
