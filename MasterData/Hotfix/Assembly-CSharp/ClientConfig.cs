using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using GF2.SDK.Define;
using LitJson;
using LogEngine;
using MICASDK;
using UnityEngine;
using UnityEngine.Networking;

public static class ClientConfig
{
	[CompilerGenerated]
	private sealed class _003CPostUrlDataCoroutine_003Ed__91 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string url;

		public Dictionary<string, string> header;

		public Action<JsonData> onComplete;

		private UnityWebRequest _003Cwww_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CPostUrlDataCoroutine_003Ed__91(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Cwww_003E5__2 = UnityWebRequest.Post(url, string.Empty);
				foreach (KeyValuePair<string, string> item in header)
				{
					_003Cwww_003E5__2.SetRequestHeader(item.Key, item.Value);
				}
				_003Cwww_003E5__2.SendWebRequest();
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if (!_003Cwww_003E5__2.isDone && string.IsNullOrEmpty(_003Cwww_003E5__2.error))
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			if (!string.IsNullOrEmpty(_003Cwww_003E5__2.error) || _003Cwww_003E5__2.downloadHandler.data.Length == 0)
			{
				LoggerHelper.Error($"下载服务器配置失败！ResponseCode: {_003Cwww_003E5__2.responseCode}, Error: {_003Cwww_003E5__2.error}");
				_003Cwww_003E5__2.Dispose();
				_003Cwww_003E5__2 = null;
				onComplete?.Invoke(null);
				return false;
			}
			string text = _003Cwww_003E5__2.downloadHandler.text;
			_003Cwww_003E5__2.Dispose();
			_003Cwww_003E5__2 = null;
			LoggerHelper.Info("[Oss Res Url]" + url + "获取的数据回调内容: \n " + text);
			JsonData obj = JsonMapper.ToObject(text);
			onComplete?.Invoke(obj);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_GetActivityUrl_003Ed__92 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string url;

		private UnityWebRequest _003Cwww_003E5__2;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((ushort)(*unchecked((int*)(nint)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((ushort)(*unchecked((int*)(nint)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003C_GetActivityUrl_003Ed__92(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Cwww_003E5__2 = UnityWebRequest.Get(url);
				_003Cwww_003E5__2.SendWebRequest();
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if (!_003Cwww_003E5__2.isDone && string.IsNullOrEmpty(_003Cwww_003E5__2.error))
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			if (!string.IsNullOrEmpty(_003Cwww_003E5__2.error) || _003Cwww_003E5__2.downloadHandler.data.Length == 0)
			{
				LoggerHelper.Error("下载服务器配置失败！" + _003Cwww_003E5__2.error);
				_003Cwww_003E5__2.Dispose();
				_003Cwww_003E5__2 = null;
				return false;
			}
			string text = _003Cwww_003E5__2.downloadHandler.text;
			_003Cwww_003E5__2.Dispose();
			_003Cwww_003E5__2 = null;
			LoggerHelper.Info("[Oss Res Url]获取的数据回调内容: \n " + text);
			_platformUrlInfos.Clear();
			JsonData jsonData = JsonMapper.ToObject(text);
			if (jsonData.get_Item("code").Int == 0)
			{
				JsonData jsonData2 = jsonData.get_Item("data");
				foreach (string key in jsonData2.Keys)
				{
					if (_platformUrlInfos.ContainsKey(key))
					{
						_platformUrlInfos.set_Item(key, jsonData2.get_Item(key).String);
					}
					else
					{
						_platformUrlInfos.Add(key, jsonData2.get_Item(key).String);
					}
				}
			}
			else
			{
				LoggerHelper.Error(string.Format("[Oss Res Url]信息获取失败，错误代码：{0}", jsonData.get_Item("code").Int));
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(40006u, null, null);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public const string PREF_KEY_STCTABLE_VERSION = "StcTableVersion";

	public const string PREF_KEY_CLIENT_VERSION = "ClientVersion";

	public const string PREF_KEY_CACHE_RES_VERSION = "CacheResVersion";

	public const string PREF_KEY_FIRST_RES_VERSION = "FirstResVersion";

	public const string PREF_KEY_CODE_RES_VERSION = "CodeResVersion";

	public const string PHASE_UPDATE_FINISH = "PhaseUpdatFinish";

	public const string PREF_KEY_CODE_CLIENT_Path = "ClientPath";

	public const string PREF_KEY_COPY_STREAMINGASSET = "CopyStreamingAsset";

	public const string PREF_KEY_COPY_STREAMINGASSET2 = "CopyStreamingAsset2";

	public const string PREF_KEY_HADE_DOWN_NOSMALLPACK_RES = "DownlodNoSmallPackRes";

	public const string PREF_KEY_BINARY_DATA = "DownlodBinaryData";

	public const string PREF_KEY_BINARY_DATA_BT = "DownlodBinaryData_BT";

	public const string PREF_KEY_BACKGROUNDDOWN_DATA = "BackgroundDownload";

	public const string PREF_KEY_LAST_DOWNLOAD_RES_VERSION = "LastDownloadResVersion";

	public static readonly string ServerList_Main_URL = "";

	public const string PREF_KEY_SERVER_SELECTED = "SelectedServerName";

	public const string PREF_KEY_FIRST_INSTALL = "ClientFirstInstall";

	public const string INSTALLER_CHANNEL_INFO = "ChannelInfo";

	private static Dictionary<string, string> _platformUrlInfos = new Dictionary<string, string>();

	private static long requireOssTime;

	private static string m_LogReportUrl;

	private static readonly Dictionary<int, string> LanguageType2TagDict = new Dictionary<int, string>
	{
		[0] = "cn",
		[1] = "jp",
		[2] = "ko",
		[3] = "en",
		[4] = "tw",
		[5] = "fr",
		[6] = "de",
		[7] = "es",
		[8] = "pt",
		[9] = "th",
		[10] = "vt"
	};

	private static readonly Dictionary<string, int> LanguageTag2TypeDict = new Dictionary<string, int>
	{
		["cn"] = 0,
		["jp"] = 1,
		["ko"] = 2,
		["en"] = 3,
		["tw"] = 4,
		["fr"] = 5,
		["de"] = 6,
		["es"] = 7,
		["pt"] = 8,
		["th"] = 9,
		["vt"] = 10
	};

	private static int s_BTVersion = -1;

	public static GFVersion ClientVersion { get; private set; }

	public static GFVersion ResVersion { get; private set; }

	public static GFVersion CacheResVersion
	{
		get
		{
			string text = PlayerPrefs.GetString("CacheResVersion");
			if (!string.IsNullOrEmpty(text))
			{
				return GFVersion.Parse(text);
			}
			return null;
		}
	}

	public static string PCLauncherPath => GameSettingConfig.GetString("ClientPath");

	public static string InstallerChannelInfo => GameSettingConfig.GetString("ChannelInfo");

	public static bool IsAudit { get; private set; }

	public static GFVersion AuditVersion { get; private set; }

	public static GFVersion BinaryVersion { get; private set; }

	public static string ReqServerListJson { get; private set; }

	public static Dictionary<string, string> ReqServerList { get; private set; }

	public static string CurrentServerConfig { get; set; }

	public static string CurrentServerName { get; set; }

	public static string ReqMainUrl { get; private set; }

	public static string ReqGateUrl { get; private set; }

	public static string ReqResUrl { get; private set; }

	public static string ReqPostPosterUrl { get; private set; }

	public static string RootResUrl { get; private set; }

	public static string OssResUrl { get; private set; }

	public static string PostWebUrl { get; private set; }

	public static string GachaRecordUrl { get; private set; }

	public static string LogReportUrl
	{
		get
		{
			return m_LogReportUrl;
		}
		set
		{
			m_LogReportUrl = value;
		}
	}

	public static string PostUrl { get; private set; }

	public static string PosterUrl { get; private set; }

	public static string BannerUrl { get; private set; }

	public static string Platform { get; private set; }

	public static string StcTableVersion { get; private set; } = "1";

	public static string StcTableUrl { get; private set; }

	public static string DownloadAddress { get; private set; }

	public static int ResForceVersion => ResVersion.Major * 10000 + ResVersion.Minor;

	public static string BaseVersionPath => $"{ResVersion.Major}.{ResVersion.Minor}.0";

	public static int BVBTVersion
	{
		get
		{
			if (s_BTVersion == -1)
			{
				string lJOKKHADJFE = "Assets/BT/BTVersion.txt";
				byte[] bytes = Singleton<AHLDGDCHIPA>.Instance.KJGJDMKBCJI(lJOKKHADJFE);
				if (!int.TryParse(Encoding.UTF8.GetString(bytes).Trim(), out s_BTVersion))
				{
					s_BTVersion = 0;
				}
			}
			return s_BTVersion;
		}
	}

	public static void SetVersion(string version)
	{
		if (!GFVersion.TryParse(version, out var result))
		{
			UnityEngine.Debug.LogError("设置版本错误：" + version);
			return;
		}
		UnityEngine.Debug.Log("设置客户端版本：" + result);
		ClientVersion = result;
	}

	public static void SetResVersion(string version)
	{
		string text = GameSettingConfig.GetString("C_DEV_CUSTOM_SERVER_VERSION", version);
		LoggerHelper.Info("服务器版本号是" + version + ",修正版本号" + text);
		LoggerHelper.Info("平台类型:PC");
		LoggerHelper.Info("构建类型:RELEASE");
		ResVersion = GFVersion.Parse(text);
	}

	public static void RecordCacheResVersion()
	{
		PlayerPrefs.SetString("CacheResVersion", ResVersion.ToString());
	}

	public static void SetAuditEnable(bool enable)
	{
		IsAudit = enable;
	}

	public static void SetAuditVersion(string version)
	{
		if (IsAudit)
		{
			ResVersion = GFVersion.Parse(version);
		}
		AuditVersion = GFVersion.Parse(version);
	}

	public static void SetBinaryDataVersion(string version)
	{
		UnityEngine.Debug.Log($"二进制版本号是{version} 是否审核中 {IsAudit}");
		BinaryVersion = GFVersion.Parse(version);
	}

	public static void SetReqServerList(string configList)
	{
		ReqServerListJson = configList;
		ReqServerList = new Dictionary<string, string>();
		JSONObject asObject = JSONNode.Parse(configList).AsObject;
		foreach (string key in asObject.Keys)
		{
			ReqServerList.Add(key, ((JSONNode)asObject).get_Item(key));
		}
	}

	public static void SetReqMainUrl(string url)
	{
		ReqMainUrl = url;
		UnityEngine.Debug.Log("设置Main地址：" + url);
	}

	public static void SetGateReqUrl(string url)
	{
		ReqGateUrl = url;
		UnityEngine.Debug.Log("设置Gate地址：" + url);
	}

	public static void SetReqResUrl(string url)
	{
		ReqResUrl = url;
		UnityEngine.Debug.Log("设置资源地址：" + url);
	}

	public static void SetReqPostPosterUrl(string url)
	{
		ReqPostPosterUrl = url;
	}

	public static void TryRequireOssResUrl()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num - requireOssTime >= 5)
		{
			requireOssTime = num;
			string baseUrl = Singlet<PlatformLoginManager>.Instance.AccountAgent.BaseUrl;
			string url = ((!baseUrl.EndsWith("/")) ? (baseUrl + "/client_game_url") : (baseUrl + "client_game_url"));
			GameRootTypeClass.GetInstance().StartCoroutineSys(_GetActivityUrl(url));
		}
	}

	public static void PostUrlData(string url, Dictionary<string, string> param, Action<JsonData> onComplete = null)
	{
		GameRootTypeClass.GetInstance().StartCoroutineSys(PostUrlDataCoroutine(url, param, onComplete));
	}

	[IteratorStateMachine(typeof(_003CPostUrlDataCoroutine_003Ed__91))]
	private static IEnumerator PostUrlDataCoroutine(string url, Dictionary<string, string> header, Action<JsonData> onComplete)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CPostUrlDataCoroutine_003Ed__91(0)
		{
			url = url,
			header = header,
			onComplete = onComplete
		};
	}

	[IteratorStateMachine(typeof(_003C_GetActivityUrl_003Ed__92))]
	private static IEnumerator _GetActivityUrl(string url)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003C_GetActivityUrl_003Ed__92(0)
		{
			url = url
		};
	}

	public static void SetResUrl(string url)
	{
		RootResUrl = url;
		StcTableUrl = url + "/data/" + StcTableVersion;
	}

	public static void SetOssResUrl(string url)
	{
		OssResUrl = url;
	}

	public static string GetPostWebUrl()
	{
		return $"{PostWebUrl}&uid={Singleton<AccountNetCmdHandler>.Instance.GetUID()}&version={FMEBAMIBCNF.AOPDHIEKCAC}&volume={DOIAAKIFOEE.BEKFODABDDP}&language={Singleton<AccountNetCmdHandler>.Instance.DBJPDFFPKBF.get_Item(GameRoot.Instance.LanguageType)}&sub_id={Singlet<PlatformLoginManager>.Instance.GetADChannelID}";
	}

	public static void SetPostWebUrl(string url)
	{
		PostWebUrl = url;
	}

	public static void SetGachaRecordUrl(string url)
	{
		GachaRecordUrl = url;
	}

	public static void SetLogReportUrl(string url)
	{
		LogReportUrl = url;
		Singleton<MessageSystemEx>.Instance.SendMessage(GDFCFIOPPGE.OnSetLogReportUrl, null, null);
	}

	public static void SetPostUrl(string url)
	{
		PostUrl = url;
	}

	public static void SetPosterUrl(string url)
	{
		PosterUrl = url;
	}

	public static void SetBannerUrl(string url)
	{
		BannerUrl = url;
	}

	public static string GetPlatformUrl(string key)
	{
		if (_platformUrlInfos.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	public static string GetPlatformUrlAutoReq(string key)
	{
		string platformUrl = GetPlatformUrl(key);
		if (string.IsNullOrEmpty(platformUrl))
		{
			TryRequireOssResUrl();
		}
		return platformUrl;
	}

	public static void SetPlatform(string platform)
	{
		Platform = platform;
	}

	public static void SetStcTableVersion(string version)
	{
		StcTableVersion = version;
	}

	public static void SetDownloadAddress(string address)
	{
		DownloadAddress = address;
	}

	public static string GetTagByLanguageType(int language)
	{
		return LanguageType2TagDict.get_Item(language);
	}

	public static int GetLanguageTypeByTag(string tag)
	{
		return LanguageTag2TypeDict.get_Item(tag);
	}
}
