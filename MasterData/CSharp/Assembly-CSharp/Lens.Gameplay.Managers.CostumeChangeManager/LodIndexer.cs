using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[CreateAssetMenu(fileName = "ast_lodIndexer.asset", menuName = "CreateCustomAsset/捏人/生成LodIndexer", order = 0)]
public class LodIndexer : ScriptableObject
{
	public static string addressablePath = "Assets/ResourcesAssets/Character/ast_lodIndexer.asset";

	public List<LODConfig> configs = new List<LODConfig>();

	private LODConfig m_config;

	private static AssetOperation s_AssetsHandler;

	private static LodIndexer s_instance;

	public static LodIndexer Instance
	{
		get
		{
			if (!s_instance)
			{
				if (Application.isPlaying)
				{
					s_AssetsHandler = AssetManager.Instance.LoadAssetSync<LodIndexer>(addressablePath, EAssetOperationModule.Battle);
					if (s_AssetsHandler.IsDone)
					{
						s_instance = s_AssetsHandler.GetAsset<LodIndexer>();
					}
					else
					{
						Debug.LogError("Dont has Character/ast_lodIndexer.asset");
					}
				}
				s_instance.m_config = s_instance.GetPlatformLodConfig();
			}
			return s_instance;
		}
	}

	public LODInterval GetLodInterval(float ySize)
	{
		LODInterval.ELodType lodType = GetLodType(ySize);
		m_config.lodIntervals.TryGetValue(lodType, out var value);
		return value;
	}

	public LODConfig GetPlatformLodConfig()
	{
		if (!AppConfigManager.IsPcPlatform)
		{
			return configs.Find((LODConfig c) => c.platform == EPlatform.Mobile);
		}
		return configs.Find((LODConfig c) => c.platform == EPlatform.PC);
	}

	public LODInterval.ELodType GetLodType(float ySize)
	{
		if (ySize < 1f)
		{
			return LODInterval.ELodType.Small;
		}
		if (ySize < 3f)
		{
			return LODInterval.ELodType.Middle;
		}
		return LODInterval.ELodType.Large;
	}
}
