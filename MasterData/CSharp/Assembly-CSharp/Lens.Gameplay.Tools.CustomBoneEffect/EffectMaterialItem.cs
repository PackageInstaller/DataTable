using System;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Tools.CustomBoneEffect;

[Serializable]
public class EffectMaterialItem
{
	public string name;

	[SerializeField]
	private Material m_effectMaterial;

	public string path;

	public string guid;

	public EffectMaterialItem(Material item)
	{
		name = item.name;
		SetItem(item);
	}

	public void SetItem(Material item)
	{
	}

	public Material GetMaterial()
	{
		_ = Define.projectType;
		return m_effectMaterial;
	}
}
