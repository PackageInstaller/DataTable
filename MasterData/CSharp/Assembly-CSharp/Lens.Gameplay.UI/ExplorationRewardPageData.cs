using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.UI;

public sealed class ExplorationRewardPageData
{
	public int SceneId;

	public int MapId;

	public int CurrentLevel;

	public int CurrentExp;

	public int NextLevelExp;

	public string MapName = string.Empty;

	public string MapImage = string.Empty;

	public string PanelDesc = string.Empty;

	public string ScanDesc = string.Empty;

	public Vector2 MapImageRVector2 = Vector2.zero;

	public readonly List<ExplorationRewardCellData> Rewards = new List<ExplorationRewardCellData>();

	public int ScanTotalCount
	{
		get
		{
			int num = 0;
			foreach (ExplorationRewardCellData reward in Rewards)
			{
				if (reward.Scan == 1)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int ScanReceivedCount
	{
		get
		{
			int num = 0;
			foreach (ExplorationRewardCellData reward in Rewards)
			{
				if (reward.Scan == 1 && reward.IsReceived)
				{
					num++;
				}
			}
			return num;
		}
	}
}
