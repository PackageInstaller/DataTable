#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using CSnap.Core;
using CSnap.Util;
using HybridCLR.Entry;
using UnityEngine;
using UnityEngine.Rendering;
using cfg.common;

namespace CSnap.Client;

public class DataAnalyticsManager : MonoSingleton<DataAnalyticsManager>
{
	public class TAUserLoginData
	{
		public string LogoutType;

		public string Platform;

		public string AppLaunchTime;

		public string AuthenticationMethod;

		public float AuthenticationDuration;

		public bool LoginSuccess;

		public string LoginFailureReason;
	}

	public class TAUserEntryGameData
	{
		public string LoginStartTime;

		public string LoginCompletedTime;

		public float AverageFpsDuringLoading;

		public float MinFpsDuringLoading;

		public int MaxMemoryUsageDuringLoading;

		public float CpuUsageDuringLoading;
	}

	public enum DAGuideIndex
	{
		Prologue = 1,
		Tutorial
	}

	public enum GameOperationPictureTypeEnum
	{
		PopFace,
		Turn,
		Shop,
		Announcement
	}

	private string appId;

	private string m_userId;

	private ThinkingAnalyticsHandler taHandlerInstance;

	private GlobalDataManager globalDataManager;

	public static Func<string, int> checkParamTypeFunc;

	public readonly TAUserLoginData UserLoginData = new TAUserLoginData();

	public readonly TAUserEntryGameData UserEntryGameData = new TAUserEntryGameData();

	public bool AlreadyLogin;

	private int funnelIndex;

	private DateTime _prepareLoginLobbyTimeStamp;

	protected override void Dispose()
	{
		taHandlerInstance = null;
		globalDataManager = null;
	}

	protected override void Init()
	{
		GameObject gameObject = GameObject.Find("GlobalManager");
		if (gameObject == null)
		{
			gameObject = new GameObject("GlobalManager");
		}
		globalDataManager = gameObject.GetComponentInChildren<GlobalDataManager>();
		if (globalDataManager == null)
		{
			globalDataManager = gameObject.AddComponent<GlobalDataManager>();
		}
		if (taHandlerInstance == null)
		{
			taHandlerInstance = globalDataManager.TAHandler;
		}
		appId = globalDataManager.AppID;
		taHandlerInstance.SetOnInit(SystemInfo.deviceType.ToString());
		TAEvent_SettingDeviceInfo();
	}

	public void ClearAllData()
	{
		taHandlerInstance?.ClearAllData();
	}

	public void SetUserData(ulong userId, string userOpenId, long createTime, string countryCode)
	{
		m_userId = userOpenId;
		taHandlerInstance?.SetUserIdAndOpenId(userId, userOpenId, createTime, countryCode);
		taHandlerInstance?.SetGetTimeFunc(GetCurrentServerTimeFormat);
		taHandlerInstance?.SetServerTimeZoneFunc(GetCurrentServerTimeZone);
		taHandlerInstance?.SetAccountTypeFunc(GetAccountType);
	}

	public void SetServerData(int serverId, string serverName, long serverOpenTime, long serverCurrentTime)
	{
		taHandlerInstance?.SetServerData(serverId, serverName, serverOpenTime, serverCurrentTime);
	}

	public void SetUserGetNameFuncData(Func<string> userNameFunc)
	{
		taHandlerInstance?.SetUserNameFunc(userNameFunc);
	}

	public void SetUserGetLevelFunc(Func<int> userLevelFunc)
	{
		taHandlerInstance?.SetUserLevelFunc(userLevelFunc);
	}

	public void SetUpLogType()
	{
		taHandlerInstance?.SetUpLogType();
	}

	private static bool CheckParamType(Dictionary<string, object> eventParamDict)
	{
		foreach (KeyValuePair<string, object> item in eventParamDict)
		{
			if (!CheckParamType(item.Key, item.Value))
			{
				return false;
			}
		}
		return true;
	}

