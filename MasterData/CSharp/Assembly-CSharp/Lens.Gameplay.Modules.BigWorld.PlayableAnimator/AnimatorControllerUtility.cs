using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class AnimatorControllerUtility
{
	private static Dictionary<object, object> tempCopyDict = new Dictionary<object, object>();

	public static AnimatorControllerData LoadAllReferenceClip(AnimatorController controller)
	{
		AnimatorControllerData animatorControllerData = new AnimatorControllerData();
		animatorControllerData.animatorController = controller;
		animatorControllerData.useLoadTaskPool = false;
		animatorControllerData.CollectionLoadTask(null, syncLod0: true);
		foreach (ReferenceClipLoadTask value in animatorControllerData.loadTaskReferenceIdDict.Values)
		{
			value.LoadSync();
		}
		return animatorControllerData;
	}

	public static bool IsReachingThreshold(bool isLoop, float value, float prevValue, float interval, float threshold, ref float dValue)
	{
		if (!isLoop)
		{
			if (value - prevValue != 0f)
			{
				return value > threshold;
			}
			return false;
		}
		float num = value - prevValue;
		if (value > 10f * interval)
		{
			value %= interval;
			prevValue = value - num;
		}
		else
		{
			while (value > interval)
			{
				value -= interval;
				prevValue -= interval;
			}
		}
		if (prevValue < 0f)
		{
			value += interval;
		}
		dValue = value - threshold;
		if (dValue > interval)
		{
			dValue -= interval;
		}
		if (num != 0f)
		{
			if (!(prevValue + num >= threshold) || !(prevValue < threshold))
			{
				if (value >= threshold)
				{
					return value - num < threshold;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static double Clamp(double value, double min, double max)
	{
		if (value < min)
		{
			return min;
		}
		if (!(value > max))
		{
			return value;
		}
		return max;
	}

	public static AnimatorController CopyController(AnimatorController oldData)
	{
		tempCopyDict.Clear();
		AnimatorController animatorController = ScriptableObject.CreateInstance<AnimatorController>();
		animatorController.layers = new List<AnimatorControllerLayer>(oldData.layers.Count);
		animatorController.referenceClips = new List<ReferenceClip>(oldData.referenceClips.Count);
		animatorController.parameters = new List<BaseParameter>(oldData.parameters.Count);
		animatorController.animationStateDatas = new List<AnimatorController.AnimationStateData>(oldData.animationStateDatas.Count);
		foreach (ReferenceClip referenceClip in oldData.referenceClips)
		{
			animatorController.referenceClips.Add(new ReferenceClip
			{
				referenceId = referenceClip.referenceId,
				clipPaths = new List<string>(referenceClip.clipPaths),
				overrideTypeId = referenceClip.overrideTypeId
			});
		}
		foreach (AnimatorControllerLayer layer in oldData.layers)
		{
			animatorController.layers.Add(CopyAnimatorControllerLayer(layer));
		}
		animatorController.parameters = new List<BaseParameter>(oldData.parameters.Count);
		foreach (BaseParameter parameter in oldData.parameters)
		{
			animatorController.parameters.Add(parameter.DeepCopy());
		}
		animatorController.animationStateDatas = new List<AnimatorController.AnimationStateData>(oldData.animationStateDatas.Count);
		foreach (AnimatorController.AnimationStateData animationStateData in oldData.animationStateDatas)
		{
			animatorController.animationStateDatas.Add(animationStateData.DeepCopy());
		}
		ReplaceStateAndStateMachine(animatorController);
		tempCopyDict.Clear();
		return animatorController;
	}

	public static AnimatorControllerLayer CopyAnimatorControllerLayer(AnimatorControllerLayer oldData)
	{
		AnimatorControllerLayer animatorControllerLayer = new AnimatorControllerLayer();
		animatorControllerLayer.layerName = oldData.layerName;
		animatorControllerLayer.defaultSpeed = oldData.defaultSpeed;
		animatorControllerLayer.defaultWeight = oldData.defaultWeight;
		animatorControllerLayer.iKPass = oldData.iKPass;
		animatorControllerLayer.syncedLayerAffectsTiming = oldData.syncedLayerAffectsTiming;
		animatorControllerLayer.syncedLayerIndex = oldData.syncedLayerIndex;
		animatorControllerLayer.avatarMask = oldData.avatarMask;
		animatorControllerLayer.blendingMode = oldData.blendingMode;
		animatorControllerLayer.stateMachine = CopyStateMachine(oldData.stateMachine);
		animatorControllerLayer.overrideMotions = new List<StateMotionPair>(oldData.overrideMotions.Count);
		foreach (StateMotionPair overrideMotion in oldData.overrideMotions)
		{
			animatorControllerLayer.overrideMotions.Add(CopyOverrideStateMotion(overrideMotion));
		}
		return animatorControllerLayer;
	}

	public static StateMotionPair CopyOverrideStateMotion(StateMotionPair oldData)
	{
		return new StateMotionPair
		{
			state = oldData.state,
			motion = oldData.motion.DeepCopy()
		};
	}

	public static StateMachine CopyStateMachine(StateMachine oldData)
	{
		StateMachine stateMachine = new StateMachine();
		stateMachine.tag = oldData.tag;
		stateMachine.stateMachineName = oldData.stateMachineName;
		stateMachine.position = oldData.position;
		stateMachine.parentPosition = oldData.parentPosition;
		stateMachine.anyStatePosition = oldData.anyStatePosition;
		stateMachine.entryStatePosition = oldData.entryStatePosition;
		stateMachine.exitStatePosition = oldData.exitStatePosition;
		stateMachine.transitions = new List<Transition>(oldData.transitions.Count);
		foreach (Transition transition in oldData.transitions)
		{
			stateMachine.transitions.Add(CopyTransition(transition));
		}
		stateMachine.anyStateTransitions = new List<Transition>(oldData.anyStateTransitions.Count);
		foreach (Transition anyStateTransition in oldData.anyStateTransitions)
		{
			stateMachine.anyStateTransitions.Add(CopyTransition(anyStateTransition));
		}
		stateMachine.entryStateTransitions = new List<Transition>(oldData.entryStateTransitions.Count);
		foreach (Transition entryStateTransition in oldData.entryStateTransitions)
		{
			stateMachine.entryStateTransitions.Add(CopyTransition(entryStateTransition));
		}
		stateMachine.states = new List<State>(oldData.states.Count);
		foreach (State state in oldData.states)
		{
			stateMachine.states.Add(CopyState(state));
		}
		stateMachine.subStateMachines = new List<StateMachine>(oldData.subStateMachines.Count);
		foreach (StateMachine subStateMachine in oldData.subStateMachines)
		{
			stateMachine.subStateMachines.Add(CopyStateMachine(subStateMachine));
		}
		stateMachine.defaultState = oldData.defaultState;
		tempCopyDict.Add(oldData, stateMachine);
		return stateMachine;
	}

	public static State CopyState(State oldData)
	{
		State state = new State(oldData.position, oldData.stateName);
		state.defaultSpeed = oldData.defaultSpeed;
		state.speedParameterName = oldData.speedParameterName;
		state.speedParameterActive = oldData.speedParameterActive;
		state.motionTimeParameterName = oldData.motionTimeParameterName;
		state.motionTimeParameterActive = oldData.motionTimeParameterActive;
		state.footIK = oldData.footIK;
		state.writeDefaultValues = oldData.writeDefaultValues;
		if (oldData.motion != null)
		{
			state.motion = oldData.motion.DeepCopy();
		}
		state.transitions = new List<Transition>(oldData.transitions.Count);
		foreach (Transition transition in oldData.transitions)
		{
			state.transitions.Add(CopyTransition(transition));
		}
		tempCopyDict.Add(oldData, state);
		return state;
	}

	public static ClipMotion CopyClipMotion(ClipMotion oldData)
	{
		ClipMotion clipMotion = new ClipMotion();
		clipMotion.motionName = oldData.motionName;
		if (oldData.rootMotion != null)
		{
			clipMotion.rootMotion = oldData.rootMotion.DeepCopy();
		}
		clipMotion.clip = oldData.clip;
		clipMotion.m_length = oldData.m_length;
		clipMotion.m_isLooping = oldData.m_isLooping;
		clipMotion.hasReferenceClipGroup = oldData.hasReferenceClipGroup;
		clipMotion.referenceClipGroup = oldData.referenceClipGroup.DeepCopy();
		clipMotion.hasRootMotion = oldData.hasRootMotion;
		clipMotion.overrideClipMotions = new OverrideClipMotion[oldData.overrideClipMotions.Length];
		for (int i = 0; i < oldData.overrideClipMotions.Length; i++)
		{
			clipMotion.overrideClipMotions[i] = oldData.overrideClipMotions[i].DeepCopy();
		}
		return clipMotion;
	}

	public static Transition CopyTransition(Transition oldData)
	{
		Transition transition = new Transition();
		transition.isExit = oldData.isExit;
		if (oldData.destinationState != null)
		{
			transition.destinationState = oldData.destinationState;
		}
		if (oldData.destinationStateMachine != null)
		{
			transition.destinationStateMachine = oldData.destinationStateMachine;
		}
		transition.type = oldData.type;
		transition.solo = oldData.solo;
		transition.mute = oldData.mute;
		transition.hasExitTime = oldData.hasExitTime;
		transition.hasFixedDuration = oldData.hasFixedDuration;
		transition.offset = oldData.offset;
		transition.duration = oldData.duration;
		transition.exitTime = oldData.exitTime;
		transition.interruptionSource = oldData.interruptionSource;
		transition.orderedInterruption = oldData.orderedInterruption;
		transition.conditions = new List<Condition>(oldData.conditions.Count);
		foreach (Condition condition in oldData.conditions)
		{
			transition.conditions.Add(condition.DeepCopy());
		}
		return transition;
	}

	public static void ReplaceStateAndStateMachine(AnimatorController controller)
	{
		foreach (AnimatorControllerLayer layer in controller.layers)
		{
			ReplaceStateAndStateMachine(layer);
		}
	}

	public static void ReplaceStateAndStateMachine(AnimatorControllerLayer layer)
	{
		ReplaceStateAndStateMachine(layer.stateMachine);
		int count = layer.overrideMotions.Count;
		for (int i = 0; i < count; i++)
		{
			if (tempCopyDict.TryGetValue(layer.overrideMotions.get_Item(i).state, out var value))
			{
				StateMotionPair value2 = layer.overrideMotions.get_Item(i);
				value2.state = value as State;
				layer.overrideMotions.set_Item(i, value2);
			}
		}
	}

	public static void ReplaceStateAndStateMachine(StateMachine stateMachine)
	{
		foreach (State state in stateMachine.states)
		{
			ReplaceStateAndStateMachine(state);
		}
		foreach (StateMachine subStateMachine in stateMachine.subStateMachines)
		{
			ReplaceStateAndStateMachine(subStateMachine);
		}
		foreach (Transition transition in stateMachine.transitions)
		{
			ReplaceStateAndStateMachine(transition);
		}
		foreach (Transition anyStateTransition in stateMachine.anyStateTransitions)
		{
			ReplaceStateAndStateMachine(anyStateTransition);
		}
		foreach (Transition entryStateTransition in stateMachine.entryStateTransitions)
		{
			ReplaceStateAndStateMachine(entryStateTransition);
		}
		if (stateMachine.defaultState != null && tempCopyDict.TryGetValue(stateMachine.defaultState, out var value))
		{
			stateMachine.defaultState = value as State;
		}
	}

	public static void ReplaceStateAndStateMachine(State state)
	{
		foreach (Transition transition in state.transitions)
		{
			ReplaceStateAndStateMachine(transition);
		}
	}

	public static void ReplaceStateAndStateMachine(Transition transition)
	{
		object value2;
		if (transition.destinationState != null && tempCopyDict.TryGetValue(transition.destinationState, out var value))
		{
			transition.destinationState = value as State;
		}
		else if (transition.destinationStateMachine != null && tempCopyDict.TryGetValue(transition.destinationStateMachine, out value2))
		{
			transition.destinationStateMachine = value2 as StateMachine;
		}
	}

	public static void DestroyController(AnimatorController animatorController)
	{
	}

	public static void SaveRecordData(List<NewAnimatorRecordData> list, string folderPath)
	{
		string text = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");
		string text2 = "AnimatorRecord_" + text;
		string path = (string.IsNullOrEmpty(folderPath) ? Path.Combine(Application.dataPath, "../" + text2 + ".json") : (folderPath + "/" + text2 + ".json"));
		AnimatorRecordFile obj = new AnimatorRecordFile
		{
			records = list
		};
		File.WriteAllText(path, JsonUtility.ToJson(obj, prettyPrint: true));
	}

	public static void ParseRecordData(string filePath, List<NewAnimatorRecordData> list)
	{
		AnimatorRecordFile animatorRecordFile = JsonUtility.FromJson<AnimatorRecordFile>(File.ReadAllText(filePath));
		if (animatorRecordFile?.records != null)
		{
			list.AddRange(animatorRecordFile.records);
		}
	}
}
