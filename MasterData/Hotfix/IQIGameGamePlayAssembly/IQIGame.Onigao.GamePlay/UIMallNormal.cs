using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIMallNormal : UIMall
{
	private UIN_MallActivePanel mallActivePanel;

	private UIN_MallMonthCardPanel mallMonthCardPanel;

	private UIN_MallRechargePanel mallRechargePanel;

	private UIN_MallNormalPanel mallNormalPanel;

	private UIBaseNode curView;

	protected override void BeforeInit()
	{
		base.BeforeInit();
	}

	protected override void OnInit()
	{
		base.OnInit();
		mallActivePanel = InitChildNode<UIN_MallActivePanel>(ui.mallActivePanel);
		mallNormalPanel = InitChildNode<UIN_MallNormalPanel>(ui.mallNormalPanel);
		mallRechargePanel = InitChildNode<UIN_MallRechargePanel>(ui.mallRechargePanel);
		mallMonthCardPanel = InitChildNode<UIN_MallMonthCardPanel>(ui.mallMonthCardPanel);
		HideUnit();
	}

	protected override void OnShow(UIBaseData data)
	{
		RefreshView();
	}

	protected override void OnHide()
	{
		base.OnHide();
	}

	protected override void AddUGUIListener()
	{
		base.AddUGUIListener();
	}

	protected override void AddMsgListeners()
	{
		base.AddMsgListeners();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		mallActivePanel = null;
		mallMonthCardPanel = null;
		mallRechargePanel = null;
		mallNormalPanel = null;
		curView = null;
	}

	private void HideUnit()
	{
		mallActivePanel.Hide();
		mallNormalPanel.Hide();
		mallRechargePanel.Hide();
		mallMonthCardPanel.Hide();
	}

	private void RefreshView()
	{
		if (_ud != null)
		{
			CfgMallType cfgMallType = TableCenter.mallType.Get(_ud.mallTypeCid);
			originalType = cfgMallType.OriginalType;
		}
		else
		{
			originalType = MallOriginalType.Mall;
		}
		ShowMainTypeView();
	}

	protected override void ShowCurrView(int mallTypeCid, bool isShowSubType)
	{
		curView?.Hide();
		curView = null;
		CfgMallType cfgMallType = TableCenter.mallType.Get(mallTypeCid);
		switch ((MallNormalMainType)cfgMallType.Type)
		{
		case MallNormalMainType.MallActive:
			curView = mallActivePanel;
			mallActivePanel.Show(cfgMallType);
			break;
		case MallNormalMainType.MonthCard:
			curView = mallMonthCardPanel;
			mallMonthCardPanel.Show(cfgMallType);
			break;
		case MallNormalMainType.Recharge:
			curView = mallRechargePanel;
			mallRechargePanel.Show(cfgMallType);
			break;
		case MallNormalMainType.MallNormal:
			curView = mallNormalPanel;
			mallNormalPanel.Show(cfgMallType, isShowSubType);
			break;
		}
		ShowMoneyPanelView(cfgMallType);
	}

	private void ShowMoneyPanelView(CfgMallType cfgMallType)
	{
		if (cfgMallType.OriginalType == MallOriginalType.Mall && cfgMallType.Type == 1)
		{
			_moneyPanel.Hide();
			return;
		}
		List<int> list = ListPool<int>.Get();
		Singleton<MallModule>.Instance.GetMallMoneyPanelItemList(cfgMallType.Id, list);
		_moneyPanel.Show(list);
		ListPool<int>.Put(list);
	}
}
