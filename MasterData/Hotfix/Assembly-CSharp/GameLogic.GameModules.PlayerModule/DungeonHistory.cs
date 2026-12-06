using System.Collections.Generic;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonHistory
{
	public int Id;

	public int Status;

	public int Rank;

	public int Count;

	public int SweepCount;

	public int ExtraCount;

	public int ExtraRewardCount;

	public List<int> ListChallengeStar = new List<int>();

	public DungeonHistory(int id)
	{
		Id = id;
	}
}
