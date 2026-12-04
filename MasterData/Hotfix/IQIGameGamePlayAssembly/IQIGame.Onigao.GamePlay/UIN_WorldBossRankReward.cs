using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_WorldBossRankReward : UIBaseNode
{
	protected class UIB_UIN_WorldBossRankReward
	{
		public ExImage image_BG { get; protected set; }

		public GameObject type_Num { get; protected set; }

		public GameObject mould { get; protected set; }

		public ExText text_Num { get; protected set; }

		public ExImage image_Num { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_BG", out var value);
			image_BG = value;
			__binding.TryGetVariableValue<GameObject>("type_Num", out var value2);
			type_Num = value2;
			__binding.TryGetVariableValue<GameObject>("mould", out var value3);
			mould = value3;
			__binding.TryGetVariableValue<ExText>("text_Num", out var value4);
			text_Num = value4;
			__binding.TryGetVariableValue<ExImage>("image_Num", out var value5);
			image_Num = value5;
		}
	}

	private CfgRankRewards _cfgRankRewards;

	private IReadOnlyList<int> _rewards;

	private ListScrollAdapter<UIN_OneItem> _rewardCells;

	protected UIB_UIN_WorldBossRankReward ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_WorldBossRankReward();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_rewardCells = InitListScroll<UIN_OneItem>(ui.mould, OnRewardCellChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(CfgRankRewards cfgRankRewards)
	{
		Show();
		_cfgRankRewards = cfgRankRewards;
		_rewards = cfgRankRewards?.Reward;
		RefreshView();
	}

	private void RefreshView()
	{
		if (_cfgRankRewards == null)
		{
			Hide();
			return;
		}
		string worldBossRankRewardIndex = APIUIWorldBossRank.GetWorldBossRankRewardIndex(_cfgRankRewards.RankLowerLimit, _cfgRankRewards.RankUpperLimit, _cfgRankRewards.RankType);
		if (!string.IsNullOrEmpty(_cfgRankRewards.RankIcon))
		{
			ui.image_Num.SetActive(isActive: true);
			SetImageSprite(ui.image_Num, _cfgRankRewards.RankIcon_fullPath);
			ui.text_Num.text = "";
		}
		else
		{
			ui.image_Num.SetActive(isActive: false);
			ui.text_Num.text = worldBossRankRewardIndex;
		}
		IReadOnlyList<int> rewards = _rewards;
		int totalCount = ((rewards != null) ? (rewards.Count / 2) : 0);
		_rewardCells.RefillCells(totalCount);
	}

	private void OnRewardCellChanged(UIN_OneItem cell, int index)
	{
		int num = index * 2;
		if (_rewards == null || num + 1 >= _rewards.Count)
		{
			cell.Hide();
		}
		else
		{
			cell.Show(_rewards.get_Item(num), _rewards.get_Item(num + 1));
		}
	}
}
