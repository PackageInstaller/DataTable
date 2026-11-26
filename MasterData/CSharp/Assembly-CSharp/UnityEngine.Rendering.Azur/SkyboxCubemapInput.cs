using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SkyboxCubemapInput : FunctionInput
{
	public enum CubemapBlendMode
	{
		[InspectorName("单图")]
		SingleTexture,
		[InspectorName("日夜混合")]
		DayNightBlend
	}

	public enum SkyboxAmbientMode
	{
		[InspectorName("Skybox")]
		Skybox,
		[InspectorName("Trilight")]
		Trilight,
		[InspectorName("Flat")]
		Flat
	}

	[HideInInspector]
	public string[] enumlist = new string[2] { "blendMode", "ambientMode" };

	[Header("Cubemap")]
	[CustomEnum("贴图模式", "单图：仅使用一张 Cubemap\n日夜混合：使用白天/夜晚两张 Cubemap 按曲线平滑切换", new string[] { "dayTexture", "nightTexture", "dayNightBlend" }, new string[] { "texture" })]
	public CubemapBlendMode blendMode;

	[HideInInspector]
	public bool useDayNightBlend;

	[HideInInspector]
	public bool migratedLegacyBlendMode;

	[HideInInspector]
	public AmbientMode evLightingMode = AmbientMode.Trilight;

	[HideInInspector]
	public bool migratedLegacyAmbientMode;

	[WeatherHelpBox("单图贴图", "贴图模式为“单图”时使用该 Cubemap")]
	public Cubemap texture;

	[WeatherHelpBox("白天贴图", "贴图模式为“日夜混合”时的白天 Cubemap")]
	public Cubemap dayTexture;

	[WeatherHelpBox("夜晚贴图", "贴图模式为“日夜混合”时的夜晚 Cubemap")]
	public Cubemap nightTexture;

	[WeatherHelpBox("日夜混合曲线", "0=夜晚，1=白天。X 轴为天气系统 animTime", 0f, 0f, 1f, 1f)]
	public AnimationCurve dayNightBlend = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 0.5f), new Keyframe(1f, 1f));

	[Header("显示设置")]
	[WeatherHelpBox("颜色偏移", "控制天空盒整体色调")]
	public Gradient tintColor = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}
	};

	[WeatherHelpBox("曝光", "控制天空盒曝光", 0f, 0f, 1f, 8f)]
	public AnimationCurve exposure = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("旋转", "控制天空盒水平旋转角度", 0f, 0f, 1f, 360f)]
	public AnimationCurve rotation = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[Header("环境光参数")]
	[CustomEnum("环境光模式", "选择场景环境光的来源\nSkybox：天空盒\nTrilight：三级色阶\nFlat：固定颜色", new string[] { "skyColor", "equatorColor", "groundColor", "mobileSkyColor", "mobileEquatorColor", "mobileGroundColor" }, new string[] { "evLighting" }, new string[] { "evLighting", "equatorColor", "groundColor", "mobileSkyColor", "mobileEquatorColor", "mobileGroundColor" })]
	public SkyboxAmbientMode ambientMode = SkyboxAmbientMode.Trilight;

	[WeatherHelpBox("天空颜色", "控制整体天空颜色")]
	public Gradient skyColor = new Gradient
	{
		colorKeys = new GradientColorKey[1]
		{
			new GradientColorKey(new Color32(54, 58, 66, byte.MaxValue), 0f)
		}
	};

	[WeatherHelpBox("赤道颜色", "场景内物体暗部受天空反射的环境色")]
	public Gradient equatorColor = new Gradient
	{
		colorKeys = new GradientColorKey[1]
		{
			new GradientColorKey(new Color32(29, 32, 34, byte.MaxValue), 0f)
		}
	};

	[WeatherHelpBox("地面颜色", "模拟当前环境，环境光受地面反射后映射在场景上的颜色")]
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

	[WeatherHelpBox("环境光强度", "控制场景内环境光强度（Skybox 模式下有效）", 0f, 0f, 1f, 8f)]
	public AnimationCurve evLighting = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Header("功能开关")]
	[WeatherHelpBox("显示太阳", "是否显示太阳")]
	public bool showSunDisk;

	[WeatherHelpBox("雾效", "是否开启雾效")]
	public bool enableFog = true;

	[WeatherHelpBox("去掉Tonemapping", "是否对天空盒颜色计算去掉Tonemapping")]
	public bool enableLuminanceInverse = true;

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		if (output is SkyboxCubemapOutput skyboxCubemapOutput)
		{
			skyboxCubemapOutput.tintColor = tintColor.Evaluate(animTime);
			skyboxCubemapOutput.exposure = ((exposure == null) ? 1f : exposure.Evaluate(animTime));
			skyboxCubemapOutput.rotation = ((rotation == null) ? 0f : rotation.Evaluate(animTime));
			if (!migratedLegacyAmbientMode)
			{
				ambientMode = evLightingMode switch
				{
					AmbientMode.Skybox => SkyboxAmbientMode.Skybox, 
					AmbientMode.Flat => SkyboxAmbientMode.Flat, 
					_ => SkyboxAmbientMode.Trilight, 
				};
				migratedLegacyAmbientMode = true;
			}
			skyboxCubemapOutput.evLightingMode = (evLightingMode = ambientMode switch
			{
				SkyboxAmbientMode.Skybox => AmbientMode.Skybox, 
				SkyboxAmbientMode.Flat => AmbientMode.Flat, 
				_ => AmbientMode.Trilight, 
			});
			skyboxCubemapOutput.skyColor = skyColor.Evaluate(animTime);
			skyboxCubemapOutput.equatorColor = equatorColor.Evaluate(animTime);
			skyboxCubemapOutput.groundColor = groundColor.Evaluate(animTime);
			skyboxCubemapOutput.mobileSkyColor = mobileSkyColor.Evaluate(animTime);
			skyboxCubemapOutput.mobileEquatorColor = mobileEquatorColor.Evaluate(animTime);
			skyboxCubemapOutput.mobileGroundColor = mobileGroundColor.Evaluate(animTime);
			skyboxCubemapOutput.evLighting = ((evLighting == null) ? 1f : evLighting.Evaluate(animTime));
			bool flag = blendMode == CubemapBlendMode.DayNightBlend;
			if (!migratedLegacyBlendMode && !flag && useDayNightBlend)
			{
				flag = true;
				blendMode = CubemapBlendMode.DayNightBlend;
			}
			migratedLegacyBlendMode = true;
			useDayNightBlend = flag;
			skyboxCubemapOutput.texture = texture;
			skyboxCubemapOutput.dayTexture = dayTexture;
			skyboxCubemapOutput.nightTexture = nightTexture;
			skyboxCubemapOutput.useDayNightBlend = flag;
			skyboxCubemapOutput.dayNightBlend = ((dayNightBlend == null) ? Mathf.Clamp01(animTime) : Mathf.Clamp01(dayNightBlend.Evaluate(animTime)));
			skyboxCubemapOutput.showSunDisk = showSunDisk;
			skyboxCubemapOutput.enableFog = enableFog;
			skyboxCubemapOutput.enableLuminanceInverse = enableLuminanceInverse;
		}
	}
}
