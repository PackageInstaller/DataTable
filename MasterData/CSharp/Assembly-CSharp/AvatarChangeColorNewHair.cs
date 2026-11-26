using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.Avatar;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(DynamicCharacterAvatar))]
public class AvatarChangeColorNewHair : MonoBehaviour
{
	public Color colorMinR;

	private Color m_CurrentColorMinR;

	private string m_ColorMinRKey = "_ColorMinR";

	public Color colorMaxR;

	private Color m_CurrentColorMaxR;

	private string m_ColorMaxRKey = "_ColorMaxR";

	private List<MaterialPropertyBlock> m_HairMaterialPropertyBlocks = new List<MaterialPropertyBlock>();

	private List<int> m_MaterialIndexs = new List<int>();

	[HideInInspector]
	public DynamicCharacterAvatar dynamicAvatar;

	private bool m_IsColorMinRDirty;

	private bool m_IsColorMaxRDirty;

	private void Awake()
	{
		dynamicAvatar = GetComponent<DynamicCharacterAvatar>();
		Init();
	}

	public void Init()
	{
		if (dynamicAvatar != null && Define.projectType == EProjectType.Bundle)
		{
			dynamicAvatar.CharacterUpdated.AddListener(CharacterUpdated);
		}
		if (dynamicAvatar.isComplete)
		{
			CharacterUpdated(dynamicAvatar.avatarData);
		}
	}

	public void UnInit()
	{
		if (dynamicAvatar != null && Define.projectType == EProjectType.Bundle)
		{
			dynamicAvatar.CharacterUpdated.RemoveListener(CharacterUpdated);
		}
	}

	private void OnDestroy()
	{
		UnInit();
	}

	public void CharacterUpdated(AvatarData data)
	{
		SkinnedMeshRenderer renderer = data.GetRenderer(0);
		Material[] sharedMaterials = renderer.sharedMaterials;
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			Material material = sharedMaterials[i];
			if (material.name.Contains("hair"))
			{
				MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
				renderer.AZGetPropertyBlock("AvatarChangeColorNewHair", materialPropertyBlock, i);
				colorMinR = material.GetColor(m_ColorMinRKey);
				colorMaxR = material.GetColor(m_ColorMaxRKey);
				m_HairMaterialPropertyBlocks.Add(materialPropertyBlock);
				m_MaterialIndexs.Add(i);
			}
		}
	}

	private MaterialPropertyBlock GetMaterialPropertyBlock(int index, int materialIndex)
	{
		if (m_HairMaterialPropertyBlocks.get_Item(index) == null)
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			dynamicAvatar.avatarData.GetRenderer(0).AZGetPropertyBlock("AvatarChangeColorNewHair", materialPropertyBlock, materialIndex);
			m_HairMaterialPropertyBlocks.set_Item(index, materialPropertyBlock);
		}
		return m_HairMaterialPropertyBlocks.get_Item(index);
	}

	private void LateUpdate()
	{
		UpdateColor();
	}

	private void UpdateColor()
	{
		if (!m_IsColorMinRDirty && !colorMinR.Equals(m_CurrentColorMinR))
		{
			m_IsColorMinRDirty = true;
		}
		if (!m_IsColorMaxRDirty && !colorMaxR.Equals(m_CurrentColorMaxR))
		{
			m_IsColorMaxRDirty = true;
		}
		if ((!m_IsColorMinRDirty && !m_IsColorMaxRDirty) || !dynamicAvatar.isComplete)
		{
			return;
		}
		SkinnedMeshRenderer renderer = dynamicAvatar.avatarData.GetRenderer(0);
		if (m_IsColorMinRDirty)
		{
			m_CurrentColorMinR.r = colorMinR.r;
			m_CurrentColorMinR.g = colorMinR.g;
			m_CurrentColorMinR.b = colorMinR.b;
			m_CurrentColorMinR.a = colorMinR.a;
			for (int i = 0; i < m_HairMaterialPropertyBlocks.Count; i++)
			{
				GetMaterialPropertyBlock(i, m_MaterialIndexs.get_Item(i))?.SetColor(m_ColorMinRKey, m_CurrentColorMinR);
			}
			m_IsColorMinRDirty = false;
		}
		if (m_IsColorMaxRDirty)
		{
			m_CurrentColorMaxR.r = colorMaxR.r;
			m_CurrentColorMaxR.g = colorMaxR.g;
			m_CurrentColorMaxR.b = colorMaxR.b;
			m_CurrentColorMaxR.a = colorMaxR.a;
			for (int j = 0; j < m_HairMaterialPropertyBlocks.Count; j++)
			{
				GetMaterialPropertyBlock(j, m_MaterialIndexs.get_Item(j))?.SetColor(m_ColorMaxRKey, m_CurrentColorMaxR);
			}
			m_IsColorMaxRDirty = false;
		}
		for (int k = 0; k < m_HairMaterialPropertyBlocks.Count; k++)
		{
			renderer.AZSetPropertyBlock("AvatarChangeColorNewHair", m_HairMaterialPropertyBlocks.get_Item(k), m_MaterialIndexs.get_Item(k));
		}
	}
}
