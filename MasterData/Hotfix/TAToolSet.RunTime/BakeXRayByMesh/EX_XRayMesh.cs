using System.Collections.Generic;
using UnityEngine;

namespace BakeXRayByMesh;

public class EX_XRayMesh : MonoBehaviour
{
	private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

	[SerializeField]
	private List<SkinnedMeshRenderer> m_SelectOutlineRenderers;

	[SerializeField]
	private Material m_Material;

	private void OnEnable()
	{
		SetAllRenderers(active: true);
	}

	private void OnDisable()
	{
		SetAllRenderers(active: false);
	}

	public List<SkinnedMeshRenderer> GetAllRenderers()
	{
		return m_SelectOutlineRenderers;
	}

	public void SetRenderers(List<SkinnedMeshRenderer> renderers)
	{
		m_SelectOutlineRenderers = renderers;
	}

	public void SetMaterial(Material material)
	{
		m_Material = material;
	}

	public void SetMaterialColor(Color color)
	{
		m_Material.SetColor(BaseColor, color);
	}

	public void SetAllRenderers(bool active)
	{
		if (m_SelectOutlineRenderers != null)
		{
			for (int i = 0; i < m_SelectOutlineRenderers.Count; i++)
			{
				m_SelectOutlineRenderers.get_Item(i).enabled = active;
			}
		}
	}
}
