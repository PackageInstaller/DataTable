using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Modules.AzurSystem;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Core;
using Lens.Gameplay.Login;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using XLua;

namespace Lens.Gameplay.UI;

public class AnnouncementStore : BaseStore
{
	private const string LuaAnnouncementRedDotKey = "Announcement_%s";

	private const float AnnouncementReqDelayMaxSeconds = 45f;

	private int m_delayReqAnnouncementTimerId;

	public Dictionary<int, AnnouncementDataBase> announcementDatas = new Dictionary<int, AnnouncementDataBase>();

	private bool _init;

	private AnnouncementDataBase _announcementData;

	public AnnouncementResponeDataInfo announcementResponeDataInfoOfGateway;

	public Dictionary<int, bool> readed = new Dictionary<int, bool>();

	public bool hasRequestAnnouncementData;

	public List<MarqueeData> announcementMarqueeDatas = new List<MarqueeData>();

	private int _marqueeCheckTimerId;

	private int _marqueeLifecycleVersion;

	private long _currentTimeSeconds;

	public MarqueeData currentMarquee;

	public float currentTimeMs;

	public int addNumber;

	public bool isOpenMarquee = true;

	public bool isOpen;

	private bool _isMarqueePagePaused;

	public long nowEndTime;

	public int nowMarqueeId;

	public int sceneType = -1;

	public List<MarqueeData> sortedMarquees = new List<MarqueeData>();

	public bool hasRequestMarqueeData;

	public void SyncClear()
	{
		announcementDatas.Clear();
		EventAdapter<EAnnouncementStoreEvent>.instance.Dispatch(EAnnouncementStoreEvent.announcementClear);
	}

	public bool IsInit()
	{
		return _init;
	}

	public void OnAnnounceTimeout()
	{
		Dictionary<int, AnnouncementDataBase> dictionary = new Dictionary<int, AnnouncementDataBase>();
		List<AnnouncementDataBase> list = new List<AnnouncementDataBase>();
		foreach (KeyValuePair<int, AnnouncementDataBase> announcementData in announcementDatas)
		{
			AnnouncementDataBase value = announcementData.Value;
			if (!value.cacheTimeOut && !value.IsValid(force: false))
			{
				value.cacheTimeOut = true;
				list.Add(value);
			}
			if (value.cacheTimeOut && value.IsValid(force: true))
			{
				value.cacheTimeOut = false;
				dictionary.Add(value.id, value);
			}
		}
		bool flag = false;
		if (list.Count > 0)
		{
			flag = true;
			foreach (AnnouncementDataBase item in list)
			{
				announcementDatas.Remove(item.id);
			}
			EventAdapter<EAnnouncementStoreEvent>.instance.Dispatch(EAnnouncementStoreEvent.announcementEnd, VarList.Get() < list);
		}
		if (dictionary.Count > 0)
		{
			flag = true;
			EventAdapter<EAnnouncementStoreEvent>.instance.Dispatch(EAnnouncementStoreEvent.announcementAdd, VarList.Get() < dictionary);
		}
		if (flag)
		{
			RefreshLuaAnnouncementRedDot();
		}
	}

	public void OnSocket_10701(int errorCode, SCAnnounceSync rsp)
	{
		if (errorCode == 0 && rsp != null)
		{
			syncAnnouncementData(rsp);
		}
	}

	public void OnSocket_10700(int errorCode, SCPaomaLightSync rsp)
	{
	}

	private void RefreshLuaAnnouncementRedDot()
	{
		LuaTable l_AnnouncementStore = LuaShitManager.L_AnnouncementStore;
		if (l_AnnouncementStore != null)
		{
			l_AnnouncementStore.DoAction("call", "refreshAnnouncementRedDot");
		}
		LuaTable l_ReddotManager = LuaShitManager.L_ReddotManager;
		if (l_ReddotManager != null)
		{
			l_ReddotManager.DoAction("setDirty", "Announcement_%s", t2: true);
		}
	}

