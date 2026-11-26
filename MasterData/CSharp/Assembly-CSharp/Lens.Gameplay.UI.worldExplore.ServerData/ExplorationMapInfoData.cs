using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.UI.worldExplore.ServerData;

public sealed class ExplorationMapInfoData
{
	public int mapId;

	public int lv;

	public int exp;

	public int time;

	public readonly List<int> rewards = new List<int>();

	public ExplorationMapInfoData()
	{
	}

	public ExplorationMapInfoData(ExplorationMapInfo data)
	{
		Populate(data);
	}

	public void Populate(ExplorationMapInfo data)
	{
		mapId = 0;
		lv = 0;
		exp = 0;
		time = 0;
		rewards.Clear();
		if (data == null)
		{
			return;
		}
		mapId = (int)data.mapId;
		lv = (int)data.lv;
		exp = (int)data.exp;
		time = (int)data.time;
		if (data.rewards != null)
		{
			uint[] array = data.rewards;
			foreach (uint item in array)
			{
				rewards.Add((int)item);
			}
		}
	}
}
