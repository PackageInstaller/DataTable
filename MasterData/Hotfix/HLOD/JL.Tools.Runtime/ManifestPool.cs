using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace JL.Tools.Runtime;

public class ManifestPool
{
	private static Dictionary<int, LinkedList<Renderer>> m_ManifestRendererDic;

	private static Dictionary<int, LinkedList<ManifestGroups>> m_ManifestGroupsDic;

	private static Dictionary<int, bool> m_ManifestGroupsStateDic = new Dictionary<int, bool>();

	public static bool RegisterManifest(Manifest manifest)
	{
		bool result = false;
		if (null == manifest)
		{
			return result;
		}
		if (m_ManifestRendererDic == null)
		{
			m_ManifestRendererDic = new Dictionary<int, LinkedList<Renderer>>();
		}
		int proxyKey = manifest.m_ProxyKey;
		LinkedList<Renderer> value = null;
		if (!m_ManifestRendererDic.TryGetValue(proxyKey, out value))
		{
			value = new LinkedList<Renderer>();
			m_ManifestRendererDic.Add(proxyKey, value);
		}
		foreach (Renderer renderer in manifest.rendererList)
		{
			value.AddLast(renderer);
		}
		return result;
	}

	public static bool UnregisterManifest(Manifest manifest)
	{
		bool flag = false;
		if (!(null == manifest) && m_ManifestRendererDic != null)
		{
			int proxyKey = manifest.m_ProxyKey;
			LinkedList<Renderer> value = null;
			if (m_ManifestRendererDic.TryGetValue(proxyKey, out value))
			{
				flag = true;
				foreach (Renderer renderer in manifest.rendererList)
				{
					flag &= value.Remove(renderer);
				}
			}
		}
		return flag;
	}

	public static bool RegisterManifest(ManifestCluster manifestCluster)
	{
		if (null == manifestCluster)
		{
			return false;
		}
		if (m_ManifestGroupsDic == null)
		{
			m_ManifestGroupsDic = new Dictionary<int, LinkedList<ManifestGroups>>();
		}
		foreach (ManifestGroups manifestRender in manifestCluster.manifestRenders)
		{
			if (manifestRender.renderers.Count == 0)
			{
				continue;
			}
			int proxyKey = manifestRender.proxyKey;
			LinkedList<ManifestGroups> value = null;
			if (!m_ManifestGroupsDic.TryGetValue(proxyKey, out value))
			{
				value = new LinkedList<ManifestGroups>();
				m_ManifestGroupsDic.Add(proxyKey, value);
			}
			if (m_ManifestGroupsStateDic.TryGetValue(proxyKey, out var value2) && !value2)
			{
				foreach (Renderer renderer in manifestRender.renderers)
				{
					renderer.SetForceRenderingOff(!value2, ProxyManager.EnableBRSceneMode);
				}
			}
			manifestRender.registerNode = value.AddLast(manifestRender);
		}
		return true;
	}

	public static bool UnregisterManifest(ManifestCluster manifestCluster)
	{
		bool result = false;
		if (!(null == manifestCluster) && m_ManifestGroupsDic != null)
		{
			foreach (ManifestGroups manifestRender in manifestCluster.manifestRenders)
			{
				if (manifestRender.renderers.Count != 0)
				{
					int proxyKey = manifestRender.proxyKey;
					LinkedList<ManifestGroups> value = null;
					if (m_ManifestGroupsDic.TryGetValue(proxyKey, out value))
					{
						value.Remove(manifestRender.registerNode);
						result = true;
					}
				}
			}
		}
		return result;
	}

	public static LinkedList<Renderer> GetRendererListByProxyKey(int proxyKey)
	{
		if (m_ManifestRendererDic == null)
		{
			return null;
		}
		LinkedList<Renderer> value = null;
		m_ManifestRendererDic.TryGetValue(proxyKey, out value);
		return value;
	}

	public static void DispatchRenderingVisible(int proxyKey, bool isVisible)
	{
		if (m_ManifestRendererDic != null)
		{
			LinkedList<Renderer> rendererListByProxyKey = GetRendererListByProxyKey(proxyKey);
			if (rendererListByProxyKey == null || rendererListByProxyKey.Count == 0)
			{
				return;
			}
			foreach (Renderer item in rendererListByProxyKey)
			{
				item.SetForceRenderingOff(!isVisible, ProxyManager.EnableBRSceneMode);
			}
		}
		if (m_ManifestGroupsDic == null)
		{
			return;
		}
		LinkedList<ManifestGroups> value = null;
		if (m_ManifestGroupsDic.TryGetValue(proxyKey, out value))
		{
			foreach (ManifestGroups item2 in value)
			{
				foreach (Renderer renderer in item2.renderers)
				{
					renderer.SetForceRenderingOff(!isVisible, ProxyManager.EnableBRSceneMode);
				}
			}
		}
		m_ManifestGroupsStateDic.set_Item(proxyKey, isVisible);
	}

	public static void DispatchShadowProxy(int proxyKey, ShadowCastingMode mode)
	{
		if (m_ManifestRendererDic != null)
		{
			LinkedList<Renderer> rendererListByProxyKey = GetRendererListByProxyKey(proxyKey);
			if (rendererListByProxyKey == null || rendererListByProxyKey.Count == 0)
			{
				return;
			}
			foreach (Renderer item in rendererListByProxyKey)
			{
				item.SetShadowCastingMode(mode);
			}
		}
		if (m_ManifestGroupsDic == null)
		{
			return;
		}
		LinkedList<ManifestGroups> value = null;
		if (!m_ManifestGroupsDic.TryGetValue(proxyKey, out value))
		{
			return;
		}
		foreach (ManifestGroups item2 in value)
		{
			foreach (Renderer renderer in item2.renderers)
			{
				renderer.SetShadowCastingMode(mode);
			}
		}
	}
}
