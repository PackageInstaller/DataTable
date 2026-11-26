using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SunInput : FunctionInput
{
	[CustomEnum("光源模式", "2023经典版：旧的双光源方案\n Sun2Moon：新的主光源方案", new string[] { }, new string[] { })]
	public ELightScrMode SourceMode;

	[Header("光源参数(2023经典版)")]
	[WeatherHelpBox("光源颜色", "太阳光源的颜色")]
	public Gradient lightColor = new Gradient
	{
		colorKeys = new GradientColorKey[3]
		{
			new GradientColorKey(new Color32(0, 0, 0, 0), 0.348f),
			new GradientColorKey(new Color32(142, 54, 34, byte.MaxValue), 0.515f),
			new GradientColorKey(new Color32(187, 187, 187, byte.MaxValue), 0.68f)
		}
	};

	[WeatherHelpBox("光源强度", "太阳光源的亮度", 0f, 0f, 1f, 8f)]
	public AnimationCurve lightIntensity = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.448f, 0f), new Keyframe(0.486f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("阴影程度", "太阳光源的阴影可见程度", 0f, 0f, 1f, 1f)]
	public AnimationCurve shadowIntensity = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[Header("太阳轨道参数(天气曲线)")]
	[WeatherHelpBox("水平位置", "天气曲线模式下的太阳水平位置", 0f, 0f, 1f, 360f)]
	public AnimationCurve m_angle = new AnimationCurve(new Keyframe(0f, 30f), new Keyframe(1f, 30f));

	[WeatherHelpBox("垂直位置偏移", "天气曲线模式下的太阳垂直位置偏移", 0f, -1f, 1f, 2f)]
	public AnimationCurve m_verticalOffset = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("延长黎明黄昏", "天气曲线模式下将太阳向地平线拉近", 0f, 0f, 1f, 4f)]
	public AnimationCurve m_extendDawnAndDust = new AnimationCurve(new Keyframe(0f, 4f), new Keyframe(1f, 4f));

	[WeatherHelpBox("轨道倾斜", "天气曲线模式下的太阳轨道倾斜", 0f, -85f, 1f, 170f)]
	public AnimationCurve m_inclination = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[Header("太阳参数")]
	[WeatherHelpBox("太阳大小", "仅表示太阳大小趋势\n参数越大, 太阳越大\n参数越小, 太阳越小\n", 0f, 0f, 1f, 200f)]
	public AnimationCurve sunDiskScale = new AnimationCurve(new Keyframe(0f, 20f), new Keyframe(1f, 20f));

	[WeatherHelpBox("太阳亮度", "太阳表面的亮度\n参数越大，太阳越亮，衰减范围也越大", 0f, 0f, 1f, 20f)]
	public AnimationCurve sunDiskIntensity = new AnimationCurve(new Keyframe(0f, 3f), new Keyframe(1f, 3f));

	[WeatherHelpBox("太阳不透明度", "太阳不透明度", 0f, 0f, 1f, 1f)]
	public AnimationCurve sunDiskOpacity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("太阳颜色", "太阳表面的颜色")]
	[GradientUsage(true)]
	public Gradient sunDiskColor = new Gradient();

	[Header("太阳晕光")]
	[WeatherHelpBox("太阳晕光大小", "太阳晕光的范围大小，指太阳周围一圈扩散出来的光晕\n 仅表示太阳晕光大小趋势", 0f, 0f, 1f, 200f)]
	public AnimationCurve sunHaloScale = new AnimationCurve(new Keyframe(0f, 20f), new Keyframe(1f, 20f));

	[WeatherHelpBox("太阳晕光强度", "太阳晕光的强度大小", 0f, 0f, 1f, 1f)]
	public AnimationCurve sunHaloIntensity = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("太阳晕光颜色", "太阳晕光的颜色")]
	public Gradient sunHaloColor = new Gradient();

	[Header("大气")]
	[WeatherHelpBox("散射亮度", "太阳影响天空大气的整体亮度\n参数越大，太阳越亮，天空也越亮\n \nSkybox使用TwoColorMode时此参数无效", 0f, 0f, 1f, 300f)]
	public AnimationCurve sunIntensity = new AnimationCurve(new Keyframe(0f, 100f), new Keyframe(1f, 100f));

	[Header("光束")]
	[WeatherHelpBox("阈值", "散射的阈值\n阈值越低,容易产生大气散射和光束")]
	public Gradient thresholdColor = new Gradient();

	[WeatherHelpBox("散射颜色", "散射的颜色")]
	public Gradient shaftColor = new Gradient();

	[WeatherHelpBox("散射亮度", "散射的亮度", 0f, 0f, 1f, 10f)]
	public AnimationCurve shaftIntensity = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("散射半径", "散射的范围\n半径越大,光束拉的越长", 0f, 0f, 1f, 10f)]
	public AnimationCurve shaftRadius = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("散射衰减", "衰减的范围\n低于1时，散射外围变模糊", 0f, 0f, 1f, 10f)]
	public AnimationCurve lightRadius = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[Header("镜头光晕")]
	[WeatherHelpBox("光晕强度", "镜头光晕的强度\n看向太阳时产生镜头光晕\n参数越大，光晕越强烈\n参数越小，光晕效果越弱", 0f, 0f, 1f, 10f)]
	public AnimationCurve lensFlareIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Header("屏幕Flare")]
	[CustomEnum("Flare模式", "None：关闭Flare\nWorldSpace：跟随太阳世界方向\nScreenSpace：使用屏幕方向", new string[] { }, new string[] { })]
	public FlareMode flareMode;

	[WeatherHelpBox("Flare光源方向 X", "Flare 使用的光源方向 X 分量\nWorldSpace 下会被太阳实时方向自动覆盖\nScreenSpace 下使用此静态方向", -1f, 1f, 1f, 1f)]
	public float lightDirX;

	[WeatherHelpBox("Flare光源方向 Y", "Flare 使用的光源方向 Y 分量\nWorldSpace 下会被太阳实时方向自动覆盖\nScreenSpace 下使用此静态方向", -1f, 1f, 1f, 1f)]
	public float lightDirY = -0.67f;

	[WeatherHelpBox("Flare光源方向 Z", "Flare 使用的光源方向 Z 分量\nWorldSpace 下会被太阳实时方向自动覆盖\nScreenSpace 下使用此静态方向", -1f, 1f, 1f, 1f)]
	public float lightDirZ = -0.74f;

	[WeatherHelpBox("Flare强度", "屏幕Flare后处理的整体强度\n跟随太阳方向\n参数为0时关闭Flare", 0f, 0f, 1f, 1f)]
	public AnimationCurve flareIntensity = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("Flare颜色", "Flare光晕的颜色")]
	[GradientUsage(true)]
	public Gradient flareColor = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}
	};

	[WeatherHelpBox("Flare阈值", "Flare衰减阈值\n阈值越大渐变越陡峭", 0f, 0f, 1f, 1f)]
	public AnimationCurve flareThreshold = new AnimationCurve(new Keyframe(0f, 0.2f), new Keyframe(1f, 0.2f));

	[WeatherHelpBox("Flare Remap Min", "Flare smoothstep 下限", 0f, 0f, 1f, 1f)]
	public AnimationCurve flareRemapMin = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("Flare Remap Max", "Flare smoothstep 上限", 0f, 0f, 1f, 1f)]
	public AnimationCurve flareRemapMax = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("Flare阴影强度", "屏幕Flare后处理产生的对角阴影强度\n参数为0时关闭阴影", 0f, 0f, 1f, 1f)]
	public AnimationCurve flareShadowIntensity = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("Flare阴影颜色", "Flare阴影的颜色")]
	public Gradient flareShadowColor = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.gray, 0f),
			new GradientColorKey(Color.gray, 1f)
		}
	};

	[WeatherHelpBox("Flare阴影阈值", "Flare阴影衰减阈值\n阈值越大渐变越陡峭", 0f, 0f, 1f, 1f)]
	public AnimationCurve flareShadowThreshold = new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 0.5f));

	[WeatherHelpBox("Flare阴影 Remap Min", "Flare阴影 smoothstep 下限", 0f, 0f, 1f, 1f)]
	public AnimationCurve flareShadowRemapMin = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("Flare阴影 Remap Max", "Flare阴影 smoothstep 上限", 0f, 0f, 1f, 1f)]
	public AnimationCurve flareShadowRemapMax = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		SunOutput obj = output as SunOutput;
		obj.SourceMode = SourceMode;
		obj.lightColor = lightColor.Evaluate(animTime);
		obj.lightIntensity = lightIntensity.Evaluate(animTime);
		obj.shadowIntensity = shadowIntensity.Evaluate(animTime);
		obj.m_angle = m_angle.Evaluate(animTime);
		obj.m_verticalOffset = m_verticalOffset.Evaluate(animTime);
		obj.m_extendDawnAndDust = m_extendDawnAndDust.Evaluate(animTime);
		obj.m_inclination = m_inclination.Evaluate(animTime);
		obj.sunIntensity = sunIntensity.Evaluate(animTime);
		obj.sunDiskScale = sunDiskScale.Evaluate(animTime);
		obj.sunDiskIntensity = sunDiskIntensity.Evaluate(animTime);
		obj.sunDiskOpacity = sunDiskOpacity.Evaluate(animTime);
		obj.sunDiskColor = sunDiskColor.Evaluate(animTime);
		obj.sunHaloColor = sunHaloColor.Evaluate(animTime);
		obj.sunHaloIntensity = sunHaloIntensity.Evaluate(animTime);
		obj.sunHaloScale = sunHaloScale.Evaluate(animTime);
		obj.shaftColor = shaftColor.Evaluate(animTime);
		obj.thresholdColor = thresholdColor.Evaluate(animTime);
		obj.shaftRadius = shaftRadius.Evaluate(animTime);
		obj.shaftIntensity = shaftIntensity.Evaluate(animTime);
		obj.lightRadius = lightRadius.Evaluate(animTime);
		obj.lensFlareIntensity = lensFlareIntensity.Evaluate(animTime);
		obj.flareMode = flareMode;
		obj.lightDirX = lightDirX;
		obj.lightDirY = lightDirY;
		obj.lightDirZ = lightDirZ;
		obj.flareIntensity = flareIntensity.Evaluate(animTime);
		obj.flareColor = flareColor.Evaluate(animTime);
		obj.flareThreshold = flareThreshold.Evaluate(animTime);
		obj.flareRemapMin = flareRemapMin.Evaluate(animTime);
		obj.flareRemapMax = flareRemapMax.Evaluate(animTime);
		obj.flareShadowIntensity = flareShadowIntensity.Evaluate(animTime);
		obj.flareShadowColor = flareShadowColor.Evaluate(animTime);
		obj.flareShadowThreshold = flareShadowThreshold.Evaluate(animTime);
		obj.flareShadowRemapMin = flareShadowRemapMin.Evaluate(animTime);
		obj.flareShadowRemapMax = flareShadowRemapMax.Evaluate(animTime);
	}
}
