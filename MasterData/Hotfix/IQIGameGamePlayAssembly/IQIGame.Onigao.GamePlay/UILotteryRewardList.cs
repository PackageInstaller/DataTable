using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UILotteryRewardList : UIInteractTaskWindow<bool>
{
	protected class UIB_UILotteryRewardList
	{
		public GameObject resultCell { get; protected set; }

		public ExButtonBack btnLeave { get; protected set; }

		public ExButton btnRetry { get; protected set; }

		public GameObject btnNode { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("resultCell", out var value);
			resultCell = value;
			__binding.TryGetVariableValue<ExButtonBack>("btnLeave", out var value2);
			btnLeave = value2;
			__binding.TryGetVariableValue<ExButton>("btnRetry", out var value3);
			btnRetry = value3;
			__binding.TryGetVariableValue<GameObject>("btnNode", out var value4);
			btnNode = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILotteryRewardList",
		layer = EUILayer.Normal
	};

	private ListScrollAdapter<UIN_LotteryResultCell> _cardList;

	private List<LotteryCardPOD> _results;

	private uint _btnShowDelayTimer;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILotteryRewardList ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UILotteryRewardList();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_cardList = InitListScroll<UIN_LotteryResultCell>(ui.resultCell, OnRefreshCardCell);
		ui.btnNode.SetActive(value: false);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_LotteryRewardList uD_LotteryRewardList = data as UD_LotteryRewardList;
		Refresh(uD_LotteryRewardList.results);
	}

	protected override void OnHide()
	{
		_results = null;
		StopBtnShowDelayTimer();
		ui.btnNode.SetActive(value: false);
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnLeave.onClick.AddListener(OnClickBtnLeave);
		ui.btnRetry.onClick.AddListener(OnClickBtnRetry);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private async void Refresh(List<LotteryCardPOD> results)
	{
		_results = results;
		_cardList.RefillCells(results.Count);
		StopBtnShowDelayTimer();
		float interval = (float)(results.Count - 1) * 0.08f + 0.2f;
		_btnShowDelayTimer = ManagerCenter.Timer.StartOneTimer(interval);
		try
		{
			await _btnShowDelayTimer.AwaitTimer();
			_btnShowDelayTimer = 0u;
			ui.btnNode.SetActive(value: true);
		}
		catch (OperationCanceledException)
		{
		}
	}

	private void StopBtnShowDelayTimer()
	{
		if (_btnShowDelayTimer != 0)
		{
			_btnShowDelayTimer.StopTimer();
			_btnShowDelayTimer = 0u;
		}
	}

	private void OnRefreshCardCell(UIN_LotteryResultCell cell, int index)
	{
		cell.Show(_results.get_Item(index), index);
	}

	public override UniTask<IQIGame.Onigao.Game.UIInteractResult<bool>> AwaitOperation()
	{
		UniTask<IQIGame.Onigao.Game.UIInteractResult<bool>> result = base.AwaitOperation();
		ui.btnLeave.interactable = true;
		ui.btnRetry.interactable = true;
		return result;
	}

	protected override void OnTaskComplete()
	{
		ui.btnLeave.interactable = false;
		ui.btnRetry.interactable = false;
	}

	private void OnClickBtnLeave()
	{
		CallTaskComplete(isOK: true, value: false, muteErr: true);
	}

	private void OnClickBtnRetry()
	{
		ReDraw();
	}

	private void ReDraw()
	{
		CallTaskComplete(isOK: true, value: true, muteErr: true);
	}
}
