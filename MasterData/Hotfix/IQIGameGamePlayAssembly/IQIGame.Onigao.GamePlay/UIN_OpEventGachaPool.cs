using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_OpEventGachaPool : UIBaseNode
{
	protected class UIB_UIN_OpEventGachaPool
	{
		public ExButton buttonRefresh { get; protected set; }

		public ExButton buttonLottery { get; protected set; }

		public ExText textRefresh { get; protected set; }

		public ExText textLottery { get; protected set; }

		public ExText textDes { get; protected set; }

		public ExButton button_Tips { get; protected set; }

		public GameObject RewardViewLv1 { get; protected set; }

		public GameObject RewardViewLv2 { get; protected set; }

		public GameObject RewardViewLv3 { get; protected set; }

		public GameObject RewardViewLv4 { get; protected set; }

		public GameObject gridRewardLv1 { get; protected set; }

		public GameObject gridRewardLv2 { get; protected set; }

		public GameObject gridRewardLv3 { get; protected set; }

		public GameObject gridRewardLv4 { get; protected set; }

		public ExImage imageRefresh { get; protected set; }

		public ExImage imageLottery { get; protected set; }

		public GameObject refresh { get; protected set; }

		public GameObject lottery { get; protected set; }

		public ExButton btnPreview { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("buttonRefresh", out var value);
			buttonRefresh = value;
			__binding.TryGetVariableValue<ExButton>("buttonLottery", out var value2);
			buttonLottery = value2;
			__binding.TryGetVariableValue<ExText>("textRefresh", out var value3);
			textRefresh = value3;
			__binding.TryGetVariableValue<ExText>("textLottery", out var value4);
			textLottery = value4;
			__binding.TryGetVariableValue<ExText>("textDes", out var value5);
			textDes = value5;
			__binding.TryGetVariableValue<ExButton>("button_Tips", out var value6);
			button_Tips = value6;
			__binding.TryGetVariableValue<GameObject>("RewardViewLv1", out var value7);
			RewardViewLv1 = value7;
			__binding.TryGetVariableValue<GameObject>("RewardViewLv2", out var value8);
			RewardViewLv2 = value8;
			__binding.TryGetVariableValue<GameObject>("RewardViewLv3", out var value9);
			RewardViewLv3 = value9;
			__binding.TryGetVariableValue<GameObject>("RewardViewLv4", out var value10);
			RewardViewLv4 = value10;
			__binding.TryGetVariableValue<GameObject>("gridRewardLv1", out var value11);
			gridRewardLv1 = value11;
			__binding.TryGetVariableValue<GameObject>("gridRewardLv2", out var value12);
			gridRewardLv2 = value12;
			__binding.TryGetVariableValue<GameObject>("gridRewardLv3", out var value13);
			gridRewardLv3 = value13;
			__binding.TryGetVariableValue<GameObject>("gridRewardLv4", out var value14);
			gridRewardLv4 = value14;
			__binding.TryGetVariableValue<ExImage>("imageRefresh", out var value15);
			imageRefresh = value15;
			__binding.TryGetVariableValue<ExImage>("imageLottery", out var value16);
			imageLottery = value16;
			__binding.TryGetVariableValue<GameObject>("refresh", out var value17);
			refresh = value17;
			__binding.TryGetVariableValue<GameObject>("lottery", out var value18);
			lottery = value18;
			__binding.TryGetVariableValue<ExButton>("btnPreview", out var value19);
			btnPreview = value19;
		}
	}

	private OpEventGachaPollCost _costDraw;

	private OpEventGachaPollCost _costRefreshNextRound;

	private uint _delayShowTimer;

	private int _operationEventId { get; set; }

	private Dictionary<int, ListScrollAdapter<UIN_OpEventGachaPoolItem>> _tabs { get; set; }

	private Dictionary<int, List<int>> _gaChatPoolRewards { get; set; }

	private bool _isRefresh { get; set; }

	private int _awardId { get; set; }

	protected UIB_UIN_OpEventGachaPool ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_OpEventGachaPool();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_tabs = new Dictionary<int, ListScrollAdapter<UIN_OpEventGachaPoolItem>>();
		_tabs.Add(1, InitListScroll<UIN_OpEventGachaPoolItem>(ui.gridRewardLv1, OnTabChangedLv1));
		_tabs.Add(2, InitListScroll<UIN_OpEventGachaPoolItem>(ui.gridRewardLv2, OnTabChangedLv2));
		_tabs.Add(3, InitListScroll<UIN_OpEventGachaPoolItem>(ui.gridRewardLv3, OnTabChangedLv3));
		_tabs.Add(4, InitListScroll<UIN_OpEventGachaPoolItem>(ui.gridRewardLv4, OnTabChangedLv4));
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		StopTimer();
	}

	protected override void AddUGUIListener()
	{
		ui.buttonLottery.onClick.AddListener(() =>
		{
			OnButtonLotteryClick().Forget();
		});
		ui.buttonRefresh.onClick.AddListener(() =>
		{
			OnButtonRefreshClick().Forget();
		});
		ui.button_Tips.onClick.AddListener(OnButtonTipsClick);
		ui.btnPreview.onClick.AddListener(OnButtonPreviewClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_tabs.Clear();
		ReleaseGachaPoolRewards();
	}

	public void Show(int operationId)
	{
		_operationEventId = operationId;
		Refresh();
		Show();
	}

	private void Refresh()
	{
		_isRefresh = Singleton<OpEventGachaPoolModule>.Instance.IsRefresh(_operationEventId);
		RefreshGachaPoolRewards();
		foreach (int key in _gaChatPoolRewards.Keys)
		{
			int count = _gaChatPoolRewards.get_Item(key).Count;
			if (_tabs.TryGetValue(key, out var value))
			{
				value.RefillCells(count);
			}
		}
		RefreshDrawCost();
		RefreshNextRound();
		RefreshBtnState();
		RefreshTime();
	}

	private void RefreshTime()
	{
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventInfo(_operationEventId, out var opInfo))
		{
			ui.textDes.text = APIUIActivity.GetOpEventGachaPoolTime(opInfo.startTime, opInfo.endTime, opInfo.closeTime);
		}
	}

	private void RefreshGachaPoolRewards()
	{
		ReleaseGachaPoolRewards();
		_gaChatPoolRewards = DictionaryPool<int, List<int>>.Get();
		if (!Singleton<OperationsEventModule>.Instance.TryGetOperationEventData(_operationEventId, out var opEventData))
		{
			return;
		}
		CfgGachaPoolEvent cfgGachaPoolEvent = TableCenter.gachaPoolEvent.Get(opEventData.dataCfgId);
		for (int i = 0; i < cfgGachaPoolEvent.Rewards.Count; i++)
		{
			int num = cfgGachaPoolEvent.Rewards.get_Item(i);
			CfgGachaPoolReward cfgGachaPoolReward = TableCenter.gachaPoolReward.Get(num);
			if (_gaChatPoolRewards.TryGetValue(cfgGachaPoolReward.Rare, out var value))
			{
				value.Add(num);
				continue;
			}
			_gaChatPoolRewards.Add(cfgGachaPoolReward.Rare, ListPool<int>.Get());
			_gaChatPoolRewards.get_Item(cfgGachaPoolReward.Rare).Add(num);
		}
	}

	private void ReleaseGachaPoolRewards()
	{
		if (_gaChatPoolRewards == null)
		{
			return;
		}
		foreach (List<int> value in _gaChatPoolRewards.Values)
		{
			ListPool<int>.Put(value);
		}
		DictionaryPool<int, List<int>>.Put(_gaChatPoolRewards);
		_gaChatPoolRewards = null;
	}

	private void RefreshDrawCost()
	{
		_costDraw = Singleton<OpEventGachaPoolModule>.Instance.GetDrawCost(_operationEventId);
		ui.imageLottery.SetActive(_costDraw.num > 0);
		if (_costDraw.ItemId > 0)
		{
			CfgItem cfgItem = TableCenter.item.Get(_costDraw.ItemId);
			SetImageSprite(ui.imageLottery, cfgItem.Icon_fullPath);
		}
		if (_costDraw.num > 0)
		{
			ui.textLottery.text = _costDraw.num.ToString();
		}
		else
		{
			ui.textLottery.text = APIUIActivity.GetOpEventGachaPoolFreeDraw();
		}
	}

	private void RefreshNextRound()
	{
		_costRefreshNextRound = Singleton<OpEventGachaPoolModule>.Instance.GetNextRoundCost(_operationEventId);
		if (_costRefreshNextRound.ItemId > 0)
		{
			CfgItem cfgItem = TableCenter.item.Get(_costRefreshNextRound.ItemId);
			SetImageSprite(ui.imageRefresh, cfgItem.Icon_fullPath);
		}
		ui.textRefresh.text = _costRefreshNextRound.num.ToString();
	}

	private void RefreshBtnState()
	{
		bool flag = IsCompleteAllRewards();
		ui.lottery.SetActive(!flag);
		bool flag2 = CanRefresh();
		bool active = IsCompleteImportantRewards() & flag2;
		ui.refresh.SetActive(active);
		ui.btnPreview.SetActive(flag2);
	}

	private void OnTabChangedLv1(UIN_OpEventGachaPoolItem cell, int index)
	{
		int num = _gaChatPoolRewards.get_Item(1).get_Item(index);
		cell.Show(num, _operationEventId, num == _awardId);
	}

	private void OnTabChangedLv2(UIN_OpEventGachaPoolItem cell, int index)
	{
		int num = _gaChatPoolRewards.get_Item(2).get_Item(index);
		cell.Show(num, _operationEventId, num == _awardId);
	}

	private void OnTabChangedLv3(UIN_OpEventGachaPoolItem cell, int index)
	{
		int num = _gaChatPoolRewards.get_Item(3).get_Item(index);
		cell.Show(num, _operationEventId, num == _awardId);
	}

	private void OnTabChangedLv4(UIN_OpEventGachaPoolItem cell, int index)
	{
		int num = _gaChatPoolRewards.get_Item(4).get_Item(index);
		cell.Show(num, _operationEventId, num == _awardId);
	}

	private void OnButtonTipsClick()
	{
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventInfo(_operationEventId, out var opInfo))
		{
			CfgGachaPoolEvent cfgGachaPoolEvent = TableCenter.gachaPoolEvent.Get(opInfo.dataCfgId);
			OpenUI<UIActivityTips>(UD_ActivityTips.NewFromPool().Sync(cfgGachaPoolEvent.Desc));
		}
	}

	private void OnButtonPreviewClick()
	{
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventInfo(_operationEventId, out var opInfo))
		{
			TableCenter.gachaPoolEvent.Get(opInfo.dataCfgId);
			OpenUI<UIGachaPoolPanel>(UD_GachaPoolPanel.NewFromPool().Sync(opInfo.dataCfgId));
		}
	}

	private bool CanRefresh()
	{
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventData(_operationEventId, out var opEventData))
		{
			CfgGachaPoolEvent cfgGachaPoolEvent = TableCenter.gachaPoolEvent.Get(opEventData.dataCfgId);
			if (!opEventData.gachaPoolData.isRefresh)
			{
				return cfgGachaPoolEvent.RefreshPayPoint > 0;
			}
			return false;
		}
		return false;
	}

	private bool IsCompleteAllRewards()
	{
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventData(_operationEventId, out var opEventData))
		{
			CfgGachaPoolEvent cfgGachaPoolEvent = TableCenter.gachaPoolEvent.Get(opEventData.dataCfgId);
			if (!opEventData.gachaPoolData.isRefresh)
			{
				return cfgGachaPoolEvent.Rewards.Count == opEventData.gachaPoolData.getAwards.Count;
			}
			return cfgGachaPoolEvent.Rewards.Count == opEventData.gachaPoolData.getRefreshAwards.Count;
		}
		return false;
	}

	private bool IsCompleteImportantRewards()
	{
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventData(_operationEventId, out var opEventData))
		{
			CfgGachaPoolEvent cfgGachaPoolEvent = TableCenter.gachaPoolEvent.Get(opEventData.dataCfgId);
			for (int i = 0; i < cfgGachaPoolEvent.Rewards.Count; i++)
			{
				int num = cfgGachaPoolEvent.Rewards.get_Item(i);
				if (!TableCenter.gachaPoolReward.Get(num).Mark)
				{
					continue;
				}
				if (opEventData.gachaPoolData.isRefresh)
				{
					if (opEventData.gachaPoolData.getRefreshAwards.IndexOf(num) == -1)
					{
						return false;
					}
				}
				else if (opEventData.gachaPoolData.getAwards.IndexOf(num) == -1)
				{
					return false;
				}
			}
		}
		return true;
	}

	private async UniTaskVoid OnButtonLotteryClick()
	{
		if (IsCompleteAllRewards() || !_costDraw.CheckIsEnough())
		{
			return;
		}
		CNetOpEventGachaPool.DrawResultData result = await OpEventGachaPoolModule.NetCore.CS_draw(_operationEventId);
		if (result.IsSuccess)
		{
			_awardId = result.awardsId;
			Singleton<OpEventGachaPoolModule>.Instance.UpdateOpEvents(result.pod);
			Singleton<OpEventGachaPoolModule>.Instance.UpdateAwards(_operationEventId, result.awardsId);
			Refresh();
			StopTimer();
			try
			{
				_delayShowTimer = ManagerCenter.Timer.StartOneTimer(0.5f);
				await _delayShowTimer.AwaitTimer();
			}
			catch (Exception)
			{
			}
			_delayShowTimer = 0u;
			NoticeModule.ShowUIItemGet(result.list);
		}
	}

	private async UniTaskVoid OnButtonRefreshClick()
	{
		if (_costRefreshNextRound.CheckIsEnough())
		{
			CNetOpEventGachaPool.RefreshResultData refreshResultData = await OpEventGachaPoolModule.NetCore.CS_refresh(_operationEventId);
			if (refreshResultData.IsSuccess)
			{
				Singleton<OpEventGachaPoolModule>.Instance.UpdateOpEvents(refreshResultData.pod);
				Refresh();
			}
		}
	}

	private void StopTimer()
	{
		if (_delayShowTimer != 0)
		{
			_delayShowTimer.StopTimer();
			_delayShowTimer = 0u;
		}
	}
}
