using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class AuroraInput : FunctionInput
{
	[Header("极光参数")]
	[WeatherHelpBox("极光强度", "极光的可见程度", 0f, 0f, 1f, 5f)]
	public AnimationCurve strength = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		(output as AuroraOutput).strength = strength.Evaluate(animTime);
	}
}
