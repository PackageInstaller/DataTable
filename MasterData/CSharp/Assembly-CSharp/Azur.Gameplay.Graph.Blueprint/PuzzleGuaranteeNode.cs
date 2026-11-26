using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("9400D3")]
[Name("【日渡塔】解谜保底节点", 0)]
[Category("世界/解谜")]
[Description("【日渡塔】解谜保底：激活后累计卡关时长/掉落回传次数/主控死亡次数，全部达成且机关处于指定状态时锁定机关并触发Out")]
public class PuzzleGuaranteeNode : WorldUpdatableFlowNode
{
	private enum EGuaranteeState
	{
		Idle,
		Active,
		Suspended,
		Fired
	}

	private FlowOutput m_OnGuaranteeFired;

	[Name("保底实例Tag", 0)]
	[Tooltip("与区域Action(解谜保底控制)中填写的Tag一致，用于关联区域触发与保底实例")]
	public BBParameter<string> m_Tag = new BBParameter<string>("");

	[Name("启用卡关时长条件", 0)]
	[Tooltip("勾选后，累计时长达到阈值才算满足该条件")]
	public BBParameter<bool> m_EnableTime = new BBParameter<bool>(value: true);

	[Name("卡关时长阈值(秒)", 0)]
	[Tooltip("从启动(Activate)起累计的卡关时长，解除(Suspend)期间暂停累计")]
	public BBParameter<float> m_TimeLimit = new BBParameter<float>(60f);

	[Name("启用掉落回传条件", 0)]
	[Tooltip("勾选后，激活期间掉落回传次数达到阈值才算满足该条件")]
	public BBParameter<bool> m_EnableFallTransport = new BBParameter<bool>(value: false);

	[Name("掉落回传次数阈值", 0)]
	[Tooltip("激活期间玩家触发掉落回传(EWorldItemFallStepTransport)的次数")]
	public BBParameter<int> m_FallTransportLimit = new BBParameter<int>(3);

	[Name("启用主控死亡条件", 0)]
	[Tooltip("勾选后，激活期间主控死亡次数达到阈值才算满足该条件")]
	public BBParameter<bool> m_EnableDeath = new BBParameter<bool>(value: false);

	[Name("主控死亡次数阈值", 0)]
	[Tooltip("按激活期间主控累计死亡次数统计（死亡切人不重置）；实机上死亡必然切人，若按单角色累计则永远无法达阈")]
	public BBParameter<int> m_DeathLimit = new BBParameter<int>(3);

	[Name("关联机关WorldMapId列表", 0)]
	[Tooltip("触发保底前要求全部处于指定状态的机关，多个用|分隔，如 1300015|1400058|1400001")]
	public BBParameter<string> m_MechanismWorldMapIdsStr = new BBParameter<string>("");

	[Name("触发前要求机关状态", 0)]
	[Tooltip("防瞬切：全部关联机关处于其中任一状态后才允许触发保底（机关运动中会等待）。多个状态用|分隔，如 Quickoff|Off；留空则不检查状态")]
	public BBParameter<string> m_RequiredStateName = new BBParameter<string>("");

	[Name("保底状态名", 0)]
	[Tooltip("触发后将机关切换到的虚拟状态名，如 On / pass（新状态由策划在物件状态配置中添加）")]
	public BBParameter<string> m_GuaranteeStateName = new BBParameter<string>("On");

	[Name("保底状态直接跳末尾", 0)]
	[Tooltip("勾选后机关切到保底状态时直接跳到表现末尾，跳过过渡动画")]
	public BBParameter<bool> m_DirectToEnd = new BBParameter<bool>(value: false);

	private EGuaranteeState m_State;

	private PuzzleGuaranteeRegistry.StateEntry m_StateEntry;

	private bool m_PendingFire;

	private int[] m_MechanismWorldMapIds = Array.Empty<int>();

	private string[] m_RequiredStates = Array.Empty<string>();

	private bool m_GatePendingLogPrinted;

	protected override void RegisterPorts()
	{
		m_OnGuaranteeFired = AddFlowOutput("保底触发");
	}

	protected override void OnStart()
	{
		string value = m_Tag.GetValue();
		if (string.IsNullOrEmpty(value))
		{
			MJLog.LogError("[【日渡塔】解谜保底] Tag为空，节点未注册", ELogModule.Playable);
			return;
		}
		PuzzleGuaranteeRegistry.RegisterNode(value, this);
		m_StateEntry = PuzzleGuaranteeRegistry.GetOrCreateState(value);
		EnsureSessionFreshness();
		if (m_StateEntry.Fired || m_StateEntry.Passed)
		{
			m_State = EGuaranteeState.Fired;
			if (m_StateEntry.Fired)
			{
				StartUpdateRunning();
			}
		}
		else if (m_StateEntry.PendingFire)
		{
			OnGuaranteeActivate();
		}
		if (!m_EnableTime.GetValue() && !m_EnableFallTransport.GetValue())
		{
			m_EnableDeath.GetValue();
		}
	}

