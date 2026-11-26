using System;
using System.Collections.Generic;
using Azur.Gameplay.ActWait;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.WorldElapse;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskRegisterEventHandler : TaskBaseHandle
{
	private Action<EUIEventType, BaseEventArgs> m_PlayerEvent;

	private bool m_PlayerEventRegistered;

	private Dictionary<long, Action> m_EventListener = new Dictionary<long, Action>();

	private List<long> m_TickList = new List<long>();

	private List<long> m_SafeList = new List<long>();

	private HashSet<long> m_BattleAllowedListeners = new HashSet<long>();

	private bool m_AllHeroDead;

	public bool IsAllHeroDead => m_AllHeroDead;

	public override void OnCreate()
	{
		m_PlayerEvent = OnPlayerEventCheck;
		TryRegister3CEntityEvent();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerPetCatchFinish, OnPetCatchFinish);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskLogicRunningStaticChange, OnEventTaskLogicRunningStaticChange);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.MultiPlayerCityChangeFlowEnd, OnFlowOver);
		AzurWorld.actWaitMgr.RegisterEvent(EActWait.OnQueueModuleStart, OnEventQueueModuleChange);
		AzurWorld.actWaitMgr.RegisterEvent(EActWait.OnAllQueueOver, OnEventQueueModuleChange);
		DriveManager.AddDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
	}

	private void OnSetMainControl(EPlayerEvent id, VarList args)
	{
		TryRegister3CEntityEvent();
		OnEventTick();
	}

	private void TryRegister3CEntityEvent()
	{
		if (!m_PlayerEventRegistered)
		{
			MyPlayerUnit myPlayerUnit = AzurWorld.playerMgr?.myPlayerUnit;
			if (myPlayerUnit != null)
			{
				m_PlayerEventRegistered = myPlayerUnit.Register3CEntityEvent(m_PlayerEvent);
			}
		}
	}

	private void OnPetCatchFinish(EPlayerEvent id, VarList args)
	{
		OnEventTick();
	}

	private void OnFlowOver(EGameFlowEvent id, VarList args)
	{
		switch (id)
		{
		case EGameFlowEvent.TransferSceneEnd:
			m_AllHeroDead = false;
			break;
		case EGameFlowEvent.CutWorldEnd:
		{
			if (!m_AllHeroDead)
			{
				break;
			}
			MyPlayerData myPlayerData = AzurWorld.playerMgr?.myPlayerData;
			if (myPlayerData == null)
			{
				break;
			}
			foreach (FormationHero value in myPlayerData.formationHeroes.Values)
			{
				if (value.index != -1 && value.heroEntityCreateStatus == EntityCreateStatus.Completed)
				{
					AliveEntity aliveEntity = EntityManager.GetHero(value.heroEntityId)?.GetEntity<AliveEntity>();
					if (aliveEntity != null && aliveEntity.IsValid() && !EntityManager.IsEntityDead(value.heroEntityId) && !(aliveEntity.data.aliveProperty.hp <= 0f))
					{
						m_AllHeroDead = false;
						break;
					}
				}
			}
			break;
		}
		}
		_ = m_SafeList.Count;
		_ = 0;
		OnEventTick();
	}

	private void OnEventTaskLogicRunningStaticChange(ETaskEvent id, VarList args)
	{
		OnEventTick();
	}

	private void OnEventQueueModuleChange(EActWait id, VarList args)
	{
		OnEventTick();
	}

	private void OnPlayerEventCheck(EUIEventType type, BaseEventArgs args)
	{
		if (type == EUIEventType.FightStateChange && (args as PlayerFightStateArgs).state == EPlayerFightState.Idle)
		{
			OnEventTick();
		}
	}

	public void OnEventTick()
	{
		OnEventTickInternal(refreshTaskUI: true);
	}

	private void OnEventTickInternal(bool refreshTaskUI)
	{
		if (AzurWorld.TaskMgr.IsFullReconnectPending || m_SafeList.Count <= 0)
		{
			return;
		}
		bool flag = BattleManager.IsInBattle(EntityManager.MainPlayer);
		if ((flag && !HasBattleAllowedPending()) || EntityManager.ControllingEntity == null || GameFlow.inLoading || AzurWorld.proxyCenter.curWorldId <= 0 || AzurWorld.PetCatchManagerMgr.CheckCurCatchPetGuidIsValid() || AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.TaskLogic) || AzurWorld.actWaitMgr.GetActWaitIsRunning() || m_AllHeroDead)
		{
			return;
		}
		if (flag)
		{
			for (int i = 0; i < m_SafeList.Count; i++)
			{
				long num = m_SafeList.get_Item(i);
				if (m_BattleAllowedListeners.Contains(num) && m_EventListener.ContainsKey(num))
				{
					m_TickList.Add(num);
				}
			}
			for (int num2 = m_SafeList.Count - 1; num2 >= 0; num2--)
			{
				long num3 = m_SafeList.get_Item(num2);
				if (m_BattleAllowedListeners.Contains(num3) || !m_EventListener.ContainsKey(num3))
				{
					m_SafeList.RemoveAt(num2);
				}
			}
		}
		else
		{
			m_TickList.AddRange(m_SafeList);
			m_SafeList.Clear();
		}
		for (int j = 0; j < m_TickList.Count; j++)
		{
			long num4 = m_TickList.get_Item(j);
			if (m_EventListener.ContainsKey(num4))
			{
				Action action = m_EventListener.get_Item(num4);
				m_EventListener.Remove(num4);
				m_BattleAllowedListeners.Remove(num4);
				action?.Invoke();
			}
		}
		m_TickList.Clear();
		if (m_SafeList.Count > 0 && (!flag || HasBattleAllowedPending()))
		{
			OnEventTickInternal(refreshTaskUI: false);
		}
		if (refreshTaskUI)
		{
			WorldAdapter.TickTask();
		}
	}

	public override void OnDispose()
	{
		if (m_PlayerEventRegistered)
		{
			AzurWorld.playerMgr?.myPlayerUnit?.Unregister3CEntityEvent(m_PlayerEvent);
			m_PlayerEventRegistered = false;
		}
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerPetCatchFinish, OnPetCatchFinish);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.MultiPlayerCityChangeFlowEnd, OnFlowOver);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskLogicRunningStaticChange, OnEventTaskLogicRunningStaticChange);
		AzurWorld.actWaitMgr.UnregisterEvent(EActWait.OnQueueModuleStart, OnEventQueueModuleChange);
		AzurWorld.actWaitMgr.UnregisterEvent(EActWait.OnAllQueueOver, OnEventQueueModuleChange);
		DriveManager.RemoveDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
		ClearPendingProcedures();
	}

	internal void ClearPendingProcedures()
	{
		m_EventListener.Clear();
		m_TickList.Clear();
		m_SafeList.Clear();
		m_BattleAllowedListeners.Clear();
	}

	public override void OnUpdate(float deltaTime)
	{
	}

	public bool HasPendingProcedure(int taskId)
	{
		if (taskId <= 0 || m_SafeList.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < m_SafeList.Count; i++)
		{
			long num = m_SafeList.get_Item(i);
			if ((int)(num >> 32) == taskId && m_EventListener.ContainsKey(num))
			{
				return true;
			}
		}
		return false;
	}

	public long RegProcedureListener(int taskId, int nodeId, int index, Action callback, bool needPaused = true, bool allowInBattle = false)
	{
		if (AzurWorld.TaskMgr.IsFullReconnectPending || callback == null)
		{
			return 0L;
		}
		long num = ((long)taskId << 32) | ((long)nodeId << 8) | index;
		m_EventListener.set_Item(num, callback);
		m_SafeList.Add(num);
		if (allowInBattle)
		{
			m_BattleAllowedListeners.Add(num);
		}
		else
		{
			m_BattleAllowedListeners.Remove(num);
		}
		if (BattleManager.IsInBattle(EntityManager.MainPlayer) && !allowInBattle)
		{
			WorldAdapter.TickTask();
			return num;
		}
		if (EntityManager.ControllingEntity == null)
		{
			return num;
		}
		if (GameFlow.inLoading || AzurWorld.proxyCenter.curWorldId <= 0)
		{
			return num;
		}
		if (AzurWorld.PetCatchManagerMgr.CheckCurCatchPetGuidIsValid())
		{
			return num;
		}
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.TaskLogic) & needPaused)
		{
			return num;
		}
		if (AzurWorld.actWaitMgr.GetActWaitIsRunning())
		{
			return num;
		}
		if (m_AllHeroDead)
		{
			return num;
		}
		m_SafeList.Remove(num);
		m_EventListener.Remove(num);
		m_BattleAllowedListeners.Remove(num);
		callback();
		return 0L;
	}

	public void UnregEventListener(long regId)
	{
		if (regId != 0L)
		{
			m_SafeList.Remove(regId);
			m_EventListener.Remove(regId);
			m_BattleAllowedListeners.Remove(regId);
		}
	}

	internal void UnregEventListener(long regId, Action callback)
	{
		if (regId != 0L && callback != null && m_EventListener.TryGetValue(regId, out var value) && (object)value == callback)
		{
			UnregEventListener(regId);
		}
	}

	private bool HasBattleAllowedPending()
	{
		for (int i = 0; i < m_SafeList.Count; i++)
		{
			long num = m_SafeList.get_Item(i);
			if (m_BattleAllowedListeners.Contains(num) && m_EventListener.ContainsKey(num))
			{
				return true;
			}
		}
		return false;
	}

	public void OnHeroAllDead(BaseDriveArgs args)
	{
		m_AllHeroDead = true;
	}
}
