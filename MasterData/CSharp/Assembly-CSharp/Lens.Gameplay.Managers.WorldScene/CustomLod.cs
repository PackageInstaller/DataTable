using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class CustomLod
{
	public float screenRelativeTransitionHeight;

	public Light[] lights;

	public Renderer[] renderers;

	public MonoBehaviour[] monos;

	public CustomLod(float screenRelativeTransitionHeight)
	{
		this.screenRelativeTransitionHeight = screenRelativeTransitionHeight;
	}

	public void SetState(bool state)
	{
		if (lights != null)
		{
			int num = lights.Length;
			for (int i = 0; i < num; i++)
			{
				Light light = lights[i];
				if (light != null)
				{
					light.enabled = state;
				}
			}
		}
		if (renderers != null)
		{
			int num2 = renderers.Length;
			for (int j = 0; j < num2; j++)
			{
				Renderer renderer = renderers[j];
				if (renderer != null)
				{
					renderer.enabled = state;
				}
			}
		}
		if (monos == null)
		{
			return;
		}
		int num3 = monos.Length;
		for (int k = 0; k < num3; k++)
		{
			MonoBehaviour monoBehaviour = monos[k];
			if (monoBehaviour != null)
			{
				monoBehaviour.enabled = state;
			}
		}
	}
}
