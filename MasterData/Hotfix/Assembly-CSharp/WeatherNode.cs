using UnityEngine;

public class WeatherNode : ScriptableObject
{
	[Header("是否控制主光?")]
	public bool mainLightSwitch = true;

	[Header("主光角度")]
	public Vector3 directionalLightAngle;

	[Header("主光强度（太阳）")]
	public float sunLightIntensity = 1f;

	[Header("主光颜色（太阳）")]
	public Color sunLightColor;

	[Header("雨天主光强度（太阳）")]
	public float rainySunLightIntensity;

	[Header("雨天主光颜色（太阳）")]
	public Color rainySunLightColor;

	[Header("副光设置")]
	[Header("副光强度（月亮）")]
	public float moonLightIntensity = 1f;

	[Header("副光颜色（月亮）")]
	public Color moonLightColor;

	[Header("是否控制星辰?")]
	public bool starSwitch = true;

	[Header("星辰消失")]
	[Range(0.001f, 1f)]
	public float starFade = 0.75f;

	[Header("星辰速度")]
	[Range(0f, 1f)]
	public float starSpeed = 0.02f;

	[Header("是否控制地平线?")]
	public bool horizonSwitch = true;

	[Header("地平线垂直位移")]
	[Range(-1f, 1f)]
	public float horizonOffsetY;

	[Header("地平线强度")]
	[Range(0f, 10f)]
	public float horizonIntensity = 0.5f;

	[Header("白天地平线颜色")]
	public Color dayHorizonColor;

	[Header("夜晚地平线颜色")]
	public Color nightHorizonColor;

	[Header("是否控制太阳和月亮?")]
	public bool sunMoonSwitch = true;

	[Header("天空盒太阳颜色")]
	public Color sunColor = Color.yellow;

	[Header("天空盒太阳颜色HDR强度")]
	public float sunIntensity = 1f;

	[Header("天空盒太阳半径")]
	[Range(0f, 2f)]
	public float sunRadius = 0.08f;

	[Header("天空盒太阳光晕")]
	[Range(0.1f, 2f)]
	public float sunHalo = 0.5f;

	[Header("天空盒月亮颜色")]
	public Color moonColor = Color.blue;

	[Header("天空盒月亮强度")]
	public float moonIntensity = 1f;

	[Header("天空盒月亮大小")]
	[Range(0f, 10f)]
	public float moonSize = 8f;

	[Header("天空盒月亮形状")]
	[Range(-1f, 1f)]
	public float moonShape = -0.02f;

	[Header("天空盒月亮贴图")]
	public Texture moonTexture;

	[Header("白天天空颜色")]
	public Color daySkyTint;

	[Header("地面颜色")]
	public Color groundColor;

	[Header("夜晚天空颜色")]
	public Color nightSkyTint;

	[Header("大气厚度")]
	public float atmosphereThickness = 1f;

	[Header("曝光强度")]
	public float exposureIntensity = 1.3f;

	[Header("开启HDRI与背景混合")]
	public bool HDRIMixOpen = true;

	[Header("HDRI混合系数")]
	public float HDRIMix;

	[Header("HDRI强度")]
	public float HDRIIntensity = 1f;

	[Header("HDRI贴图")]
	public Cubemap HDRIMap;

	[Header("天空扭曲贴图1")]
	public Texture firstSkyDistortMap;

	[Header("天空扭曲1 Scale")]
	public float firstSkyDistortScale;

	[Header("扭曲贴图1 Scale")]
	public float firstSkyMapScale;

	[Header("天空扭曲1 Speed")]
	public float firstSkyDistortSpeed;

	[Header("天空扭曲贴图2")]
	public Texture secondSkyDistortMap;

	[Header("天空扭曲2 Scale")]
	public float secondSkyDistortScale;

	[Header("扭曲贴图2 Scale")]
	public float secondSkyMapScale;

	[Header("天空扭曲2 Speed")]
	public float secondSkyDistortSpeed;

	[Header("天空扭曲混合")]
	public float skyDistortMix;

	[Header("是否控制噪声?")]
	public bool noiseSwitch = true;

	[Header("基础噪点强度")]
	[Range(0f, 1f)]
	public float baseNoiseScale = 0.5f;

	[Header("第二噪点强度")]
	[Range(0f, 1f)]
	public float secondaryNoiseScale = 0.5f;

	[Header("扭曲强度")]
	[Range(0f, 1f)]
	public float distortScale = 0.5f;

