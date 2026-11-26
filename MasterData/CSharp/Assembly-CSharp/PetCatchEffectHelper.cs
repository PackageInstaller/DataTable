using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Pool;

[ExecuteInEditMode]
public class PetCatchEffectHelper : SubEffectBase
{
	private struct EffectMatProps
	{
		public int stencilRef;

		public int stencilComp;

		public int renderQueue;
	}

	private const string Owner = "PetCatchEffectHelper";

	[Header("Renderer")]
	public GameObject characterRoot;

	public List<Material> charMaterials = new List<Material>();

	public List<Material> effectMaterials = new List<Material>();

	public List<Renderer> renderers = new List<Renderer>();

	[Header("Rim")]
	public Color rimColor = Color.white;

	public float rimStrength;

	public float fresnelPow = 5f;

	[Header("Stencil")]
	[ReadOnly]
	public int stencilRef = 129;

	[ReadOnly]
	public int stencilComp = 6;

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
	public float zOffset = 0.5f;

	[ReadOnly]
	public int rendererQueueBias = -2;

	private MaterialPropertyBlock props;

	private readonly List<int> sortOrder = new List<int>();

	private readonly List<EffectMatProps> effectMatProps = new List<EffectMatProps>();

	private bool m_IsRimOff;

	private readonly List<Material> tempSharedMaterials = new List<Material>();

	protected override void OnEnable()
	{
		base.OnEnable();
		if (characterRoot == null)
		{
			characterRoot = gameObject;
		}
		EnsurePropertyBlock();
		m_IsRimOff = false;
		CollectMaterials();
		SetProps();
	}

	private void OnDisable()
	{
		ClearProps();
		ClearLists();
		m_IsRimOff = false;
	}

	public void HideOrShowRimEffect(bool _isShow)
	{
		SetProps(_isShow);
		m_IsRimOff = true;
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
		m_IsRimOff = false;
	}

	private void Update()
	{
		SetProps(!m_IsRimOff);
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
		}
		else
		{
			List<SkinnedMeshRenderer> list = CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Get();
			characterRoot.GetComponentsInChildren(list);
			foreach (SkinnedMeshRenderer item2 in list)
			{
				if (!item2.name.Contains("mesh_"))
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
			CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Release(list);
		}
		List<Renderer> list2 = CollectionPool<List<Renderer>, Renderer>.Get();
		characterRoot.GetComponentsInChildren(list2);
		foreach (Renderer item3 in list2)
		{
			renderers.Add(item3);
			sortOrder.Add(item3.sortingOrder);
			tempSharedMaterials.Clear();
			item3.GetSharedMaterials(tempSharedMaterials);
			foreach (Material tempSharedMaterial2 in tempSharedMaterials)
			{
				if (tempSharedMaterial2 != null && tempSharedMaterial2.shader != null && !effectMaterials.Contains(tempSharedMaterial2) && tempSharedMaterial2.shader.name.Contains("Effect/"))
				{
					effectMaterials.Add(tempSharedMaterial2);
					effectMatProps.Add(new EffectMatProps
					{
						renderQueue = tempSharedMaterial2.renderQueue,
						stencilRef = (tempSharedMaterial2.HasProperty(MaterialPropId.StencilRef) ? tempSharedMaterial2.GetInt(MaterialPropId.StencilRef) : 128),
						stencilComp = (tempSharedMaterial2.HasProperty(MaterialPropId.StencilComp) ? tempSharedMaterial2.GetInt(MaterialPropId.StencilComp) : 6)
					});
				}
			}
		}
		CollectionPool<List<Renderer>, Renderer>.Release(list2);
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
			renderQueueBias = rendererQueueBias
		};
		EffectUtility.EffectStencilArgs args2 = new EffectUtility.EffectStencilArgs
		{
			stencilRef = stencilRef,
			stencilComp = stencilComp,
			renderQueueBias = rendererQueueBias
		};
		foreach (Material charMaterial in charMaterials)
		{
			if (!(charMaterial == null) && !(charMaterial.shader == null))
			{
				charMaterial.SetColor(MaterialPropId.RimLightColor, rimColor);
				if (_isRim)
				{
					charMaterial.SetFloat(MaterialPropId.RimLightStrength, rimStrength);
				}
				else
				{
					charMaterial.SetFloat(MaterialPropId.RimLightStrength, 0f);
				}
				charMaterial.SetFloat(MaterialPropId.FresnelPow, fresnelPow);
				EffectUtility.SetCharacterStencil(charMaterial, in args);
			}
		}
		foreach (Material effectMaterial in effectMaterials)
		{
			if (!(effectMaterial == null) && !(effectMaterial.shader == null))
			{
				EffectUtility.SetEffectStencil(effectMaterial, in args2);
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
		foreach (Material charMaterial in charMaterials)
		{
			if (!(charMaterial == null) && !(charMaterial.shader == null))
			{
				ClearCharacterData(charMaterial);
			}
		}
		for (int i = 0; i < effectMaterials.Count; i++)
		{
			Material material = effectMaterials.get_Item(i);
			if (!(material == null) && !(material.shader == null))
			{
				ClearEffectData(material, i);
			}
		}
		MaterialPropertyBlock materialPropertyBlock = props;
		if (renderers.Count > 0)
		{
			materialPropertyBlock = EnsurePropertyBlock();
		}
		for (int j = 0; j < renderers.Count; j++)
		{
			Renderer renderer = renderers.get_Item(j);
			if (!(null == renderer))
			{
				renderers.get_Item(j).sortingOrder = sortOrder.get_Item(j);
				renderer.AZGetPropertyBlock("PetCatchEffectHelper", materialPropertyBlock);
				EffectUtility.SetStencilZOffset(materialPropertyBlock, 0f);
				renderer.AZSetPropertyBlock("PetCatchEffectHelper", materialPropertyBlock);
			}
		}
	}

	private void ClearCharacterData(Material m)
	{
		m.SetColor(MaterialPropId.RimLightColor, Color.white);
		m.SetFloat(MaterialPropId.RimLightStrength, 0f);
		m.SetFloat(MaterialPropId.FresnelPow, 5f);
		EffectUtility.ClearCharacterStencil(m, resetPerspectcor: false);
	}

	private void ClearEffectData(Material m, int index)
	{
		EffectUtility.EffectStencilRestoreArgs args = new EffectUtility.EffectStencilRestoreArgs
		{
			stencilRef = effectMatProps.get_Item(index).stencilRef,
			stencilComp = effectMatProps.get_Item(index).stencilComp,
			renderQueue = effectMatProps.get_Item(index).renderQueue
		};
		EffectUtility.RestoreEffectStencil(m, in args);
	}

	private void ClearLists()
	{
		charMaterials.Clear();
		effectMaterials.Clear();
		renderers.Clear();
		sortOrder.Clear();
		effectMatProps.Clear();
		tempSharedMaterials.Clear();
	}

	private MaterialPropertyBlock EnsurePropertyBlock()
	{
		return props ?? (props = new MaterialPropertyBlock());
	}
}
