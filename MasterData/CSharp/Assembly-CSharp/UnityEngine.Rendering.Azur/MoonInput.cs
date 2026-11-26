using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class MoonInput : FunctionInput
{
	[Header("光源参数(2023经典版)")]
	[WeatherHelpBox("光源颜色", "月亮光源的颜色")]
	public Gradient moonlightColor = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(new Color32(87, 129, 191, byte.MaxValue), 0f),
			new GradientColorKey(new Color32(87, 129, 191, byte.MaxValue), 1f)
		}
	};

	[WeatherHelpBox("光源强度", "月亮光源的亮度", 0f, 0f, 1f, 8f)]
	public AnimationCurve moonlightIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.1826f, 1f), new Keyframe(0.5f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("阴影程度", "月亮光源的阴影可见程度", 0f, 0f, 1f, 1f)]
	public AnimationCurve moonshadowIntensity = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[Header("月亮轨道参数(天气曲线)")]
	[WeatherHelpBox("水平位置", "天气曲线模式下的月亮水平位置", 0f, 0f, 1f, 360f)]
	public AnimationCurve m_angle = new AnimationCurve(new Keyframe(0f, 15f), new Keyframe(1f, 15f));

	[WeatherHelpBox("垂直位置偏移", "天气曲线模式下的月亮垂直位置偏移", 0f, -1f, 1f, 2f)]
	public AnimationCurve m_verticalOffset = new AnimationCurve(new Keyframe(0f, -0.3f), new Keyframe(1f, -0.3f));

	[WeatherHelpBox("轨道偏移", "天气曲线模式下月亮出现时间的轨道偏移", 0f, 0f, 1f, 1f)]
	public AnimationCurve m_orbitOffset = new AnimationCurve(new Keyframe(0f, 0.015f), new Keyframe(1f, 0.015f));

	[WeatherHelpBox("轨道倾斜", "天气曲线模式下的月亮轨道倾斜", 0f, -85f, 1f, 170f)]
	public AnimationCurve m_inclination = new AnimationCurve(new Keyframe(0f, 35f), new Keyframe(1f, 35f));

	[Header("月面参数")]
	[WeatherHelpBox("月面大小", "月面的尺寸大小", 0f, 100f)]
	public float moonRadius = 4f;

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
	public AnimationCurve moonIntensity = new AnimationCurve(new Keyframe(0f, 0.75f), new Keyframe(1f, 5f));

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

	[Header("光束")]
	[WeatherHelpBox("阈值", "散射的阈值\n阈值越低,容易产生大气散射和光束")]
	public Gradient thresholdColor = new Gradient();

	[WeatherHelpBox("散射颜色", "散射的颜色")]
	public Gradient shaftColor = new Gradient();

	[WeatherHelpBox("散射亮度", "散射的亮度", 0f, 0f, 1f, 2f)]
	public AnimationCurve shaftIntensity = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("散射半径", "散射的范围\n半径越大,光束拉的越长", 0f, 0f, 1f, 10f)]
	public AnimationCurve shaftRadius = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("散射衰减", "衰减的范围\n低于1时，散射外围变模糊", 0f, 0f, 1f, 10f)]
	public AnimationCurve lightRadius = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[HideInInspector]
	[Curve(0f, 0f, 1f, 1f)]
	public AnimationCurve lightSwitch = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		MoonOutput obj = output as MoonOutput;
		obj.lightColor = moonlightColor.Evaluate(animTime);
		obj.lightIntensity = moonlightIntensity.Evaluate(animTime);
		obj.shadowIntensity = moonshadowIntensity.Evaluate(animTime);
		obj.m_angle = m_angle.Evaluate(animTime);
		obj.m_verticalOffset = m_verticalOffset.Evaluate(animTime);
		obj.m_orbitOffset = m_orbitOffset.Evaluate(animTime);
		obj.m_inclination = m_inclination.Evaluate(animTime);
		obj.moonRadius = moonRadius;
		obj.moonIntensity = moonIntensity.Evaluate(animTime);
		obj.moonContrast = moonContrast.Evaluate(animTime);
		obj.moonColor = moonColor.Evaluate(animTime);
		obj.moonAtmosColor = moonAtmosColor.Evaluate(animTime);
		obj.moonAtmosSpread = moonAtmosSpread.Evaluate(animTime);
		obj.moonAtmosIntensity = moonAtmosIntensity.Evaluate(animTime);
		obj.shaftColor = shaftColor.Evaluate(animTime);
		obj.thresholdColor = thresholdColor.Evaluate(animTime);
		obj.shaftRadius = shaftRadius.Evaluate(animTime);
		obj.shaftIntensity = shaftIntensity.Evaluate(animTime);
		obj.lightRadius = lightRadius.Evaluate(animTime);
		obj.lightSwitch = lightSwitch.Evaluate(animTime);
	}
}
