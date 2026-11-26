using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Units.World;

public class WorldUnitVirtualStateComponent : AzurUnitComponent, IWorldUnitInstanceLifeCycle, IUnitComponentPreUpdate, IUnitComponentLateUpdate
{
	private struct NetSyncedVirtualStateData
	{
		public string controllerName;

		public string virtualState;
	}

	private class ControllerCallbackBridge
	{
		private readonly WorldUnitVirtualStateComponent m_Owner;

		private readonly string m_ControllerName;

		public ControllerCallbackBridge(WorldUnitVirtualStateComponent owner, string controllerName)
		{
			m_Owner = owner;
			m_ControllerName = controllerName;
		}

		public void OnAllPerformancesComplete(string stateName)
		{
			m_Owner.OnAllPerformancesComplete(m_ControllerName, stateName);
		}

		public void OnPerformancesCanceled(string stateName)
		{
			m_Owner.OnPerformancesCanceled(m_ControllerName, stateName);
		}
	}

	private class VirtualStateConditionConfig
	{
		public List<List<int>> andConditions;

		public List<List<int>> orConditions;
	}

	private sealed class BucketPreUpdateProxy : IUnitPreUpdate, IUnitBaseUpdate<IUnitPreUpdate>, IWorldUnitUpdateOwner
	{
		private readonly WorldUnitVirtualStateComponent m_Owner;

		public BucketPreUpdateProxy(WorldUnitVirtualStateComponent owner)
		{
			m_Owner = owner;
		}

		WorldUnit IWorldUnitUpdateOwner.GetUpdateOwner()
		{
			return m_Owner.m_WorldUnit;
		}

		UnitUpdateBucketConfig IUnitBaseUpdate<IUnitPreUpdate>.GetUpdateBucketConfig()
		{
			return UnitUpdateBucketConfig.CreateEveryFrame();
		}

		void IUnitBaseUpdate<IUnitPreUpdate>.Update(in UpdateContext context)
		{
			m_Owner.OnPreUpdate(context.deltaTime);
		}
	}

	private sealed class BucketLateUpdateProxy : IUnitLateUpdate, IUnitBaseUpdate<IUnitLateUpdate>, IWorldUnitUpdateOwner
	{
		private readonly WorldUnitVirtualStateComponent m_Owner;

		public BucketLateUpdateProxy(WorldUnitVirtualStateComponent owner)
		{
			m_Owner = owner;
		}

		WorldUnit IWorldUnitUpdateOwner.GetUpdateOwner()
		{
			return m_Owner.m_WorldUnit;
		}

		UnitUpdateBucketConfig IUnitBaseUpdate<IUnitLateUpdate>.GetUpdateBucketConfig()
		{
			return UnitUpdateBucketConfig.CreateEveryFrame();
		}

		void IUnitBaseUpdate<IUnitLateUpdate>.Update(in UpdateContext context)
		{
			m_Owner.OnLateUpdate(context.deltaTime);
		}
	}

	private bool m_NeedNetSync;

	private readonly Dictionary<int, WorldItemVirtualStatesController> m_ControllerByIndex = new Dictionary<int, WorldItemVirtualStatesController>();

	private readonly Dictionary<int, NetSyncedVirtualStateData> m_StateByPackedIndex = new Dictionary<int, NetSyncedVirtualStateData>();

	private uint m_ServerPackedCode;

	private bool m_HasServerPackedCode;

	private readonly Dictionary<string, string> m_ServerVirtualStateMap = new Dictionary<string, string>(StringComparer.Ordinal);

	private bool m_NetSyncStateHashCollected;

	private bool m_IsVirtualStateNetSyncBatching;

	private bool m_HasPendingVirtualStateNetSync;

	private string m_VirtualState;

	private readonly Dictionary<string, string> m_VirtualStateMap = new Dictionary<string, string>(StringComparer.Ordinal);

	private Func<string> m_InitStateOverride;

	private WorldUnit m_WorldUnit;

	private BucketPreUpdateProxy m_BucketPreUpdateProxy;

	private BucketLateUpdateProxy m_BucketLateUpdateProxy;

	private bool m_IsBucketPreUpdateRegistered;

	private bool m_IsBucketLateUpdateRegistered;

	private readonly Dictionary<string, WorldItemVirtualStatesController> m_VirtualStatesControllerMap = new Dictionary<string, WorldItemVirtualStatesController>(StringComparer.Ordinal);

	private readonly List<WorldItemVirtualStatesController> m_VirtualStatesControllerList = new List<WorldItemVirtualStatesController>();

	private readonly Dictionary<int, (Action<string, string> allPerformancesComplete, Action<string, string> performancesCanceled)> m_CallbackPairs = new Dictionary<int, (Action<string, string>, Action<string, string>)>();

	private readonly List<Action<string, string>> m_CallbackDispatchBuffer = new List<Action<string, string>>();

	private int m_NextCallbackKey = 1;

	private readonly List<ControllerCallbackBridge> m_ControllerCallbackBridges = new List<ControllerCallbackBridge>();

	private bool m_IsPerformancesPaused;

	private List<string> m_ConditionalStatePriority;

	private Dictionary<string, VirtualStateConditionConfig> m_ConditionDataMap;

	private string m_LastConditionalState = string.Empty;

	public string CurrentVirtualState => GetVirtualState();

	public bool CurrenPerformancesPaused => m_IsPerformancesPaused;

	internal event Action<string, string, string, EWorldUnitVirtualStateChangeSource> EventOnVirtualStateChanged;

	private void InitNetSync()
	{
		m_NeedNetSync = false;
		m_IsVirtualStateNetSyncBatching = false;
		m_HasPendingVirtualStateNetSync = false;
		string worldmapExpandParam = GetWorldmapExpandParam("netSyncVirtualState");
		if (!string.IsNullOrEmpty(worldmapExpandParam))
		{
			if (!int.TryParse(worldmapExpandParam, out var result))
			{
				MJLog.LogError("[WorldUnitVirtualStateComponent] netSyncVirtualState 配置不是有效int, WorldMapId: {0}, 值: {1}", m_WorldUnit?.WorldMapId ?? 0, worldmapExpandParam, ELogModule.WorldItem);
				return;
			}
			m_NeedNetSync = result == 1;
			InitNetSyncedVirtualState();
		}
	}

