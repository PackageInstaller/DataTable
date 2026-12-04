using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MallRechargeCell : UIBaseNode
{
	protected class UIB_UIN_MallRechargeCell
	{
		public GameObject first { get; protected set; }

		public ExImage iconFirst { get; protected set; }

		public ExText textFirstValue { get; protected set; }

		public ExRawImage rawIcon { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textDesc { get; protected set; }

		public ExText textPriceValue { get; protected set; }

		public ExText textPriceTitle { get; protected set; }

		public ExButton cellRecharge { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("first", out var value);
			first = value;
			__binding.TryGetVariableValue<ExImage>("iconFirst", out var value2);
			iconFirst = value2;
			__binding.TryGetVariableValue<ExText>("textFirstValue", out var value3);
			textFirstValue = value3;
			__binding.TryGetVariableValue<ExRawImage>("rawIcon", out var value4);
			rawIcon = value4;
			__binding.TryGetVariableValue<ExText>("textName", out var value5);
			textName = value5;
			__binding.TryGetVariableValue<ExText>("textDesc", out var value6);
			textDesc = value6;
			__binding.TryGetVariableValue<ExText>("textPriceValue", out var value7);
			textPriceValue = value7;
			__binding.TryGetVariableValue<ExText>("textPriceTitle", out var value8);
			textPriceTitle = value8;
			__binding.TryGetVariableValue<ExButton>("cellRecharge", out var value9);
			cellRecharge = value9;
		}
	}

	protected UIB_UIN_MallRechargeCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public int mallItemCid { get; private set; }

	public CfgMallItem CfgMallItem { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MallRechargeCell();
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
		ui.cellRecharge.onClick.AddListener(OnCellRechargeClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		mallItemCid = 0;
		CfgMallItem = null;
	}

	public void Show(int mallItemCid)
	{
		this.mallItemCid = mallItemCid;
		CfgMallItem = TableCenter.mallItem.Get(this.mallItemCid);
		if (CfgMallItem != null)
		{
			Show();
			SetRawImageTexture(ui.rawIcon, CfgMallItem.BG_fullPath);
			ui.textName.text = CfgMallItem.Name;
			ui.textDesc.text = CfgMallItem.Desc;
			ui.textPriceTitle.text = APIUIMall.RechargeTitle;
			ui.textPriceValue.text = CfgMallItem.Amount.ToString();
			ShowFirstReward();
		}
	}

	public void ShowFirstReward()
	{
		bool flag = Singleton<MallModule>.Instance.IsFirstRecharge(mallItemCid);
		ui.first.SetActive(flag);
		if (flag)
		{
			ui.textFirstValue.text = CfgMallItem.BonusPaypoint.ToString();
			CfgItem cfgItem = TableCenter.item.Get(3);
			SetImageSprite(ui.iconFirst, cfgItem.MoneyIcon_fullPath);
		}
	}

	private void OnCellRechargeClick()
	{
		OpenUI<UIBuyPanel>(UD_BuyPanel.Create(mallItemCid));
	}
}
