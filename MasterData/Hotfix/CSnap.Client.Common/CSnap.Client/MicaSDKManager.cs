using System;
using CSnap.Core;
using CSnap.Setting;
using Newtonsoft.Json;
using UnityEngine;

namespace CSnap.Client;

public class MicaSDKManager
{
	private string _macInfo;

	private string _uuidInfo;

	private MicaUserInfo _userInfo;

	private MicaSDKListener micaSDKListener;

	private Action initCallBack;

	private Action<bool> signInCallBack;

	private Action signOutCallBack;

	private Action<string, string> guestBindCallback;

	private Action<MicaUserInfo> accountInfoRefreshCallback;

	private Action<string> antiAddictionOutCallback;

	private Action<bool> payFinishCallback;

	public bool CustomServiceNewMsg;

	public string LastUserToken;

	public MicaUserInfo UserInfo => _userInfo;

	public void Init(string languageCode, GameSetting.MicaHttpConfig config, MicaSDKListener listener)
	{
		ShowLogText("Init");
		micaSDKListener = listener;
		SetFunction();
		string lANGUAGE_TYPE = _getSDKLanguage(languageCode);
		MicaSDKHelper.MicaUserLoginData micaUserLoginData = new MicaSDKHelper.MicaUserLoginData
		{
			GAME_NAME = config.GAME_NAME,
			GAME_CHANNEL_ID = config.GAME_CHANNEL_ID,
			SDK_ACCOUNT_BASE_URL = config.SDK_ACCOUNT_BASE_URL,
			SDK_OTHER_BASE_URL = config.SDK_OTHER_BASE_URL,
			SDK_PAY_BASE_URL = config.SDK_PAY_BASE_URL,
			SDK_CONFIG_BASE_URL = config.SDK_CONFIG_BASE_URL,
			SDK_CS_BASE_URL = config.SDK_CS_BASE_URL,
			SDK_CS_OSS_URL = config.SDK_CS_OSS_URL,
			LANGUAGE_TYPE = lANGUAGE_TYPE,
			EXTEND = config.EXTEND
		};
		ShowLogText("MicaUserLoginDataConfig:GAME_NAME:" + micaUserLoginData.GAME_NAME + "\nGAME_CHANNEL_ID:" + micaUserLoginData.GAME_CHANNEL_ID + "\nSDK_ACCOUNT_BASE_URL:" + micaUserLoginData.SDK_ACCOUNT_BASE_URL + "\nSDK_OTHER_BASE_URL:" + micaUserLoginData.SDK_OTHER_BASE_URL + "\nSDK_PAY_BASE_URL:" + micaUserLoginData.SDK_PAY_BASE_URL + "\nSDK_CONFIG_BASE_URL:" + micaUserLoginData.SDK_CONFIG_BASE_URL + "\nSDK_CS_BASE_URL:" + micaUserLoginData.SDK_CS_BASE_URL + "\nSDK_CS_OSS_URL:" + micaUserLoginData.SDK_CS_OSS_URL + "\nLANGUAGE_TYPE:" + micaUserLoginData.LANGUAGE_TYPE + "\nEXTEND:" + micaUserLoginData.EXTEND + "\n");
		MicaSDKAgent.Init(JsonConvert.SerializeObject(micaUserLoginData));
	}

	public void GetUserToken()
	{
		MicaSDKAgent.GetUserToken();
	}

	public void SetFunction()
	{
		micaSDKListener.onInit = OnInit;
		micaSDKListener.onGetUserToken = OnGetUserToken;
		micaSDKListener.onLogin = OnLogin;
		micaSDKListener.onAccountInfoRefresh = OnAccountInfoRefresh;
		micaSDKListener.onRegister = OnRegister;
		micaSDKListener.onLogout = OnLogout;
		micaSDKListener.onAccountSwitch = OnAccountSwitch;
		micaSDKListener.onGuestBindPhoneSwitch = OnGuestBindPhoneSwitch;
		micaSDKListener.onAntiAddictionOut = OnAntiAddictionOut;
		micaSDKListener.onHaveNewMsg = OnHaveNewMsg;
		micaSDKListener.onPayFinish = OnPayFinish;
		micaSDKListener.onGetGameResUrls = OnGetGameResUrls;
		micaSDKListener.onGetCollectRes = OnGetCollectRes;
		micaSDKListener.onSDKClosed = OnSDKClosed;
		micaSDKListener.onChangeSDKServerForX = OnChangeSDKServerForX;
	}

