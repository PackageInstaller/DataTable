using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class CustomLayerCloud_Input
{
	[Header("颜色")]
	[WeatherHelpBox("亮部颜色", "调整云层亮部的颜色")]
	public Gradient lightColor = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}
	};

	[WeatherHelpBox("暗部颜色", "调整云层暗部的颜色")]
	public Gradient extinctionColor = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}
	};

	[WeatherHelpBox("整体颜色", "调整云层整体的颜色倾向")]
	public Gradient tintColor = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}
	};

	[Header("光源透光")]
	[WeatherHelpBox("光源透光强度", "控制光源在云层亮部的透光强度", 0f, 0f, 1f, 10f)]
	public AnimationCurve lightTransmitIntensity = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("光源透光范围", "控制光源在云层亮部的透光范围", 0f, 0f, 1f, 500f)]
	public AnimationCurve lightTransmitRange = new AnimationCurve(new Keyframe(0f, 100f), new Keyframe(1f, 100f));

	[Header("不透明度")]
	[WeatherHelpBox("Layer0 不透明度", "控制Layer_0云层的不透明度", 0f, 0f, 1f, 1f)]
	public AnimationCurve alpha_0 = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("Layer1 不透明度", "控制Layer_1云层的不透明度", 0f, 0f, 1f, 1f)]
	public AnimationCurve alpha_1 = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("Layer2 不透明度", "控制Layer_2云层的不透明度", 0f, 0f, 1f, 1f)]
	public AnimationCurve alpha_2 = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Header("雾的影响")]
	[WeatherHelpBox("Layer0 雾强度", "控制Layer_0云层受雾影响的程度\n雾强度越高, 云层越朦胧", 0f, 0f, 1f, 1f)]
	public AnimationCurve fogIntensity_0 = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("Layer1 雾强度", "控制Layer_1云层受雾影响的程度\n雾强度越高，云层越朦胧", 0f, 0f, 1f, 1f)]
	public AnimationCurve fogIntensity_1 = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("Layer2 雾强度", "控制Layer_2云层受雾影响的程度\n雾强度越高，云层越朦胧", 0f, 0f, 1f, 1f)]
	public AnimationCurve fogIntensity_2 = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public void Evaluate(CustomLayerCloud_Output output, float animTime)
	{
		output.alpha_0 = alpha_0.Evaluate(animTime);
		output.alpha_1 = alpha_1.Evaluate(animTime);
		output.alpha_2 = alpha_2.Evaluate(animTime);
		output.lightColor = lightColor.Evaluate(animTime);
		output.extinctionColor = extinctionColor.Evaluate(animTime);
		output.tintColor = tintColor.Evaluate(animTime);
		output.fogIntensity_0 = fogIntensity_0.Evaluate(animTime);
		output.fogIntensity_1 = fogIntensity_1.Evaluate(animTime);
		output.fogIntensity_2 = fogIntensity_2.Evaluate(animTime);
		output.lightTransmitRange = lightTransmitRange.Evaluate(animTime);
		output.lightTransmitIntensity = lightTransmitIntensity.Evaluate(animTime);
	}
}
