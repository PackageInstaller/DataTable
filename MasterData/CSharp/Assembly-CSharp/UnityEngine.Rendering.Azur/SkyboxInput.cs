using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SkyboxInput : FunctionInput
{
	[HideInInspector]
	public string[] enumlist = new string[1] { "evLightingMode" };

	[Header("散射参数")]
	[WeatherHelpBox("大气散射强度", "控制整体大气的散射强度\n强度越高，天空受大气影响越强烈，颜色会越倾向大气散射颜色\n反之，天空受大气影响越弱，颜色越倾向太阳颜色，整体天空逐渐变暗\n太阳的位置也同时影响天空亮度和颜色", 0f, -15f, 1f, 30f)]
	public AnimationCurve scattering = new AnimationCurve(new Keyframe(0f, 10.1635f), new Keyframe(0.3881807f, 2.081592f), new Keyframe(0.5f, -9.791998f), new Keyframe(0.5866666f, 2.632311f), new Keyframe(1f, 11f));

	[WeatherHelpBox("大气散射颜色", "控制整体大气的散射强度\n强度越高，天空受大气影响越强烈，颜色会越倾向大气散射颜色\n反之，天空受大气影响越弱，颜色越倾向太阳颜色，整体天空逐渐变暗\n太阳的位置也同时影响天空亮度和颜色")]
	public Gradient scatteringColor = new Gradient();

	[Tooltip("地平线颜色, 非物理, 用于调整太阳在地平线的形状")]
	[WeatherHelpBox("近地平线范围", "近地平线受太阳影响，产生的散射太阳颜色的范围\n当太阳临近地平线时，地平线周围出会出现黄色光亮(夕阳)，这个值控制黄色光亮从地平线延申到正上方的范围\n值越大，整体天空越偏黄\n建议只在黎明和黄昏时，调大该值", 0f, 0f, 1f, 6f)]
	public AnimationCurve horizonColor = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.58f, 4f), new Keyframe(1f, 0f));

	[Header("整体调色")]
	[WeatherHelpBox("天空亮度", "整体的天空亮度", 0f, 0f, 1f, 1f)]
	public AnimationCurve skyLuminence = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.06470674f, 0.2918098f), new Keyframe(0.5f, 0.2f), new Keyframe(0.62f, 0.1f), new Keyframe(1f, 0.1f));

	[WeatherHelpBox("天空颜色对比度", "整体的天空颜色的渐变\n这是一个抽象值，并不是明确的对比度\n值越大，天空的亮暗越明显，越高的天空越暗，太阳越亮（视觉变大）\n反之，天空的亮暗越统一，太阳越小", 0f, 0f, 1f, 5f)]
	public AnimationCurve skyColorPower = new AnimationCurve(new Keyframe(0f, 1.349808f), new Keyframe(0.5f, 1.4f), new Keyframe(1f, 1.4f));

	[Header("环境光参数")]
	[CustomEnum("环境光模式", "选择场景环境光的来源\nSkybox：天空盒\nTrilight：三级色阶\nFlat：固定颜色\nCustom：自定义", new string[] { "skyColor", "equatorColor", "groundColor", "mobileSkyColor", "mobileEquatorColor", "mobileGroundColor" }, new string[] { "evLighting" }, new string[] { "evLighting", "equatorColor", "groundColor", "mobileSkyColor", "mobileEquatorColor", "mobileGroundColor" }, new string[] { "evLighting", "skyColor", "equatorColor", "groundColor", "mobileSkyColor", "mobileEquatorColor", "mobileGroundColor" })]
	public AmbientMode evLightingMode = AmbientMode.Trilight;

	[WeatherHelpBox("天空颜色", "控制整体天空颜色")]
	public Gradient skyColor = new Gradient
	{
		colorKeys = new GradientColorKey[1]
		{
			new GradientColorKey(new Color32(54, 58, 66, byte.MaxValue), 0f)
		}
	};

	[WeatherHelpBox("赤道颜色", "场景内物体暗部受天空反射的环境色\n主要控制场景物体暗部的颜色偏向")]
	public Gradient equatorColor = new Gradient
	{
		colorKeys = new GradientColorKey[1]
		{
			new GradientColorKey(new Color32(29, 32, 34, byte.MaxValue), 0f)
		}
	};

	[WeatherHelpBox("地面颜色", "模拟当前环境，环境光受地面反射后，映射在场景上的颜色\n物体表面和垂直方向的角度越大，受地面反射颜色越明显\n视觉表现上，场景物体的暗处（越暗越明显）变亮")]
	public Gradient groundColor = new Gradient
	{
		colorKeys = new GradientColorKey[1]
		{
			new GradientColorKey(new Color32(12, 11, 9, byte.MaxValue), 0f)
		}
	};

	[WeatherHelpBox("Mobile天空颜色", "Mobile专用天空颜色，仅在Mobile渲染管线下生效")]
	public Gradient mobileSkyColor = new Gradient
	{
		colorKeys = new GradientColorKey[1]
		{
			new GradientColorKey(new Color32(54, 58, 66, byte.MaxValue), 0f)
		}
	};

	[WeatherHelpBox("Mobile赤道颜色", "Mobile专用赤道颜色，仅在Mobile渲染管线下生效")]
	public Gradient mobileEquatorColor = new Gradient
	{
		colorKeys = new GradientColorKey[1]
		{
			new GradientColorKey(new Color32(29, 32, 34, byte.MaxValue), 0f)
		}
	};

	[WeatherHelpBox("Mobile地面颜色", "Mobile专用地面颜色，仅在Mobile渲染管线下生效")]
	public Gradient mobileGroundColor = new Gradient
	{
		colorKeys = new GradientColorKey[1]
		{
			new GradientColorKey(new Color32(12, 11, 9, byte.MaxValue), 0f)
		}
	};

	[WeatherHelpBox("环境光强度", "控制场景内环境光的强度\n当环境光模式是skybox时才有效", 0f, 0f, 1f, 8f)]
	public AnimationCurve evLighting = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Header("自定义天空颜色（Two Color Mode）")]
	[WeatherHelpBox("天顶角颜色", "大气临近天顶(最上方)时的颜色\n自定义大气颜色，由地平线颜色(HorizonColor)和天顶角颜色(ZenithColor插值得到)")]
	public Gradient zenithTint = new Gradient
	{
		colorKeys = new GradientColorKey[1]
		{
			new GradientColorKey(new Color32(50, 50, byte.MaxValue, byte.MaxValue), 0f)
		}
	};

	[WeatherHelpBox("地平线颜色", "大气临近地平线时的颜色\n自定义大气颜色，由地平线颜色(HorizonColor)和天顶角颜色(ZenithColor插值得到)")]
	public Gradient horizonTint = new Gradient
	{
		colorKeys = new GradientColorKey[1]
		{
			new GradientColorKey(new Color32(50, 155, byte.MaxValue, byte.MaxValue), 0f)
		}
	};

	[WeatherHelpBox("插值位置", "地平线颜色和天顶角颜色的分隔位置\n在此位置以下时，是地平线颜色，在此位置以上时，是天顶角颜色", 0f, 0f, 1f, 1f)]
	public AnimationCurve position = new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 0.5f));

	[WeatherHelpBox("插值位置柔和度", "自定义地平线切换到天顶角过度区域的大小\n值越大，地平线颜色和天顶角颜色的混合区域越大，整体变化越柔和，边界感越弱", 0f, 0f, 1f, 1f)]
	public AnimationCurve transition = new AnimationCurve(new Keyframe(0f, 0.1f), new Keyframe(1f, 0.1f));

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		SkyboxOutput obj = output as SkyboxOutput;
		obj.scattering = scattering.Evaluate(animTime);
		obj.scatteringColor = scatteringColor.Evaluate(animTime);
		obj.horizonPower = horizonColor.Evaluate(animTime);
		obj.skyLuminence = skyLuminence.Evaluate(animTime);
		obj.skyColorPower = skyColorPower.Evaluate(animTime);
		obj.skyColor = skyColor.Evaluate(animTime);
		obj.equatorColor = equatorColor.Evaluate(animTime);
		obj.groundColor = groundColor.Evaluate(animTime);
		obj.mobileSkyColor = mobileSkyColor.Evaluate(animTime);
		obj.mobileEquatorColor = mobileEquatorColor.Evaluate(animTime);
		obj.mobileGroundColor = mobileGroundColor.Evaluate(animTime);
		obj.horizonTint = horizonTint.Evaluate(animTime);
		obj.zenithTint = zenithTint.Evaluate(animTime);
		obj.position = position.Evaluate(animTime);
		obj.transition = transition.Evaluate(animTime);
		obj.evLightingMode = evLightingMode;
	}
}
