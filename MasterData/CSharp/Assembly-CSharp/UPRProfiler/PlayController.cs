using UnityEngine;

namespace UPRProfiler;

public class PlayController : MonoBehaviour
{
	private ParticleSystem[] m_ParticleSystems;

	public bool m_Playing;

	private void Start()
	{
		m_ParticleSystems = GetComponentsInChildren<ParticleSystem>();
		m_Playing = true;
	}

	private void LateUpdate()
	{
		m_Playing = false;
		ParticleSystem[] particleSystems = m_ParticleSystems;
		foreach (ParticleSystem particleSystem in particleSystems)
		{
			if (!(particleSystem == null) && particleSystem.isPlaying)
			{
				m_Playing = true;
				break;
			}
		}
	}
}
