using Lens.Framework.Core;
using Lens.Gameplay.Managers.Avatar;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(DynamicCharacterAvatar))]
public class AvatarChangeColorHair : MonoBehaviour
{
	public Color color;

	private string m_ColorKeyword = "_ColorAdjust";

	private Color m_CurrentColor;

	private MaterialPropertyBlock m_HairMaterialPropertyBlock;

	private int m_MaterialIndex;

	[HideInInspector]
	public DynamicCharacterAvatar dynamicAvatar;

	private bool m_IsColorDirty;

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
				m_HairMaterialPropertyBlock = new MaterialPropertyBlock();
				renderer.AZGetPropertyBlock("AvatarChangeColorHair", m_HairMaterialPropertyBlock, i);
				color = material.GetColor(m_ColorKeyword);
				m_MaterialIndex = i;
			}
		}
	}

	private MaterialPropertyBlock GetMaterialPropertyBlock()
	{
		if (m_HairMaterialPropertyBlock == null)
		{
			m_HairMaterialPropertyBlock = new MaterialPropertyBlock();
			dynamicAvatar.avatarData.GetRenderer(0).AZGetPropertyBlock("AvatarChangeColorHair", m_HairMaterialPropertyBlock, m_MaterialIndex);
		}
		return m_HairMaterialPropertyBlock;
	}

	private void LateUpdate()
	{
		UpdateColor();
	}

	private void UpdateColor()
	{
		if (!m_IsColorDirty && !color.Equals(m_CurrentColor))
		{
			m_IsColorDirty = true;
		}
		if (m_IsColorDirty && dynamicAvatar.isComplete)
		{
			SkinnedMeshRenderer renderer = dynamicAvatar.avatarData.GetRenderer(0);
			if (m_IsColorDirty)
			{
				m_CurrentColor.r = color.r;
				m_CurrentColor.g = color.g;
				m_CurrentColor.b = color.b;
				m_CurrentColor.a = color.a;
				GetMaterialPropertyBlock()?.SetColor(m_ColorKeyword, color);
				m_IsColorDirty = false;
			}
			renderer.AZSetPropertyBlock("AvatarChangeColorHair", m_HairMaterialPropertyBlock, m_MaterialIndex);
		}
	}
}
