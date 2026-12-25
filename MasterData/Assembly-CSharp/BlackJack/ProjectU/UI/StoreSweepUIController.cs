using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreSweepUIController : UIControllerBase
{
	public Action<int> ActionSweepBtnClick;

	public Action ActionOnCloseBtnClick;

	private CommonItemIconUIController m_itemCtrl;

	private ConfigDataStoreSweepInfo m_sweepCfg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/Content", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sweepState;

	[AutoBind("./Detail/Content/Item/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./Detail/Content/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepBtn;

	[AutoBind("./Detail/Content/Button/Icon/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepEnergyCost;

	[AutoBind("./Detail/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepUnlockCond;

	[AutoBind("./Detail/Content/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepUnlockCondDesc;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_sweepBtn.AddClickListener(OnSweepBtnClick);
	}

	public void ShowUI(ConfigDataStoreSweepInfo p1)
	{
		if (p1 == null)
		{
			m_mainState.SetToUIStateExtra("Show");
			return;
		}
		m_sweepCfg = p1;
		bool flag = true;
		if (p1.OpenCondition != null && p1.OpenCondition.Count > 0)
		{
			flag = GameStaticVar.gamePlayer._0024cQD(p1.OpenCondition, out var _);
		}
		m_sweepState.SetToUIStateExtra(flag ? "Sweep" : "NotTurneDon");
		m_sweepEnergyCost.SetTextSafely(p1.UseEnergy);
		m_sweepUnlockCond.SetActiveSafely(p2: false);
		m_sweepUnlockCondDesc.SetActiveSafely(p2: false);
		if (p1.UnlockTip != null)
		{
			m_sweepUnlockCond.SetActiveSafely(p2: true);
			m_sweepUnlockCond.SetTextSafely(p1.UnlockTip.Replace("\\n", "\n"));
		}
		List<BagItem> list = new List<BagItem>();
		CommonLogicUtil.GetDropItems(new List<int> { p1.DropId }, list);
		m_itemCtrl = m_itemDummy.GetComponentInChildren<CommonItemIconUIController>();
		if (list.Count > 0)
		{
			if (m_itemCtrl == null)
			{
				CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, list.FirstOrDefault(), p3: true, p4: true);
			}
			else
			{
				m_itemCtrl.SetActiveSafely(p2: true);
				m_itemCtrl.SetItemInfo(list.get_Item(0));
				m_itemCtrl.RegisterDefaultItemClick();
			}
		}
		else if (m_itemCtrl != null)
		{
			m_itemCtrl.SetActiveSafely(p2: false);
		}
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}

	private void OnSweepBtnClick()
	{
		if (ActionSweepBtnClick != null && m_sweepCfg != null)
		{
			ActionSweepBtnClick(m_sweepCfg.ID);
		}
	}
}
