using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using BestHTTP;
using Lens;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Login;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using LitJson;
using MJUnionSDK;
using UnityEngine;

namespace Azur.Gameplay.Modules.AzurSystem;

public class AnnouncementManager : Singleton<AnnouncementManager>
{
	public delegate void ReqAnnouncementCallback(AnnouncementRespond respond, int code);

	private class ServerOpenCheckBatch
	{
		public readonly List<Action<bool>> callbacks = new List<Action<bool>>(4);

		public int timeoutTimerId;

		public void Complete(bool isOpen)
		{
			OnAnnouncementServerOpenChecked(this, isOpen);
		}

		public void OnTimeout(float deltaTime)
		{
			Complete(isOpen: false);
		}
	}

	public enum StaticPointNewsType
	{
		ManualClick = 1,
		Close,
		Jump,
		ExternalLinkJump,
		SdkLinkJump
	}

	private static AnnouncementRespond m_CacheRespondData;

	private static ReqAnnouncementCallback m_ReqAnnouncementCallback;

	private static float m_NextCanReqTime;

	private static readonly List<ReqAnnouncementCallback> s_Pending = new List<ReqAnnouncementCallback>(8);

	private static HTTPRequest s_InFlight = null;

	private static ServerOpenCheckBatch s_ServerOpenCheck;

	private int _timerId;

	private int _startTimerId;

	private static AnnouncementStore m_announcementStore => StoreManager.GetStore<AnnouncementStore>();

	public AnnouncementStore GetAnnouncementStore()
	{
		return m_announcementStore;
	}

	internal static void CheckAnnouncementServerOpen(Action<bool> callback)
	{
		if (s_ServerOpenCheck != null)
		{
			if (callback != null)
			{
				s_ServerOpenCheck.callbacks.Add(callback);
			}
			return;
		}
		ServerOpenCheckBatch serverOpenCheckBatch = new ServerOpenCheckBatch();
		if (callback != null)
		{
			serverOpenCheckBatch.callbacks.Add(callback);
		}
		s_ServerOpenCheck = serverOpenCheckBatch;
		try
		{
			double num = 4.0 * (HTTPManager.ConnectTimeout.TotalSeconds + 10.0 + 1.0);
			double num2 = Math.Max(60.0, num * (double)(1 + (InfoManager.ApiUrlBackList?.Count ?? 0)) + 10.0);
			serverOpenCheckBatch.timeoutTimerId = TimerMgr.instance.Once(serverOpenCheckBatch.OnTimeout, (float)num2, "AnnouncementServerOpenTimeout");
			LoginManager.GetIsSeverOpen(serverOpenCheckBatch.Complete);
		}
		catch (Exception)
		{
			serverOpenCheckBatch.Complete(isOpen: false);
		}
	}

	private static void OnAnnouncementServerOpenChecked(ServerOpenCheckBatch batch, bool isOpen)
	{
		if (s_ServerOpenCheck != batch)
		{
			return;
		}
		s_ServerOpenCheck = null;
		if (batch.timeoutTimerId != 0)
		{
			TimerMgr.instance.Stop(batch.timeoutTimerId);
			batch.timeoutTimerId = 0;
		}
		foreach (Action<bool> callback in batch.callbacks)
		{
			try
			{
				callback(isOpen);
			}
			catch (Exception ex)
			{
				MJLog.LogError("[公告回调异常] {0}", ex.ToString(), ELogModule.Announcement);
			}
		}
		batch.callbacks.Clear();
	}

	public static void ReqAnnouncementData(ReqAnnouncementCallback callback)
	{
		CheckAnnouncementServerOpen((bool isOpen) =>
		{
			GameLaunchResponseServer selectServer = InfoManager.SelectServer;
			if (selectServer == null || string.IsNullOrEmpty(selectServer.addr))
			{
				PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
				pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_notice_server_not_open");
				pageCommonTipParams.hideConfirm = true;
				pageCommonTipParams.hideCancel = true;
				GameUtil.ShowCommonTip(pageCommonTipParams);
				SafeInvoke(callback, m_CacheRespondData, 1);
			}
			else
			{
				DoRequest(callback);
			}
		});
	}

	public static void GetGateWayData(Action<AnnouncementRespond, int> callback = null)
	{
		ReqGateWayData((AnnouncementRespond respond, int code) =>
		{
			callback?.Invoke(respond, code);
		});
	}

	public static void ReqGateWayData(ReqAnnouncementCallback callback)
	{
		CheckAnnouncementServerOpen((bool isOpen) =>
		{
			if (InfoManager.SelectServer == null)
			{
				PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
				pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_notice_server_not_open");
				pageCommonTipParams.hideConfirm = true;
				pageCommonTipParams.hideCancel = true;
				GameUtil.ShowCommonTip(pageCommonTipParams);
				SafeInvoke(callback, null, 1);
			}
			else
			{
				DoRequest(callback);
			}
		});
	}

