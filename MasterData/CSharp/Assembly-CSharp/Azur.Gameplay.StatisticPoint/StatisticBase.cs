using System;
using Azur.Gameplay.Core.Misc;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using MJUnionSDK;
using UnityEngine;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticBase : IClass
{
	public string log_id;

	public long log_timestamp;

	public string device_id;

	public string open_id;

	public long role_id;

	public int game_id;

	public int app_id;

	public string platform;

	public string server_id;

	public int role_level;

	public string node_id;

	public string related_event_log_id;

	public string init_trace_id;

	public string previous_trace_id;

	public string current_trace_id;

	public string appver;

	public string session_id;

	public ulong player_uuid;

	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public void InitData(string eventName)
	{
		MJSDKDeviceInfo deviceInfo = MJSDKManager.GetDeviceInfo();
		FillData(eventName, deviceInfo, MJSDKManager.GetGameId(), MJSDKManager.GetAppId(), MJSDKManager.GetSessionId());
	}

	public void InitData(string eventName, Action callback)
	{
		MJSDKManager.GetDeviceInfo((MJSDKDeviceInfo info) =>
		{
			FillData(eventName, info ?? new MJSDKDeviceInfo(), MJSDKManager.GetGameId(), MJSDKManager.GetAppId(), MJSDKManager.GetSessionId());
			callback?.Invoke();
		});
	}

	private void FillData(string eventName, MJSDKDeviceInfo info, int gameId, int appId, string sessionId)
	{
		MJSDKUserInfo userInfo = MJSDKManager.userInfo;
		double num = Math.Ceiling(TimeUtility.NowMS);
		int arg = UnityEngine.Random.Range(1, 1000);
		long arg2 = ((AzurWorld.playerMgr != null) ? AzurWorld.playerMgr.myPlayerId : 0);
		log_id = StringTool.Format("{0}_{1}_{2}_{3}", gameId, eventName, num, arg);
		log_timestamp = (long)num;
		device_id = info.device_id;
		open_id = userInfo.openId;
		role_id = arg2;
		game_id = gameId;
		app_id = appId;
		platform = info.platform;
		server_id = ((AzurWorld.StatisticPointMgr != null) ? AzurWorld.StatisticPointMgr.servetId : string.Empty);
		role_level = ((AzurWorld.playerMgr != null) ? AzurWorld.playerMgr.myPlayerData.baseInfoData.level : 0);
		node_id = ((AzurWorld.StatisticPointMgr != null) ? AzurWorld.StatisticPointMgr.nodeId : string.Empty);
		related_event_log_id = StringTool.Format("{0}_{1}_{2}_{3}", gameId, arg2, num, arg);
		init_trace_id = string.Empty;
		previous_trace_id = string.Empty;
		current_trace_id = string.Empty;
		appver = InfoManager.AppVersion;
		session_id = sessionId;
		player_uuid = ((AzurWorld.playerMgr != null) ? AzurWorld.playerMgr.myPlayerData.displayPlayerId : 0);
	}

	public void OnReset()
	{
		log_id = null;
		log_timestamp = 0L;
		device_id = null;
		open_id = null;
		role_id = 0L;
		game_id = 0;
		app_id = 0;
		platform = null;
		server_id = null;
		role_level = 0;
		node_id = null;
		related_event_log_id = null;
		init_trace_id = null;
		previous_trace_id = null;
		current_trace_id = null;
		appver = null;
		session_id = null;
	}
}
