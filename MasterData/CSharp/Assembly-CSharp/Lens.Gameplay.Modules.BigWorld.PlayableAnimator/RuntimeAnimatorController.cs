using System;
using System.Collections.Generic;
using Lens.Framework;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeAnimatorController : IClass
{
	internal List<RuntimeAnimatorControllerLayer> m_runtimeLayers = new List<RuntimeAnimatorControllerLayer>(7);

	internal List<AnimatorControllerLayer> m_Layers = new List<AnimatorControllerLayer>(7);

	internal bool m_IsValid;

	public bool running;

	private int m_layerCount;

	internal AnimationLayerMixerPlayable m_LayerMixerPlayable;

	private int[] m_poseMatchingBoneIndices;

	private int m_poseMatchingBoneCount;

	private int m_poseMatchingStride;

	private int m_poseMatchingCacheWriteIndex;

	private int m_poseMatchingSamplesCount;

	private float m_poseMatchingLastDeltaTime;

	private Vector3[] m_poseMatchingRootPosCache;

	private Quaternion[] m_poseMatchingRootRotCache;

	private Vector3[] m_poseMatchingBonePosCache;

	public PlayableDataCenter blackBoard { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public float weight { get; set; } = 1f;

	public int layersCount => m_layerCount;

	public bool isValid
	{
		get
		{
			if (!m_IsValid)
			{
				return false;
			}
			for (int i = 0; i < m_runtimeLayers.Count; i++)
			{
				if (!m_runtimeLayers.get_Item(i).isValid)
				{
					return false;
				}
			}
			return true;
		}
	}

	public static RuntimeAnimatorController New(PlayableDataCenter blackBoard)
	{
		RuntimeAnimatorController runtimeAnimatorController = ClassManager.Get<RuntimeAnimatorController>();
		runtimeAnimatorController.Initialize(blackBoard);
		return runtimeAnimatorController;
	}

	public void Initialize(PlayableDataCenter blackBoard)
	{
		this.blackBoard = blackBoard;
		running = false;
	}

	public void SetDefaultAnimatorController()
	{
		foreach (RuntimeAnimatorControllerLayer runtimeLayer in m_runtimeLayers)
		{
			ClassManager.Free(runtimeLayer);
		}
		m_runtimeLayers.Clear();
		m_Layers.Clear();
		blackBoard.changeHandles.Clear();
		blackBoard.layerWeightListaners.Clear();
		blackBoard.layerWeight.Clear();
		blackBoard.floatParameters.Clear();
		blackBoard.m_floatParameters.Clear();
		blackBoard.m_floatParameterChangeHandler.Clear();
		blackBoard.intParameters.Clear();
		blackBoard.m_intParameters.Clear();
		blackBoard.m_intParameterChangeHandler.Clear();
		blackBoard.boolParameters.Clear();
		blackBoard.m_boolParameters.Clear();
		blackBoard.m_boolParameterChangeHandler.Clear();
		blackBoard.triggerParameters.Clear();
		blackBoard.m_triggerParameters.Clear();
		blackBoard.m_triggerParameterChangeHandler.Clear();
		m_layerCount = 0;
		if (blackBoard.defaultAnimatorController == null)
		{
			return;
		}
		foreach (BaseParameter parameter in blackBoard.defaultAnimatorController.parameters)
		{
			switch (parameter.type)
			{
			case EAnimatorControllerParameterType2.Float:
			{
				int num = AnimParamHash.ToHash(parameter.parameterName);
				FloatParameter floatParameter = parameter as FloatParameter;
				blackBoard.floatParameters.Add(parameter.parameterName, num);
				blackBoard.m_floatParameters.Add(num, floatParameter.value);
				blackBoard.m_floatParameterChangeHandler.Add(num, new PlayableEventListHandler<float>());
				break;
			}
			case EAnimatorControllerParameterType2.Int:
			{
				int num = AnimParamHash.ToHash(parameter.parameterName);
				IntParameter intParameter = parameter as IntParameter;
				blackBoard.intParameters.Add(parameter.parameterName, num);
				blackBoard.m_intParameters.Add(num, intParameter.value);
				blackBoard.m_intParameterChangeHandler.Add(num, new PlayableEventListHandler<int>());
				break;
			}
			case EAnimatorControllerParameterType2.Bool:
			{
				int num = AnimParamHash.ToHash(parameter.parameterName);
				BoolParameter boolParameter = parameter as BoolParameter;
				blackBoard.boolParameters.Add(parameter.parameterName, num);
				blackBoard.m_boolParameters.Add(num, boolParameter.value);
				blackBoard.m_boolParameterChangeHandler.Add(num, new PlayableEventListHandler<bool>());
				break;
			}
			case EAnimatorControllerParameterType2.Trigger:
			{
				int num = AnimParamHash.ToHash(parameter.parameterName);
				TriggerParameter triggerParameter = parameter as TriggerParameter;
				blackBoard.triggerParameters.Add(parameter.parameterName, num);
				blackBoard.m_triggerParameters.Add(num, triggerParameter.value);
				blackBoard.m_triggerParameterChangeHandler.Add(num, new PlayableEventListHandler<bool>());
				break;
			}
			}
		}
		m_Layers.AddRange(blackBoard.defaultAnimatorController.layers);
		for (int i = 0; i < blackBoard.defaultAnimatorController.layers.Count; i++)
		{
			blackBoard.layerWeight.Add(blackBoard.defaultAnimatorController.layers.get_Item(i).defaultWeight);
			blackBoard.layerWeightListaners.Add(new PlayableEventListHandler());
			if (blackBoard.defaultAnimatorController.layers.get_Item(i).syncedLayerIndex != -1)
			{
				m_runtimeLayers.get_Item(blackBoard.defaultAnimatorController.layers.get_Item(i).syncedLayerIndex).SetSyncMotion(blackBoard.defaultAnimatorController.layers.get_Item(i), i);
			}
			else
			{
				m_runtimeLayers.Add(RuntimeAnimatorControllerLayer.New(blackBoard.defaultAnimatorController.layers.get_Item(i), i, this));
			}
		}
		m_layerCount = m_runtimeLayers.Count;
		InitPoseMatching();
	}

	public void ClearRuntimeAnimatorController()
	{
		foreach (RuntimeAnimatorControllerLayer runtimeLayer in m_runtimeLayers)
		{
			ClassManager.Free(runtimeLayer);
		}
		m_runtimeLayers.Clear();
		m_Layers.Clear();
		running = false;
		ClearPoseMatching();
	}

	public void OnStart()
	{
		for (int i = 0; i < layersCount; i++)
		{
			m_runtimeLayers.get_Item(i).OnStart();
		}
		running = true;
	}

	public void OnUpdate(float deltaTime)
	{
		SamplePoseMatchingCache(deltaTime);
		for (int i = 0; i < layersCount; i++)
		{
			m_runtimeLayers.get_Item(i).OnUpdate(deltaTime);
		}
	}

	public void OnReborn(AnimatorController animatorController)
	{
		if (animatorController == null)
		{
			return;
		}
		blackBoard.m_intParameters.Clear();
		blackBoard.m_floatParameters.Clear();
		blackBoard.m_boolParameters.Clear();
		blackBoard.m_triggerParameters.Clear();
		foreach (BaseParameter parameter in animatorController.parameters)
		{
			switch (parameter.type)
			{
			case EAnimatorControllerParameterType2.Float:
			{
				FloatParameter floatParameter = parameter as FloatParameter;
				blackBoard.m_floatParameters.Add(blackBoard.floatParameters.get_Item(parameter.parameterName), floatParameter.value);
				break;
			}
			case EAnimatorControllerParameterType2.Int:
			{
				IntParameter intParameter = parameter as IntParameter;
				blackBoard.m_intParameters.Add(blackBoard.intParameters.get_Item(parameter.parameterName), intParameter.value);
				break;
			}
			case EAnimatorControllerParameterType2.Bool:
			{
				BoolParameter boolParameter = parameter as BoolParameter;
				blackBoard.m_boolParameters.Add(blackBoard.boolParameters.get_Item(parameter.parameterName), boolParameter.value);
				break;
			}
			case EAnimatorControllerParameterType2.Trigger:
			{
				TriggerParameter triggerParameter = parameter as TriggerParameter;
				blackBoard.m_triggerParameters.Add(blackBoard.triggerParameters.get_Item(parameter.parameterName), triggerParameter.value);
				break;
			}
			}
		}
	}

	public void OnReset()
	{
		foreach (RuntimeAnimatorControllerLayer runtimeLayer in m_runtimeLayers)
		{
			ClassManager.Free(runtimeLayer);
		}
		m_runtimeLayers.Clear();
		m_Layers.Clear();
		m_layerCount = 0;
		blackBoard = null;
		running = false;
		ClearPoseMatching();
	}

	public Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity)
	{
		return GetRuntimeLayer(0)?.GetCurrentDeltaPosition(deltaTime, needIdentity) ?? Vector3.zero;
	}

	public Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity)
	{
		return GetRuntimeLayer(0)?.GetCurrentDeltaPosition(offsetTime, deltaTime, needIdentity) ?? Vector3.zero;
	}

	public Vector3 GetDeltaPosition(float time, float deltaTime, bool needIdentity)
	{
		return GetRuntimeLayer(0)?.GetDeltaPosition(time, deltaTime, needIdentity) ?? Vector3.zero;
	}

	public Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity)
	{
		return GetRuntimeLayer(0)?.GetCurrentDeltaVelocity(deltaTime, needIdentity) ?? Vector3.zero;
	}

	public Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity)
	{
		return GetRuntimeLayer(0)?.GetCurrentDeltaVelocity(offsetTime, deltaTime, needIdentity) ?? Vector3.zero;
	}

	public Quaternion GetCurrentDeltaRotation(float deltaTime)
	{
		return GetRuntimeLayer(0)?.GetCurrentDeltaRotation(deltaTime) ?? Quaternion.identity;
	}

	public Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime)
	{
		return GetRuntimeLayer(0)?.GetCurrentDeltaRotation(offsetTime, deltaTime) ?? Quaternion.identity;
	}

	public Quaternion GetAccumulatedRootRotation()
	{
		return GetRuntimeLayer(0)?.GetAccumulatedRootRotation() ?? Quaternion.identity;
	}

	public float GetRootMotionAverageSpeed(bool ignoreWeight, bool ignoreAniSpeed)
	{
		return GetRuntimeLayer(0)?.GetRootMotionAverageSpeed(ignoreWeight, ignoreAniSpeed) ?? 0f;
	}

	public void UpdatePlayable(PlayableGraph graph)
	{
		for (int i = 0; i < layersCount; i++)
		{
			if (m_runtimeLayers.get_Item(i).isUpdateLayerWeight)
			{
				m_runtimeLayers.get_Item(i).isUpdateLayerWeight = false;
				m_LayerMixerPlayable.SetInputWeight(i, blackBoard.GetLayerWeight(m_runtimeLayers.get_Item(i).layerIndex));
			}
			m_runtimeLayers.get_Item(i).UpdatePlayable(graph);
		}
	}

	public void DestroyAllPlayable()
	{
		foreach (RuntimeAnimatorControllerLayer runtimeLayer in m_runtimeLayers)
		{
			runtimeLayer?.DestroyAllPlayable();
		}
		m_LayerMixerPlayable.Destroy();
	}

	internal void DisconnectAllPlayable()
	{
		for (int i = 0; i < m_runtimeLayers.Count; i++)
		{
			m_LayerMixerPlayable.DisconnectInput(i);
			m_runtimeLayers.get_Item(i).DisconnectAllPlayable();
		}
	}

	internal AnimationLayerMixerPlayable RebuildPlayable(PlayableGraph graph)
	{
		m_LayerMixerPlayable = AnimationLayerMixerPlayable.Create(graph, m_runtimeLayers.Count);
		m_LayerMixerPlayable.SetInputCount(m_runtimeLayers.Count);
		for (int i = 0; i < m_layerCount; i++)
		{
			Playable sourcePlayable = m_runtimeLayers.get_Item(i).RebuildPlayable(graph);
			m_LayerMixerPlayable.ConnectInput(i, sourcePlayable, 0, blackBoard.GetLayerWeight(m_runtimeLayers.get_Item(i).layerIndex));
			m_LayerMixerPlayable.SetLayerAdditive((uint)i, m_runtimeLayers.get_Item(i).blendingType == AnimatorControllerLayerBlendingType.Additive);
			if (null != m_runtimeLayers.get_Item(i).avatarMask)
			{
				m_LayerMixerPlayable.SetLayerMaskFromAvatarMask((uint)i, m_runtimeLayers.get_Item(i).avatarMask);
			}
		}
		return m_LayerMixerPlayable;
	}

	public void Play(string stateName, int layerIndex = -1, float normalizedTime = float.NegativeInfinity, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (layerIndex == -1)
		{
			for (int i = 0; i < m_runtimeLayers.Count; i++)
			{
				m_runtimeLayers.get_Item(i).Play(stateName, normalizedTime, enablePoseMatching, checkSameState);
			}
		}
		else
		{
			m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).Play(stateName, normalizedTime, enablePoseMatching, checkSameState);
		}
	}

	public void Play(string stateName, string layerName, float normalizedTime = float.NegativeInfinity, bool enablePoseMatching = true, bool checkSameState = true)
	{
		GetRuntimeLayerByLayerName(layerName)?.Play(stateName, normalizedTime, enablePoseMatching, checkSameState);
	}

	public void PlayInFixedTime(string stateName, int layerIndex = -1, float fixedTime = float.NegativeInfinity, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (layerIndex == -1)
		{
			for (int i = 0; i < m_runtimeLayers.Count; i++)
			{
				m_runtimeLayers.get_Item(i).PlayInFixedTime(stateName, fixedTime, enablePoseMatching, checkSameState);
			}
		}
		else
		{
			m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).PlayInFixedTime(stateName, fixedTime, enablePoseMatching, checkSameState);
		}
	}

	public void PlayInFixedTime(string stateName, string layerName, float fixedTime = float.NegativeInfinity, bool enablePoseMatching = true, bool checkSameState = true)
	{
		GetRuntimeLayerByLayerName(layerName)?.PlayInFixedTime(stateName, fixedTime, enablePoseMatching, checkSameState);
	}

	public void CrossFade(string stateName, int layerIndex = -1, float normalizedOffsetTime = 0f, float dValue = 0f, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (layerIndex == -1)
		{
			for (int i = 0; i < m_runtimeLayers.Count; i++)
			{
				m_runtimeLayers.get_Item(i).CrossFade(stateName, normalizedOffsetTime, dValue, enablePoseMatching, checkSameState);
			}
		}
		else
		{
			m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).CrossFade(stateName, normalizedOffsetTime, dValue, enablePoseMatching, checkSameState);
		}
	}

	public void CrossFade(string stateName, string layerName, float normalizedOffsetTime = 0f, float dValue = 0f, bool enablePoseMatching = true, bool checkSameState = true)
	{
		GetRuntimeLayerByLayerName(layerName)?.CrossFade(stateName, normalizedOffsetTime, dValue, enablePoseMatching, checkSameState);
	}

	public void CrossFade(string stateName, float normalizedTransitionTime, int layerIndex = -1, float normalizedOffsetTime = 0f, float dValue = 0f, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (layerIndex == -1)
		{
			for (int i = 0; i < m_runtimeLayers.Count; i++)
			{
				m_runtimeLayers.get_Item(i).CrossFade(stateName, normalizedOffsetTime, normalizedTransitionTime, dValue, enablePoseMatching, checkSameState);
			}
		}
		else
		{
			m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).CrossFade(stateName, normalizedOffsetTime, normalizedTransitionTime, dValue, enablePoseMatching, checkSameState);
		}
	}

	public void CrossFade(string stateName, float normalizedTransitionTime, string layerName, float normalizedOffsetTime = 0f, float dValue = 0f, bool enablePoseMatching = true, bool checkSameState = true)
	{
		GetRuntimeLayerByLayerName(layerName)?.CrossFade(stateName, normalizedOffsetTime, normalizedTransitionTime, dValue, enablePoseMatching, checkSameState);
	}

	public void CrossFadeInFixedTime(string stateName, int layerIndex = -1, float fixedOffsetTime = 0f, float dValue = 0f, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (layerIndex == -1)
		{
			for (int i = 0; i < m_runtimeLayers.Count; i++)
			{
				m_runtimeLayers.get_Item(i).CrossFadeInFixedTime(stateName, fixedOffsetTime, dValue, enablePoseMatching, checkSameState);
			}
		}
		else
		{
			m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).CrossFadeInFixedTime(stateName, fixedOffsetTime, dValue, enablePoseMatching, checkSameState);
		}
	}

	public void CrossFadeInFixedTime(string stateName, string layerName, float fixedOffsetTime = 0f, float dValue = 0f, bool enablePoseMatching = true, bool checkSameState = true)
	{
		GetRuntimeLayerByLayerName(layerName)?.CrossFadeInFixedTime(stateName, fixedOffsetTime, dValue, enablePoseMatching, checkSameState);
	}

	public void CrossFadeInFixedTime(string stateName, float fixedTransitionTime, int layerIndex = -1, float fixedOffsetTime = 0f, float dValue = 0f, TransitionInterruptionSource interruptionSource = TransitionInterruptionSource.None, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (layerIndex == -1)
		{
			for (int i = 0; i < m_runtimeLayers.Count; i++)
			{
				m_runtimeLayers.get_Item(i).CrossFadeInFixedTime(stateName, fixedOffsetTime, fixedTransitionTime, dValue, interruptionSource, enablePoseMatching, checkSameState);
			}
		}
		else
		{
			m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).CrossFadeInFixedTime(stateName, fixedOffsetTime, fixedTransitionTime, dValue, interruptionSource, enablePoseMatching, checkSameState);
		}
	}

	public void CrossFadeInFixedTime(string stateName, float fixedTransitionTime, string layerName, float fixedOffsetTime = 0f, float dValue = 0f, bool enablePoseMatching = true, bool checkSameState = true)
	{
		GetRuntimeLayerByLayerName(layerName)?.CrossFadeInFixedTime(stateName, fixedOffsetTime, fixedTransitionTime, dValue, TransitionInterruptionSource.None, enablePoseMatching, checkSameState);
	}

	public bool HasState(string stateName, int layerIndex)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).HasState(stateName);
	}

	public bool AddState(string stateName, AnimationClip clip, int layerIndex)
	{
		ClipMotion clipMotion = new ClipMotion();
		clipMotion.clip = clip;
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).AddState(stateName, clipMotion);
	}

	public bool AddState(string stateName, Motion motion, int layerIndex)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).AddState(stateName, motion);
	}

	public AnimatorStateInfo GetPreviousStateInfo(int layerIndex)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).GetPreviousStateInfo();
	}

	public AnimatorStateInfo GetCurrentStateInfo(int layerIndex)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).GetCurrentStateInfo();
	}

	public AnimatorStateInfo GetPreviousStateInfoRef(int layerIndex, AnimatorStateInfo _info)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).GetPreviousStateInfoRef(_info);
	}

	public AnimatorStateInfo GetCurrentStateInfoRef(int layerIndex, AnimatorStateInfo _info)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).GetCurrentStateInfoRef(_info);
	}

	public AnimatorBlendStateInfo GetBlendStateInfo(int layerIndex, string blendStateName)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).GetBlendStateInfo(blendStateName);
	}

	public double GetCurrentNormalizedTime(int layerIndex)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).CurrentNormalizedTime;
	}

	public double GetPreNormalizedTime(int layerIndex)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).PreNormalizedTime;
	}

	public string GetCurrentName(int layerIndex)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).CurrentName;
	}

	public string GetPreName(int layerIndex)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).PreName;
	}

	public float GetCurrentWeight(int layerIndex)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).CurrentWeight;
	}

	public float GetPreWeight(int layerIndex)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).PreWeight;
	}

	public float? GetAnimatorStateLength(string stateName, int layerIndex)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).GetState(stateName)?.length;
	}

	public RuntimeStateMotion GetState(string stateName, int layerIndex)
	{
		return m_runtimeLayers.get_Item(Mathf.Clamp(layerIndex, 0, layersCount - 1)).GetState(stateName);
	}

	public int GetLayerIndex(string layerName)
	{
		for (int i = 0; i < m_Layers.Count; i++)
		{
			if (m_Layers.get_Item(i).layerName == layerName)
			{
				return i;
			}
		}
		return -1;
	}

	public int GetRuntimeLayerIndex(string layerName)
	{
		for (int i = 0; i < layersCount; i++)
		{
			if (m_runtimeLayers.get_Item(i).layerName == layerName)
			{
				return i;
			}
		}
		return -1;
	}

	public void SetLayerWeight(int layerIndex, float weight)
	{
		blackBoard.SetLayerWeight(layerIndex, weight);
	}

	public void SetRuntimeLayerSpeed(int layerIndex, float speed)
	{
		GetRuntimeLayer(layerIndex)?.SetSpeed(speed);
	}

	public void SetStateSpeed(string stateName, float speed, int layerIndex = 0)
	{
		GetRuntimeLayer(layerIndex)?.SetStateSpeed(stateName, speed);
	}

	public void Combine(RuntimeAnimatorController other)
	{
		if (other != null)
		{
			for (int i = 0; i < other.m_runtimeLayers.Count; i++)
			{
				AddRuntimeLayer(other.m_runtimeLayers.get_Item(i));
			}
		}
	}

	public void AddRuntimeLayer(List<RuntimeAnimatorControllerLayer> layers)
	{
		if (layers != null)
		{
			for (int i = 0; i < layers.Count; i++)
			{
				AddRuntimeLayer(layers.get_Item(i));
			}
		}
	}

	public void AddRuntimeLayer(RuntimeAnimatorControllerLayer layer)
	{
		if (layer != null && !string.IsNullOrEmpty(layer.layerName))
		{
			layer.OnReset();
			m_runtimeLayers.Add(layer);
		}
	}

	public void RemoveRuntimeLayer(string name)
	{
		RuntimeAnimatorControllerLayer runtimeLayerByLayerName = GetRuntimeLayerByLayerName(name);
		if (runtimeLayerByLayerName != null)
		{
			m_runtimeLayers.Remove(runtimeLayerByLayerName);
		}
	}

	public RuntimeAnimatorControllerLayer GetRuntimeLayerByLayerName(string layerName)
	{
		if (string.IsNullOrEmpty(layerName))
		{
			return null;
		}
		for (int i = 0; i < m_runtimeLayers.Count; i++)
		{
			RuntimeAnimatorControllerLayer runtimeAnimatorControllerLayer = m_runtimeLayers.get_Item(i);
			if (runtimeAnimatorControllerLayer.layerName.Equals(layerName, StringComparison.OrdinalIgnoreCase))
			{
				return runtimeAnimatorControllerLayer;
			}
		}
		return null;
	}

	public RuntimeAnimatorControllerLayer GetRuntimeLayerByLayerIndex(int layerIndex)
	{
		if (layerIndex < 0 || layerIndex >= m_Layers.Count)
		{
			return null;
		}
		if (m_Layers.get_Item(layerIndex).syncedLayerIndex == -1)
		{
			for (int i = 0; i < m_layerCount; i++)
			{
				if (m_runtimeLayers.get_Item(i).layerIndex == layerIndex)
				{
					return m_runtimeLayers.get_Item(i);
				}
			}
		}
		else
		{
			for (int j = 0; j < m_layerCount; j++)
			{
				if (m_runtimeLayers.get_Item(j).layerIndex == m_Layers.get_Item(layerIndex).syncedLayerIndex)
				{
					return m_runtimeLayers.get_Item(j);
				}
			}
		}
		return null;
	}

	public RuntimeAnimatorControllerLayer GetRuntimeLayer(int index)
	{
		if (index < 0 || index >= layersCount)
		{
			return null;
		}
		return m_runtimeLayers.get_Item(index);
	}

	internal AnimatorControllerLayer GetLayer(int layerIndex)
	{
		if (layerIndex < 0 || layerIndex >= m_Layers.Count)
		{
			return null;
		}
		return m_Layers.get_Item(layerIndex);
	}

	private void InitPoseMatching()
	{
		BakedMotionDataContainer bakedMotionDataContainer = blackBoard?.defaultAnimatorController?.bakedMotionDataContainer;
		if (bakedMotionDataContainer == null)
		{
			return;
		}
		string[] boneNames = bakedMotionDataContainer.GetBoneNames();
		if (boneNames == null || boneNames.Length == 0 || blackBoard.transforms == null)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < boneNames.Length; i++)
		{
			int item = -1;
			for (int j = 0; j < blackBoard.transforms.Count; j++)
			{
				if (blackBoard.transforms.get_Item(j) != null && blackBoard.transforms.get_Item(j).name == boneNames[i])
				{
					item = j;
					break;
				}
			}
			list.Add(item);
		}
		int stride = bakedMotionDataContainer.GetStride();
		if (stride <= 0 || list.Count != boneNames.Length)
		{
			return;
		}
		bool flag = true;
		for (int k = 0; k < list.Count; k++)
		{
			if (list.get_Item(k) < 0)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			m_poseMatchingBoneIndices = list.ToArray();
			m_poseMatchingBoneCount = boneNames.Length;
			m_poseMatchingStride = stride;
			m_poseMatchingCacheWriteIndex = 0;
			m_poseMatchingSamplesCount = 0;
			m_poseMatchingLastDeltaTime = 0f;
			m_poseMatchingRootPosCache = new Vector3[3];
			m_poseMatchingRootRotCache = new Quaternion[3];
			m_poseMatchingBonePosCache = new Vector3[3 * m_poseMatchingBoneCount];
		}
	}

	private void SamplePoseMatchingCache(float deltaTime)
	{
		if (m_poseMatchingBoneIndices == null || blackBoard == null || blackBoard.animator == null || blackBoard.transforms == null)
		{
			return;
		}
		int poseMatchingCacheWriteIndex = m_poseMatchingCacheWriteIndex;
		m_poseMatchingRootPosCache[poseMatchingCacheWriteIndex] = blackBoard.animator.transform.position;
		m_poseMatchingRootRotCache[poseMatchingCacheWriteIndex] = blackBoard.animator.transform.rotation;
		for (int i = 0; i < m_poseMatchingBoneCount; i++)
		{
			int num = m_poseMatchingBoneIndices[i];
			if (num >= 0 && num < blackBoard.transforms.Count)
			{
				m_poseMatchingBonePosCache[poseMatchingCacheWriteIndex * m_poseMatchingBoneCount + i] = blackBoard.transforms.get_Item(num).position;
			}
			else
			{
				m_poseMatchingBonePosCache[poseMatchingCacheWriteIndex * m_poseMatchingBoneCount + i] = blackBoard.animator.transform.position;
			}
		}
		m_poseMatchingCacheWriteIndex = (m_poseMatchingCacheWriteIndex + 1) % 3;
		m_poseMatchingSamplesCount = Mathf.Min(m_poseMatchingSamplesCount + 1, 3);
		m_poseMatchingLastDeltaTime = deltaTime;
	}

	internal void ClearPoseMatching()
	{
		m_poseMatchingBoneIndices = null;
		m_poseMatchingBoneCount = 0;
		m_poseMatchingStride = 0;
		m_poseMatchingRootPosCache = null;
		m_poseMatchingRootRotCache = null;
		m_poseMatchingBonePosCache = null;
	}

	public bool GetCurrentFrameMotionData(NativeArray<float> outputBuffer)
	{
		if (m_poseMatchingBoneIndices == null || outputBuffer.Length < m_poseMatchingStride || m_poseMatchingSamplesCount < 2 || m_poseMatchingLastDeltaTime <= 0f)
		{
			return false;
		}
		int num = (m_poseMatchingCacheWriteIndex + 3 - 1) % 3;
		int num2 = (m_poseMatchingCacheWriteIndex + 3 - 2) % 3;
		Vector3 vector = m_poseMatchingRootPosCache[num];
		Quaternion quaternion = m_poseMatchingRootRotCache[num];
		Vector3 vector2 = m_poseMatchingRootPosCache[num2];
		Quaternion quaternion2 = m_poseMatchingRootRotCache[num2];
		float poseMatchingLastDeltaTime = m_poseMatchingLastDeltaTime;
		Matrix4x4 inverse = Matrix4x4.TRS(vector, quaternion, Vector3.one).inverse;
		Vector3 vector3 = (vector - vector2) / poseMatchingLastDeltaTime;
		Vector3 vector4 = Quaternion.Inverse(quaternion) * vector3;
		Vector3 to = quaternion * Vector3.forward;
		float value = Vector3.SignedAngle(quaternion2 * Vector3.forward, to, Vector3.up) / poseMatchingLastDeltaTime;
		outputBuffer.set_Item(0, vector4.x);
		outputBuffer.set_Item(1, vector4.y);
		outputBuffer.set_Item(2, vector4.z);
		outputBuffer.set_Item(3, value);
		int num3 = 4;
		for (int i = 0; i < m_poseMatchingBoneCount; i++)
		{
			Vector3 vector5 = m_poseMatchingBonePosCache[num * m_poseMatchingBoneCount + i];
			Vector3 vector6 = m_poseMatchingBonePosCache[num2 * m_poseMatchingBoneCount + i];
			Vector3 vector7 = inverse.MultiplyPoint3x4(vector5);
			Vector3 vector8 = (vector5 - vector6) / poseMatchingLastDeltaTime - vector3;
			Vector3 vector9 = Quaternion.Inverse(quaternion) * vector8;
			outputBuffer.set_Item(num3++, vector7.x);
			outputBuffer.set_Item(num3++, vector7.y);
			outputBuffer.set_Item(num3++, vector7.z);
			outputBuffer.set_Item(num3++, vector9.x);
			outputBuffer.set_Item(num3++, vector9.y);
			outputBuffer.set_Item(num3++, vector9.z);
		}
		return true;
	}

	internal bool GetCurrentPoseWorldForDebug(out Vector3 rootPos, out Quaternion rootRot, out Vector3[] boneWorldPos)
	{
		rootPos = Vector3.zero;
		rootRot = Quaternion.identity;
		boneWorldPos = null;
		if (m_poseMatchingBonePosCache == null || m_poseMatchingSamplesCount < 1 || m_poseMatchingBoneCount <= 0)
		{
			return false;
		}
		int num = (m_poseMatchingCacheWriteIndex + 3 - 1) % 3;
		rootPos = m_poseMatchingRootPosCache[num];
		rootRot = m_poseMatchingRootRotCache[num];
		boneWorldPos = new Vector3[m_poseMatchingBoneCount];
		for (int i = 0; i < m_poseMatchingBoneCount; i++)
		{
			boneWorldPos[i] = m_poseMatchingBonePosCache[num * m_poseMatchingBoneCount + i];
		}
		return true;
	}

	internal bool GetCurrentRootWorldVelocityForDebug(out Vector3 rootWorldVel, out float rootAngVel)
	{
		rootWorldVel = Vector3.zero;
		rootAngVel = 0f;
		if (m_poseMatchingRootPosCache == null || m_poseMatchingSamplesCount < 2 || m_poseMatchingLastDeltaTime <= 0f)
		{
			return false;
		}
		int num = (m_poseMatchingCacheWriteIndex + 3 - 1) % 3;
		int num2 = (m_poseMatchingCacheWriteIndex + 3 - 2) % 3;
		Vector3 vector = m_poseMatchingRootPosCache[num];
		Quaternion quaternion = m_poseMatchingRootRotCache[num];
		Vector3 vector2 = m_poseMatchingRootPosCache[num2];
		Quaternion quaternion2 = m_poseMatchingRootRotCache[num2];
		float poseMatchingLastDeltaTime = m_poseMatchingLastDeltaTime;
		rootWorldVel = (vector - vector2) / poseMatchingLastDeltaTime;
		Vector3 to = quaternion * Vector3.forward;
		Vector3 vector3 = quaternion2 * Vector3.forward;
		rootAngVel = Vector3.SignedAngle(vector3, to, Vector3.up) * (MathF.PI / 180f) / poseMatchingLastDeltaTime;
		return true;
	}

	internal bool GetCurrentPoseWorldVelocitiesForDebug(out Vector3[] boneWorldVelocities)
	{
		boneWorldVelocities = null;
		if (m_poseMatchingBonePosCache == null || m_poseMatchingSamplesCount < 2 || m_poseMatchingBoneCount <= 0 || m_poseMatchingLastDeltaTime <= 0f)
		{
			return false;
		}
		int num = (m_poseMatchingCacheWriteIndex + 3 - 1) % 3;
		int num2 = (m_poseMatchingCacheWriteIndex + 3 - 2) % 3;
		float poseMatchingLastDeltaTime = m_poseMatchingLastDeltaTime;
		boneWorldVelocities = new Vector3[m_poseMatchingBoneCount];
		for (int i = 0; i < m_poseMatchingBoneCount; i++)
		{
			Vector3 vector = m_poseMatchingBonePosCache[num * m_poseMatchingBoneCount + i];
			Vector3 vector2 = m_poseMatchingBonePosCache[num2 * m_poseMatchingBoneCount + i];
			boneWorldVelocities[i] = (vector - vector2) / poseMatchingLastDeltaTime;
		}
		return true;
	}

	internal bool GetPoseMatchingParentIndicesForDebug(out int[] parentIndicesOut)
	{
		parentIndicesOut = null;
		if (m_poseMatchingBoneIndices == null || blackBoard?.transforms == null || m_poseMatchingBoneCount <= 0)
		{
			return false;
		}
		parentIndicesOut = new int[m_poseMatchingBoneCount];
		for (int i = 0; i < m_poseMatchingBoneCount; i++)
		{
			int num = m_poseMatchingBoneIndices[i];
			if (num < 0 || num >= blackBoard.transforms.Count)
			{
				parentIndicesOut[i] = -1;
				continue;
			}
			Transform transform = blackBoard.transforms.get_Item(num);
			Transform transform2 = ((transform != null) ? transform.parent : null);
			if (transform2 == null)
			{
				parentIndicesOut[i] = -1;
				continue;
			}
			int num2 = blackBoard.transforms.IndexOf(transform2);
			if (num2 < 0)
			{
				parentIndicesOut[i] = -1;
				continue;
			}
			int num3 = -1;
			for (int j = 0; j < m_poseMatchingBoneCount; j++)
			{
				if (m_poseMatchingBoneIndices[j] == num2)
				{
					num3 = j;
					break;
				}
			}
			parentIndicesOut[i] = num3;
		}
		return true;
	}

	public bool FindBestMatch(RuntimeMotion runtimeMotion, out PoseMatching.PoseFitData poseFitData)
	{
		poseFitData = default;
		BakedMotionDataContainer bakedMotionDataContainer = blackBoard?.defaultAnimatorController?.bakedMotionDataContainer;
		if (bakedMotionDataContainer == null || m_poseMatchingStride <= 0)
		{
			return false;
		}
		using (NativeArray<float> nativeArray = new NativeArray<float>(m_poseMatchingStride, Allocator.TempJob))
		{
			if (!GetCurrentFrameMotionData(nativeArray))
			{
				return false;
			}
			bakedMotionDataContainer.GetFrameRate();
			if (runtimeMotion is RuntimeClipMotion || runtimeMotion is RuntimePoseSelectBlendTree)
			{
				List<string> matchClipNames = runtimeMotion.GetMatchClipNames();
				return PoseMatching.FindBestMatch(nativeArray, bakedMotionDataContainer, matchClipNames, out poseFitData);
			}
			if (runtimeMotion is RuntimeBlendTree runtimeBlendTree)
			{
				List<PoseMatching.BlendCandidate> blendCandidates = runtimeBlendTree.GetBlendCandidates();
				return PoseMatching.FindBestMatch(nativeArray, bakedMotionDataContainer, blendCandidates, out poseFitData);
			}
		}
		return false;
	}
}
