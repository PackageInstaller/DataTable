using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Utility;

public class ShaderVariantUtility : MonoBehaviour
{
	public List<string> variants = new List<string>();

	private List<AssetHandle> m_list = new List<AssetHandle>();

	private void Awake()
	{
		for (int i = 0; i < variants.Count; i++)
		{
			AssetHandle assetHandle = AzurAssets.LoadAssetAsync<ShaderVariantCollection>(variants.get_Item(i));
			assetHandle.WaitForAsyncComplete();
			ShaderVariantCollection assetObject = assetHandle.GetAssetObject<ShaderVariantCollection>();
			if (assetObject != null)
			{
				assetObject.WarmUp();
			}
			m_list.Add(assetHandle);
		}
	}

	private void OnDestroy()
	{
		for (int i = 0; i < m_list.Count; i++)
		{
			m_list.get_Item(i)?.Release();
		}
		m_list.Clear();
	}
}
