using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MallItemPrice : UIBaseNode
{
	protected class UIB_UIN_MallItemPrice
	{
		public ExText textTitle { get; protected set; }

		public ExText textValue { get; protected set; }

		public GameObject sale { get; protected set; }

		public ExText textSale { get; protected set; }

		public ExImage icon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textTitle", out var value);
			textTitle = value;
			__binding.TryGetVariableValue<ExText>("textValue", out var value2);
			textValue = value2;
			__binding.TryGetVariableValue<GameObject>("sale", out var value3);
			sale = value3;
			__binding.TryGetVariableValue<ExText>("textSale", out var value4);
			textSale = value4;
			__binding.TryGetVariableValue<ExImage>("icon", out var value5);
			icon = value5;
		}
	}

	protected UIB_UIN_MallItemPrice ui { get; private set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MallItemPrice();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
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

	public void Show(CfgMallItem cfgMallItem)
	{
		Show();
		ui.textTitle.SetActive(isActive: false);
		ui.sale.SetActive(value: false);
		ui.icon.SetActive(isActive: false);
		switch (cfgMallItem.SellType)
		{
		case MallSellType.Free:
			ShowFree();
			break;
		case MallSellType.Item:
			ShowItem(cfgMallItem.Price.get_Item(0), cfgMallItem.Price.get_Item(1), cfgMallItem.Discount);
			break;
		case MallSellType.PayPoint:
			ShowPayPoint(cfgMallItem.CostPayPoint, cfgMallItem.Discount);
			break;
		case MallSellType.Recharge:
			ShowRecharge(cfgMallItem.Amount);
			break;
		}
	}

	private void ShowFree()
	{
		ui.textValue.text = APIUIMall.Free;
	}

	private void ShowRecharge(float itemAmount)
	{
		ui.textTitle.SetActive(isActive: true);
		ui.textTitle.text = APIUIMall.RechargeTitle;
		ui.textValue.text = itemAmount.ToString();
	}

	private void ShowPayPoint(int salePrice, int realPrice)
	{
		ShowItem(3, salePrice, realPrice);
	}

	private void ShowItem(int itemCid, int salePrice, int realPrice)
	{
		ui.icon.SetActive(isActive: true);
		CfgItem cfgItem = TableCenter.item.Get(itemCid);
		SetImageSprite(ui.icon, cfgItem.Icon_fullPath);
		bool flag = realPrice > 0;
		if (flag)
		{
			ui.textSale.text = realPrice.ToString();
		}
		ui.sale.SetActive(flag);
		ui.textValue.text = salePrice.ToString();
	}
}
