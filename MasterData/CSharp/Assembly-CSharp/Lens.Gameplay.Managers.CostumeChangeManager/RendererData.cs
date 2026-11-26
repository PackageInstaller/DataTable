using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Pool;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class RendererData
{
	public string name;

	public int shadowPassIndex;

	public bool hasShadows;

	public SkinnedMeshRenderer renderer;

	private List<MaterialInfo> m_additionInsMaterials;

	public List<Material> materials { get; private set; }

	public bool enabled => renderer.enabled;

	public bool IsValid()
	{
		return renderer;
	}

	public void ApplyEnable(bool enable, ERenderLayer layer)
	{
		renderer.AZSetEnable(enable, layer);
	}

	public void CancelEnable(ERenderLayer layer)
	{
		renderer.AZCancelEnable(layer);
	}

	public RendererData(SkinnedMeshRenderer renderer, AdditionAsset addition)
	{
		SetRenderer(renderer, addition);
	}

	public void SetRendererData(Mesh mesh, Material[] materials, Transform[] bones)
	{
		if (!IsValid())
		{
			return;
		}
		if (this.materials == null)
		{
			this.materials = CollectionPool<List<Material>, Material>.Get();
		}
		else
		{
			this.materials.Clear();
		}
		if (materials != null)
		{
			this.materials.AddRange(materials);
		}
		if (m_additionInsMaterials != null)
		{
			foreach (MaterialInfo additionInsMaterial in m_additionInsMaterials)
			{
				int index = additionInsMaterial.index;
				if (index < this.materials.Count)
				{
					this.materials.set_Item(index, additionInsMaterial.material);
				}
				else
				{
					this.materials.Add(additionInsMaterial.material);
				}
			}
		}
		renderer.sharedMesh = mesh;
		renderer.ReplaceSharedMaterials(this.materials);
		RendererMaterialInstanceManager.RegisterExternalOwned(renderer, "RendererData");
		renderer.AZInjectAllSetter();
		if ((bool)mesh)
		{
			renderer.bones = bones;
		}
	}

	public void SetSkinQuality(SkinQuality quality)
	{
		if (IsValid())
		{
			renderer.quality = quality;
		}
	}

	public void ClearRendererData()
	{
		if (IsValid())
		{
			RendererMaterialInstanceManager.UnregisterExternalOwned(renderer);
			renderer.sharedMesh = null;
			renderer.RemoveShareMaterialsRange(materials);
		}
	}

	public void SetBones(Transform[] bones)
	{
		if ((bool)renderer.sharedMesh)
		{
			renderer.bones = bones;
		}
	}

	public void SetRenderer(SkinnedMeshRenderer renderer, AdditionAsset addition)
	{
		if ((bool)this.renderer && this.renderer != renderer)
		{
			RendererMaterialInstanceManager.UnregisterExternalOwned(this.renderer);
		}
		this.renderer = renderer;
		name = renderer.name;
		ClearAdditionInsMaterials();
		AdditionMaterialData value = null;
		addition?.hashList.TryGetValue(renderer.name, out value);
		if (value == null)
		{
			return;
		}
		if (m_additionInsMaterials == null)
		{
			m_additionInsMaterials = CollectionPool<List<MaterialInfo>, MaterialInfo>.Get();
		}
		foreach (MaterialInfo material3 in value.materials)
		{
			Material material = material3.material;
			Material material2 = AssetManager.Instance.NewMaterial(material.name ?? "", material);
			m_additionInsMaterials.Add(new MaterialInfo
			{
				index = material3.index,
				material = material2
			});
		}
	}

	public void SetSharedMaterialData(CustomBase customBase)
	{
		if ((customBase.rendererNames.Count != 0 && !customBase.rendererNames.Contains(name)) || materials == null)
		{
			return;
		}
		foreach (Material material in materials)
		{
			if ((bool)material)
			{
				customBase.UpdateValue(material);
			}
		}
	}

	public void SetFloat(int propId, float value, bool checkProperty = false)
	{
		List<Material> list = CollectionPool<List<Material>, Material>.Get();
		renderer.GetSharedMaterials(list);
		foreach (Material item in list)
		{
			if ((bool)item)
			{
				item.SetFloat(propId, value);
			}
		}
		CollectionPool<List<Material>, Material>.Release(list);
	}

	public void SetInt(int propId, int value, bool checkProperty = false)
	{
		List<Material> list = CollectionPool<List<Material>, Material>.Get();
		renderer.GetSharedMaterials(list);
		foreach (Material item in list)
		{
			if ((bool)item)
			{
				item.SetInt(propId, value);
			}
		}
		CollectionPool<List<Material>, Material>.Release(list);
	}

	public void SetColor(int propId, Color value, bool checkProperty = false)
	{
		List<Material> list = CollectionPool<List<Material>, Material>.Get();
		renderer.GetSharedMaterials(list);
		foreach (Material item in list)
		{
			if ((bool)item)
			{
				item.SetColor(propId, value);
			}
		}
		CollectionPool<List<Material>, Material>.Release(list);
	}

	public void SetTex(int propId, Texture value, bool checkProperty = false)
	{
		List<Material> list = CollectionPool<List<Material>, Material>.Get();
		renderer.GetSharedMaterials(list);
		foreach (Material item in list)
		{
			if ((bool)item)
			{
				item.SetTexture(propId, value);
			}
		}
		CollectionPool<List<Material>, Material>.Release(list);
	}

	public void SetVector(int propId, Vector3 value)
	{
		List<Material> list = CollectionPool<List<Material>, Material>.Get();
		renderer.GetSharedMaterials(list);
		foreach (Material item in list)
		{
			if ((bool)item)
			{
				item.SetVector(propId, value);
			}
		}
		CollectionPool<List<Material>, Material>.Release(list);
	}

	public void SetKeyword(string value, bool enable)
	{
		List<Material> list = CollectionPool<List<Material>, Material>.Get();
		renderer.GetSharedMaterials(list);
		foreach (Material item in list)
		{
			if ((bool)item)
			{
				if (enable)
				{
					item.EnableKeyword(value);
				}
				else
				{
					item.DisableKeyword(value);
				}
			}
		}
		CollectionPool<List<Material>, Material>.Release(list);
	}

	public void SetMaterialBlockData(CustomBase customBase)
	{
		if (customBase.rendererNames.Count != 0 && !customBase.rendererNames.Contains(name))
		{
			return;
		}
		int propId = Shader.PropertyToID(customBase.key);
		if (customBase is CustomColor customColor)
		{
			SetColor(propId, customColor.value);
		}
		else if (customBase is CustomFloat customFloat)
		{
			SetFloat(propId, customFloat.value);
		}
		else if (customBase is CustomTex customTex)
		{
			if ((bool)customTex.value)
			{
				SetTex(propId, customTex.value);
			}
		}
		else if (customBase is CustomKeyWord customKeyWord)
		{
			SetFloat(propId, customKeyWord.value ? 1 : 0);
		}
		else
		{
			_ = customBase is CustomMaterial;
		}
	}

	public void SetCustomMaterialData(List<CustomBase> list)
	{
		foreach (CustomBase item in list)
		{
			SetMaterialBlockData(item);
		}
	}

	public void ClearBlendShape()
	{
		if (!renderer || !renderer.sharedMesh)
		{
			return;
		}
		for (int num = renderer.sharedMesh.blendShapeCount - 1; num >= 0; num--)
		{
			if (renderer.GetBlendShapeWeight(num) > 0f)
			{
				renderer.SetBlendShapeWeight(num, 0f);
			}
		}
	}

	private void ClearAdditionInsMaterials()
	{
		if (m_additionInsMaterials != null)
		{
			for (int i = 0; i < m_additionInsMaterials.Count; i++)
			{
				MaterialInfo materialInfo = m_additionInsMaterials.get_Item(i);
				AssetManager.Instance.DestroyInstantiatedObj(materialInfo.material);
			}
			CollectionPool<List<MaterialInfo>, MaterialInfo>.Release(m_additionInsMaterials);
		}
		m_additionInsMaterials = null;
	}

	public void Dispose()
	{
		if ((bool)renderer)
		{
			RendererMaterialInstanceManager.UnregisterExternalOwned(renderer);
		}
		ClearAdditionInsMaterials();
		if (materials != null)
		{
			CollectionPool<List<Material>, Material>.Release(materials);
			materials = null;
		}
	}
}
