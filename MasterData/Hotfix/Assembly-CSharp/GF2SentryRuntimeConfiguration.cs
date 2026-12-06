using System;
using System.Collections.Generic;
using GF2.SDK;
using LitJson;
using LogEngine;
using MICASDK;
using Sentry;
using Sentry.Unity;
using UnityEngine;

public class GF2SentryRuntimeConfiguration : SentryOptionsConfiguration
{
	public override void Configure(SentryUnityOptions EGDBNFCGDDA)
	{
		Debug.Log("GF2SentryRuntimeConfiguration Configure START ...");
		EGDBNFCGDDA.Enabled = true;
		EGDBNFCGDDA.Dsn = "http://a41286b2cff9ec56bf50f77dc9783f9a@sentry-qa.sunborngame.com:9000/1";
		EGDBNFCGDDA.WindowsNativeSupportEnabled = true;
		EGDBNFCGDDA.AndroidNativeSupportEnabled = true;
		EGDBNFCGDDA.IosNativeSupportEnabled = true;
		EGDBNFCGDDA.LinuxNativeSupportEnabled = true;
		EGDBNFCGDDA.MacosNativeSupportEnabled = true;
		if (Application.isEditor)
		{
			EGDBNFCGDDA.Environment = "GF2-Editor";
		}
		else
		{
			EGDBNFCGDDA.Environment = "GF2";
		}
		EGDBNFCGDDA.Il2CppLineNumberSupportEnabled = false;
		EGDBNFCGDDA.SampleRate = 1f;
		EGDBNFCGDDA.Debug = false;
		EGDBNFCGDDA.CaptureInEditor = true;
		EGDBNFCGDDA.DiagnosticLevel = SentryLevel.Warning;
		EGDBNFCGDDA.EnableLogDebouncing = false;
		EGDBNFCGDDA.DebounceTimeLog = TimeSpan.FromSeconds(0.0);
		EGDBNFCGDDA.DebounceTimeWarning = TimeSpan.FromSeconds(0.0);
		EGDBNFCGDDA.DebounceTimeError = TimeSpan.FromSeconds(0.0);
		EGDBNFCGDDA.TracesSampleRate = 1.0;
		EGDBNFCGDDA.AttachStacktrace = true;
		EGDBNFCGDDA.AddBreadcrumbsForLogType = new Dictionary<LogType, bool>
		{
			{
				LogType.Log,
				true
			},
			{
				LogType.Error,
				true
			},
			{
				LogType.Assert,
				true
			},
			{
				LogType.Warning,
				true
			},
			{
				LogType.Exception,
				true
			}
		};
		EGDBNFCGDDA.MaxBreadcrumbs = 25;
		EGDBNFCGDDA.AttachScreenshot = false;
		EGDBNFCGDDA.SetBeforeSend((SentryEvent sentryEvent, SentryHint _) =>
		{
			if (!LoggerHelper.EnableSentry)
			{
				return (SentryEvent)null;
			}
			if (LoggerHelper.EnableSentryOnlyCrashReport)
			{
				return (SentryEvent)null;
			}
			if (sentryEvent.Tags.ContainsKey("GF2LogSource") && sentryEvent.Tags.get_Item("GF2LogSource") == "LogToConsole")
			{
				return (SentryEvent)null;
			}
			return sentryEvent.Tags.ContainsKey("LoggerHelperPruneBreadcrumbs") ? null : sentryEvent;
		});
		EGDBNFCGDDA.SetBeforeBreadcrumb((Breadcrumb breadcrumb) =>
		{
			if (!LoggerHelper.EnableSentry)
			{
				return (Breadcrumb)null;
			}
			if (LoggerHelper.EnableSentryOnlyCrashReport)
			{
				return (Breadcrumb)null;
			}
			if (breadcrumb.Level == BreadcrumbLevel.Warning)
			{
				SentrySdk.CaptureMessage(breadcrumb.Message, SentryLevel.Warning);
			}
			return breadcrumb;
		});
		Debug.Log("GF2SentryRuntimeConfiguration Configure END ...");
	}

