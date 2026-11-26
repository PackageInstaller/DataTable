using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class GlobalElementSeason : FunctionSeason
{
	[Header("Global Color")]
	[Tooltip("全局染色")]
	[GradientUsage(true)]
	public Gradient globalColor = new Gradient();

	[Curve(0f, 0f, 1f, 5f)]
	public AnimationCurve vertexParams = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Curve(0f, 0f, 1f, 5f)]
	public AnimationCurve sizeFadeDistanceBias = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public override void Evaluate(FunctionOutput output, WeatherSeason season)
	{
		GlobalElementOutput obj = output as GlobalElementOutput;
		obj.globalColor = globalColor.Evaluate(season.animTime);
		obj.vertexParams = vertexParams.Evaluate(season.animTime);
		obj.sizeFadeDistanceBias = sizeFadeDistanceBias.Evaluate(season.animTime);
	}
}
