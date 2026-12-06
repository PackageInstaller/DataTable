using UnityEngine;

public class WeatherComponent_BoxRain : MonoBehaviour
{
	private ParticleSystem m_RainParticle;

	private ParticleSystemRenderer m_ParticleRenderer;

	private void Awake()
	{
		initComponent();
	}

	private void initComponent()
	{
		m_RainParticle = GetComponent<ParticleSystem>();
		if (m_RainParticle != null)
		{
			m_ParticleRenderer = m_RainParticle.GetComponent<ParticleSystemRenderer>();
		}
	}

	public void Reset()
	{
		SetRain(0, 0f);
		if (m_RainParticle != null)
		{
			m_RainParticle.Stop();
		}
	}

	public void SetRain(int emissionRate, float speed, float length = 0f, float range = 0f)
	{
		if (m_RainParticle != null)
		{
			if (emissionRate > 0 && !m_RainParticle.isPlaying)
			{
				m_RainParticle.Play();
			}
			ParticleSystem.EmissionModule emission = m_RainParticle.emission;
			emission.rateOverTime = emissionRate;
			ParticleSystem.MainModule main = m_RainParticle.main;
			main.simulationSpeed = speed;
			if (main.maxParticles < emissionRate)
			{
				main.maxParticles = emissionRate;
			}
			if (length > 0f && m_ParticleRenderer != null)
			{
				m_ParticleRenderer.lengthScale = length;
			}
			if (range > 0f)
			{
				ParticleSystem.ShapeModule shape = m_RainParticle.shape;
				shape.scale = new Vector3(0.6f * range, range, 1f);
			}
		}
	}
}