	private static bool CheckParamType(string paramName, object paramValue)
	{
		if (PbConfigManager.GetTables() == null || PbConfigManager.GetTables().TbThinkingAnalyticsData == null)
		{
			return true;
		}
		ThinkingAnalyticsData thinkingAnalyticsData = PbConfigManager.GetTables().TbThinkingAnalyticsData.Get(paramName);
		if (thinkingAnalyticsData == null)
		{
			CSnapLogInstance.Error("ThinkAnalytics param <color=blue>" + paramName + "</color> is not Exist!!!! Please Set param Data In ThinkingAnalyticsData.xlsx");
			return false;
		}
		bool flag;
		switch (thinkingAnalyticsData.DataType)
		{
		case ThinkingAnalyticsDataType.Number:
		{
			flag = int.TryParse(paramValue.ToString(), out var _) || float.TryParse(paramValue.ToString(), out var _);
			break;
		}
		case ThinkingAnalyticsDataType.String:
			flag = paramValue is string;
			break;
		case ThinkingAnalyticsDataType.Map:
			flag = IsStringKeyDictionary(paramValue);
			break;
		case ThinkingAnalyticsDataType.Array:
			flag = paramValue is Array;
			break;
		case ThinkingAnalyticsDataType.Bool:
			flag = paramValue is bool;
			break;
		default:
			CSnapLogInstance.Error("ThinkAnalytics param <color=blue>" + paramName + "</color> Type is not Exist!!!! Please Call Set param Data In ThinkingAnalyticsData.xlsx and code");
			return false;
		}
		if (!flag)
		{
			CSnapLogInstance.Error($"ThinkAnalytics param <color=blue>{paramName}</color> Type is Error!!!! Value:<color=blue>{paramValue}</color>.Please Check Table ThinkingAnalyticsData.xlsx and code");
		}
		return flag;
	}

	public static bool IsStringKeyDictionary(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		Type type = obj.GetType();
		if (!typeof(IDictionary).IsAssignableFrom(type))
		{
			return false;
		}
		MethodInfo method = type.GetMethod("GetEnumerator");
		if (method == null)
		{
			return false;
		}
		object obj2 = method.Invoke(obj, null);
		if (obj2 == null)
		{
			return false;
		}
		PropertyInfo property = obj2.GetType().GetProperty("Current");
		if (property == null)
		{
			return false;
		}
		PropertyInfo property2 = property.PropertyType.GetProperty("Key");
		if (property2 == null || property2.PropertyType != typeof(string))
		{
			return false;
		}
		return true;
	}

	public void Track(string eventName, Dictionary<string, object> properties)
	{
		if (CheckParamType(properties))
		{
			taHandlerInstance?.Track(eventName, properties, appId);
		}
		else
		{
			CSnapLogInstance.Error("ThinkAnalytics <color=blue>" + eventName + "</color> Track Error!");
		}
	}

	public void TrackFirst(string eventName, Dictionary<string, object> properties)
	{
		if (CheckParamType(properties))
		{
			taHandlerInstance?.TrackFirst(eventName, properties, appId);
		}
		else
		{
			CSnapLogInstance.Error("ThinkAnalytics <color=blue>" + eventName + "</color> Track Error!");
		}
	}

	public void Flush()
	{
		taHandlerInstance?.Flush();
	}

	private string GetCurrentServerTimeFormat()
	{
		return Util.GetServerTimeStamp().ToString();
	}

	private string GetCurrentServerTimeZone()
	{
		long num = Util.GetServerTimeZone() / 3600;
		if (num >= 0)
		{
			return "+" + num;
		}
		return num.ToString();
	}

	private string GetAccountType()
	{
		return MonoSingleton<ChannelSDKManager>.Instance.GetAccountType();
	}

	public string DataTransform(long timeStamp)
	{
		if (timeStamp > 0)
		{
			return DateTimeOffset.FromUnixTimeSeconds(timeStamp).LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff");
		}
		return "null";
	}

