using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class PlayablePageHandler : IPlayablePageHandler, IPlayableUnitLc
{
	private PagePlayableMain m_Page;

	private bool m_IsPageOpening;

	private bool m_IsPageReady;

	private readonly Dictionary<int, PlayableUnitUIData> m_UnitDataMap = new Dictionary<int, PlayableUnitUIData>();

	private EPlayableUIModule m_CurrentApplied;

	private readonly List<PendingReadyCallback> m_PendingReadyCallbacks = new List<PendingReadyCallback>();

	private readonly List<PendingDataAction> m_PendingDataActions = new List<PendingDataAction>();

	public bool IsPageReady
	{
		get
		{
			if (m_IsPageReady)
			{
				return m_Page != null;
			}
			return false;
		}
	}

	public PlayablePageHandler()
	{
		UIManager.RegisterEvent(EUIStatus.ReqOpen, OnPageReqOpen);
		UIManager.RegisterEvent(EUIStatus.Opened, OnPageOpened);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
	}

	public void Dispose()
	{
		UIManager.UnregisterEvent(EUIStatus.ReqOpen, OnPageReqOpen);
		UIManager.UnregisterEvent(EUIStatus.Opened, OnPageOpened);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		if (m_IsPageReady || m_IsPageOpening)
		{
			ClosePage();
		}
		foreach (KeyValuePair<int, PlayableUnitUIData> item in m_UnitDataMap)
		{
			ClassManager.Free(item.Value);
		}
		m_UnitDataMap.Clear();
		FreePendingCallbacks();
		FreePendingDataActions();
	}

	public void RegisterModuleFlag(int playableId, EPlayableUIModule flag, Action onReady = null)
	{
		if (!m_UnitDataMap.TryGetValue(playableId, out var value))
		{
			value = ClassManager.Get<PlayableUnitUIData>();
			value.playableId = playableId;
			m_UnitDataMap.set_Item(playableId, value);
		}
		value.uiModule |= flag;
		if (onReady != null)
		{
			if (m_IsPageReady && m_Page != null && m_Page.IsModuleLoaded(flag))
			{
				onReady();
			}
			else
			{
				PendingReadyCallback pendingReadyCallback = ClassManager.Get<PendingReadyCallback>();
				pendingReadyCallback.playableId = playableId;
				pendingReadyCallback.flag = flag;
				pendingReadyCallback.callback = onReady;
				m_PendingReadyCallbacks.Add(pendingReadyCallback);
			}
		}
		if (!m_IsPageReady && !m_IsPageOpening)
		{
			OpenPage();
		}
		else if (m_IsPageReady)
		{
			MergeFlags();
		}
	}

	public void UnregisterModuleFlag(int playableId, EPlayableUIModule flag)
	{
		if (!m_UnitDataMap.TryGetValue(playableId, out var value))
		{
			return;
		}
		value.uiModule &= ~flag;
		value.RemoveModuleData(flag);
		CleanPendingForFlag(playableId, flag);
		if (value.uiModule == EPlayableUIModule.None)
		{
			m_UnitDataMap.Remove(playableId);
			ClassManager.Free(value);
		}
		if (ComputeAggregateFlags() == EPlayableUIModule.None)
		{
			if (m_IsPageReady || m_IsPageOpening)
			{
				ClosePage();
			}
		}
		else
		{
			MergeFlags();
		}
	}

	public void OnPlayableDestroy(int playableId)
	{
		if (!m_UnitDataMap.Remove(playableId, out var value))
		{
			return;
		}
		CleanPendingForPlayable(playableId);
		bool flag = value.mainCityModifiedModules != EPlayableUIModule.None;
		ClassManager.Free(value);
		if (flag && IsAllMainCityStateNone())
		{
			AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnMainCityModuleStateChanged, VarList.Get() < value: false);
		}
		if (ComputeAggregateFlags() == EPlayableUIModule.None)
		{
			if (m_IsPageReady || m_IsPageOpening)
			{
				ClosePage();
			}
		}
		else if (m_IsPageReady)
		{
			MergeFlags();
		}
	}

	public void ModifyMainCityState(int playableId, EPlayableUIModule module)
	{
		if (m_UnitDataMap.TryGetValue(playableId, out var value))
		{
			bool flag = value.mainCityModifiedModules == EPlayableUIModule.None;
			value.mainCityModifiedModules |= module;
			if (flag)
			{
				AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnMainCityModuleStateChanged, VarList.Get() < value: true);
			}
		}
	}

	public void RestoreMainCityState(int playableId, EPlayableUIModule module)
	{
		if (m_UnitDataMap.TryGetValue(playableId, out var value) && (value.mainCityModifiedModules & module) != EPlayableUIModule.None)
		{
			value.mainCityModifiedModules &= ~module;
			if (IsAllMainCityStateNone())
			{
				AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnMainCityModuleStateChanged, VarList.Get() < value: false);
			}
		}
	}

	private bool IsAllMainCityStateNone()
	{
		foreach (KeyValuePair<int, PlayableUnitUIData> item in m_UnitDataMap)
		{
			if (item.Value.mainCityModifiedModules != EPlayableUIModule.None)
			{
				return false;
			}
		}
		return true;
	}

	public void SetModuleData(int playableId, EPlayableUIModule flag, UIModuleOptions data, Action onApplied = null)
	{
		if (!m_UnitDataMap.TryGetValue(playableId, out var _))
		{
			if (data != null && !data.takenByModule)
			{
				ClassManager.Free(data);
			}
			return;
		}
		if (m_IsPageReady && m_Page != null && m_Page.IsModuleLoaded(flag))
		{
			ApplyModuleData(playableId, flag, data);
			onApplied?.Invoke();
			return;
		}
		PendingDataAction pendingDataAction = ClassManager.Get<PendingDataAction>();
		pendingDataAction.playableId = playableId;
		pendingDataAction.flag = flag;
		pendingDataAction.data = data;
		pendingDataAction.onApplied = onApplied;
		m_PendingDataActions.Add(pendingDataAction);
	}

	public T GetUIModule<T>(EPlayableUIModule flag) where T : UIModule
	{
		if (m_Page == null)
		{
			return null;
		}
		return m_Page.GetPlayableModule<T>(flag);
	}

	private void OpenPage()
	{
		UIManager.Open("pagePlayableMain");
	}

	private void OnPageReqOpen(EUIStatus status, VarList args)
	{
		if (!(args.GetString(0) != "pagePlayableMain"))
		{
			m_IsPageOpening = true;
		}
	}

	private void OnPageOpened(EUIStatus status, VarList args)
	{
		if (args.GetString(0) != "pagePlayableMain")
		{
			return;
		}
		m_IsPageOpening = false;
		m_Page = UIManager.GetPage<PagePlayableMain>("pagePlayableMain");
		if (m_Page == null)
		{
			MJLog.LogError("PagePlayableMain instance not found after open", ELogModule.UIMgr);
			return;
		}
		m_IsPageReady = true;
		EPlayableUIModule ePlayableUIModule = (m_CurrentApplied = ComputeAggregateFlags());
		if (ePlayableUIModule != EPlayableUIModule.None)
		{
			m_Page.OpenModulesByFlag(ePlayableUIModule, OnAnyModuleLoaded);
		}
		DispatchPageReadyCb();
		ApplyPendingData();
	}

	private void OnPageClosed(EUIStatus status, VarList args)
	{
		if (!(args.GetString(0) != "pagePlayableMain"))
		{
			ResetPageState();
		}
	}

	private void ClosePage()
	{
		ResetPageState();
		UIManager.Close("pagePlayableMain");
	}

	private void ResetPageState()
	{
		m_Page = null;
		m_IsPageReady = false;
		m_IsPageOpening = false;
		m_CurrentApplied = EPlayableUIModule.None;
		FreePendingCallbacks();
		FreePendingDataActions();
	}

	private EPlayableUIModule ComputeAggregateFlags()
	{
		EPlayableUIModule ePlayableUIModule = EPlayableUIModule.None;
		foreach (KeyValuePair<int, PlayableUnitUIData> item in m_UnitDataMap)
		{
			ePlayableUIModule |= item.Value.uiModule;
		}
		return ePlayableUIModule;
	}

	private void MergeFlags()
	{
		if (m_Page == null)
		{
			return;
		}
		EPlayableUIModule ePlayableUIModule = ComputeAggregateFlags();
		if (ePlayableUIModule != m_CurrentApplied)
		{
			EPlayableUIModule ePlayableUIModule2 = m_CurrentApplied & ~ePlayableUIModule;
			if (ePlayableUIModule2 != EPlayableUIModule.None)
			{
				RemoveModules(ePlayableUIModule2);
			}
			m_CurrentApplied = ePlayableUIModule;
			m_Page.OpenModulesByFlag(ePlayableUIModule, OnAnyModuleLoaded);
		}
	}

	private void RemoveModules(EPlayableUIModule removedFlags)
	{
		if (m_Page != null)
		{
			for (int num = (int)removedFlags; num != 0; num &= num - 1)
			{
				EPlayableUIModule flag = (EPlayableUIModule)(num & -num);
				m_Page.CloseModuleByFlag(flag);
			}
		}
	}

	private void OnAnyModuleLoaded()
	{
		DispatchPageReadyCb();
		ApplyPendingData();
	}

	private void DispatchPageReadyCb()
	{
		if (m_Page == null)
		{
			return;
		}
		for (int num = m_PendingReadyCallbacks.Count - 1; num >= 0; num--)
		{
			PendingReadyCallback pendingReadyCallback = m_PendingReadyCallbacks.get_Item(num);
			if (m_Page.IsModuleLoaded(pendingReadyCallback.flag))
			{
				m_PendingReadyCallbacks.RemoveAt(num);
				pendingReadyCallback.callback?.Invoke();
				ClassManager.Free(pendingReadyCallback);
			}
		}
	}

	private void ApplyPendingData()
	{
		if (m_Page == null)
		{
			return;
		}
		int num = 0;
		while (num < m_PendingDataActions.Count)
		{
			PendingDataAction pendingDataAction = m_PendingDataActions.get_Item(num);
			if (m_Page.IsModuleLoaded(pendingDataAction.flag))
			{
				m_PendingDataActions.RemoveAt(num);
				ApplyModuleData(pendingDataAction.playableId, pendingDataAction.flag, pendingDataAction.data);
				pendingDataAction.onApplied?.Invoke();
				ClassManager.Free(pendingDataAction);
			}
			else
			{
				num++;
			}
		}
	}

	private void ApplyModuleData(int playableId, EPlayableUIModule flag, UIModuleOptions data)
	{
		if (m_Page != null)
		{
			if (!(data is PlayableTimerUIOptions) && m_UnitDataMap.TryGetValue(playableId, out var value))
			{
				value.SetModuleOptions(flag, data);
			}
			m_Page.GetPlayableModule<UIModule>(flag)?.SetOptions(data);
		}
	}

	private void CleanPendingForFlag(int playableId, EPlayableUIModule flag)
	{
		for (int num = m_PendingReadyCallbacks.Count - 1; num >= 0; num--)
		{
			PendingReadyCallback pendingReadyCallback = m_PendingReadyCallbacks.get_Item(num);
			if (pendingReadyCallback.playableId == playableId && (pendingReadyCallback.flag & flag) != 0)
			{
				m_PendingReadyCallbacks.RemoveAt(num);
				ClassManager.Free(pendingReadyCallback);
			}
		}
		for (int num2 = m_PendingDataActions.Count - 1; num2 >= 0; num2--)
		{
			PendingDataAction pendingDataAction = m_PendingDataActions.get_Item(num2);
			if (pendingDataAction.playableId == playableId && (pendingDataAction.flag & flag) != 0)
			{
				m_PendingDataActions.RemoveAt(num2);
				FreePendingAction(pendingDataAction);
			}
		}
	}

	private void CleanPendingForPlayable(int playableId)
	{
		for (int num = m_PendingReadyCallbacks.Count - 1; num >= 0; num--)
		{
			if (m_PendingReadyCallbacks.get_Item(num).playableId == playableId)
			{
				ClassManager.Free(m_PendingReadyCallbacks.get_Item(num));
				m_PendingReadyCallbacks.RemoveAt(num);
			}
		}
		for (int num2 = m_PendingDataActions.Count - 1; num2 >= 0; num2--)
		{
			if (m_PendingDataActions.get_Item(num2).playableId == playableId)
			{
				PendingDataAction action = m_PendingDataActions.get_Item(num2);
				m_PendingDataActions.RemoveAt(num2);
				FreePendingAction(action);
			}
		}
	}

	private static void FreePendingAction(PendingDataAction action)
	{
		if (action.data != null && !action.data.takenByModule)
		{
			ClassManager.Free(action.data);
		}
		ClassManager.Free(action);
	}

	private void FreePendingCallbacks()
	{
		foreach (PendingReadyCallback pendingReadyCallback in m_PendingReadyCallbacks)
		{
			ClassManager.Free(pendingReadyCallback);
		}
		m_PendingReadyCallbacks.Clear();
	}

	private void FreePendingDataActions()
	{
		foreach (PendingDataAction pendingDataAction in m_PendingDataActions)
		{
			FreePendingAction(pendingDataAction);
		}
		m_PendingDataActions.Clear();
	}
}
