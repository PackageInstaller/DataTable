using System;
using System.Collections.Generic;
using CSnap.Core;
using Google.Protobuf.Collections;
using ProtoCsmsg;
using ProtoObject;

namespace Model;

public class RankInfo : IDisposable
{
	public int rankType;

	public int maxCount;

	public List<RankData> showRankList;

	private Dictionary<int, RankData> top3RankData;

	private RankData selfRankData;

	private int dataStartIndex;

	private int dataEndIndex;

	public int totalCount;

	public RankInfo(SC_GetRank serverData, int _maxCount = 20)
	{
		rankType = serverData.RankType;
		maxCount = _maxCount;
		top3RankData = CollectionPool<Dictionary<int, RankData>, KeyValuePair<int, RankData>>.Get();
		showRankList = CollectionPool<List<RankData>, RankData>.Get();
		UpdateRankList(serverData);
		totalCount = serverData.TotalCount;
	}

	public void Dispose()
	{
		CollectionPool<Dictionary<int, RankData>, KeyValuePair<int, RankData>>.Release(top3RankData);
		CollectionPool<List<RankData>, RankData>.Release(showRankList);
	}

	public void UpdateRankList(SC_GetRank serverData)
	{
		if (serverData.Start <= 1)
		{
			UpdateTop3RankData(serverData.RankData);
		}
		UpdateSelfRankData(serverData.SelfRankData);
		if (serverData.RankData.Count <= 0)
		{
			return;
		}
		int num = serverData.RankData.get_Item(0).RankIndex - 1;
		int num2 = serverData.RankData.get_Item(serverData.RankData.Count - 1).RankIndex - 1;
		if (showRankList.Count <= num)
		{
			for (int i = showRankList.Count; i <= num2; i++)
			{
				showRankList.Add(new RankData());
			}
		}
		for (int j = num; j <= num2; j++)
		{
			showRankList.set_Item(j, serverData.RankData.get_Item(j - num));
			showRankList.get_Item(j).RankType = rankType;
		}
	}

	private void UpdateTop3RankData(RepeatedField<RankData> rankDataList)
	{
		if (rankDataList == null || rankDataList.Count == 0)
		{
			return;
		}
		int rankIndex = rankDataList.get_Item(0).RankIndex;
		int rankIndex2 = rankDataList.get_Item(rankDataList.Count - 1).RankIndex;
		int num = ((rankIndex2 < 3) ? rankIndex2 : 3);
		if (rankIndex <= 3)
		{
			for (int i = rankIndex; i <= num; i++)
			{
				top3RankData.set_Item(i, rankDataList.get_Item(i - 1));
			}
		}
	}

	private void UpdateSelfRankData(RankData rankData)
	{
		selfRankData = rankData;
		selfRankData.RankType = rankType;
	}

	public Dictionary<int, RankData> GetTop3RankData()
	{
		return top3RankData;
	}

	public RankData GetSelfRankData()
	{
		return selfRankData;
	}
}
