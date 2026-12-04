using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ActivityPopGiftItem01 : AUIItemView
{
	private MonoActivityPopGiftItem01 _monoData;

	private PopUpPackage tbdata;

	private List<RewardData> _curRewardList;

	private UIScrollView _scroll_reward;

	private ModelPopupGift modeldata;

	private int curGiftId;

	private uint timers;

	public void ViewInit()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityPopGiftItem01>();
		}
		_scroll_reward = _monoData.scrollReward;
		_monoData.btnBuy.onClick.AddListener(OnClickBuyBtn);
	}

	public void ViewDispose()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
		_monoData.btnBuy.onClick.RemoveListener(OnClickBuyBtn);
		if (timers != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timers);
		}
	}

	public void SetViewData(int giftid)
	{
		curGiftId = giftid;
		tbdata = PbConfigManager.GetTables().TbPopUpPackage.Get(giftid);
		UIUtils.SetImageAsync(tbdata.Icon, _monoData.rawimgBox);
		_monoData.txtTitle01.text = UIUtils.GetLanguageText(tbdata.ProductName);
		_monoData.txtTitle02.text = UIUtils.GetLanguageText(8456);
		RefreshBuyBtn();
		RefreshGiftRewards();
		RefreshTimer();
	}

	private void RefreshGiftRewards()
	{
		_curRewardList = ModelFacade4Lobby.GetModel<ModelPopupGift>().GetRewardList(tbdata.Id);
		_scroll_reward.Clear();
		_scroll_reward.SetUpdateFunc(RefreshRewardItem);
		_scroll_reward.UpdateScrollView(_curRewardList);
	}

	private void RefreshTimer()
	{
		ModelPopupGift _modelPopup = ModelFacade4Lobby.GetModel<ModelPopupGift>();
		if (timers != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timers);
		}
		if (!_modelPopup.IsTimeout(curGiftId))
		{
			timers = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				if (!_modelPopup.IsTimeout(curGiftId))
				{
					RefreshTimeText(!_modelPopup.IsTimeout(curGiftId), _modelPopup.GetLeftTime(curGiftId));
				}
				else
				{
					MonoSingleton<TimerManager>.Instance.RemoveTimer(timers);
				}
			}, 0f, -1, 1f);
		}
		else
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timers);
		}
	}

	public void RefreshTimeText(bool isShow, string timetext)
	{
		UIUtils.SetActive(_monoData.txtTime.transform.parent.gameObject, isShow);
		_monoData.txtTime.SetText(timetext);
	}

	private void RefreshRewardItem(int index, AUILoopCell cell)
	{
	}

	private void RefreshBuyBtn()
	{
		UIUtils.SetActive(_monoData.goDiscount, flag: false);
		UIUtils.SetActive(_monoData.txtOriginal.gameObject, flag: false);
		if (tbdata.Discount != 0)
		{
			UIUtils.SetActive(_monoData.goDiscount, flag: true);
			UIUtils.SetActive(_monoData.txtOriginal.gameObject, flag: true);
			_monoData.txtDiscount.text = $"-{tbdata.Discount}%";
		}
		switch (tbdata.CostType)
		{
		case 1:
		{
			UIUtils.SetActive(_monoData.imgIcon.gameObject, flag: false);
			TbRecharge tbRecharge = PbConfigManager.GetTables().TbRecharge;
			_monoData.txtBuyCost.text = UIUtils.GetLocalCurrencySymbol() + tbRecharge.Get(tbdata.RechargeId).PayPriceUs;
			if (tbdata.Discount != 0)
			{
				_monoData.txtOriginal.text = (Convert.ToSingle(tbRecharge.Get(tbdata.RechargeId).PayPriceUs) / (float)(100 - tbdata.Discount) * 100f).ToString("f2");
			}
			break;
		}
		case 2:
		{
			UIUtils.SetActive(_monoData.imgIcon.gameObject, flag: true);
			int num = tbdata.PriceCount.get_Item(tbdata.CostType);
			if (ModelFacade4All.GetModel<ModelItem>().CheckIsEnough(tbdata.CostType, num))
			{
				_monoData.txtBuyCost.text = num.ToString();
			}
			else
			{
				_monoData.txtBuyCost.text = "<color=#FF0000>" + num + "</color>";
			}
			if (tbdata.Discount != 0)
			{
				_monoData.txtOriginal.text = (tbdata.PriceCount.get_Item(tbdata.CostType) / (100 - tbdata.Discount) * 100).ToString();
			}
			break;
		}
		}
	}

	private void OnClickBuyBtn()
	{
		if (tbdata.CostType == 1)
		{
			ModelFacade4All.GetModel<ModelPay>().Pay(tbdata.RechargeId);
		}
		else if (!ModelFacade4All.GetModel<ModelItem>().CheckIsEnough(tbdata.CostType, tbdata.PriceCount.get_Item(tbdata.CostType)))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(249uL);
		}
		else
		{
			ModelFacade4Lobby.GetModel<ModelPopupGift>().Req_BuyGift(tbdata.Id);
		}
	}
}
