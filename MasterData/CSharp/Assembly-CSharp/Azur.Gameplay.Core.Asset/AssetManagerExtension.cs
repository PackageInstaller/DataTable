using UnityEngine;

namespace Azur.Gameplay.Core.Asset;

public static class AssetManagerExtension
{
	public static Material MaterialGet(this Renderer renderer, string owner)
	{
		if (renderer == null)
		{
			return null;
		}
		_ = renderer.sharedMaterial;
		return renderer.material;
	}

	public static Material[] MaterialsGet(this Renderer renderer, string owner)
	{
		if (renderer == null)
		{
			return null;
		}
		return renderer.materials;
	}

	public static void MaterialsDestroy(this Renderer renderer)
	{
		if (renderer == null)
		{
			return;
		}
		Material[] materials = renderer.materials;
		if (materials == null)
		{
			return;
		}
		for (int i = 0; i < materials.Length; i++)
		{
			if (materials[i] != null)
			{
				Object.Destroy(materials[i]);
			}
		}
	}

	public static void MaterialDestroy(this Renderer renderer)
	{
		if (!(renderer == null))
		{
			Material material = renderer.material;
			if (material != null)
			{
				Object.Destroy(material);
			}
		}
	}

	public static void DestroyRendererGet(this Material material, string owner)
	{
		if (!(material == null))
		{
			Object.Destroy(material);
		}
	}
}
