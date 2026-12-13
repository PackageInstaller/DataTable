using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneUnitMaterialSet : MonoBehaviour
{
	public Renderer[] m_renders;

	[Header("正常效果材质")]
	public Material m_normalMaterial;

	[Header("减益效果材质")]
	public Material m_debuffMaterial;

	public void SetMaterialToNormal()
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
				particleSystemRenderer.trailMaterial = m_normalMaterial;
			}
			obj.material = m_normalMaterial;
		}
	}

	public void SetMaterialToDeBuff()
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
				particleSystemRenderer.trailMaterial = m_debuffMaterial;
			}
			obj.material = m_debuffMaterial;
		}
	}
}
