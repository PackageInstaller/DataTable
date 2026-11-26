using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class AnimatorControllerLayer
{
	public string layerName;

	public float defaultSpeed = 1f;

	public float defaultWeight = 1f;

	public bool iKPass;

	public bool syncedLayerAffectsTiming;

	public int syncedLayerIndex = -1;

	public AvatarMask avatarMask;

	public AnimatorControllerLayerBlendingType blendingMode;

	[SerializeReference]
	public StateMachine stateMachine;

	public List<StateMotionPair> overrideMotions = new List<StateMotionPair>();

	public Motion GetOverrideMotion(State state)
	{
		int count = overrideMotions.Count;
		for (int i = 0; i < count; i++)
		{
			if (state == overrideMotions.get_Item(i).state)
			{
				return overrideMotions.get_Item(i).motion;
			}
		}
		return null;
	}

	public void DeleteOverrideMotion(State state)
	{
		for (int num = overrideMotions.Count - 1; num >= 0; num--)
		{
			StateMotionPair stateMotionPair = overrideMotions.get_Item(num);
			if (state == overrideMotions.get_Item(num).state)
			{
				if (stateMotionPair.motion is BlendTree blendTree)
				{
					blendTree.RemoveMotions();
				}
				overrideMotions.RemoveAt(num);
			}
		}
	}

	public void SetOverrideMotion(State state, Motion motion)
	{
		for (int num = overrideMotions.Count - 1; num >= 0; num--)
		{
			StateMotionPair stateMotionPair = overrideMotions.get_Item(num);
			if (state == stateMotionPair.state)
			{
				if (stateMotionPair.motion == motion)
				{
					return;
				}
				if (stateMotionPair.motion is BlendTree blendTree)
				{
					blendTree.RemoveMotions();
				}
				overrideMotions.RemoveAt(num);
			}
		}
		overrideMotions.Add(new StateMotionPair
		{
			state = state,
			motion = motion
		});
		if (motion is BlendTree blendTree2)
		{
			AddBlendTree(blendTree2);
		}
	}

	public void AddBlendTree(BlendTree blendTree)
	{
	}

	public void AddBaseStateMachine()
	{
		stateMachine = new StateMachine();
		stateMachine.stateMachineName = layerName;
		stateMachine.parentPosition = new Vector2(500f, 200f);
		stateMachine.anyStatePosition = new Vector2(50f, 200f);
		stateMachine.entryStatePosition = new Vector2(50f, 400f);
		stateMachine.exitStatePosition = new Vector2(500f, 400f);
		stateMachine.transitions = new List<Transition>();
		stateMachine.transitions = new List<Transition>();
		stateMachine.anyStateTransitions = new List<Transition>();
		stateMachine.entryStateTransitions = new List<Transition>();
		stateMachine.states = new List<State>();
		stateMachine.subStateMachines = new List<StateMachine>();
	}

	public bool TryGetState(string stateName, out State outState)
	{
		return stateMachine.TryGetState(stateName, out outState);
	}

	public bool TryGetClipMotion(string stateName, out ClipMotion outClipMotion)
	{
		if (!stateMachine.TryGetState(stateName, out var outState))
		{
			for (int num = overrideMotions.Count - 1; num >= 0; num--)
			{
				if (overrideMotions.get_Item(num).state.stateName == stateName && overrideMotions.get_Item(num).motion is ClipMotion clipMotion)
				{
					outClipMotion = clipMotion;
					return true;
				}
			}
		}
		else if (outState.motion is ClipMotion clipMotion2)
		{
			outClipMotion = clipMotion2;
			return true;
		}
		outClipMotion = null;
		return false;
	}

	public bool TryGetStateMachine(string stateName, out StateMachine outStateMachine)
	{
		return stateMachine.TryGetStateMachine(stateName, out outStateMachine);
	}
}
