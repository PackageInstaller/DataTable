using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace IQIGame.USDK;

public class IQIUSDKImpl_Android : MonoBehaviour, IQIUSDKInterface
{
	private AndroidJavaObject mJavaObject;

	private void Awake()
	{
		AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.iqigame.libiqiusdkbridge.IQIUSdkWrapUnity").GetStatic<AndroidJavaObject>("currentInstance");
		mJavaObject = androidJavaObject;
	}

	public void init()
	{
		mJavaObject.Call("init");
	}

	public void login()
	{
		mJavaObject.Call("login");
	}

	public void logout()
	{
		mJavaObject.Call("logout");
	}

	public void exit()
	{
		mJavaObject.Call("exit");
	}

	public void switchAccount()
	{
		mJavaObject.Call("switchAccount");
	}

	public bool isSupportExitDialog()
	{
		return mJavaObject.Call<bool>("isSupportExitDialog", Array.Empty<object>());
	}

	public bool isSupportSwitchAccount()
	{
		return mJavaObject.Call<bool>("isSupportSwitchAccount", Array.Empty<object>());
	}

	public void pay(PaymentParameters orderInfo, RoleInfo roleInfo)
	{
		string text = JsonUtility.ToJson(orderInfo);
		string text2 = JsonUtility.ToJson(roleInfo);
		mJavaObject.Call("pay", text, text2);
	}

	public void extraFunc(ExtraFuncType type, string jsonData)
	{
		mJavaObject.Call("extraFunc", (int)type, jsonData);
	}

	public void setAgreeProtocol()
	{
		mJavaObject.Call("setAgreeProtocol");
	}

	public void enterGame(RoleInfo roleInfo)
	{
		string text = JsonUtility.ToJson(roleInfo);
		mJavaObject.Call("enterGame", text);
	}

	public void createNewRole(RoleInfo roleInfo)
	{
		string text = JsonUtility.ToJson(roleInfo);
		mJavaObject.Call("createNewRole", text);
	}

	public void roleLevelUp(RoleInfo roleInfo)
	{
		string text = JsonUtility.ToJson(roleInfo);
		mJavaObject.Call("roleLevelUp", text);
	}

	public void roleSelectServer(RoleInfo roleInfo)
	{
		string text = JsonUtility.ToJson(roleInfo);
		mJavaObject.Call("roleSelectServer", text);
	}

	public void roleExitGame(RoleInfo roleInfo)
	{
		string text = JsonUtility.ToJson(roleInfo);
		mJavaObject.Call("roleExitGame", text);
	}

	public void roleReport(RoleInfo roleInfo)
	{
		string text = JsonUtility.ToJson(roleInfo);
		mJavaObject.Call("roleReport", text);
	}

	public void logEvent(int type, string eventName, string eventData)
	{
		mJavaObject.Call("logEvent", type, eventName, eventData);
	}

	public void track(Dictionary<string, object> eventData)
	{
		string text = JsonConvert.SerializeObject(eventData, IQIUSDK.Instance.jsonSettings);
		mJavaObject.Call("track", text);
	}

	public int getChannelId()
	{
		return mJavaObject.Call<int>("getChannelId", Array.Empty<object>());
	}

	public string getChannelName()
	{
		return mJavaObject.Call<string>("getChannelName", Array.Empty<object>());
	}

	public int getImgId()
	{
		return mJavaObject.Call<int>("getImgId", Array.Empty<object>());
	}

	public string getCpsId()
	{
		return mJavaObject.Call<string>("getCpsId", Array.Empty<object>());
	}

	public string getChannelSDKVersion()
	{
		return mJavaObject.Call<string>("getChannelSDKVersion", Array.Empty<object>());
	}

	public string getUSDKVersion()
	{
		return mJavaObject.Call<string>("getUSDKVersion", Array.Empty<object>());
	}

	public string getCustomParams(string key)
	{
		return mJavaObject.Call<string>("getCustomParams", new object[1] { key });
	}

	public string getUniqueId()
	{
		return mJavaObject.Call<string>("getUniqueId", Array.Empty<object>());
	}

	public string getTraceID()
	{
		return mJavaObject.Call<string>("getOAID", Array.Empty<object>());
	}

	public void init_onSuccess(string none)
	{
		Debug.LogFormat("call event init_onSuccess");
		IQIUSDK.Instance.OnInitSuccess?.Invoke();
	}