	private void DisposeNetSync()
	{
		m_NeedNetSync = false;
		m_ControllerByIndex.Clear();
		m_StateByPackedIndex.Clear();
		m_ServerPackedCode = 0u;
		m_HasServerPackedCode = false;
		m_ServerVirtualStateMap.Clear();
		m_NetSyncStateHashCollected = false;
		m_IsVirtualStateNetSyncBatching = false;
		m_HasPendingVirtualStateNetSync = false;
	}

	private void OnVirtualStateComponentCollected()
	{
		if (!m_NeedNetSync || m_NetSyncStateHashCollected)
		{
			return;
		}
		m_NetSyncStateHashCollected = true;
		m_ControllerByIndex.Clear();
		m_StateByPackedIndex.Clear();
		for (int i = 0; i < m_VirtualStatesControllerList.Count; i++)
		{
			WorldItemVirtualStatesController worldItemVirtualStatesController = m_VirtualStatesControllerList.get_Item(i);
			if (!worldItemVirtualStatesController)
			{
				continue;
			}
			string controllerName = worldItemVirtualStatesController.ControllerName;
			int controllerUniqueIndex = worldItemVirtualStatesController.ControllerUniqueIndex;
			if (controllerUniqueIndex < 0 || controllerUniqueIndex >= 8)
			{
				MJLog.LogError("[WorldUnitVirtualStateComponent] 控制器唯一下标越界无法参与网络同步, WorldMapId: {0}, Controller: {1}(Index:{2})", m_WorldUnit?.WorldMapId ?? 0, controllerName, controllerUniqueIndex, ELogModule.WorldItem);
				continue;
			}
			if (m_ControllerByIndex.ContainsKey(controllerUniqueIndex))
			{
				MJLog.LogError("[WorldUnitVirtualStateComponent] 控制器唯一下标冲突, WorldMapId: {0}, Index: {1}, Controller: {2}", m_WorldUnit?.WorldMapId ?? 0, controllerUniqueIndex, controllerName, ELogModule.WorldItem);
				continue;
			}
			m_ControllerByIndex.Add(controllerUniqueIndex, worldItemVirtualStatesController);
			IReadOnlyList<WorldItemVirtualState> states = worldItemVirtualStatesController.States;
			for (int j = 0; j < states.Count; j++)
			{
				WorldItemVirtualState worldItemVirtualState = states.get_Item(j);
				if (worldItemVirtualState == null)
				{
					continue;
				}
				int stateUniqueIndex = worldItemVirtualState.StateUniqueIndex;
				if (stateUniqueIndex < 0 || stateUniqueIndex >= 16)
				{
					MJLog.LogError("[WorldUnitVirtualStateComponent] 状态唯一下标越界无法参与网络同步, WorldMapId: {0}, Controller: {1}, State: {2}(Index:{3})", m_WorldUnit?.WorldMapId ?? 0, controllerName, worldItemVirtualState.stateName, stateUniqueIndex, ELogModule.WorldItem);
					continue;
				}
				int key = PackStateIndex(controllerUniqueIndex, stateUniqueIndex);
				if (m_StateByPackedIndex.TryGetValue(key, out var value))
				{
					MJLog.LogError("[WorldUnitVirtualStateComponent] 状态下标冲突, WorldMapId: {0}, Controller: {1}, 已有: {2}, 冲突: {3}", m_WorldUnit?.WorldMapId ?? 0, controllerName, value.virtualState, worldItemVirtualState.stateName, ELogModule.WorldItem);
					continue;
				}
				m_StateByPackedIndex.Add(key, new NetSyncedVirtualStateData
				{
					controllerName = controllerName,
					virtualState = worldItemVirtualState.stateName
				});
			}
		}
		DecodeServerPackedCode();
	}

	private void DecodeServerPackedCode()
	{
		if (!m_HasServerPackedCode)
		{
			return;
		}
		m_ServerVirtualStateMap.Clear();
		for (int i = 0; i < 8; i++)
		{
			if (TryDecodeStateSlot(m_ServerPackedCode, i, out var stateIndex))
			{
				if (!TryGetControllerAndStateByCode(i, stateIndex, out var controllerName, out var virtualState))
				{
					MJLog.LogError("[WorldUnitVirtualStateComponent] 无法解析的服务器虚拟状态编码, WorldMapId: {0}, ControllerIndex: {1}, StateIndex: {2}", m_WorldUnit?.WorldMapId ?? 0, i, stateIndex, ELogModule.WorldItem);
				}
				else
				{
					m_ServerVirtualStateMap.set_Item(controllerName, virtualState);
				}
			}
		}
	}

	internal bool TryGetServerVirtualState(string controllerName, out string virtualState)
	{
		controllerName = NormalizeControllerName(controllerName);
		return m_ServerVirtualStateMap.TryGetValue(controllerName, out virtualState);
	}

	private void BeginVirtualStateNetSyncBatch()
	{
		if (m_NeedNetSync)
		{
			m_IsVirtualStateNetSyncBatching = true;
		}
	}

	private void EndVirtualStateNetSyncBatch()
	{
		if (m_NeedNetSync)
		{
			m_IsVirtualStateNetSyncBatching = false;
			if (m_HasPendingVirtualStateNetSync)
			{
				TrySyncVirtualStateToServer();
			}
		}
	}

	public bool TryGetControllerAndStateByCode(int controllerIndex, int stateIndex, out string controllerName, out string virtualState)
	{
		int key = PackStateIndex(controllerIndex, stateIndex);
		if (m_StateByPackedIndex.TryGetValue(key, out var value))
		{
			controllerName = value.controllerName;
			virtualState = value.virtualState;
			return true;
		}
		controllerName = null;
		virtualState = null;
		return false;
	}

