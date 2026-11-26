using System;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class OffsetAniItem : AssetItem
{
	public string wardrobeName;

	public float offset;

	protected AssetOperation handle;

	public OffsetAniItem(string wardrobeName, float offset, UnityEngine.Object asset)
		: base(wardrobeName, asset)
	{
		this.wardrobeName = wardrobeName;
		this.offset = offset;
	}

	public override UnityEngine.Object GetItem()
	{
		if (m_Item == null && Define.projectType == EProjectType.Bundle)
		{
			if (handle.IsNull() && handle.IsValid)
			{
				m_Item = handle.GetAsset<AnimationClip>();
			}
			else
			{
				handle = AssetManager.Instance.LoadAssetSync<AnimationClip>(addressablePath, EAssetOperationModule.UI);
				if (handle.Success)
				{
					m_Item = handle.GetAsset<AnimationClip>();
				}
			}
		}
		return m_Item;
	}

	public override void Dispose()
	{
		base.Dispose();
		if (!handle.IsNull() && handle.IsValid)
		{
			handle.Dispose();
		}
	}
}
