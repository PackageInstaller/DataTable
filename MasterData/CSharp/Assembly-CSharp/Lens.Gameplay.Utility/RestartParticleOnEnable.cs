using UnityEngine;

namespace Lens.Gameplay.Utility;

public class RestartParticleOnEnable : MonoBehaviour
{
	private ParticleSystem[] particleSystems;

	private void Awake()
	{
		particleSystems = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
	}

	private void OnEnable()
	{
		ParticleSystem[] array = particleSystems;
		foreach (ParticleSystem obj in array)
		{
			obj.Stop(withChildren: false, ParticleSystemStopBehavior.StopEmittingAndClear);
			obj.Play(withChildren: false);
		}
	}
}
