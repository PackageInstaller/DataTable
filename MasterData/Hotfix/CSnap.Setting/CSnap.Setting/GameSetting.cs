using System;
using UnityEngine;

namespace CSnap.Setting;

public class GameSetting : RuntimeSetting<GameSetting>
{
	[Serializable]
	public class MicaHttpConfig
	{
		public string name;

		public int zoneId;

		public string GAME_NAME;

		public string GAME_CHANNEL_ID;

		public string SDK_ACCOUNT_BASE_URL;

		public string SDK_OTHER_BASE_URL;

		public string SDK_PAY_BASE_URL;

		public string SDK_CONFIG_BASE_URL;

		public string SDK_CS_BASE_URL;

		public string SDK_CS_OSS_URL;

		public string LANGUAGE_TYPE;

		public string EXTEND;
	}

	[Serializable]
	public class HttpServer
	{
		public string name;

		public int serverId;

		public int zoneId;

		public string serviceUrl;

		public string policyUrl;

		public string fontPolicyUrl;

		public string ipCheckUrl;
	}

	[Header("开启新手引导")]
	public bool enableGuide;

	[Header("开启加密")]
	public bool enableEncodeBattleID = true;

	[Header("开启序章")]
	public bool enablePrologue;

	[Header("开启新手关")]
	public bool enableTuorial;

	[Header("开启服务器协议Log")]
	public bool enableNetLog;

	[Header("开启Fov适配")]
	public bool enableFovAdapt;

	[Header("Http配置Json文件路径")]
	public string httpListPath = "Publish/HttpServerList.json";

	[Header("Ip-Api的地址")]
	public string ipApiUrl = "";

	[Header("Debug模式全局公告地址")]
	public string debugGlobalAnnUrl = "";

	[Header("Release模式全局公告地址")]
	public string releaseGlobalAnnUrl = "";

	[Header("服务器路径列表")]
	public HttpServer[] _httpServers;

	[Header("Mica HTTP配置")]
	public MicaHttpConfig[] _micaHttpConfigs;

	[Header("是否进入本地DS")]
	public bool EnterLocalDS;

	public HttpServer[] HttpServers
	{
		get
		{
			return _httpServers;
		}
		set
		{
			_httpServers = value;
		}
	}

	public MicaHttpConfig[] MicaHttpConfigs
	{
		get
		{
			return _micaHttpConfigs;
		}
		set
		{
			_micaHttpConfigs = value;
		}
	}

	public MicaHttpConfig GetMicaHttpConfigByZoneId(int zoneId)
	{
		for (int i = 0; i < _micaHttpConfigs.Length; i++)
		{
			MicaHttpConfig micaHttpConfig = _micaHttpConfigs[i];
			if (micaHttpConfig.zoneId == zoneId)
			{
				return micaHttpConfig;
			}
		}
		if (_micaHttpConfigs.Length == 0)
		{
			return null;
		}
		return _micaHttpConfigs[0];
	}
}
