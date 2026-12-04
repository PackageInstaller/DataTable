using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class RainManager : MonoBehaviour
{
	public Animation m_Animation;

	public VolumeProfile m_TargetVolume;

	public ParticleSystem m_RainParticleSystem;

	[Range(0f, 1f)]
	public float m_RainLerp;

	[Range(0f, 1f)]
	public float m_TargetScreenRainDistion;

	[Range(0f, 200f)]
	public float m_TargetRainParticleEmitterSpeed;

	[Range(0f, 10f)]
	public float m_TargetRainRipperStrength;

	[Range(0f, 100f)]
	public float m_TargetRainRipperSpeed;

	private SceneUber m_SceneUber;

	private EX_ScreenRainDrop m_ScreenRainDrop;

	private bool m_Inited;

	[ContextMenu("Start Rain")]
	private void PlayStartRain()
	{
		m_Animation.Play("Anim_StartRain");
	}

	[ContextMenu("End Rain")]
	private void PlayEndRain()
	{
		m_Animation.Play("Anim_EndRain");
	}

	private void Start()
	{
		foreach (VolumeComponent component in m_TargetVolume.components)
		{
			if (component.GetType() == typeof(SceneUber))
			{
				m_SceneUber = (SceneUber)component;
			}
			else if (component.GetType() == typeof(EX_ScreenRainDrop))
			{
				m_ScreenRainDrop = (EX_ScreenRainDrop)component;
			}
		}
		if (m_SceneUber != null && m_ScreenRainDrop != null && m_RainParticleSystem != null)
		{
			m_Inited = true;
		}
	}

	public void SetRainParams(float lerp)
	{
		if (m_Inited)
		{
			m_SceneUber.rainRipperStrength.value = m_TargetRainRipperStrength * lerp;
			m_SceneUber.rainRipperSpeed.value = 40f / m_TargetRainRipperSpeed * lerp;
			m_ScreenRainDrop.screenRainDistortion.value = m_TargetScreenRainDistion * lerp;
			ParticleSystem.EmissionModule emission = m_RainParticleSystem.emission;
			emission.rateOverTime = m_TargetRainParticleEmitterSpeed * lerp;
		}
	}

	private void Update()
	{
		SetRainParams(m_RainLerp);
	}
}
