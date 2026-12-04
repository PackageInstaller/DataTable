using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class SeasonMainWindowController : AWindowController
{
	private MonoSeasonMainWindowController monoData;

	private ModelBattleSeason _modelBS;

	private ModelConfig _modelConfig;

	private ModelRank _modelRank;

	private UICircleBarController _backCircle;

	private UICircleBarController _scoreCircle;

	private LadderTier _clickRewardLT;

	protected override void OnOpen()
	{
		_modelBS = ModelFacade4All.GetModel<ModelBattleSeason>();
		_modelConfig = ModelFacade4All.GetModel<ModelConfig>();
		_modelRank = ModelFacade4Lobby.GetModel<ModelRank>();
		Signals.Get<CurSeasonScoreUpdateSignal>().AddListener(OnSeasonModeScoreUpdateSignal);
		Signals.Get<GainLadderTierRewardSignal>().AddListener(OnGainLadderTierRewardSignal);
		_backCircle = monoData.imgProgress.GetComponent<UICircleBarController>();
		_scoreCircle = monoData.imgProgressSel.GetComponent<UICircleBarController>();
	}

	protected override void OnClose()
	{
		Signals.Get<CurSeasonScoreUpdateSignal>().RemoveListener(OnSeasonModeScoreUpdateSignal);
		Signals.Get<GainLadderTierRewardSignal>().RemoveListener(OnGainLadderTierRewardSignal);
		_clickRewardLT = null;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
		Refresh();
	}

	private void Refresh()
	{
		monoData.ComTitleBar.SetFuncDesId(56);
		RefreshRankInfo();
		RefreshRankReward();
	}

	private void RefreshRankInfo()
	{
		Tables tables = PbConfigManager.GetTables();
		LadderTime ladderTime = tables.TbLadderTime.Get(_modelBS.CurSeasonId);
		if (ladderTime != null)
		{
			monoData.ComTitleBar.SetTitle(ladderTime.SeasonName);
			monoData.txtTime.SetText(ladderTime.StartTime);
			monoData.txtTime2.SetText(ladderTime.EndTime);
		}
		long rankModeScore = _modelBS.GetRankModeScore();
		monoData.txtCurPoints.SetText(LongToStringCache.ToStringCached(rankModeScore));
		LadderTier curDanTb = _modelBS.GetCurDanTb();
		if (curDanTb == null)
		{
			return;
		}
		bool flag = curDanTb.ID == _modelBS.MaxDanId;
		monoData.txtSplash.gameObject.SetActive(!flag);
		monoData.txtRequirePoints.gameObject.SetActive(!flag);
		TierRes tbTierRes = curDanTb.GetTbTierRes();
		if (tbTierRes == null)
		{
			return;
		}
		UIUtils.SetImageAsync(tbTierRes.TierGIcon, monoData.rawimgRankIcon);
		if (curDanTb.ScoreRange.Count >= 2)
		{
			monoData.txtRequirePoints.SetText(IntToStringCache.ToStringCached(curDanTb.ScoreRange.get_Item(1) + 1));
		}
		monoData.txtRank.SetText((ulong)tbTierRes.TierName);
		int num = int.MaxValue;
		int num2 = 0;
		int num3 = 0;
		foreach (LadderTier data in tables.TbLadderTier.DataList)
		{
			TierRes tbTierRes2 = data.GetTbTierRes();
			if (tbTierRes2 == null || tbTierRes2.GroupID != tbTierRes.GroupID || data.SeasonID != curDanTb.SeasonID)
			{
				continue;
			}
			num3++;
			foreach (int item in data.ScoreRange)
			{
				if (item < num)
				{
					num = item;
				}
				if (item > num2)
				{
					num2 = item;
				}
			}
		}
		if (_backCircle != null)
		{
			_backCircle.Density = num3;
		}
		if (_scoreCircle != null)
		{
			_scoreCircle.Density = num3;
			_scoreCircle.ControlLerp = (flag ? 1f : ((float)(rankModeScore - num) / (float)(num2 - num)));
		}
	}

	private void RefreshRankReward()
	{
		_clickRewardLT = null;
		long rankModeScore = _modelBS.GetRankModeScore();
		LadderTier userMaxDanTb = _modelBS.GetUserMaxDanTb();
		Tables tables = PbConfigManager.GetTables();
		LadderTier ladderTier = null;
		bool active = false;
		int i = 0;
		for (int count = tables.TbLadderTier.DataList.Count; i < count; i++)
		{
			LadderTier ladderTier2 = tables.TbLadderTier.DataList.get_Item(i);
			if (ladderTier2.ReachingReward.Count != 0 && ladderTier2.SeasonID == _modelBS.CurSeasonId && !_modelBS.IsDanRewardReceived(ladderTier2.ID))
			{
				if (ladderTier2.ScoreRange.Count >= 2 && userMaxDanTb != null && userMaxDanTb.ScoreRange.Count >= 2 && userMaxDanTb.ScoreRange.get_Item(0) >= ladderTier2.ScoreRange.get_Item(0))
				{
					active = true;
					ladderTier = ladderTier2;
					_clickRewardLT = ladderTier2;
					break;
				}
				if (ladderTier == null && ladderTier2.ScoreRange.Count >= 2 && rankModeScore < ladderTier2.ScoreRange.get_Item(0))
				{
					ladderTier = ladderTier2;
				}
			}
		}
		monoData.imgRewardfull.gameObject.SetActive(value: false);
		monoData.goComFrmRedDotItem.SetActive(active);
		ComItem component = monoData.ComItem.GetComponent<ComItem>();
		if (ladderTier != null && ladderTier.ScoreRange.Count >= 2)
		{
			using (Dictionary<int, int>.Enumerator enumerator = ladderTier.ReachingReward.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<int, int> current = enumerator.Current;
					if (component != null)
					{
						component.ShowItemView(current.Key, current.Value);
					}
				}
			}
			monoData.ComItem.gameObject.SetActive(value: true);
			monoData.goNoRewardLayout.SetActive(value: false);
			long num = 0L;
			num = ((userMaxDanTb == null || userMaxDanTb.ScoreRange.Count < 2) ? rankModeScore : userMaxDanTb.ScoreRange.get_Item(0));
			int num2 = ladderTier.ScoreRange.get_Item(0);
			if (num >= num2)
			{
				monoData.goNormalBg.SetActive(value: false);
				monoData.goSelectBg.SetActive(value: false);
				component.SetState(ComItem.ItemState.CanReceive);
			}
			else
			{
				monoData.goNormalBg.SetActive(value: true);
				monoData.goSelectBg.SetActive(value: true);
				component.ClearState();
				LadderTier curDanTb = _modelBS.GetCurDanTb();
				if (curDanTb != null && curDanTb.ScoreRange.Count >= 2)
				{
					if (curDanTb.ID == _modelBS.UserMaxDan)
					{
						int num3 = ladderTier.ScoreRange.get_Item(0) - curDanTb.ScoreRange.get_Item(0);
						monoData.sliderReward.SetValueWithoutNotify((num3 == 0) ? 1f : ((float)(rankModeScore - curDanTb.ScoreRange.get_Item(0)) / (float)num3));
					}
					else
					{
						monoData.sliderReward.SetValueWithoutNotify(0f);
					}
				}
			}
			monoData.txtScoreNum.SetText(IntToStringCache.ToStringCached(num2));
			return;
		}
		List<LadderTier> dataList = tables.TbLadderTier.DataList;
		if (dataList.Count > 0)
		{
			monoData.ComItem.gameObject.SetActive(value: true);
			using Dictionary<int, int>.Enumerator enumerator = dataList.get_Item(dataList.Count - 1).ReachingReward.GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current2 = enumerator.Current;
				if (component != null)
				{
					component.ShowItemView(current2.Key, current2.Value);
				}
			}
		}
		else
		{
			monoData.ComItem.gameObject.SetActive(value: false);
		}
		monoData.goNormalBg.SetActive(value: true);
		monoData.goSelectBg.SetActive(value: true);
		monoData.sliderReward.SetValueWithoutNotify(1f);
		monoData.goRewardLayout.SetActive(value: false);
		monoData.goNoRewardLayout.SetActive(value: true);
	}

	private void OnSeasonModeScoreUpdateSignal(int seasonId, int lobbyModeId)
	{
	}

	private void OnGainLadderTierRewardSignal(int danId)
	{
		RefreshRankReward();
	}

	private void OnBtnRankMapClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SeasonTaskRewardWindowController");
	}

	private void OnBtnRankClick()
	{
		_modelRank.OpenRankWindow(16);
	}

	private void OnBtnSeasonDescClick()
	{
	}

	private void OnBtnGoBattleClick()
	{
		NavigateController.Instance.DoActivityNavigateByNavId(28);
	}

	private void OnBtnRewardClick()
	{
		if (_clickRewardLT != null)
		{
			_modelBS.CS_GainLadderTierReward(_clickRewardLT.ID);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SeasonRewardPanelController");
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSeasonMainWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnRank.onClick.AddListener(OnBtnRankClick);
		monoData.btnRankMap.onClick.AddListener(OnBtnRankMapClick);
		monoData.btnReward.onClick.AddListener(OnBtnRewardClick);
		monoData.btnGoBattle.onClick.AddListener(OnBtnGoBattleClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnRank.onClick.RemoveListener(OnBtnRankClick);
		monoData.btnRankMap.onClick.RemoveListener(OnBtnRankMapClick);
		monoData.btnReward.onClick.RemoveListener(OnBtnRewardClick);
		monoData.btnGoBattle.onClick.RemoveListener(OnBtnGoBattleClick);
	}
}
