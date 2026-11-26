using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class VolumetricCloudInput : FunctionInput
{
	[Curve(0f, 0f, 1f, 1f)]
	public AnimationCurve cloudCoverage = new AnimationCurve(new Keyframe(0f, 0.7f), new Keyframe(1f, 0.7f));

	[Curve(0f, 0f, 1f, 1f)]
	public AnimationCurve shadowCoeff = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Curve(0f, 0f, 1f, 8f)]
	public AnimationCurve lightMultiplier = new AnimationCurve(new Keyframe(0f, 2.5f), new Keyframe(1f, 2.5f));

	[GradientUsage(true)]
	public Gradient ambientColor = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(new Color(0.01f, 0.03f, 0.05f, 1f), 0f),
			new GradientColorKey(new Color(0.01f, 0.03f, 0.05f, 1f), 1f)
		}
	};

	[Curve(0f, 0f, 1f, 5000f)]
	public AnimationCurve cloudHeight = new AnimationCurve(new Keyframe(0f, 1000f), new Keyframe(1f, 1000f));

	[Curve(0f, 0f, 1f, 5000f)]
	public AnimationCurve cloudThickness = new AnimationCurve(new Keyframe(0f, 2000f), new Keyframe(1f, 2000f));

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		VolumetricCloudOutput obj = output as VolumetricCloudOutput;
		obj.cloudCoverage = cloudCoverage.Evaluate(animTime);
		obj.shadowCoeff = shadowCoeff.Evaluate(animTime);
		obj.lightMultiplier = lightMultiplier.Evaluate(animTime);
		obj.ambientColor = ambientColor.Evaluate(animTime);
		obj.cloudHeight = cloudHeight.Evaluate(animTime);
		obj.cloudThickness = cloudThickness.Evaluate(animTime);
	}
}
