using UnityEngine;

namespace Azur.Gameplay.UI;

public class MusicGameVFXController : MonoBehaviour
{
	[SerializeField]
	private ParticleSystem m_MainParticle;

	[SerializeField]
	private float m_Duration = 1.5f;

	private float m_Timer;

	private bool m_IsPlaying;

	public bool IsPlaying => m_IsPlaying;

	public void Play()
	{
		m_MainParticle.gameObject.SetActive(value: true);
		m_MainParticle.Stop(withChildren: true);
		m_MainParticle.Play(withChildren: true);
		m_IsPlaying = true;
		m_Timer = 0f;
	}

	public void Pause()
	{
		m_IsPlaying = false;
		m_MainParticle.Pause(withChildren: true);
	}

	public void Resume()
	{
		m_IsPlaying = true;
		if (m_MainParticle.isPaused)
		{
			m_MainParticle.Play(withChildren: true);
		}
	}

	public void Stop()
	{
		m_IsPlaying = false;
		m_MainParticle.Stop(withChildren: true);
		m_MainParticle.gameObject.SetActive(value: false);
	}

	public void UpdateLifeTime(float dt)
	{
		if (m_IsPlaying)
		{
			if (m_Timer >= m_Duration)
			{
				Stop();
			}
			else
			{
				m_Timer += dt;
			}
		}
	}
}
