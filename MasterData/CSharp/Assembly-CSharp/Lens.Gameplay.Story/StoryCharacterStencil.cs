using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace Lens.Gameplay.Story;

[ExecuteInEditMode]
public class StoryCharacterStencil : SubEffectBase
{
	private const string Owner = "PetCatchEffectHelper";

	[Header("Renderer")]
	public GameObject characterRoot;

	public List<Material> charMaterials = new List<Material>();

	public List<Renderer> renderers = new List<Renderer>();

	[Header("Perspective")]
	[Range(1f, 20f)]
	public float perspectcor = 20f;

	[Header("Stencil")]
	[ReadOnly]
	public int stencilRef = 129;

	[ReadOnly]
	public int stencilComp = 3;

	[ReadOnly]
	public int stencilReadMask = 255;

	[ReadOnly]
	public int stencilWriteMask = 127;

	[Header("Others")]
	[ReadOnly]
	public int faceStencilRefOffset;

	[ReadOnly]
	public int faceStencilWriteMask;

	[ReadOnly]
	public float zOffset;

	[ReadOnly]
	public int rendererQueueBias;

	private MaterialPropertyBlock props;

	private readonly List<int> sortOrder = new List<int>();

	private readonly List<Material> tempSharedMaterials = new List<Material>();

	public void SetCharacter(GameObject character)
	{
		ClearProps();
		ClearLists();
		if (character != null)
		{
			characterRoot = character;
			EnsurePropertyBlock();
			CollectMaterials();
			SetProps();
		}
		else
		{
			characterRoot = null;
		}
	}

	protected override void Bind(IModel model)
	{
		UnBind();
		characterRoot = model.gameObject;
		CollectMaterials();
		SetProps();
	}

	protected override void UnBind()
	{
		ClearProps();
		ClearLists();
	}

	private void CollectMaterials()
	{
		ClearLists();
		if (characterRoot == null)
		{
			return;
		}
		BiologyAvatar componentInChildren = characterRoot.GetComponentInChildren<BiologyAvatar>();
		if (componentInChildren != null)
		{
			foreach (KeyValuePair<string, AvatarPart> item in componentInChildren.part.avatarPartMap)
			{
				item.Value.GetAllInsMaterialNoAlloc(charMaterials);
			}
			List<MeshRenderer> list = CollectionPool<List<MeshRenderer>, MeshRenderer>.Get();
			characterRoot.GetComponentsInChildren(list);
			foreach (MeshRenderer item2 in list)
			{
				if (!item2.name.Contains("mesh_exp"))
				{
					continue;
				}
				tempSharedMaterials.Clear();
				item2.GetSharedMaterials(tempSharedMaterials);
				foreach (Material tempSharedMaterial in tempSharedMaterials)
				{
					if (tempSharedMaterial != null && tempSharedMaterial.shader != null && tempSharedMaterial.shader.name.Contains("Character/"))
					{
						charMaterials.Add(tempSharedMaterial);
					}
				}
			}
			CollectionPool<List<MeshRenderer>, MeshRenderer>.Release(list);
		}
		else
		{
			List<SkinnedMeshRenderer> list2 = CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Get();
			characterRoot.GetComponentsInChildren(list2);
			foreach (SkinnedMeshRenderer item3 in list2)
			{
				if (!item3.name.Contains("mesh_"))
				{
					continue;
				}
				tempSharedMaterials.Clear();
				item3.GetSharedMaterials(tempSharedMaterials);
				foreach (Material tempSharedMaterial2 in tempSharedMaterials)
				{
					if (tempSharedMaterial2 != null && tempSharedMaterial2.shader != null && tempSharedMaterial2.shader.name.Contains("Character/"))
					{
						charMaterials.Add(tempSharedMaterial2);
					}
				}
			}
			CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Release(list2);
		}
		List<Renderer> list3 = CollectionPool<List<Renderer>, Renderer>.Get();
		characterRoot.GetComponentsInChildren(list3);
		foreach (Renderer item4 in list3)
		{
			renderers.Add(item4);
			sortOrder.Add(item4.sortingOrder);
		}
		CollectionPool<List<Renderer>, Renderer>.Release(list3);
	}

