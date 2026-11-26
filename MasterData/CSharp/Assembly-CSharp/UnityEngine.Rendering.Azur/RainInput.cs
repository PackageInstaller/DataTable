using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class RainInput : FunctionInput
{
	[Header("降雨参数")]
	[WeatherHelpBox("降雨强度", "降水的强度\n强度越高,雨滴越密", 0f, 0f, 1f, 1f)]
	public AnimationCurve strength = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("雨滴颜色(低)", "低空的雨滴颜色\n雨滴离地面越近，越倾向此颜色")]
	public Gradient color1 = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}
	};

	[WeatherHelpBox("雨滴颜色(高)", "高空的雨滴颜色\n雨滴离地面越远，越倾向此颜色")]
	public Gradient color2 = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}
	};

	[Header("全局交互")]
	[WeatherHelpBox("表面湿度", "场景表面的湿度\n参数越大，场景质感越湿润", 0f, 0f, 1f, 1f)]
	public AnimationCurve wetSurface = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		RainOutput obj = output as RainOutput;
		obj.strength = strength.Evaluate(animTime);
		obj.wetSurface = wetSurface.Evaluate(animTime);
		obj.color1 = color1.Evaluate(animTime);
		obj.color2 = color2.Evaluate(animTime);
	}
}
