using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using TaggedAlloc;
using Unity.Collections;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class PlayableDataCenter : IClass
{
	public struct ConditionKey(Condition condition) : IEquatable<ConditionKey>
	{
		public ConditionType mode = condition.mode;

		public string parameterName = condition.parameterName;

		public float threshold = condition.threshold;

		public bool Equals(ConditionKey other)
		{
			if (mode == other.mode && string.Equals(parameterName, other.parameterName, StringComparison.Ordinal))
			{
				return threshold.Equals(other.threshold);
			}
			return false;
		}

		public bool Equals(Condition condition)
		{
			if (mode == condition.mode && string.Equals(parameterName, condition.parameterName, StringComparison.Ordinal))
			{
				return threshold.Equals(condition.threshold);
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is ConditionKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine((int)mode, parameterName, threshold);
		}
	}

	internal Dictionary<int, bool> m_boolParameters;

	internal Dictionary<string, int> boolParameters;

	internal Dictionary<int, PlayableEventListHandler<bool>> m_boolParameterChangeHandler;

	internal Dictionary<int, float> m_floatParameters;

	internal Dictionary<string, int> floatParameters;

	internal Dictionary<int, PlayableEventListHandler<float>> m_floatParameterChangeHandler;

	private static ProfilerMarker PlayableAnimator_HasFloatParameter = new ProfilerMarker("PlayableAnimator_HasFloatParameter");

	private static ProfilerMarker PlayableAnimator_SefFloat_Changehandler = new ProfilerMarker("PlayableAnimator_SefFloat_Changehandler");

	internal Dictionary<int, int> m_intParameters;

	internal Dictionary<string, int> intParameters;

	internal Dictionary<int, PlayableEventListHandler<int>> m_intParameterChangeHandler;

	internal Dictionary<int, bool> m_triggerParameters;

	internal Dictionary<string, int> triggerParameters;

	internal Dictionary<int, PlayableEventListHandler<bool>> m_triggerParameterChangeHandler;

	internal Dictionary<PlayableEventType, List<IPlayableTransmit>> listeners;

	internal List<float> layerWeight;

	internal List<PlayableEventListHandler> layerWeightListaners;

	internal List<NewAnimatorRecordData> animatorRecordDatas;

	internal bool isOpenStackDebug;

	public Dictionary<Transition, RuntimeTransition> transitionsDict = new Dictionary<Transition, RuntimeTransition>();

	public Dictionary<State, IClass> statesDict = new Dictionary<State, IClass>();

	public Dictionary<StateMachine, IClass> stateMachineDict = new Dictionary<StateMachine, IClass>();

	internal bool useInertialization = true;

	internal string graphName;

	internal bool enable;

	internal PlayableGraph graph;

	internal AnimationPlayableOutput output;

	internal bool lockState;

	internal Animator animator;

	internal BiologyAvatar biologyData;

	internal int overrideTypeId;

	internal PlayableEventListHandler<int> overrideTypeChangeHandles = new PlayableEventListHandler<int>();

	internal bool hasRunBattle;

	internal bool hasWalkBattle;

	internal bool hasRunWorld;

	internal bool hasEngage;

	internal bool hasEngageF;

	internal bool hasEngageB;

	internal List<Transform> transforms = new List<Transform>();

	internal List<AvatarBlendShapeInfo> blendShapeInfos = new List<AvatarBlendShapeInfo>();

	internal List<SkinnedMeshRenderer> skinnedMeshRenderers = new List<SkinnedMeshRenderer>();

	internal NativeArray<TransformStreamHandle> transformHandles;

	internal PlayableEventListHandler changeHandles = new PlayableEventListHandler();

	internal AnimatorController defaultAnimatorController;

	public long controllerHash;

	public bool isBattle;

	internal List<RuntimeMontage> allRuntimeMotage = new List<RuntimeMontage>();

	public int frameCount;

	public List<NewAnimatorRecordData> GetRecordDatas => animatorRecordDatas;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public PlayableDataCenter()
	{
		intParameters = new Dictionary<string, int>();
		floatParameters = new Dictionary<string, int>();
		boolParameters = new Dictionary<string, int>();
		triggerParameters = new Dictionary<string, int>();
		m_intParameters = new Dictionary<int, int>();
		m_floatParameters = new Dictionary<int, float>();
		m_boolParameters = new Dictionary<int, bool>();
		m_triggerParameters = new Dictionary<int, bool>();
		m_intParameterChangeHandler = new Dictionary<int, PlayableEventListHandler<int>>();
		m_floatParameterChangeHandler = new Dictionary<int, PlayableEventListHandler<float>>();
		m_boolParameterChangeHandler = new Dictionary<int, PlayableEventListHandler<bool>>();
		m_triggerParameterChangeHandler = new Dictionary<int, PlayableEventListHandler<bool>>();
		listeners = new Dictionary<PlayableEventType, List<IPlayableTransmit>>();
		animatorRecordDatas = new List<NewAnimatorRecordData>();
		layerWeight = new List<float>();
		layerWeightListaners = new List<PlayableEventListHandler>();
	}

	public bool HasBoolParameter(string name)
	{
		return boolParameters.ContainsKey(name);
	}

	public bool HasBoolParameter(int nameHash)
	{
		return m_boolParameters.ContainsKey(nameHash);
	}

	public bool GetBool(string name)
	{
		if (boolParameters.TryGetValue(name, out var value))
		{
			return GetBool(value);
		}
		return false;
	}

	public bool GetBool(int nameHash)
	{
		if (m_boolParameters.TryGetValue(nameHash, out var value))
		{
			return value;
		}
		return false;
	}

	public int GetBoolNameHash(string name)
	{
		if (boolParameters.TryGetValue(name, out var value))
		{
			return value;
		}
		return -1;
	}

	public void SetBool(string name, bool value)
	{
		if (boolParameters.TryGetValue(name, out var value2))
		{
			if (m_boolParameters.get_Item(value2) != value)
			{
				m_boolParameterChangeHandler.get_Item(value2).Invoke(value);
			}
			m_boolParameters.set_Item(value2, value);
		}
	}

	public void SetBool(int nameHash, bool value)
	{
		if (m_boolParameters.TryGetValue(nameHash, out var value2))
		{
			if (value2 != value)
			{
				m_boolParameterChangeHandler.get_Item(nameHash).Invoke(value);
			}
			m_boolParameters.set_Item(nameHash, value);
		}
	}

	internal void SetBoolActiveListener(int nameHash, int index, bool isActive)
	{
		if (m_boolParameterChangeHandler.TryGetValue(nameHash, out var value))
		{
			value.SetActive(index, isActive);
		}
	}

	internal int AddBoolChangeListener(int nameHash, Action<bool> action)
	{
		if (m_boolParameterChangeHandler.TryGetValue(nameHash, out var value))
		{
			return value.Add(action);
		}
		return -1;
	}

	internal void RemoveBoolChangeListener(int nameHash, int index)
	{
		if (m_boolParameterChangeHandler.TryGetValue(nameHash, out var value))
		{
			value.Remove(index);
		}
	}

	public bool HasFloatParameter(string name)
	{
		return floatParameters.ContainsKey(name);
	}

	public bool HasFloatParameter(int nameHash)
	{
		using (new ProfilerScope(PlayableAnimator_HasFloatParameter))
		{
			return m_floatParameters.ContainsKey(nameHash);
		}
	}

	public float GetFloat(string name)
	{
		if (floatParameters.TryGetValue(name, out var value))
		{
			return GetFloat(value);
		}
		return 0f;
	}

	public int GetFloatNameHash(string name)
	{
		if (floatParameters.TryGetValue(name, out var value))
		{
			return value;
		}
		return -1;
	}

	public float GetFloat(int nameHash)
	{
		if (m_floatParameters.TryGetValue(nameHash, out var value))
		{
			return value;
		}
		return 0f;
	}

	public void SetFloat(string name, float value)
	{
		if (floatParameters.TryGetValue(name, out var value2))
		{
			if (!Mathf.Approximately(m_floatParameters.get_Item(value2), value))
			{
				m_floatParameterChangeHandler.get_Item(value2).Invoke(value);
			}
			m_floatParameters.set_Item(value2, value);
		}
	}

	public void SetFloat(int nameHash, float value)
	{
		using (new ProfilerScope(PlayableAnimator_SefFloat_Changehandler))
		{
			if (m_floatParameters.TryGetValue(nameHash, out var value2))
			{
				if (!Mathf.Approximately(value2, value))
				{
					m_floatParameterChangeHandler.get_Item(nameHash).Invoke(value);
				}
				m_floatParameters.set_Item(nameHash, value);
			}
		}
	}

	internal int AddFloatChangeListener(int nameHash, Action<float> action)
	{
		if (m_floatParameterChangeHandler.TryGetValue(nameHash, out var value))
		{
			return value.Add(action);
		}
		return -1;
	}

	internal void SetFloatActiveListener(int nameHash, int index, bool isActive)
	{
		if (m_floatParameterChangeHandler.TryGetValue(nameHash, out var value))
		{
			value.SetActive(index, isActive);
		}
	}

	internal void RemoveFloatChangeListener(int nameHash, int index)
	{
		if (m_floatParameterChangeHandler.TryGetValue(nameHash, out var value))
		{
			value.Remove(index);
		}
	}

	public bool HasIntegerParameter(string name)
	{
		return intParameters.ContainsKey(name);
	}

	public bool HasIntegerParameter(int nameHash)
	{
		return m_intParameters.ContainsKey(nameHash);
	}

	public int GetInteger(string name)
	{
		if (intParameters.TryGetValue(name, out var value))
		{
			return GetInteger(value);
		}
		return 0;
	}

	public int GetIntegerNameHash(string name)
	{
		if (intParameters.TryGetValue(name, out var value))
		{
			return value;
		}
		return -1;
	}

	public int GetInteger(int nameHash)
	{
		if (m_intParameters.TryGetValue(nameHash, out var value))
		{
			return value;
		}
		return 0;
	}

	public void SetInteger(string name, int value)
	{
		if (intParameters.TryGetValue(name, out var value2))
		{
			if (m_intParameters.get_Item(value2) != value)
			{
				m_intParameterChangeHandler.get_Item(value2).Invoke(value);
			}
			m_intParameters.set_Item(value2, value);
		}
	}

	public void SetInteger(int nameHash, int value)
	{
		if (m_intParameters.TryGetValue(nameHash, out var value2))
		{
			if (value2 != value)
			{
				m_intParameterChangeHandler.get_Item(nameHash).Invoke(value);
			}
			m_intParameters.set_Item(nameHash, value);
		}
	}

	internal void SetIntegerActiveListener(int nameHash, int index, bool isActive)
	{
		if (m_intParameterChangeHandler.TryGetValue(nameHash, out var value))
		{
			value.SetActive(index, isActive);
		}
	}

	internal int AddIntChangeListener(int nameHash, Action<int> action)
	{
		if (m_intParameterChangeHandler.TryGetValue(nameHash, out var value))
		{
			return value.Add(action);
		}
		return -1;
	}

	internal void RemoveIntChangeListener(int nameHash, int index)
	{
		if (m_intParameterChangeHandler.TryGetValue(nameHash, out var value))
		{
			value.Remove(index);
		}
	}

	public bool HasTriggerParameter(string name)
	{
		return triggerParameters.ContainsKey(name);
	}

	public bool HasTriggerParameter(int nameHash)
	{
		return m_triggerParameters.ContainsKey(nameHash);
	}

	public bool GetTrigger(string name)
	{
		if (triggerParameters.TryGetValue(name, out var value))
		{
			return GetTrigger(value);
		}
		return false;
	}

	public int GetTriggerNameHash(string name)
	{
		if (triggerParameters.TryGetValue(name, out var value))
		{
			return value;
		}
		return -1;
	}

	public bool GetTrigger(int nameHash)
	{
		if (m_triggerParameters.TryGetValue(nameHash, out var value))
		{
			return value;
		}
		return false;
	}

	public void SetTrigger(string name, bool value)
	{
		if (triggerParameters.TryGetValue(name, out var value2))
		{
			if (m_triggerParameters.get_Item(value2) != value)
			{
				m_triggerParameterChangeHandler.get_Item(value2).Invoke(value);
			}
			m_triggerParameters.set_Item(value2, value);
		}
	}

	public void SetTrigger(int nameHash, bool value)
	{
		if (m_triggerParameters.TryGetValue(nameHash, out var value2))
		{
			if (value2 != value)
			{
				m_triggerParameterChangeHandler.get_Item(nameHash).Invoke(value);
			}
			m_triggerParameters.set_Item(nameHash, value);
		}
	}

	internal void SetTriggerActiveListener(int nameHash, int index, bool isActive)
	{
		if (m_triggerParameterChangeHandler.TryGetValue(nameHash, out var value))
		{
			value.SetActive(index, isActive);
		}
	}

	internal int AddTriggerChangeListener(int nameHash, Action<bool> action)
	{
		if (m_triggerParameterChangeHandler.TryGetValue(nameHash, out var value))
		{
			return value.Add(action);
		}
		return -1;
	}

	internal void RemoveTriggerChangeListener(int nameHash, int index)
	{
		if (m_triggerParameterChangeHandler.TryGetValue(nameHash, out var value))
		{
			value.Remove(index);
		}
	}

	internal void AddListener(PlayableEventType eventType, IPlayableTransmit iPlayableTransmit)
	{
		if (!listeners.ContainsKey(eventType))
		{
			listeners.Add(eventType, new List<IPlayableTransmit>());
		}
		listeners.get_Item(eventType).Add(iPlayableTransmit);
	}

	internal void RemoveListener(PlayableEventType eventType, IPlayableTransmit iPlayableTransmit)
	{
		if (listeners.TryGetValue(eventType, out var value))
		{
			value.Remove(iPlayableTransmit);
		}
	}

	internal void Transmit(PlayableEventType eventType, PlayableEventArgs args)
	{
		if (listeners.TryGetValue(eventType, out var value))
		{
			for (int num = value.Count - 1; num >= 0; num--)
			{
				value.get_Item(num).OnTransmit(eventType, args);
			}
		}
	}

	internal int AddLayerWeightChangeListener(int layerIndex, Action callback)
	{
		return layerWeightListaners.get_Item(layerIndex).Add(callback, isActive: true);
	}

	internal void RemoveLayerWeightChangeListener(int layerIndex, int index)
	{
		layerWeightListaners.get_Item(layerIndex).Remove(index);
	}

	internal void SetLayerWeight(int layerIndex, float weight)
	{
		layerWeight.set_Item(layerIndex, weight);
		layerWeightListaners.get_Item(layerIndex).Invoke();
	}

	internal float GetLayerWeight(int layerIndex)
	{
		return layerWeight.get_Item(layerIndex);
	}

	public void Init()
	{
		if (biologyData == null)
		{
			MJLog.LogError("错误的prefab:缺少BiologyData脚本 name:{0}", animator.name);
			return;
		}
		biologyData.AddBoneUpdatedListener(UpdateBone);
		UpdateBone(biologyData, isBindBs: true);
	}

	private void UpdateBone(BiologyAvatar biologyData, bool isBindBs)
	{
		if (enable)
		{
			UpdateSkinTransforms(isBindBs);
		}
	}

	public void UpdateSkinTransforms(bool bindBs = true)
	{
		animator.UnbindAllStreamHandles();
		RefreshBoneHandles();
		changeHandles?.Invoke();
	}

	public void ClearBoneHandles()
	{
		transforms.Clear();
		blendShapeInfos.Clear();
		skinnedMeshRenderers.Clear();
		if (transformHandles.IsCreated)
		{
			transformHandles.Dispose();
			transformHandles = NativeTagFactory.CreateArray<TransformStreamHandle>(0, Allocator.Persistent, "PlayableDataCenter");
		}
		changeHandles?.Invoke();
		animator.UnbindAllStreamHandles();
	}

	public void RebindBoneHandles()
	{
		RefreshBoneHandles();
		changeHandles?.Invoke();
	}

	private void RefreshBoneHandles()
	{
		transforms.Clear();
		biologyData.GetAllBones(transforms);
		if (!transformHandles.IsCreated)
		{
			transformHandles = NativeTagFactory.CreateArray<TransformStreamHandle>(transforms.Count, Allocator.Persistent, "PlayableDataCenter");
		}
		else if (transformHandles.Length != transforms.Count)
		{
			transformHandles.Dispose();
			transformHandles = NativeTagFactory.CreateArray<TransformStreamHandle>(transforms.Count, Allocator.Persistent, "PlayableDataCenter");
		}
		int num = 0;
		foreach (Transform transform in transforms)
		{
			transformHandles.set_Item(num, animator.BindStreamTransform(transform));
			num++;
		}
	}

	public void UpdateMotages()
	{
		if (allRuntimeMotage.Count == 0)
		{
			return;
		}
		if (frameCount < 3)
		{
			frameCount++;
			return;
		}
		frameCount = 0;
		for (int num = allRuntimeMotage.Count - 1; num >= 0; num--)
		{
			if (!allRuntimeMotage.get_Item(num).isRunning)
			{
				if (allRuntimeMotage.get_Item(num).playableStatus == PlayableStatus.NeedDestroy || allRuntimeMotage.get_Item(num).playableStatus == PlayableStatus.Running)
				{
					allRuntimeMotage.get_Item(num).DisconnectAllPlayable();
					allRuntimeMotage.get_Item(num).DestroyAllPlayable();
				}
				ClassManager.Free(allRuntimeMotage.get_Item(num));
				allRuntimeMotage.RemoveAt(num);
			}
		}
	}

	public bool CheckClipLoadedAndAsync(ClipMotion clipMotion)
	{
		return AnimatorControllerManager.CheckClipLoadedAndAsync(defaultAnimatorController, clipMotion);
	}

	public void ClearAllListener()
	{
		foreach (PlayableEventListHandler<int> value in m_intParameterChangeHandler.Values)
		{
			value.Clear();
		}
		foreach (PlayableEventListHandler<float> value2 in m_floatParameterChangeHandler.Values)
		{
			value2.Clear();
		}
		foreach (PlayableEventListHandler<bool> value3 in m_boolParameterChangeHandler.Values)
		{
			value3.Clear();
		}
		foreach (PlayableEventListHandler<bool> value4 in m_triggerParameterChangeHandler.Values)
		{
			value4.Clear();
		}
		overrideTypeChangeHandles.Clear();
	}

	public void OnReset()
	{
		if (biologyData != null)
		{
			biologyData.RemoveBoneUpdatedListener(UpdateBone);
		}
		foreach (RuntimeMontage item in allRuntimeMotage)
		{
			ClassManager.Free(item);
		}
		animator.UnbindAllStreamHandles();
		allRuntimeMotage.Clear();
		controllerHash = 0L;
		hasRunBattle = false;
		hasWalkBattle = false;
		hasRunWorld = false;
		hasEngage = false;
		hasEngageF = false;
		hasEngageB = false;
		lockState = false;
		isBattle = false;
		animator = null;
		biologyData = null;
		overrideTypeId = 0;
		isOpenStackDebug = false;
		defaultAnimatorController = null;
		if (transformHandles.IsCreated)
		{
			transformHandles.Dispose();
		}
		m_intParameters.Clear();
		m_floatParameters.Clear();
		m_boolParameters.Clear();
		m_triggerParameters.Clear();
		intParameters.Clear();
		floatParameters.Clear();
		boolParameters.Clear();
		triggerParameters.Clear();
		m_intParameterChangeHandler.Clear();
		m_floatParameterChangeHandler.Clear();
		m_boolParameterChangeHandler.Clear();
		m_triggerParameterChangeHandler.Clear();
		overrideTypeChangeHandles.Clear();
		listeners.Clear();
		animatorRecordDatas.Clear();
		transforms.Clear();
		blendShapeInfos.Clear();
		skinnedMeshRenderers.Clear();
		layerWeight.Clear();
		layerWeightListaners.Clear();
		changeHandles.Clear();
		if (graph.IsValid())
		{
			graph.DestroyOutput(output);
			graph.Destroy();
		}
	}
}
