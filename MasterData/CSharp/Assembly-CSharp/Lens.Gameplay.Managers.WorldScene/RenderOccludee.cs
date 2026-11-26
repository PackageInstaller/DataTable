using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class RenderOccludee : MonoBehaviour
{
	[SerializeField]
	private LODGroup m_lodGroup;

	[SerializeField]
	private Renderer m_render;

	public void Awake()
	{
		if (!m_lodGroup)
		{
			m_lodGroup = GetComponentInChildren<LODGroup>();
		}
		if (!m_lodGroup)
		{
			m_render = GetComponentInChildren<Renderer>();
		}
	}

	public void OnEnable()
	{
		if ((bool)m_lodGroup)
		{
			OcclusionManager.RegisterOccludee(m_lodGroup, isStatic: false);
		}
		else if ((bool)m_render)
		{
			OcclusionManager.RegisterOccludee(m_render, isStatic: false);
		}
	}

	public void OnDisable()
	{
		if ((bool)m_lodGroup)
		{
			OcclusionManager.UnRegisterOccludee(m_lodGroup);
		}
		else if ((bool)m_render)
		{
			OcclusionManager.UnRegisterOccludee(m_render);
		}
	}
}
