using System;
using Azur.Core.Collection;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigKeyframe(Keyframe keyframe)
{
	public float time = keyframe.time;

	public float value = keyframe.value;

	public float inTangent = keyframe.inTangent;

	public float outTangent = keyframe.outTangent;

	public int tangentMode = keyframe.tangentMode;

	public int weightedMode = (int)keyframe.weightedMode;

	public float inWeight = keyframe.inWeight;

	public float outWeight = keyframe.outWeight;

	public static implicit operator Keyframe(ConfigKeyframe configKeyframe)
	{
		return new Keyframe
		{
			time = configKeyframe.time,
			value = configKeyframe.value,
			inTangent = configKeyframe.inTangent,
			outTangent = configKeyframe.outTangent,
			tangentMode = configKeyframe.tangentMode,
			weightedMode = (WeightedMode)configKeyframe.weightedMode,
			inWeight = configKeyframe.inWeight,
			outWeight = configKeyframe.outWeight
		};
	}

	public static implicit operator ConfigKeyframe(Keyframe keyframe)
	{
		return new ConfigKeyframe(keyframe);
	}

	public static Keyframe[] ToKeyframeArray(ConfigArray<ConfigKeyframe> configKeyframes)
	{
		int length = configKeyframes.Length;
		if (length == 0)
		{
			return Array.Empty<Keyframe>();
		}
		Keyframe[] array = new Keyframe[length];
		for (int i = 0; i < length; i++)
		{
			array[i] = configKeyframes[i];
		}
		return array;
	}
}
