using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalGrowUIController : UIControllerBase
{
	private HuanShouCrystalGrowUITab m_currUITab;

	public HuanShouCrystalGrowCrystalUIController m_crystalCtrl;

	public HuanShouCrystalGrowDecomposeItemUIController m_decomposeItemCtrl;

	public HuanShouCrystalFilterPanel m_filterCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Root/LeftTopButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftTopStateCtrl;

	[AutoBind("./Root/CenterBG", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_centerBgStateCtrl;

	[AutoBind("./Root/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftGroupStateCtrl;

	[AutoBind("./Root/LeftTopButtonGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Root/LeftTopButtonGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Root/LeftGroup/Panel2/EnhanceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_strengthenTabBtn;

	[AutoBind("./Root/LeftGroup/Panel2/MeltButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_smeltTabBtn;

	[AutoBind("./Root/LeftGroup/Panel2/DissolveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_decomposeTabBtn;

	[AutoBind("./Root/LeftGroup/SpiritCrystalButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bagBtn;

	[AutoBind("./Root/LeftGroup/Panel2/EnhanceButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_strengthenTabBtnStateCtrl;

	[AutoBind("./Root/LeftGroup/Panel2/MeltButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_smeltTabBtnStateCtrl;

	[AutoBind("./Root/LeftGroup/Panel2/DissolveButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_decomposeTabBtnStateCtrl;

	[AutoBind("./Root/LeftGroup/SpiritCrystalButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bagBtnStateCtrl;

	[AutoBind("./Root/LeftGroup/Panel2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftTabPanel;

	[AutoBind("./Root/CenterBG/CenterGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_crystalObj;

	[AutoBind("./Root/CenterBG/CenterGroup/DissolveItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_decomposeObj;

	public HuanShouCrystalGrowUITab currUITab => m_currUITab;

	public event Action<HuanShouCrystalGrowUITab> EventOnSelectTab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_strengthenTabBtn", OnStrengthenTabClick);
		SetButtonClickListener("m_smeltTabBtn", OnSmeltTabClick);
		SetButtonClickListener("m_decomposeTabBtn", OnDecomposeTabClick);
		m_crystalCtrl = GameObjectUtility.AddControllerToGameObject<HuanShouCrystalGrowCrystalUIController>(m_crystalObj);
		m_decomposeItemCtrl = GameObjectUtility.AddControllerToGameObject<HuanShouCrystalGrowDecomposeItemUIController>(m_decomposeObj);
		m_filterCtrl = HuanShouCrystalFilterPanel.CreatePanel(transform);
	}

	public override void Clear()
	{
		base.Clear();
		if ((bool)m_crystalCtrl)
		{
			m_crystalCtrl.Clear();
		}
		if ((bool)m_filterCtrl)
		{
			m_filterCtrl.Clear();
		}
		if ((bool)m_decomposeItemCtrl)
		{
			m_decomposeItemCtrl.Clear();
		}
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_leftTopStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		UIPlayingEffectInfo uIPlayingEffectInfo3 = new UIPlayingEffectInfo(m_leftGroupStateCtrl, p1 ? "In" : "Out", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2, uIPlayingEffectInfo3);
	}

	public void RefreshView(HuanShouCrystalGrowUITab p1, bool p2)
	{
		m_currUITab = p1;
		RefreshTab(p1);
		RefreshCenterBg(p1, p2);
		RefreshCenterItem(p1);
	}

	public void SetTabActive(bool p1)
	{
		m_leftTabPanel.SetActiveSafely(p1);
		m_bagBtnStateCtrl.SetToUIStateExtra(p1 ? "Inactivate" : "Activate");
		m_explainBtn.SetActiveSafely(p1);
	}

	public void RefreshTab(HuanShouCrystalGrowUITab p1)
	{
		m_strengthenTabBtnStateCtrl.SetToUIStateExtra((p1 == HuanShouCrystalGrowUITab.Strengthen) ? "Activate" : "Inactivate", p2: false, p3: false);
		m_smeltTabBtnStateCtrl.SetToUIStateExtra((p1 == HuanShouCrystalGrowUITab.Smelt) ? "Activate" : "Inactivate", p2: false, p3: false);
		m_decomposeTabBtnStateCtrl.SetToUIStateExtra((p1 == HuanShouCrystalGrowUITab.Decompose) ? "Activate" : "Inactivate", p2: false, p3: false);
	}

	public void RefreshCenterBg(HuanShouCrystalGrowUITab p1, bool p2)
	{
		if (p2)
		{
			switch (p1)
			{
			case HuanShouCrystalGrowUITab.Strengthen:
				m_centerBgStateCtrl.SetToUIStateExtra("State2");
				break;
			case HuanShouCrystalGrowUITab.Smelt:
				m_centerBgStateCtrl.SetToUIStateExtra("State3");
				break;
			default:
				m_centerBgStateCtrl.SetToUIStateExtra("State4");
				break;
			}
		}
	}

	public void RefreshCenterItem(HuanShouCrystalGrowUITab p1)
	{
		m_crystalObj.transform.localScale = ((p1 != HuanShouCrystalGrowUITab.Decompose) ? Vector3.one : Vector3.zero);
		m_decomposeObj.transform.localScale = ((p1 == HuanShouCrystalGrowUITab.Decompose) ? Vector3.one : Vector3.zero);
	}

	private void OnStrengthenTabClick(UIControllerBase p1)
	{
		if (m_currUITab != HuanShouCrystalGrowUITab.Strengthen)
		{
			if (m_currUITab == HuanShouCrystalGrowUITab.Smelt)
			{
				m_centerBgStateCtrl.SetToUIStateExtra("State3ToState2");
			}
			else
			{
				m_centerBgStateCtrl.SetToUIStateExtra("State4ToState2");
			}
			m_currUITab = HuanShouCrystalGrowUITab.Strengthen;
			if (EventOnSelectTab != null)
			{
				EventOnSelectTab(m_currUITab);
			}
		}
	}

	private void OnSmeltTabClick(UIControllerBase p1)
	{
		if (m_currUITab != HuanShouCrystalGrowUITab.Smelt)
		{
			if (m_currUITab == HuanShouCrystalGrowUITab.Strengthen)
			{
				m_centerBgStateCtrl.SetToUIStateExtra("State2ToState3");
			}
			else
			{
				m_centerBgStateCtrl.SetToUIStateExtra("State4ToState3");
			}
			m_currUITab = HuanShouCrystalGrowUITab.Smelt;
			if (EventOnSelectTab != null)
			{
				EventOnSelectTab(m_currUITab);
			}
		}
	}

	private void OnDecomposeTabClick(UIControllerBase p1)
	{
		if (m_currUITab != HuanShouCrystalGrowUITab.Decompose)
		{
			if (m_currUITab == HuanShouCrystalGrowUITab.Strengthen)
			{
				m_centerBgStateCtrl.SetToUIStateExtra("State2ToState4");
			}
			else
			{
				m_centerBgStateCtrl.SetToUIStateExtra("State3ToState4");
			}
			m_currUITab = HuanShouCrystalGrowUITab.Decompose;
			if (EventOnSelectTab != null)
			{
				EventOnSelectTab(m_currUITab);
			}
		}
	}

	private void OnFilterBtnClick(UIControllerBase p1)
	{
	}

	private void OnSortBtnClick(UIControllerBase p1)
	{
	}
}
