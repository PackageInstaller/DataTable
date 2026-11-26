using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class UIEffectControl : MonoBehaviour
{
	public ParticleSystem[] particleSystems;

	public Animator animatr;

	public GameObject effect;

	public bool StopEmitting = true;

	private bool m_playing;

	public bool IsPlaying => m_playing;

	private void Start()
	{
		if (particleSystems == null)
		{
			particleSystems = gameObject.GetComponentsInChildren<ParticleSystem>();
		}
		Stop();
	}

	public void Play()
	{
		if (effect != null)
		{
			effect.SetActive(value: true);
		}
		if (particleSystems != null)
		{
			for (int i = 0; i < particleSystems.Length; i++)
			{
				if (particleSystems[i] != null && particleSystems[i].isPlaying)
				{
					if (StopEmitting)
					{
						if (particleSystems[i] != null && particleSystems[i].gameObject != null)
						{
							particleSystems[i].Stop(withChildren: false, ParticleSystemStopBehavior.StopEmitting);
						}
					}
					else if (particleSystems[i] != null && particleSystems[i].gameObject != null)
					{
						particleSystems[i].Stop();
					}
				}
				if (particleSystems[i] != null && particleSystems[i].gameObject != null)
				{
					particleSystems[i].Play();
				}
			}
		}
		if (animatr != null)
		{
			animatr.enabled = true;
			animatr.Play("born");
		}
		m_playing = true;
	}

	public void Stop()
	{
		if (particleSystems != null)
		{
			for (int i = 0; i < particleSystems.Length; i++)
			{
				if (StopEmitting)
				{
					if (particleSystems[i] != null && particleSystems[i].gameObject != null)
					{
						particleSystems[i].Stop(withChildren: false, ParticleSystemStopBehavior.StopEmitting);
					}
				}
				else if (particleSystems[i] != null && particleSystems[i].gameObject != null)
				{
					particleSystems[i].Stop();
				}
			}
		}
		if (animatr != null)
		{
			animatr.enabled = false;
		}
		m_playing = false;
		if (effect != null)
		{
			effect.SetActive(value: false);
		}
	}

	public bool IsParticleSystemsPlaying()
	{
		if (particleSystems == null || particleSystems.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < particleSystems.Length; i++)
		{
			if (!(particleSystems[i] == null) && particleSystems[i].isPlaying)
			{
				return true;
			}
		}
		return false;
	}
}
