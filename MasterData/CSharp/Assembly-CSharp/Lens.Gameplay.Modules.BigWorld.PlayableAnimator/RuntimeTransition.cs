using System;
using System.Collections.Generic;
using Gameplay.Utility;
using Lens.Framework;
using Unity.Profiling;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeTransition : IClass
{
	private RuntimeAnimatorControllerLayer m_layer;

	private Transition m_transition;

	private int m_conditionsCount;

	private bool m_meetTheConditions;

	private List<RuntimeCondition> m_conditions;

	internal bool isStateMachine;

	internal Action m_updateConditionCallback;

	private static ProfilerMarker RuntimeTransition_Initialize = new ProfilerMarker("RuntimeTransition_Initialize");

	private static ProfilerMarker RuntimeTransition_UpdateCondition = new ProfilerMarker("RuntimeTransition_UpdateCondition");

	private static ProfilerMarker RuntimeTransition_m_conditions_isMeet = new ProfilerMarker("RuntimeTransition_m_conditions_isMeet");

	public Dictionary<uint, bool> usingActive = new Dictionary<uint, bool>();

	private static ProfilerMarker RuntimeTransition_SetActive = new ProfilerMarker("RuntimeTransition_SetActive");

	private bool m_isActive;

	private bool m_lastIsActive;

	private static ProfilerMarker RuntimeTransition_CanToDestinationState = new ProfilerMarker("RuntimeTransition_CanToDestinationState");

	private static ProfilerMarker RuntimeTransition_OnReset = new ProfilerMarker("RuntimeTransition_OnReset");

	public uint objIndex { get; set; }

	public int version { get; set; }

	internal TransitionType type => m_transition.type;

	public List<RuntimeCondition> conditions => m_conditions;

	internal bool solo => m_transition.solo;

	internal bool mute => m_transition.mute;

	internal bool hasExitTime => m_transition.hasExitTime;

	internal bool hasFixedDuration => m_transition.hasFixedDuration;

	internal float offset => m_transition.offset;

	internal float duration => m_transition.duration;

	internal float exitTime => m_transition.exitTime;

	internal TransitionInterruptionSource interruptionSource => m_transition.interruptionSource;

	internal bool orderedInterruption => m_transition.orderedInterruption;

	internal State destinationState => m_transition.destinationState;

	internal StateMachine destinationStateMachine => m_transition.destinationStateMachine;

	public static RuntimeTransition New(Transition transition, PlayableDataCenter blackBoard, RuntimeAnimatorControllerLayer layer)
	{
		RuntimeTransition runtimeTransition = ClassManager.Get<RuntimeTransition>();
		runtimeTransition.Initialize(transition, blackBoard, layer);
		return runtimeTransition;
	}

	public void Initialize(Transition transition, PlayableDataCenter blackBoard, RuntimeAnimatorControllerLayer layer)
	{
		using (new ProfilerScope(RuntimeTransition_Initialize))
		{
			if (transition == null)
			{
				return;
			}
			m_layer = layer;
			m_transition = transition;
			m_conditionsCount = transition.conditions.Count;
			if (m_updateConditionCallback == null)
			{
				m_updateConditionCallback = UpdateCondition;
			}
			isStateMachine = transition.destinationStateMachine != null;
			if (m_conditions == null)
			{
				m_conditions = new List<RuntimeCondition>(m_conditionsCount);
			}
			foreach (Condition condition in transition.conditions)
			{
				RuntimeCondition runtimeCondition = RuntimeCondition.New(condition, blackBoard);
				m_conditions.Add(runtimeCondition);
				runtimeCondition.conditionChanged = m_updateConditionCallback;
			}
			UpdateCondition();
		}
	}

	public void UpdateCondition()
	{
		using (new ProfilerScope(RuntimeTransition_UpdateCondition))
		{
			m_meetTheConditions = true;
			for (int i = 0; i < m_conditionsCount; i++)
			{
				using (new ProfilerScope(RuntimeTransition_m_conditions_isMeet))
				{
					if (!m_conditions.get_Item(i).isMeet)
					{
						m_meetTheConditions = false;
						break;
					}
				}
			}
		}
	}

	public void SetActive(uint userId, bool isActive)
	{
		usingActive.set_Item(userId, isActive);
		UpdateActive();
	}

	public void RemoveActive(uint userId)
	{
		if (usingActive.ContainsKey(userId))
		{
			usingActive.Remove(userId);
		}
		UpdateActive();
	}

	public void UpdateActive()
	{
		m_lastIsActive = m_isActive;
		m_isActive = false;
		foreach (KeyValuePair<uint, bool> item in usingActive)
		{
			if (item.Value)
			{
				m_isActive = true;
				break;
			}
		}
		if (m_lastIsActive == m_isActive)
		{
			return;
		}
		using (new ProfilerScope(RuntimeTransition_SetActive))
		{
			if (m_isActive)
			{
				m_meetTheConditions = true;
				for (int i = 0; i < m_conditionsCount; i++)
				{
					using (new ProfilerScope(RuntimeTransition_m_conditions_isMeet))
					{
						m_conditions.get_Item(i).SetActive(isActive: true);
						if (m_meetTheConditions && !m_conditions.get_Item(i).isMeet)
						{
							m_meetTheConditions = false;
						}
					}
				}
			}
			else
			{
				for (int j = 0; j < m_conditionsCount; j++)
				{
					m_conditions.get_Item(j).SetActive(isActive: false);
				}
			}
		}
	}

	public bool CanToDestinationState(bool onlySolo)
	{
		using (new ProfilerScope(RuntimeTransition_CanToDestinationState))
		{
			if (onlySolo && !m_transition.solo)
			{
				return false;
			}
			if (m_transition.mute)
			{
				return false;
			}
			return CheckConditions();
		}
	}

	private bool CheckConditions()
	{
		return m_meetTheConditions;
	}

	public void StartReady()
	{
		if (m_transition.type == TransitionType.Exit)
		{
			m_layer.GetStateMachine(m_transition.destinationStateMachine)?.ExitStartReady();
		}
		else if (m_transition.type == TransitionType.Standard)
		{
			if (m_transition.destinationState != null)
			{
				m_layer.GetState(m_transition.destinationState)?.StartReady();
			}
			if (m_transition.destinationStateMachine != null)
			{
				m_layer.GetStateMachine(m_transition.destinationStateMachine)?.StartReady();
			}
		}
	}

	public void StopReady()
	{
		if (m_transition.type == TransitionType.Exit)
		{
			m_layer.GetStateMachine(m_transition.destinationStateMachine)?.ExitStopReady();
		}
		else if (m_transition.type == TransitionType.Standard)
		{
			if (m_transition.destinationState != null)
			{
				m_layer.GetState(m_transition.destinationState)?.StopReady();
			}
			if (m_transition.destinationStateMachine != null)
			{
				m_layer.GetStateMachine(m_transition.destinationStateMachine)?.StopReady();
			}
		}
	}

	public bool IsForDestinationStateFade(string destStateName, out float fadeTime, out TransitionInterruptionSource interruptionSource)
	{
		if (_IsForDestinationStateFade(m_transition, destStateName))
		{
			fadeTime = m_transition.duration;
			interruptionSource = m_transition.interruptionSource;
			return true;
		}
		fadeTime = 0.25f;
		interruptionSource = TransitionInterruptionSource.None;
		return false;
	}

	private bool _IsForDestinationStateFade(Transition transition, string destinationStateName)
	{
		if (transition.type == TransitionType.Exit)
		{
			int count = transition.destinationStateMachine.transitions.Count;
			for (int i = 0; i < count; i++)
			{
				if (_IsForDestinationStateFade(transition.destinationStateMachine.transitions.get_Item(i), destinationStateName))
				{
					return true;
				}
			}
		}
		else if (transition.type == TransitionType.Standard)
		{
			if (transition.destinationState != null)
			{
				return transition.destinationState.stateName.Equals(destinationStateName, StringComparison.Ordinal);
			}
			if (transition.destinationStateMachine != null)
			{
				int count2 = transition.destinationStateMachine.entryStateTransitions.Count;
				for (int j = 0; j < count2; j++)
				{
					if (_IsForDestinationStateFade(transition.destinationStateMachine.entryStateTransitions.get_Item(j), destinationStateName))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void OnReset()
	{
		using (new ProfilerScope(RuntimeTransition_OnReset))
		{
			if (m_conditions != null)
			{
				for (int i = 0; i < m_conditionsCount; i++)
				{
					ClassManager.Free(m_conditions.get_Item(i));
				}
				m_conditions.Clear();
			}
			usingActive.Clear();
			m_lastIsActive = false;
			m_isActive = false;
			m_transition = null;
			m_layer = null;
			m_meetTheConditions = false;
			m_conditionsCount = 0;
		}
	}
}
