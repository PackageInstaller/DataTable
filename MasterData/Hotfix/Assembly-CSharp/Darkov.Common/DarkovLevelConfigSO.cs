using System.Collections.Generic;
using UnityEngine;

namespace Darkov.Common;

[CreateAssetMenu(fileName = "DarkovLevelConfig", menuName = "Darkov/Level Config")]
public class DarkovLevelConfigSO : ScriptableObject
{
	[HideInInspector]
	public DarkovDeathPosPlanSource deathPosPlans = new DarkovDeathPosPlanSource();

	public DarkovPlayerSpawnConfig playerSpawn;

	public List<DarkovMapNameConfig> mapNames = new List<DarkovMapNameConfig>();

	public List<DarkovMapRegionConfig> mapRegions = new List<DarkovMapRegionConfig>();

	public List<DarkovLevelConfigPartSO> levelParts = new List<DarkovLevelConfigPartSO>();

	public List<DarkovLevelDifficultyConfigSO> difficultyConfigs = new List<DarkovLevelDifficultyConfigSO>();

	public virtual uint levelId
	{
		get
		{
			if (uint.TryParse(name, out var result))
			{
				return result;
			}
			Debug.LogErrorFormat(this, "DarkovLevelConfigSO 名称不是合法 uint，无法解析 levelId。assetName: {0}", name);
			return 0u;
		}
	}

	public DarkovLevelDifficultyConfigSO CBOMAEANBCB(uint CNIAKPFKFJF)
	{
		if (difficultyConfigs == null)
		{
			return null;
		}
		for (int i = 0; i < difficultyConfigs.Count; i++)
		{
			DarkovLevelDifficultyConfigSO darkovLevelDifficultyConfigSO = difficultyConfigs.get_Item(i);
			if (darkovLevelDifficultyConfigSO != null && darkovLevelDifficultyConfigSO.difficulty == CNIAKPFKFJF)
			{
				return darkovLevelDifficultyConfigSO;
			}
		}
		return null;
	}
}
