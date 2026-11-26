using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class ParticleNormalOffset : MonoBehaviour
{
	public ParticleSystem particleSystem;

	public Material material;

	private const int maxCount = 20;

	private ParticleSystem.Particle[] particles;

	private List<Vector4> ParticleRotation = new List<Vector4>();

	private Vector3 rotation3D;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		particles = null;
	}

	private void OnDestory()
	{
		particles = null;
	}

	private void Update()
	{
		if (!(particleSystem == null) && particleSystem.particleCount > 0 && !(material == null))
		{
			if (particles == null)
			{
				particles = new ParticleSystem.Particle[20];
			}
			particleSystem.GetParticles(particles, particleSystem.particleCount);
			ParticleRotation.Clear();
			for (int i = 0; i < Mathf.Min(particleSystem.particleCount, 20); i++)
			{
				rotation3D = particles[i].rotation3D * (MathF.PI / 180f);
				ParticleRotation.Add(new Vector4(rotation3D.x, rotation3D.y, rotation3D.z, 1f));
			}
			material.SetVectorArray("_ParticleRotation", ParticleRotation);
			material.SetVector("_ParticleTransRotation", transform.eulerAngles * (MathF.PI / 180f));
		}
	}
}