	public void init_onFailed(string msg)
	{
		Debug.LogFormat("call event init_onFailed:{0}", msg);
		IQIUSDK.Instance.OnInitFailed?.Invoke(msg);
	}

	public void login_onSuccess(string userJson)
	{
		Debug.LogFormat("call event login_onSuccess:{0}", userJson);
		UserInfo obj = JsonUtility.FromJson<UserInfo>(userJson);
		IQIUSDK.Instance.OnLoginSuccess?.Invoke(obj);
	}

	public void login_onFailed(string msg)
	{
		Debug.LogFormat("call event login_onFailed:{0}", msg);
		IQIUSDK.Instance.OnLoginFailed?.Invoke(msg);
	}

	public void login_onCancel(string none)
	{
		Debug.LogFormat("call event login_onCancel:{0}", none);
		IQIUSDK.Instance.OnLoginCancel?.Invoke();
	}

	public void switch_onSuccess(string userJson)
	{
		Debug.LogFormat("call event switch_onSuccess:{0}", userJson);
		UserInfo obj = JsonUtility.FromJson<UserInfo>(userJson);
		IQIUSDK.Instance.OnSwitchSuccess?.Invoke(obj);
	}

	public void switch_onFailed(string msg)
	{
		Debug.LogFormat("call event switch_onFailed:{0}", msg);
		IQIUSDK.Instance.OnSwitchFailed?.Invoke(msg);
	}

	public void switch_onCancel(string none)
	{
		Debug.LogFormat("call event switch_onCancel:{0}", none);
		IQIUSDK.Instance.OnSwitchCancel?.Invoke();
	}

	public void logout_onSuccess(string none)
	{
		Debug.LogFormat("call event logout_onSuccess:{0}", none);
		IQIUSDK.Instance.OnLogoutSuccess?.Invoke();
	}

	public void logout_onFailed(string msg)
	{
		Debug.LogFormat("call event logout_onFailed:{0}", msg);
		IQIUSDK.Instance.OnLogoutFailed?.Invoke(msg);
	}

	public void logout_onCancel(string none)
	{
		Debug.LogFormat("call event logout_onCancel:{0}", none);
		IQIUSDK.Instance.OnLogoutCancel?.Invoke();
	}

	public void pay_onSuccess(string payJsonData)
	{
		Debug.LogFormat("call event pay_onSuccess:{0}", payJsonData);
		PayResultData obj = JsonUtility.FromJson<PayResultData>(payJsonData);
		IQIUSDK.Instance.OnPaySuccess?.Invoke(obj);
	}

	public void pay_onFailed(string payJsonData)
	{
		Debug.LogFormat("call event pay_onFailed:{0}", payJsonData);
		PayResultData obj = JsonUtility.FromJson<PayResultData>(payJsonData);
		IQIUSDK.Instance.OnPayFailed?.Invoke(obj);
	}

	public void pay_onCancel(string payJsonData)
	{
		Debug.LogFormat("call event pay_onCancel:{0}", payJsonData);
		PayResultData obj = JsonUtility.FromJson<PayResultData>(payJsonData);
		IQIUSDK.Instance.OnPayCancel?.Invoke(obj);
	}

	public void exit_onSuccess(string none)
	{
		Debug.LogFormat("call event exit_onSuccess:{0}", none);
		IQIUSDK.Instance.OnExitSuccess?.Invoke();
	}

	public void exit_onFailed(string msg)
	{
		Debug.LogFormat("call event exit_onFailed:{0}", msg);
		IQIUSDK.Instance.OnExitFailed?.Invoke(msg);
	}

	public void exit_onCancel(string none)
	{
		Debug.LogFormat("call event exit_onCancel:{0}", none);
		IQIUSDK.Instance.OnExitCancel?.Invoke();
	}

	public void extraFunc_onSuccess(string jsonData)
	{
		Debug.LogFormat("call event extraFunc_onSuccess:{0}", jsonData);
		ExtraFuncData obj = JsonUtility.FromJson<ExtraFuncData>(jsonData);
		IQIUSDK.Instance.OnExtraFuncSuccess?.Invoke(obj);
	}

	public void extraFunc_onFailed(string jsonData)
	{
		Debug.LogFormat("call event extraFunc_onFailed:{0}", jsonData);
		ExtraFuncData obj = JsonUtility.FromJson<ExtraFuncData>(jsonData);
		IQIUSDK.Instance.OnExtraFuncFailed?.Invoke(obj);
	}
}
