using System;
using System.Collections.Generic;
using System.Linq;
using IQIGame.Onigao.Framework;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using UnityEngine;

namespace IQIGame.USDK;

public class IQIUSDK : IQIUSDKInterface
{
	private class NoGetPropertyResolver : DefaultContractResolver
	{
		protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
		{
			return (from x in base.CreateProperties(type, memberSerialization)
				where x.Writable
				select x).ToList();
		}
	}

	private static IQIUSDK m_instance;

	private readonly IQIUSDKInterface iqiUSdkImpl;

	private readonly GameObject iqiUsdkMono;

	public readonly JsonSerializerSettings jsonSettings;

	public Action OnInitSuccess;

	public Action<string> OnInitFailed;

	public Action<UserInfo> OnLoginSuccess;

	public Action<string> OnLoginFailed;

	public Action OnLoginCancel;

	public Action<UserInfo> OnSwitchSuccess;

	public Action<string> OnSwitchFailed;

	public Action OnSwitchCancel;

	public Action OnLogoutSuccess;

	public Action<string> OnLogoutFailed;

	public Action OnLogoutCancel;

	public Action<PayResultData> OnPaySuccess;

	public Action<PayResultData> OnPayFailed;

	public Action<PayResultData> OnPayCancel;

	public Action OnExitSuccess;

	public Action<string> OnExitFailed;

	public Action OnExitCancel;

	public Action<ExtraFuncData> OnExtraFuncSuccess;

	public Action<ExtraFuncData> OnExtraFuncFailed;

	public static IQIUSDK Instance
	{
		get
		{
			if (m_instance == null)
			{
				m_instance = new IQIUSDK();
			}
			return m_instance;
		}
	}

	private IQIUSDK()
	{
		jsonSettings = new JsonSerializerSettings
		{
			Formatting = Formatting.Indented,
			TypeNameHandling = TypeNameHandling.Auto,
			ContractResolver = new NoGetPropertyResolver()
		};
		iqiUsdkMono = new GameObject("IQIUSdkMono");
		UnityEngine.Object.DontDestroyOnLoad(iqiUsdkMono);
		iqiUSdkImpl = iqiUsdkMono.AddComponent<IQIUSDKImpl_Android>();
		if (iqiUSdkImpl == null)
		{
			throw new Exception("Not SDK Platform Support");
		}
	}

	public void init()
	{
		iqiUSdkImpl.init();
	}

	public void login()
	{
		iqiUSdkImpl.login();
	}

	public void logout()
	{
		iqiUSdkImpl.logout();
	}

	public void exit()
	{
		iqiUSdkImpl.exit();
	}

	public void switchAccount()
	{
		iqiUSdkImpl.switchAccount();
	}

	public bool isSupportExitDialog()
	{
		return iqiUSdkImpl.isSupportExitDialog();
	}

	public bool isSupportSwitchAccount()
	{
		return iqiUSdkImpl.isSupportSwitchAccount();
	}

	public void pay(PaymentParameters orderInfo, RoleInfo roleInfo)
	{
		orderInfo.notifyUrl = FrameworkEntry.ProjectSetting.BuildInfo.PayNotifyUrl;
		iqiUSdkImpl.pay(orderInfo, roleInfo);
	}

	public void extraFunc(ExtraFuncType type, string jsonData)
	{
		iqiUSdkImpl.extraFunc(type, jsonData);
	}

	public void extraFunc(ExtraFuncType type)
	{
		iqiUSdkImpl.extraFunc(type, "{}");
	}

	public void setAgreeProtocol()
	{
		iqiUSdkImpl.setAgreeProtocol();
	}

	public void enterGame(RoleInfo roleInfo)
	{
		iqiUSdkImpl.enterGame(roleInfo);
	}

	public void createNewRole(RoleInfo roleInfo)
	{
		iqiUSdkImpl.createNewRole(roleInfo);
	}

	public void roleLevelUp(RoleInfo roleInfo)
	{
		iqiUSdkImpl.roleLevelUp(roleInfo);
	}

	public void roleSelectServer(RoleInfo roleInfo)
	{
		iqiUSdkImpl.roleSelectServer(roleInfo);
	}

	public void roleExitGame(RoleInfo roleInfo)
	{
		iqiUSdkImpl.roleExitGame(roleInfo);
	}

	public void roleReport(RoleInfo roleInfo)
	{
		iqiUSdkImpl.roleReport(roleInfo);
	}

	public void logEvent(int type, string eventName, string eventData)
	{
		iqiUSdkImpl.logEvent(type, (eventName == null) ? "" : eventName, eventData);
	}

	public void track(Dictionary<string, object> data)
	{
		iqiUSdkImpl.track(data);
	}

	public bool isIQICSDK()
	{
		int channelId = getChannelId();
		if (channelId != 18 && channelId != 56 && channelId != 110)
		{
			return channelId == 111;
		}
		return true;
	}

	public int getChannelId()
	{
		return iqiUSdkImpl.getChannelId();
	}

	public string getChannelName()
	{
		return iqiUSdkImpl.getChannelName();
	}

	public int getImgId()
	{
		return iqiUSdkImpl.getImgId();
	}

	public string getCpsId()
	{
		return iqiUSdkImpl.getCpsId();
	}

	public string getChannelSDKVersion()
	{
		return iqiUSdkImpl.getChannelSDKVersion();
	}

	public string getUSDKVersion()
	{
		return iqiUSdkImpl.getUSDKVersion();
	}

	public string getCustomParams(string key)
	{
		return iqiUSdkImpl.getCustomParams(key);
	}

	public string getUniqueId()
	{
		return iqiUSdkImpl.getUniqueId();
	}

	public string getTraceID()
	{
		return iqiUSdkImpl.getTraceID();
	}
}
