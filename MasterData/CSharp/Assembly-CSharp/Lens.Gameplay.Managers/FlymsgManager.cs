using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.PriorityQueue;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Managers;

public class FlymsgManager : BasePlay<EventFlymsg>
{
	private Lens.Gameplay.PriorityQueue.PriorityQueue priorityQueueFlymsg;

	private FlymsgPlayProvider flymsgPlayer;

	private List<PriorityItem> flymsgPlaying;

	private FlymsgRoot flymsgRoot;

	private OnTimer DelayPlay;

	private float timerDelay;

	private bool m_IsClearing;

	private bool m_CancelContinuationScheduled;

	private int m_CancelContinuationVersion;

	private bool m_IsDisposed;

	private Dictionary<int, string> m_normalMsgKeyByUuid;

	private HashSet<string> m_normalMsgInQueue;

	public IReadOnlyList<PriorityItem> FlymsgPlaying => flymsgPlaying;

	protected override void OnCreate()
	{
		m_IsDisposed = false;
		flymsgPlayer = new FlymsgPlayProvider(ShowFlymsg);
		SetWhiteList("normalMsg_flyMsg");
		SetWhiteList("manyKiboUseTips");
		if (priorityQueueFlymsg == null)
		{
			priorityQueueFlymsg = AzurWorld.PriorityQueueManager.CreateQueue().SetSortProvider(new FlymsgSorter()).SetPushCheckProvider(new UIViewPriorityChecker())
				.SetPlayCheckProvider(flymsgPlayer)
				.SetPlayProvider(flymsgPlayer)
				.SetCancelCallback(OnQueuedFlymsgCancelled);
		}
		flymsgPlaying = new List<PriorityItem>();
		m_normalMsgKeyByUuid = new Dictionary<int, string>();
		m_normalMsgInQueue = new HashSet<string>();
		DelayPlay = (float t) =>
		{
			timerDelay = 0f;
			Play();
		};
	}