	[Header("是否控制云层?")]
	public bool cloudSwitch = true;

	[Header("云层边缘光")]
	public Color cloudRimColor;

	[Header("云层边缘光HDR强度")]
	public float cloudRimHdr;

	[Header("云层中间色")]
	public Color cloudMiddleColor;

	[Header("云层最暗处")]
	public Color cloudDarkColor;

	[Header("云额外附加")]
	[Range(0f, 1f)]
	public float extraCloud;

	[Header("云强度")]
	[Range(0f, 1f)]
	public float cloudCutoff = 1f;

	[Header("云层范围")]
	[Range(0f, 1f)]
	public float cloudRange = 0.5f;

	[Header("云暗部范围")]
	[Range(0f, 1f)]
	public float cloudDarkRange = 0.2f;

	[Header("云亮度")]
	[Range(1f, 10f)]
	public float cloudBrightness = 1f;

	[Header("云渐隐")]
	[Range(0f, 50f)]
	public float cloudFade = 10f;

	[Header("散射范围")]
	[Range(0.01f, 30f)]
	public float cloudScatterRange = 0.01f;

	[Header("散射强度")]
	[Range(0.01f, 2f)]
	public float cloudScatterScale = 0.01f;

	[Header("云类型")]
	public WeatherCloudType cloudType;

	[Header("云质量")]
	public WeatherCloudQuality cloudQuality = WeatherCloudQuality.Medium;

	[Header("云边缘柔软度")]
	[Range(0.001f, 0.5f)]
	public float cloudEdgeSoftness = 0.02f;

	[Header("云基础柔软度")]
	[Range(0.02f, 2f)]
	public float cloudBaseSoftness = 0.4f;

	[Header("云细节强度")]
	[Range(0.02f, 0.2f)]
	public float cloudDetailStrength = 0.1f;

	[Header("云强度")]
	[Range(0.1f, 1f)]
	public float cloudDensity = 1f;

	[Header("云透明度")]
	[Range(0f, 1f)]
	public float cloudAlpha = 1f;

	[Header("云覆盖区")]
	[Range(0f, 1f)]
	public float cloudCoverage = 0.5f;

	[Header("云覆盖区偏移")]
	[Range(-0.05f, 0.1f)]
	public float cloudCoverageBias = 0.0175f;

	[Header("云高度")]
	[Range(200f, 800f)]
	public float cloudHeight = 500f;

	[Header("云速度")]
	[Range(0f, 50f)]
	public float cloudSpeed = 5f;

	[Header("云扰动")]
	[Range(0f, 25f)]
	public float cloudTurbulence = 5f;

	[Header("云基础颜色")]
	public Color cloudColor;

	[Header("云受光颜色")]
	public Color cloudLightColor;

	[Header("雨天云基础颜色")]
	public Color rainyCloudColor;

	[Header("雨天云受光颜色")]
	public Color rainyCloudLightColor;

	[Header("雨天颜色插值比例")]
	public float rainyPercent;

	[Header("是否控制天空颜色?")]
	public bool skyLutSwitch = true;

	[Header("lut贴图尺寸")]
	public Vector2Int lutTexturesize = new Vector2Int(128, 64);

	[Header("天空颜色贴图lut")]
	public Gradient lutGradient;

	[Header("Sky HDR颜色")]
	public Color skyHdrColor;

	[Header("Sky HDR强度")]
	public float skyHdrIntensity = 1f;

	[Header("是否控制雾?")]
	public bool fogSwitch = true;

	[Header("雾类型")]
	public FogMode fogMode = FogMode.Linear;

	[Header("雾强度")]
	[Range(0f, 5f)]
	public float fogIntensity = 0.03f;

	[Header("雾高度")]
	public float fogHeight = -22f;

	[Header("雾高度衰减")]
	[Range(0.001f, 5f)]
	public float fogHeightFalloff = 0.03f;

	[Header("雾强度2")]
	[Range(0f, 0.5f)]
	public float fogIntensity2 = 0.006f;

	[Header("雾高度2")]
	public float fogHeight2 = 0.61f;

	[Header("雾高度衰减2")]
	[Range(0.001f, 0.5f)]
	public float fogHeightFalloff2 = 0.113f;

	[Header("雾颜色")]
	public Color fogColor = Color.gray;

	[Header("雾最大透明度")]
	[Range(0f, 1f)]
	public float fogMaxOpacity = 0.5f;

