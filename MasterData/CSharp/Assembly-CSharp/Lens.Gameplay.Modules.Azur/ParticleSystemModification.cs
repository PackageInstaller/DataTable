using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class ParticleSystemModification : CustomPropertyModificationBase
{
	public ParticleSystem.MinMaxGradient startColor;

	public override void Apply(GameObject goRoot)
	{
		if (!goRoot)
		{
			return;
		}
		Transform transform = FindTargetTransform(goRoot);
		if ((bool)transform)
		{
			ParticleSystem component = transform.GetComponent<ParticleSystem>();
			if ((bool)component)
			{
				ParticleSystem.MainModule main = component.main;
				main.startColor = startColor;
			}
		}
	}
}
