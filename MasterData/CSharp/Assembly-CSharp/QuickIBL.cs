using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class QuickIBL : MonoBehaviour
{
	public Cubemap myImage;

	private List<ReflectionProbe> wasOnProbes;

	private void OnEnable()
	{
		RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
		wasOnProbes = new List<ReflectionProbe>();
		ReflectionProbe[] array = Object.FindObjectsOfType<ReflectionProbe>();
		foreach (ReflectionProbe reflectionProbe in array)
		{
			if (reflectionProbe.enabled)
			{
				wasOnProbes.Add(reflectionProbe);
				reflectionProbe.enabled = false;
			}
		}
	}

	private void OnDisable()
	{
		RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
		foreach (ReflectionProbe wasOnProbe in wasOnProbes)
		{
			if (wasOnProbe != null)
			{
				wasOnProbe.enabled = true;
			}
		}
	}

	private void Update()
	{
		RenderSettings.customReflection = myImage;
	}
}
