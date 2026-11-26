using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[PreferBinarySerialization]
public class AnimatorController : ScriptableObject
{
	[Serializable]
	public class AnimationStateData
	{
		public string stateName;

		public float speed;

		public List<OverrideAnimationStateData> overrideAnimationStateDatas = new List<OverrideAnimationStateData>();

		public AnimationStateData DeepCopy()
		{
			AnimationStateData animationStateData = new AnimationStateData();
			animationStateData.stateName = stateName;
			animationStateData.speed = speed;
			animationStateData.overrideAnimationStateDatas = new List<OverrideAnimationStateData>();
			foreach (OverrideAnimationStateData overrideAnimationStateData in overrideAnimationStateDatas)
			{
				animationStateData.overrideAnimationStateDatas.Add(new OverrideAnimationStateData
				{
					overrideTypeId = overrideAnimationStateData.overrideTypeId,
					averageSpeed = overrideAnimationStateData.averageSpeed
				});
			}
			return animationStateData;
		}
	}

	[Serializable]
	public class OverrideAnimationStateData
	{
		public int overrideTypeId;

		public float averageSpeed;
	}

	public List<AnimatorControllerLayer> layers = new List<AnimatorControllerLayer>();

	[SerializeReference]
	public List<BaseParameter> parameters = new List<BaseParameter>();

	public List<ReferenceClip> referenceClips = new List<ReferenceClip>();

	public BakedMotionDataContainer bakedMotionDataContainer;

	public List<AnimationStateData> animationStateDatas = new List<AnimationStateData>();

	private AnimationStateData animationStateData;

	private OverrideAnimationStateData overrideAnimationStateData;

	[NonSerialized]
	private Dictionary<int, AnimationStateData> m_stateHashDict;

	public AnimatorControllerLayer AddLayer()
	{
		AnimatorControllerLayer animatorControllerLayer = new AnimatorControllerLayer();
		animatorControllerLayer.layerName = GetNewLayerName("New Layer");
		animatorControllerLayer.AddBaseStateMachine();
		layers.Add(animatorControllerLayer);
		return animatorControllerLayer;
	}

	public AnimatorControllerLayer AddLayer(string layerName, float layerWeight, AnimatorControllerLayerBlendingType blendingMode)
	{
		AnimatorControllerLayer animatorControllerLayer = new AnimatorControllerLayer();
		animatorControllerLayer.layerName = layerName;
		animatorControllerLayer.defaultWeight = layerWeight;
		animatorControllerLayer.blendingMode = blendingMode;
		animatorControllerLayer.AddBaseStateMachine();
		layers.Add(animatorControllerLayer);
		return animatorControllerLayer;
	}

	public AnimatorControllerLayer GetLayer(string layerName)
	{
		int count = layers.Count;
		for (int i = 0; i < count; i++)
		{
			if (layers.get_Item(i).layerName == layerName)
			{
				return layers.get_Item(i);
			}
		}
		return null;
	}

	public AnimatorControllerLayer GetLayer(int layerIndex)
	{
		if (layerIndex >= layers.Count)
		{
			return null;
		}
		return layers.get_Item(layerIndex);
	}

	public string GetNewLayerName(string layerName)
	{
		if (layers.Exists((AnimatorControllerLayer p) => p.layerName == layerName))
		{
			for (int num = 0; num < 1000; num++)
			{
				string newName = layerName + $" {num}";
				if (!layers.Exists((AnimatorControllerLayer p) => p.layerName == newName))
				{
					return newName;
				}
			}
		}
		return layerName;
	}

	public string GetNewParameterName(string parameterName)
	{
		if (parameters.Exists((BaseParameter p) => p.parameterName == parameterName))
		{
			for (int num = 0; num < 1000; num++)
			{
				string newName = parameterName + $" {num}";
				if (!parameters.Exists((BaseParameter p) => p.parameterName == newName))
				{
					return newName;
				}
			}
		}
		return parameterName;
	}

	public BaseParameter AddParameter(string parameterName, float value)
	{
		FloatParameter floatParameter = new FloatParameter();
		floatParameter.value = value;
		floatParameter.parameterName = parameterName;
		floatParameter.type = EAnimatorControllerParameterType2.Float;
		parameters.Add(floatParameter);
		return floatParameter;
	}

