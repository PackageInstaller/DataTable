using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class StateMachine : ITransition
{
	public string tag;

	public string stateMachineName;

	public Vector2 position;

	public Vector2 parentPosition;

	public Vector2 anyStatePosition;

	public Vector2 entryStatePosition;

	public Vector2 exitStatePosition;

	public List<Transition> transitions = new List<Transition>();

	public List<Transition> anyStateTransitions = new List<Transition>();

	public List<Transition> entryStateTransitions = new List<Transition>();

	[SerializeReference]
	public List<State> states = new List<State>();

	[SerializeReference]
	public List<StateMachine> subStateMachines = new List<StateMachine>();

	[SerializeReference]
	public State defaultState;

	public bool TryGetState(string stateName, out State outState)
	{
		for (int num = states.Count - 1; num >= 0; num--)
		{
			if (states.get_Item(num).stateName == stateName)
			{
				outState = states.get_Item(num);
				return true;
			}
		}
		for (int num2 = subStateMachines.Count - 1; num2 >= 0; num2--)
		{
			if (subStateMachines.get_Item(num2).TryGetState(stateName, out outState))
			{
				return true;
			}
		}
		outState = null;
		return false;
	}

	public bool TryGetStateMachine(string stateName, out StateMachine outStateMachine)
	{
		for (int num = subStateMachines.Count - 1; num >= 0; num--)
		{
			if (subStateMachines.get_Item(num).stateMachineName == stateName)
			{
				outStateMachine = subStateMachines.get_Item(num);
				return true;
			}
		}
		for (int num2 = subStateMachines.Count - 1; num2 >= 0; num2--)
		{
			if (subStateMachines.get_Item(num2).TryGetStateMachine(stateName, out outStateMachine))
			{
				return true;
			}
		}
		outStateMachine = null;
		return false;
	}

	public State AddState(string stateName, Vector2 position)
	{
		State state = new State(position, GetNewStateName(stateName));
		state.transitions = new List<Transition>();
		states.Add(state);
		if (states.Count == 1)
		{
			defaultState = state;
		}
		return state;
	}

	public StateMachine AddStateMachine(string stateMachineName, Vector2 position)
	{
		StateMachine stateMachine = new StateMachine();
		stateMachine.stateMachineName = GetNewStateMachineName(stateMachineName);
		stateMachine.position = position;
		stateMachine.parentPosition = new Vector2(500f, 200f);
		stateMachine.anyStatePosition = new Vector2(50f, 200f);
		stateMachine.entryStatePosition = new Vector2(50f, 400f);
		stateMachine.exitStatePosition = new Vector2(500f, 400f);
		stateMachine.transitions = new List<Transition>();
		subStateMachines.Add(stateMachine);
		return stateMachine;
	}

	public Transition AddTransition(object to)
	{
		Transition transition = new Transition();
		if (to is State destinationState)
		{
			transition.destinationState = destinationState;
		}
		else if (to is StateMachine destinationStateMachine)
		{
			transition.destinationStateMachine = destinationStateMachine;
		}
		transition.type = TransitionType.Standard;
		transition.conditions = new List<Condition>();
		transitions.Add(transition);
		return transition;
	}

	public Transition AddExitTransition(object to)
	{
		Transition transition = new Transition();
		transition.isExit = true;
		transition.type = TransitionType.Exit;
		transition.conditions = new List<Condition>();
		transition.destinationStateMachine = to as StateMachine;
		transitions.Add(transition);
		return transition;
	}

	public void RemoveTransition(Transition transition)
	{
		transitions.Remove(transition);
	}

	public void RemoveTransition(object to)
	{
		State toState = to as State;
		if (toState != null)
		{
			Transition transition = transitions.Find((Transition p) => p.destinationState == toState);
			RemoveTransition(transition);
			return;
		}
		StateMachine toStateMachine = to as StateMachine;
		if (toStateMachine != null)
		{
			Transition transition2 = transitions.Find((Transition p) => p.destinationStateMachine == toStateMachine);
			RemoveTransition(transition2);
		}
	}

	public void MoveTransition(Transition transition, int toIndex)
	{
		transitions.Remove(transition);
		transitions.Insert(toIndex, transition);
	}

	public Transition AddAnyStateTransition(object to)
	{
		Transition transition = new Transition();
		if (to is State destinationState)
		{
			transition.destinationState = destinationState;
		}
		else if (to is StateMachine destinationStateMachine)
		{
			transition.destinationStateMachine = destinationStateMachine;
		}
		transition.type = TransitionType.Any;
		transition.conditions = new List<Condition>();
		anyStateTransitions.Add(transition);
		return transition;
	}

	public Transition AddEntryStateTransition(object to)
	{
		Transition transition = new Transition();
		if (to is State destinationState)
		{
			transition.destinationState = destinationState;
		}
		else if (to is StateMachine destinationStateMachine)
		{
			transition.destinationStateMachine = destinationStateMachine;
		}
		transition.type = TransitionType.Entry;
		transition.conditions = new List<Condition>();
		entryStateTransitions.Add(transition);
		return transition;
	}

	public List<Transition> GetExitStateTransitions()
	{
		List<Transition> list = new List<Transition>();
		for (int i = 0; i < states.Count; i++)
		{
			for (int j = 0; j < states.get_Item(i).transitions.Count; j++)
			{
				if (states.get_Item(i).transitions.get_Item(j).isExit)
				{
					list.Add(states.get_Item(i).transitions.get_Item(j));
				}
			}
		}
		for (int k = 0; k < subStateMachines.Count; k++)
		{
			for (int l = 0; l < subStateMachines.get_Item(k).transitions.Count; l++)
			{
				if (subStateMachines.get_Item(k).transitions.get_Item(l).isExit)
				{
					list.Add(subStateMachines.get_Item(k).transitions.get_Item(l));
				}
			}
		}
		return list;
	}

	public void MoveAnyTransition(Transition transition, int toIndex)
	{
		transitions.Remove(transition);
		transitions.Insert(toIndex, transition);
	}

	public void MoveEntryTransition(Transition transition, int toIndex)
	{
		transitions.Remove(transition);
		transitions.Insert(toIndex, transition);
	}

	public void RemoveAnyStateTransition(Transition transition)
	{
		anyStateTransitions.Remove(transition);
	}

	public void RemoveEntryStateTransition(Transition transition)
	{
		entryStateTransitions.Remove(transition);
	}

	public void RemoveState(State state)
	{
		states.Remove(state);
	}

	public void RemoveStateMachine(StateMachine stateMachine)
	{
		subStateMachines.Remove(stateMachine);
	}

	public string GetNewStateName(string stateName)
	{
		if (states.Exists((State p) => p.stateName == stateName))
		{
			for (int num = 0; num < 1000; num++)
			{
				string newName = stateName + $" {num}";
				if (!states.Exists((State p) => p.stateName == newName))
				{
					return newName;
				}
			}
		}
		return stateName;
	}

	public string GetNewStateMachineName(string stateMachineName)
	{
		if (subStateMachines.Exists((StateMachine p) => p.stateMachineName == stateMachineName))
		{
			for (int num = 0; num < 1000; num++)
			{
				string newName = stateMachineName + $" {num}";
				if (!subStateMachines.Exists((StateMachine p) => p.stateMachineName == newName))
				{
					return newName;
				}
			}
		}
		return stateMachineName;
	}

	public StateMachine CopyData()
	{
		StateMachine stateMachine = new StateMachine();
		stateMachine.tag = tag;
		stateMachine.stateMachineName = stateMachineName;
		stateMachine.position = position;
		stateMachine.parentPosition = parentPosition;
		stateMachine.anyStatePosition = anyStatePosition;
		stateMachine.entryStatePosition = entryStatePosition;
		stateMachine.exitStatePosition = exitStatePosition;
		for (int i = 0; i < stateMachine.states.Count; i++)
		{
			stateMachine.states.set_Item(i, states.get_Item(i).CopyData());
		}
		for (int j = 0; j < stateMachine.subStateMachines.Count; j++)
		{
			stateMachine.subStateMachines.set_Item(j, subStateMachines.get_Item(j).CopyData());
		}
		for (int k = 0; k < stateMachine.transitions.Count; k++)
		{
			stateMachine.transitions.set_Item(k, stateMachine.transitions.get_Item(k).CopyData());
		}
		for (int l = 0; l < stateMachine.anyStateTransitions.Count; l++)
		{
			stateMachine.anyStateTransitions.set_Item(l, stateMachine.anyStateTransitions.get_Item(l).CopyData());
		}
		for (int m = 0; m < stateMachine.entryStateTransitions.Count; m++)
		{
			stateMachine.entryStateTransitions.set_Item(m, stateMachine.entryStateTransitions.get_Item(m).CopyData());
		}
		return stateMachine;
	}

	public void PasteData(UnityEngine.Object controller)
	{
		for (int i = 0; i < states.Count; i++)
		{
			states.get_Item(i).PasteData(controller);
		}
		for (int j = 0; j < subStateMachines.Count; j++)
		{
			subStateMachines.get_Item(j).PasteData(controller);
		}
		for (int k = 0; k < transitions.Count; k++)
		{
			transitions.get_Item(k).PasteData(controller);
		}
		for (int l = 0; l < anyStateTransitions.Count; l++)
		{
			anyStateTransitions.get_Item(l).PasteData(controller);
		}
		for (int m = 0; m < entryStateTransitions.Count; m++)
		{
			entryStateTransitions.get_Item(m).PasteData(controller);
		}
	}

	public StateMachine FindParent(State state)
	{
		for (int i = 0; i < states.Count; i++)
		{
			if (states.get_Item(i) == state)
			{
				return this;
			}
		}
		for (int j = 0; j < subStateMachines.Count; j++)
		{
			StateMachine stateMachine = subStateMachines.get_Item(j).FindParent(state);
			if (stateMachine != null)
			{
				return stateMachine;
			}
		}
		return null;
	}

	public StateMachine FindParent(StateMachine stateMachine)
	{
		for (int i = 0; i < subStateMachines.Count; i++)
		{
			if (subStateMachines.get_Item(i) == stateMachine)
			{
				return this;
			}
		}
		for (int j = 0; j < subStateMachines.Count; j++)
		{
			StateMachine stateMachine2 = subStateMachines.get_Item(j).FindParent(stateMachine);
			if (stateMachine2 != null)
			{
				return stateMachine2;
			}
		}
		return null;
	}

	public StateMachine FindParent(State state, ref List<StateMachine> findPath)
	{
		for (int i = 0; i < states.Count; i++)
		{
			if (states.get_Item(i) == state)
			{
				findPath.Add(this);
				return this;
			}
		}
		for (int j = 0; j < subStateMachines.Count; j++)
		{
			StateMachine stateMachine = subStateMachines.get_Item(j).FindParent(state, ref findPath);
			if (stateMachine != null)
			{
				findPath.Add(this);
				return stateMachine;
			}
		}
		return null;
	}

	public StateMachine FindParent(StateMachine stateMachine, ref List<StateMachine> findPath)
	{
		for (int i = 0; i < subStateMachines.Count; i++)
		{
			if (subStateMachines.get_Item(i) == stateMachine)
			{
				findPath.Add(this);
				return this;
			}
		}
		for (int j = 0; j < subStateMachines.Count; j++)
		{
			StateMachine stateMachine2 = subStateMachines.get_Item(j).FindParent(stateMachine, ref findPath);
			if (stateMachine2 != null)
			{
				findPath.Add(this);
				return stateMachine2;
			}
		}
		return null;
	}
}
