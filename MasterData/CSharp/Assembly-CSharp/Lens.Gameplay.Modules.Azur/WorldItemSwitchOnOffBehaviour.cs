using System;
using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemSwitchOnOffBehaviour : WorldItemBehaviourBaseV2<WorldItemSwitchOnOffState>
{
	private bool m_TargetIsOn;

	private bool m_SwitchStateApplied;

	protected override void OnTick(float deltaTime)
	{
		if (!m_SwitchStateApplied)
		{
			TrySetSwitchState();
		}
	}

	protected override void OnPlay(WorldItemSwitchOnOffState state)
	{
		m_TargetIsOn = state.isOn;
		m_PassTime = 0f;
		m_SwitchStateApplied = false;
	}

	protected override void OnStop(string performName)
	{
	}

	public override void StopAll()
	{
		m_IsPlaying = false;
		m_CurrentPerformName = string.Empty;
		m_TargetIsOn = false;
		m_PassTime = 0f;
		m_SwitchStateApplied = false;
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
		if (TryGetPerform(performName, out var perform))
		{
			m_CurrentPerformName = perform.performanceName;
			m_TargetIsOn = perform.isOn;
			float num = ((perform.delay < 0f) ? 0f : perform.delay);
			m_PassTime = Mathf.Max(0f, normalizedTime) * num;
			if (!m_SwitchStateApplied && m_PassTime >= num)
			{
				TrySetSwitchState();
			}
		}
	}

	public override void Resume()
	{
		if (!string.IsNullOrEmpty(m_CurrentPerformName) && !m_SwitchStateApplied)
		{
			m_IsPlaying = true;
		}
	}

	public override void Pause()
	{
		m_IsPlaying = false;
	}

	public bool TryGetPerformIsOn(string performName, out bool isOn)
	{
		isOn = false;
		List<WorldItemSwitchOnOffState> performs = m_Performs;
		for (int i = 0; i < performs.Count; i++)
		{
			WorldItemSwitchOnOffState worldItemSwitchOnOffState = performs.get_Item(i);
			if (worldItemSwitchOnOffState != null && string.Equals(worldItemSwitchOnOffState.performanceName, performName, StringComparison.Ordinal))
			{
				isOn = worldItemSwitchOnOffState.isOn;
				return true;
			}
		}
		return false;
	}

	private void TrySetSwitchState()
	{
		if (!m_SwitchStateApplied)
		{
			m_SwitchStateApplied = true;
			m_IsPlaying = false;
			if ((bool)m_DataAggregate && m_DataAggregate.WorldUnitId != 0L)
			{
				AzurWorld.worldUnitMgr.GetWorldUnit(m_DataAggregate.WorldUnitId)?.GetComponent<WorldUnitSwitchGroupSwitchComponent>()?.SetSwitchState(m_TargetIsOn);
			}
		}
	}
}
