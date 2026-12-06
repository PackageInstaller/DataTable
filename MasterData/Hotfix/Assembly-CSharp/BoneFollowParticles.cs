using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
[ExecuteAlways]
public class BoneFollowParticles : MonoBehaviour
{
	public Transform[] boneTargets;

	public Vector3 particleSize = Vector3.one;

	private ParticleSystem PDKCDAFBAFK;

	private ParticleSystem.Particle[] JHCBBHFNIHJ;

	public Transform customRoot;

	private void LateUpdate()
	{
		if (JHCBBHFNIHJ == null)
		{
			return;
		}
		int particles = PDKCDAFBAFK.GetParticles(JHCBBHFNIHJ);
		for (int i = 0; i < particles && i < boneTargets.Length; i++)
		{
			if (boneTargets[i] != null)
			{
				JHCBBHFNIHJ[i].position = boneTargets[i].position;
			}
		}
		PDKCDAFBAFK.SetParticles(JHCBBHFNIHJ, particles);
	}

	public void BFJFHDEBIFD()
	{
		if (boneTargets == null)
		{
			return;
		}
		ParticleSystem.MainModule main = PDKCDAFBAFK.main;
		main.simulationSpace = ParticleSystemSimulationSpace.World;
		main.startSpeed = 0f;
		main.loop = false;
		main.playOnAwake = false;
		main.maxParticles = boneTargets.Length;
		main.startLifetime = float.PositiveInfinity;
		PDKCDAFBAFK.Clear();
		PDKCDAFBAFK.Emit(boneTargets.Length);
		JHCBBHFNIHJ = new ParticleSystem.Particle[boneTargets.Length];
		int particles = PDKCDAFBAFK.GetParticles(JHCBBHFNIHJ);
		for (int i = 0; i < particles; i++)
		{
			if (boneTargets[i] != null)
			{
				JHCBBHFNIHJ[i].position = boneTargets[i].position;
				JHCBBHFNIHJ[i].remainingLifetime = float.PositiveInfinity;
				JHCBBHFNIHJ[i].velocity = Vector3.zero;
				JHCBBHFNIHJ[i].startSize3D = particleSize;
			}
		}
		PDKCDAFBAFK.SetParticles(JHCBBHFNIHJ, particles);
	}

	private void Start()
	{
		PDKCDAFBAFK = GetComponent<ParticleSystem>();
		PDKCDAFBAFK.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		PDKCDAFBAFK.Clear();
		ParticleSystem.EmissionModule emission = PDKCDAFBAFK.emission;
		emission.enabled = false;
		ParticleSystem.MainModule main = PDKCDAFBAFK.main;
		main.loop = false;
		main.playOnAwake = false;
		BFJFHDEBIFD();
	}

	public void PLODAMBOIOE()
	{
		List<Transform> list = new List<Transform>();
		LDLGHPKICBO((customRoot == null) ? transform : customRoot, list);
		boneTargets = list.ToArray();
	}

	public static void LDLGHPKICBO(Transform IIHMKDNGOAA, List<Transform> JNPKKNPHAOK, bool DEGIKJNDPNE = true)
	{
		if (!IIHMKDNGOAA || JNPKKNPHAOK == null)
		{
			return;
		}
		Stack<Transform> stack = new Stack<Transform>(64);
		stack.Push(IIHMKDNGOAA);
		while (stack.Count > 0)
		{
			Transform transform = stack.Pop();
			if ((DEGIKJNDPNE || transform.gameObject.activeInHierarchy) && transform.name.EndsWith("_Pearl", StringComparison.Ordinal))
			{
				JNPKKNPHAOK.Add(transform);
			}
			int i = 0;
			for (int childCount = transform.childCount; i < childCount; i++)
			{
				stack.Push(transform.GetChild(i));
			}
		}
	}
}