	private string ICMJDCMPANC(string OHOBGIGFMNL, int HGKIPJACDKL)
	{
		if (string.IsNullOrEmpty(OHOBGIGFMNL))
		{
			string config = Singlet<PlatformLoginManager>.Instance.GetConfig();
			if (!(config != ""))
			{
				if (HGKIPJACDKL == -1)
				{
					return string.Empty;
				}
				string text = "Config/mica_sdk";
				Debug.LogFormat("[GF2SentryRuntimeConfiguration GetSentrySDKListJson] 读取Config路径：" + text);
				if (string.IsNullOrEmpty(text))
				{
					return string.Empty;
				}
				try
				{
					return ((TextAsset)Resources.Load(text)).text;
				}
				catch (Exception)
				{
					Debug.LogError("[GF2SentryRuntimeConfiguration GetSentrySDKListJson] 未找到配置文件或配置文件格式错误！path = " + text);
					return string.Empty;
				}
			}
			byte[] stream = Convert.FromBase64String(config);
			OHOBGIGFMNL = SDKExtensionTypeClass.GetInstance().BinTransferToStream(stream);
		}
		return OHOBGIGFMNL;
	}

	private void EJCAOJLPGDL(JsonData PLPGNBGGFND, out string MEMABACDFMG, out PlatformSetting.RegionServerType PMCNNCENIJC, out PlatformSetting.PlatformType MMHGPFIKCEB, out PlatformSetting.ChannelType JLHKBEPBAMK, out int HGKIPJACDKL)
	{
		string[] array = PLPGNBGGFND.get_Item("LoginType").String.Split('.');
		PMCNNCENIJC = (PlatformSetting.RegionServerType)int.Parse(array[0]);
		MMHGPFIKCEB = (PlatformSetting.PlatformType)int.Parse(array[1]);
		JLHKBEPBAMK = (PlatformSetting.ChannelType)int.Parse(array[2]);
		HGKIPJACDKL = int.Parse(array[3]);
		MEMABACDFMG = $"{(int)PMCNNCENIJC}.{(int)MMHGPFIKCEB}.{(int)JLHKBEPBAMK}.{HGKIPJACDKL}";
	}

	public string HMHABMNIGOH()
	{
		string text = "http://a41286b2cff9ec56bf50f77dc9783f9a@sentry-qa.sunborngame.com:9000/1";
		try
		{
			string resourceCachePath = GameSettingConfig.GetResourceCachePath();
			Debug.Log("[GF2SentryRuntimeConfiguration GetTargetDSNFromLocalConfig] ConfigPath " + resourceCachePath);
			JsonData splitConfig = SplitConfigUtilTypeClass.GetInstance().GetSplitConfig(resourceCachePath);
			if (splitConfig != null)
			{
				if (splitConfig.Contains("LoginType"))
				{
					string MEMABACDFMG = "";
					EJCAOJLPGDL(splitConfig, out MEMABACDFMG, out var _, out var _, out var _, out var HGKIPJACDKL);
					Debug.LogFormat("[GF2SentryRuntimeConfiguration GetTargetDSNFromLocalConfig] loginType is " + MEMABACDFMG);
					string loginJson = SplitConfigTypeClass.GetInstance().GetLoginJson(MEMABACDFMG);
					if (!string.IsNullOrEmpty(loginJson))
					{
						string text2 = ICMJDCMPANC(Singlet<PlatformLoginManager>.Instance.GetReqServerListJson(loginJson), HGKIPJACDKL);
						if (!string.IsNullOrEmpty(text2))
						{
							Debug.LogFormat("[GF2SentryRuntimeConfiguration GetTargetDSNFromLocalConfig] curServerConfigAsset is not null");
							JsonData jsonData = JsonMapper.ToObject(text2);
							if (jsonData != null && jsonData.Contains("SDK_Sentry_URL"))
							{
								text = jsonData.get_Item("SDK_Sentry_URL").String;
							}
							else
							{
								Debug.LogFormat("[GF2SentryRuntimeConfiguration GetTargetDSNFromLocalConfig] curServerConfigJsonData is null");
							}
						}
						else
						{
							Debug.LogFormat("[GF2SentryRuntimeConfiguration GetTargetDSNFromLocalConfig] curServerConfigAsset is null");
						}
					}
					else
					{
						Debug.LogFormat("[GF2SentryRuntimeConfiguration GetTargetDSNFromLocalConfig] loginJsonStr is null");
					}
				}
				else
				{
					Debug.LogFormat("[GF2SentryRuntimeConfiguration GetTargetDSNFromLocalConfig] configJson does not contain [LoginType]");
				}
			}
			else
			{
				Debug.LogFormat("[GF2SentryRuntimeConfiguration GetTargetDSNFromLocalConfig] configJson is null");
			}
		}
		catch (Exception)
		{
			Debug.LogError("[GF2SentryRuntimeConfiguration GetTargetDSNFromLocalConfig] Get TargetDSN failed");
		}
		Debug.LogFormat("[GF2SentryRuntimeConfiguration GetTargetDSNFromLocalConfig] targetDSN is " + text);
		return text;
	}
}