	private void syncAnnouncementData(SCAnnounceSync netInfo)
	{
		AnnouncementRespond announcementRespond = AnnouncementDataCreator.CreateAnnouncementData(netInfo);
		AnnouncementManager.ClearAnnouncementRespondCache();
		if (announcementRespond == null)
		{
			MJLog.LogError("公告与跑马灯 数据为空");
			SyncAnnouncementAndMarqueeDatas(null, 1);
			DelayReqAnnouncementByCs();
		}
		else
		{
			SyncAnnouncementAndMarqueeDatasAll(announcementRespond, 0);
			DelayReqAnnouncementByCs();
		}
	}

	private void EnsureStore()
	{
		if (announcementDatas == null)
		{
			announcementDatas = new Dictionary<int, AnnouncementDataBase>();
		}
	}

	public void GetAnnouncementOnLogin()
	{
		if (!hasRequestAnnouncementData)
		{
			LoginManager.GetAnnouncementOnLogin((AnnouncementRespond data, int code) =>
			{
				SyncAnnouncementDatasByHttp(data, code);
				hasRequestAnnouncementData = true;
				hasRequestMarqueeData = true;
			});
		}
	}

	public void ReqAnnouncementByCs(Action callback = null)
	{
		AnnouncementManager.ReqAnnouncementData((AnnouncementRespond announcementRespone, int errorCode) =>
		{
			try
			{
				SyncAnnouncementAndMarqueeDatas(announcementRespone, errorCode);
			}
			catch (Exception)
			{
			}
			callback?.Invoke();
		});
	}

