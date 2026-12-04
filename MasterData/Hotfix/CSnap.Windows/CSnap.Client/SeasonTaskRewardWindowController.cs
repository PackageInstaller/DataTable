using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class SeasonTaskRewardWindowController : AWindowController
{
	private MonoSeasonTaskRewardWindowController monoData;

	private ModelBattleSeason _modelBS;

	private ModelConfig _modelConfig;

	private ModelRank _modelRank;

	private List<SeasonRankItemData> _listRankItemData;

	private UICircleBarController _backCircle;

	private UICircleBarController _scoreCircle;

	private int _satisfyRankCount;

	private int _rankGroupTotalCount;

	private int _rankGroupSatisfyCount;

	protected override void OnOpen()
	{
		_modelBS = ModelFacade4All.GetModel<ModelBattleSeason>();
		_modelConfig = ModelFacade4All.GetModel<ModelConfig>();
		_modelRank = ModelFacade4Lobby.GetModel<ModelRank>();
		_listRankItemData = CollectionPool<List<SeasonRankItemData>, SeasonRankItemData>.Get();
		_backCircle = monoData.imgProgress.GetComponent<UICircleBarController>();
		_scoreCircle = monoData.imgProgressSel.GetComponent<UICircleBarController>();
		SeasonRankItemData.bPlayAudio = false;
		InTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(InTransitionFinished, new Action<IUIScreenController>(OnAnimFinish));
	}

	protected override void OnClose()
	{
		if (_listRankItemData != null)
		{
			foreach (SeasonRankItemData listRankItemDatum in _listRankItemData)
			{
				GenericPool<SeasonRankItemData>.Release(listRankItemDatum);
			}
			CollectionPool<List<SeasonRankItemData>, SeasonRankItemData>.Release(_listRankItemData);
		}
		InTransitionFinished = (Action<IUIScreenController>)Delegate.Remove(InTransitionFinished, new Action<IUIScreenController>(OnAnimFinish));
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
		RefreshRankInfo();
		RefreshRankMap();
	}

	private void OnAnimFinish(IUIScreenController screenController)
	{
		SeasonRankItemData.bPlayAudio = true;
	}

	private void RefreshRankInfo()
	{
		Tables tables = PbConfigManager.GetTables();
		LadderTime ladderTime = tables.TbLadderTime.Get(_modelBS.CurSeasonId);
		if (ladderTime != null)
		{
			monoData.ComTitleBar.SetTitle(ladderTime.SeasonName);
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

	private void RefreshRankMap()
	{
		Tables tables = PbConfigManager.GetTables();
		if (_listRankItemData.Count == 0)
		{
			int curSeasonId = _modelBS.CurSeasonId;
			int lobbyRankModeId = _modelConfig.LobbyRankModeId;
			long modelScore = _modelBS.GetModelScore(lobbyRankModeId);
			_satisfyRankCount = (_rankGroupTotalCount = (_rankGroupSatisfyCount = 0));
			foreach (LadderTier data in tables.TbLadderTier.DataList)
			{
				if (data.SeasonID == curSeasonId && data.GetTbTierRes() != null)
				{
					SeasonRankItemData seasonRankItemData = GenericPool<SeasonRankItemData>.Get();
					seasonRankItemData.bRankGroup = false;
					seasonRankItemData.tbLTier = data;
					_listRankItemData.Add(seasonRankItemData);
					if (data.ScoreRange.Count >= 1 && modelScore >= data.ScoreRange.get_Item(0))
					{
						_satisfyRankCount++;
					}
				}
			}
		}
		int num = _satisfyRankCount + _rankGroupSatisfyCount;
		if (num >= _listRankItemData.Count)
		{
			monoData.sliderRank.SetValueWithoutNotify(1f);
		}
		else
		{
			float num2 = 1f / (float)_listRankItemData.Count;
			monoData.sliderRank.SetValueWithoutNotify(num2 * (float)num - num2 * 0.5f);
		}
		monoData.scrollRank.Clear();
		monoData.scrollRank.UpdateScrollView(_listRankItemData);
		int num3 = _listRankItemData.FindIndex((SeasonRankItemData itemData) =>
		{
			LadderTier curDanTb = _modelBS.GetCurDanTb();
			return curDanTb != null && curDanTb.ID == itemData.tbLTier.ID;
		});
		if (num3 >= 0)
		{
			monoData.scrollRank.ScrollTo(num3);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSeasonTaskRewardWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
