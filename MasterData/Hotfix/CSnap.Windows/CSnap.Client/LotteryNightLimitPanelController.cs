#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class LotteryNightLimitPanelController : APanelController
{
	private MonoLotteryNightLimitPanelController monoData;

	private int _grpId;

	private int _curLotteryID;

	private Action purchaseCallback;

	private bool canPuchase;

	protected override void OnOpen()
	{
		Signals.Get<LotteryGiftPanelSignal>().AddListener(SetData);
		monoData.txtTitleHint.text = $"{UIUtils.GetLanguageText(8262)}*1";
	}

	protected override void OnClose()
	{
		Signals.Get<LotteryGiftPanelSignal>().RemoveListener(SetData);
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
		int key = 1;
		foreach (LotteryCollectReward data in PbConfigManager.GetTables().TbLotteryCollectReward.DataList)
		{
			foreach (int targetId in data.TargetIdList)
			{
				if (targetId == _curLotteryID)
				{
					key = data.Id;
					break;
				}
			}
		}
		CommonBtnEvent();
		purchaseCallback = clickCallback;
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(_grpId);
		if (lotteryCollectReward.FirstGift != null && lotteryCollectReward.FirstGift.Count > 1)
		{
			monoData.goComItem.GetComponent<ComItem>().ShowItemView(lotteryCollectReward.FirstGift.get_Item(0), lotteryCollectReward.FirstGift.get_Item(1));
		}
		int lotteryDataNum = ModelFacade4Lobby.GetModel<ModelLottery>().GetLotteryDataNum(_curLotteryID);
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_curLotteryID);
		int[] array = lotteryTable.TicketCost[lotteryDataNum];
		monoData.txtDrawNum.SetText(UIUtils.GetNumText(array[1]));
		monoData.txtPurchase.SetText(UIUtils.GetLanguageText(12010));
		int[] obj = lotteryTable.RewardPool[0];
		int key2 = obj[0];
		int key3 = obj[0];
		foreach (int targetId2 in PbConfigManager.GetTables().TbLotteryCollectReward.Get(key).TargetIdList)
		{
			if (targetId2 != lotteryid)
			{
				key3 = PbConfigManager.GetTables().TbLotteryTable.Get(targetId2).RewardPool[0][0];
			}
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(key2);
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(key3);
		if (itemsBase == null || itemsBase2 == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + key2);
		}
		else if (itemsBase.Type == 105)
		{
			monoData.txtSubject02.text = UIUtils.GetLanguageText(itemsBase.Name);
			monoData.txtSubject01.text = UIUtils.GetLanguageText(itemsBase2.Name);
		}
		else
		{
			monoData.txtSubject01.text = UIUtils.GetLanguageText(itemsBase.Name);
			monoData.txtSubject02.text = UIUtils.GetLanguageText(itemsBase2.Name);
		}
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
				num2 += (int)model.GetItemCount(lotteryCollectReward.FirstGift.get_Item(0));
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

	private void OnBtnConfirmClick()
	{
		Close();
		Signals.Get<LotteryRefreshResources>().Dispatch();
	}

	private void OnBtnPurchaseClick()
	{
		Close();
		purchaseCallback?.Invoke();
	}

	private void CommonBtnEvent()
	{
		ModelFacade4Lobby.GetModel<ModelLottery>().ReqOpenFreeGift(_grpId);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryNightLimitPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.btnPurchase.onClick.AddListener(OnBtnPurchaseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
		monoData.btnPurchase.onClick.RemoveListener(OnBtnPurchaseClick);
	}
}
