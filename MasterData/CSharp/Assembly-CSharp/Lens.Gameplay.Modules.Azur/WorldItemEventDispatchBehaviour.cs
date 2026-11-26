using System;
using System.Collections.Generic;
using Azur.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemEventDispatchBehaviour : WorldItemBehaviourBaseV2<WorldItemEventDispatchState>
{
	private EWorldUnitGroupEventType m_TargetEventType;

	private string m_TargetEventData = string.Empty;

	private bool m_Dispatched;

	protected override void OnTick(float deltaTime)
	{
		if (!m_Dispatched)
		{
			TryDispatchEvent();
		}
	}

	protected override void OnPlay(WorldItemEventDispatchState state)
	{
		m_TargetEventType = state.eventType;
		m_TargetEventData = state.eventData;
		m_PassTime = 0f;
		m_Dispatched = false;
	}

	public override void StopAll()
	{
		m_IsPlaying = false;
		m_CurrentPerformName = string.Empty;
		m_TargetEventData = string.Empty;
		m_PassTime = 0f;
		m_Dispatched = false;
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
		if (TryGetPerform(performName, out var perform))
		{
			m_CurrentPerformName = perform.performanceName;
			m_TargetEventType = perform.eventType;
			m_TargetEventData = perform.eventData;
			float num = ((perform.delay < 0f) ? 0f : perform.delay);
			m_PassTime = Mathf.Max(0f, normalizedTime) * num;
			if (!m_Dispatched && m_PassTime >= num)
			{
				TryDispatchEvent();
			}
		}
	}

	public override void Resume()
	{
		if (!string.IsNullOrEmpty(m_CurrentPerformName) && !m_Dispatched)
		{
			m_IsPlaying = true;
		}
	}

	public override void Pause()
	{
		m_IsPlaying = false;
	}

	private void TryDispatchEvent()
	{
		if (!m_Dispatched)
		{
			m_Dispatched = true;
			m_IsPlaying = false;
			if ((bool)m_DataAggregate && m_DataAggregate.WorldUnitId != 0L)
			{
				AzurWorld.WorldUnitGroupManager.TriggerEvent(m_DataAggregate.WorldUnitId, m_TargetEventType, m_TargetEventData);
			}
		}
	}

	public WorldItemEventDispatchState GetPerform(string performName)
	{
		List<WorldItemEventDispatchState> performs = m_Performs;
		for (int i = 0; i < performs.Count; i++)
		{
			WorldItemEventDispatchState worldItemEventDispatchState = performs.get_Item(i);
			if (worldItemEventDispatchState != null && string.Equals(worldItemEventDispatchState.performanceName, performName, StringComparison.Ordinal))
			{
				return worldItemEventDispatchState;
			}
		}
		return null;
	}

	public ModifyVirtualStateEventData GetEventData(string performName)
	{
		WorldItemEventDispatchState perform = GetPerform(performName);
		if (perform == null || perform.eventType != EWorldUnitGroupEventType.ModifyVirtualStateEvent)
		{
			return null;
		}
		ModifyVirtualStateEventData modifyVirtualStateEventData = new ModifyVirtualStateEventData();
		modifyVirtualStateEventData.FromEventData(perform.eventData);
		return modifyVirtualStateEventData;
	}
}
