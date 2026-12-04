using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MonthCardCell : UIBaseNode
{
	protected class UIB_UIN_MonthCardCell
	{
		public ExText textName { get; protected set; }

		public ExButton btnFunction { get; protected set; }

		public ExText textPrice { get; protected set; }

		public GameObject lockedTextNode { get; protected set; }

		public GameObject unLockedTextNode { get; protected set; }

		public ExText textUnLocked { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textName", out var value);
			textName = value;
			__binding.TryGetVariableValue<ExButton>("btnFunction", out var value2);
			btnFunction = value2;
			__binding.TryGetVariableValue<ExText>("textPrice", out var value3);
			textPrice = value3;
			__binding.TryGetVariableValue<GameObject>("lockedTextNode", out var value4);
			lockedTextNode = value4;
			__binding.TryGetVariableValue<GameObject>("unLockedTextNode", out var value5);
			unLockedTextNode = value5;
			__binding.TryGetVariableValue<ExText>("textUnLocked", out var value6);
			textUnLocked = value6;
		}
	}

	private CfgMallItem cfgMallItem;

	protected UIB_UIN_MonthCardCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MonthCardCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.btnFunction.AddClickEvent(OnBtnFunction_Clicked);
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
		uiMsgDispatcher.AddListener<int>(MsgEventType.MallItemMonthCardChanged, OnMsgMonthCardChanged);
	}

	protected override void OnDispose()
	{
	}

	private void OnMsgMonthCardChanged(int mallItemCid)
	{
		if (cfgMallItem != null && cfgMallItem.Id == mallItemCid)
		{
			RefreshUnlock();
		}
	}

	public void Show(CfgMallItem cfgMallItem)
	{
		Show();
		this.cfgMallItem = cfgMallItem;
		ui.textName.text = this.cfgMallItem.Name;
		ui.textPrice.text = $"{APIUIMall.RechargeTitle} {this.cfgMallItem.Amount}";
		RefreshUnlock();
	}

	public void RefreshUnlock()
	{
		int monthCardInvlidTime = Singleton<MallModule>.Instance.GetMonthCardInvlidTime(cfgMallItem.Id);
		int serverTimestampSec = Singleton<GameServerModule>.Instance.ServerTimestampSec;
		bool flag = monthCardInvlidTime != 0 && serverTimestampSec < monthCardInvlidTime;
		ui.lockedTextNode.SetActive(!flag);
		ui.unLockedTextNode.SetActive(flag);
		if (flag)
		{
			int num = monthCardInvlidTime - serverTimestampSec;
			ui.textUnLocked.text = string.Format(APIUIMall.MonthCardUnLockDesc, num / 86400);
		}
	}

	private void OnBtnFunction_Clicked()
	{
		OpenUI<UIBuyPanel>(UD_BuyPanel.Create(cfgMallItem.Id));
	}
}
