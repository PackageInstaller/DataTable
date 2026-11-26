using System.Collections.Generic;
using Protocal.Cs;

namespace Azur.Gameplay.Dungeon;

public struct ServerDungeonInfo
{
	public CampaignStatusType state;

	public List<ServerDungeonSceneData> sceneDatas;

	public int dungeonId;

	public int startTime;

	public int realStartTime;

	public int endTime;

	public int curSceneId;

	public List<int> starValues;

	public EDungeonChallengeStarAchievement star;

	public List<int> winValues;

	public List<int> loseValues;

	public int dungeonInstanceId;

	public int lastInstanceStart;

	public int passTime;

	public void RefreshData(CampaignInfo info)
	{
		RefreshBaseData(info);
		RefreshDungeonSceneData(info);
		RefreshArrayData(info);
	}

	private void RefreshBaseData(CampaignInfo info)
	{
		dungeonId = (int)info.dungeonId;
		startTime = (int)info.startTime;
		realStartTime = (int)info.realStartTime;
		passTime = (int)info.totalElapseTime;
		endTime = (int)info.endTime;
		star = (EDungeonChallengeStarAchievement)info.star;
		curSceneId = (int)info.curSceneId;
		dungeonInstanceId = (int)info.dungeonInstanceId;
		state = info.status;
	}

	private void RefreshArrayData(CampaignInfo info)
	{
		if (info.starValues != null)
		{
			starValues = new List<int>();
			for (int i = 0; i < starValues.Count; i++)
			{
				starValues.Add((int)info.starValues[i]);
			}
		}
		if (info.winValues != null)
		{
			winValues = new List<int>();
			for (int j = 0; j < winValues.Count; j++)
			{
				winValues.Add((int)info.winValues[j]);
			}
		}
		if (info.loseValues != null)
		{
			loseValues = new List<int>();
			for (int k = 0; k < loseValues.Count; k++)
			{
				loseValues.Add((int)info.loseValues[k]);
			}
		}
	}

	private void RefreshDungeonSceneData(CampaignInfo info)
	{
		sceneDatas = new List<ServerDungeonSceneData>();
		for (int i = 0; i < info.sceneDatas.Count; i++)
		{
			ServerDungeonSceneData item = default;
			item.Refresh(info.sceneDatas.get_Item(i));
			sceneDatas.Add(item);
		}
	}
}
