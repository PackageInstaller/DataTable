using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.VersionCheck;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Gameplay.Modules.Integrate;

public class IntegrateModule_SystemUnlock : BaseIntegrateModule
{
	private Queue<int> _queue;

	private List<SystemLocker> _lockers;

	private SystemUnlockStore _stmUnlockStore;

	private int m_skipTipsCount;

	private Dictionary<(ESystemUnlockEvent, LuaFunction, LuaTable), IEventDispatcher<ESystemUnlockEvent>.Listener> _funcDic;

	private Dictionary<int, Action> _eventHandles;

	private int _handleCounter;

	private Dictionary<string, ESystemUnlockEvent> _evtEnumDic;

	private const int MainTaskAllFinishedConditionId = 101499;

	private const string MainTaskAllFinishedPopupPageName = "PageStoryEnd";

	private const string MainTaskAllFinishedPopupShownKey = "MainTaskAllFinishedPopupShown";

	private const string MainTaskAllFinishedPopupShownValue = "1";

	private int m_MainTaskAllFinishedCondId;

	private bool m_MainTaskAllFinishedNotified;

	private bool m_MainTaskAllFinishedPopupShown;

	private bool m_CustomOptionsSynced;

	protected override string MODULE_NAME => "SystemUnlock";

	public string initSystem => "initSystem";

	public string updateSystem => "updateSystem";

	public string onDataChange => "onDataChange";

	public string systemUnlockGuideEvent => "systemUnlockGuideEvent";

	protected override void OnInitialize()
	{
		Reset();
		_stmUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
		_evtEnumDic = new Dictionary<string, ESystemUnlockEvent>
		{
			[initSystem] = ESystemUnlockEvent.InitSystem,
			[updateSystem] = ESystemUnlockEvent.UpdateSystem,
			[onDataChange] = ESystemUnlockEvent.OnDataChange,
			[systemUnlockGuideEvent] = ESystemUnlockEvent.SystemUnlockGuideEvent
		};
		if (_funcDic == null)
		{
			_funcDic = new Dictionary<(ESystemUnlockEvent, LuaFunction, LuaTable), IEventDispatcher<ESystemUnlockEvent>.Listener>();
		}
		_eventHandles = new Dictionary<int, Action>();
	}

	protected override void OnDispose()
	{
		Reset();
		_evtEnumDic.Clear();
		_funcDic.Clear();
		ClearLuaEvents();
	}

	protected override void OnRegisterEvents()
	{
		RegisterMainTaskAllFinishedPopup();
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
	}

	protected override void OnUnregisterEvents()
	{
		UnregisterMainTaskAllFinishedPopup();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
	}

	public void InitalizeData()
	{
		if (_queue == null)
		{
			_queue = new Queue<int>();
		}
		_lockers = new List<SystemLocker>();
	}

	public void Reset()
	{
		_queue = new Queue<int>();
		_lockers = new List<SystemLocker>();
	}

	private void DirtyReddot(int systemId)
	{
		if (systemId == 23)
		{
			AzurWorld.RedDotMgr.MarkDirtyTree("HeroHead_{0}");
		}
	}

