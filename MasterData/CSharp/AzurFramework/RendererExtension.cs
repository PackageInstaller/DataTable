using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class RendererExtension
{
	public struct BlockData
	{
		public int index;

		public string owner;

		public Renderer renderer;

		public EMpbOperateType operateType;

		public bool isValid => renderer;
	}

	public enum EMpbOperateType
	{
		Get,
		Set,
		Remove
	}

	public static void ReplaceSharedMaterials(this Renderer r, IList<Material> materials)
	{
		int num = Enumerable.Count(materials);
		Material[] sharedMaterials = r.sharedMaterials;
		if (sharedMaterials.Length >= num)
		{
			for (int i = 0; i < num; i++)
			{
				sharedMaterials[i] = materials.get_Item(i);
			}
			r.sharedMaterials = sharedMaterials;
		}
		else
		{
			r.sharedMaterials = materials.ToArray();
		}
	}

	public static void AddShareMaterialsRange(this Renderer r, Material[] materials)
	{
		if (materials == null || materials.Length == 0)
		{
			return;
		}
		Material[] sharedMaterials = r.sharedMaterials;
		int num = 0;
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			if (num >= materials.Length)
			{
				break;
			}
			if (!sharedMaterials[i])
			{
				sharedMaterials[i] = materials[num];
				num++;
			}
		}
		int num2 = materials.Length - num;
		if (num2 > 0)
		{
			Material[] array = new Material[sharedMaterials.Length + num2];
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				array[j] = sharedMaterials[j];
			}
			for (int k = 0; k < num2; k++)
			{
				array[sharedMaterials.Length + k] = materials[num + k];
			}
			r.sharedMaterials = array;
		}
		else
		{
			r.sharedMaterials = sharedMaterials;
		}
	}

	public static void AddShareMaterialsRange(this Renderer r, IList<Material> materials)
	{
		if (materials == null || materials.Count == 0)
		{
			return;
		}
		Material[] sharedMaterials = r.sharedMaterials;
		int num = 0;
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			if (num >= materials.Count)
			{
				break;
			}
			if (!sharedMaterials[i])
			{
				sharedMaterials[i] = materials.get_Item(num);
				num++;
			}
		}
		int num2 = materials.Count - num;
		if (num2 > 0)
		{
			Material[] array = new Material[sharedMaterials.Length + num2];
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				array[j] = sharedMaterials[j];
			}
			for (int k = 0; k < num2; k++)
			{
				array[sharedMaterials.Length + k] = materials.get_Item(num + k);
			}
			r.sharedMaterials = array;
		}
		else
		{
			r.sharedMaterials = sharedMaterials;
		}
	}

	public static void RemoveShareMaterialsRange(this Renderer r, Material[] materials)
	{
		Material[] sharedMaterials = r.sharedMaterials;
		if (materials == null || materials.Length == 0 || sharedMaterials == null || sharedMaterials.Length == 0)
		{
			return;
		}
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			for (int j = 0; j < materials.Length; j++)
			{
				if (sharedMaterials[i] == materials[j])
				{
					sharedMaterials[i] = null;
					break;
				}
			}
		}
		r.sharedMaterials = sharedMaterials;
	}

	public static void RemoveShareMaterialsRange(this Renderer r, List<Material> materials)
	{
		Material[] sharedMaterials = r.sharedMaterials;
		if (materials == null || materials.Count == 0 || sharedMaterials == null || sharedMaterials.Length == 0)
		{
			return;
		}
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			for (int j = 0; j < materials.Count; j++)
			{
				if (sharedMaterials[i] == materials.get_Item(j))
				{
					sharedMaterials[i] = null;
					break;
				}
			}
		}
		r.sharedMaterials = sharedMaterials;
	}

	public static bool TryGetBlockData(this Renderer r, out BlockData data)
	{
		return r.TryGetBlockData(-1, out data);
	}

	public static bool TryGetBlockData(this Renderer r, int index, out BlockData data)
	{
		data = default;
		return false;
	}

	public static void AZGetPropertyBlock(this Renderer r, string owner, MaterialPropertyBlock b)
	{
		if ((bool)r)
		{
			r.GetPropertyBlock(b);
		}
	}

	public static void AZSetPropertyBlock(this Renderer r, string owner, MaterialPropertyBlock b)
	{
		if ((bool)r)
		{
			r.SetPropertyBlock(b);
		}
	}

	[Obsolete("index版本即将废弃，新增代码禁止使用", false)]
	public static void AZGetPropertyBlock(this Renderer r, string owner, MaterialPropertyBlock b, int index)
	{
		if ((bool)r)
		{
			r.GetPropertyBlock(b, index);
		}
	}

	[Obsolete("index版本即将废弃，新增代码禁止使用", false)]
	public static void AZSetPropertyBlock(this Renderer r, string owner, MaterialPropertyBlock b, int index)
	{
		if ((bool)r)
		{
			r.SetPropertyBlock(b, index);
		}
	}

	public static void SetFloat(this MeshRenderer renderer, string field, float value)
	{
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		renderer.AZGetPropertyBlock("CSharpExtension", materialPropertyBlock);
		materialPropertyBlock.SetFloat(field, value);
		renderer.AZSetPropertyBlock("CSharpExtension", materialPropertyBlock);
		materialPropertyBlock.Clear();
		materialPropertyBlock = null;
	}

	public static void SetTexture(this MeshRenderer renderer, string field, Texture value)
	{
		Material material = renderer.material;
		material.SetTexture(field, value);
		renderer.material = material;
	}
}
