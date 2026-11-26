using System;
using System.Text;
using Azur.Gameplay.Log;
using COSXML.Utils;
using Lens.Framework.Managers;
using LitJson;
using MJUnionSDK;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public class StaticEventLog
{
	public static string JsonWrap(object obj)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Clear();
			JsonMapper.ToJson(obj, new JsonWriter(stringBuilder)
			{
				PrettyPrint = true
			});
			string result = stringBuilder.ToString();
			stringBuilder.Clear();
			return result;
		}
		catch (Exception ex)
		{
			MJLog.LogError("fsm static event error:{0}", ex.ToString(), ELogModule.Statistic);
			return "";
		}
	}

	public static object StatisticPointBaseData()
	{
		try
		{
			return BuildStatisticPointBaseData(MJSDKManager.GetDeviceInfo(), MJSDKManager.GetGameId(), MJSDKManager.GetAppId());
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static void StatisticPointBaseData(Action<object> callback)
	{
		MJSDKManager.GetDeviceInfo((MJSDKDeviceInfo info) =>
		{
			try
			{
				callback?.Invoke(BuildStatisticPointBaseData(info ?? new MJSDKDeviceInfo(), MJSDKManager.GetGameId(), MJSDKManager.GetAppId()));
			}
			catch (Exception)
			{
				callback?.Invoke(null);
			}
		});
	}

	private static object BuildStatisticPointBaseData(MJSDKDeviceInfo info, int gameId, int appId)
	{
		MJSDKUserInfo userInfo = MJSDKManager.userInfo;
		int num = UnityEngine.Random.Range(1, 1000);
		string text = "resource_loading";
		double num2 = TimeUtils.GetCurrentTime(TimeUnit.Milliseconds);
		string log_id = $"{gameId}_{text}_{num2}_{num}";
		long log_timestamp = (long)num2;
		string device_id = info.device_id;
		string open_id = ((userInfo != null) ? userInfo.openId : "");
		string empty = string.Empty;
		string empty2 = string.Empty;
		_ = $"{gameId}_{text}_{num2}_{num}";
		return new
		{
			log_id = log_id,
			log_timestamp = log_timestamp,
			device_id = device_id,
			open_id = open_id,
			role_id = 0,
			game_id = gameId,
			app_id = appId,
			platform = info.platform,
			server_id = empty,
			role_level = 0,
			node_id = empty2,
			related_event_log_id = "",
			init_trace_id = string.Empty,
			previous_trace_id = string.Empty,
			current_trace_id = string.Empty,
			appver = InfoManager.AppVersion
		};
	}
}
