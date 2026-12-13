using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SmoothChangeMaterialHandler : SmoothChangeHandlerBase
{
	private readonly HashSet<Renderer> m_rendererList = new HashSet<Renderer>();

	private float m_factor;

	public static int SmoothChangeIntensityShaderNameId = Shader.PropertyToID("_SmoothChangeIntensity");

	public void Awake()
	{
		m_rendererList.Clear();
		Renderer[] componentsInChildren = transform.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer.sharedMaterial == null) && renderer.sharedMaterial.HasProperty(SmoothChangeIntensityShaderNameId))
			{
				m_rendererList.Add(renderer);
			}
		}
	}

	public void AddRendererFromObj(GameObject _1)
	{
		if (_1 == null)
		{
			return;
		}
		Renderer[] componentsInChildren = _1.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer.sharedMaterial == null) && renderer.sharedMaterial.HasProperty(SmoothChangeIntensityShaderNameId))
			{
				if (!Application.isPlaying)
				{
					renderer.material.SetFloat(SmoothChangeIntensityShaderNameId, m_factor);
				}
				else
				{
					renderer.sharedMaterial.SetFloat(SmoothChangeIntensityShaderNameId, m_factor);
				}
				m_rendererList.Add(renderer);
			}
		}
	}

	public void RemoveRendererFromObj(GameObject _1)
	{
		if (_1 == null)
		{
			return;
		}
		Renderer[] componentsInChildren = _1.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer.sharedMaterial == null) && renderer.sharedMaterial.HasProperty(SmoothChangeIntensityShaderNameId))
			{
				m_rendererList.Remove(renderer);
			}
		}
	}

	protected override void OnChangeProgress(float _1)
	{
		m_factor = _1;
		foreach (Renderer renderer in m_rendererList)
		{
			if (!(renderer == null) && !(renderer.material == null))
			{
				if (!Application.isPlaying)
				{
					renderer.material.SetFloat(SmoothChangeIntensityShaderNameId, _1);
				}
				else
				{
					renderer.sharedMaterial.SetFloat(SmoothChangeIntensityShaderNameId, m_factor);
				}
			}
		}
	}
}