	protected override void OnStop()
	{
		PuzzleGuaranteeRegistry.UnregisterNode(m_Tag.GetValue(), this);
		ResetInternal();
	}

	protected override void OnNodeReset()
	{
		PuzzleGuaranteeRegistry.UnregisterNode(m_Tag.GetValue(), this);
		ResetInternal();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_State == EGuaranteeState.Fired && m_StateEntry != null && m_StateEntry.Fired)
		{
			if (IsRecoveryComplete() && ApplyGuaranteeStates(directToEnd: true))
			{
				StopUpdateRunning();
			}
		}
		else if (m_State == EGuaranteeState.Active && m_StateEntry != null)
		{
			m_StateEntry.ElapsedTime += deltaTime;
			CheckConditions();
		}
	}

	public void OnGuaranteeActivate()
	{
		EnsureSessionFreshness();
		if (m_State == EGuaranteeState.Fired)
		{
			if (m_StateEntry != null && m_StateEntry.Fired)
			{
				StartUpdateRunning();
			}
		}
		else if ((m_StateEntry == null || !m_StateEntry.Passed) && m_State != EGuaranteeState.Active)
		{
			if (m_State == EGuaranteeState.Suspended)
			{
				m_State = EGuaranteeState.Active;
				return;
			}
			m_State = EGuaranteeState.Active;
			m_PendingFire = false;
			m_GatePendingLogPrinted = false;
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EWorldItemFallStepTransport, OnWorldItemFallStepTransport);
			EntityManager.AddOnEntityDyingHandler(OnEntityDying);
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
			StartUpdateRunning();
		}
	}

	public void OnGuaranteeDeactivate()
	{
		if (m_StateEntry != null)
		{
			m_StateEntry.Passed = true;
			m_StateEntry.ClearCounters();
		}
		if (m_State != EGuaranteeState.Idle && m_State != EGuaranteeState.Fired)
		{
			ResetInternal();
		}
	}

	public void OnGuaranteeSuspend()
	{
		if (m_State == EGuaranteeState.Active)
		{
			m_State = EGuaranteeState.Suspended;
		}
	}

	private void OnWorldItemFallStepTransport(EWorldEvent id, VarList args)
	{
		if (m_State == EGuaranteeState.Active && m_StateEntry != null)
		{
			m_StateEntry.FallTransportCount++;
			CheckConditions();
		}
	}

	private void OnEntityDying(EntityHandle entityHandle)
	{
		if (m_State == EGuaranteeState.Active && m_StateEntry != null)
		{
			AliveEntity aliveEntity = entityHandle.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.data.entityType == EEntityType.Hero && aliveEntity.data.isMainControl)
			{
				m_StateEntry.DeathCount++;
				CheckConditions();
			}
		}
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		if (m_PendingFire)
		{
			m_PendingFire = false;
			TryFire();
		}
	}

	private void CheckConditions()
	{
		if (m_State == EGuaranteeState.Active && (m_StateEntry == null || !m_StateEntry.Fired) && AllConditionsMet())
		{
			m_StateEntry.PendingFire = true;
			TryFire();
		}
	}

	private bool AllConditionsMet()
	{
		if (m_StateEntry == null)
		{
			return false;
		}
		if (m_EnableTime.GetValue() && m_StateEntry.ElapsedTime < m_TimeLimit.GetValue())
		{
			return false;
		}
		if (m_EnableFallTransport.GetValue() && m_StateEntry.FallTransportCount < m_FallTransportLimit.GetValue())
		{
			return false;
		}
		if (m_EnableDeath.GetValue() && m_StateEntry.DeathCount < m_DeathLimit.GetValue())
		{
			return false;
		}
		return true;
	}

	private void TryFire()
	{
		if (m_State == EGuaranteeState.Fired)
		{
			return;
		}
		if (!IsRecoveryComplete())
		{
			if (!m_PendingFire)
			{
				m_PendingFire = true;
			}
		}
		else if (CheckMechanismsInState())
		{
			FireInternal();
		}
	}

	private static bool IsRecoveryComplete()
	{
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity != null && heroEntity.isAlive && !GameFlow.inLoading)
		{
			if (AzurWorld.DungeonMgr.DungeonID != 0)
			{
				return AzurWorld.DungeonMgr.GetCurrentDungeonStatus() == CampaignStatusType.CstStart;
			}
			return true;
		}
		return false;
	}

	private void FireInternal()
	{
		if (ApplyGuaranteeStates(m_DirectToEnd.GetValue()))
		{
			if (m_StateEntry != null)
			{
				m_StateEntry.Fired = true;
				m_StateEntry.PendingFire = false;
			}
			m_State = EGuaranteeState.Fired;
			UnregisterAccumulateListeners();
			StopUpdateRunning();
			m_OnGuaranteeFired.Call(Flow.New);
		}
	}

	private bool ApplyGuaranteeStates(bool directToEnd)
	{
		string value = m_GuaranteeStateName.GetValue();
		int[] mechanismWorldMapIds = GetMechanismWorldMapIds();
		foreach (int num in mechanismWorldMapIds)
		{
			WorldItemVirtualStatesController virtualStatesController = GetVirtualStatesController(AzurWorld.WorldMapMgr.TryGetEntity(num));
			if (virtualStatesController == null)
			{
				PrintGatePendingLog("应用保底状态时机关未加载", num);
				return false;
			}
			WorldUnitVirtualStateComponent worldUnitVirtualStateComponent = AzurWorld.WorldMapMgr.GetWorldMapUnit(num)?.GetComponent<WorldUnitVirtualStateComponent>();
			if (worldUnitVirtualStateComponent == null)
			{
				PrintGatePendingLog("机关未挂载WorldUnitVirtualStateComponent", num);
				return false;
			}
			if (directToEnd)
			{
				worldUnitVirtualStateComponent.SetVirtualStateDirectly2End(value, forcePlay: false, virtualStatesController.ControllerName);
			}
			else
			{
				worldUnitVirtualStateComponent.SetVirtualState(value, forcePlay: false, virtualStatesController.ControllerName);
			}
		}
		return true;
	}

	private bool CheckMechanismsInState()
	{
		int[] mechanismWorldMapIds = GetMechanismWorldMapIds();
		if (mechanismWorldMapIds.Length == 0)
		{
			return true;
		}
		string[] requiredStates = GetRequiredStates();
		int[] array = mechanismWorldMapIds;
		foreach (int num in array)
		{
			EntityHandle entityHandle = AzurWorld.WorldMapMgr.TryGetEntity(num);
			if (entityHandle == null || !entityHandle.IsValid())
			{
				PrintGatePendingLog("机关未加载", num);
				return false;
			}
			WorldItemVirtualStatesController virtualStatesController = GetVirtualStatesController(entityHandle);
			if (virtualStatesController == null)
			{
				MJLog.LogError("[【日渡塔】解谜保底] tag={0} 机关worldMapId={1} 未找到WorldItemVirtualStatesController，请检查配置", m_Tag.GetValue(), num, ELogModule.Playable);
				return false;
			}
			if (requiredStates.Length != 0 && !IsInRequiredStates(requiredStates, virtualStatesController.CurrentState))
			{
				PrintGatePendingLog("机关当前状态=" + virtualStatesController.CurrentState, num);
				return false;
			}
		}
		return true;
	}

	private static bool IsInRequiredStates(string[] requiredStates, string currentState)
	{
		for (int i = 0; i < requiredStates.Length; i++)
		{
			if (string.Equals(currentState, requiredStates[i], StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	private void PrintGatePendingLog(string reason, int worldMapId)
	{
		if (!m_GatePendingLogPrinted)
		{
			m_GatePendingLogPrinted = true;
		}
	}

	private int[] GetMechanismWorldMapIds()
	{
		if (m_MechanismWorldMapIds.Length != 0)
		{
			return m_MechanismWorldMapIds;
		}
		string value = m_MechanismWorldMapIdsStr.GetValue();
		if (string.IsNullOrEmpty(value))
		{
			return m_MechanismWorldMapIds;
		}
		string[] array = value.Split('|');
		List<int> list = new List<int>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (int.TryParse(text, out var result))
			{
				list.Add(result);
			}
			else
			{
				MJLog.LogError("[【日渡塔】解谜保底] 解析机关WorldMapId失败, value={0}", text, ELogModule.Playable);
			}
		}
		m_MechanismWorldMapIds = list.ToArray();
		return m_MechanismWorldMapIds;
	}

	private string[] GetRequiredStates()
	{
		if (m_RequiredStates.Length != 0)
		{
			return m_RequiredStates;
		}
		string value = m_RequiredStateName.GetValue();
		if (string.IsNullOrEmpty(value))
		{
			return m_RequiredStates;
		}
		m_RequiredStates = value.Split('|');
		return m_RequiredStates;
	}

	private static WorldItemVirtualStatesController GetVirtualStatesController(EntityHandle entityHandle)
	{
		Transform transform = entityHandle?.entity?.transform?.GetRawTransform();
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponentInChildren<WorldItemVirtualStatesController>(includeInactive: true);
	}

	private void UnregisterAccumulateListeners()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EWorldItemFallStepTransport, OnWorldItemFallStepTransport);
		EntityManager.RemoveOnEntityDyingHandler(OnEntityDying);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}

	private void EnsureSessionFreshness()
	{
		if (m_StateEntry != null && AzurWorld.DungeonMgr != null)
		{
			int startTime = AzurWorld.DungeonMgr.GetServerDungeonInfo().startTime;
			if (startTime != 0 && m_StateEntry.DungeonStartTime != startTime)
			{
				m_StateEntry.ResetAll();
				m_StateEntry.DungeonStartTime = startTime;
			}
		}
	}

	private void ResetInternal()
	{
		StopUpdateRunning();
		UnregisterAccumulateListeners();
		m_PendingFire = false;
		m_GatePendingLogPrinted = false;
		m_MechanismWorldMapIds = Array.Empty<int>();
		m_RequiredStates = Array.Empty<string>();
		if (m_State != EGuaranteeState.Fired)
		{
			m_State = EGuaranteeState.Idle;
		}
	}
}
