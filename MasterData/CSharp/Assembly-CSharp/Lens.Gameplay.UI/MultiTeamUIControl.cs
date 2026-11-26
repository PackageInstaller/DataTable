using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class MultiTeamUIControl
{
	private const string m_PageName = "PageMultiTeamState";

	private List<List<Func<bool>>> m_ConditionList = new List<List<Func<bool>>>();

	private readonly HashSet<string> m_MultiStatePageSet = new HashSet<string> { "pageMainCity", "pageEntrustChallenge", "pageEntrustTaskEntrance" };

	private bool m_isBossHpShowed;

	private bool m_isStartReady;

	public void Init()
	{
		InitData();
		RegisterEvent();
	}

	public void Destroy()
	{
		ClearData();
		UnregisterEvent();
	}

	public bool Open()
	{
		return false;
	}

	public bool Close()
	{
		return false;
	}

	private bool IsInMultiTeam()
	{
		return StoreManager.GetStore<MultiTeamStore>().GetTeamCount() > 0;
	}

	private bool IsInWorld()
	{
		if (AzurWorld.proxyCenter == null || AzurWorld.proxyCenter.curProxy == null)
		{
			return false;
		}
		return AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.World;
	}

	private bool IsTopUI()
	{
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage == null)
		{
			return false;
		}
		return m_MultiStatePageSet.Contains(topPage.name);
	}

	private bool IsNotInBossHpShowed()
	{
		if (LuaShitManager.L_BattleStore.DoFunc<bool>("getIsInBattle"))
		{
			return !BattleManager.IsBossFight();
		}
		return true;
	}

	private bool IsNotInSpecialGameplay()
	{
		if (AzurWorld.PlayableUnitMgr.IsAnyPlayableRunning())
		{
			return false;
		}
		if (AzurWorld.photoMgr.IsTakingPhoto())
		{
			return false;
		}
		if (AzurWorld.fishingMgr.isFishing)
		{
			return false;
		}
		return true;
	}

	private bool IsInPetCatch()
	{
		if (AzurWorld.PetCatchManagerMgr.IsSinglePetCatch())
		{
			return false;
		}
		return true;
	}

	private bool IsStartReady()
	{
		return m_isStartReady;
	}

	private bool IsLeader()
	{
		bool result = false;
		if (StoreManager.GetStore<MultiTeamStore>().GetSelfTeamData(out var data))
		{
			result = !data.IsLeader;
		}
		return result;
	}

	private bool IsNotReady()
	{
		if (StoreManager.GetStore<MultiTeamStore>().GetSelfTeamData(out var data))
		{
			return !data.IsReady;
		}
		return false;
	}

	private bool IsShowOpen(List<List<Func<bool>>> conditions)
	{
		bool result = false;
		for (int i = 0; i < conditions.Count; i++)
		{
			if (IsContainFalse(conditions.get_Item(i)))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private bool IsContainFalse(List<Func<bool>> condition)
	{
		bool result = true;
		for (int i = 0; i < condition.Count; i++)
		{
			if (!condition.get_Item(i)())
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private void InitData()
	{
		m_ConditionList.Clear();
		m_ConditionList.Add(new List<Func<bool>> { IsStartReady, IsLeader, IsNotReady, IsNotInSpecialGameplay, IsInPetCatch });
		m_ConditionList.Add(new List<Func<bool>> { IsInMultiTeam, IsInWorld, IsTopUI, IsNotInBossHpShowed, IsNotInSpecialGameplay, IsInPetCatch });
	}

	private void ClearData()
	{
		m_ConditionList.Clear();
	}

	private void RealChange()
	{
		if (UIManager.IsPageShowed("PageMultiTeamState"))
		{
			Close();
		}
		else
		{
			Open();
		}
	}

	private void RegisterEvent()
	{
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnPagePreOpen);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPagePreOpen);
		ExternalManager.AddEvent(EExternalEventType.BattleEnter, OnBattleChange);
		ExternalManager.AddEvent(EExternalEventType.BattleExit, OnBattleChange);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTimer, ChangeReadyTimer);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnCutWorld);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
	}

	private void UnregisterEvent()
	{
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnPagePreOpen);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPagePreOpen);
		ExternalManager.RemoveEvent(EExternalEventType.BattleEnter, OnBattleChange);
		ExternalManager.RemoveEvent(EExternalEventType.BattleExit, OnBattleChange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTimer, ChangeReadyTimer);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnCutWorld);
	}

	private void OnPagePreOpen(EUIStatus status, VarList args)
	{
		if (!(args.GetString(0) == "PageMultiTeamState"))
		{
			RealChange();
		}
	}

	private void OnPlayableStateChanged(EWorldEvent tEvent, VarList args)
	{
		if (!(args.GetString(0) == "PageMultiTeamState"))
		{
			RealChange();
		}
	}

	private void OnBattleChange(BaseEventArgs args)
	{
		m_isBossHpShowed = LuaShitManager.L_BattleStore.DoFunc<bool>("getIsInBattle") && BattleManager.IsBossFight();
		RealChange();
	}

	private void ChangeReadyTimer(EMultiTeamEvents id, VarList varList)
	{
		if (varList.GetString(0) == MultiTeamConst.C_READY && AzurWorld.MultiTeamMgr.GetTeamType() == EMultiTeamType.MultiBattle && AzurWorld.proxyCenter.curWorldType == EWorldType.World)
		{
			m_isStartReady = varList.GetBool(1);
			RealChange();
		}
	}

	private void OnCutWorld(EGameFlowEvent id, VarList args = null)
	{
		if (UIManager.IsPageShowed("PageMultiTeamState"))
		{
			Close();
		}
	}
}
