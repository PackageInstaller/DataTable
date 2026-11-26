using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World;

public class WorldUnitGroupSwitchGroupInfo : IClass
{
	private struct WorldMapTargetInfo
	{
		public bool IsAnd;

		public bool LockAllSwitchAfterOn;

		public EWorldUnitSwitchGroupState State;

		public WorldUnitSwitchTargetConfig Config;

		public ulong WorldUnitId;

		public WorldUnitSwitchGroupTargetComponent Component;
	}

	private string m_SwitchGroupName = string.Empty;

	private readonly Dictionary<int, bool> m_SwitchInfos = new Dictionary<int, bool>(1);

	private readonly List<int> m_SwitchWorldMapIds = new List<int>(1);

	private readonly HashSet<int> m_PendingResetSwitchWorldMapIds = new HashSet<int>(1);

	private readonly HashSet<int> m_InitializedSwitchWorldMapIds = new HashSet<int>(1);

	private readonly Dictionary<int, WorldMapTargetInfo> m_WorldMapTargets = new Dictionary<int, WorldMapTargetInfo>(1);

	private readonly List<int> m_WorldMapTargetIds = new List<int>(1);

	private readonly Dictionary<ulong, int> m_WorldMapIdByTargetWorldUnitId = new Dictionary<ulong, int>(1);

	private bool m_IsAllSwitchLocked;

	private bool m_IsRegistrationCompleted;

	private bool m_IsResetting;

	private bool m_IsAllMembersNetSync;

	private HashSet<int> m_NonNetSyncMemberIds;

	public bool IsServerDriven => m_IsAllMembersNetSync;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(string switchGroupName)
	{
		m_SwitchGroupName = switchGroupName;
	}

	public void SetMemberNetSync(int worldMapId, bool needNetSync)
	{
		if (worldMapId <= 0)
		{
			return;
		}
		if (!needNetSync)
		{
			if (m_NonNetSyncMemberIds == null)
			{
				m_NonNetSyncMemberIds = new HashSet<int>();
			}
			m_NonNetSyncMemberIds.Add(worldMapId);
		}
		else
		{
			m_NonNetSyncMemberIds?.Remove(worldMapId);
		}
		m_IsAllMembersNetSync = m_NonNetSyncMemberIds == null || m_NonNetSyncMemberIds.Count == 0;
	}

	public void RegsiterSwitch(int worldMapId, bool isOn = false)
	{
		if (worldMapId > 0 && !m_SwitchInfos.ContainsKey(worldMapId))
		{
			m_SwitchInfos.Add(worldMapId, isOn);
			m_SwitchWorldMapIds.Add(worldMapId);
			if (m_IsRegistrationCompleted)
			{
				RefreshSwitchTargets(EWorldUnitSwitchGroupApplyReason.InitialResolve);
			}
		}
	}

	public void RegisterSwitchTargetWorldMapId(int worldMapId, WorldUnitSwitchTargetConfig config)
	{
		if (worldMapId > 0 && !m_WorldMapTargets.ContainsKey(worldMapId))
		{
			m_WorldMapTargets.Add(worldMapId, new WorldMapTargetInfo
			{
				IsAnd = config.IsAnd,
				LockAllSwitchAfterOn = config.LockAllSwitchAfterOn,
				State = EWorldUnitSwitchGroupState.Unknown,
				Config = config
			});
			m_WorldMapTargetIds.Add(worldMapId);
			if (m_IsRegistrationCompleted)
			{
				RefreshSwitchTargets(EWorldUnitSwitchGroupApplyReason.InitialResolve);
			}
		}
	}

	public void RegisterSwitchComponent(WorldUnitSwitchGroupSwitchComponent component)
	{
		if (component != null)
		{
			component.SetLockedByTarget(m_SwitchGroupName, m_IsAllSwitchLocked);
			if (m_PendingResetSwitchWorldMapIds.Contains(component.WorldMapId) && component.ResetVirtualStateToOff())
			{
				m_PendingResetSwitchWorldMapIds.Remove(component.WorldMapId);
			}
		}
	}

