using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class GuildBattlePVEFinishInterfaceInfo
{
	public int LibraryId;

	public int CurLevelGroupId;

	public int NextLevelGroupId;

	public int TeamIdx;

	public int Score;

	public bool IsWin;

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public int AddSweepStorageCount;
}
