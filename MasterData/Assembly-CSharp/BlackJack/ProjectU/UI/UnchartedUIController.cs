using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnchartedUIController : UIControllerBase
{
	public Action<SecretsTopType, bool> actionOnTabSelected;

	public Action actionOnReturnBtnClicked;

	public Action actionOnShopBtnClicked;

	public Action actionOnTeamBtnClicked;

	public Action actionOnEntrustBtnClicked;

	public Action<int, ItemType> actionOnPastActivityCurrencyItemClick;

	public Func<SecretsTopType, bool> funcOnCheckTopActive;

	public Func<SecretsTopType, bool> funcOnCheckTopRedMark;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Margin/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_toggleGroupRoot;

	[AutoBind("./Margin/ToggleGroup/DaliyToggle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dailyTabObj;

	[AutoBind("./Margin/ToggleGroup/MeridianToggle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_meridianTabObj;

	[AutoBind("./Margin/ToggleGroup/PreviousReviewToggle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_pastActicityTabObj;

	[AutoBind("./Margin/ToggleGroup/NiLvZhiJingToggle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_niLvZhiJing;

	[AutoBind("./StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_shopBtn;

	[AutoBind("./ButtonGroup/CreateTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_teamBtn;

	[AutoBind("./ButtonGroup/EntrustButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_entrustBtn;

	[AutoBind("./ButtonGroup/EntrustButton/Root/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_entrustBtnRedMark;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./PlayerCurrencyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_currencyStateCtrl;

	private SecretsTopType m_curSelectedType;

	private Dictionary<int, UnchartedTabUIController> m_tabCtrlMap = new Dictionary<int, UnchartedTabUIController>();

	private CommonCurrencyItemsUIController m_currencyCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitTabCtrl(m_dailyTabObj, SecretsTopType.SecretsTopType_Daily);
		InitTabCtrl(m_meridianTabObj, SecretsTopType.SecretsTopType_DailyLimit);
		InitTabCtrl(m_pastActicityTabObj, SecretsTopType.SecretsTopType_Past);
		InitTabCtrl(m_niLvZhiJing, SecretsTopType.SecretsTopType_Special);
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_shopBtn.onClick.AddListener(OnShopBtnClicked);
		m_teamBtn.onClick.AddListener(OnTeamBtnClicked);
		m_entrustBtn.onClick.AddListener(OnEntrustBtnClicked);
		List<int> pastActivityUnlockItemIdList = OperateActivityUIUtil.GetPastActivityUnlockItemIdList();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_currencyStateCtrl.gameObject);
		m_currencyCtrl.Init(Mathf.Max(1, pastActivityUnlockItemIdList.Count), pastActivityUnlockItemIdList, _1: true);
		m_currencyCtrl.RegisterItemClick(OnPastActivityCurrencyItemClick);
		m_currencyStateCtrl.SetToUIStateExtra("Hide");
	}

	private void InitTabCtrl(GameObject _1, SecretsTopType _1)
	{
		UnchartedTabUIController unchartedTabUIController = GameObjectUtility.AddControllerToGameObject<UnchartedTabUIController>(_1);
		unchartedTabUIController.SetState(false, true);
		unchartedTabUIController.actionOnSelect = OnTabItemSelected;
		m_tabCtrlMap.Add((int)_1, unchartedTabUIController);
	}

	private void OnReturnBtnClicked()
	{
		if (actionOnReturnBtnClicked != null)
		{
			actionOnReturnBtnClicked();
		}
	}

	private void OnShopBtnClicked()
	{
		if (actionOnShopBtnClicked != null)
		{
			actionOnShopBtnClicked();
		}
	}

	private void OnTeamBtnClicked()
	{
		if (actionOnTeamBtnClicked != null)
		{
			actionOnTeamBtnClicked();
		}
	}

	private void OnEntrustBtnClicked()
	{
		if (actionOnEntrustBtnClicked != null)
		{
			actionOnEntrustBtnClicked();
		}
	}

	private void OnTabItemSelected(UnchartedTabUIController _1)
	{
		foreach (KeyValuePair<int, UnchartedTabUIController> item in m_tabCtrlMap)
		{
			if (item.Value == _1)
			{
				Select((SecretsTopType)item.Key, false, false);
				break;
			}
		}
	}

	private void OnPastActivityCurrencyItemClick(int _1, ItemType _1)
	{
		if (actionOnPastActivityCurrencyItemClick != null)
		{
			actionOnPastActivityCurrencyItemClick(_1, _1);
		}
	}

	private void SetTabState(SecretsTopType _1, bool _1)
	{
		if (m_tabCtrlMap.TryGetValue((int)_1, out var value))
		{
			value.SetState(_1);
		}
		if (_1 == SecretsTopType.SecretsTopType_Past)
		{
			if (_1)
			{
				m_currencyCtrl.RefreshItems(OperateActivityUIUtil.GetPastActivityUnlockItemIdList(), true, false);
				m_currencyStateCtrl.SetToUIStateExtra("Show");
			}
			else
			{
				m_currencyStateCtrl.SetToUIStateExtra("Hide");
			}
		}
	}

	public void Select(SecretsTopType _1, bool _1, bool _1)
	{
		if (_1 || m_curSelectedType != _1)
		{
			SetTabState(m_curSelectedType, _1: false);
			m_curSelectedType = _1;
			SetTabState(m_curSelectedType, _1: true);
			if (actionOnTabSelected != null)
			{
				actionOnTabSelected(m_curSelectedType, _1);
			}
		}
	}

	public void RefreshTabs(bool _1)
	{
		bool flag = false;
		int num = 0;
		foreach (KeyValuePair<int, UnchartedTabUIController> item in m_tabCtrlMap)
		{
			if (funcOnCheckTopActive((SecretsTopType)item.Key))
			{
				num++;
				item.Value.SetActiveSafely(_1: true);
				continue;
			}
			if (item.Key == (int)m_curSelectedType)
			{
				flag = true;
			}
			item.Value.SetActiveSafely(_1: false);
		}
		if (flag)
		{
			Select(SecretsTopType.SecretsTopType_Daily, _1: false, _1);
		}
		m_toggleGroupRoot.SetActiveSafely(num > 1);
		bool oldWorldClassicOpen = OldWorldClassicUtil.OldWorldClassicOpen;
		m_entrustBtn.SetActiveSafely(!oldWorldClassicOpen);
		m_teamBtn.SetActiveSafely(!oldWorldClassicOpen);
	}

	public void UpdateRedMark()
	{
		m_entrustBtnRedMark.SetActiveSafely(UnchartedUIUtility.NeedShowEntrustRedMark());
		foreach (KeyValuePair<int, UnchartedTabUIController> item in m_tabCtrlMap)
		{
			bool flag = funcOnCheckTopRedMark != null && funcOnCheckTopRedMark((SecretsTopType)item.Key);
			item.Value.UpdateRedMark(flag);
		}
	}

	public void PlayShowAnim()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}
}
