using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class CloudShadowInput : FunctionInput
{
	[Header("云投影参数")]
	[WeatherHelpBox("云投影程度", "云在地面投影的可见程度\n云投影同时受到整体阴影强度影响", 0f, 0f, 1f, 1f)]
	public AnimationCurve strength = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("云影颜色", "调整云影的颜色倾向")]
	public Gradient cloudShadowColor = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.black, 0f),
			new GradientColorKey(Color.black, 1f)
		}
	};

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		CloudShadowOutput obj = output as CloudShadowOutput;
		obj.strength = strength.Evaluate(animTime);
		obj.cloudShadowColor = cloudShadowColor.Evaluate(animTime);
	}
}