	private void DelayReqAnnouncementByCs()
	{
		CancelDelayReqAnnouncement();
		float interval = (float)((uint)Guid.NewGuid().GetHashCode() % 45000u) / 1000f;
		m_delayReqAnnouncementTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_delayReqAnnouncementTimerId = 0;
			ReqAnnouncementByCs();
		}, interval, "AnnouncementDelayReq");
	}

	public void CancelDelayReqAnnouncement()
	{
		if (m_delayReqAnnouncementTimerId != 0)
		{
			TimerMgr.instance.Stop(m_delayReqAnnouncementTimerId);
			m_delayReqAnnouncementTimerId = 0;
		}
	}

	public void SyncAnnouncementAndMarqueeDatas(AnnouncementRespond announcementRespone, int errorCode)
	{
		EnsureStore();
		SyncAnnouncementDatasByHttp(announcementRespone, errorCode);
	}

	public void SyncAnnouncementAndMarqueeDatasAll(AnnouncementRespond announcementRespone, int errorCode)
	{
		EnsureStore();
		SyncMarqueeResponeDataInfoOfGateway(announcementRespone, errorCode);
		SyncAnnouncementDatasByHttp(announcementRespone, errorCode);
	}

	public void SyncAnnouncementResponeDataInfoOfGateway(AnnouncementRespond announcementRespone, int errorCode)
	{
		EnsureStore();
		if (errorCode != 0 || announcementRespone == null)
		{
			announcementResponeDataInfoOfGateway = null;
			EventAdapter<EAnnouncementStoreEvent>.instance.Dispatch(EAnnouncementStoreEvent.syncAnnouncementResponeDataInfoOfGatewayComplete);
			return;
		}
		AnnouncementRespondDataInfo announcementRespondDataInfo = announcementRespone.data?.gateway;
		if (announcementRespondDataInfo == null)
		{
			announcementResponeDataInfoOfGateway = null;
			EventAdapter<EAnnouncementStoreEvent>.instance.Dispatch(EAnnouncementStoreEvent.syncAnnouncementResponeDataInfoOfGatewayComplete);
		}
		else
		{
			AnnouncementResponeDataInfo announcementResponeDataInfo = (announcementResponeDataInfoOfGateway = new AnnouncementResponeDataInfo(announcementRespondDataInfo));
			EventAdapter<EAnnouncementStoreEvent>.instance.Dispatch(EAnnouncementStoreEvent.syncAnnouncementResponeDataInfoOfGatewayComplete, VarList.Get() < announcementResponeDataInfo);
		}
	}

	public void SyncAnnouncementDatasByHttp(AnnouncementRespond announcementRespone, int errorCode)
	{
		EnsureStore();
		if (errorCode != 0 || announcementRespone == null)
		{
			return;
		}
		List<AnnouncementRespondDataInfo> infos = announcementRespone.data.infos;
		AnnouncementDataInfos announcementDataInfos = new AnnouncementDataInfos
		{
			notics = new List<AnnouncementDataBase>()
		};
		int num = 0;
		while (infos != null && num < infos.Count)
		{
			AnnouncementRespondDataInfo announcementRespondDataInfo = infos.get_Item(num);
			if (announcementRespondDataInfo != null)
			{
				announcementDataInfos.notics.Add(new AnnouncementDataBase
				{
					id = announcementRespondDataInfo.id,
					publishTime = announcementRespondDataInfo.publishTime,
					endTime = announcementRespondDataInfo.endTime,
					orderId = announcementRespondDataInfo.orderId,
					tabId = announcementRespondDataInfo.tabId,
					type = announcementRespondDataInfo.type,
					jumpId = announcementRespondDataInfo.jumpId,
					hide = announcementRespondDataInfo.hide,
					meta = announcementRespondDataInfo.meta,
					showPosition = announcementRespondDataInfo.showPosition,
					name = announcementRespondDataInfo.name
				});
			}
			num++;
		}
		SyncAnnouncementDatas(announcementDataInfos, errorCode);
	}

	private static bool IsAnnouncementVisibleInCurrentScene(int showPosition)
	{
		if (!AzurWorld.Instance.inGame)
		{
			if (showPosition != 1)
			{
				return showPosition == 2;
			}
			return true;
		}
		if (showPosition != 0)
		{
			return showPosition == 2;
		}
		return true;
	}

	public void SyncAnnouncementDatas(AnnouncementDataInfos protoData, int errorCode)
	{
		EnsureStore();
		if (errorCode != 0 || protoData == null || protoData.notics == null)
		{
			return;
		}
		List<int> list = new List<int>();
		List<AnnouncementDataBase> list2 = new List<AnnouncementDataBase>();
		List<AnnouncementDataBase> list3 = new List<AnnouncementDataBase>();
		foreach (AnnouncementDataBase value2 in announcementDatas.Values)
		{
			if (!IsAnnouncementVisibleInCurrentScene(value2.showPosition))
			{
				list3.Add(value2);
			}
		}
		foreach (AnnouncementDataBase item in list3)
		{
			announcementDatas.Remove(item.id);
		}
		foreach (AnnouncementDataBase notic in protoData.notics)
		{
			int id = notic.id;
			bool flag = announcementDatas.ContainsKey(id);
			announcementDatas.TryGetValue(id, out var value);
			if (value == null)
			{
				value = _announcementData ?? new AnnouncementDataBase();
				announcementDatas.set_Item(id, value);
			}
			value.Populate(notic);
			if (!IsContentValid(value) || !IsAnnouncementVisibleInCurrentScene(value.showPosition))
			{
				list2.Add(value);
			}
			else if (flag)
			{
				list.Add(id);
			}
		}
		foreach (AnnouncementDataBase item2 in list2)
		{
			announcementDatas.Remove(item2.id);
		}
		foreach (AnnouncementDataBase data in list3)
		{
			if (!list2.Exists((AnnouncementDataBase v) => v.id == data.id))
			{
				list2.Add(data);
			}
		}
		if (list2.Count > 0)
		{
			EventAdapter<EAnnouncementStoreEvent>.instance.Dispatch(EAnnouncementStoreEvent.announcementEnd, VarList.Get() < list2);
		}
		EventAdapter<EAnnouncementStoreEvent>.instance.Dispatch(EAnnouncementStoreEvent.announcementAdd, VarList.Get() < announcementDatas < list);
		RefreshLuaAnnouncementRedDot();
		_init = true;
		Singleton<AnnouncementManager>.Instance.CheckAnnounceTimeout();
	}

	public bool GetAnnouncementIsRead(int id)
	{
		return LuaShitManager.ReddotManager.DoFunc<string, int, bool>("haveNew", "Announcement_%s", id);
	}

	public void SetAnnouncementIsRead(int id)
	{
		LuaShitManager.ReddotManager.DoAction("markNew", "Announcement_%s", id);
		RefreshLuaAnnouncementRedDot();
	}

	public void DisposeAnnouncementDatas()
	{
		if (announcementDatas != null)
		{
			announcementDatas.Clear();
			announcementDatas = null;
		}
	}

	public bool GetIsInit()
	{
		return _init;
	}

	public AnnouncementResponeDataInfo GetAnnouncementResponeDataInfoOfGateway()
	{
		return announcementResponeDataInfoOfGateway;
	}

	public bool GetHasRequestAnnouncementData()
	{
		return hasRequestAnnouncementData;
	}

	public void SetHasRequestAnnouncementData()
	{
		hasRequestAnnouncementData = true;
	}

	public Dictionary<int, AnnouncementDataBase> GetAnnouncementDatas()
	{
		return announcementDatas;
	}

	public static List<int> GetAnnouncementIds()
	{
		List<int> list = new List<int>();
		AnnouncementStore announcementStore = Singleton<AnnouncementManager>.Instance.GetAnnouncementStore();
		if (announcementStore == null || announcementStore.announcementDatas == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, AnnouncementDataBase> announcementData in announcementStore.announcementDatas)
		{
			AnnouncementDataBase value = announcementData.Value;
			if (value != null && value.IsValid(force: false) && IsAnnouncementVisibleInCurrentScene(value.showPosition))
			{
				list.Add(announcementData.Key);
			}
		}
		return list;
	}

	public static int GetAnnouncementTabById(int announcementId)
	{
		int result = 0;
		AnnouncementDataBase announcementDataById = Singleton<AnnouncementManager>.Instance.GetAnnouncementStore().GetAnnouncementDataById(announcementId);
		if (announcementDataById != null)
		{
			result = announcementDataById.GetAnnouncementTab();
		}
		return result;
	}

	public AnnouncementDataBase GetAnnouncementDataById(int id)
	{
		announcementDatas.TryGetValue(id, out var value);
		return value;
	}

	public override void Initialize()
	{
		_marqueeLifecycleVersion++;
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.InGame, OnMarqueeEnterGame);
		if (NetManager.GameConnectStatus == EGameConnectStatus.InGame)
		{
			OnMarqueeEnterGame(EGameConnectStatus.InGame, null);
		}
	}

	private void OnMarqueeEnterGame(EGameConnectStatus id, VarList args)
	{
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.InGame, OnMarqueeEnterGame);
		ReqMarqueeByCs();
	}

	public void ReqMarqueeByCs(Action callback = null)
	{
		int lifecycleVersion = _marqueeLifecycleVersion;
		AnnouncementManager.CheckAnnouncementServerOpen((bool serverOpen) =>
		{
			if (lifecycleVersion == _marqueeLifecycleVersion && serverOpen)
			{
				AnnouncementManager.DoRequest((AnnouncementRespond announcementRespone, int errorCode) =>
				{
					if (lifecycleVersion == _marqueeLifecycleVersion)
					{
						try
						{
							EnsureStore();
							SyncMarqueeResponeDataInfoOfGateway(announcementRespone, errorCode);
						}
						catch (Exception)
						{
						}
						callback?.Invoke();
					}
				});
			}
		});
	}

	public void SyncMarqueeDatas(MarqueeAnnouncementRespond protoData, int errorCode)
	{
		if (protoData != null)
		{
			ApplyMarqueeDatas(protoData.scrollings, errorCode);
		}
	}

	private void ApplyMarqueeDatas(List<MarqueeRespondDataInfo> scrollings, int errorCode)
	{
		if (errorCode != 0 || !isOpenMarquee)
		{
			return;
		}
		if (announcementMarqueeDatas == null)
		{
			announcementMarqueeDatas = new List<MarqueeData>();
		}
		int num = scrollings?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			MarqueeRespondDataInfo marqueeRespondDataInfo = scrollings.get_Item(i);
			if (marqueeRespondDataInfo == null || marqueeRespondDataInfo.id <= 0)
			{
				continue;
			}
			int num2 = FindMarqueeIndex(marqueeRespondDataInfo.id);
			if (IsMarqueeDeleteMarker(marqueeRespondDataInfo))
			{
				if (num2 >= 0)
				{
					announcementMarqueeDatas.RemoveAt(num2);
				}
			}
			else if (marqueeRespondDataInfo.publishTime != 0L && marqueeRespondDataInfo.endTime != 0L)
			{
				MarqueeData marqueeData = ((num2 >= 0) ? announcementMarqueeDatas.get_Item(num2) : new MarqueeData());
				marqueeData.Populate(marqueeRespondDataInfo);
				if (num2 >= 0)
				{
					announcementMarqueeDatas.set_Item(num2, marqueeData);
				}
				else
				{
					announcementMarqueeDatas.Add(marqueeData);
				}
			}
		}
		if (num > 0)
		{
			UpdateCurrentMarquee(forceChange: true);
		}
		StartMarqueeCheckTimer();
		CheckMarqueeValidity();
	}

	private static bool IsMarqueeDeleteMarker(MarqueeRespondDataInfo data)
	{
		if (data.meta == null || data.meta.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < data.meta.Count; i++)
		{
			AnnouncementRespondMetaData announcementRespondMetaData = data.meta.get_Item(i);
			if (announcementRespondMetaData != null && !string.IsNullOrEmpty(announcementRespondMetaData.content))
			{
				return false;
			}
		}
		return true;
	}

	private int FindMarqueeIndex(int id)
	{
		for (int i = 0; i < announcementMarqueeDatas.Count; i++)
		{
			MarqueeData marqueeData = announcementMarqueeDatas.get_Item(i);
			if (marqueeData != null && marqueeData.id == id)
			{
				return i;
			}
		}
		return -1;
	}

	public void SyncMarqueeResponeDataInfoOfGateway(AnnouncementRespond announcementRespone, int errorCode)
	{
		if (errorCode == 0 && announcementRespone != null && announcementRespone.data != null)
		{
			ApplyMarqueeDatas(announcementRespone.data.scrolling, errorCode);
		}
	}

	public void UpdateCurrentMarquee(bool forceChange = false)
	{
		long serverTimeSeconds = GetServerTimeSeconds();
		int num = -1;
		for (int i = 0; i < announcementMarqueeDatas.Count; i++)
		{
			MarqueeData marqueeData = announcementMarqueeDatas.get_Item(i);
			if (marqueeData != null && serverTimeSeconds >= marqueeData.GetPublishTime() && serverTimeSeconds < marqueeData.GetEndTime() && marqueeData.IsValid(force: false, serverTimeSeconds) && IsMarqueeContentValid(marqueeData) && (num < 0 || GetSortData(announcementMarqueeDatas.get_Item(num), marqueeData)))
			{
				num = i;
			}
		}
		if (num >= 0)
		{
			MarqueeData marqueeData2 = announcementMarqueeDatas.get_Item(num);
			if (forceChange || currentMarquee == null || currentMarquee.id != marqueeData2.id)
			{
				currentMarquee = marqueeData2;
				nowEndTime = marqueeData2.GetEndTime();
				nowMarqueeId = marqueeData2.id;
				EventAdapter<EAnnouncementStoreEvent>.instance.Dispatch(EAnnouncementStoreEvent.marqueeDataUpdated);
			}
		}
		else if (currentMarquee != null)
		{
			currentMarquee = null;
			_currentTimeSeconds = 0L;
			currentTimeMs = 0f;
			isOpen = false;
			nowEndTime = 0L;
			nowMarqueeId = 0;
			_isMarqueePagePaused = false;
			EventAdapter<EAnnouncementStoreEvent>.instance.Dispatch(EAnnouncementStoreEvent.marqueeDataUpdated);
		}
	}

	public bool IsContentValid(AnnouncementDataBase announcementData)
	{
		return !string.IsNullOrEmpty(announcementData.GetContent());
	}

	private bool IsMarqueeContentValid(MarqueeData marquee)
	{
		if (marquee != null)
		{
			return !string.IsNullOrEmpty(marquee.GetContent());
		}
		return false;
	}

	private bool GetSortData(MarqueeData a, MarqueeData b)
	{
		int priority = a.GetPriority();
		int priority2 = b.GetPriority();
		if (priority != priority2)
		{
			return priority > priority2;
		}
		long publishTime = a.GetPublishTime();
		long publishTime2 = b.GetPublishTime();
		if (publishTime != publishTime2)
		{
			return publishTime > publishTime2;
		}
		int id = a.GetId();
		int id2 = b.GetId();
		return id > id2;
	}

	private static long GetServerTimeSeconds()
	{
		return (long)Math.Floor(TimeUtility.NowServer);
	}

	private bool HasMarqueeToCheck(long currentTime)
	{
		if (announcementMarqueeDatas == null)
		{
			return false;
		}
		for (int i = 0; i < announcementMarqueeDatas.Count; i++)
		{
			MarqueeData marqueeData = announcementMarqueeDatas.get_Item(i);
			if (marqueeData != null && marqueeData.GetId() > 0 && !marqueeData.hide && marqueeData.GetEndTime() > currentTime && IsMarqueeContentValid(marqueeData))
			{
				return true;
			}
		}
		return false;
	}

	private void StopMarqueeCheckTimer()
	{
		if (_marqueeCheckTimerId != 0)
		{
			TimerMgr.instance.Stop(_marqueeCheckTimerId);
			_marqueeCheckTimerId = 0;
		}
	}

	public void StartMarqueeCheckTimer()
	{
		StopMarqueeCheckTimer();
		long serverTimeSeconds = GetServerTimeSeconds();
		if (HasMarqueeToCheck(serverTimeSeconds))
		{
			_marqueeCheckTimerId = TimerMgr.instance.Repeat((float deltaTime) =>
			{
				CheckMarqueeValidity();
			}, 1f);
		}
	}

	public void CheckMarqueeValidity()
	{
		long currentTime = (_currentTimeSeconds = GetServerTimeSeconds());
		currentTimeMs = _currentTimeSeconds;
		UpdateCurrentMarquee();
		if (currentMarquee == null)
		{
			if (!HasMarqueeToCheck(currentTime))
			{
				StopMarqueeCheckTimer();
			}
			return;
		}
		MarqueeData marqueeData = currentMarquee;
		if (AzurWorld.Instance.inGame)
		{
			if (marqueeData.GetPositionScrolling() == 1)
			{
				if (UIManager.IsPageShowed("pageMainCity") && AzurWorld.proxyCenter.curProxy != null && AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.World && marqueeData.IsValid(force: false, _currentTimeSeconds))
				{
					if (_currentTimeSeconds >= marqueeData.GetPublishTime() && !isOpen)
					{
						if (_isMarqueePagePaused)
						{
							UIManager.ShowOrHide("pageRollingDisplay", showOrHide: true, isTransition: false);
							_isMarqueePagePaused = false;
						}
						else
						{
							UIManager.Open("pageRollingDisplay");
						}
						isOpen = true;
					}
				}
				else if (isOpen && GameFlow.CurRunningFlow != EFlowType.MultiPlayerCityChange)
				{
					UIManager.ShowOrHide("pageRollingDisplay", showOrHide: false, isTransition: false);
					isOpen = false;
					_isMarqueePagePaused = true;
				}
			}
			else if (marqueeData.GetPositionScrolling() == 2)
			{
				if (_currentTimeSeconds >= marqueeData.GetPublishTime() && marqueeData.IsValid(force: false, _currentTimeSeconds))
				{
					if (!isOpen)
					{
						UIManager.Open("pageRollingDisplay");
						isOpen = true;
					}
				}
				else if (isOpen)
				{
					UIManager.Close("pageRollingDisplay");
					isOpen = false;
				}
			}
		}
		bool flag = !IsMarqueeContentValid(marqueeData);
		if (!flag && _currentTimeSeconds >= marqueeData.GetEndTime())
		{
			flag = true;
		}
		if (flag)
		{
			currentMarquee = null;
			_currentTimeSeconds = 0L;
			currentTimeMs = 0f;
			addNumber = 0;
			isOpen = false;
			_isMarqueePagePaused = false;
			nowEndTime = 0L;
			nowMarqueeId = 0;
			EventAdapter<EAnnouncementStoreEvent>.instance.Dispatch(EAnnouncementStoreEvent.marqueeDataUpdated);
		}
		if (!HasMarqueeToCheck(currentTime))
		{
			StopMarqueeCheckTimer();
		}
	}

	public bool CanDismissCurrentMarquee()
	{
		if (currentMarquee != null)
		{
			return _currentTimeSeconds <= currentMarquee.GetEndTime();
		}
		return false;
	}

	public void DismissCurrentMarquee()
	{
		if (currentMarquee != null)
		{
			currentMarquee = null;
			isOpen = false;
			_isMarqueePagePaused = false;
			StopMarqueeCheckTimer();
			UIManager.Close("pageRollingDisplay");
		}
	}

	public void OnMarqueePageClosed()
	{
		_isMarqueePagePaused = false;
		if (isOpen)
		{
			isOpen = false;
			StartMarqueeCheckTimer();
		}
	}

	public bool IsCurrentMarqueeExpired()
	{
		if (currentMarquee != null)
		{
			return _currentTimeSeconds >= nowEndTime;
		}
		return false;
	}

	public void SyncMarqueeClear()
	{
		sortedMarquees.Clear();
	}

	public bool GetHasRequestMarqueeData()
	{
		return hasRequestMarqueeData;
	}

	public void SetHasRequestMarqueeData()
	{
		hasRequestMarqueeData = true;
	}

	public MarqueeData GetCurrentMarquee()
	{
		return currentMarquee;
	}

	public List<MarqueeData> GetMarqueeDatas()
	{
		return announcementMarqueeDatas;
	}

	public int GetMarqueeCheckTimerId()
	{
		return _marqueeCheckTimerId;
	}

	public void RevrtMarqueeCheckTimerId()
	{
		StopMarqueeCheckTimer();
	}

	public override void Clear()
	{
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.InGame, OnMarqueeEnterGame);
		_marqueeLifecycleVersion++;
		StopMarqueeCheckTimer();
		CancelDelayReqAnnouncement();
		bool flag = isOpen;
		announcementMarqueeDatas?.Clear();
		sortedMarquees?.Clear();
		currentMarquee = null;
		_currentTimeSeconds = 0L;
		currentTimeMs = 0f;
		addNumber = 0;
		isOpen = false;
		_isMarqueePagePaused = false;
		nowEndTime = 0L;
		nowMarqueeId = 0;
		sceneType = -1;
		hasRequestAnnouncementData = false;
		hasRequestMarqueeData = false;
		if (flag)
		{
			UIManager.Close("pageRollingDisplay");
		}
	}
}
