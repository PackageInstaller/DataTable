using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class Sun2MoonInput : FunctionInput
{
	[Header("主光源参数")]
	[Tooltip("光源颜色")]
	[WeatherHelpBox("光源颜色", "主光源照明的颜色")]
	public Gradient lightColor = new Gradient
	{
		colorKeys = new GradientColorKey[3]
		{
			new GradientColorKey(new Color32(87, 129, 191, byte.MaxValue), 0.5f),
			new GradientColorKey(new Color32(byte.MaxValue, 85, 0, byte.MaxValue), 0.6f),
			new GradientColorKey(new Color32(byte.MaxValue, 247, 230, byte.MaxValue), 0.7f)
		}
	};

	[Tooltip("光源强度")]
	[WeatherHelpBox("光源强度", "主光源照明的亮度\n需要注意强光直射对浅色物体的影响", 0f, 0f, 1f, 3.5f)]
	public AnimationCurve lightIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Tooltip("阴影程度")]
	[WeatherHelpBox("阴影程度", "主光源投影的阴影可见程度", 0f, 0f, 1f, 1f)]
	public AnimationCurve shadowIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Header("月亮 ↗ 太阳")]
	[Tooltip("方向插值")]
	[WeatherHelpBox("方向插值", "主光源在月亮方向和太阳方向之间切换过渡\ny0:月亮方向\ny1:太阳方向", 0f, 0f, 1f, 1f)]
	public AnimationCurve dirLerp = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.4f, 0f), new Keyframe(0.6f, 1f), new Keyframe(1f, 1f));

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		Sun2MoonOutput obj = output as Sun2MoonOutput;
		obj.lightColor = lightColor.Evaluate(animTime);
		obj.lightIntensity = lightIntensity.Evaluate(animTime);
		obj.shadowIntensity = shadowIntensity.Evaluate(animTime);
		obj.dirLerp = dirLerp.Evaluate(animTime);
	}
}
