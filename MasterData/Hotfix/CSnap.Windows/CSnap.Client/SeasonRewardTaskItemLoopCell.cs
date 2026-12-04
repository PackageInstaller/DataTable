using System.Collections;
using System.Collections.Generic;
using CSnap.Gameplay;
using Model;
using cfg.common;

namespace CSnap.Client;

public class SeasonRewardTaskItemLoopCell : AUILoopCell
{
	private MonoSeasonRewardTaskItem monoData;

	private int _danId = -1;

	private ModelBattleSeason _modelBattleSeason => ModelFacade4All.GetModel<ModelBattleSeason>();

	public override void OnInitCell()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSeasonRewardTaskItem>();
		}
		monoData.btnReceive.onClick.AddListener(OnBtnReceiveClick);
	}

	public override void OnRecycleCell()
	{
		_danId = -1;
	}

	protected override void OnOpen()
	{
		Signals.Get<GainLadderTierRewardSignal>().AddListener(OnGainLadderTierRewardSignal);
		if (monoData == null)
		{
			monoData = GetComponent<MonoSeasonRewardTaskItem>();
		}
	}

	protected override void OnClose()
	{
		Signals.Get<GainLadderTierRewardSignal>().RemoveListener(OnGainLadderTierRewardSignal);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (index < 0 || index >= dataList.Count)
		{
			return;
		}
		LadderTier ladderTier = dataList.get_Item(index) as LadderTier;
		TierRes tierRes = PbConfigManager.GetTables().TbTierRes.Get(ladderTier.TierResID);
		if (tierRes == null)
		{
			return;
		}
		bool flag = true;
		bool active = false;
		ModelBattleSeason modelBattleSeason = _modelBattleSeason;
		long rankModeScore = modelBattleSeason.GetRankModeScore();
		UIUtils.SetImageAsync(tierRes.TierIcon, monoData.imgIcon);
		monoData.txtScore.SetText((ulong)tierRes.TierName);
		if (ladderTier.ScoreRange.Count >= 2)
		{
			monoData.txtProgress.SetText(IntToStringCache.ToStringCached(ladderTier.ScoreRange.get_Item(0)));
			flag = rankModeScore >= ladderTier.ScoreRange.get_Item(0);
			active = rankModeScore >= ladderTier.ScoreRange.get_Item(0) && rankModeScore <= ladderTier.ScoreRange.get_Item(1);
		}
		monoData.goCurRank.SetActive(active);
		monoData.listReward.IdleAll();
		foreach (KeyValuePair<int, int> item in ladderTier.ReachingReward)
		{
			ComItem component = monoData.listReward.AddListItem().transform.GetChild(0).GetComponent<ComItem>();
			if (component != null)
			{
				component.ShowItemView(item.Key, item.Value);
			}
		}
		bool flag2 = modelBattleSeason.IsDanRewardReceived(ladderTier.ID);
		monoData.btnReceive.gameObject.SetActive(!flag2 & flag);
		monoData.goReceived.SetActive(flag2);
		UIUtils.SetActive(monoData.txtDone.gameObject, !flag2 && !flag);
		_danId = ladderTier.ID;
	}

	private void OnBtnReceiveClick()
	{
		_modelBattleSeason.CS_GainLadderTierReward(_danId);
	}

	private void OnGainLadderTierRewardSignal(int danId)
	{
		if (_danId == danId)
		{
			monoData.btnReceive.gameObject.SetActive(value: false);
			monoData.goReceived.SetActive(value: true);
		}
	}
}