	public void TAEvent_InGame_FPS(int levelID, int samples, float socScore, float fps_0_5, float fps_5_10, float fps_10_15, float fps_15_20, float fps_20_25, float fps_25_30, float fps_30_45, float fps_45_60, float fps_60_plus)
	{
	}

	public void TAEvent_InGame_Ping(int levelID, int samples, float ping0, float ping1, float ping2, float ping3, float ping4)
	{
	}

	public string GetManufacturer()
	{
		using AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build");
		if (androidJavaClass == null)
		{
			CSnapLogInstance.Error("AndroidJavaClass is null");
			return "Android UnKnow";
		}
		return androidJavaClass.GetStatic<string>("MANUFACTURER");
	}

	public string GetNetWorkType()
	{
		if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
		{
			return "WIFI";
		}
		return "MobileData";
	}

	public void TAEvent_LoadingComplete()
	{
		funnelIndex = 3;
		float num = 0f;
		if (globalDataManager.hotFixStartTime != 0f)
		{
			num = Time.realtimeSinceStartup - globalDataManager.hotFixStartTime;
		}
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			},
			{
				"extra_3",
				num.ToString()
			}
		};
		Track("clientreport_loading_complete", properties);
		Flush();
	}

	public void TAEvent_LoginPage()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_loginpage", properties);
		Flush();
	}

	public void TAEvent_ShaderPreload()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_shader_preload", properties);
		Flush();
	}

	public void TAEvent_ShaderPreloadComplete()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_shader_success", properties);
		Flush();
	}

	public void TAEvent_DeviceReject()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			},
			{
				"extra_3",
				SystemInfo.systemMemorySize.ToString()
			}
		};
		Track("clientreport_2g_reject", properties);
		Flush();
	}

	public void TAEvent_PrologueVideoStart()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_video_start", properties);
		Flush();
	}

	public void TAEvent_PrologueVideoCompleted()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_video_end", properties);
		Flush();
	}

	public void TAEvent_PrologueUICompleted()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_foreword_end", properties);
		Flush();
	}

	public void TAEvent_EnterLoginState()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_login_scene", properties);
		Flush();
	}

	public void TAEvent_EnterLoginWindow()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_login_page", properties);
		Flush();
	}

	public void TAEvent_GetIpApi()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_get_ip_attempt", properties);
		Flush();
	}

	public void TAEvent_GetIpApiSuccess()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_get_ip_success", properties);
		Flush();
	}

	public void TAEvent_SDKInitSuccess()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_sdk_init_success", properties);
		Flush();
	}

	public void TAEvent_LoginAttempt()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_loginattempt", properties);
		Flush();
	}

	public void TAEvent_LoginSuccess()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_loginsuccess", properties);
		Flush();
	}

	public void TAEvent_LoginFailure(string failureId)
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object> { { "extra_1", failureId } };
		Track("clientreport_login_failure", properties);
		Flush();
	}

	public void TAEvent_AnnouncementShow()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "0" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_announcementshow", properties);
		Flush();
	}

	public void TAEvent_AnnouncementClose(float time)
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "0" },
			{
				"extra_2",
				funnelIndex.ToString()
			},
			{
				"extra_3",
				time.ToString()
			}
		};
		Track("clientreport_announcementclose", properties);
		Flush();
	}

	public void TAEvent_EnterGameAttempt()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_entergameattempt", properties);
		Flush();
	}

	public void SetPrepareLoginLobbyTimeStamp()
	{
		_prepareLoginLobbyTimeStamp = DateTime.UtcNow;
	}

	public void TAEvent_GetLoginUrl()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_get_server_attempy", properties);
		Flush();
	}

	public void TAEvent_GetLoginUrlSuccess()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_get_server_success", properties);
		Flush();
	}

	public void TAEvent_ZoneIdInvalid()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_re_sdklogin", properties);
		Flush();
	}

	public void TAEvent_GetServerList()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_get_serverlocation_attempt", properties);
		Flush();
	}

	public void TAEvent_GetServerListSuccess()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_get_serverlocation_success", properties);
		Flush();
	}

	public void TAEvent_TcpConnect()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_tcp_attempt", properties);
		Flush();
	}

	public void TAEvent_TcpConnectSuccess()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_tcp_success", properties);
		Flush();
	}

	public void TAEvent_ScLoginSuccess()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_sc_login_success", properties);
		Flush();
	}

	public void TAEvent_ScLoginFailure()
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_tsc_login_failure", properties);
		Flush();
	}

	public void TAEvent_EnterGame()
	{
		double totalSeconds = (DateTime.UtcNow - _prepareLoginLobbyTimeStamp).TotalSeconds;
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			},
			{
				"extra_3",
				totalSeconds.ToString()
			}
		};
		CSnapLogInstance.Publish("[Thinking] Begin track TAEvent_EnterGame");
		Track("clientreport_entergame", properties);
		Flush();
		CSnapLogInstance.Publish("[Thinking] track TAEvent_EnterGame finish");
	}

	public void TAEvent_UserAgreement(int value)
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_useragreement", properties);
		Flush();
	}

	public void TAEvent_Privacy(int value)
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			}
		};
		Track("clientreport_privacy", properties);
		Flush();
	}

	public void TAEvent_Guide(int mapId, int guideGroupId, int guideStepId, bool isForce = false)
	{
		if (guideGroupId != 0 || guideStepId != 0)
		{
			funnelIndex++;
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{ "extra_1", "1" },
				{
					"extra_2",
					funnelIndex.ToString()
				},
				{
					"extra_3",
					mapId.ToString()
				},
				{
					"extra_4",
					guideGroupId.ToString()
				},
				{
					"extra_5",
					guideStepId.ToString()
				}
			};
			Track("clientreport_guide", properties);
			Flush();
		}
	}

	public void TAEvent_Guide_Skip(int mapId)
	{
		funnelIndex++;
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", "1" },
			{
				"extra_2",
				funnelIndex.ToString()
			},
			{
				"extra_3",
				mapId.ToString()
			}
		};
		Track("clientreport_guideskip", properties);
		Flush();
	}

	public void TAEvent_Guide_Mode_Mark(DAGuideIndex index, int value)
	{
		PlayerPrefs.SetInt($"XProject_GuideModeCompete_{index}", value);
	}

	public int TAEvent_Guide_Mode_Get_Mark(DAGuideIndex index)
	{
		return PlayerPrefs.GetInt($"XProject_GuideModeCompete_{index}", 0);
	}

	public void TAEvent_Hotfix_Start_Mark(int value)
	{
		PlayerPrefs.SetInt("XProject_TAEvent_Hotfix_Start_Mark", value);
	}

	public int TAEvent_Hotfix_Start_Get_Mark()
	{
		return PlayerPrefs.GetInt("XProject_TAEvent_Hotfix_Start_Mark", 0);
	}

	public void TAEvent_Hotfix_End_Mark(int value)
	{
		PlayerPrefs.SetInt("XProject_TAEvent_Hotfix_End_Mark", value);
	}

	public int TAEvent_Hotfix_End_Get_Mark()
	{
		return PlayerPrefs.GetInt("XProject_TAEvent_Hotfix_End_Mark", 0);
	}

	public void TAEvent_Start_Game()
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("open", string.Empty);
	}

	public void TAEvent_Download_Res()
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("update", string.Empty);
	}

	public void TAEvent_Hotfix_Start()
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("hotfix_start", string.Empty);
	}

	public void TAEvent_Hotfix_End()
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("hotfix_end", string.Empty);
	}

	public void TAEvent_Register()
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("register", MicaSDKHelper.GetDefJsonWithUID(m_userId));
	}

	public void TAEvent_Create_User()
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("create_character", MicaSDKHelper.GetDefJsonWithUID(m_userId));
	}

	public void TAEvent_User_Login()
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("login", MicaSDKHelper.GetDefJsonWithUID(m_userId));
	}

	public void TAEvent_User_LvUp()
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("level_up", MicaSDKHelper.GetDefJsonWithUID(m_userId));
	}

	public void TAEvent_Purchase(int rechargeId, bool first, string transactionId)
	{
		if (first)
		{
			MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("first_purchase", MicaSDKHelper.GetDefJsonWithUID(m_userId));
		}
		Recharge recharge = PbConfigManager.GetTables().TbRecharge.Get(rechargeId);
		string value = "Unknown";
		if (recharge.ProductName.HasValue)
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)recharge.ProductName.Value, out value);
		}
		string payPriceUs = recharge.PayPriceUs;
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("purchase", MicaSDKHelper.GetPurchaseJson(m_userId, "USD", payPriceUs, recharge.ProductId, value, transactionId));
	}

	public void TAEvent_DevicePerformance(int deviceLevel, float socScore, string performancePath)
	{
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "device_level", deviceLevel },
			{ "soc_score", socScore },
			{ "performance_path", performancePath }
		};
		Track("device_performance", properties);
		Flush();
	}

	public void TAEvent_SettingLan(string oldValue, string newValue)
	{
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", oldValue },
			{ "extra_2", newValue }
		};
		Track("bh_set_language", properties);
		Flush();
	}

	public void TAEvent_SettingFPS(int oldValue, int newValue)
	{
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{
				"extra_1",
				oldValue.ToString()
			},
			{
				"extra_2",
				newValue.ToString()
			}
		};
		Track("bh_set_fps", properties);
		Flush();
	}

	public void TAEvent_SettingGF(int oldValue, int newValue)
	{
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{
				"extra_1",
				oldValue.ToString()
			},
			{
				"extra_2",
				newValue.ToString()
			}
		};
		Track("bh_set_gf", properties);
		Flush();
	}

	public void TAEvent_SettingLan_FPS_GF_Snap(string language, int fps, int gf)
	{
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "extra_1", language },
			{
				"extra_2",
				fps.ToString()
			},
			{
				"extra_3",
				gf.ToString()
			}
		};
		Track("bh_set_snap", properties);
		Flush();
	}

	public void TAEvent_GameOperationPicture_JumpTo(GameOperationPictureTypeEnum sourceRoute, int id, int jumpType, string jumpParam)
	{
		if (jumpType >= 0)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			int num = (int)sourceRoute;
			dictionary.Add("extra_1", num.ToString());
			dictionary.Add("extra_2", id.ToString());
			dictionary.Add("extra_3", jumpType.ToString());
			dictionary.Add("extra_4", jumpParam);
			Dictionary<string, object> properties = dictionary;
			Track("clientreport_page_click", properties);
			Flush();
		}
	}

	public void TAEvent_Media_follow(int tbid)
	{
		if (tbid >= 0)
		{
			Dictionary<string, object> properties = new Dictionary<string, object> { 
			{
				"extra_1",
				tbid.ToString()
			} };
			Track("bh_click_media_follow", properties);
			Flush();
		}
	}

	public void TAEvent_Click_Media_Button(int targetPlatform)
	{
		Dictionary<string, object> properties = new Dictionary<string, object> { 
		{
			"extra_1",
			targetPlatform.ToString()
		} };
		Track("bh_click_media_button", properties);
	}

	public void TAEvent_Share_Act(int shareType, string contentId)
	{
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{
				"extra_1",
				shareType.ToString()
			},
			{ "extra_2", contentId }
		};
		Track("bh_share_act", properties);
	}

	public void TAEvent_Share_End(int shareType, string contentId, bool succeed, bool imgSaved, int targetPlatform)
	{
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{
				"extra_1",
				shareType.ToString()
			},
			{ "extra_2", contentId },
			{
				"extra_3",
				succeed ? "1" : "2"
			},
			{
				"extra_4",
				imgSaved ? "1" : "0"
			},
			{
				"extra_5",
				targetPlatform.ToString()
			}
		};
		Track("bh_share_end", properties);
	}

	public void TAEvent_bh_page_exposure(int type, int id, int subId = 0)
	{
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{
				"extra_1",
				type.ToString()
			},
			{
				"extra_2",
				id.ToString()
			},
			{
				"extra_3",
				subId.ToString()
			}
		};
		Track("bh_page_exposure", properties);
		Flush();
	}

	public void TAEvent_EmotesAni_Use(int id, bool inBattle, int sceneId = 0, int modeId = 0)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			{
				"extra_1",
				id.ToString()
			},
			{
				"extra_2",
				inBattle ? "2" : "1"
			}
		};
		if (inBattle)
		{
			dictionary.Add("extra_3", sceneId.ToString());
			dictionary.Add("extra_4", modeId.ToString());
		}
		Track("bh_emotesanimation_use", dictionary);
	}

	public void TAEvent_bh_click_appstore_score(string name)
	{
		Dictionary<string, object> properties = new Dictionary<string, object> { { "extra_1", name } };
		Track("bh_click_appstore_score", properties);
	}

	public void TAEvent_SubpackageDownloadEvent(bool isStart, string groupName, string tagName)
	{
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{
				"extra_1",
				isStart ? "0" : "1"
			},
			{ "extra_2", groupName },
			{ "extra_3", tagName }
		};
		Track("bh_client_resource_download", properties);
		Flush();
	}

	public void TAEvent_SettingDeviceInfo()
	{
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{
				"extra_1",
				SystemInfo.deviceModel
			},
			{
				"extra_2",
				SystemInfo.deviceUniqueIdentifier
			},
			{
				"extra_3",
				SystemInfo.deviceName
			},
			{ "extra_4", "N/A" },
			{
				"extra_5",
				SystemInfo.deviceModel.Split(' ')[0]
			},
			{ "extra_6", "N/A" },
			{
				"extra_7",
				SystemInfo.processorType
			},
			{ "extra_8", "N/A" },
			{
				"extra_9",
				SystemInfo.processorType
			},
			{ "extra_10", "" },
			{
				"extra_11",
				SystemInfo.processorType
			},
			{
				"extra_12",
				SystemInfo.processorFrequency.ToString()
			},
			{ "extra_13", "" },
			{ "extra_14", "" },
			{
				"extra_15",
				SystemInfo.graphicsDeviceName
			},
			{
				"extra_16",
				SystemInfo.graphicsShaderLevel.ToString()
			},
			{
				"extra_17",
				SystemInfo.graphicsMemorySize.ToString()
			},
			{
				"extra_18",
				SystemInfo.graphicsDeviceType.ToString()
			},
			{
				"extra_19",
				SystemInfo.graphicsDeviceVersion
			},
			{
				"extra_20",
				SystemInfo.supportedRenderTargetCount.ToString()
			},
			{
				"extra_21",
				SystemInfo.supportsComputeShaders.ToString()
			},
			{
				"extra_22",
				SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_4x4).ToString()
			},
			{
				"extra_23",
				SystemInfo.SupportsTextureFormat(TextureFormat.ETC2_RGBA8).ToString()
			},
			{
				"extra_24",
				SystemInfo.supportsInstancing.ToString()
			},
			{ "extra_25", "" },
			{
				"extra_26",
				GetCPUBigCoreCount()
			},
			{
				"extra_27",
				GetCPUMiddleCoreCount()
			},
			{
				"extra_28",
				GetCPUSmallCoreCount()
			},
			{
				"extra_29",
				GetCPUFrequencyAndCapacity()
			},
			{
				"extra_30",
				IsSRPSupported().ToString()
			},
			{ "extra_31", "" },
			{
				"extra_32",
				Graphics.activeTier.ToString()
			},
			{
				"extra_33",
				IsEmulator().ToString()
			},
			{
				"extra_34",
				SystemInfo.supportsSetConstantBuffer.ToString()
			},
			{
				"extra_35",
				SystemInfo.supportsMipStreaming.ToString()
			},
			{
				"extra_36",
				SystemInfo.copyTextureSupport.ToString()
			},
			{ "extra_37", "" },
			{ "extra_38", "" },
			{ "extra_39", "" },
			{ "extra_40", "" },
			{ "extra_41", "" },
			{
				"extra_42",
				SystemInfo.systemMemorySize.ToString()
			}
		};
		TrackFirst("clientreport_device_info", properties);
		Flush();
	}

	public static bool IsEmulator()
	{
		string text = SystemInfo.deviceModel.ToLower();
		string text2 = SystemInfo.deviceName.ToLower();
		string[] array = new string[9] { "google_sdk", "emulator", "android sdk built for x86", "generic", "genymotion", "x86", "goldfish", "ranchu", "sdk" };
		foreach (string value in array)
		{
			if (text.Contains(value) || text2.Contains(value))
			{
				return true;
			}
		}
		if (SystemInfo.processorType.ToLower().Contains("intel"))
		{
			return true;
		}
		if (!SystemInfo.supportsAccelerometer || !SystemInfo.supportsGyroscope)
		{
			return true;
		}
		if (File.Exists("/system/lib/libc_malloc_debug_qemu.so") || File.Exists("/sys/qemu_trace") || File.Exists("/system/bin/qemu-props"))
		{
			return true;
		}
		return false;
	}

	private bool IsSRPSupported()
	{
		GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
		if (graphicsDeviceType != GraphicsDeviceType.Direct3D11 && graphicsDeviceType != GraphicsDeviceType.Direct3D12 && graphicsDeviceType != GraphicsDeviceType.Vulkan && graphicsDeviceType != GraphicsDeviceType.Metal && graphicsDeviceType != GraphicsDeviceType.OpenGLCore)
		{
			return graphicsDeviceType == GraphicsDeviceType.OpenGLES3;
		}
		return true;
	}

	private string GetCPUBigCoreCount()
	{
		return AndroidSysUtils.BigCoreCount.ToString();
	}

	private string GetCPUMiddleCoreCount()
	{
		return AndroidSysUtils.MiddleCoreCount.ToString();
	}

	private string GetCPUSmallCoreCount()
	{
		return AndroidSysUtils.LittleCoreCount.ToString();
	}

	private string GetCPUFrequencyAndCapacity()
	{
		if (AndroidSysUtils._allCpuInfo != null)
		{
			string text = "";
			{
				foreach (CpuInfo item in AndroidSysUtils._allCpuInfo)
				{
					text += $"{item.Index}_{item.MaxFreq}_{item.Capacity};";
				}
				return text;
			}
		}
		return "Default_Unknown";
	}

	public void DAMicaEvent_PVP_Num()
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("pvp_num", MicaSDKHelper.GetDefJsonWithUID(m_userId));
	}

	public void DAMicaEvent_Role_LevelUp()
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("bh_rolelvup", MicaSDKHelper.GetDefJsonWithUID(m_userId));
	}

	public void DAMicaEvent_Online_Reward_Get()
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("bh_act_online_reward_get", MicaSDKHelper.GetDefJsonWithUID(m_userId));
	}

	public void DAMicaEvent_PVE_Match()
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("bh_pve_match", MicaSDKHelper.GetDefJsonWithUID(m_userId));
	}

	public void TAEvent_Guide_Mode_Compete(DAGuideIndex index)
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet($"guide_{(int)index}", MicaSDKHelper.GetDefJsonWithUID(m_userId));
	}

	public void TAEvent_Tutorial_Compete()
	{
		MonoSingleton<ChannelSDKManager>.Instance.StatsEventPreSet("tutorial", MicaSDKHelper.GetDefJsonWithUID(m_userId));
	}
}
