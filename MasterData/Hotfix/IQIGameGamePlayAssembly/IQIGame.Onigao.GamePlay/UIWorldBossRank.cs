using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIWorldBossRank : UIBaseWindow
{
	protected class UIB_UIWorldBossRank
	{
		public ExButtonBack button { get; protected set; }

		public ExButton btnPre { get; protected set; }

		public ExButton btnBack { get; protected set; }

		public GameObject playerInfo { get; protected set; }

		public ExLoopVerticalScrollRect rewardLoop { get; protected set; }

		public ExLoopVerticalScrollRect rankLoop { get; protected set; }

		public GameObject empty { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("button", out var value);
			button = value;
			__binding.TryGetVariableValue<ExButton>("btnPre", out var value2);
			btnPre = value2;
			__binding.TryGetVariableValue<ExButton>("btnBack", out var value3);
			btnBack = value3;
			__binding.TryGetVariableValue<GameObject>("playerInfo", out var value4);
			playerInfo = value4;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("rewardLoop", out var value5);
			rewardLoop = value5;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("rankLoop", out var value6);
			rankLoop = value6;
			__binding.TryGetVariableValue<GameObject>("empty", out var value7);
			empty = value7;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIWorldBossRank",
		layer = EUILayer.Normal
	};

	private int _operationEventCfgId;

	private WorldBossData _worldBossData;

	private CNetCentralRank.GetRankResultData _rankData;

	private List<RankingPOD> _currentRankings;

	private List<CfgRankRewards> _rankRewards = new List<CfgRankRewards>();

	private bool _isShowLastRank;

	private bool _isRefreshingRank;

	private LoopScrollAdapter<UIN_WorldBossRank> _rankLoopAdapter;

	private UIN_WorldBossRankPlayerInfo _playerInfo;

	private LoopScrollAdapter<UIN_WorldBossRankReward> _rankRewardLoopAdapter;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIWorldBossRank ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIWorldBossRank();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_playerInfo = InitChildNode<UIN_WorldBossRankPlayerInfo>(ui.playerInfo);
		_rankLoopAdapter = InitLoopScroll<UIN_WorldBossRank>(ui.rankLoop, OnRankCellChanged);
		_rankRewardLoopAdapter = InitLoopScroll<UIN_WorldBossRankReward>(ui.rewardLoop, OnRankRewardCellChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		_operationEventCfgId = (data as UD_WorldBossRank)?.operationEventCfgId ?? 0;
		_worldBossData = Singleton<OpEventWorldBossModule>.Instance.GetPlayerWorldBossData(_operationEventCfgId);
		_isShowLastRank = false;
		RefreshRank().Forget();
	}

	protected override void OnHide()
	{
		_isRefreshingRank = false;
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return UD_WorldBossRank.Create(_operationEventCfgId);
	}

	protected override void AddUGUIListener()
	{
		ui.button.onClick.AddListener(OnButtonClose);
		ui.btnPre.onClick.AddListener(OnClickPre);
		ui.btnBack.onClick.AddListener(OnClickBack);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private async UniTaskVoid RefreshRank()
	{
		if (_isRefreshingRank)
		{
			return;
		}
		_isRefreshingRank = true;
		try
		{
			if (_worldBossData == null || _worldBossData.cfgWorldBossEvent == null)
			{
				ClearView();
				return;
			}
			CfgRank cfgRank = TableCenter.rank.Get(_worldBossData.cfgWorldBossEvent.RankId);
			CNetCentralRank.GetRankResultData rankData = await RankModule.NetCore.CS_getRank(cfgRank.Id, cfgRank.RankingShowLength, needUserData: true);
			if (!rankData.IsSuccess)
			{
				ClearView();
				return;
			}
			_rankData = rankData;
			RefreshRankRewards(cfgRank.Id);
			ShowRank();
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			ClearView();
		}
		finally
		{
			_isRefreshingRank = false;
		}
	}

	private void ShowRank()
	{
		_currentRankings = (_isShowLastRank ? _rankData.lastRankings : _rankData.rankings);
		int num = _currentRankings?.Count ?? 0;
		_rankLoopAdapter.RefillCells(num);
		ui.empty.SetActive(num == 0);
		if (_isShowLastRank)
		{
			_playerInfo.Hide();
		}
		else
		{
			_playerInfo.Show(_rankData);
		}
		_rankRewardLoopAdapter.RefillCells(_rankRewards.Count);
		RefreshSwitchButtons();
	}

	private void ClearView()
	{
		_rankData = default;
		_currentRankings = null;
		_rankRewards.Clear();
		_rankLoopAdapter?.RefillCells(0);
		_rankRewardLoopAdapter?.RefillCells(0);
		_playerInfo?.Hide();
		RefreshSwitchButtons();
	}

	private void RefreshRankRewards(int rankId)
	{
		_rankRewards.Clear();
		_rankRewards.AddRange(TableCenter.rankRewards.GetRewardsByRankId(rankId));
	}

	private void RefreshSwitchButtons()
	{
		bool isSuccess = _rankData.IsSuccess;
		ui.btnPre.SetActive(isSuccess && !_isShowLastRank);
		ui.btnBack.SetActive(isSuccess && _isShowLastRank);
	}

	private void OnRankCellChanged(UIN_WorldBossRank cell, int index)
	{
		if (_currentRankings == null || index < 0 || index >= _currentRankings.Count)
		{
			cell.Hide();
		}
		else
		{
			cell.Show(_currentRankings.get_Item(index), index + 1);
		}
	}

	private void OnRankRewardCellChanged(UIN_WorldBossRankReward cell, int index)
	{
		if (index < 0 || index >= _rankRewards.Count)
		{
			cell.Hide();
		}
		else
		{
			cell.Show(_rankRewards.get_Item(index));
		}
	}

	private void OnClickPre()
	{
		if (!_isShowLastRank)
		{
			_isShowLastRank = true;
			RefreshRank().Forget();
		}
	}

	private void OnClickBack()
	{
		if (_isShowLastRank)
		{
			_isShowLastRank = false;
			RefreshRank().Forget();
		}
	}

	private void OnButtonClose()
	{
		base.Close();
	}
}