	private void InitNetSyncedVirtualState()
	{
		if (m_NeedNetSync)
		{
			m_ServerPackedCode = 0u;
			m_HasServerPackedCode = false;
			m_ServerVirtualStateMap.Clear();
			ObjectServerData serverData = AzurWorld.service.map.GetServerData(m_WorldUnit.WorldMapId);
			if (serverData != null)
			{
				m_ServerPackedCode = serverData.stateData.step;
				m_HasServerPackedCode = true;
			}
		}
	}

	public void SyncVirtualStateFromServer(uint packedVirtualStateCode)
	{
		if (m_NeedNetSync)
		{
			m_ServerPackedCode = packedVirtualStateCode;
			m_HasServerPackedCode = true;
			if (m_NetSyncStateHashCollected)
			{
				DecodeServerPackedCode();
				ApplyServerVirtualStates();
			}
		}
	}

	private void ApplyServerVirtualStates()
	{
		if (m_IsVirtualStateNetSyncBatching)
		{
			return;
		}
		if (m_VirtualStatesControllerList.Count == 0)
		{
			foreach (KeyValuePair<string, string> item in m_ServerVirtualStateMap)
			{
				if (!string.IsNullOrEmpty(item.Value))
				{
					m_VirtualStateMap.set_Item(item.Key, item.Value);
					if (IsDefaultControllerName(item.Key))
					{
						m_VirtualState = item.Value;
					}
				}
			}
			return;
		}
		foreach (KeyValuePair<string, string> item2 in m_ServerVirtualStateMap)
		{
			string key = item2.Key;
			string value = item2.Value;
			if (!string.IsNullOrEmpty(value) && !string.Equals(GetVirtualState(key), value, StringComparison.Ordinal) && TryGetVirtualStatesController(key, out var virtualStatesController) && (bool)virtualStatesController)
			{
				SetVirtualState(value, forcePlay: true, key);
				NotifySwitchGroupTargetOnServerApplied(key, value);
			}
		}
	}

	private string GetInitStateForInstanceCreate(string controllerName)
	{
		controllerName = NormalizeControllerName(controllerName);
		if (m_NeedNetSync && TryGetServerVirtualState(controllerName, out var virtualState) && !string.IsNullOrEmpty(virtualState))
		{
			return virtualState;
		}
		string virtualState2 = GetVirtualState(controllerName);
		if (!string.IsNullOrEmpty(virtualState2))
		{
			return virtualState2;
		}
		return GetInitState(controllerName);
	}

	private void NotifySwitchGroupTargetOnServerApplied(string controllerName, string serverState)
	{
		if (string.Equals(controllerName, "1", StringComparison.Ordinal) && m_WorldUnit != null)
		{
			WorldUnitSwitchGroupTargetComponent component = m_WorldUnit.GetComponent<WorldUnitSwitchGroupTargetComponent>();
			if (component != null)
			{
				bool isOn = string.Equals(serverState, "On", StringComparison.Ordinal);
				component.OnServerDrivenVirtualStateApplied(isOn);
			}
		}
	}

	public void TrySyncVirtualStateToServer()
	{
		if (!m_NeedNetSync)
		{
			return;
		}
		if (m_IsVirtualStateNetSyncBatching || m_VirtualStatesControllerList.Count == 0)
		{
			m_HasPendingVirtualStateNetSync = true;
			return;
		}
		uint packedCode = (m_HasServerPackedCode ? m_ServerPackedCode : 0u);
		bool flag = false;
		foreach (KeyValuePair<string, string> item in m_VirtualStateMap)
		{
			string key = item.Key;
			string value = item.Value;
			if (!string.IsNullOrEmpty(value) && TryGetVirtualStatesController(key, out var virtualStatesController) && (bool)virtualStatesController)
			{
				int num = FindStateUniqueIndex(virtualStatesController, value);
				if (num < 0)
				{
					MJLog.LogError("[WorldUnitVirtualStateComponent] 同步虚拟状态时未找到状态下标, WorldMapId: {0}, Controller: {1}, State: {2}", m_WorldUnit?.WorldMapId ?? 0, key, value, ELogModule.WorldItem);
				}
				else if (!TrySetStateSlot(ref packedCode, virtualStatesController.ControllerUniqueIndex, num))
				{
					MJLog.LogError("[WorldUnitVirtualStateComponent] 同步虚拟状态时下标越界无法编码, WorldMapId: {0}, Controller: {1}(Index:{2}), State: {3}(Index:{4})", m_WorldUnit?.WorldMapId ?? 0, key, virtualStatesController.ControllerUniqueIndex, value, num, ELogModule.WorldItem);
				}
				else
				{
					flag = true;
				}
			}
		}
		m_HasPendingVirtualStateNetSync = false;
		if (flag && (!m_HasServerPackedCode || packedCode != m_ServerPackedCode))
		{
			SyncVirtualStateToServer(packedCode);
			m_ServerPackedCode = packedCode;
			m_HasServerPackedCode = true;
		}
	}

	private int FindStateUniqueIndex(WorldItemVirtualStatesController controller, string stateName)
	{
		IReadOnlyList<WorldItemVirtualState> states = controller.States;
		for (int i = 0; i < states.Count; i++)
		{
			WorldItemVirtualState worldItemVirtualState = states.get_Item(i);
			if (worldItemVirtualState != null && string.Equals(worldItemVirtualState.stateName, stateName, StringComparison.Ordinal))
			{
				return worldItemVirtualState.StateUniqueIndex;
			}
		}
		return -1;
	}

