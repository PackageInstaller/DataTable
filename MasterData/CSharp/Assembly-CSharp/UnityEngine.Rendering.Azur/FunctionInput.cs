using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class FunctionInput
{
	public virtual void Evaluate(FunctionOutput output, float animTime)
	{
	}

	public void CopyAnimationCurve(AnimationCurve src, AnimationCurve des)
	{
		if (des == null)
		{
			des = new AnimationCurve();
		}
		des.keys = new Keyframe[0];
		for (int i = 0; i < src.keys.Length; i++)
		{
			Keyframe keyframe = src.keys[i];
			Keyframe key = new Keyframe(keyframe.time, keyframe.value);
			key.inTangent = keyframe.inTangent;
			key.outTangent = keyframe.outTangent;
			key.inWeight = keyframe.inWeight;
			key.outWeight = keyframe.outWeight;
			key.weightedMode = keyframe.weightedMode;
			key.tangentMode = keyframe.tangentMode;
			des.AddKey(key);
		}
	}

	public void CopyGradient(Gradient src, Gradient des)
	{
		des.colorKeys = src.colorKeys;
		des.alphaKeys = src.alphaKeys;
		des.mode = src.mode;
	}
}