	public BaseParameter AddParameter(string parameterName, int value)
	{
		IntParameter intParameter = new IntParameter();
		intParameter.value = value;
		intParameter.parameterName = parameterName;
		intParameter.type = EAnimatorControllerParameterType2.Int;
		parameters.Add(intParameter);
		return intParameter;
	}

	public BaseParameter AddParameter(string parameterName, bool value, bool isTrigger = false)
	{
		BaseParameter baseParameter = ((!isTrigger) ? ((BaseParameter)new BoolParameter
		{
			value = value,
			parameterName = parameterName,
			type = EAnimatorControllerParameterType2.Bool
		}) : ((BaseParameter)new TriggerParameter
		{
			value = value,
			parameterName = parameterName,
			type = EAnimatorControllerParameterType2.Trigger
		}));
		parameters.Add(baseParameter);
		return baseParameter;
	}

	public BaseParameter AddTriggerParameter(string parameterName, bool value)
	{
		BoolParameter boolParameter = new BoolParameter();
		boolParameter.value = value;
		boolParameter.parameterName = parameterName;
		boolParameter.type = EAnimatorControllerParameterType2.Trigger;
		parameters.Add(boolParameter);
		return boolParameter;
	}

	public void RemoveParameter(BaseParameter parameter)
	{
		parameters.Remove(parameter);
	}

	public BaseParameter GetParameter(string parameterName)
	{
		return parameters.Find((BaseParameter p) => p.parameterName == parameterName);
	}

	private void BuildStateHashDict()
	{
		int count = animationStateDatas.Count;
		m_stateHashDict = new Dictionary<int, AnimationStateData>(count);
		for (int i = 0; i < count; i++)
		{
			AnimationStateData animationStateData = animationStateDatas.get_Item(i);
			if (animationStateData != null && !string.IsNullOrEmpty(animationStateData.stateName))
			{
				m_stateHashDict.set_Item(animationStateData.stateName.GetHashCode(), animationStateData);
			}
		}
	}

	public float GetStateSpeed(int stateNameHash, int overrideTypeId)
	{
		if (m_stateHashDict == null)
		{
			BuildStateHashDict();
		}
		if (!m_stateHashDict.TryGetValue(stateNameHash, out var value))
		{
			return 0f;
		}
		List<OverrideAnimationStateData> overrideAnimationStateDatas = value.overrideAnimationStateDatas;
		int count = overrideAnimationStateDatas.Count;
		for (int i = 0; i < count; i++)
		{
			if (overrideAnimationStateDatas.get_Item(i).overrideTypeId == overrideTypeId)
			{
				return overrideAnimationStateDatas.get_Item(i).averageSpeed;
			}
		}
		return value.speed;
	}

	public float GetStateSpeed(string stateName, int overrideTypeId)
	{
		return GetStateSpeed(stateName.GetHashCode(), overrideTypeId);
	}

	public bool HasStateSpeed(int stateNameHash)
	{
		if (m_stateHashDict == null)
		{
			BuildStateHashDict();
		}
		return m_stateHashDict.ContainsKey(stateNameHash);
	}

	public bool HasStateSpeed(string stateName)
	{
		return HasStateSpeed(stateName.GetHashCode());
	}

	public void AddStateSpeed(string stateName, float speed, List<OverrideAnimationStateData> overrideAnimationStateDatas)
	{
		AnimationStateData animationStateData = animationStateDatas.Find((AnimationStateData p) => p.stateName == stateName);
		bool flag = animationStateData == null;
		if (flag)
		{
			animationStateData = new AnimationStateData();
			animationStateDatas.Add(animationStateData);
		}
		animationStateData.stateName = stateName;
		animationStateData.speed = speed;
		animationStateData.overrideAnimationStateDatas = overrideAnimationStateDatas;
		if (((m_stateHashDict != null) & flag) && !string.IsNullOrEmpty(stateName))
		{
			m_stateHashDict.set_Item(stateName.GetHashCode(), animationStateData);
		}
	}

	public BakedMotionDataContainer GetOrCreateBakedMotionDataContainer()
	{
		if (bakedMotionDataContainer == null)
		{
			bakedMotionDataContainer = ScriptableObject.CreateInstance<BakedMotionDataContainer>();
		}
		return bakedMotionDataContainer;
	}
}
