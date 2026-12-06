using UnityEngine;

public class WeatherMinMaxParam : ScriptableObject
{
	[Header("屏幕雨滴数量限制值")]
	public AnimationCurve screenRainAmountClampCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Header("屏幕雨滴大小限制值")]
	public AnimationCurve screenRainScaleClampCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Header("屏幕雨滴速度限制值")]
	public AnimationCurve screenRainSpeedClampCurve = AnimationCurve.Linear(0f, 0f, 1f, 5f);

	[Header("屏幕雨滴扰动限制值")]
	public AnimationCurve screenRainTurbulenceClampCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Header("盒子雨数量限制值")]
	public AnimationCurve boxRainCountClampCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Header("盒子雨速度限制值")]
	public AnimationCurve boxRainSpeedClampCurve = AnimationCurve.Linear(0f, 0f, 1f, 3f);

	[Header("盒子雨滴长度限制值")]
	public AnimationCurve boxRainLengthClampCurve = AnimationCurve.Linear(0f, 0f, 1f, 5f);

	[Header("物体雨效消失时间")]
	public float waterFadeInterval = 60f;

	[Header("物体雨效强度限制值")]
	public AnimationCurve waterObjectIntensityClampCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Header("整体光滑度限制值")]
	public AnimationCurve totalSmoothnessClampCurve = AnimationCurve.Linear(0f, 0.3f, 1f, 0.8f);

	[Header("物体水波纹限制值")]
	public AnimationCurve waterRippleTilingClampCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Header("雾强度限制值")]
	public AnimationCurve fogIntensityClampCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Header("雾强度2限制值")]
	public AnimationCurve fogIntensity2ClampCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Header("雾颜色限制值")]
	public Gradient fogColorClampGradient;

	[Header("云层覆盖范围限制值")]
	public AnimationCurve cloudCoverageClampCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Header("闪电开关限制值")]
	public AnimationCurve lightningSwitchClampCurve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("闪电间隔限制值")]
	public AnimationCurve lightningIntervalClampCurve = AnimationCurve.Linear(0f, 60f, 1f, 20f);

	[Header("闪电强度限制值")]
	public AnimationCurve lightningIntensityClampCurve = AnimationCurve.Linear(0f, 0f, 1f, 5f);
}
