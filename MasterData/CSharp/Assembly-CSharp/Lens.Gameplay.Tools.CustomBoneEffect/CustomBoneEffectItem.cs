using System;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;

namespace Lens.Gameplay.Tools.CustomBoneEffect;

[Serializable]
public class CustomBoneEffectItem
{
	private int m_ReferenceCount;

	public string name;

	private EffectData m_effectItem;

	public string path;

	public string guid;

	private AssetOperation m_assetOperation;

	public CustomBoneEffectItem(string name, EffectData item)
	{
		this.name = name;
		SetItem(item);
	}

	public void SetItem(EffectData effectData)
	{
	}

	public EffectData GetEffectData(bool isNewReference = true)
	{
		if (isNewReference)
		{
			m_ReferenceCount++;
		}
		if (Define.projectType != EProjectType.Editor && m_effectItem == null)
		{
			m_assetOperation = AssetManager.Instance.LoadAssetSync<EffectData>(path, EAssetOperationModule.UI);
			if (m_assetOperation.Success)
			{
				m_effectItem = m_assetOperation.GetAsset<EffectData>();
			}
		}
		return m_effectItem;
	}

	public void Release()
	{
		m_ReferenceCount--;
		if (m_ReferenceCount == 0)
		{
			m_assetOperation.Dispose();
		}
	}
}
