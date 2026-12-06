using System.Collections.Generic;
using UnityEngine;

public class WeatherAsset : ScriptableObject
{
	[Header("天气类型")]
	public WeatherType weatherType;

	[Header("是否控制主光?")]
	public bool mainLightSwitch = true;

	[Header("主光角度")]
	public Vector3 directionalLightAngle;

	[Header("主光强度（太阳）")]
	public AnimationCurve sunLightIntensity = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("主光颜色（太阳）")]
	public Gradient sunLightColor;

	[Header("雨天主光强度（太阳）")]
	public AnimationCurve rainySunLightIntensity = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("雨天主光颜色（太阳）")]
	public Gradient rainySunLightColor;

	[Header("副光强度（月亮）")]
	public AnimationCurve moonLightIntensity = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("副光颜色（月亮）")]
	public Gradient moonLightColor;

	[Header("系统环境Sky Color")]
	public Gradient environmentSkyColor;

	[Header("系统环境Equator Color")]
	public Gradient environmentEquatorColor;

	[Header("系统环境Ground Color")]
	public Gradient environmentGroundColor;

	[Header("白天天空颜色")]
	public Gradient daySkyTint;

	[Header("夜晚天空颜色")]
	public Gradient nightSkyTint;

	[Header("地面颜色")]
	public Gradient groundColor;

	[Header("大气厚度")]
	public AnimationCurve atmosphereThickness = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("曝光强度")]
	public AnimationCurve exposureIntensity = AnimationCurve.Constant(0f, 1f, 1.3f);

	[Header("开启HDRI与背景混合")]
	public bool HDRIMixOpen = true;

	[Header("HDRI与背景混合系数")]
	public AnimationCurve HDRIMix = AnimationCurve.Constant(0f, 1f, 0f);

	[Header("HDRI强度")]
	public AnimationCurve HDRIIntensity = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("与下一个HDRI混合系数")]
	public AnimationCurve TwoHDRIBlend = AnimationCurve.Constant(0f, 1f, 0f);

	[Header("HDRI贴图")]
	public Cubemap HDRIMap;

	[Header("是否控制星辰?")]
	public bool starSwitch = true;

	[Header("星辰消失")]
	public AnimationCurve starFadeCurve = AnimationCurve.Constant(0f, 1f, 0.75f);

	[Header("星辰速度")]
	public AnimationCurve starSpeedCurve = AnimationCurve.Constant(0f, 1f, 0.02f);

	[Header("是否控制地平线?")]
	public bool horizonSwitch = true;

	[Header("地平线垂直位移")]
	public AnimationCurve horizonOffsetYCurve = AnimationCurve.Constant(0f, 1f, 0f);

	[Header("地平线强度")]
	public AnimationCurve horizonIntensityCurve = AnimationCurve.Constant(0f, 1f, 0.5f);

	[Header("白天地平线颜色")]
	public Gradient dayHorizonColor;

	[Header("夜晚地平线颜色")]
	public Gradient nightHorizonColor;

	[Header("是否控制太阳和月亮?")]
	public bool sunMoonSwitch = true;

	[Header("天空盒太阳颜色")]
	public Gradient sunColor;

	[Header("天空盒太阳颜色HDR强度")]
	public AnimationCurve sunIntensityCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("天空盒太阳半径")]
	public AnimationCurve sunRadiusCurve = AnimationCurve.Constant(0f, 1f, 0.08f);

	[Header("天空盒太阳光晕")]
	public AnimationCurve sunHaloCurve = AnimationCurve.Constant(0f, 1f, 0.5f);

	[Header("天空盒月亮大小")]
	public AnimationCurve moonSizeCurve = AnimationCurve.Constant(0f, 1f, 0.04f);

	[Header("天空盒月亮形状")]
	public AnimationCurve moonShapeCurve = AnimationCurve.Constant(0f, 1f, -0.02f);

	[Header("天空盒月亮颜色")]
	public Gradient moonColor;

	[Header("天空盒月亮强度")]
	public AnimationCurve moonIntensityCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("天空盒月相")]
	public AnimationCurve moonPhase = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("天空盒月亮贴图")]
	public List<Texture> moonTextureList = new List<Texture>();

	[Header("是否控制噪声?")]
	public bool noiseSwitch = true;

	[Header("基础噪点强度")]
	public AnimationCurve baseNoiseScaleCurve = AnimationCurve.Constant(0f, 1f, 0.5f);

	[Header("第二噪点强度")]
	public AnimationCurve secondaryNoiseScaleCurve = AnimationCurve.Constant(0f, 1f, 0.5f);

	[Header("扭曲强度")]
	public AnimationCurve distortScaleCurve = AnimationCurve.Constant(0f, 1f, 0.5f);

	[Header("是否控制云层?")]
	public bool cloudSwitch = true;

	[Header("云层边缘光")]
	public Gradient cloudRimColor;

	[Header("云层边缘光HDR强度")]
	public AnimationCurve cloudRimHdrCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("云层中间色")]
	public Gradient cloudMiddleColor;

	[Header("云层最暗处")]
	public Gradient cloudDarkColor;

	[Header("云额外附加")]
	public AnimationCurve extraCloudCurve = AnimationCurve.Constant(0f, 1f, 0f);

	[Header("云强度")]
	public AnimationCurve cloudCutoffCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("云层范围")]
	public AnimationCurve cloudRangeCurve = AnimationCurve.Constant(0f, 1f, 0.5f);

	[Header("云暗部范围")]
	public AnimationCurve cloudDarkRangeCurve = AnimationCurve.Constant(0f, 1f, 0.2f);

	[Header("云流动速度")]
	public AnimationCurve cloudSpeedCurve = AnimationCurve.Constant(0f, 1f, 0.5f);

	[Header("云亮度")]
	public AnimationCurve cloudBrightnessCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("云高度")]
	public AnimationCurve cloudHeightCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("云渐隐")]
	public AnimationCurve cloudFadeCurve = AnimationCurve.Constant(0f, 1f, 10f);

	[Header("散射范围")]
	public AnimationCurve cloudScatterRangeCurve = AnimationCurve.Constant(0f, 1f, 0.01f);

	[Header("散射强度")]
	public AnimationCurve cloudScatterScaleCurve = AnimationCurve.Constant(0f, 1f, 0.01f);

	[Header("云类型")]
	public WeatherCloudType cloudType;

	[Header("云质量")]
	public WeatherCloudQuality cloudQuality = WeatherCloudQuality.Medium;

	[Header("云覆盖区")]
	public AnimationCurve cloudCoverage = AnimationCurve.Constant(0f, 1f, 0.5f);

	[Header("云覆盖区偏移")]
	public AnimationCurve cloudCoverageBias = AnimationCurve.Constant(0f, 1f, 0.0175f);

	[Header("云高度")]
	public AnimationCurve cloudHeight = AnimationCurve.Constant(0f, 1f, 500f);

	[Header("云基础柔软度")]
	public AnimationCurve cloudBaseSoftness = AnimationCurve.Constant(0f, 1f, 0.4f);

	[Header("云边缘柔软度")]
	public AnimationCurve cloudEdgeSoftness = AnimationCurve.Constant(0f, 1f, 0.02f);

	[Header("云细节强度")]
	public AnimationCurve cloudDetailStrength = AnimationCurve.Constant(0f, 1f, 0.1f);

	[Header("云强度")]
	public AnimationCurve cloudDensity = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("云透明度")]
	public AnimationCurve cloudAlpha = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("云速度")]
	public AnimationCurve cloudSpeed = AnimationCurve.Constant(0f, 1f, 5f);

	[Header("云扰动")]
	public AnimationCurve cloudTurbulence = AnimationCurve.Constant(0f, 1f, 5f);

	[Header("云基础颜色")]
	public Gradient cloudColor;

	[Header("云受光颜色")]
	public Gradient cloudLightColor;

	[Header("雨天云基础颜色")]
	public Gradient rainyCloudColor;

	[Header("雨天云受光颜色")]
	public Gradient rainyCloudLightColor;

	[Header("雨天颜色插值比例")]
	public AnimationCurve rainyPercent = AnimationCurve.Constant(0f, 1f, 0f);

	[Header("是否控制天空颜色?")]
	public bool skyLutSwitch = true;

	[Header("Bottom天空颜色贴图lut")]
	public Gradient lutGradient;

	[Header("Top天空颜色贴图lut")]
	public Gradient topLutGradient;

	[Header("lut贴图尺寸")]
	public Vector2Int lutTexturesize = new Vector2Int(128, 64);

	[Header("Sky HDR颜色")]
	public Gradient skyHdrColor;

	[Header("Sky HDR强度")]
	public AnimationCurve skyHdrIntensity = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("是否控制雾?")]
	public bool fogSwitch = true;

	[Header("雾强度")]
	public AnimationCurve fogIntensityCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("雾高度")]
	public AnimationCurve fogHeight = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("雾高度衰减")]
	public AnimationCurve fogHeightFalloff = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("雾强度2")]
	public AnimationCurve fogIntensity2 = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("雾高度2")]
	public AnimationCurve fogHeight2 = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("雾高度衰减2")]
	public AnimationCurve fogHeightFalloff2 = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("雾颜色")]
	public Gradient fogColor;

	[Header("雾最大透明度")]
	public AnimationCurve fogMaxOpacity = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("雾起始距离")]
	public AnimationCurve fogStartDistance = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("雾终止距离(0代表无限远)")]
	public AnimationCurve fogEndDistance = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("雾深度羽化值")]
	public AnimationCurve fogDepthFeathering = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("体积光强度")]
	public AnimationCurve lightShaftCurve;

	[Header("是否控制盒子雨?")]
	public bool boxRainSwitch = true;

	[Header("盒子雨滴密度")]
	public AnimationCurve boxRainDensity = AnimationCurve.Constant(0f, 1f, 0f);

	[Header("盒子雨滴速度")]
	public AnimationCurve boxRainSpeed = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("盒子雨滴长度")]
	public AnimationCurve boxRainLength = AnimationCurve.Constant(0f, 1f, 3f);

	[Header("是否控制屏幕雨滴?")]
	public bool screenRainSwitch = true;

	[Header("屏幕雨滴数量")]
	public AnimationCurve screenRainAmount = AnimationCurve.Constant(0f, 1f, 0f);

	[Header("屏幕雨滴大小")]
	public AnimationCurve screenRainScale = AnimationCurve.Constant(0f, 1f, 0.02f);

	[Header("屏幕雨滴速度")]
	public AnimationCurve screenRainSpeed = AnimationCurve.Constant(0f, 1f, 2f);

	[Header("屏幕雨滴扰动")]
	public AnimationCurve screenRainTurbulence = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("是否控制物体雨水效果?")]
	public bool objectWaterSwitch = true;

	[Header("全局雨水强度")]
	public AnimationCurve globalRainIntensity = AnimationCurve.Constant(0f, 1f, 0f);

	[Header("物体雨水效果开关状态(0为关闭，1为开启)")]
	public AnimationCurve objectRainSwitchCurve = AnimationCurve.Constant(0f, 1f, 0f);

	[Header("整体光滑度系数")]
	public AnimationCurve totalSmoothnessFactor = AnimationCurve.Constant(0f, 1f, 0.3f);

	[Header("地面雨水法线强度")]
	public AnimationCurve waterRangeCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("湿润范围")]
	public AnimationCurve waterPowerCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("湿润度")]
	public AnimationCurve waterNormalScaleCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("水波纹数量")]
	public AnimationCurve rippleTilingCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("深水颜色敏感度")]
	public AnimationCurve waterColorSensitivityCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("水衔接阈值")]
	public AnimationCurve waterFeaterCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("地面水颜色")]
	public Gradient waterColorGradient;

	[Header("GI强度")]
	public AnimationCurve GIFadeCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("GI过渡时最小颜色限制")]
	public Color minGITransitionColor;

	[Header("是否控制闪电?")]
	public bool lightningOpen = true;

	[Header("闪电开启状态(0为关闭，1为开启)")]
	public AnimationCurve lightningSwitch = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("闪电间隔")]
	public AnimationCurve lightningInterval = AnimationCurve.Constant(0f, 1f, 25f);

	[Header("闪电强度")]
	public AnimationCurve lightningIntensity = AnimationCurve.Constant(0f, 1f, 3f);

	[Header("是否控制GI?")]
	public bool GISwitch = true;

	[Header("夜晚附加光整体强度")]
	public AnimationCurve nightLightIntensity = AnimationCurve.Constant(0f, 1f, 0f);

	[Header("夜晚自发光整体强度")]
	public AnimationCurve nightEmissionIntensity = AnimationCurve.Constant(0f, 1f, 0f);

	[Header("GI全局强度")]
	public AnimationCurve globalGIIntensity = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("控制GI全局颜色")]
	public AnimationCurve globalGIColorControl = AnimationCurve.Constant(0f, 1f, 0f);

	[Header("GI全局颜色")]
	public Gradient globalGIColor;

	[Header("此阶段GI渐隐时间")]
	public float giFadeTime = 4f;

	[Header("GI在最暗处停留时间")]
	public float giPauseTime = 2f;

	[Header("下阶段GI显示时间")]
	public float giShowTime = 3f;

	[Header("最小GI强度")]
	public float giMinLimit = 0.08f;

	[Header("GI配置文件名")]
	public string giConfigName;

	[Header("是否控制光柱?")]
	public bool sunShaftSwitch = true;

	[Header("光柱分辨率")]
	public SunShaftsResolution sunShaftsResolution = SunShaftsResolution.Normal;

	[Header("光柱混合模式")]
	public ShaftsScreenBlendMode sunShaftBlendMode;

	[Header("光柱强度")]
	public AnimationCurve sunShaftIntensity = AnimationCurve.Constant(0f, 1f, 0f);

	[Header("使用实时光颜色?")]
	public bool useRealLight = true;

	[Header("光柱颜色")]
	public Gradient sunShaftColor;

	[Header("颜色阈值")]
	public Gradient sunShaftThreshold;

	[Header("模糊迭代次数")]
	public AnimationCurve sunShaftIteration = AnimationCurve.Constant(0f, 1f, 3f);

	[Header("模糊半径")]
	public AnimationCurve sunShaftBlurRadius = AnimationCurve.Constant(0f, 1f, 2.5f);

	[Header("自定义 Shader skyColor")]
	public Gradient shaderSkyColor;

	[Header("自定义 Shader equatorColor")]
	public Gradient shaderEquatorColor;

	[Header("自定义 Shader groundColor")]
	public Gradient shaderGroundColor;
}
