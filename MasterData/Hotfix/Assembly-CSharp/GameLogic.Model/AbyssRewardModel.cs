using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic.Model;

public class AbyssRewardModel : IDataModel
{
	private AbyssRankRewardType rewardType;

	private List<AbyssRweardData> _abyssRewardList;

	private List<GameData_AbyssRankReward> _abyssRankRewardList;

	private ProtoData_Abyss_groupPlayerInfo[] _topRankPlayerList;

	private int _myTopRanking;

	private List<RewardState> _rewardStateList;

	public AbyssRankRewardType RewardType => rewardType;

	public List<AbyssRweardData> AbyssRewardList => _abyssRewardList;

	public List<GameData_AbyssRankReward> AbyssRankRewardList => _abyssRankRewardList;

	public ProtoData_Abyss_groupPlayerInfo[] TopRankPlayerList => _topRankPlayerList;

	public int MyTopRanking => _myTopRanking;

	public List<RewardState> RewardStateList => _rewardStateList;

	public void Reset()
	{
		_rewardStateList = new List<RewardState>();
		_abyssRewardList = new List<AbyssRweardData>();
		_abyssRankRewardList = new List<GameData_AbyssRankReward>();
		rewardType = AbyssRankRewardType.DungeonPass;
	}

	public void Dispose()
	{
	}

	public void SetRewardType(AbyssRankRewardType type)
	{
		rewardType = type;
	}

	public void UpdateRewardList()
	{
		switch (rewardType)
		{
		case AbyssRankRewardType.DungeonPass:
		case AbyssRankRewardType.BonusReward:
		{
			_abyssRewardList.Clear();
			Singleton<DataHub>.Get().GetDataList(out List<GameData_AbyssReward> dataList2);
			int seasonId = Singleton<AbyssManager>.Get().GetSeasonId();
			for (int j = 0; j < dataList2.Count; j++)
			{
				GameData_AbyssReward gameData_AbyssReward = dataList2.get_Item(j);
				if (gameData_AbyssReward.Page == (int)(rewardType + 1) && gameData_AbyssReward.SeasonId == seasonId)
				{
					RewardState abyssRewardState = Singleton<AbyssManager>.Get().GetAbyssRewardState(gameData_AbyssReward.ID);
					_abyssRewardList.Add(new AbyssRweardData
					{
						abyssReward = gameData_AbyssReward,
						rewardState = abyssRewardState
					});
				}
			}
			break;
		}
		case AbyssRankRewardType.RankReward:
		case AbyssRankRewardType.HonorRewad:
		{
			_abyssRankRewardList.Clear();
			int rank = Singleton<AbyssManager>.Get().GetAbyssSeasonInfo().rank;
			Singleton<DataHub>.Get().GetDataList(out List<GameData_AbyssRankReward> dataList);
			for (int i = 0; i < dataList.Count; i++)
			{
				GameData_AbyssRankReward gameData_AbyssRankReward = dataList.get_Item(i);
				if (gameData_AbyssRankReward.Page == (int)(rewardType + 1) && gameData_AbyssRankReward.Rank == rank)
				{
					_abyssRankRewardList.Add(gameData_AbyssRankReward);
				}
			}
			break;
		}
		}
	}

	public void SortRewardList()
	{
		switch (rewardType)
		{
		case AbyssRankRewardType.DungeonPass:
		case AbyssRankRewardType.BonusReward:
			_abyssRewardList.Sort((AbyssRweardData x, AbyssRweardData y) => (x.rewardState == y.rewardState) ? (x.abyssReward.ID - y.abyssReward.ID) : (x.rewardState - y.rewardState));
			break;
		case AbyssRankRewardType.RankReward:
		case AbyssRankRewardType.HonorRewad:
			_abyssRankRewardList.Sort((GameData_AbyssRankReward x, GameData_AbyssRankReward y) => x.ID - y.ID);
			break;
		}
	}

	public void UpdateTopRankPlayerList(Action action)
	{
		if (Singleton<AbyssManager>.Get().IsAbyssSeasonPrepare())
		{
			_topRankPlayerList = new ProtoData_Abyss_groupPlayerInfo[0];
			_myTopRanking = -1;
			action?.Invoke();
			return;
		}
		Singleton<AbyssManager>.Get().protoData_Abyss_getPhaseInfo((ProtoData_Abyss_phaseInfo rank, ProtoData_Abyss_phaseInfo total) =>
		{
			_topRankPlayerList = total.list;
			_myTopRanking = total.top;
			action?.Invoke();
		});
	}
}
