using System;
using UnityEngine.Rendering.Azur.Weather;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class LightInput : FunctionInput
{
	[Header("灯光组参数")]
	[WeatherHelpBox("Group0 灯光强度", "控制 Group0 中的灯光强度", 0f, 0f, 1f, 1f)]
	public AnimationCurve group0Intensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("Group1 灯光强度", "控制 Group1 中的灯光强度", 0f, 0f, 1f, 1f)]
	public AnimationCurve group1Intensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("Group2 灯光强度", "控制 Group2 中的灯光强度", 0f, 0f, 1f, 1f)]
	public AnimationCurve group2Intensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		LightOutput obj = output as LightOutput;
		obj.groupIntensityArray[0] = group0Intensity.Evaluate(animTime);
		obj.groupIntensityArray[1] = group1Intensity.Evaluate(animTime);
		obj.groupIntensityArray[2] = group2Intensity.Evaluate(animTime);
	}
}
