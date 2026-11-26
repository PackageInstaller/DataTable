using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class MoonDiskInput
{
	[Header("月面参数")]
	[WeatherHelpBox("月面大小", "月面的尺寸大小", 0f, 100f)]
	public float moonRadius = 0.8f;

	[WeatherHelpBox("月面颜色", "月球表面的颜色倾向")]
	public Gradient moonColor = new Gradient
	{
		colorKeys = new GradientColorKey[1]
		{
			new GradientColorKey(new Color32(0, 111, 191, 0), 0f)
		}
	};

	[WeatherHelpBox("月面对比度", "月球表面的对比度\n对比度越大，月球表面痕迹越明显\n贴图通道 R->G 插值", 0f, 0f, 1f, 1f)]
	public AnimationCurve moonContrast = new AnimationCurve(new Keyframe(0f, 0.75f), new Keyframe(1f, 0f));

	[WeatherHelpBox("月面亮度", "月球表面的亮度", 0f, 0f, 1f, 10f)]
	public AnimationCurve moonIntensity = new AnimationCurve(new Keyframe(0f, 0.75f), new Keyframe(0.49f, 0.35f), new Keyframe(0.52f, 0f), new Keyframe(1f, 0f));

	[Header("扩散")]
	[WeatherHelpBox("散射颜色", "月亮向周围均匀扩散的颜色")]
	public Gradient moonAtmosColor = new Gradient
	{
		colorKeys = new GradientColorKey[1]
		{
			new GradientColorKey(new Color32(0, 110, 191, 0), 0f)
		}
	};

	[WeatherHelpBox("散射范围", "月亮向周围均匀扩散的范围", 0f, 0f, 1f, 25f)]
	public AnimationCurve moonAtmosSpread = new AnimationCurve(new Keyframe(0f, 5f), new Keyframe(1f, 0f));

	[WeatherHelpBox("散射强度", "月亮向周围均匀扩散的强度", 0f, 0f, 1f, 10f)]
	public AnimationCurve moonAtmosIntensity = new AnimationCurve(new Keyframe(0f, 2f), new Keyframe(1f, 0f));
}
