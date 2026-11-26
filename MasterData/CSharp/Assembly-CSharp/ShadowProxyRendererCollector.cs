using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

[CreateAssetMenu(fileName = "ast_shadowProxyRendererCollector", menuName = "Lens/ShadowProxyRendererCollector")]
public class ShadowProxyRendererCollector : ScriptableObject
{
	public List<string> parkKeys = new List<string>();

	public List<ShadowProxyAsset> partAssets = new List<ShadowProxyAsset>();

	private Dictionary<string, ShadowProxyAsset> m_map;

	private static ShadowProxyRendererCollector s_collector;

	public Dictionary<string, ShadowProxyAsset> map
	{
		get
		{
			if (m_map == null)
			{
				m_map = new Dictionary<string, ShadowProxyAsset>();
				for (int i = 0; i < parkKeys.Count; i++)
				{
					m_map.Add(parkKeys.get_Item(i), partAssets.get_Item(i));
				}
			}
			return m_map;
		}
	}

	public static ShadowProxyRendererCollector Collector
	{
		get
		{
			if (!s_collector)
			{
				string astPath = ShadowProxyConfig.AstPath;
				AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<ShadowProxyRendererCollector>(astPath, EAssetOperationModule.None);
				if (assetOperation.IsValid)
				{
					s_collector = assetOperation.GetAsset<ShadowProxyRendererCollector>();
				}
			}
			return s_collector;
		}
	}
}
