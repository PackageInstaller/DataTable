using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class StarInput : FunctionInput
{
	[Header("星星参数")]
	[WeatherHelpBox("颜色", "星星的整体颜色倾向\n单个星星的颜色基于这个颜色随机")]
	public Gradient starColor = new Gradient();

	[WeatherHelpBox("亮度", "星星的整体亮度", 0f, 0f, 1f, 4f)]
	public AnimationCurve starBrightness = new AnimationCurve(new Keyframe(0f, 2f), new Keyframe(1f, 2f));

	[WeatherHelpBox("密度", "星星的整体密度\n参数越大，星星越多", 0f, 0f, 1f, 1f)]
	public AnimationCurve starDensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("闪烁频率", "星星闪烁的频率\n参数越大,闪烁越快", 0f, 0f, 1f, 1f)]
	public AnimationCurve starBlinking = new AnimationCurve(new Keyframe(0f, 0.2f), new Keyframe(1f, 0.2f));

	[Header("贴图星星参数")]
	[WeatherHelpBox("贴图星星颜色", "星星的整体颜色倾向\n单个星星的颜色基于这个颜色随机")]
	public Gradient secondStarColor = new Gradient();

	[WeatherHelpBox("亮度", "星星的整体亮度", 0f, 0f, 1f, 100f)]
	public AnimationCurve starIntensity = new AnimationCurve(new Keyframe(0f, 10f), new Keyframe(1f, 10f));

	[WeatherHelpBox("垂直遮蔽", "地平线向上渐变", 0f, 0f, 1f, 1f)]
	public AnimationCurve secondVerticalFadeValue = new AnimationCurve(new Keyframe(0f, 0.1f), new Keyframe(1f, 0.1f));

	[Header("星云参数")]
	public Galaxy_Input galaxy = new Galaxy_Input();

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		StarOutput obj = output as StarOutput;
		obj.starColor = starColor.Evaluate(animTime);
		obj.starDensity = starDensity.Evaluate(animTime);
		obj.starBlinking = starBlinking.Evaluate(animTime);
		obj.starBrightness = starBrightness.Evaluate(animTime);
		obj.secondStarColor = secondStarColor.Evaluate(animTime);
		obj.starIntensity = starIntensity.Evaluate(animTime);
		obj.secondVerticalFadeValue = secondVerticalFadeValue.Evaluate(animTime);
		obj.galaxy.strength = galaxy.strength.Evaluate(animTime);
	}
}