	public bool RegisterSwitchTarget(int worldMapId, ulong worldUnitId, WorldUnitSwitchGroupTargetComponent component)
	{
		if (worldMapId <= 0 || worldUnitId == 0L || component == null)
		{
			return false;
		}
		if (!m_WorldMapTargets.TryGetValue(worldMapId, out var value))
		{
			return false;
		}
		if (m_WorldMapIdByTargetWorldUnitId.TryGetValue(worldUnitId, out var value2) && value2 != worldMapId && m_WorldMapTargets.TryGetValue(value2, out var value3))
		{
			value3.WorldUnitId = 0uL;
			value3.Component = null;
			m_WorldMapTargets.set_Item(value2, value3);
		}
		if (value.WorldUnitId != 0L && value.WorldUnitId != worldUnitId)
		{
			m_WorldMapIdByTargetWorldUnitId.Remove(value.WorldUnitId);
		}
		value.WorldUnitId = worldUnitId;
		value.Component = component;
		m_WorldMapTargets.set_Item(worldMapId, value);
		m_WorldMapIdByTargetWorldUnitId.set_Item(worldUnitId, worldMapId);
		component.Init(value.Config);
		component.SetSwitchState(value.State, EWorldUnitSwitchGroupApplyReason.TargetRegistered);
		return true;
	}

	public void DeregisterSwitchTarget(ulong worldUnitId)
	{
		if (worldUnitId != 0L && m_WorldMapIdByTargetWorldUnitId.Remove(worldUnitId, out var value) && m_WorldMapTargets.TryGetValue(value, out var value2))
		{
			value2.WorldUnitId = 0uL;
			value2.Component = null;
			m_WorldMapTargets.set_Item(value, value2);
		}
	}

	public void OnAllUnitGroupRegistered()
	{
		m_IsRegistrationCompleted = true;
		RefreshSwitchTargets(EWorldUnitSwitchGroupApplyReason.InitialResolve);
	}

	public bool TryInitializeSwitchState(int worldMapId, bool isOn)
	{
		if (worldMapId <= 0 || !m_SwitchInfos.ContainsKey(worldMapId) || m_InitializedSwitchWorldMapIds.Contains(worldMapId))
		{
			return false;
		}
		m_SwitchInfos.set_Item(worldMapId, isOn);
		m_InitializedSwitchWorldMapIds.Add(worldMapId);
		if (m_IsRegistrationCompleted && AreAllSwitchStatesInitialized())
		{
			RefreshSwitchTargets(EWorldUnitSwitchGroupApplyReason.InitialResolve);
		}
		return true;
	}

	public void SetSwtichState(int worldMapId, bool isOn)
	{
		if (worldMapId > 0 && m_SwitchInfos.ContainsKey(worldMapId) && !TryInitializeSwitchState(worldMapId, isOn))
		{
			bool flag = m_SwitchInfos.get_Item(worldMapId);
			m_SwitchInfos.set_Item(worldMapId, isOn);
			if (m_IsRegistrationCompleted && flag != isOn)
			{
				RefreshSwitchTargets(EWorldUnitSwitchGroupApplyReason.SwitchChanged);
			}
		}
	}

	public void SetLockAllSwitchAfterOn(bool isLocked)
	{
		if (m_IsAllSwitchLocked == isLocked)
		{
			return;
		}
		m_IsAllSwitchLocked = isLocked;
		foreach (int key in m_SwitchInfos.Keys)
		{
			AzurWorld.WorldMapMgr.GetWorldMapUnit(key)?.GetComponent<WorldUnitSwitchGroupSwitchComponent>()?.SetLockedByTarget(m_SwitchGroupName, isLocked);
		}
	}

