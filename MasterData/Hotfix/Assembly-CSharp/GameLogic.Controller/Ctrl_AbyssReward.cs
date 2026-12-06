using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_AbyssReward : UIController<AbyssRewardModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RequestData()
	{
		FlushData_RefreshTopBtn();
		Model.SetRewardType(AbyssRankRewardType.DungeonPass);
		FlushData_RefreshRewardList();
	}

	public void RP_SwitchPage(AbyssRankRewardType type)
	{
		Model.SetRewardType(type);
		FlushData_RefreshRewardList();
	}

	private void FlushData_RefreshRewardList()
	{
		Model.UpdateRewardList();
		Model.SortRewardList();
		switch (Model.RewardType)
		{
		default:
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssBounsReward_RefreshRewardList>()?.Invoke(Model.AbyssRewardList);
			break;
		case AbyssRankRewardType.BonusReward:
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssBounsReward_RefreshRewardList>()?.Invoke(Model.AbyssRewardList);
			break;
		case AbyssRankRewardType.RankReward:
			Model.UpdateTopRankPlayerList(() =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssBounsReward_RefreshRankRewardList>()?.Invoke(Model.AbyssRankRewardList, GetMyRealTopRanking());
			});
			break;
		case AbyssRankRewardType.HonorRewad:
			Model.UpdateTopRankPlayerList(() =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssBounsReward_RefreshRankRewardList>()?.Invoke(Model.AbyssRankRewardList, GetMyRealTopRanking());
			});
			break;
		}
	}

	private void FlushData_RefreshTopBtn()
	{
		ProtoData_Abyss_season abyssSeasonInfo = Singleton<AbyssManager>.Get().GetAbyssSeasonInfo();
		if (abyssSeasonInfo != null)
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_Rogue> dataList);
			bool showHonor = dataList.Count == abyssSeasonInfo.rank;
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssBounsReward_RefreshTopBtn>()?.Invoke(showHonor);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssBounsReward_RefreshTopBtn>()?.Invoke(showHonor: false);
		}
	}

	public void RP_OneKeyGetReward()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < Model.AbyssRewardList.Count; i++)
		{
			if (Model.AbyssRewardList.get_Item(i).rewardState == RewardState.CanGet)
			{
				list.Add(Model.AbyssRewardList.get_Item(i).abyssReward.ID);
			}
		}
		if (list.Count == 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("CS_AutoExportText_1000"));
		}
		else
		{
			Singleton<AbyssManager>.Get().protoData_Abyss_getReward(list, FlushData_RefreshRewardList);
		}
	}

	public void RP_GetReward(int id)
	{
		Singleton<AbyssManager>.Get().protoData_Abyss_getReward(new List<int> { id }, FlushData_RefreshRewardList);
	}

	private int GetMyRealTopRanking()
	{
		if (Model.RewardType == AbyssRankRewardType.RankReward)
		{
			return Model.MyTopRanking;
		}
		if (Model.RewardType == AbyssRankRewardType.HonorRewad)
		{
			if (Model.TopRankPlayerList.Length > 100)
			{
				return (int)Math.Round((float)Model.MyTopRanking / 100f * (float)Model.TopRankPlayerList.Length);
			}
			return Model.MyTopRanking;
		}
		return -1;
	}

	public AbyssRankRewardType GetPageType()
	{
		return Model.RewardType;
	}
}
