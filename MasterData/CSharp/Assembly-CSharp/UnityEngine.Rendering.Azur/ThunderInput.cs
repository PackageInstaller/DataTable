using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class ThunderInput : FunctionInput
{
	[Header("闪电参数")]
	[Tooltip("打雷的概率")]
	[WeatherHelpBox("频率", "闪电的频率\n参数越高，打雷越频繁", 0f, 0f, 1f, 1f)]
	public AnimationCurve probability = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("亮度", "闪电的整体亮度", 0f, 0f, 1f, 1f)]
	public AnimationCurve lightIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		ThunderOutput obj = output as ThunderOutput;
		obj.probability = probability.Evaluate(animTime);
		obj.lightIntensity = lightIntensity.Evaluate(animTime);
	}
}
