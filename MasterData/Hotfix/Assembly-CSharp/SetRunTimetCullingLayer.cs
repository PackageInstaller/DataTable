using System.Collections.Generic;
using UnityEngine;

public class SetRunTimetCullingLayer : MonoBehaviour
{
	public float TinyLayerMax = 0.5f;

	public float SmallLayerMax = 1.5f;

	public float LOD2Renderersexpand = 9f;

	public List<GameObject> TinyLayerObjects;

	public List<GameObject> SmallLayerObjects;

	public List<Renderer> LOD2Renderers;

	private void Start()
	{
		foreach (GameObject tinyLayerObject in TinyLayerObjects)
		{
			if (!(tinyLayerObject == null))
			{
				tinyLayerObject.layer = 30;
			}
		}
		foreach (GameObject smallLayerObject in SmallLayerObjects)
		{
			if (!(smallLayerObject == null))
			{
				smallLayerObject.layer = 31;
			}
		}
		foreach (Renderer lOD2Renderer in LOD2Renderers)
		{
			if (lOD2Renderer == null)
			{
				continue;
			}
			Material[] materials = lOD2Renderer.materials;
			if (materials == null)
			{
				continue;
			}
			Material[] array = materials;
			foreach (Material material in array)
			{
				if (!(material == null))
				{
					material.EnableKeyword("_GF_ENV_LOD2");
				}
			}
		}
	}
}