	private void SetProps(bool _isRim = true)
	{
		EffectUtility.CharacterStencilArgs args = new EffectUtility.CharacterStencilArgs
		{
			stencilRef = stencilRef,
			faceStencilRef = 131 + faceStencilRefOffset,
			faceStencilReadMask = stencilRef,
			faceStencilWriteMask = 3 + faceStencilWriteMask,
			hairStencilRef = stencilRef,
			hairWriteMask = stencilWriteMask,
			stencilComp = stencilComp,
			stencilReadMask = stencilReadMask,
			stencilWriteMask = stencilWriteMask,
			renderQueueBias = rendererQueueBias,
			perspectcor = perspectcor,
			setPerspectcor = true,
			syncEyebrowStencilRef = true
		};
		foreach (Material charMaterial in charMaterials)
		{
			if (!(charMaterial == null) && !(charMaterial.shader == null))
			{
				EffectUtility.SetCharacterStencil(charMaterial, in args);
			}
		}
		MaterialPropertyBlock materialPropertyBlock = EnsurePropertyBlock();
		foreach (Renderer renderer in renderers)
		{
			if (!(null == renderer))
			{
				renderer.sortingOrder = 0;
				renderer.AZGetPropertyBlock("PetCatchEffectHelper", materialPropertyBlock);
				EffectUtility.SetStencilZOffset(materialPropertyBlock, zOffset);
				renderer.AZSetPropertyBlock("PetCatchEffectHelper", materialPropertyBlock);
			}
		}
	}

	private void ClearProps()
	{
		List<Material> list = CollectionPool<List<Material>, Material>.Get();
		foreach (Material charMaterial in charMaterials)
		{
			if (!(charMaterial == null) && !(charMaterial.shader == null) && !list.Contains(charMaterial))
			{
				ClearCharacterData(charMaterial);
				list.Add(charMaterial);
			}
		}
		ClearCurrentRendererCharacterMaterials(list);
		CollectionPool<List<Material>, Material>.Release(list);
		MaterialPropertyBlock materialPropertyBlock = props;
		if (renderers.Count > 0)
		{
			materialPropertyBlock = EnsurePropertyBlock();
		}
		for (int i = 0; i < renderers.Count; i++)
		{
			Renderer renderer = renderers.get_Item(i);
			if (!(null == renderer))
			{
				renderers.get_Item(i).sortingOrder = sortOrder.get_Item(i);
				renderer.AZGetPropertyBlock("PetCatchEffectHelper", materialPropertyBlock);
				EffectUtility.SetStencilZOffset(materialPropertyBlock, 0f);
				renderer.AZSetPropertyBlock("PetCatchEffectHelper", materialPropertyBlock);
			}
		}
	}

	private void ClearCurrentRendererCharacterMaterials(List<Material> clearedMaterials)
	{
		if (characterRoot == null)
		{
			return;
		}
		List<Renderer> list = CollectionPool<List<Renderer>, Renderer>.Get();
		List<Material> list2 = CollectionPool<List<Material>, Material>.Get();
		characterRoot.GetComponentsInChildren(list);
		foreach (Renderer item in list)
		{
			if (item == null)
			{
				continue;
			}
			list2.Clear();
			item.GetSharedMaterials(list2);
			foreach (Material item2 in list2)
			{
				if (!(item2 == null) && !(item2.shader == null) && item2.shader.name.Contains("Character/") && !clearedMaterials.Contains(item2))
				{
					ClearCharacterData(item2);
					clearedMaterials.Add(item2);
				}
			}
		}
		CollectionPool<List<Material>, Material>.Release(list2);
		CollectionPool<List<Renderer>, Renderer>.Release(list);
	}

	private void ClearCharacterData(Material m)
	{
		EffectUtility.ClearCharacterStencil(m, resetPerspectcor: true);
	}

	private void ClearLists()
	{
		charMaterials.Clear();
		renderers.Clear();
		sortOrder.Clear();
		tempSharedMaterials.Clear();
	}

	private MaterialPropertyBlock EnsurePropertyBlock()
	{
		return props ?? (props = new MaterialPropertyBlock());
	}
}
