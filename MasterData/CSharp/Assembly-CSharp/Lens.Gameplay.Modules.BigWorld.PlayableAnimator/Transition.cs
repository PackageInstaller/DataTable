using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class Transition
{
	public bool isExit;

	[SerializeReference]
	public State destinationState;

	[SerializeReference]
	public StateMachine destinationStateMachine;

	public TransitionType type;

	public bool solo;

	public bool mute;

	public bool hasExitTime = true;

	public bool hasFixedDuration = true;

	public float offset;

	public float duration = 0.25f;

	public float exitTime = 0.9f;

	public TransitionInterruptionSource interruptionSource;

	public bool orderedInterruption = true;

	public List<Condition> conditions = new List<Condition>();

	public Condition AddCondition()
	{
		Condition condition = new Condition();
		conditions.Add(condition);
		return condition;
	}

	public void RemoveCondition(Condition condition)
	{
		conditions.Remove(condition);
	}

	public Transition CopyData()
	{
		Transition transition = new Transition();
		CopyTo(transition);
		return transition;
	}

	public void CopyTo(Transition transition)
	{
		transition.isExit = isExit;
		transition.destinationState = destinationState;
		transition.destinationStateMachine = destinationStateMachine;
		transition.type = type;
		transition.solo = solo;
		transition.mute = mute;
		transition.hasExitTime = hasExitTime;
		transition.hasFixedDuration = hasFixedDuration;
		transition.offset = offset;
		transition.duration = duration;
		transition.exitTime = exitTime;
		transition.interruptionSource = interruptionSource;
		transition.orderedInterruption = orderedInterruption;
		for (int i = 0; i < conditions.Count; i++)
		{
			transition.conditions.get_Item(i).CopyTo(conditions.get_Item(i));
		}
	}

	public void PasteData(UnityEngine.Object controller)
	{
	}
}
