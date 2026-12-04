#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.Setting;
using UnityEngine;

namespace CSnap.Client;

public class ChannelSDKManager : MonoSingleton<ChannelSDKManager>
{
	private MicaSDKManager micaSDKManager;

	private bool _isGuest;

	private Action<bool> _signInLastAction;

	private Action _signOutLastAction;

	private Action<string, string> _guestBindAction;

	private Action<string> _antiAddictionOutAction;

	private Action<bool> _payFinishAction;

	private Action<MicaUserInfo> _accountInfoRefreshAction;

	public bool IsGuest
	{
		get
		{
			return _isGuest;
		}
		set
		{
			_isGuest = value;
		}
	}

	public void ShowLogText(string sdk, string text)
	{
		Debug.Log("[SDK][" + sdk + "] " + text);
	}

	public void InitByZoneId(int zoneId)
	{
		ShowLogText("Manager", $"Init ByZoneId：{zoneId}");
		if (micaSDKManager == null)
		{
			micaSDKManager = new MicaSDKManager();
			Transform transform = base.transform.Find("MicaSDKListener");
			if (transform == null)
			{
				transform = new GameObject("MicaSDKListener").transform;
				transform.SetParent(base.transform);
			}
			MicaSDKListener micaSDKListener = transform.gameObject.GetComponent<MicaSDKListener>();
			if (micaSDKListener == null)
			{
				micaSDKListener = transform.gameObject.AddComponent<MicaSDKListener>();
			}
			micaSDKManager?.SetInitCallBack(SDKInitCallback);
			micaSDKManager?.SetSignInCallBack(SDKSignInCallback);
			micaSDKManager?.SetSignOutCallBack(SDKSignOutCallback);
			micaSDKManager?.SetGuestBindCallback(SDKGuestBindCallback);
			micaSDKManager?.SetAccountInfoRefreshCallback(SDKAccountInfoRefreshCallback);
			micaSDKManager?.SetAntiAddictionOutCallback(SDKAntiAddictionOutCallback);
			micaSDKManager?.SetPayFinishCallback(SDKPayFinishCallback);
			ShowLogText("Manager", $"Mica Init：Language:{RuntimeSetting<LocalizationSetting>.inst.languageSelectType}, zoneId{zoneId}.");
			micaSDKManager?.Init(RuntimeSetting<LocalizationSetting>.inst.languageSelectType, RuntimeSetting<GameSetting>.inst.GetMicaHttpConfigByZoneId(zoneId), micaSDKListener);
			ShowLogText("Mica", "micaSDKManager.Init");
			MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Start_Game();
		}
		ChangeSDKLanguage(RuntimeSetting<LocalizationSetting>.inst.languageSelectType);
	}

	public bool GetIsGuest()
	{
		return micaSDKManager.UserInfo.IS_GUEST == 1;
	}

	public string GetAccountType()
	{
		return micaSDKManager.UserInfo.THIRD_PLATFORM;
	}

	public string GetUserToken()
	{
		return micaSDKManager.LastUserToken;
	}

	public void ChangeSDKServer(int zoneId)
	{
		micaSDKManager?.ChangeSDKServerForX(RuntimeSetting<GameSetting>.inst.GetMicaHttpConfigByZoneId(zoneId));
	}

	protected override void Dispose()
	{
		micaSDKManager?.Dispose();
		_accountInfoRefreshAction = null;
		_signInLastAction = null;
		_signOutLastAction = null;
		_guestBindAction = null;
		_antiAddictionOutAction = null;
		_payFinishAction = null;
	}

	private void OnApplicationPause(bool pauseStatus)
	{
	}

	public void ChannelSignIn()
	{
		ShowLogText("Manager", "ChannelSignIn");
		ShowLogText("MicaSDK", "micaSDKManager.Login");
		micaSDKManager.Login();
	}

	public void ChannelSignInSilently()
	{
		ShowLogText("Manager", "ChannelSignInSilently");
		micaSDKManager?.Login();
	}

	public void ChannelSignOut()
	{
		ShowLogText("Manager", "ChannelSignOut");
		micaSDKManager?.Logout();
	}

	public string GetUserData(out string IdToken, out string UserId, out string PlatformId)
	{
		MicaUserInfo userInfo = micaSDKManager.UserInfo;
		if (userInfo == null)
		{
			IdToken = "";
			UserId = "";
			PlatformId = "";
			return "";
		}
		IdToken = userInfo.ACCESS_TOKEN;
		UserId = userInfo.OPEN_ID;
		PlatformId = userInfo.SUNBORN_PLATFORM_ID.ToString();
		return userInfo.ACCOUNT;
	}

	public string? GetUserEmail()
	{
		return micaSDKManager.UserInfo?.ACCOUNT;
	}

	public string GetUserPhoneNumber()
	{
		return null;
	}

	public bool IsCustomerServiceMsg()
	{
		return micaSDKManager.CustomServiceNewMsg;
	}

