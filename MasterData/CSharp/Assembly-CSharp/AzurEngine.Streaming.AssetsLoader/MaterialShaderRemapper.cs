using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Asset;
using AzurEngine.Streaming.BRG.Tool;
using UnityEngine;
using UnityEngine.Rendering;

namespace AzurEngine.Streaming.AssetsLoader;

internal sealed class MaterialShaderRemapper
{
	private ShaderMapping _shaderMapping;

	public void SetMapping(ShaderMapping shaderMapping)
	{
		_shaderMapping = shaderMapping;
	}

	public void Clear()
	{
		_shaderMapping = null;
	}

	public BatchMaterialID RemapMaterial(BatchRendererGroup brg, Dictionary<NativeAssetHandleKey, Material> materials, NativeAssetHandleKey key, BatchMaterialID batchMatId)
	{
		if (!materials.ContainsKey(key))
		{
			return default;
		}
		brg.UnregisterMaterial(batchMatId);
		string name = materials.get_Item(key).shader.name;
		if (TryGetMappedMaterial(name, out var material))
		{
			return brg.RegisterMaterial(material);
		}
		return default;
	}

	public void RemapShaders(Dictionary<NativeAssetHandleKey, Material> materials)
	{
		if (_shaderMapping == null)
		{
			return;
		}
		List<NativeAssetHandleKey> list = materials.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			NativeAssetHandleKey key = list.get_Item(i);
			if (materials.TryGetValue(key, out var value))
			{
				string name = value.shader.name;
				if (TryGetMappedMaterial(name, out var material))
				{
					value.shader = material.shader;
				}
			}
		}
	}

	public void ApplySimpleShader(Dictionary<NativeAssetHandleKey, Material> materials)
	{
		Shader shader = Shader.Find("Universal Render Pipeline/Custom/UnlitWithDotsInstancing");
		if (shader == null)
		{
			return;
		}
		List<NativeAssetHandleKey> list = materials.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			NativeAssetHandleKey key = list.get_Item(i);
			if (materials.TryGetValue(key, out var value))
			{
				value.shader = shader;
			}
		}
	}

	public void ReplaceOthers()
	{
		if (_shaderMapping == null)
		{
			return;
		}
		Renderer[] array = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		foreach (Renderer renderer in array)
		{
			Material[] array2 = new Material[renderer.sharedMaterials.Length];
			for (int j = 0; j < renderer.sharedMaterials.Length; j++)
			{
				Material material = renderer.sharedMaterials[j];
				if (!(material == null))
				{
					string name = material.shader.name;
					if (TryGetMappedMaterial(name, out var material2))
					{
						array2[j] = material2;
					}
					else
					{
						array2[j] = material;
					}
				}
			}
			renderer.sharedMaterials = array2;
		}
	}

	public void ReplaceOthersShader()
	{
		if (_shaderMapping == null)
		{
			return;
		}
		Renderer[] array = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		foreach (Renderer renderer in array)
		{
			for (int j = 0; j < renderer.sharedMaterials.Length; j++)
			{
				Material material = renderer.sharedMaterials[j];
				if (!(material == null))
				{
					string name = material.shader.name;
					if (TryGetMappedMaterial(name, out var material2))
					{
						renderer.sharedMaterials[j].shader = material2.shader;
					}
				}
			}
		}
	}

	public void ReplaceOthersSimple()
	{
		Shader shader = Shader.Find("Universal Render Pipeline/Custom/UnlitWithDotsInstancing");
		if (shader == null)
		{
			return;
		}
		Material material = AssetManager.Instance.NewMaterial("AssetsLoader ReplaceOthersSimple", shader);
		material.SetFloat("_FADE", 1f);
		material.SetFloat("_FadeClip", 0f);
		Renderer[] array = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		foreach (Renderer renderer in array)
		{
			Material[] array2 = new Material[renderer.sharedMaterials.Length];
			for (int j = 0; j < renderer.sharedMaterials.Length; j++)
			{
				if (!(renderer.sharedMaterials[j] == null))
				{
					array2[j] = material;
				}
			}
			renderer.sharedMaterials = array2;
		}
	}

	public void ReplaceOthersSimpleShader()
	{
		Shader shader = Shader.Find("Universal Render Pipeline/Custom/UnlitWithDotsInstancing");
		if (shader == null)
		{
			return;
		}
		Renderer[] array = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		foreach (Renderer renderer in array)
		{
			for (int j = 0; j < renderer.sharedMaterials.Length; j++)
			{
				if (!(renderer.sharedMaterials[j] == null))
				{
					renderer.sharedMaterials[j].shader = shader;
				}
			}
		}
	}

	private bool TryGetMappedMaterial(string shaderName, out Material material)
	{
		material = null;
		if (_shaderMapping == null || !_shaderMapping.remappingMatDict.ContainsKey(shaderName))
		{
			return false;
		}
		material = _shaderMapping.remappingMatDict.get_Item(shaderName);
		return true;
	}
}
