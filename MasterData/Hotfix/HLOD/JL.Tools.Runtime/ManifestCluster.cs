using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace JL.Tools.Runtime;

[Serializable]
public class ManifestCluster : MonoBehaviour
{
	public List<ManifestGroups> manifestRenders = new List<ManifestGroups>();

	private void Awake()
	{
		ManifestPool.RegisterManifest(this);
	}

	private void OnDestroy()
	{
		ManifestPool.UnregisterManifest(this);
	}

	public void SetShadowProxy(ShadowCastingMode mode, int proxyKey = 0)
	{
		if (proxyKey == 0)
		{
			foreach (ManifestGroups manifestRender in manifestRenders)
			{
				foreach (Renderer renderer in manifestRender.renderers)
				{
					renderer.SetShadowCastingMode(mode);
				}
			}
			return;
		}
		foreach (ManifestGroups manifestRender2 in manifestRenders)
		{
			if (manifestRender2.proxyKey != proxyKey)
			{
				continue;
			}
			{
				foreach (Renderer renderer2 in manifestRender2.renderers)
				{
					renderer2.SetShadowCastingMode(mode);
				}
				break;
			}
		}
	}
}