	public void CheckCustomerServiceMsg()
	{
		ShowLogText("Manager", "CheckCustomerServiceMsg");
		micaSDKManager?.CheckCustomNewMsg();
	}

	public void ClearCustomerServiceMsg()
	{
		ShowLogText("Manager", "CheckCustomerServiceMsg");
		micaSDKManager.CustomServiceNewMsg = false;
	}

	public void OpenCustomerService()
	{
		ShowLogText("Manager", "OpenCustomerService");
		micaSDKManager?.EnterCustomService();
	}

	public void OpenUserZone()
	{
		ShowLogText("Manager", "OpenUserZone");
		micaSDKManager?.UserCenter();
	}

	public void ChangeSDKLanguage(string keyCode)
	{
		ShowLogText("Manager", "ChangeSDKLanguage");
		micaSDKManager?.ChangeSDKLanguage(keyCode);
	}

	public void UserAgreement()
	{
		ShowLogText("Manager", "UserAgreement");
		micaSDKManager?.UserAgreement();
	}

	public void AccountSwitch()
	{
		ShowLogText("Manager", "AccountSwitch");
		micaSDKManager?.AccountSwitch();
	}

	public void Pay(string payParam)
	{
		ShowLogText("Manager", "Pay");
		if (micaSDKManager != null)
		{
			micaSDKManager.Pay(payParam);
		}
	}

	private void OnChannelSignIn(bool success)
	{
		ShowLogText("Manager", "OnChannelSignIn");
		_signInLastAction?.Invoke(success);
	}

	private void OnChannelSignOut()
	{
		ShowLogText("Manager", "OnChannelSignOut");
		_signOutLastAction?.Invoke();
	}

	private void OnChannelGuestBind(string newOpenId, string newPlatformId)
	{
		ShowLogText("Manager", "OnChannelGuestBind NewOpenId:" + newOpenId + ", NewPlatformId:" + newPlatformId + ".");
		_guestBindAction?.Invoke(newOpenId, newPlatformId);
	}

	private void OnAntiAddictionOutCallback(string newOpenId)
	{
		ShowLogText("Manager", "OnAntiAddictionOutCallback");
		_antiAddictionOutAction?.Invoke(newOpenId);
	}

	private void OnPayFinishCallback(bool payFinish)
	{
		ShowLogText("Manager", "OnPayFinishCallback");
		_payFinishAction?.Invoke(payFinish);
	}

	public void SDKInitCallback()
	{
		ShowLogText("Manager", "SDKInitCallback");
	}

	public void SDKSignInCallback(bool success)
	{
		ShowLogText("Manager", "SDKSignInCallback");
		OnChannelSignIn(success);
	}

	public void SDKSignOutCallback()
	{
		ShowLogText("Manager", "SDKSignOutCallback");
		OnChannelSignOut();
	}

	public void SDKGuestBindCallback(string newOpenId, string newPlatformId)
	{
		ShowLogText("Manager", "SDKGuestBindCallback NewOpenId:" + newOpenId + ", NewPlatformId:" + newPlatformId + ".");
		OnChannelGuestBind(newOpenId, newPlatformId);
	}

	public void SDKAntiAddictionOutCallback(string newOpenId)
	{
		ShowLogText("Manager", "SDKAntiAddictionOutCallback");
		OnAntiAddictionOutCallback(newOpenId);
	}

	public void SDKPayFinishCallback(bool payFinish)
	{
		ShowLogText("Manager", "SDKPayFinishCallback");
		OnPayFinishCallback(payFinish);
	}

	public void SetSignInCallBack(Action<bool> cb)
	{
		_signInLastAction = cb;
	}

	public void SetSignOutCallBack(Action cb)
	{
		_signOutLastAction = cb;
	}

	public void SetGuessBindCallBack(Action<string, string> cb)
	{
		_guestBindAction = cb;
	}

	public void SetAntiAddictionOutCallBack(Action<string> cb)
	{
		_antiAddictionOutAction = cb;
	}

	public void SetPayFinishCallBack(Action<bool> cb)
	{
		_payFinishAction = cb;
	}

	private void OnAccountInfoRefresh(MicaUserInfo userInfo)
	{
		ShowLogText("Manager", "OnAccountInfoRefresh");
		_accountInfoRefreshAction?.Invoke(userInfo);
	}

	public void SDKAccountInfoRefreshCallback(MicaUserInfo userInfo)
	{
		ShowLogText("Manager", "SDKAccountInfoRefreshCallback");
		OnAccountInfoRefresh(userInfo);
	}

	public void SetAccountInfoRefreshCallBack(Action<MicaUserInfo> cb)
	{
		_accountInfoRefreshAction = cb;
	}

	public void StatsEventPreSet(string eventName, string jsonData)
	{
		CSnapLogInstance.Publish("[DataAnalyticsManager] StatsEventPreSet Start eventName:" + eventName + " jsonData:" + jsonData);
		micaSDKManager.StatsEventPreSet(eventName, jsonData);
	}
}