	public void AddSystem(int systemId)
	{
		DirtyReddot(systemId);
		string unlockTips = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId).unlockTips;
		if (m_skipTipsCount > 0)
		{
			m_skipTipsCount--;
		}
		else if (!string.IsNullOrEmpty(unlockTips))
		{
			if (_queue == null)
			{
				_queue = new Queue<int>();
			}
			_queue.Enqueue(systemId);
			if (!UIManager.IsPageShowed("pageSystemUnlock"))
			{
				if (GameFlow.inLoading)
				{
					TryOpenAfterLoading();
				}
				else
				{
					UIManager.Open("pageSystemUnlock");
				}
			}
		}
		else
		{
			_stmUnlockStore.DispathChGuideTriggerEvent(systemId);
		}
	}

	public void SetSkipUnlockTips()
	{
		m_skipTipsCount = _stmUnlockStore.GetLockedCount();
	}

	public int DeQueueSystemUnlockId()
	{
		if (_queue.Count > 0)
		{
			return _queue.Dequeue();
		}
		return 0;
	}

	public void ReEnqueueToFront(int id)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Queue<int> val = new Queue<int>(1 + _queue.Count);
		val.Enqueue(id);
		Enumerator<int> enumerator = _queue.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				int current = enumerator.Current;
				val.Enqueue(current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		_queue = val;
	}

	private void OnSceneLoaded(EWorldEvent id, VarList args)
	{
		if (_queue != null && _queue.Count > 0)
		{
			TryOpenAfterLoading();
		}
	}

	private void TryOpenAfterLoading()
	{
		if (_queue == null || _queue.Count == 0 || UIManager.IsPageShowed("pageSystemUnlock"))
		{
			return;
		}
		if (GameFlow.inLoading)
		{
			TimerMgr.instance.Once((float _) =>
			{
				TryOpenAfterLoading();
			}, 0f, "SystemUnlockWaitLoad");
		}
		else
		{
			UIManager.Open("pageSystemUnlock");
		}
	}

	public void OnSystemUnlockPageClosed()
	{
		if (_queue == null || _queue.Count <= 0 || GameFlow.inLoading)
		{
			return;
		}
		TimerMgr.instance.Once((float _) =>
		{
			if (_queue != null && _queue.Count > 0)
			{
				UIManager.Open("pageSystemUnlock");
			}
		}, 0f, "SystemUnlockReopen");
	}

	public SystemLocker TryGenerateLocker(int systemId)
	{
		if (_stmUnlockStore.GetSystemIsOpen(systemId))
		{
			return null;
		}
		return GenerateLocker(systemId);
	}

	public SystemLocker GenerateLocker(int systemId)
	{
		SystemLocker systemLocker = ClassManager.Get<SystemLocker>();
		systemLocker.SystemId = systemId;
		_lockers.Add(systemLocker);
		return systemLocker;
	}

	public void RemoveLocker(SystemLocker locker)
	{
		if (locker != null)
		{
			ClassManager.Free(locker);
			_lockers.Remove(locker);
		}
	}

	public void RefreshLockers(int systemId)
	{
		if (_lockers == null)
		{
			return;
		}
		for (int num = _lockers.Count - 1; num >= 0; num--)
		{
			SystemLocker systemLocker = _lockers.get_Item(num);
			if (systemLocker.SystemId == systemId)
			{
				systemLocker.Unlock();
				ClassManager.Free(systemLocker);
				_lockers.RemoveAt(num);
			}
		}
	}

	public bool CanButtonShow(int systemId)
	{
		TDSystemUnlock data = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId);
		if (data == null)
		{
			return true;
		}
		return data.buttonShow == 1;
	}

	public bool Check(int systemId)
	{
		if (_stmUnlockStore.GetSystemIsOpen(systemId))
		{
			return !CheckIsDisableSystem(systemId, noTip: true);
		}
		return false;
	}

	public bool CheckAndTip(int systemId, float tipTime = 0f)
	{
		bool flag = _stmUnlockStore.GetOnlySystemUnlock(systemId);
		TDSystemUnlock cfgDataBySystemId = GetCfgDataBySystemId(systemId);
		if (!VersionCheckHelper.IsInLineReviewState())
		{
			_ = cfgDataBySystemId.unlockCondi;
		}
		else
		{
			_ = cfgDataBySystemId.reviewModeCondi_tishen;
		}
		if (!flag)
		{
			string value = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId).lockTips.value;
			if (!string.IsNullOrEmpty(value))
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(value);
			}
		}
		else if (CheckBanSystemAndTip(systemId))
		{
			flag = false;
		}
		else if (CheckIsDisableSystem(systemId))
		{
			flag = false;
		}
		return flag;
	}

	public bool TryShowOrHide(int systemId, RectTransform dependent, bool isUnlock)
	{
		bool flag = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId).buttonShow == 1;
		if (!isUnlock && StoreManager.GetStore<SystemUnlockStore>().IsUnlockedButGmBanned(systemId))
		{
			isUnlock = true;
		}
		if (!flag)
		{
			dependent.gameObject.SetActive(isUnlock);
		}
		return flag;
	}

	public bool IsSystemShowHelpButton(int systemId)
	{
		TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId);
		return false;
	}

	public string GetSystemUnlockConditionDesc(int systemId)
	{
		if (Check(systemId))
		{
			return TDWordsTable.Get("integrate_system_already_unlocked", systemId);
		}
		List<List<int>> list = new List<List<int>>();
		TDSystemUnlock data = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId);
		if (data != null)
		{
			string input = (VersionCheckHelper.IsInLineReviewState() ? data.reviewModeCondi_tishen : data.unlockCondi);
			MatchCollection matchCollection = Regex.Matches(input, "\\d+(#\\d+)*");
			List<string> list2 = new List<string>();
			foreach (Match item in matchCollection)
			{
				list2.Add(item.Value);
			}
			input = string.Join("|", list2);
			if (input != null)
			{
				string[] array = input.Split("|");
				foreach (string obj in array)
				{
					List<int> list3 = new List<int>();
					string[] array2 = obj.Split("#");
					foreach (string s in array2)
					{
						list3.Add(int.Parse(s));
					}
					list.Add(list3);
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			if (AzurWorld.ConditionMgr.TryGetConditionDesc(list.get_Item(k), out var desc))
			{
				return desc;
			}
		}
		MJLog.LogError("系统未解锁，但解锁条件全都满足, systemId: {0}", systemId);
		return TDWordsTable.Get("integrate_system_unlock_conditions_met", systemId);
	}

	public bool CheckBanSystemAndTip(int systemId)
	{
		string text = "";
		if (_stmUnlockStore.GetSystemIsBan(systemId))
		{
			string systemBanReason = _stmUnlockStore.GetSystemBanReason(systemId);
			text = (string.IsNullOrEmpty(systemBanReason) ? GetCfgDataBySystemId(systemId).gmCloseTips.value : systemBanReason);
			if (!string.IsNullOrEmpty(text))
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(text);
			}
			return true;
		}
		return false;
	}

	public bool CheckIsDisableSystem(int systemId, bool noTip = false)
	{
		if (AzurWorld.FeatureControlMgr.CheckFunctionDisable(systemId))
		{
			if (!noTip)
			{
				TDSystemUnlock data = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId);
				string value = systemId.ToString();
				if (data != null)
				{
					value = data.name.value;
				}
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				luaTable.Set(0, value);
				LuaShitManager.FlyMsgManager.DoAction("showNormalMsgByKey", "notice_task_disablesystemfunction", luaTable);
				luaTable.Dispose();
			}
			return true;
		}
		return false;
	}

	private TDSystemUnlock GetCfgDataBySystemId(int systemId)
	{
		return TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId);
	}

	private void ClearLuaEvents()
	{
		if (_eventHandles == null)
		{
			return;
		}
		foreach (Action value in _eventHandles.Values)
		{
			value?.Invoke();
		}
		_eventHandles.Clear();
	}

	public int listenCallFunc(string evtName, LuaFunction luaFunc, LuaTable luaSelf = null)
	{
		if (!_evtEnumDic.TryGetValue(evtName, out var evtType))
		{
			MJLog.LogError("系统解锁：不存在的事件类型{0}", evtName);
			return -1;
		}
		IEventDispatcher<ESystemUnlockEvent>.Listener listener = (ESystemUnlockEvent i, VarList j) =>
		{
			if (luaFunc != null)
			{
				int num2 = 0;
				bool flag = false;
				if (j != null)
				{
					num2 = j.GetInt(0);
					flag = j.GetBool(1);
				}
				if (luaSelf != null)
				{
					luaFunc.Action(luaSelf, num2, flag);
				}
				else
				{
					luaFunc.Action(num2, flag);
				}
			}
		};
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(evtType, listener);
		int num = ++_handleCounter;
		Action value = () =>
		{
			EventAdapter<ESystemUnlockEvent>.instance?.Cancel(evtType, listener);
			luaFunc.Dispose();
		};
		_eventHandles.Add(num, value);
		return num;
	}

	public void unListenCallFunc(int handleId)
	{
		if (_eventHandles.TryGetValue(handleId, out var value))
		{
			value?.Invoke();
			_eventHandles.Remove(handleId);
		}
	}

	public Dictionary<uint, bool> getSystemUnlockDic()
	{
		return _stmUnlockStore.GetSystemUnlockDic;
	}

	public bool getOnlySystemUnlock(int systemId)
	{
		return _stmUnlockStore.GetOnlySystemUnlock(systemId);
	}

	public bool getSystemIsOpen(int systemId)
	{
		return _stmUnlockStore.GetSystemIsOpen(systemId);
	}

	public bool getSystemIsBan(int systemId)
	{
		return _stmUnlockStore.GetSystemIsBan(systemId);
	}

	public bool getOnlySystemIsBan(int systemId)
	{
		return _stmUnlockStore.GetOnlySystemIsBan(systemId);
	}

	public string getSystemBanReason(int systemId)
	{
		return _stmUnlockStore.GetSystemBanReason(systemId);
	}

	public void dispathchGuideTriggerEvent(int systemId)
	{
		EventAdapter<ESystemUnlockEvent>.instance?.Dispatch(ESystemUnlockEvent.SystemUnlockGuideEvent, VarList.Get() < systemId);
	}

	public void initalizeData()
	{
		InitalizeData();
	}

	public void reset()
	{
		Reset();
	}

	public void addSystem(int systemId)
	{
		AddSystem(systemId);
	}

	public void reEnqueueToFront(int id)
	{
		ReEnqueueToFront(id);
	}

	public void deQueueSystemUnlockId()
	{
		DeQueueSystemUnlockId();
	}

	public void onSystemUnlockPageClosed()
	{
		OnSystemUnlockPageClosed();
	}

	public SystemLocker tryGenerateLocker(int systemId)
	{
		return TryGenerateLocker(systemId);
	}

	public SystemLocker generateLocker(int systemId)
	{
		return GenerateLocker(systemId);
	}

	public void removeLocker(SystemLocker locker)
	{
		RemoveLocker(locker);
	}

	public void refreshLockers(int systemId)
	{
		RefreshLockers(systemId);
	}

	public bool canButtonShow(int systemId)
	{
		return CanButtonShow(systemId);
	}

	public bool check(int systemId)
	{
		return Check(systemId);
	}

	public bool checkAndTip(int systemId)
	{
		return CheckAndTip(systemId);
	}

	public bool tryShowOrHide(int systemId, RectTransform dependent, bool isUnlock)
	{
		return TryShowOrHide(systemId, dependent, isUnlock);
	}

	public bool isSystemShowHelpButton(int systemId)
	{
		return IsSystemShowHelpButton(systemId);
	}

	public string getSystemUnlockConditionDesc(int systemId)
	{
		return GetSystemUnlockConditionDesc(systemId);
	}

	public bool checkBanSystemAndTip(int systemId)
	{
		return CheckBanSystemAndTip(systemId);
	}

	private void RegisterMainTaskAllFinishedPopup()
	{
		UnregisterMainTaskAllFinishedPopup();
		if (string.IsNullOrEmpty("PageStoryEnd") || !m_CustomOptionsSynced)
		{
			return;
		}
		if (HasShownMainTaskAllFinishedPopup())
		{
			m_MainTaskAllFinishedNotified = true;
			return;
		}
		TDTaskCondition data = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData(101499);
		if (data.rowOffset == 0)
		{
			return;
		}
		List<int> conditions = data.GetConditions();
		if (conditions != null && conditions.Count != 0)
		{
			m_MainTaskAllFinishedCondId = AzurWorld.ConditionMgr.CreateCond(conditions, OnMainTaskAllFinishedCondChanged);
			if (m_MainTaskAllFinishedCondId != 0)
			{
				TryNotifyMainTaskAllFinished();
			}
		}
	}

	private void UnregisterMainTaskAllFinishedPopup()
	{
		if (m_MainTaskAllFinishedCondId != 0)
		{
			AzurWorld.ConditionMgr.Free(m_MainTaskAllFinishedCondId);
			m_MainTaskAllFinishedCondId = 0;
		}
		m_MainTaskAllFinishedNotified = false;
	}

	private void OnMainTaskAllFinishedCondChanged(int condId)
	{
		if (condId == m_MainTaskAllFinishedCondId)
		{
			TryNotifyMainTaskAllFinished();
		}
	}

	private void TryNotifyMainTaskAllFinished()
	{
		if (m_MainTaskAllFinishedCondId == 0 || m_MainTaskAllFinishedNotified)
		{
			return;
		}
		if (HasShownMainTaskAllFinishedPopup())
		{
			m_MainTaskAllFinishedNotified = true;
		}
		else if (AzurWorld.ConditionMgr.CheckCond(m_MainTaskAllFinishedCondId))
		{
			m_MainTaskAllFinishedNotified = true;
			if (!UIManager.IsPageShowed("PageStoryEnd"))
			{
				UIManager.Open("PageStoryEnd", null, OnMainTaskAllFinishedPopupOpened);
			}
		}
	}

	private void OnMainTaskAllFinishedPopupOpened(bool success)
	{
		if (success)
		{
			MarkMainTaskAllFinishedPopupShown();
		}
		else
		{
			m_MainTaskAllFinishedNotified = false;
		}
	}

	public void SyncClientCustomOptions(ClientCustomOptions options)
	{
		m_MainTaskAllFinishedPopupShown = false;
		if (options != null && options.entries != null)
		{
			for (int i = 0; i < options.entries.Count; i++)
			{
				ClientCustomOptions.Entry entry = options.entries.get_Item(i);
				if (entry != null && entry.key == "MainTaskAllFinishedPopupShown")
				{
					m_MainTaskAllFinishedPopupShown = entry.val == "1";
					break;
				}
			}
		}
		m_CustomOptionsSynced = true;
		RegisterMainTaskAllFinishedPopup();
	}

	private bool HasShownMainTaskAllFinishedPopup()
	{
		return m_MainTaskAllFinishedPopupShown;
	}

	private void MarkMainTaskAllFinishedPopupShown()
	{
		m_MainTaskAllFinishedPopupShown = true;
		ClientCustomOptions clientCustomOptions = new ClientCustomOptions();
		ClientCustomOptions.Entry entry = new ClientCustomOptions.Entry();
		entry.key = "MainTaskAllFinishedPopupShown";
		entry.val = "1";
		clientCustomOptions.entries.Add(entry);
		NetManager.SendMessage(CSProtoIDType.CSProtoSetClientCustomOptions, clientCustomOptions);
	}
}
