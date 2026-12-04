#define LOG_PUBLISH
using System;
using System.Collections;
using CSnap.Core;
using NetEase;
using UnityEngine;

namespace CSnap.Client;

public class YiDunSDKManager : MonoSingleton<YiDunSDKManager>
{
	private class MyGetToken : GetTokenCallback
	{
		public void onResult(AntiCheatResult antiCheatResult)
		{
			_code = antiCheatResult.code;
			if (_code == AntiCheatResult.OK)
			{
				_token = antiCheatResult.token;
			}
			else
			{
				Log.Error($"[YiDunSDKManager] MyGetToken Failed, code = {_code}");
			}
			_gettingToken = false;
			_callback?.Invoke(_code, _token, 1);
		}
	}

	public const int GetTokenSucceedCode = 200;

	private const string ProductId = "YD00896866025320";

	private const string AndroidBussinessID = "1332c454495a1578b681a5413d35c994";

	private const string IOSBussinessID = "34dfc4d70bee35836bda5915c92454a5";

	private static string _token;

	private static int _code;

	private static bool _gettingToken;

	private bool _loginFlag;

	private static Action<int, string, int> _callback;

	private void _InitAndroid()
	{
		HTProtectConfig hTProtectConfig = new HTProtectConfig();
		hTProtectConfig.setServerType(1);
		hTProtectConfig.setChannel("default-android");
		NetSecProtect.init("YD00896866025320", null, hTProtectConfig);
	}

	private void _LoginAndroid(uint roleId, string roleAccount)
	{
		string text = roleId.ToString();
		NetSecProtect.setRoleInfo("1332c454495a1578b681a5413d35c994", text, string.Empty, text, string.Empty, 0, string.Empty);
	}

	private void _LogoutAndroid()
	{
		NetSecProtect.logOut();
	}

	private IEnumerator _GetTokenCoAndroid()
	{
		_gettingToken = true;
		NetSecProtect.getTokenAsync(3000, "1332c454495a1578b681a5413d35c994", new MyGetToken());
		yield return new WaitUntil(() => !_gettingToken);
	}

	protected override void Init()
	{
		_InitAndroid();
	}

	public void Login(uint roleId, string roleAccount)
	{
		if (_loginFlag)
		{
			Logout();
		}
		_LoginAndroid(roleId, roleAccount);
		_loginFlag = true;
	}

	public void Logout()
	{
		_LogoutAndroid();
		_loginFlag = false;
	}

	protected override void Dispose()
	{
		_gettingToken = false;
		Logout();
	}

	public IEnumerator GetTokenAsync(Action<int, string, int> callback)
	{
		_callback = callback;
		if (_gettingToken)
		{
			CSnapLogInstance.Error("[YiDunSDKManager] Start GetTokenAsync during getting token");
		}
		else
		{
			yield return _GetTokenCoAndroid();
		}
	}
}
