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

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_leftTopStateCtrl, _1 ? "Show" : "Close", false, true);
		UIPlayingEffectInfo uIPlayingEffectInfo3 = new UIPlayingEffectInfo(m_leftGroupStateCtrl, _1 ? "In" : "Out", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2, uIPlayingEffectInfo3);
	}

	public void RefreshView(HuanShouCrystalGrowUITab _1, bool _1)
	{
		m_currUITab = _1;
		RefreshTab(_1);
		RefreshCenterBg(_1, _1);
		RefreshCenterItem(_1);
	}

	public void SetTabActive(bool _1)
	{
		m_leftTabPanel.SetActiveSafely(_1);
		m_bagBtnStateCtrl.SetToUIStateExtra(_1 ? "Inactivate" : "Activate");
		m_explainBtn.SetActiveSafely(_1);
	}

	public void RefreshTab(HuanShouCrystalGrowUITab _1)
	{
		m_strengthenTabBtnStateCtrl.SetToUIStateExtra((_1 == HuanShouCrystalGrowUITab.Strengthen) ? "Activate" : "Inactivate", false, false);
		m_smeltTabBtnStateCtrl.SetToUIStateExtra((_1 == HuanShouCrystalGrowUITab.Smelt) ? "Activate" : "Inactivate", false, false);
		m_decomposeTabBtnStateCtrl.SetToUIStateExtra((_1 == HuanShouCrystalGrowUITab.Decompose) ? "Activate" : "Inactivate", false, false);
	}

	public void RefreshCenterBg(HuanShouCrystalGrowUITab _1, bool _1)
	{
		if (_1)
		{
			switch (_1)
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

	public void RefreshCenterItem(HuanShouCrystalGrowUITab _1)
	{
		m_crystalObj.transform.localScale = ((_1 != HuanShouCrystalGrowUITab.Decompose) ? Vector3.one : Vector3.zero);
		m_decomposeObj.transform.localScale = ((_1 == HuanShouCrystalGrowUITab.Decompose) ? Vector3.one : Vector3.zero);
	}

	private void OnStrengthenTabClick(UIControllerBase _1)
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

	private void OnSmeltTabClick(UIControllerBase _1)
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

	private void OnDecomposeTabClick(UIControllerBase _1)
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

	private void OnFilterBtnClick(UIControllerBase _1)
	{
	}

	private void OnSortBtnClick(UIControllerBase _1)
	{
	}
}