	public void Dispose()
	{
		if (micaSDKListener != null)
		{
			micaSDKListener.onInit = null;
			micaSDKListener.onLogin = null;
			micaSDKListener.onAccountInfoRefresh = null;
			micaSDKListener.onRegister = null;
			micaSDKListener.onLogout = null;
			micaSDKListener.onAccountSwitch = null;
			micaSDKListener.onGuestBindPhoneSwitch = null;
			micaSDKListener.onAntiAddictionOut = null;
			micaSDKListener.onHaveNewMsg = null;
			micaSDKListener.onPayFinish = null;
			micaSDKListener.onGetGameResUrls = null;
			micaSDKListener.onGetCollectRes = null;
			micaSDKListener.onSDKClosed = null;
		}
		micaSDKListener = null;
	}

	private void ShowLogText(string text)
	{
		MonoSingleton<ChannelSDKManager>.Instance.ShowLogText("Mica", text);
	}

	public void Login()
	{
		MicaSDKAgent.Login();
	}

	public void Logout()
	{
		MicaSDKAgent.Logout();
	}

	public void UserCenter()
	{
		MicaSDKAgent.UserCenter();
	}

	public void AccountSwitch()
	{
		MicaSDKAgent.AccountSwitch();
	}

	public void UserAgreement()
	{
		MicaSDKAgent.UserAgreement();
	}

	public void RealNameAuth()
	{
		MicaSDKAgent.RealNameAuth();
	}

	public void ExitGame()
	{
		MicaSDKAgent.ExitGame();
	}

	public void RequestPermissionsNecessary()
	{
		MicaSDKAgent.RequestPermissionsNecessary();
	}

	public void RequestPermissionsOptional()
	{
		MicaSDKAgent.RequestPermissionsOptional();
	}

	public void Track(string eventType, string eventDataJB)
	{
		MicaSDKAgent.Track(eventType, eventDataJB);
	}

	public void EnterCustomService()
	{
		MicaSDKAgent.EnterCustomService();
	}

	public void CheckCustomNewMsg()
	{
		MicaSDKAgent.CheckCustomNewMsg();
	}

	public void Pay(string payParam)
	{
		ShowLogText("Pay payParam:" + payParam);
		MicaSDKAgent.Pay(payParam);
	}

	public void GetGameResUrls(string curVersion)
	{
		ShowLogText("GetGameResUrls curVersion:" + curVersion);
		MicaSDKAgent.GetGameResUrls(curVersion);
	}

	public void GetCollectRes(string curVersion)
	{
		ShowLogText("GetCollectRes curVersion:" + curVersion);
		MicaSDKAgent.GetCollectRes(curVersion);
	}

	public void AppReview()
	{
		MicaSDKAgent.AppReview();
	}

	public void StatsEventPreSet(string eventName, string eventValuesJson)
	{
		MicaSDKAgent.StatsEventPreSet(eventName, eventValuesJson);
	}

	public void StatsEventCustomSet(string eventNamesJson, string eventValuesJson)
	{
		MicaSDKAgent.StatsEventPreSet(eventNamesJson, eventValuesJson);
	}

	private string _getSDKLanguage(string languageCode)
	{
		if (!MicaSDKHelper.lanCheckKey.TryGetValue(languageCode, out var value))
		{
			return "en";
		}
		return value;
	}

	public void ChangeSDKLanguage(string languageCode)
	{
		MicaSDKAgent.ChangeSDKLanguage(_getSDKLanguage(languageCode));
	}

	public void ChangeSDKServerForX(GameSetting.MicaHttpConfig config)
	{
		MicaSDKAgent.ChangeSDKServerForX(JsonConvert.SerializeObject(new MicaSDKHelper.MicaUserSwitchData
		{
			SDK_ACCOUNT_BASE_URL = config.SDK_ACCOUNT_BASE_URL,
			SDK_OTHER_BASE_URL = config.SDK_OTHER_BASE_URL,
			SDK_PAY_BASE_URL = config.SDK_PAY_BASE_URL,
			SDK_CONFIG_BASE_URL = config.SDK_CONFIG_BASE_URL,
			SDK_CS_BASE_URL = config.SDK_CS_BASE_URL,
			SDK_CS_OSS_URL = config.SDK_CS_OSS_URL
		}));
	}

