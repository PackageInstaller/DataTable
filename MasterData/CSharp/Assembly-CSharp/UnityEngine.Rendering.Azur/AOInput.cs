using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class AOInput : FunctionInput
{
	[Header("环境光遮蔽参数")]
	[WeatherHelpBox("AO 程度", "AO显示的可见程度")]
	public AnimationCurve sceneStrength = new AnimationCurve
	{
		keys = new Keyframe[2]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1f)
		}
	};

	[WeatherHelpBox("植被 AO 程度", "AO显示的可见程度")]
	public AnimationCurve plantStrength = new AnimationCurve
	{
		keys = new Keyframe[2]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1f)
		}
	};

	[WeatherHelpBox("AO 颜色", "AO的颜色\n一般AO颜色应当偏暗一些")]
	public Gradient color = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.black, 0f),
			new GradientColorKey(Color.black, 1f)
		}
	};

	[WeatherHelpBox("高质量 AO 扩散", "在高质量和超高质量下AO扩散的范围")]
	public AnimationCurve highQualityRadius = new AnimationCurve
	{
		keys = new Keyframe[2]
		{
			new Keyframe(0f, 8f),
			new Keyframe(1f, 8f)
		}
	};

	[Header("调色参数")]
	[WeatherHelpBox("AO 色相", "调整AO颜色的色相")]
	public AnimationCurve hue = new AnimationCurve
	{
		keys = new Keyframe[2]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1f)
		}
	};

	[WeatherHelpBox("AO 饱和度", "调整AO颜色的饱和度")]
	public AnimationCurve saturation = new AnimationCurve
	{
		keys = new Keyframe[2]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1f)
		}
	};

	[WeatherHelpBox("AO 明度", "调整AO颜色的明度")]
	public AnimationCurve value = new AnimationCurve
	{
		keys = new Keyframe[2]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1f)
		}
	};

	public override void Evaluate(FunctionOutput o, float animTime)
	{
		AOOutput obj = o as AOOutput;
		obj.plantStrength = plantStrength.Evaluate(animTime);
		obj.sceneStrength = sceneStrength.Evaluate(animTime);
		obj.color = color.Evaluate(animTime);
		obj.hue = hue.Evaluate(animTime);
		obj.saturation = saturation.Evaluate(animTime);
		obj.value = value.Evaluate(animTime);
		obj.highQualityRadius = highQualityRadius.Evaluate(animTime);
	}
}
