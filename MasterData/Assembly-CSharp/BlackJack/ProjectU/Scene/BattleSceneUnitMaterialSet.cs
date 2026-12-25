using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneUnitMaterialSet : MonoBehaviour
{
	public Renderer[] m_renders;

	[Header("正常效果材质")]
	public Material m_normalMaterial;

	[Header("减益效果材质")]
	public Material m_debuffMaterial;

	[Header("我方效果材质")]
	public Material m_allyMaterial;

	[Header("敌方效果材质")]
	public Material m_enemyMaterial;

	public void SetMaterialToNormal()
	{
		SetMaterial(m_normalMaterial);
	}

	public void SetMaterialToDeBuff()
	{
		SetMaterial(m_debuffMaterial);
	}

	public void SetMaterialByCamp(bool p1)
	{
		Material material = (p1 ? m_allyMaterial : m_enemyMaterial);
		SetMaterial(material);
	}

	private void SetMaterial(Material p1)
	{
		if (m_renders == null)
		{
			return;
		}
		Renderer[] renders = m_renders;
		foreach (Renderer obj in renders)
		{
			ParticleSystemRenderer particleSystemRenderer = obj as ParticleSystemRenderer;
			if (particleSystemRenderer != null)
			{
				particleSystemRenderer.trailMaterial = p1;
			}
			obj.material = p1;
		}
	}
}
