using System;
using UnityEngine;

public class ParticleDebug : MonoBehaviour
{
	public ParticleSystemRenderer m_particle;

	public MeshFilter m_mf;

	private void Start()
	{
		m_particle = GetComponent<ParticleSystemRenderer>();
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			try
			{
				m_particle.mesh = m_mf.mesh;
			}
			catch (NullReferenceException ex)
			{
				Debug.LogError(ex.Message);
			}
		}
	}
}