	public void SetInitCallBack(Action cb)
	{
		ShowLogText("SetInitCallBack");
		initCallBack = cb;
	}

	public void SetSignInCallBack(Action<bool> cb)
	{
		ShowLogText("SetSignInCallBack");
		signInCallBack = cb;
	}

	public void SetSignOutCallBack(Action cb)
	{
		ShowLogText("SetSignOutCallBack");
		signOutCallBack = cb;
	}

	public void SetGuestBindCallback(Action<string, string> cb)
	{
		ShowLogText("SetGuestBindCallback");
		guestBindCallback = cb;
	}

	public void SetAccountInfoRefreshCallback(Action<MicaUserInfo> cb)
	{
		ShowLogText("SetAccountInfoRefreshCallback");
		accountInfoRefreshCallback = cb;
	}

	public void SetAntiAddictionOutCallback(Action<string> cb)
	{
		ShowLogText("SetAntiAddictionOutCallback");
		antiAddictionOutCallback = cb;
	}

	public void SetPayFinishCallback(Action<bool> cb)
	{
		ShowLogText("SetPayFinishCallback");
		payFinishCallback = cb;
	}

	private void OnInit(string jsonData)
	{
		if (!string.IsNullOrEmpty(jsonData))
		{
			MicaSDKHelper.MicaListenOnInitData micaListenOnInitData = JsonConvert.DeserializeObject<MicaSDKHelper.MicaListenOnInitData>(jsonData);
			_macInfo = micaListenOnInitData.MAC;
			_uuidInfo = micaListenOnInitData.UUID;
			MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_SDKInitSuccess();
			initCallBack?.Invoke();
		}
	}

	private void OnGetUserToken(string token)
	{
		ShowLogText("OnGetUserToken token:" + token);
		LastUserToken = token;
	}

	private void OnLogin(string jsonData)
	{
		ShowLogText("OnLogin");
		if (string.IsNullOrEmpty(jsonData))
		{
			signInCallBack?.Invoke(obj: false);
			return;
		}
		_userInfo = JsonConvert.DeserializeObject<MicaUserInfo>(jsonData);
		signInCallBack?.Invoke(obj: true);
		ShowLogText($"OnAccountInfoRefresh refresh old OPEN_ID:{_userInfo.OPEN_ID},\nACCESS_TOKEN:{_userInfo.ACCESS_TOKEN},\nACCOUNT:{_userInfo.ACCOUNT},\nIS_ACTIVATION:{_userInfo.IS_ACTIVATION},\nIS_THIRD:{_userInfo.IS_THIRD},\nTHIRD_PLATFORM:{_userInfo.THIRD_PLATFORM},\nIS_THIRD_BINDING:{_userInfo.IS_THIRD_BINDING},\nIS_GUEST:{_userInfo.IS_GUEST},\nUNFREEZE_TIME:{_userInfo.UNFREEZE_TIME},\nSUNBORN_PLATFORM_ID:{_userInfo.SUNBORN_PLATFORM_ID},\nUUID:{_userInfo.UUID};");
		Debug.Log($"OnAccountInfoRefresh refresh old OPEN_ID:{_userInfo.OPEN_ID},\nACCESS_TOKEN:{_userInfo.ACCESS_TOKEN},\nACCOUNT:{_userInfo.ACCOUNT},\nIS_ACTIVATION:{_userInfo.IS_ACTIVATION},\nIS_THIRD:{_userInfo.IS_THIRD},\nTHIRD_PLATFORM:{_userInfo.THIRD_PLATFORM},\nIS_THIRD_BINDING:{_userInfo.IS_THIRD_BINDING},\nIS_GUEST:{_userInfo.IS_GUEST},\nUNFREEZE_TIME:{_userInfo.UNFREEZE_TIME},\nSUNBORN_PLATFORM_ID:{_userInfo.SUNBORN_PLATFORM_ID},\nUUID:{_userInfo.UUID};");
	}

