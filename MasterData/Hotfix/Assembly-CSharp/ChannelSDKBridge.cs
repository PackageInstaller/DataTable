using System;
using System.Text;
using Framework.Helper;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;
using UnityEngine;

public class ChannelSDKBridge : Bridge
{
	private float m_reportData4_timeout = 40f;

	private bool m_has_get_request_respond;

	private bool m_has_request_apk_list;

	private float m_request_timeout = 10f;

	public static void OpenURL(string url)
	{
		if (MonoSingleton<ChannelSDKBridge>.Valid())
		{
			MonoSingleton<ChannelSDKBridge>.Get().openUrl(url);
		}
		else
		{
			Application.OpenURL(url);
		}
	}

	public override void init()
	{
		_pay_successAction = GMModel.OnPaySuccess;
		_pay_failAction = GMModel.OnPayFailed;
		_pay_cancelAction = GMModel.OnPayCancel;
		customQuitAction = () =>
		{
			CommonUI.ShowCommonTips(Localization.Get("Code_System_Tips__Content14"), Localization.Get("Code_System_Tips__Title02"), () =>
			{
				Application.Quit();
			});
		};
		base.init();
	}

	public override void InitCrash(int logLevel)
	{
		if (SDKBridge.CrashSightEnabled)
		{
			string appId = "80ba1fb5ec";
			CrashSightAgent.ConfigCrashServerUrl("https://android.crashsight.qq.com/pb/async");
			if (logLevel == 0)
			{
				logLevel = 1;
			}
			CrashSightAgent.ConfigCrashReporter(0, logLevel);
			CrashSightAgent.InitWithAppId(appId);
			CrashSightAgent.EnableExceptionHandler();
		}
	}

	public override void onLogoutSuccess(string zeroIsSuccess)
	{
		showLog("onLogoutSuccess", zeroIsSuccess);
		base.onLogoutSuccess(zeroIsSuccess);
	}

	public override void logout()
	{
		base.logout();
	}

	public void OnRestartGame()
	{
		CancelInvoke("Tp2GetReportData");
		CancelInvoke("Tp2GetReportData4");
	}

	public void Tp2SendDataToServer(int type, byte[] bytes)
	{
		if (SessionVarify.Get().IsNullOrEmpty())
		{
			return;
		}
		StringBuilder stringBuilder;
		if (bytes == null)
		{
			stringBuilder = new StringBuilder();
		}
		else
		{
			stringBuilder = new StringBuilder(bytes.Length * 2);
			foreach (byte b in bytes)
			{
				stringBuilder.AppendFormat("{0:X2}", b);
			}
		}
		string url = Proto_ACEUploadData.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ACEUploadData proto, string errorOrText) =>
		{
			_ = proto.DATA;
		}, GetChannelType().ToString(), type.ToString(), stringBuilder.ToString());
	}

	public void Tp2SdkInitEx()
	{
		Tp2Sdk.Tp2Ioctl("EnableGameReport");
		Tp2Sdk.Tp2Ioctl("UserAgreedPS");
		Tp2Sdk.Tp2SdkInitEx(20433, "56a2770d9cb1f5f76fe9ce0d10f7b239");
		if (!string.IsNullOrEmpty(SDKBridge.Login_CHANNEL))
		{
			IsSupportGetInstalledAppsPermission();
		}
	}

	public void Tp2UserLogin(int world_id, string open_id, string role_id)
	{
		Tp2Sdk.Tp2UserLogin(99, world_id, open_id, role_id);
		Tp2Sdk.Tp2Ioctl("AllowAPKCollect");
		Tp2GetReportData();
		Tp2GetReportData4();
	}

	private void OnApplicationPause(bool pause)
	{
		if (pause)
		{
			Tp2Sdk.Tp2SetGamestatus(Tp2GameStatus.BACKEND);
		}
		else
		{
			Tp2Sdk.Tp2SetGamestatus(Tp2GameStatus.FRONTEND);
		}
	}

	public void Tp2GetReportData()
	{
		byte[] array = Tp2Sdk.Tp2GetReportData();
		if (array != null && array.Length <= 1024 && array.Length != 0)
		{
			Tp2SendDataToServer(1, array);
		}
		Invoke("Tp2GetReportData", 5f);
	}

	public void Tp2GetReportData2()
	{
		byte[] array = Tp2Sdk.Tp2GetReportData2();
		if (array != null && array.Length <= 128)
		{
			Tp2SendDataToServer(2, array);
		}
		else
		{
			Tp2SendDataToServer(2, null);
		}
	}

	public void Tp2GetReportData4()
	{
		uint token = 0u;
		if (Tp2Sdk.Tp2GetReportData4Status(token) == 1)
		{
			byte[] array = Tp2Sdk.Tp2GetReportData4(token);
			if (array != null || array.Length != 0)
			{
				Tp2SendDataToServer(4, array);
			}
			else
			{
				Tp2SendDataToServer(4, null);
			}
		}
		else
		{
			m_reportData4_timeout -= 3f;
			if (m_reportData4_timeout > 0f)
			{
				Invoke("Tp2GetReportData4", 3f);
			}
			else
			{
				Tp2SendDataToServer(4, Encoding.ASCII.GetBytes("0"));
			}
		}
	}

	private void IsSupportGetInstalledAppsPermission()
	{
		if (new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity").Call<bool>("isSupportGetInstalledAppsPermission", Array.Empty<object>()))
		{
			ProcRequestApkList();
		}
		else
		{
			Tp2Sdk.Tp2Ioctl("StartSecScan");
		}
	}

	private void ProcRequestApkList()
	{
		if (!m_has_request_apk_list)
		{
			string text = Tp2Sdk.Tp2Ioctl("NeedRequestApkList");
			if (text.Equals("0"))
			{
				Tp2Sdk.Tp2Ioctl("StartSecScan");
				m_has_get_request_respond = true;
				m_has_request_apk_list = true;
			}
			else if (text.Equals("1"))
			{
				RequestApkList();
			}
			else if (m_request_timeout < 0f)
			{
				RequestApkList();
			}
			m_request_timeout -= 0.1f;
			Invoke("ProcRequestApkList", 0.1f);
		}
	}

	private void RequestApkList()
	{
		m_has_request_apk_list = true;
		new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity").Call("requestGetInstalledApps");
	}

	private void OnApkListRequestResponsed()
	{
		Tp2Sdk.Tp2Ioctl("StartSecScan");
		m_has_get_request_respond = true;
	}
}
