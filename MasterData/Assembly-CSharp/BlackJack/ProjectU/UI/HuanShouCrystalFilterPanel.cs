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
		m_resetToggles.Create(m_seasonResetRoot, 0, m_seasonResetRoot.childCount, false);
		m_categoryToggles.Create(m_categoryRoot, 0, m_categoryRoot.childCount, false);
		m_propertyToggles.Create(m_propertyRoot, 0, m_propertyRoot.childCount, false);
		m_evolutionToggles.Create(m_evolutionRoot, 0, m_evolutionRoot.childCount, false);
		m_equipToggles.Create(m_equipRoot, 0, m_equipRoot.childCount, false);
		m_lockToggles.Create(m_lockRoot, 0, m_lockRoot.childCount, false);
	}

	public static HuanShouCrystalFilterPanel CreatePanel(Transform _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_huanshouCrystalFilterPrefab), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<HuanShouCrystalFilterPanel>(gameObject);
	}

	public void Show(bool _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close");
		mIsShow = _1;
	}

	public void InitSortAndFilter(int _1, int _1, int _1, int _1, int _1)
	{
		m_seasonResetRoot.SetActiveSafely(_1: true);
		if (_1 >= 0)
		{
			m_resetToggles.ResetSelect(_1);
		}
		else
		{
			m_seasonResetRoot.SetActiveSafely(_1: false);
		}
		m_categoryRoot.SetActiveSafely(_1: true);
		if (_1 >= 0)
		{
			m_categoryToggles.ResetSelect(_1);
		}
		else
		{
			m_categoryRoot.SetActiveSafely(_1: false);
		}
		m_propertyRoot.SetActiveSafely(_1: true);
		if (_1 >= 0)
		{
			m_propertyToggles.ResetSelect(_1);
		}
		else
		{
			m_propertyRoot.SetActiveSafely(_1: false);
		}
		m_equipRoot.SetActiveSafely(_1: true);
		if (_1 >= 0)
		{
			m_equipToggles.ResetSelect(_1);
		}
		else
		{
			m_equipRoot.SetActiveSafely(_1: false);
		}
		m_lockRoot.SetActiveSafely(_1: true);
		if (_1 >= 0)
		{
			m_lockToggles.ResetSelect(_1);
		}
		else
		{
			m_lockRoot.SetActiveSafely(_1: false);
		}
	}

	public bool Match(SBSectHuanShouCrystalInstance _1)
	{
		if (MatchSeasonReset(_1) && MatchCategory(_1) && MatchProperty(_1) && MatchEvolution(_1) && MatchEquip(_1))
		{
			return MatchLock(_1);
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

	public bool MatchSeasonReset(SBSectHuanShouCrystalInstance _1)
	{
		if (m_resetToggles.m_toggleFlag == 0 || m_resetToggles.IsSelectAll())
		{
			return true;
		}
		int num = (_1._0024jme() ? 1 : 2);
		return m_resetToggles.CheckToggleSelect(num);
	}

	public bool MatchCategory(SBSectHuanShouCrystalInstance _1)
	{
		if (m_categoryToggles.m_toggleFlag == 0 || m_categoryToggles.IsSelectAll())
		{
			return true;
		}
		int num = 1 << (int)(_1._0024Fme().Type - 1);
		return m_categoryToggles.CheckToggleSelect(num);
	}

	public bool MatchProperty(SBSectHuanShouCrystalInstance _1)
	{
		if (m_propertyToggles.m_toggleFlag == 0 || m_propertyToggles.IsSelectAll())
		{
			return true;
		}
		int num = 0;
		if (_1._0024Ome(ActorSign.ActorSign_Fire) > 0)
		{
			num |= 1;
		}
		if (_1._0024Ome(ActorSign.ActorSign_Ice) > 0)
		{
			num |= 4;
		}
		if (_1._0024Ome(ActorSign.ActorSign_Electricity) > 0)
		{
			num |= 2;
		}
		if (_1._0024Ome(ActorSign.ActorSign_Light) > 0)
		{
			num |= 8;
		}
		if (_1._0024Ome(ActorSign.ActorSign_Shadow) > 0)
		{
			num |= 0x10;
		}
		if (_1._0024Ome(ActorSign.ActorSign_Dusk) > 0)
		{
			num |= 0x20;
		}
		return m_propertyToggles.CheckToggleSelect(num);
	}

	public bool MatchEvolution(SBSectHuanShouCrystalInstance _1)
	{
		if (m_evolutionToggles.m_toggleFlag == 0 || m_evolutionToggles.IsSelectAll())
		{
			return true;
		}
		int num = 1 << _1._0024hme();
		return m_evolutionToggles.CheckToggleSelect(num);
	}

	public bool MatchEquip(SBSectHuanShouCrystalInstance _1)
	{
		if (m_equipToggles.m_toggleFlag == 0 || m_equipToggles.IsSelectAll())
		{
			return true;
		}
		int num = (HuanShouUtils.IsCrystalEquip(_1) ? 1 : 2);
		return m_equipToggles.CheckToggleSelect(num);
	}

	public bool MatchLock(SBSectHuanShouCrystalInstance _1)
	{
		if (m_lockToggles.m_toggleFlag == 0 || m_lockToggles.IsSelectAll())
		{
			return true;
		}
		int num = (_1._0024lme().IsLocked ? 1 : 2);
		return m_lockToggles.CheckToggleSelect(num);
	}

	private void OnConfirmClick()
	{
		Show(_1: false);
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
		Show(_1: false);
	}
}
