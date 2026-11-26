using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class WeatherControllerBehaviour : PlayableBehaviour
{
	public EWeatherGroup group = EWeatherGroup.Timeline;

	[Range(-2400f, 4800f)]
	public float time;

	[Range(0f, 360f)]
	public float sun_angle;

	[Range(-1f, 1f)]
	public float sun_verticalOffset;

	[Range(0f, 360f)]
	public float moon_angle;

	[Range(-1f, 1f)]
	public float moon_verticalOffset;

	public bool useIndieLightRotation;

	public Vector3 indieLightRotation = Vector3.zero;

	public bool enable_advanced_param;

	public AnimationCurve sun_diskScale = new AnimationCurve(new Keyframe(0f, 20f), new Keyframe(1f, 20f));

	public AnimationCurve sun_diskIntensity = new AnimationCurve(new Keyframe(0f, 3f), new Keyframe(1f, 3f));

	public Gradient sun_diskColor = new Gradient();

	[Range(0f, 100f)]
	public float moon_radius;

	public Gradient sun2moon_lightColor = new Gradient
	{
		colorKeys = new GradientColorKey[3]
		{
			new GradientColorKey(new Color32(87, 129, 191, byte.MaxValue), 0.5f),
			new GradientColorKey(new Color32(byte.MaxValue, 85, 0, byte.MaxValue), 0.6f),
			new GradientColorKey(new Color32(byte.MaxValue, 247, 230, byte.MaxValue), 0.7f)
		}
	};

	public AnimationCurve sun2moon_lightIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public AnimationCurve sun2moon_shadowIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public static Action<float> ChangeTimeCallBack;

	private WeatherControllerModule controller;

	private WeatherSun2Moon m_sun2MoonComp;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (!m_sun2MoonComp)
		{
			m_sun2MoonComp = RealWeather.GetWeatherModuleByGroup<WeatherSun2Moon>(EWeatherGroup.Scene) as WeatherSun2Moon;
		}
		if (m_sun2MoonComp != null && enable_advanced_param)
		{
			foreach (Sun2MoonTheme theme in m_sun2MoonComp.m_themes)
			{
				theme.m_input.lightColor = sun2moon_lightColor;
				theme.m_input.lightIntensity = sun2moon_lightIntensity;
				theme.m_input.shadowIntensity = sun2moon_shadowIntensity;
			}
		}
		WeatherSun weatherSun = RealWeather.GetWeatherModuleByGroup<WeatherSun>(group) as WeatherSun;
		if (!(weatherSun != null) || !enable_advanced_param)
		{
			return;
		}
		foreach (SunTheme theme2 in weatherSun.m_themes)
		{
			theme2.m_input.sunDiskScale = sun_diskScale;
			theme2.m_input.sunDiskIntensity = sun_diskIntensity;
			theme2.m_input.sunDiskColor = sun_diskColor;
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if ((bool)m_sun2MoonComp)
		{
			m_sun2MoonComp.m_setting.useIndieLight = false;
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		bool flag = true;
		flag = false;
		if (controller == null || controller.isEditor != flag)
		{
			if (flag)
			{
				controller = new WeatherControllerEditor();
			}
			else
			{
				controller = new WeatherControllerRuntime();
			}
		}
		if (controller == null)
		{
			return;
		}
		float num = time % 2400f;
		if (num < 0f)
		{
			num += 2400f;
		}
		controller.SetTime(num, group);
		controller.SetSetting(this, group);
		if ((bool)m_sun2MoonComp && m_sun2MoonComp.m_setting != null)
		{
			m_sun2MoonComp.m_setting.useIndieLight = useIndieLightRotation;
			if (useIndieLightRotation)
			{
				m_sun2MoonComp.m_setting.indieLightRotation = indieLightRotation;
			}
		}
	}
}