	private void SyncVirtualStateToServer(uint virtualStateCode)
	{
		CSWorldMapTakeElevator cSWorldMapTakeElevator = ProtoFactory.Get<CSWorldMapTakeElevator>();
		cSWorldMapTakeElevator.floor = virtualStateCode;
		cSWorldMapTakeElevator.objId = (uint)m_WorldUnit.WorldMapId;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapTakeElevator, cSWorldMapTakeElevator);
	}

	private static int PackStateIndex(int controllerIndex, int stateIndex)
	{
		return controllerIndex * 16 + stateIndex;
	}

	private static bool TrySetStateSlot(ref uint packedCode, int controllerIndex, int stateIndex)
	{
		if (controllerIndex < 0 || controllerIndex >= 8)
		{
			return false;
		}
		if (stateIndex < 0 || stateIndex >= 16)
		{
			return false;
		}
		int num = controllerIndex * 4;
		uint num2 = (uint)(15 << num);
		uint num3 = (uint)(stateIndex + 1);
		packedCode = (packedCode & ~num2) | (num3 << num);
		return true;
	}

	private static bool TryDecodeStateSlot(uint packedCode, int controllerIndex, out int stateIndex)
	{
		stateIndex = -1;
		if (controllerIndex < 0 || controllerIndex >= 8)
		{
			return false;
		}
		int num = controllerIndex * 4;
		uint num2 = 15u;
		uint num3 = (packedCode >> num) & num2;
		if (num3 == 0)
		{
			return false;
		}
		stateIndex = (int)(num3 - 1);
		return true;
	}

	protected override void OnCreate()
	{
		m_IsPerformancesPaused = false;
		m_WorldUnit = m_Target as WorldUnit;
		InitConditionRelatedData();
		InitNetSync();
	}

	protected override void OnDispose()
	{
		DisposeConditionRelatedData();
		DeregisterBucketLateUpdate();
		DeregisterPreTick();
		for (int i = 0; i < m_VirtualStatesControllerList.Count; i++)
		{
			WorldItemVirtualStatesController worldItemVirtualStatesController = m_VirtualStatesControllerList.get_Item(i);
			if ((bool)worldItemVirtualStatesController)
			{
				worldItemVirtualStatesController.Dispose();
			}
		}
		m_VirtualStatesControllerMap.Clear();
		m_VirtualStatesControllerList.Clear();
		m_VirtualState = null;
		m_VirtualStateMap.Clear();
		m_InitStateOverride = null;
		m_CallbackPairs.Clear();
		m_CallbackDispatchBuffer.Clear();
		m_NextCallbackKey = 1;
		m_ControllerCallbackBridges.Clear();
		m_IsPerformancesPaused = false;
		m_BucketPreUpdateProxy = null;
		m_BucketLateUpdateProxy = null;
		EventOnVirtualStateChanged = null;
		DisposeNetSync();
	}

	public void PausePerformances()
	{
		m_IsPerformancesPaused = true;
	}

	public void ResumePerformances()
	{
		m_IsPerformancesPaused = false;
	}

	public void OnPreUpdate(float deltaTime)
	{
		if (m_VirtualStatesControllerList.Count == 0 || m_IsPerformancesPaused)
		{
			return;
		}
		for (int i = 0; i < m_VirtualStatesControllerList.Count; i++)
		{
			WorldItemVirtualStatesController worldItemVirtualStatesController = m_VirtualStatesControllerList.get_Item(i);
			if ((bool)worldItemVirtualStatesController)
			{
				worldItemVirtualStatesController.PreTick(deltaTime);
			}
		}
	}

	public void OnLateUpdate(float deltaTime)
	{
		if (m_VirtualStatesControllerList.Count == 0 || m_IsPerformancesPaused)
		{
			return;
		}
		for (int i = 0; i < m_VirtualStatesControllerList.Count; i++)
		{
			WorldItemVirtualStatesController worldItemVirtualStatesController = m_VirtualStatesControllerList.get_Item(i);
			if ((bool)worldItemVirtualStatesController)
			{
				worldItemVirtualStatesController.Tick(deltaTime);
			}
		}
	}

	public void OnInstanceCreated(IWorldInstance instance)
	{
		if (m_WorldUnit == null)
		{
			return;
		}
		CollectVirtualStatesControllers(instance);
		if (m_VirtualStatesControllerList.Count == 0)
		{
			return;
		}
		OnVirtualStateComponentCollected();
		m_ControllerCallbackBridges.Clear();
		for (int i = 0; i < m_VirtualStatesControllerList.Count; i++)
		{
			WorldItemVirtualStatesController worldItemVirtualStatesController = m_VirtualStatesControllerList.get_Item(i);
			if ((bool)worldItemVirtualStatesController)
			{
				string controllerName = NormalizeControllerName(worldItemVirtualStatesController.ControllerName);
				ControllerCallbackBridge controllerCallbackBridge = new ControllerCallbackBridge(this, controllerName);
				m_ControllerCallbackBridges.Add(controllerCallbackBridge);
				worldItemVirtualStatesController.Init(controllerCallbackBridge.OnAllPerformancesComplete, controllerCallbackBridge.OnPerformancesCanceled);
			}
		}
		CheckRegisterPreTick();
		BeginVirtualStateNetSyncBatch();
		try
		{
			for (int j = 0; j < m_VirtualStatesControllerList.Count; j++)
			{
				WorldItemVirtualStatesController worldItemVirtualStatesController2 = m_VirtualStatesControllerList.get_Item(j);
				if ((bool)worldItemVirtualStatesController2)
				{
					string controllerName2 = worldItemVirtualStatesController2.ControllerName;
					string initStateForInstanceCreate = GetInitStateForInstanceCreate(controllerName2);
					if (string.IsNullOrEmpty(initStateForInstanceCreate))
					{
						MJLog.LogError("[WorldUnitVirtualStateComponent] 初始状态为空, WorldMapId: {0}", m_WorldUnit.WorldMapId, ELogModule.WorldUnitGroup);
					}
					else
					{
						SetVirtualStateDirectly2EndInternal(initStateForInstanceCreate, forcePlay: true, controllerName2, requestNetSync: false, EWorldUnitVirtualStateChangeSource.InstanceRestore);
					}
				}
			}
		}
		finally
		{
			EndVirtualStateNetSyncBatch();
		}
		m_WorldUnit.RegisterLateUpdateComponent(this);
		RegisterBucketLateUpdate();
	}

	public void OnInstanceDestroy()
	{
		m_WorldUnit.DeregisterLateUpdateComponent(this);
		DeregisterBucketLateUpdate();
		DeregisterPreTick();
		for (int i = 0; i < m_VirtualStatesControllerList.Count; i++)
		{
			WorldItemVirtualStatesController worldItemVirtualStatesController = m_VirtualStatesControllerList.get_Item(i);
			if ((bool)worldItemVirtualStatesController)
			{
				worldItemVirtualStatesController.Dispose();
			}
		}
		m_VirtualStatesControllerMap.Clear();
		m_VirtualStatesControllerList.Clear();
		m_ControllerCallbackBridges.Clear();
	}

	public void SetVirtualState(string virtualState, bool forcePlay = false, string controllerName = "1", bool requestNetSync = true)
	{
		SetVirtualStateInternal(virtualState, forcePlay, controllerName, requestNetSync: true, EWorldUnitVirtualStateChangeSource.Gameplay);
	}

	public void SetVirtualStateDirectly2End(string virtualState, bool forcePlay = false, string controllerName = "1")
	{
		SetVirtualStateDirectly2EndInternal(virtualState, forcePlay, controllerName, requestNetSync: true, EWorldUnitVirtualStateChangeSource.Gameplay);
	}

	internal void SetVirtualStateFromSwitchGroup(string virtualState, string controllerName, bool directly2End, bool requestNetSync)
	{
		controllerName = NormalizeControllerName(controllerName);
		if ((!directly2End & requestNetSync) && string.Equals(virtualState, GetVirtualState(controllerName), StringComparison.Ordinal))
		{
			TrySyncVirtualStateToServer();
		}
		else if (directly2End)
		{
			SetVirtualStateDirectly2EndInternal(virtualState, forcePlay: true, controllerName, requestNetSync, EWorldUnitVirtualStateChangeSource.SwitchGroup);
		}
		else
		{
			SetVirtualStateInternal(virtualState, forcePlay: false, controllerName, requestNetSync, EWorldUnitVirtualStateChangeSource.SwitchGroup);
		}
	}

	public string GetVirtualState(string controllerName = "1")
	{
		controllerName = NormalizeControllerName(controllerName);
		if (m_VirtualStateMap.TryGetValue(controllerName, out var value))
		{
			return value;
		}
		if (IsDefaultControllerName(controllerName))
		{
			return m_VirtualState ?? string.Empty;
		}
		return string.Empty;
	}

	public bool HasVirtualState(string virtualState, string controllerName = "1")
	{
		if (string.IsNullOrEmpty(virtualState))
		{
			return false;
		}
		if (TryGetVirtualStatesController(controllerName, out var virtualStatesController))
		{
			return virtualStatesController.HasState(virtualState);
		}
		return false;
	}

	internal bool HasVirtualStatesController(string controllerName)
	{
		WorldItemVirtualStatesController virtualStatesController;
		return TryGetVirtualStatesController(controllerName, out virtualStatesController);
	}

	private void SetVirtualStateInternal(string virtualState, bool forcePlay, string controllerName, bool requestNetSync, EWorldUnitVirtualStateChangeSource changeSource)
	{
		controllerName = NormalizeControllerName(controllerName);
		string virtualState2 = GetVirtualState(controllerName);
		if (!string.Equals(virtualState, virtualState2, StringComparison.Ordinal) || forcePlay)
		{
			SetCachedVirtualState(controllerName, virtualState, requestNetSync);
			if (TryGetVirtualStatesController(controllerName, out var virtualStatesController))
			{
				virtualStatesController.SetVirtualState(virtualState, forcePlay);
			}
			NotifyVirtualStateChanged(controllerName, virtualState2, virtualState, changeSource);
			if (IsDefaultControllerName(controllerName))
			{
				NotifyVirtualStateChanged(virtualState2, m_VirtualState);
			}
		}
	}

	private void SetVirtualStateDirectly2EndInternal(string virtualState, bool forcePlay, string controllerName, bool requestNetSync, EWorldUnitVirtualStateChangeSource changeSource)
	{
		controllerName = NormalizeControllerName(controllerName);
		string virtualState2 = GetVirtualState(controllerName);
		if (forcePlay || !string.Equals(virtualState, virtualState2, StringComparison.Ordinal))
		{
			SetCachedVirtualState(controllerName, virtualState, requestNetSync);
			if (TryGetVirtualStatesController(controllerName, out var virtualStatesController))
			{
				virtualStatesController.SetVirtualState(virtualState, forcePlay, directly2End: true);
			}
			NotifyVirtualStateChanged(controllerName, virtualState2, virtualState, changeSource);
			if (IsDefaultControllerName(controllerName))
			{
				NotifyVirtualStateChanged(virtualState2, m_VirtualState);
			}
		}
	}

	private void NotifyVirtualStateChanged(string controllerName, string previousState, string currentState, EWorldUnitVirtualStateChangeSource changeSource)
	{
		if (!string.Equals(previousState, currentState, StringComparison.Ordinal))
		{
			EventOnVirtualStateChanged?.Invoke(controllerName, previousState, currentState, changeSource);
		}
	}

	private void NotifyVirtualStateChanged(string previousState, string currentState)
	{
		if (m_WorldUnit != null && !string.Equals(previousState, currentState, StringComparison.Ordinal))
		{
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.WorldUnitVirtualStateChanged, VarList.Get() < m_WorldUnit.WorldMapId < (previousState ?? string.Empty) < (currentState ?? string.Empty));
		}
	}

	public void SetInitStateOverride(Func<string> provider)
	{
		m_InitStateOverride = provider;
	}

	private string GetInitState(string controllerName = "1")
	{
		controllerName = NormalizeControllerName(controllerName);
		if (!TryGetVirtualStatesController(controllerName, out var virtualStatesController))
		{
			return string.Empty;
		}
		string virtualState = GetVirtualState(controllerName);
		if (!string.IsNullOrEmpty(virtualState))
		{
			return virtualState;
		}
		if (IsDefaultControllerName(controllerName) && TryGetConditionalInitState(out var stateName))
		{
			return stateName;
		}
		if (TryGetServerVirtualState(controllerName, out var virtualState2) && !string.IsNullOrEmpty(virtualState2))
		{
			return virtualState2;
		}
		string text = m_InitStateOverride?.Invoke();
		if (!string.IsNullOrEmpty(text) && HasVirtualState(text, controllerName))
		{
			return text;
		}
		return virtualStatesController.InitState;
	}

	private void SetCachedVirtualState(string controllerName, string virtualState, bool requestNetSync)
	{
		m_VirtualStateMap.set_Item(controllerName, virtualState);
		if (IsDefaultControllerName(controllerName))
		{
			m_VirtualState = virtualState;
		}
		if (requestNetSync)
		{
			TrySyncVirtualStateToServer();
		}
	}

	private void CollectVirtualStatesControllers(IWorldInstance instance)
	{
		m_VirtualStatesControllerMap.Clear();
		m_VirtualStatesControllerList.Clear();
		List<WorldItemVirtualStatesController> list = AzurCollectionPool<List<WorldItemVirtualStatesController>, WorldItemVirtualStatesController>.Get();
		list.Clear();
		try
		{
			if (instance is WorldEntity { model: var model })
			{
				model?.Gets(ref list);
			}
			else if (instance is WorldInstance worldInstance)
			{
				list.AddRange(worldInstance.GetComponents<WorldItemVirtualStatesController>());
			}
			for (int i = 0; i < list.Count; i++)
			{
				WorldItemVirtualStatesController worldItemVirtualStatesController = list.get_Item(i);
				if ((bool)worldItemVirtualStatesController)
				{
					string text = NormalizeControllerName(worldItemVirtualStatesController.ControllerName);
					if (m_VirtualStatesControllerMap.ContainsKey(text))
					{
						MJLog.LogError("[WorldUnitVirtualStateComponent] 检测到重复的VirtualState ControllerName: {0}, WorldMapId: {1}", text, m_WorldUnit?.WorldMapId ?? 0, ELogModule.WorldUnitGroup);
						continue;
					}
					m_VirtualStatesControllerMap.Add(text, worldItemVirtualStatesController);
					m_VirtualStatesControllerList.Add(worldItemVirtualStatesController);
				}
			}
		}
		finally
		{
			list.Clear();
			AzurCollectionPool<List<WorldItemVirtualStatesController>, WorldItemVirtualStatesController>.Release(list);
		}
	}

	private bool TryGetVirtualStatesController(string controllerName, out WorldItemVirtualStatesController virtualStatesController)
	{
		controllerName = NormalizeControllerName(controllerName);
		if (m_VirtualStatesControllerMap.TryGetValue(controllerName, out virtualStatesController) && (bool)virtualStatesController)
		{
			return true;
		}
		if (IsDefaultControllerName(controllerName) && m_VirtualStatesControllerList.Count > 0)
		{
			virtualStatesController = m_VirtualStatesControllerList.get_Item(0);
			return virtualStatesController != null;
		}
		virtualStatesController = null;
		return false;
	}

	private static string NormalizeControllerName(string controllerName)
	{
		if (!string.IsNullOrEmpty(controllerName))
		{
			return controllerName;
		}
		return "1";
	}

	private static bool IsDefaultControllerName(string controllerName)
	{
		return string.Equals(controllerName, "1", StringComparison.Ordinal);
	}

	private void RegisterBucketPreUpdate()
	{
		if (m_IsBucketPreUpdateRegistered)
		{
			return;
		}
		WorldUnitMgr worldUnitMgr = AzurWorld.worldUnitMgr;
		if (worldUnitMgr == null)
		{
			MJLog.LogError("WorldUnitMgr is null when registering virtual state Bucket PreUpdate.", ELogModule.World);
			return;
		}
		if (m_BucketPreUpdateProxy == null)
		{
			m_BucketPreUpdateProxy = new BucketPreUpdateProxy(this);
		}
		UpdateHandle handle = worldUnitMgr.RegisterComponentPreUpdate(m_BucketPreUpdateProxy);
		if (TrySetBucketUpdateHandle(EUnitUpdateType.UnitComponentPreUpdate, in handle))
		{
			m_IsBucketPreUpdateRegistered = true;
			return;
		}
		if (handle.isValid)
		{
			worldUnitMgr.DeregisterBucketUpdate(in handle);
		}
		MJLog.LogError("Failed to register virtual state Bucket PreUpdate.", ELogModule.World);
	}

	private void DeregisterBucketPreUpdate()
	{
		if (!m_IsBucketPreUpdateRegistered)
		{
			return;
		}
		m_IsBucketPreUpdateRegistered = false;
		UpdateHandle handle = TakeBucketUpdateHandle(EUnitUpdateType.UnitComponentPreUpdate);
		if (handle.isValid)
		{
			WorldUnitMgr worldUnitMgr = AzurWorld.worldUnitMgr;
			if (worldUnitMgr == null || !worldUnitMgr.DeregisterBucketUpdate(in handle))
			{
				MJLog.LogError("Failed to deregister virtual state Bucket PreUpdate. BucketId: {0}", handle.bucketId, ELogModule.World);
			}
		}
	}

	private void RegisterBucketLateUpdate()
	{
		if (m_IsBucketLateUpdateRegistered)
		{
			return;
		}
		WorldUnitMgr worldUnitMgr = AzurWorld.worldUnitMgr;
		if (worldUnitMgr == null)
		{
			MJLog.LogError("WorldUnitMgr is null when registering virtual state Bucket LateUpdate.", ELogModule.World);
			return;
		}
		if (m_BucketLateUpdateProxy == null)
		{
			m_BucketLateUpdateProxy = new BucketLateUpdateProxy(this);
		}
		UpdateHandle handle = worldUnitMgr.RegisterComponentLateUpdate(m_BucketLateUpdateProxy);
		if (TrySetBucketUpdateHandle(EUnitUpdateType.UnitComponentLateUpdate, in handle))
		{
			m_IsBucketLateUpdateRegistered = true;
			return;
		}
		if (handle.isValid)
		{
			worldUnitMgr.DeregisterBucketUpdate(in handle);
		}
		MJLog.LogError("Failed to register virtual state Bucket LateUpdate.", ELogModule.World);
	}

	private void DeregisterBucketLateUpdate()
	{
		if (!m_IsBucketLateUpdateRegistered)
		{
			return;
		}
		m_IsBucketLateUpdateRegistered = false;
		UpdateHandle handle = TakeBucketUpdateHandle(EUnitUpdateType.UnitComponentLateUpdate);
		if (handle.isValid)
		{
			WorldUnitMgr worldUnitMgr = AzurWorld.worldUnitMgr;
			if (worldUnitMgr == null || !worldUnitMgr.DeregisterBucketUpdate(in handle))
			{
				MJLog.LogError("Failed to deregister virtual state Bucket LateUpdate. BucketId: {0}", handle.bucketId, ELogModule.World);
			}
		}
	}

	private void CheckRegisterPreTick()
	{
		if (m_VirtualStatesControllerList.Count == 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < m_VirtualStatesControllerList.Count; i++)
		{
			WorldItemVirtualStatesController worldItemVirtualStatesController = m_VirtualStatesControllerList.get_Item(i);
			if ((bool)worldItemVirtualStatesController && worldItemVirtualStatesController.NeedPreTick)
			{
				flag = true;
				break;
			}
		}
		if (flag && m_WorldUnit != null)
		{
			m_WorldUnit.RegisterPreUpdateComponent(this);
			RegisterBucketPreUpdate();
		}
	}

	private void DeregisterPreTick()
	{
		if (m_WorldUnit != null)
		{
			m_WorldUnit.DeregisterPreUpdateComponent(this);
			DeregisterBucketPreUpdate();
		}
	}

	public int RegisterCallbacks(Action<string, string> allPerformancesComplete = null, Action<string, string> performancesCanceled = null)
	{
		if (allPerformancesComplete == null && performancesCanceled == null)
		{
			return 0;
		}
		int num = m_NextCallbackKey++;
		m_CallbackPairs.set_Item(num, (allPerformancesComplete, performancesCanceled));
		return num;
	}

	public bool DeregisterCallbacks(int key)
	{
		return m_CallbackPairs.Remove(key);
	}

	private void OnAllPerformancesComplete(string controllerName, string stateName)
	{
		if (m_CallbackPairs.Count == 0)
		{
			return;
		}
		m_CallbackDispatchBuffer.Clear();
		foreach (var value in m_CallbackPairs.Values)
		{
			Action<string, string> item = value.allPerformancesComplete;
			if (item != null)
			{
				m_CallbackDispatchBuffer.Add(item);
			}
		}
		for (int i = 0; i < m_CallbackDispatchBuffer.Count; i++)
		{
			m_CallbackDispatchBuffer.get_Item(i)(controllerName, stateName);
		}
	}

	private void OnPerformancesCanceled(string controllerName, string stateName)
	{
		if (m_CallbackPairs.Count == 0)
		{
			return;
		}
		m_CallbackDispatchBuffer.Clear();
		foreach (var value in m_CallbackPairs.Values)
		{
			Action<string, string> item = value.performancesCanceled;
			if (item != null)
			{
				m_CallbackDispatchBuffer.Add(item);
			}
		}
		for (int i = 0; i < m_CallbackDispatchBuffer.Count; i++)
		{
			m_CallbackDispatchBuffer.get_Item(i)(controllerName, stateName);
		}
	}

	private bool TryGetConditionalInitState(out string stateName)
	{
		stateName = string.Empty;
		if (m_ConditionalStatePriority == null || m_ConditionalStatePriority.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < m_ConditionalStatePriority.Count; i++)
		{
			string text = m_ConditionalStatePriority.get_Item(i);
			if (!m_ConditionDataMap.TryGetValue(text, out var value))
			{
				continue;
			}
			bool flag = true;
			if (value.andConditions != null && value.andConditions.Count > 0)
			{
				for (int j = 0; j < value.andConditions.Count; j++)
				{
					List<int> cond = value.andConditions.get_Item(j);
					if (!AzurWorld.ConditionMgr.SafeQuickCheck(cond))
					{
						flag = false;
						break;
					}
				}
			}
			if (!flag)
			{
				continue;
			}
			if (value.orConditions != null && value.orConditions.Count > 0)
			{
				flag = false;
				for (int k = 0; k < value.orConditions.Count; k++)
				{
					List<int> cond2 = value.orConditions.get_Item(k);
					if (AzurWorld.ConditionMgr.SafeQuickCheck(cond2))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				stateName = text;
				return true;
			}
		}
		return false;
	}

	private string GetWorldmapExpandParam(string keyword)
	{
		if (m_WorldUnit == null || string.IsNullOrEmpty(keyword))
		{
			return string.Empty;
		}
		TDWorldmap data = TDWorldmapTable.GetData(m_WorldUnit.WorldMapId, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			return string.Empty;
		}
		return data.GetExpandParam(keyword);
	}

	private void InitConditionRelatedData()
	{
		if (m_WorldUnit == null)
		{
			return;
		}
		int worldMapId = m_WorldUnit.WorldMapId;
		string worldmapExpandParam = GetWorldmapExpandParam("conditionalState");
		if (string.IsNullOrEmpty(worldmapExpandParam))
		{
			return;
		}
		if (m_ConditionalStatePriority == null)
		{
			m_ConditionalStatePriority = new List<string>();
		}
		if (m_ConditionDataMap == null)
		{
			m_ConditionDataMap = new Dictionary<string, VirtualStateConditionConfig>();
		}
		char value = "$".get_Chars(0);
		int num = 0;
		while (num < worldmapExpandParam.Length)
		{
			int num2 = worldmapExpandParam.IndexOf(value, num);
			if (num2 < 0)
			{
				num2 = worldmapExpandParam.Length;
			}
			if (num2 > num)
			{
				ParseConditionStateConfig(worldmapExpandParam, num, num2, worldMapId);
			}
			num = num2 + 1;
		}
		TryGetConditionalInitState(out m_LastConditionalState);
		CheckTaskRelatedListeners();
	}

	private void DisposeConditionRelatedData()
	{
		RemoveTaskRelatedListeners();
		m_LastConditionalState = string.Empty;
		m_ConditionalStatePriority?.Clear();
		m_ConditionalStatePriority = null;
		m_ConditionDataMap?.Clear();
		m_ConditionDataMap = null;
	}

	private void ParseConditionStateConfig(string config, int startIndex, int endIndex, int worldMapId)
	{
		char value = ":".get_Chars(0);
		char c = ",".get_Chars(0);
		int count = endIndex - startIndex;
		int num = config.IndexOf(value, startIndex, count);
		if (num < 0)
		{
			LogConditionStateConfigFormatError(worldMapId, config, startIndex, endIndex);
			return;
		}
		int num2 = num + 1;
		int count2 = endIndex - num2;
		int num3 = config.IndexOf(value, num2, count2);
		if (num3 < 0)
		{
			LogConditionStateConfigFormatError(worldMapId, config, startIndex, endIndex);
			return;
		}
		if (config.IndexOf(value, num3 + 1, endIndex - num3 - 1) >= 0)
		{
			LogConditionStateConfigFormatError(worldMapId, config, startIndex, endIndex);
			return;
		}
		string text = config.Substring(startIndex, num - startIndex);
		int num4 = num + 1;
		int num5 = num3 - num4;
		bool flag = num5 == "And".Length && string.CompareOrdinal(config, num4, "And", 0, num5) == 0;
		bool flag2 = num5 == "Or".Length && string.CompareOrdinal(config, num4, "Or", 0, num5) == 0;
		if (!flag && !flag2)
		{
			return;
		}
		if (!m_ConditionDataMap.TryGetValue(text, out var value2))
		{
			value2 = new VirtualStateConditionConfig();
			m_ConditionDataMap.set_Item(text, value2);
			m_ConditionalStatePriority.Add(text);
		}
		int num6 = num3 + 1;
		int num7 = 1;
		for (int i = num6; i < endIndex; i++)
		{
			if (config.get_Chars(i) == c)
			{
				num7++;
			}
		}
		List<int> list = new List<int>(num7);
		ParseConditionParams(config, num6, endIndex, c, list, worldMapId, startIndex, endIndex);
		if (flag)
		{
			VirtualStateConditionConfig virtualStateConditionConfig = value2;
			if (virtualStateConditionConfig.andConditions == null)
			{
				virtualStateConditionConfig.andConditions = new List<List<int>>();
			}
			value2.andConditions.Add(list);
		}
		else
		{
			VirtualStateConditionConfig virtualStateConditionConfig = value2;
			if (virtualStateConditionConfig.orConditions == null)
			{
				virtualStateConditionConfig.orConditions = new List<List<int>>();
			}
			value2.orConditions.Add(list);
		}
	}

	private void ParseConditionParams(string config, int startIndex, int endIndex, char separator, List<int> output, int worldMapId, int configStart, int configEnd)
	{
		int num = startIndex;
		for (int i = startIndex; i <= endIndex; i++)
		{
			if (i == endIndex || config.get_Chars(i) == separator)
			{
				if (TryParseInt(config, num, i, out var value))
				{
					output.Add(value);
				}
				else
				{
					MJLog.LogError("[WorldUnitVirtualStateComponent] 条件参数格式错误, WorldMapId: {0}, 配置: {1}, 参数: {2}", worldMapId, config.Substring(configStart, configEnd - configStart), config.Substring(num, i - num), ELogModule.WorldItem);
				}
				num = i + 1;
			}
		}
	}

	private static bool TryParseInt(string source, int startIndex, int endIndex, out int value)
	{
		value = 0;
		if (startIndex >= endIndex)
		{
			return false;
		}
		while (startIndex < endIndex && char.IsWhiteSpace(source.get_Chars(startIndex)))
		{
			startIndex++;
		}
		while (endIndex > startIndex && char.IsWhiteSpace(source.get_Chars(endIndex - 1)))
		{
			endIndex--;
		}
		if (startIndex >= endIndex)
		{
			return false;
		}
		int num = 1;
		switch (source.get_Chars(startIndex))
		{
		case '+':
			startIndex++;
			break;
		case '-':
			num = -1;
			startIndex++;
			break;
		}
		if (startIndex >= endIndex)
		{
			return false;
		}
		long num2 = 0L;
		for (int i = startIndex; i < endIndex; i++)
		{
			char c = source.get_Chars(i);
			if (c < '0' || c > '9')
			{
				return false;
			}
			num2 = num2 * 10 + (c - 48);
			if (num > 0 && num2 > int.MaxValue)
			{
				return false;
			}
			if (num < 0 && -num2 < int.MinValue)
			{
				return false;
			}
		}
		value = (int)((num > 0) ? num2 : (-num2));
		return true;
	}

	private void LogConditionStateConfigFormatError(int worldMapId, string config, int startIndex, int endIndex)
	{
		MJLog.LogError("[WorldUnitVirtualStateComponent] 条件状态配置格式错误, WorldMapId: {0}, 配置: {1}", worldMapId, config.Substring(startIndex, endIndex - startIndex), ELogModule.WorldItem);
	}

	private void CheckTaskRelatedListeners()
	{
		bool flag = false;
		foreach (VirtualStateConditionConfig value in m_ConditionDataMap.Values)
		{
			if (value.andConditions != null)
			{
				for (int i = 0; i < value.andConditions.Count; i++)
				{
					int num = value.andConditions.get_Item(i).get_Item(0);
					if (num == 2007 || num == 12045)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				break;
			}
			if (value.orConditions == null)
			{
				continue;
			}
			for (int j = 0; j < value.orConditions.Count; j++)
			{
				int num2 = value.orConditions.get_Item(j).get_Item(0);
				if (num2 == 2007 || num2 == 12045)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
		}
	}

	private void RemoveTaskRelatedListeners()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
	}

	private void OnTaskDataChanged(ETaskEvent id, VarList args)
	{
		bool flag = TryGetConditionalInitState(out var stateName);
		if (!string.Equals(m_LastConditionalState, stateName, StringComparison.Ordinal))
		{
			m_LastConditionalState = stateName;
			if (flag)
			{
				SetVirtualState(stateName);
			}
		}
	}
}
