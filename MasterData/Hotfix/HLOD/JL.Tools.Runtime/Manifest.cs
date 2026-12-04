using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace JL.Tools.Runtime;

[Serializable]
public class Manifest : MonoBehaviour
{
	public int m_ProxyKey = int.MinValue;

	public List<Renderer> rendererList;

	private bool m_lastVisible = true;

	private void Awake()
	{
		ManifestPool.RegisterManifest(this);
	}

	private void OnDestroy()
	{
		ManifestPool.UnregisterManifest(this);
	}

	public void SetVisible(bool visible)
	{
		if (m_lastVisible != visible)
		{
			bool value = !visible;
			for (int i = 0; i < rendererList.Count; i++)
			{
				rendererList.get_Item(i).SetForceRenderingOff(value, ProxyManager.EnableBRSceneMode);
			}
			m_lastVisible = visible;
		}
	}

	public void SetShadowProxy(ShadowCastingMode mode)
	{
		for (int i = 0; i < rendererList.Count; i++)
		{
			rendererList.get_Item(i).SetShadowCastingMode(mode);
		}
	}
}
