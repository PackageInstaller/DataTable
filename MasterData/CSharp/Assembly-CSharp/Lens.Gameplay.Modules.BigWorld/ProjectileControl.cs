using System.Collections.Generic;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ProjectileControl : MonoBehaviour
{
	public Transform[] hideNodeWhenDead;

	public float recycleDelay;

	private ParticleSystem[] m_particleSystems;

	private List<bool> m_tempData = new List<bool>();

	private void Awake()
	{
		m_particleSystems = transform.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
	}

	public void Play()
	{
		if (m_particleSystems != null)
		{
			ParticleSystem[] particleSystems = m_particleSystems;
			for (int i = 0; i < particleSystems.Length; i++)
			{
				particleSystems[i].Play();
			}
		}
	}

	public void OnDead()
	{
		if (hideNodeWhenDead != null)
		{
			Transform[] array = hideNodeWhenDead;
			for (int i = 0; i < array.Length; i++)
			{
				TransformUtility.SetLayerRecursively(array[i], LayerMask.NameToLayer("Hidden"));
			}
		}
		if (m_particleSystems != null)
		{
			ParticleSystem[] particleSystems = m_particleSystems;
			for (int i = 0; i < particleSystems.Length; i++)
			{
				particleSystems[i].Stop(withChildren: false, ParticleSystemStopBehavior.StopEmitting);
			}
		}
	}

	public void Reset()
	{
		if (hideNodeWhenDead != null)
		{
			Transform[] array = hideNodeWhenDead;
			for (int i = 0; i < array.Length; i++)
			{
				TransformUtility.SetLayerRecursively(array[i], LayerMask.NameToLayer("Default"));
			}
		}
	}
}
