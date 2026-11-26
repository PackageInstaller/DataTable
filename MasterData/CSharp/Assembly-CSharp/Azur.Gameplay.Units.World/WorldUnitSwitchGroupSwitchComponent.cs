using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class WorldUnitSwitchGroupSwitchComponent : AzurUnitComponent, IWorldUnitInstanceLifeCycle
{
	private WorldUnit m_WorldUnit;

	private readonly HashSet<string> m_SwitchGroupNames = new HashSet<string>();

	private readonly HashSet<string> m_OneWaySwitchGroups = new HashSet<string>();

	private readonly HashSet<string> m_LockedByTargetGroups = new HashSet<string>();

	public bool IsOnlyCanSwitchOn
	{
		get
		{
			if (m_OneWaySwitchGroups.Count <= 0)
			{
				return m_LockedByTargetGroups.Count > 0;
			}
			return true;
		}
	}

	internal int WorldMapId => m_WorldUnit?.WorldMapId ?? 0;

	protected override void OnCreate()
	{
		m_WorldUnit = m_Target as WorldUnit;
	}

	protected override void OnDispose()
	{
		m_WorldUnit = null;
		m_SwitchGroupNames.Clear();
		m_OneWaySwitchGroups.Clear();
		m_LockedByTargetGroups.Clear();
	}

	public void Init(string switchGroupName, bool isOneWaySwitch = false)
	{
	}

	public void AddSwitchGroup(string switchGroupName, bool isOneWaySwitch = false)
	{
		m_SwitchGroupNames.Add(switchGroupName);
		if (isOneWaySwitch)
		{
			m_OneWaySwitchGroups.Add(switchGroupName);
		}
	}

	public void SetSwitchState(bool isOn)
	{
		if (m_WorldUnit == null)
		{
			return;
		}
		foreach (string switchGroupName in m_SwitchGroupNames)
		{
			if (!string.IsNullOrEmpty(switchGroupName) && !AzurWorld.WorldUnitGroupManager.TryInitializeSwitchState(switchGroupName, m_WorldUnit.WorldMapId, isOn) && (isOn || (!m_OneWaySwitchGroups.Contains(switchGroupName) && !m_LockedByTargetGroups.Contains(switchGroupName))))
			{
				AzurWorld.WorldUnitGroupManager.SetSwitchState(switchGroupName, m_WorldUnit.WorldMapId, isOn);
			}
		}
	}

	public void SetLockedByTarget(string switchGroupName, bool isLocked)
	{
		if (isLocked)
		{
			m_LockedByTargetGroups.Add(switchGroupName);
		}
		else
		{
			m_LockedByTargetGroups.Remove(switchGroupName);
		}
	}

	internal bool ResetVirtualStateToOff()
	{
		if (m_WorldUnit == null)
		{
			return false;
		}
		WorldUnitVirtualStateComponent component = m_WorldUnit.GetComponent<WorldUnitVirtualStateComponent>();
		if (component == null)
		{
			return false;
		}
		component.SetVirtualState("Off", forcePlay: true);
		return true;
	}

	public void OnInstanceCreated(IWorldInstance instance)
	{
		foreach (string switchGroupName in m_SwitchGroupNames)
		{
			AzurWorld.WorldUnitGroupManager.RegisterSwitchGroupSwitchComponent(switchGroupName, this);
		}
	}

	public void OnInstanceDestroy()
	{
	}
}
