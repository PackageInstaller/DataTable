using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic.Model;

public class AbyssAreaRankModel : IDataModel
{
	private int _areaId;

	private List<ProtoData_Abyss_groupPlayerInfo> _abyssPlayerInfoList;

	private int _rankType;

	public List<ProtoData_Abyss_groupPlayerInfo> AbyssPlayerInfoList => _abyssPlayerInfoList;

	public int RankType => _rankType;

	public void Reset()
	{
		_abyssPlayerInfoList = new List<ProtoData_Abyss_groupPlayerInfo>();
	}

	public void Dispose()
	{
	}

	public void UpdateList(Action action)
	{
		if (_rankType == 0)
		{
			Singleton<AbyssManager>.Get().protoData_Abyss_DungeonGroupInfo(_areaId, (ProtoData_Abyss_groupPlayerInfo[] playerInfos) =>
			{
				FilterList(playerInfos);
				SortList();
				action?.Invoke();
			});
		}
		else
		{
			Singleton<AbyssManager>.Get().protoData_Abyss_DungeonSeverInfo(_areaId, (ProtoData_Abyss_groupPlayerInfo[] playerInfos) =>
			{
				FilterList(playerInfos);
				SortList();
				action?.Invoke();
			});
		}
	}

	public void FilterList(ProtoData_Abyss_groupPlayerInfo[] playerInfos)
	{
		_abyssPlayerInfoList.Clear();
		for (int i = 0; i < playerInfos.Length; i++)
		{
			if (playerInfos[i].abyss_score > 0)
			{
				_abyssPlayerInfoList.Add(playerInfos[i]);
			}
		}
	}

	public void SortList()
	{
		_abyssPlayerInfoList.Sort((ProtoData_Abyss_groupPlayerInfo x, ProtoData_Abyss_groupPlayerInfo y) => y.abyss_score - x.abyss_score);
	}

	public void SetRankType(int type)
	{
		_rankType = type;
	}

	public void SetAreaId(int areaId)
	{
		_areaId = areaId;
	}
}
