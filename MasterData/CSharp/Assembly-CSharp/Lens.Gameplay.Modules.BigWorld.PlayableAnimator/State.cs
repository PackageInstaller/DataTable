using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class State : ITransition
{
	public int stateId;

	public string stateName = "";

	public Vector2 position = Vector2.zero;

	public StateModeType modeType;

	public float defaultSpeed = 1f;

	public string speedParameterName = "";

	public bool speedParameterActive;

	public string motionTimeParameterName = "";

	public bool motionTimeParameterActive;

	public bool footIK;

	public bool writeDefaultValues;

	[SerializeReference]
	public Motion motion;

	public List<Transition> transitions = new List<Transition>();

	public State(Vector2 position, string stateName)
	{
		this.position = position;
		this.stateName = stateName;
		transitions = new List<Transition>();
	}

	public State(Vector2 position, string stateName, float defaultSpeed, string speedParameterName, bool speedParameterActive, string motionTimeParameterName, bool motionTimeParameterActive, bool footIK, bool writeDefaultValues, List<Transition> transitions)
	{
		this.position = position;
		this.stateName = stateName;
		this.defaultSpeed = defaultSpeed;
		this.speedParameterName = speedParameterName;
		this.speedParameterActive = speedParameterActive;
		this.footIK = footIK;
		this.writeDefaultValues = writeDefaultValues;
		this.motionTimeParameterName = motionTimeParameterName;
		this.motionTimeParameterActive = motionTimeParameterActive;
		this.transitions = transitions ?? new List<Transition>();
	}

	public void AddMotion(Motion motion)
	{
		this.motion = motion;
	}

	public void AddClipMotion(ClipMotion clipMotion, bool isBlendTreeChild = false)
	{
		if (!isBlendTreeChild)
		{
			motion = clipMotion;
		}
	}

	public void RemoveMotion()
	{
		motion = null;
	}

	public void AddBlendTree(BlendTree blendTree, bool isBlendTreeChild = false)
	{
		if (!isBlendTreeChild)
		{
			motion = blendTree;
		}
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
		transition.conditions = new List<Condition>();
		transition.type = TransitionType.Standard;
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

	public State CopyData()
	{
		State state = new State(position, stateName, defaultSpeed, speedParameterName, speedParameterActive, motionTimeParameterName, motionTimeParameterActive, footIK, writeDefaultValues, new List<Transition>(transitions.Count));
		state.motion = motion;
		for (int i = 0; i < state.transitions.Count; i++)
		{
			state.transitions.set_Item(i, state.transitions.get_Item(i).CopyData());
		}
		return state;
	}

	public void PasteData(UnityEngine.Object controller)
	{
		for (int i = 0; i < transitions.Count; i++)
		{
			transitions.get_Item(i).PasteData(controller);
		}
	}
}
