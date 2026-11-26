using System;
using Lens.Framework.Core;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class CloudShadowControlBehaviour : PlayableBehaviour
{
	public bool isEnable;

	public Vector2 cloudShadowPositionScope = new Vector2(0f, 1f);

	public Vector2 cloudShadowSize = Vector2.one * 10f;

	public Vector2 cloudShadowSpeed = Vector2.one * 10f;

	[Range(0f, 360f)]
	public float cloudRotateAngle;

	[Header("云投影参数")]
	[WeatherHelpBox("云投影程度", "云在地面投影的可见程度\n云投影同时受到整体阴影强度影响", 0f, 0f, 1f, 1f)]
	public AnimationCurve strength = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	private WeatherCloudShadow m_cloudShadowComp;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (m_cloudShadowComp == null)
		{
			m_cloudShadowComp = RealWeather.GetWeatherModuleByGroup<WeatherCloudShadow>(EWeatherGroup.Scene) as WeatherCloudShadow;
		}
		if (!(m_cloudShadowComp != null) || !isEnable)
		{
			return;
		}
		foreach (CloudShadowTheme theme in m_cloudShadowComp.m_themes)
		{
			theme.m_input.strength = strength;
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (Singleton<RealWeather>.GetInstance() == null)
		{
			Singleton<RealWeather>.GetInstance();
		}
		if ((bool)m_cloudShadowComp && m_cloudShadowComp.m_setting != null)
		{
			m_cloudShadowComp.m_setting.isEnable = isEnable;
			if (isEnable)
			{
				m_cloudShadowComp.m_setting.cloudShadowRange = cloudShadowPositionScope;
				m_cloudShadowComp.m_setting.cloudShadowSize = cloudShadowSize;
				m_cloudShadowComp.m_setting.cloudShadowSpeed = cloudShadowSpeed;
				m_cloudShadowComp.m_setting.cloudRotateAngle = cloudRotateAngle;
			}
		}
	}
}
