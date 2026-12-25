using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalFilterPanel : UIControllerBase
{
	public Action ActionOnCirform;

	public bool mIsShow;

	public UIToggleList<FilterToggle> m_resetToggles = new UIToggleList<FilterToggle>();

	public UIToggleList<FilterToggle> m_categoryToggles = new UIToggleList<FilterToggle>();

	public UIToggleList<FilterToggle> m_propertyToggles = new UIToggleList<FilterToggle>();

	public UIToggleList<FilterToggle> m_evolutionToggles = new UIToggleList<FilterToggle>();

	public UIToggleList<FilterToggle> m_equipToggles = new UIToggleList<FilterToggle>();

	public UIToggleList<FilterToggle> m_lockToggles = new UIToggleList<FilterToggle>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Detail/ClearButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_resetButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/SortList/ViewPort/ToggleGroup/Reset/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_seasonResetRoot;

	[AutoBind("./Detail/SortList/ViewPort/ToggleGroup/CrystalCategory/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_categoryRoot;

	[AutoBind("./Detail/SortList/ViewPort/ToggleGroup/Property/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyRoot;

	[AutoBind("./Detail/SortList/ViewPort/ToggleGroup/EvolutionStage/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_evolutionRoot;

	[AutoBind("./Detail/SortList/ViewPort/ToggleGroup/EquipStatus/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_equipRoot;

	[AutoBind("./Detail/SortList/ViewPort/ToggleGroup/LockStatus/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_lockRoot;

	public bool IsOtherFileSel
	{
		get
		{
			FilterToggle toggle = m_resetToggles.GetToggle(m_resetToggles.m_toggleIdx);
			FilterToggle toggle2 = m_categoryToggles.GetToggle(m_categoryToggles.m_toggleIdx);
			FilterToggle toggle3 = m_lockToggles.GetToggle(m_lockToggles.m_toggleIdx);
			FilterToggle toggle4 = m_propertyToggles.GetToggle(m_propertyToggles.m_toggleIdx);
			FilterToggle toggle5 = m_evolutionToggles.GetToggle(m_evolutionToggles.m_toggleIdx);
			FilterToggle toggle6 = m_equipToggles.GetToggle(m_equipToggles.m_toggleIdx);
			FilterToggle toggle7 = m_lockToggles.GetToggle(m_lockToggles.m_toggleIdx);
			if (!(toggle != null) && !(toggle2 != null) && !(toggle3 != null) && !(toggle4 != null) && !(toggle5 != null) && !(toggle6 != null))
			{
				return toggle7 != null;
			}
			return true;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmButton.onClick.AddListener(OnConfirmClick);
		m_resetButton.onClick.AddListener(OnResetClick);
		m_closeButton.onClick.AddListener(OnCloseClick);
		m_resetToggles.Create(m_seasonResetRoot, 0, m_seasonResetRoot.childCount, p4: false);
		m_categoryToggles.Create(m_categoryRoot, 0, m_categoryRoot.childCount, p4: false);
		m_propertyToggles.Create(m_propertyRoot, 0, m_propertyRoot.childCount, p4: false);
		m_evolutionToggles.Create(m_evolutionRoot, 0, m_evolutionRoot.childCount, p4: false);
		m_equipToggles.Create(m_equipRoot, 0, m_equipRoot.childCount, p4: false);
		m_lockToggles.Create(m_lockRoot, 0, m_lockRoot.childCount, p4: false);
	}

	public static HuanShouCrystalFilterPanel CreatePanel(Transform p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_huanshouCrystalFilterPrefab), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<HuanShouCrystalFilterPanel>(gameObject);
	}

	public void Show(bool p1)
	{
		m_stateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close");
		mIsShow = p1;
	}

	public void InitSortAndFilter(int p1, int p2, int p3, int p4, int p5)
	{
		m_seasonResetRoot.SetActiveSafely(p2: true);
		if (p1 >= 0)
		{
			m_resetToggles.ResetSelect(p1);
		}
		else
		{
			m_seasonResetRoot.SetActiveSafely(p2: false);
		}
		m_categoryRoot.SetActiveSafely(p2: true);
		if (p2 >= 0)
		{
			m_categoryToggles.ResetSelect(p2);
		}
		else
		{
			m_categoryRoot.SetActiveSafely(p2: false);
		}
		m_propertyRoot.SetActiveSafely(p2: true);
		if (p3 >= 0)
		{
			m_propertyToggles.ResetSelect(p3);
		}
		else
		{
			m_propertyRoot.SetActiveSafely(p2: false);
		}
		m_equipRoot.SetActiveSafely(p2: true);
		if (p4 >= 0)
		{
			m_equipToggles.ResetSelect(p4);
		}
		else
		{
			m_equipRoot.SetActiveSafely(p2: false);
		}
		m_lockRoot.SetActiveSafely(p2: true);
		if (p5 >= 0)
		{
			m_lockToggles.ResetSelect(p5);
		}
		else
		{
			m_lockRoot.SetActiveSafely(p2: false);
		}
	}

	public bool Match(SBSectHuanShouCrystalInstance p1)
	{
		if (MatchSeasonReset(p1) && MatchCategory(p1) && MatchProperty(p1) && MatchEvolution(p1) && MatchEquip(p1))
		{
			return MatchLock(p1);
		}
		return false;
	}

	public bool IsAnySelect()
	{
		if (m_resetToggles.m_toggleFlag == 0 && m_categoryToggles.m_toggleFlag == 0 && m_propertyToggles.m_toggleFlag == 0 && m_evolutionToggles.m_toggleFlag == 0 && m_equipToggles.m_toggleFlag == 0)
		{
			return m_lockToggles.m_toggleFlag != 0;
		}
		return true;
	}

	public bool MatchSeasonReset(SBSectHuanShouCrystalInstance p1)
	{
		if (m_resetToggles.m_toggleFlag == 0 || m_resetToggles.IsSelectAll())
		{
			return true;
		}
		int p2 = (p1._0024yne() ? 1 : 2);
		return m_resetToggles.CheckToggleSelect(p2);
	}

	public bool MatchCategory(SBSectHuanShouCrystalInstance p1)
	{
		if (m_categoryToggles.m_toggleFlag == 0 || m_categoryToggles.IsSelectAll())
		{
			return true;
		}
		int p2 = 1 << (int)(p1._0024Une().Type - 1);
		return m_categoryToggles.CheckToggleSelect(p2);
	}

	public bool MatchProperty(SBSectHuanShouCrystalInstance p1)
	{
		if (m_propertyToggles.m_toggleFlag == 0 || m_propertyToggles.IsSelectAll())
		{
			return true;
		}
		int num = 0;
		if (p1._0024DNe(ActorSign.ActorSign_Fire) > 0)
		{
			num |= 1;
		}
		if (p1._0024DNe(ActorSign.ActorSign_Ice) > 0)
		{
			num |= 4;
		}
		if (p1._0024DNe(ActorSign.ActorSign_Electricity) > 0)
		{
			num |= 2;
		}
		if (p1._0024DNe(ActorSign.ActorSign_Light) > 0)
		{
			num |= 8;
		}
		if (p1._0024DNe(ActorSign.ActorSign_Shadow) > 0)
		{
			num |= 0x10;
		}
		if (p1._0024DNe(ActorSign.ActorSign_Dusk) > 0)
		{
			num |= 0x20;
		}
		return m_propertyToggles.CheckToggleSelect(num);
	}

	public bool MatchEvolution(SBSectHuanShouCrystalInstance p1)
	{
		if (m_evolutionToggles.m_toggleFlag == 0 || m_evolutionToggles.IsSelectAll())
		{
			return true;
		}
		int p2 = 1 << p1._0024wne();
		return m_evolutionToggles.CheckToggleSelect(p2);
	}

	public bool MatchEquip(SBSectHuanShouCrystalInstance p1)
	{
		if (m_equipToggles.m_toggleFlag == 0 || m_equipToggles.IsSelectAll())
		{
			return true;
		}
		int p2 = (HuanShouUtils.IsCrystalEquip(p1) ? 1 : 2);
		return m_equipToggles.CheckToggleSelect(p2);
	}

	public bool MatchLock(SBSectHuanShouCrystalInstance p1)
	{
		if (m_lockToggles.m_toggleFlag == 0 || m_lockToggles.IsSelectAll())
		{
			return true;
		}
		int p2 = (p1._0024aNe().IsLocked ? 1 : 2);
		return m_lockToggles.CheckToggleSelect(p2);
	}

	private void OnConfirmClick()
	{
		Show(p1: false);
		if (ActionOnCirform != null)
		{
			ActionOnCirform();
		}
	}

	private void OnResetClick()
	{
		m_resetToggles.ResetSelect(0);
		m_categoryToggles.ResetSelect(0);
		m_propertyToggles.ResetSelect(0);
		m_evolutionToggles.ResetSelect(0);
		m_equipToggles.ResetSelect(0);
		m_lockToggles.ResetSelect(0);
	}

	private void OnCloseClick()
	{
		Show(p1: false);
	}
}
