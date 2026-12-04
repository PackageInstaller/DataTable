using UnityEngine;

public class DecoyEffectController : MonoBehaviour
{
	private int m_WorldHeightMinID = Shader.PropertyToID("_WorldHeightMin");

	private int m_WorldHeightMaxID = Shader.PropertyToID("_WorldHeightMax");

	private Material m_DecoyMaterial;

	private void Update()
	{
		if (m_DecoyMaterial == null)
		{
			SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>();
			foreach (SkinnedMeshRenderer obj in componentsInChildren)
			{
				bool flag = false;
				Material[] sharedMaterials = obj.sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if (material.shader.name == "gf_shader/pbr/character/character_holo")
					{
						flag = true;
						m_DecoyMaterial = material;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		if (m_DecoyMaterial == null)
		{
			Debug.LogError("Con't Find Decoy Material !");
			return;
		}
		m_DecoyMaterial.SetFloat(m_WorldHeightMinID, transform.position.y);
		m_DecoyMaterial.SetFloat(m_WorldHeightMaxID, transform.position.y + 1.6f);
	}
}
