using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Managers;
using UnityEngine;

[ExecuteAlways]
public class StencilRefSet : MonoBehaviour
{
	public enum StencilComp
	{
		Disabled,
		Never,
		Less,
		Equal,
		LessEqual,
		Greater,
		NotEqual,
		GreaterEqual,
		Always
	}

	public List<Renderer> renderers = new List<Renderer>();

	public int stencilRef;

	public StencilComp stencilComp = StencilComp.Always;

	private bool record;

	private List<int> oriRenderQueues = new List<int>();

	private List<int> oriStencilRefs = new List<int>();

	private void OnEnable()
	{
		record = false;
		oriRenderQueues.Clear();
		oriStencilRefs.Clear();
		UpdateMaterial(1);
	}

	private void OnDisable()
	{
		Reset();
	}

	private void OnDestroy()
	{
		Reset();
		DestroyRenderMat();
	}

	private void Reset()
	{
		UpdateMaterial(0);
		oriRenderQueues.Clear();
		oriStencilRefs.Clear();
		record = false;
	}

	private void UpdateMaterial(int mode)
	{
		if (renderers == null || renderers.Count <= 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < renderers.Count; i++)
		{
			Renderer renderer = renderers.get_Item(i);
			if (renderer == null)
			{
				continue;
			}
			Material[] array = (Application.isPlaying ? renderer.MaterialsGet("StencilRefSet") : renderer.sharedMaterials);
			if (array == null || array.Length == 0)
			{
				continue;
			}
			foreach (Material material in array)
			{
				if (!material)
				{
					continue;
				}
				if (!record)
				{
					oriRenderQueues.Add(material.renderQueue);
					oriStencilRefs.Add(material.HasProperty("_StencilRef") ? material.GetInt("_StencilRef") : (CharacterShaderUtility.IsCharacterMaterialShader(material) ? 1 : 128));
				}
				if (CharacterShaderUtility.IsCharacterMaterialShader(material))
				{
					material.SetInt("_StencilRef", (mode == 0) ? 1 : stencilRef);
					if (material.HasProperty("_FaceStencilRef"))
					{
						material.SetInt("_FaceStencilRef", (mode == 0) ? 3 : stencilRef);
					}
					material.SetInt("_StencilComp", (int)((mode == 0) ? StencilComp.Always : stencilComp));
					material.renderQueue = ((mode == 0) ? GetOriginalRenderQueue(num, material) : (GetOriginalRenderQueue(num, material) - 5));
				}
				else if (material.shader != null && material.shader.name.Contains("Effect"))
				{
					material.SetInt("_StencilRef", (mode == 0) ? GetOriginalStencilRef(num, material) : stencilRef);
					material.SetInt("_StencilComp", (int)((mode == 0) ? StencilComp.NotEqual : stencilComp));
				}
				else
				{
					material.SetInt("_StencilRef", (mode == 0) ? GetOriginalStencilRef(num, material) : stencilRef);
					material.SetInt("_StencilComp", (int)((mode == 0) ? StencilComp.Always : stencilComp));
				}
				num++;
			}
		}
		record = true;
	}

	private int GetOriginalRenderQueue(int index, Material material)
	{
		if (index >= oriRenderQueues.Count)
		{
			return material.renderQueue;
		}
		return oriRenderQueues.get_Item(index);
	}

	private int GetOriginalStencilRef(int index, Material material)
	{
		if (index < oriStencilRefs.Count)
		{
			return oriStencilRefs.get_Item(index);
		}
		if (!material.HasProperty("_StencilRef"))
		{
			return 128;
		}
		return material.GetInt("_StencilRef");
	}

	private void DestroyRenderMat()
	{
		if (renderers == null || renderers.Count <= 0 || !Application.isPlaying)
		{
			return;
		}
		foreach (Renderer renderer in renderers)
		{
			if (renderer != null)
			{
				renderer.MaterialsDestroy();
			}
		}
	}
}