	[Header("雾起始距离")]
	public float fogStartDistance = 30f;

	[Header("雾终止距离")]
	public float fogEndDistance = 300f;

	[Header("雾深度羽化值")]
	[Range(0f, 1f)]
	public float fogDepthFeathering = 1f;

	[Header("体积光强度")]
	[Range(0f, 1f)]
	public float lightShaft;

	[Header("是否控制盒子雨?")]
	public bool boxRainSwitch = true;

	[Header("全局雨水强度")]
	[Range(0f, 1f)]
	public float globalRainIntensity;

	[Header("场景物体雨效开关")]
	public bool objectRainToggle;

	[Header("整体光滑度系数")]
	public float totalSmoothnessFactor = 0.3f;

	[Header("盒子雨滴密度")]
	[Range(0f, 1f)]
	public float boxRainDensity;

	[Header("盒子雨滴速度")]
	[Range(0f, 5f)]
	public float boxRainSpeed = 1f;

	[Header("盒子雨滴长度")]
	[Range(0.5f, 5f)]
	public float boxRainLength = 2.5f;

	[Header("是否控制屏幕雨滴?")]
	public bool screenRainSwitch = true;

	[Header("屏幕雨滴数量")]
	[Range(0f, 1f)]
	public float screenRainAmount;

	[Header("屏幕雨滴大小")]
	[Range(0f, 1f)]
	public float screenRainScale;

	[Header("屏幕雨滴速度")]
	[Range(2f, 10f)]
	public float screenRainSpeed = 2f;

	[Header("屏幕雨滴扰动")]
	[Range(0f, 1f)]
	public float screenRainTurbulence = 0.1f;

	[Header("是否控制物体雨水效果?")]
	public bool objectWaterSwitch = true;

	[Header("地面雨水法线强度")]
	[Range(-5f, 5f)]
	public float waterNormalScale;

	[Header("湿润范围")]
	[Range(1f, 5f)]
	public float waterRange = 1f;

	[Header("湿润度")]
	[Range(1f, 5f)]
	public float waterPower = 1f;

	[Header("水波纹数量")]
	[Range(0f, 5f)]
	public float rippleTiling = 1f;

	[Header("深水颜色敏感度")]
	[Range(0.1f, 2f)]
	public float waterColorSensitivity = 0.5f;

	[Header("水衔接阈值")]
	[Range(0.01f, 0.5f)]
	public float waterFeater = 0.3f;

	[Header("地面水颜色")]
	public Color waterColor = new Color(190f, 190f, 190f, 0f);

	[Header("是否控制闪电?")]
	public bool lightningOpen = true;

	[Header("开启闪电?")]
	public bool lightningSwitch;

	[Header("最小闪电间隔")]
	public float minLightningInterval = 20f;

	[Header("最大闪电间隔")]
	public float maxLightningInterval = 30f;

	[Header("最小闪电强度")]
	public float minLightningIntensity = 2f;

	[Header("最大闪电强度")]
	public float maxLightningIntensity = 4f;

	[Header("是否控制GI?")]
	public bool GISwitch = true;

	[Header("夜晚附加光整体强度")]
	[Range(0f, 1f)]
	public float nightLightIntensity;

	[Header("夜晚自发光整体强度")]
	[Range(0f, 1f)]
	public float nightEmissionIntensity;

	[Header("GI全局强度")]
	[Range(0f, 1f)]
	public float globalGIIntensity = 1f;

	[Header("控制GI全局颜色")]
	public bool globalGIColorControl;

	[Header("GI全局颜色")]
	public Color globalGIColor = Color.white;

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
	[Range(0f, 10f)]
	public float sunShaftIntensity;

	[Header("使用实时光颜色?")]
	public bool useRealLight = true;

	[Header("光柱颜色")]
	public Color sunShaftColor = Color.white;

	[Header("颜色阈值")]
	public Color sunShaftThreshold = new Color(0.87f, 0.74f, 0.65f);

	[Header("模糊迭代次数")]
	[Range(1f, 6f)]
	public int sunShaftIteration = 3;

	[Header("模糊半径")]
	[Range(0f, 5f)]
	public float sunShaftBlurRadius = 2.5f;

	[Header("系统环境Sky Color")]
	public Color environmentSkyColor;

	[Header("系统环境Equator Color")]
	public Color environmentEquatorColor;

	[Header("系统环境Ground Color")]
	public Color environmentGroundColor;
}