	public void ResetSwitchGroup()
	{
		if (m_IsResetting)
		{
			return;
		}
		m_IsResetting = true;
		try
		{
			SetLockAllSwitchAfterOn(isLocked: false);
			for (int i = 0; i < m_SwitchWorldMapIds.Count; i++)
			{
				int num = m_SwitchWorldMapIds.get_Item(i);
				m_SwitchInfos.set_Item(num, false);
				m_InitializedSwitchWorldMapIds.Add(num);
			}
			if (m_IsRegistrationCompleted)
			{
				RefreshSwitchTargets(EWorldUnitSwitchGroupApplyReason.SwitchChanged);
			}
			for (int j = 0; j < m_SwitchWorldMapIds.Count; j++)
			{
				int num2 = m_SwitchWorldMapIds.get_Item(j);
				WorldUnitSwitchGroupSwitchComponent worldUnitSwitchGroupSwitchComponent = AzurWorld.WorldMapMgr.GetWorldMapUnit(num2)?.GetComponent<WorldUnitSwitchGroupSwitchComponent>();
				if (worldUnitSwitchGroupSwitchComponent == null || !worldUnitSwitchGroupSwitchComponent.ResetVirtualStateToOff())
				{
					m_PendingResetSwitchWorldMapIds.Add(num2);
				}
				else
				{
					m_PendingResetSwitchWorldMapIds.Remove(num2);
				}
			}
		}
		finally
		{
			m_IsResetting = false;
		}
	}

	private void RefreshSwitchTargets(EWorldUnitSwitchGroupApplyReason reason)
	{
		for (int i = 0; i < m_WorldMapTargetIds.Count; i++)
		{
			int key = m_WorldMapTargetIds.get_Item(i);
			WorldMapTargetInfo value = m_WorldMapTargets.get_Item(key);
			EWorldUnitSwitchGroupState eWorldUnitSwitchGroupState = ResolveTargetState(value.IsAnd);
			bool flag = value.State != eWorldUnitSwitchGroupState;
			value.State = eWorldUnitSwitchGroupState;
			m_WorldMapTargets.set_Item(key, value);
			if (m_IsAllMembersNetSync)
			{
				if (eWorldUnitSwitchGroupState == EWorldUnitSwitchGroupState.On && value.LockAllSwitchAfterOn && !m_IsAllSwitchLocked)
				{
					SetLockAllSwitchAfterOn(isLocked: true);
				}
				continue;
			}
			if (flag && eWorldUnitSwitchGroupState != EWorldUnitSwitchGroupState.Unknown && value.Component != null)
			{
				value.Component.SetSwitchState(eWorldUnitSwitchGroupState, reason);
			}
			if (eWorldUnitSwitchGroupState == EWorldUnitSwitchGroupState.On && value.LockAllSwitchAfterOn && !m_IsAllSwitchLocked)
			{
				SetLockAllSwitchAfterOn(isLocked: true);
			}
		}
	}

	private EWorldUnitSwitchGroupState ResolveTargetState(bool isAnd)
	{
		if (m_SwitchInfos.Count == 0 || !AreAllSwitchStatesInitialized())
		{
			return EWorldUnitSwitchGroupState.Unknown;
		}
		if (!(isAnd ? IsAllSwitchOn() : IsAnySwitchOn()))
		{
			return EWorldUnitSwitchGroupState.Off;
		}
		return EWorldUnitSwitchGroupState.On;
	}

	public bool IsAllSwitchOn()
	{
		foreach (KeyValuePair<int, bool> switchInfo in m_SwitchInfos)
		{
			if (!switchInfo.Value)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsAnySwitchOn()
	{
		foreach (KeyValuePair<int, bool> switchInfo in m_SwitchInfos)
		{
			if (switchInfo.Value)
			{
				return true;
			}
		}
		return false;
	}

	private bool AreAllSwitchStatesInitialized()
	{
		return m_InitializedSwitchWorldMapIds.Count >= m_SwitchInfos.Count;
	}

	public void OnReset()
	{
		m_SwitchGroupName = string.Empty;
		m_SwitchInfos.Clear();
		m_SwitchWorldMapIds.Clear();
		m_PendingResetSwitchWorldMapIds.Clear();
		m_InitializedSwitchWorldMapIds.Clear();
		m_WorldMapTargets.Clear();
		m_WorldMapTargetIds.Clear();
		m_WorldMapIdByTargetWorldUnitId.Clear();
		m_IsAllSwitchLocked = false;
		m_IsRegistrationCompleted = false;
		m_IsResetting = false;
		m_IsAllMembersNetSync = false;
		m_NonNetSyncMemberIds?.Clear();
	}
}
