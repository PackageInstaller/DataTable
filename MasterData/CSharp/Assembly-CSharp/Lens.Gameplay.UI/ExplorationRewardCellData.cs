using System;
using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public sealed class ExplorationRewardCellData
{
	public int Id;

	public int Level;

	public int Exp;

	public int Scan;

	public int SystemUnlock;

	public string Reward = string.Empty;

	public string SystemUnlockIcon = string.Empty;

	public string SystemUnlockText = string.Empty;

	public bool IsReceived;

	public bool CanReceive;

	public Action<ExplorationRewardCellData> OnReceive;

	public readonly List<CellBasicItemParams> RewardItems = new List<CellBasicItemParams>();

	public bool IsMilestone => SystemUnlock > 0;
}