	public static void DoRequest(ReqAnnouncementCallback callback)
	{
		if (Time.realtimeSinceStartup < m_NextCanReqTime)
		{
			if (m_CacheRespondData != null)
			{
				SafeInvoke(callback, m_CacheRespondData, 0);
				return;
			}
			if (s_InFlight != null)
			{
				if (callback != null)
				{
					s_Pending.Add(callback);
				}
				return;
			}
			if (callback != null)
			{
				s_Pending.Add(callback);
			}
			StartRequest();
		}
		else if (s_InFlight != null)
		{
			if (callback != null)
			{
				s_Pending.Add(callback);
			}
		}
		else
		{
			if (callback != null)
			{
				s_Pending.Add(callback);
			}
			StartRequest();
		}
	}

	private static void StartRequest()
	{
		m_NextCanReqTime = Time.realtimeSinceStartup + 15f;
		string uriString = VersionClientUrlBuilder.Build(InfoManager.ApiUrl, "announce");
		string sdkChannel = InfoManager.SdkChannel;
		AnnouncementPostData announcementPostData = new AnnouncementPostData
		{
			zoneId = InfoManager.ZoneId,
			serverId = InfoManager.SelectServer.id,
			channel = sdkChannel,
			buildPipe = ((InfoManager.BuildPipe <= 0) ? 1 : InfoManager.BuildPipe),
			subChannel = MJSDKManager.GetSubChannelCode()
		};
		string text = JsonMapper.ToJson(announcementPostData);
		string value = CommonUtil.CreateSignNew(text, InfoManager.LaunchKey);
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(uriString), HTTPMethods.Post);
		hTTPRequest.AddHeader("client_sign", value);
		hTTPRequest.RawData = Encoding.UTF8.GetBytes(text);
		hTTPRequest.Timeout = TimeSpan.FromSeconds(10.0);
		hTTPRequest.Callback = RequestHandle;
		s_InFlight = hTTPRequest;
		MJLog.LogImportant("[临时公告诊断][list.http-start][url:{0}]", hTTPRequest.Uri.GetLeftPart(UriPartial.Path), ELogModule.Announcement);
		hTTPRequest.Send();
		MJLog.LogImportant("[发起公告请求]zoneId:{0},serverId:{1},channel:{2},buildPipe:{3}]，", announcementPostData.zoneId, announcementPostData.serverId, announcementPostData.channel, announcementPostData.buildPipe, ELogModule.Announcement);
	}

	private static void RequestHandle(HTTPRequest req, HTTPResponse resp)
	{
		switch (req.State)
		{
		case HTTPRequestStates.Finished:
			if (resp.IsSuccess)
			{
				OnSuccess(resp.DataAsText);
				break;
			}
			MJLog.LogImportant("[公告请求失败][错误码:{0}][消息体:{1}]", resp.StatusCode, resp.Message, ELogModule.Announcement);
			OnFailure();
			break;
		case HTTPRequestStates.Error:
			MJLog.LogImportant("[公告请求失败][请求出错][错误信息：{0}]", (req.Exception != null) ? req.Exception.Message : "No Exception", ELogModule.Announcement);
			OnFailure();
			break;
		case HTTPRequestStates.Aborted:
			MJLog.LogImportant("[公告请求失败][请求中断]", ELogModule.Announcement);
			OnFailure();
			break;
		case HTTPRequestStates.ConnectionTimedOut:
			MJLog.LogImportant("[公告请求失败][链接超时]", ELogModule.Announcement);
			OnFailure();
			break;
		case HTTPRequestStates.TimedOut:
			MJLog.LogImportant("[公告请求失败][超时]", ELogModule.Announcement);
			OnFailure();
			break;
		}
	}

	private static void OnSuccess(string rsp)
	{
		MJLog.LogImportant("[公告请求成功][{0}]", rsp, ELogModule.Announcement);
		AnnouncementRespond announcementRespond = null;
		try
		{
			announcementRespond = JsonMapper.ToObject<AnnouncementRespond>(rsp);
		}
		catch (Exception ex)
		{
			MJLog.LogImportant("[公告解析失败][ex={0}]", ex.ToString(), ELogModule.Announcement);
		}
		ReqAnnouncementCallback[] list = PopAllPending();
		s_InFlight = null;
		if (announcementRespond != null)
		{
			m_CacheRespondData = announcementRespond;
			SafeInvokeAll(list, announcementRespond, 0);
		}
		else
		{
			SafeInvokeAll(list, null, 1);
		}
	}

	private static void OnFailure()
	{
		ReqAnnouncementCallback[] list = PopAllPending();
		s_InFlight = null;
		SafeInvokeAll(list, null, 1);
	}

	private static ReqAnnouncementCallback[] PopAllPending()
	{
		if (s_Pending.Count == 0)
		{
			if (m_ReqAnnouncementCallback != null)
			{
				ReqAnnouncementCallback[] result = new ReqAnnouncementCallback[1] { m_ReqAnnouncementCallback };
				m_ReqAnnouncementCallback = null;
				return result;
			}
			return Array.Empty<ReqAnnouncementCallback>();
		}
		ReqAnnouncementCallback[] array = s_Pending.ToArray();
		s_Pending.Clear();
		if (m_ReqAnnouncementCallback != null)
		{
			List<ReqAnnouncementCallback> list = new List<ReqAnnouncementCallback>(array.Length + 1);
			list.AddRange(array);
			list.Add(m_ReqAnnouncementCallback);
			m_ReqAnnouncementCallback = null;
			return list.ToArray();
		}
		return array;
	}

	private static void SafeInvoke(ReqAnnouncementCallback cb, AnnouncementRespond data, int code)
	{
		try
		{
			cb?.Invoke(data, code);
		}
		catch (Exception ex)
		{
			MJLog.LogError("[公告回调异常] {0}", ex.ToString(), ELogModule.Announcement);
		}
	}

	private static void SafeInvokeAll(ReqAnnouncementCallback[] list, AnnouncementRespond data, int code)
	{
		if (list != null && list.Length != 0)
		{
			for (int i = 0; i < list.Length; i++)
			{
				SafeInvoke(list[i], data, code);
			}
		}
	}

	public static AnnouncementRespond GetAnnouncementRespondCache()
	{
		return m_CacheRespondData;
	}

	internal static void ClearAnnouncementRespondCache()
	{
		m_CacheRespondData = null;
	}

	public static uint GetCurDeviceNumber()
	{
		uint result = 0u;
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.LinuxPlayer)
		{
			result = 0u;
		}
		else if (Application.platform == RuntimePlatform.Android)
		{
			result = 1u;
		}
		else if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			result = 2u;
		}
		else
		{
			MJLog.LogImportant("未定义当前平台：{0} 对应的公告设备枚举类型。 默认使用PC", Application.platform, ELogModule.Announcement);
		}
		return result;
	}

	public void CheckAnnounceTimeout()
	{
		m_announcementStore.OnAnnounceTimeout();
		var (num, num2) = GetAnnounceMinEndTime();
		if (num > 0.0)
		{
			if (_timerId != 0)
			{
				TimerMgr.instance.Stop(_timerId);
				_timerId = 0;
			}
			_timerId = TimerMgr.instance.Once(OnAnnounceTimeout, (float)(num + 1.0), "AnnouncementTimeout");
		}
		if (num2 > 0.0)
		{
			if (_startTimerId != 0)
			{
				TimerMgr.instance.Stop(_startTimerId);
				_startTimerId = 0;
			}
			_startTimerId = TimerMgr.instance.Once(OnAnnounceTimecome, (float)(num2 + 1.0), "AnnouncementTimecome");
		}
	}

	private void OnAnnounceTimecome(float deltaTime)
	{
		if (_startTimerId != 0)
		{
			TimerMgr.instance.Stop(_startTimerId);
			_startTimerId = 0;
		}
		CheckAnnounceTimeout();
	}

	private void OnAnnounceTimeout(float deltaTime)
	{
		if (_timerId != 0)
		{
			TimerMgr.instance.Stop(_timerId);
			_timerId = 0;
		}
		CheckAnnounceTimeout();
	}

	public (double minEndTime, double minStartTime) GetAnnounceMinEndTime()
	{
		double num = -1.0;
		double num2 = -1.0;
		if (!m_announcementStore.IsInit())
		{
			return (minEndTime: num, minStartTime: num2);
		}
		foreach (KeyValuePair<int, AnnouncementDataBase> announcementData in m_announcementStore.GetAnnouncementDatas())
		{
			AnnouncementDataBase value = announcementData.Value;
			if (value.IsValid(force: false))
			{
				double releaseTime = value.GetReleaseTime();
				if (releaseTime > 0.0 && (num < 0.0 || releaseTime <= num))
				{
					num = releaseTime;
				}
			}
			else
			{
				double startInterval = value.GetStartInterval();
				if (startInterval > 0.0 && (num2 < 0.0 || startInterval <= num2))
				{
					num2 = startInterval;
				}
			}
		}
		return (minEndTime: num, minStartTime: num2);
	}

	public void ClearTimer()
	{
		if (_timerId != 0)
		{
			TimerMgr.instance.Stop(_timerId);
			_timerId = 0;
		}
		if (_startTimerId != 0)
		{
			TimerMgr.instance.Stop(_startTimerId);
			_startTimerId = 0;
		}
	}

	public override void Dispose()
	{
		if (s_ServerOpenCheck != null)
		{
			if (s_ServerOpenCheck.timeoutTimerId != 0)
			{
				TimerMgr.instance.Stop(s_ServerOpenCheck.timeoutTimerId);
				s_ServerOpenCheck.timeoutTimerId = 0;
			}
			s_ServerOpenCheck.callbacks.Clear();
			s_ServerOpenCheck = null;
		}
		base.Dispose();
		ClearTimer();
	}

	public void RedirectStaticPoint(int newsId, StaticPointNewsType newsType, string customData = "", string newsLink = "", int sceneId = 0)
	{
		if (AzurWorld.Instance != null && AzurWorld.Instance.inGame)
		{
			VarList args = VarList.Get() < newsId < (int)newsType < newsLink < sceneId < customData;
			AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.ERedirect, args);
		}
	}
}
