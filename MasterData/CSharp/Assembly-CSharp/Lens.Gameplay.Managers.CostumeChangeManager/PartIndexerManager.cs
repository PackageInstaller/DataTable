using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class PartIndexerManager
{
	private static PartIndexerManager s_Instance;

	public static bool enableSOData;

	public static bool forceUseSOData;

	private IPartIndexer m_PartIndexer;

	private bool m_UseSOData;

	public static PartIndexerManager Instance
	{
		get
		{
			if (s_Instance == null)
			{
				s_Instance = new PartIndexerManager();
				s_Instance.Init();
			}
			return s_Instance;
		}
	}

	private void Init()
	{
		m_UseSOData = forceUseSOData || (enableSOData && Application.isPlaying && Define.projectType == EProjectType.Bundle);
		m_PartIndexer = PartIndexer.Instance;
	}

	public PartAsset.LodLv GetBottomLod(string partName)
	{
		return m_PartIndexer.GetBottomLod(partName);
	}

	public BodyBoneAsset GetBodyBoneAsset(string raceType)
	{
		return m_PartIndexer.GetBodyBoneAsset(raceType);
	}

	public void ReleaseBodyBoneAsset(string raceType)
	{
		m_PartIndexer.ReleaseBodyBoneAsset(raceType);
	}

	public PartAssetItem GetDescPartAssetItem(string partName, PartAsset.LodLv lodLv, bool isLodSuffix = true)
	{
		return m_PartIndexer.GetDescPartAssetItem(partName, lodLv, isLodSuffix);
	}
}
