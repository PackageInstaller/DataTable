using DG.Tweening;
using UnityEngine;

public class test111 : HotBehaviour
{
	private ParticleSystem m_ParticleSystem;

	private ParticleSystem.Particle[] m_particles;

	private void OnEnable()
	{
		transform.localPosition = new Vector3(0f, 1f, 0f);
		transform.DOLocalMoveZ(8f, 5f).OnComplete(() =>
		{
			transform.DOLocalMoveX(8f, 5f).OnComplete(() =>
			{
				transform.DOLocalMoveY(2f, 5f).OnComplete(() =>
				{
				});
			});
		});
		m_ParticleSystem = gameObject.GetComponent<ParticleSystem>();
		m_particles = new ParticleSystem.Particle[m_ParticleSystem.main.maxParticles];
	}

	public override void Update()
	{
		int particles = m_ParticleSystem.GetParticles(m_particles);
		for (int i = 0; i < particles; i++)
		{
			m_particles[i].position = Vector3.Lerp(m_particles[i].position, transform.position, 0.05f);
		}
		m_ParticleSystem.SetParticles(m_particles, particles);
	}
}