	private void OnAccountInfoRefresh(string jsonData)
	{
		if (string.IsNullOrEmpty(jsonData))
		{
			ShowLogText("OnAccountInfoRefresh jsonData empty");
			return;
		}
		MicaUserInfo micaUserInfo = JsonConvert.DeserializeObject<MicaUserInfo>(jsonData);
		ShowLogText($"OnAccountInfoRefresh refresh old OPEN_ID:{_userInfo.OPEN_ID},\nACCESS_TOKEN:{_userInfo.ACCESS_TOKEN},\nACCOUNT:{_userInfo.ACCOUNT},\nIS_ACTIVATION:{_userInfo.IS_ACTIVATION},\nIS_THIRD:{_userInfo.IS_THIRD},\nTHIRD_PLATFORM:{_userInfo.THIRD_PLATFORM},\nIS_THIRD_BINDING:{_userInfo.IS_THIRD_BINDING},\nIS_GUEST:{_userInfo.IS_GUEST},\nUNFREEZE_TIME:{_userInfo.UNFREEZE_TIME},\nSUNBORN_PLATFORM_ID:{_userInfo.SUNBORN_PLATFORM_ID},\nUUID:{_userInfo.UUID};");
		ShowLogText($"OnAccountInfoRefresh refresh new OPEN_ID:{micaUserInfo.OPEN_ID},\nACCESS_TOKEN:{micaUserInfo.ACCESS_TOKEN},\nACCOUNT:{micaUserInfo.ACCOUNT},\nIS_ACTIVATION:{micaUserInfo.IS_ACTIVATION},\nIS_THIRD:{micaUserInfo.IS_THIRD},\nTHIRD_PLATFORM:{micaUserInfo.THIRD_PLATFORM},\nIS_THIRD_BINDING:{micaUserInfo.IS_THIRD_BINDING},\nIS_GUEST:{micaUserInfo.IS_GUEST},\nUNFREEZE_TIME:{micaUserInfo.UNFREEZE_TIME},\nSUNBORN_PLATFORM_ID:{micaUserInfo.SUNBORN_PLATFORM_ID},\nUUID:{micaUserInfo.UUID};");
		_userInfo = micaUserInfo;
		accountInfoRefreshCallback?.Invoke(micaUserInfo);
	}

	private void OnRegister(string jsonData)
	{
		ShowLogText("OnRegister");
		if (string.IsNullOrEmpty(jsonData))
		{
			signInCallBack?.Invoke(obj: false);
			return;
		}
		_userInfo = JsonConvert.DeserializeObject<MicaUserInfo>(jsonData);
		signInCallBack?.Invoke(obj: true);
	}

	private void OnLogout()
	{
		ShowLogText("OnLogout");
		_userInfo = null;
		signOutCallBack?.Invoke();
	}

	private void OnAccountSwitch(string jsonData)
	{
		ShowLogText("OnAccountSwitch");
		OnLogin(jsonData);
	}

	private void OnGuestBindPhoneSwitch(string jsonData)
	{
		ShowLogText("OnGuestBindPhoneSwitch");
		if (!string.IsNullOrEmpty(jsonData))
		{
			_userInfo = JsonConvert.DeserializeObject<MicaUserInfo>(jsonData);
			guestBindCallback?.Invoke(_userInfo.OPEN_ID, _userInfo.SUNBORN_PLATFORM_ID.ToString());
		}
	}

	private void OnAntiAddictionOut(string accessToken)
	{
		ShowLogText("OnAntiAddictionOut");
		antiAddictionOutCallback?.Invoke(accessToken);
	}

	private void OnHaveNewMsg(string newMsg)
	{
		ShowLogText("OnHaveNewMsg newMsg:" + newMsg);
		if (newMsg == "1")
		{
			CustomServiceNewMsg = true;
			Signals.Get<LoginWindowCustomerServiceNewMsg>().Dispatch();
		}
	}

	private void OnPayFinish(string payFinish)
	{
		ShowLogText("OnPayFinish payFinish:" + payFinish);
		bool obj = payFinish == "0";
		payFinishCallback?.Invoke(obj);
	}

	private void OnGetGameResUrls(string urls)
	{
		ShowLogText("OnGetGameResUrls");
	}

	private void OnGetCollectRes(string collectRes)
	{
		ShowLogText("OnGetCollectRes");
	}

	private void OnSDKClosed(string reason)
	{
		ShowLogText("OnSDKClosed");
	}

	private void OnChangeSDKServerForX(bool success)
	{
		ShowLogText($"OnChangeSDKServerForX success:{success}");
		if (success)
		{
			AccountSwitch();
		}
	}
}
