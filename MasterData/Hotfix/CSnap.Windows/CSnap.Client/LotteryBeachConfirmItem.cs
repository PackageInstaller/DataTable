#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class LotteryBeachConfirmItem : AUIItemView
{
	private enum LanguageID
	{
		FirstDrawFree = 12014,
		Draw1X = 12010
	}

	private MonoLotteryBeachConfirmItem _monoData;

	private ModelLottery _modelLottery;

	private UIButton _uiButton;

	private int _id;

	protected override void OnOpen()
	{
		base.OnOpen();
		BindUI();
		_uiButton.onClick.AddListener(OnClick);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_uiButton.onClick.RemoveListener(OnClick);
	}

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLotteryBeachConfirmItem>();
		}
		if (_uiButton == null)
		{
			_uiButton = GetComponent<UIButton>();
		}
		if (_modelLottery == null)
		{
			_modelLottery = ModelFacade4Lobby.GetModel<ModelLottery>();
		}
	}

	public void SetData(int id)
	{
		_id = id;
		RefreshUI();
	}

	public void RefreshUI()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_id);
		if (lotteryTable == null)
		{
			CSnapLogInstance.Error("配置不存在" + _id);
			return;
		}
		int lotteryDataNum = _modelLottery.GetLotteryDataNum(_id);
		if (lotteryDataNum >= lotteryTable.RewardPool.Length)
		{
			return;
		}
		int[] array = lotteryTable.TicketCost[lotteryDataNum];
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(array[0]);
		if (itemsBase == null)
		{
			return;
		}
		UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgConsumeIcon);
		if (_modelLottery.IsFirstFreeDraw(_id))
		{
			UIUtils.SetActive(_monoData.goProductDiscountItem.gameObject, flag: false);
			_monoData.txtNumber.SetText("0");
			_monoData.txtEnter.SetText(Util.EnumValue(LanguageID.FirstDrawFree));
			return;
		}
		_monoData.txtEnter.SetText(Util.EnumValue(LanguageID.Draw1X));
		if (lotteryTable.TicketCostPrice.Length < lotteryDataNum + 1 || lotteryTable.TicketCost.Length < lotteryDataNum + 1)
		{
			CSnapLogInstance.Error("策划配置奖励长度错误");
		}
		else if (lotteryTable.TicketCostPrice[lotteryDataNum][1] != lotteryTable.TicketCost[lotteryDataNum][1])
		{
			_monoData.txtNumber.SetText(UIUtils.GetTextCost(array[0], array[1]));
			int discount = _modelLottery.GetDiscount(lotteryTable.TicketCostPrice[lotteryDataNum][1], lotteryTable.TicketCost[lotteryDataNum][1]);
			if (discount == 100)
			{
				UIUtils.SetActive(_monoData.goProductDiscountItem, flag: false);
				return;
			}
			UIUtils.SetActive(_monoData.goProductDiscountItem, flag: true);
			_monoData.txtDiscount.text = $"-{100 - discount}%";
		}
		else
		{
			UIUtils.SetActive(_monoData.goProductDiscountItem.gameObject, flag: false);
			_monoData.txtNumber.SetText(UIUtils.GetTextCost(array[0], array[1]));
		}
	}

	private void OnClick()
	{
		int lotteryDataNum = _modelLottery.GetLotteryDataNum(_id);
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_id);
		if (_modelLottery.IsFirstFreeDraw(_id))
		{
			_modelLottery.ReqDrawLotteryTable(_id);
		}
		else if (lotteryDataNum < lotteryTable.TicketCost.Length)
		{
			int[] array = lotteryTable.TicketCost[lotteryDataNum];
			ModelItem model = ModelFacade4All.GetModel<ModelItem>();
			if (model != null)
			{
				int num = (int)model.GetItemCount(array[0]) - array[1];
				if (num >= 0)
				{
					_modelLottery.ReqDrawLotteryTable(_id);
				}
				else if (!model.TrySimpleExchangeItem(array[0], -num))
				{
					model.ShowItemDetailsTips(array[0], 0L, transform);
				}
			}
			else
			{
				_modelLottery.ReqDrawLotteryTable(_id);
			}
		}
		else
		{
			CSnapLogInstance.Error("!! 异常 陈柄林 不可能的错误");
		}
	}
}