	protected override void OnInit()
	{
		base.OnInit();
		UIManager.RegisterEvent(EUIStatus.Opened, OnUIPageOpened);
		UIManager.RegisterEvent(EUIStatus.Closed, OnUIPageClosed);
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryRealEnd, OnStoryEnd);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnSvrSceneLeave, OnSceneLeave);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnEnterBattle, OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnExitBattle, OnExitBattle);
		GameFlow.flowEvent.Listen(EGameFlowEvent.MultiPlayerCityChangeFlowEnd, OnMultiPlayerCityChangeFlowEnd);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
	}

	protected override void OnDispose()
	{
		m_IsDisposed = true;
		UIManager.UnregisterEvent(EUIStatus.Opened, OnUIPageOpened);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnUIPageClosed);
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryRealEnd, OnStoryEnd);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnSvrSceneLeave, OnSceneLeave);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnEnterBattle, OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnExitBattle, OnExitBattle);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.MultiPlayerCityChangeFlowEnd, OnMultiPlayerCityChangeFlowEnd);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		ClearFlymsg();
		m_normalMsgKeyByUuid = null;
		m_normalMsgInQueue = null;
	}

	private void OnEnterBattle(EWorldEvent id, VarList args)
	{
		flymsgPlayer.SetBattleState(isInBattle: true);
		CheckPlayingFlymsgShouldPause();
	}

	private void OnExitBattle(EWorldEvent id, VarList args)
	{
		flymsgPlayer.SetBattleState(isInBattle: false);
		Play();
	}

	private void CheckPlayingFlymsgShouldPause()
	{
		for (int num = flymsgPlaying.Count - 1; num >= 0; num--)
		{
			PriorityItem priorityItem = flymsgPlaying.get_Item(num);
			if (TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(priorityItem.name, out var uiView) && ((GameFlow.inLoading && !uiView.blockIgnore.Contains(1)) || (flymsgPlayer.isInBattle && !uiView.blockIgnore.Contains(2))))
			{
				PauseFlymsg(priorityItem.UUID);
			}
		}
	}

	private void ShowFlymsg(PriorityItem item)
	{
		if (ShouldSuppressAbyssFlymsg(item.name))
		{
			flymsgPlayer.OnCloseFlymsg(item.name);
			ScheduleAfterCancellation();
			NotifyFlymsgCancelled(item.name, item.UUID, "AbyssBeforeShow");
			item.FreeWithArgs();
			return;
		}
		if (item.name == "normalMsg_flyMsg")
		{
			m_normalMsgKeyByUuid.set_Item(item.UUID, item.args.ToString());
		}
		if (EnsureEnable(out var reason))
		{
			flymsgPlaying.Add(item);
			flymsgRoot?.ShowFlymsg(item);
			return;
		}
		MJLog.LogError("Flymsg Show Error: {0}, reason: {1}", item.name, reason);
		_OnNormalMsgPlay(item);
		flymsgPlayer.OnCloseFlymsg(item.name);
		ScheduleAfterCancellation();
		NotifyFlymsgCancelled(item.name, item.UUID, "RootUnavailable");
		item.FreeWithArgs();
	}

	private void NotifyFlymsgCancelled(string name, int uuid, string reason)
	{
		VarList varList = VarList.Get();
		varList.AddString(name);
		varList.AddInt(uuid);
		varList.AddString(reason);
		DispatchEvent(EventFlymsg.ECancelledFlymsg, varList);
	}

	private void OnQueuedFlymsgCancelled(PriorityItem item, string reason)
	{
		if (item.name == "normalMsg_flyMsg")
		{
			m_normalMsgInQueue?.Remove(item.args?.ToString());
			m_normalMsgKeyByUuid?.Remove(item.UUID);
		}
		ScheduleAfterCancellation();
		NotifyFlymsgCancelled(item.name, item.UUID, reason);
	}

	public void CancelFlymsg(int uuid, string reason, bool closeModule = true)
	{
		PriorityItem flymsg = GetFlymsg(uuid);
		if (flymsg != null)
		{
			_OnNormalMsgPlay(flymsg);
			flymsgPlaying.Remove(flymsg);
			flymsgPlayer.OnCloseFlymsg(flymsg.name);
			ScheduleAfterCancellation();
			if (closeModule)
			{
				flymsgRoot?.DiscardFlymsg(flymsg.name);
			}
			NotifyFlymsgCancelled(flymsg.name, flymsg.UUID, reason);
			Lens.Gameplay.PriorityQueue.PriorityQueue.FreeItemOnly(flymsg);
		}
	}

	private void ScheduleAfterCancellation()
	{
		if (!m_IsClearing && !m_IsDisposed && !m_CancelContinuationScheduled)
		{
			m_CancelContinuationScheduled = true;
			ContinueAfterCancellation(m_CancelContinuationVersion).Forget();
		}
	}

	private async UniTask ContinueAfterCancellation(int version)
	{
		await UniTask.NextFrame();
		if (version == m_CancelContinuationVersion && !m_IsDisposed)
		{
			m_CancelContinuationScheduled = false;
			ContinueAfterFlymsgEnd();
		}
	}

	private void ContinueAfterFlymsgEnd()
	{
		if (!m_IsClearing && !m_IsDisposed)
		{
			m_CancelContinuationVersion++;
			m_CancelContinuationScheduled = false;
			Play();
			if (flymsgPlaying.Count == 0 && !m_CancelContinuationScheduled)
			{
				DispatchEvent(EventFlymsg.EAllEndFlymsg);
			}
		}
	}

	private bool EnsureEnable(out string reason)
	{
		if (UIManager.IsPageShowed("loading") || UIManager.IsPageShowed("PageBlackMask"))
		{
			reason = "In Loading";
			return false;
		}
		if (AzurWorld.StoryMgr.IsPlaying)
		{
			reason = "In Story";
			return false;
		}
		FlymsgRoot flymsgRoot = this.flymsgRoot;
		if (flymsgRoot != null && flymsgRoot.isShowed)
		{
			reason = string.Empty;
			return true;
		}
		UIManager.Open("flymsgRoot");
		this.flymsgRoot = UIManager.GetPage("flymsgRoot") as FlymsgRoot;
		bool flag = this.flymsgRoot?.isShowed ?? false;
		reason = (flag ? string.Empty : "FlyMsgRoot can't open");
		return flag;
	}

	private PriorityItem GetFlymsg(int uuid)
	{
		for (int i = 0; i < flymsgPlaying.Count; i++)
		{
			if (flymsgPlaying.get_Item(i).UUID == uuid)
			{
				return flymsgPlaying.get_Item(i);
			}
		}
		return null;
	}

	private void Play()
	{
		if (!m_IsClearing && !m_IsDisposed && EnsureEnable(out var _))
		{
			priorityQueueFlymsg.Play();
		}
	}

	private void OnUIPageOpened(EUIStatus eType, VarList data)
	{
		if (flymsgPlaying.Count == 0)
		{
			return;
		}
		string text = data.GetString(0);
		bool flag = text == "pageGachaShow" || text == "pageGachaResult";
		for (int num = flymsgPlaying.Count - 1; num >= 0; num--)
		{
			if (flag || !flymsgPlayer.CheckEnable(flymsgPlaying.get_Item(num).name))
			{
				PauseFlymsg(flymsgPlaying.get_Item(num).UUID);
			}
		}
	}

	private void OnUIPageClosed(EUIStatus eType, VarList data)
	{
		Play();
	}

	private void OnSceneLoaded(EWorldEvent eType, VarList data)
	{
		Play();
	}

	private void OnSceneLeave(EWorldEvent eType, VarList data)
	{
		CheckChangeClearFlymsg();
	}

	private void OnStoryEnd(EStoryEvent eType, VarList data)
	{
		Play();
	}

	private void OnMultiPlayerCityChangeFlowEnd(EGameFlowEvent eType, VarList data)
	{
		Play();
	}

	private void OnGameReconnected(EGameConnectStatus status, VarList args)
	{
		if (status == EGameConnectStatus.FullReconnected)
		{
			ClearFlymsg();
		}
		m_normalMsgKeyByUuid.Clear();
		m_normalMsgInQueue.Clear();
	}

	private bool _EnsureNormalMsgUnique(string data)
	{
		if (m_normalMsgInQueue.Contains(data))
		{
			return false;
		}
		m_normalMsgInQueue.Add(data);
		return true;
	}

	private void _OnNormalMsgPlay(PriorityItem item)
	{
		if (!(item.name != "normalMsg_flyMsg") && m_normalMsgKeyByUuid.TryGetValue(item.UUID, out var value))
		{
			m_normalMsgKeyByUuid.Remove(item.UUID);
			m_normalMsgInQueue.TryRemove(value);
		}
	}

	public void ShowNormalMsgByKey(string wordsKey)
	{
		Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue(wordsKey));
	}

	public void ShowNormalMsg(object data)
	{
		Enqueue("normalMsg_flyMsg", data);
	}

	public void StartLongPress(Gesture gesture, float time, Action callback)
	{
		flymsgRoot.StartLongPress(gesture, time, callback);
	}

	public void StopLongPress()
	{
		flymsgRoot?.StopLongPress();
	}

	private static bool ShouldSuppressAbyssFlymsg(string name)
	{
		if (AzurWorld.abyssMgr.isInAbyss)
		{
			return name != "normalMsg_flyMsg";
		}
		return false;
	}

	public void Enqueue(string name, object data, bool isChangeSceneClear = false)
	{
		if (ShouldSuppressAbyssFlymsg(name) || TaskRewardToastFilter.ShouldSuppressFlymsg(name))
		{
			NotifyFlymsgCancelled(name, 0, "EnqueueSuppressed");
			if (data is IClass { objIndex: >0u } obj)
			{
				ClassManager.Free(obj);
			}
			return;
		}
		if (name == "normalMsg_flyMsg")
		{
			if (string.IsNullOrEmpty(data.ToString()))
			{
				MJLog.LogError("[Flysmg] flymsg try enqueue a null string");
				NotifyFlymsgCancelled(name, 0, "EmptyMessage");
				return;
			}
			if (!_EnsureNormalMsgUnique(data.ToString()))
			{
				NotifyFlymsgCancelled(name, 0, "DuplicateMessage");
				if (data is IClass { objIndex: >0u } obj2)
				{
					ClassManager.Free(obj2);
				}
				return;
			}
		}
		if (priorityQueueFlymsg.EnQueue(name, data, isChangeSceneClear))
		{
			if (timerDelay == 0f)
			{
				timerDelay = TimerMgr.instance.Once(DelayPlay, 0.1f, "Flymsg");
			}
			return;
		}
		for (int i = 0; i < flymsgPlaying.Count; i++)
		{
			if (flymsgPlaying.get_Item(i).name == name)
			{
				NotifyFlymsgCancelled(name, 0, "EnqueueRejected");
				if (data is IClass { objIndex: >0u } obj3)
				{
					ClassManager.Free(obj3);
				}
				return;
			}
		}
		PriorityItem priorityItem = ClassManager.Get<PriorityItem>();
		priorityItem.Initialize(name, data);
		priorityItem.SetChangeSceneClear(isChangeSceneClear);
		ShowFlymsg(priorityItem);
	}

	public void EnqueueBattle(string text, int duration)
	{
		for (int num = flymsgPlaying.Count - 1; num >= 0; num--)
		{
			if (flymsgPlaying.get_Item(num).name == "battleMsg_flyMsg")
			{
				Lens.Gameplay.PriorityQueue.PriorityQueue.FreeItemOnly(flymsgPlaying.get_Item(num));
				flymsgPlaying.RemoveAt(num);
			}
		}
		PriorityItem priorityItem = ClassManager.Get<PriorityItem>();
		priorityItem.Initialize("battleMsg_flyMsg", (text, duration));
		ShowFlymsg(priorityItem);
	}

	public void EnqueueNoPlay(string name, object data, bool isChangeSceneClear = false)
	{
		if (!priorityQueueFlymsg.EnQueue(name, data, isChangeSceneClear))
		{
			NotifyFlymsgCancelled(name, 0, "EnqueueRejected");
			if (data is IClass { objIndex: >0u } obj)
			{
				ClassManager.Free(obj);
			}
		}
	}

	public void ReturnToQueue(int uuid, string name, object data, bool isChangeSceneClear = false)
	{
		if (!priorityQueueFlymsg.EnQueue(uuid, name, data, isChangeSceneClear))
		{
			NotifyFlymsgCancelled(name, uuid, "RequeueRejected");
			if (data is IClass { objIndex: >0u } obj)
			{
				ClassManager.Free(obj);
			}
		}
	}

	public object PopFlymsg(string name)
	{
		PriorityItem priorityItem = priorityQueueFlymsg.Pop(name);
		if (priorityItem == null)
		{
			return null;
		}
		object args = priorityItem.args;
		Lens.Gameplay.PriorityQueue.PriorityQueue.FreeItemOnly(priorityItem);
		return args;
	}

	public void CloseFlymsg(int uuid)
	{
		PriorityItem flymsg = GetFlymsg(uuid);
		if (flymsg != null)
		{
			_OnNormalMsgPlay(flymsg);
			flymsgPlaying.Remove(flymsg);
			flymsgPlayer.OnCloseFlymsg(flymsg.name);
			Lens.Gameplay.PriorityQueue.PriorityQueue.FreeItemOnly(flymsg);
		}
		ContinueAfterFlymsgEnd();
	}

	public void PauseFlymsg(int uuid)
	{
		PriorityItem flymsg = GetFlymsg(uuid);
		if (flymsg != null)
		{
			_OnNormalMsgPlay(flymsg);
			flymsgPlaying.Remove(flymsg);
			string name = flymsg.name;
			flymsgPlayer.OnCloseFlymsg(name);
			FlymsgRoot flymsgRoot = this.flymsgRoot;
			if (flymsgRoot != null && !flymsgRoot.PauseFlymsg(name))
			{
				ReturnToQueue(uuid, name, flymsg.args, flymsg.isChangeSceneClear);
			}
			Lens.Gameplay.PriorityQueue.PriorityQueue.FreeItemOnly(flymsg);
		}
	}

	public void PauseAllFlymsg(IEnumerable<string> whiteList = null)
	{
		if (whiteList != null)
		{
			foreach (string white in whiteList)
			{
				SetWhiteList(white);
			}
		}
		flymsgPlayer.SetLockState(lockState: true);
		foreach (PriorityItem item in flymsgPlaying)
		{
			_OnNormalMsgPlay(item);
			FlymsgRoot flymsgRoot = this.flymsgRoot;
			if (flymsgRoot == null || !flymsgRoot.IsFlymsgModuleLoaded(item.name))
			{
				ReturnToQueue(item.UUID, item.name, item.args, item.isChangeSceneClear);
			}
			Lens.Gameplay.PriorityQueue.PriorityQueue.FreeItemOnly(item);
		}
		flymsgPlaying.Clear();
		flymsgPlayer.OnClearFlymsg();
		this.flymsgRoot?.PauseAllFlymsg();
	}

	public void CheckChangeClearFlymsg()
	{
		priorityQueueFlymsg?.CheckChangeClearFlymsg();
		for (int num = flymsgPlaying.Count - 1; num >= 0; num--)
		{
			PriorityItem priorityItem = flymsgPlaying.get_Item(num);
			if (priorityItem.isChangeSceneClear)
			{
				CancelFlymsg(priorityItem.UUID, "SceneChange");
			}
		}
	}

	public void ResumeFlymsg(IEnumerable<string> whiteList = null)
	{
		if (whiteList != null)
		{
			foreach (string white in whiteList)
			{
				RemoveFromWhiteList(white);
			}
		}
		flymsgPlayer.SetLockState(lockState: false);
		Play();
	}

	public void ClearFlymsg()
	{
		if (m_IsClearing)
		{
			return;
		}
		m_IsClearing = true;
		m_CancelContinuationVersion++;
		m_CancelContinuationScheduled = false;
		try
		{
			PriorityItem[] array = flymsgPlaying.ToArray();
			flymsgPlaying.Clear();
			flymsgPlayer.OnClearFlymsg();
			m_normalMsgKeyByUuid?.Clear();
			m_normalMsgInQueue?.Clear();
			priorityQueueFlymsg.Clear();
			flymsgRoot?.ClearFlymsg();
			PriorityItem[] array2 = array;
			foreach (PriorityItem priorityItem in array2)
			{
				NotifyFlymsgCancelled(priorityItem.name, priorityItem.UUID, "ClearAll");
				Lens.Gameplay.PriorityQueue.PriorityQueue.FreeItemOnly(priorityItem);
			}
			DispatchEvent(EventFlymsg.EAllEndFlymsg);
		}
		finally
		{
			m_IsClearing = false;
		}
	}

	public void SetWhiteList(string flymsgName)
	{
		flymsgPlayer.SetWhiteList(flymsgName);
	}

	public void RemoveFromWhiteList(string flymsgName)
	{
		flymsgPlayer.RemoveFromWhiteList(flymsgName);
	}
}
