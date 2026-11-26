using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class GlobalElementInput : FunctionInput
{
	[Header("全局阴影颜色")]
	[WeatherHelpBox("阴影边缘颜色", "阴影边缘的颜色倾向")]
	public Gradient shadowEdgeColor = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(new Color32(128, 128, 128, byte.MaxValue), 0f),
			new GradientColorKey(new Color32(128, 128, 128, byte.MaxValue), 1f)
		}
	};

	[WeatherHelpBox("阴影颜色倾向", "全局阴影颜色倾向")]
	public Gradient shadowColor = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}
	};

	[Header("全局自发光")]
	[WeatherHelpBox("自发光强度", "全局自发光强度\n包含特效的自发光", 0f, 0f, 1f, 1f)]
	public AnimationCurve eFadeIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Header("全局校色")]
	[WeatherHelpBox("阴影", "阴影的整体颜色倾向\n默认0.5")]
	public Gradient splitToningShadows = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(new Color32(128, 128, 128, 128), 0f),
			new GradientColorKey(new Color32(128, 128, 128, 128), 1f)
		}
	};

	[WeatherHelpBox("高光", "高光的整体颜色倾向\n默认0.5")]
	public Gradient splitToningHighlights = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(new Color32(128, 128, 128, 128), 0f),
			new GradientColorKey(new Color32(128, 128, 128, 128), 1f)
		}
	};

	[WeatherHelpBox("白平衡", "整体的白平衡调整\n默认0", 0f, -100f, 1f, 200f)]
	public AnimationCurve splitToningBalance = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[Header("Billboard全局调整")]
	[WeatherHelpBox("Billboard亮度", "目前针对场景中的BakedBillboard对象进行整体的亮度调整", 0f, 0f, 1f, 1f)]
	public AnimationCurve bakedBrightness = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		GlobalElementOutput obj = output as GlobalElementOutput;
		obj.shadowEdgeColor = shadowEdgeColor.Evaluate(animTime);
		obj.shadowColor = shadowColor.Evaluate(animTime);
		obj.eFadeIntensity = eFadeIntensity.Evaluate(animTime);
		obj.splitToningShadows = splitToningShadows.Evaluate(animTime);
		obj.splitToningHighlights = splitToningHighlights.Evaluate(animTime);
		obj.splitToningBalance = splitToningBalance.Evaluate(animTime);
		obj.bakedBrightness = bakedBrightness.Evaluate(animTime);
	}
}
