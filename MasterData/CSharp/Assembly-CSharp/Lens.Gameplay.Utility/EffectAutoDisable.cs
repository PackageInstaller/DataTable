using UnityEngine;

namespace Lens.Gameplay.Utility;

[ExecuteInEditMode]
public class EffectAutoDisable : MonoBehaviour
{
	public ParticleSystem[] particleSystemArr;

	private void OnEnable()
	{
	}

	public void Reset()
	{
		if (particleSystemArr != null)
		{
			for (int i = 0; i < particleSystemArr.Length; i++)
			{
				ParticleSystem obj = particleSystemArr[i];
				ParticleSystem.EmissionModule emission = obj.emission;
				emission.enabled = true;
				obj.Simulate(0f, withChildren: true, restart: true);
				obj.Clear();
				obj.Play();
				obj.enableEmission = true;
			}
		}
	}
}
