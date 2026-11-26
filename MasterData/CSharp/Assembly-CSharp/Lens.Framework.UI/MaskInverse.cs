using System;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class MaskInverse : MonoBehaviour, IMaterialModifier
{
	private static readonly int _stencilComp = Shader.PropertyToID("_StencilComp");

	private Material m_NewMaterial;

	public Material GetModifiedMaterial(Material baseMaterial)
	{
		if (m_NewMaterial != null)
		{
			AssetManager.Instance.DestroyNewAsset(ref m_NewMaterial);
		}
		m_NewMaterial = AssetManager.Instance.NewMaterial("MaskInverse", baseMaterial);
		m_NewMaterial.SetFloat(_stencilComp, Convert.ToSingle(CompareFunction.NotEqual));
		return m_NewMaterial;
	}

	public void OnDestroy()
	{
		if (m_NewMaterial != null)
		{
			AssetManager.Instance.DestroyNewAsset(ref m_NewMaterial);
		}
	}
}
