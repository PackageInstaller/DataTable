#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class LotteryPkpLimitPanelController : APanelController
{
	private MonoLotteryPkpLimitPanelController monoData;

	private int _grpId;

	private int _curLotteryID;

	private Action purchaseCallback;

	protected override void OnOpen()
	{
		AudioManager.Instance.PostVFXEvent("play_ui_entertype_big");
		Signals.Get<LotteryGiftPanelSignal>().AddListener(SetData);
	}

	protected override void OnClose()
	{
		Signals.Get<LotteryGiftPanelSignal>().RemoveListener(SetData);
		Signals.Get<LotteryRefreshResources>().Dispatch();
		Signals.Get<UpdateLotterySignal>().Dispatch(_curLotteryID);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public void SetData(int grpId, int lotteryid, Action clickCallback)
	{
		_grpId = grpId;
		_curLotteryID = lotteryid;
		foreach (LotteryCollectReward data in PbConfigManager.GetTables().TbLotteryCollectReward.DataList)
		{
			foreach (int targetId in data.TargetIdList)
			{
				if (targetId == _curLotteryID)
				{
					_ = data.Id;
					break;
				}
			}
		}
		ModelFacade4Lobby.GetModel<ModelLottery>().ReqOpenFreeGift(_grpId);
		purchaseCallback = clickCallback;
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(_grpId);
		if (lotteryCollectReward.FirstGift != null && lotteryCollectReward.FirstGift.Count > 1)
		{
			monoData.goComItem.GetComponent<ComItem>().ShowItemView(lotteryCollectReward.FirstGift.get_Item(0), lotteryCollectReward.FirstGift.get_Item(1));
		}
		int lotteryDataNum = ModelFacade4Lobby.GetModel<ModelLottery>().GetLotteryDataNum(_curLotteryID);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(lotteryCollectReward.FirstGift.get_Item(0));
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_curLotteryID);
		monoData.txtTitleHint.text = $"{UIUtils.GetLanguageText(itemsBase.Name)}*{lotteryCollectReward.FirstGift.get_Item(1)}";
		int[] array = lotteryTable.TicketCost[lotteryDataNum];
		LotteryPuchaButton component = monoData.btnDraw.GetComponent<LotteryPuchaButton>();
		component.SetUIIcon(lotteryCollectReward.FirstGift.get_Item(0));
		if (CheckIsEnough())
		{
			component.SetText(UIUtils.GetNumText(array[1]));
		}
		else
		{
			component.SetText(UIUtils.GetNumTextNoCost(array[1]));
		}
		int key = lotteryTable.RewardPool[0][0];
		int key2 = lotteryTable.RewardPool[1][0];
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(key);
		ItemsBase itemsBase3 = PbConfigManager.GetTables().TbItemsBase.Get(key2);
		if (itemsBase2 == null || itemsBase3 == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + key);
		}
		else if (itemsBase2.Type == 105)
		{
			monoData.txtSubject02.text = UIUtils.GetLanguageText(itemsBase2.Name);
			monoData.txtSubject01.text = UIUtils.GetLanguageText(itemsBase3.Name);
		}
		else
		{
			monoData.txtSubject01.text = UIUtils.GetLanguageText(itemsBase2.Name);
			monoData.txtSubject02.text = UIUtils.GetLanguageText(itemsBase3.Name);
		}
	}

	private void OnBtnConfirmClick()
	{
		Close();
		Signals.Get<LotteryRefreshResources>().Dispatch();
	}

	private void OnBtnDrawClick()
	{
		Close();
		purchaseCallback?.Invoke();
	}

	protected bool CheckIsEnough(bool isShowExchange = false)
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_curLotteryID);
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(_grpId);
		int lotteryDataNum = ModelFacade4Lobby.GetModel<ModelLottery>().GetLotteryDataNum(_curLotteryID);
		if (lotteryDataNum < lotteryTable.TicketCost.Length)
		{
			int[] array = lotteryTable.TicketCost[lotteryDataNum];
			ModelItem model = ModelFacade4All.GetModel<ModelItem>();
			int num = array[1];
			int num2 = (int)model.GetItemCount(array[0]);
			if (lotteryCollectReward.FirstGift.Count > 0)
			{
				num2 += (int)model.GetItemCount(lotteryCollectReward.FirstGift.get_Item(0)) + lotteryCollectReward.FirstGift.get_Item(1);
			}
			int num3 = num2 - num;
			if (num3 >= 0)
			{
				return true;
			}
			if (isShowExchange && !model.TrySimpleExchangeItem(array[0], -num3))
			{
				model.ShowItemDetailsTips(array[0], 0L, transform);
			}
			return false;
		}
		return true;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryPkpLimitPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.btnDraw.onClick.AddListener(OnBtnDrawClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
		monoData.btnDraw.onClick.RemoveListener(OnBtnDrawClick);
	}
}
