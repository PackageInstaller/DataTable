using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeStateMachine : RuntimeState
{
	internal List<RuntimeTransition> m_entryTransitions = new List<RuntimeTransition>(5);

	private bool m_hasEntrySoloTransition;

	private int m_entryTransitionsCount;

	private StateMachine m_stateMachine;

	private PlayableDataCenter m_blackBoard;

	public override string stateName { get; }

	internal List<RuntimeTransition> entryTransitions => m_entryTransitions;

	internal bool hasEntrySoloTransition => m_hasEntrySoloTransition;

	internal int entryTransitionsCount => m_entryTransitionsCount;

	internal StateMachine stateMachine => m_stateMachine;

	public static RuntimeStateMachine New(StateMachine stateMachine, RuntimeAnimatorControllerLayer controllerLayer, PlayableDataCenter blackBoard)
	{
		RuntimeStateMachine runtimeStateMachine = ClassManager.Get<RuntimeStateMachine>();
		try
		{
			runtimeStateMachine.Initialize(stateMachine, controllerLayer, blackBoard);
			return runtimeStateMachine;
		}
		catch (Exception)
		{
			ClassManager.Free(runtimeStateMachine);
			throw;
		}
	}

	public void Initialize(StateMachine stateMachine, RuntimeAnimatorControllerLayer layer, PlayableDataCenter blackBoard)
	{
		m_controllerLayer = layer;
		m_stateMachine = stateMachine;
		m_blackBoard = blackBoard;
		int count = m_stateMachine.states.Count;
		for (int i = 0; i < count; i++)
		{
			RuntimeStateMotion item = RuntimeStateMotion.New(m_stateMachine.states.get_Item(i), m_controllerLayer, blackBoard);
			m_controllerLayer.states.Add(item);
		}
		int count2 = m_stateMachine.subStateMachines.Count;
		for (int j = 0; j < count2; j++)
		{
			RuntimeStateMachine item2 = New(m_stateMachine.subStateMachines.get_Item(j), m_controllerLayer, blackBoard);
			m_controllerLayer.stateMachines.Add(item2);
		}
		if (m_stateMachine.transitions != null)
		{
			m_transitionsCount = m_stateMachine.transitions.Count;
			m_hasSoloTransition = false;
			for (int k = 0; k < m_transitionsCount; k++)
			{
				m_hasSoloTransition |= m_stateMachine.transitions.get_Item(k).solo;
				RuntimeTransition runtimeTransition = RuntimeTransition.New(m_stateMachine.transitions.get_Item(k), blackBoard, layer);
				runtimeTransition.SetActive(objIndex, isActive: true);
				m_transitions.Add(runtimeTransition);
			}
		}
		m_hasEntrySoloTransition = false;
		m_entryTransitionsCount = m_stateMachine.entryStateTransitions.Count;
		for (int l = 0; l < m_entryTransitionsCount; l++)
		{
			m_hasEntrySoloTransition |= m_stateMachine.entryStateTransitions.get_Item(l).solo;
			RuntimeTransition runtimeTransition2 = RuntimeTransition.New(m_stateMachine.entryStateTransitions.get_Item(l), blackBoard, layer);
			runtimeTransition2.SetActive(objIndex, isActive: true);
			m_entryTransitions.Add(runtimeTransition2);
		}
	}

	public bool CanToEntryDestinationState(ref string destName)
	{
		for (int i = 0; i < m_entryTransitionsCount; i++)
		{
			RuntimeTransition runtimeTransition = m_entryTransitions.get_Item(i);
			if (runtimeTransition.CanToDestinationState(m_hasEntrySoloTransition))
			{
				if (!runtimeTransition.isStateMachine)
				{
					destName = runtimeTransition.destinationState.stateName;
					return true;
				}
				if (m_controllerLayer.GetStateMachine(runtimeTransition.destinationStateMachine).CanToEntryDestinationState(ref destName))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CanToDestinationState(ref string destName)
	{
		if (m_blackBoard.lockState)
		{
			return false;
		}
		for (int i = 0; i < m_transitionsCount; i++)
		{
			RuntimeTransition runtimeTransition = m_transitions.get_Item(i);
			if (!runtimeTransition.CanToDestinationState(m_hasEntrySoloTransition))
			{
				continue;
			}
			if (runtimeTransition.isStateMachine)
			{
				RuntimeStateMachine runtimeStateMachine = m_controllerLayer.GetStateMachine(runtimeTransition.destinationStateMachine);
				if (runtimeTransition.type == TransitionType.Exit)
				{
					if (runtimeStateMachine.CanToDestinationState(ref destName))
					{
						return true;
					}
				}
				else if (runtimeStateMachine.CanToEntryDestinationState(ref destName))
				{
					return true;
				}
				continue;
			}
			destName = runtimeTransition.destinationState.stateName;
			return true;
		}
		return false;
	}

	public void ExitStartReady()
	{
		for (int i = 0; i < m_transitions.Count; i++)
		{
			m_transitions.get_Item(i).StartReady();
		}
	}

	public void ExitStopReady()
	{
		for (int i = 0; i < m_transitions.Count; i++)
		{
			m_transitions.get_Item(i).StopReady();
		}
	}

	public override void StartReady()
	{
		for (int i = 0; i < m_entryTransitions.Count; i++)
		{
			m_entryTransitions.get_Item(i).StartReady();
		}
	}

	public override void StopReady()
	{
		for (int i = 0; i < m_entryTransitions.Count; i++)
		{
			m_entryTransitions.get_Item(i).StopReady();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		for (int i = 0; i < m_entryTransitionsCount; i++)
		{
			ClassManager.Free(m_entryTransitions.get_Item(i));
		}
		m_entryTransitionsCount = 0;
		m_entryTransitions.Clear();
		m_blackBoard = null;
		m_controllerLayer = null;
		m_stateMachine = null;
	}
}
