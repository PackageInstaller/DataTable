using UnityEngine;

public class ParticleToningColor : BaseEffectToningColor
{
	private ParticleSystem _particleSystem;

	private void Awake()
	{
		_particleSystem = GetComponent<ParticleSystem>();
	}

	private void Start()
	{
		if (!(_particleSystem == null))
		{
			Color toningColor = GetToningColor();
			ParticleSystem.MainModule main = _particleSystem.main;
			main.startColor = new ParticleSystem.MinMaxGradient(toningColor);
		}
	}
}
