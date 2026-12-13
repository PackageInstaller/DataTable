using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SoulFilterPlanManagerDataUIController : UIControllerBase
{
	public Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>> EventOnWatchSoulGetApproach;

	private SoulFilterPlanFiltersUIController m_filterCtrl;

	private SoulItemListFilterController m_tonghunCtrl;

	private Transform m_tonghunFilterRoot;

	private SoulFilterPlanUIData m_planData;

	private GameObjectPool<CommonItemIconUIController> m_tonghunIconPool;

	public List<SoulItemInfo> m_nofilterbagItems = new List<SoulItemInfo>();

	[AutoBind("./TopGroup/EditScrollRect1/ViewPort/ToggleGroup/tonghun/ChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chooseBtn;

	[AutoBind("./TopGroup/EditScrollRect1/ViewPort/ToggleGroup/tonghun", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_tonghunIconRoot;

	[AutoBind("./TopGroup/EditScrollRect1/ViewPort/ToggleGroup/tonghun/All", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_tonghunAll;

	[AutoBind("./TopGroup/EditScrollRect1/ViewPort/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_filterRoot;

	[AutoBind("./StateGroup/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_discardState;

	[AutoBind("./StateGroup/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_discardBtn;

	[AutoBind("./StateGroup/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockState;

	[AutoBind("./StateGroup/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_lockBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_filterCtrl = GameObjectUtility.AddControllerToGameObject<SoulFilterPlanFiltersUIController>(m_filterRoot.gameObject);
		LayerLayoutDesc componentInParent = transform.GetComponentInParent<LayerLayoutDesc>();
		m_tonghunFilterRoot = ((null != componentInParent) ? componentInParent.transform : null);
		m_tonghunIconPool = new GameObjectPool<CommonItemIconUIController>();
		m_tonghunIconPool.Setup(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_tonghunIconRoot.gameObject);
		m_chooseBtn.onClick.AddListener(TonghunBtnClick);
		m_discardBtn.onClick.AddListener(DiscardBtnClick);
		m_lockBtn.onClick.AddListener(LockBtnClick);
	}

	public void UpdateView(SoulFilterPlanUIData _1, Transform _1 = null, bool _1 = true)
	{
		m_planData = _1;
		if (null != _1)
		{
			m_tonghunFilterRoot = _1;
		}
		SetInteractable(_1);
		m_filterCtrl.UpdateView(_1);
		UpdateAutoMask();
		UpdateTonghunIcons();
	}

	public void SetInteractable(bool _1)
	{
		m_chooseBtn.SetActiveSafely(_1);
		m_discardBtn.interactable = _1;
		m_lockBtn.interactable = _1;
		m_filterCtrl.SetInteractable(_1);
	}

	public void SetAutoMaskInteractable(bool _1)
	{
		m_discardBtn.interactable = _1;
		m_lockBtn.interactable = _1;
	}

	public void CloseTongHunCtrl()
	{
		if (null != m_tonghunCtrl && m_tonghunCtrl.mbShow)
		{
			m_tonghunCtrl.Close(_1: true);
		}
	}

	public void RefreshTongHunCtrlContent()
	{
		if (null != m_tonghunCtrl && m_tonghunCtrl.mbShow)
		{
			RefreshTongHunTotalItems();
			m_tonghunCtrl.RefreshContent(m_nofilterbagItems);
		}
	}

	private void TonghunBtnClick()
	{
		if (null == m_tonghunCtrl && null != m_tonghunFilterRoot)
		{
			m_tonghunCtrl = SoulItemListFilterController.CreateCtrl(m_tonghunFilterRoot);
			m_tonghunCtrl.OnClose = OnTongHunClose;
			m_tonghunCtrl.OnWatch = OnFilterItemWatch;
			m_tonghunCtrl.IsShowAll = true;
			m_tonghunCtrl.IsItemCount0Clickable = true;
		}
		if (!(null == m_tonghunCtrl) && RefreshTongHunTotalItems())
		{
			m_tonghunCtrl.Show(null, m_nofilterbagItems, m_planData.SoulTypeIds);
		}
	}

	private bool RefreshTongHunTotalItems()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		IEnumerable<SoulItemInfo> enumerable = projectUPlayerContext.GamePlayer._0024Rtd<SoulItemInfo>(ItemType.ItemType_Soul);
		m_nofilterbagItems.Clear();
		foreach (SoulItemInfo item in enumerable)
		{
			if (item.ItemConfig != null && item.Config != null)
			{
				m_nofilterbagItems.Add(item);
			}
		}
		return true;
	}

	private void OnTongHunClose(bool _1)
	{
		if (m_planData != null)
		{
			m_planData.SetSoulTypeIds(m_tonghunCtrl.GetSelectIds());
		}
		UpdateTonghunIcons();
	}

	private void OnFilterItemWatch(ConfigDataSoulSuitInfo _1, List<SoulItemInfo> _1)
	{
		if (EventOnWatchSoulGetApproach != null)
		{
			EventOnWatchSoulGetApproach(_1, _1);
		}
	}

	private void UpdateTonghunIcons()
	{
		m_tonghunIconPool.Deactive();
		int num = ((m_planData != null && m_planData.SoulTypeIds != null) ? m_planData.SoulTypeIds.Count : 0);
		m_tonghunAll.SetActiveSafely(num == 0);
		for (int i = 0; i < num; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_tonghunIconPool.Allocate(out var _);
			int num2 = m_planData.SoulTypeIds.get_Item(i);
			commonItemIconUIController.SetItemInfo(ItemType.ItemType_Soul, 0, "", _1: false);
			commonItemIconUIController.SetSoulLevelGroup(_1: false);
			ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(num2);
			commonItemIconUIController.m_iconSoulImage.sprite = ((configDataSoulSuitInfo != null) ? AssetUtility.GetSprite(configDataSoulSuitInfo.SmallIcon) : commonItemIconUIController.m_iconSoulImage.sprite);
		}
	}

	private void DiscardBtnClick()
	{
		ChangeAutoMask(1);
	}

	private void LockBtnClick()
	{
		ChangeAutoMask(2);
	}

	private void ChangeAutoMask(byte _1)
	{
		if (m_planData != null)
		{
			bool flag = m_planData.DicFilterValues.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_AutoMark);
			bool flag2 = m_planData.DicFilterValues.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_AutoMark, _1);
			if (flag & flag2)
			{
				m_planData.RemoveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_AutoMark, _1);
			}
			else
			{
				m_planData.SetFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_AutoMark, _1);
			}
			UpdateAutoMask();
		}
	}

	private void UpdateAutoMask()
	{
		if (m_planData != null)
		{
			bool flag = m_planData.DicFilterValues.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_AutoMark);
			bool flag2 = m_planData.DicFilterValues.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_AutoMark, 1);
			m_discardState.SetToUIStateExtra((flag & flag2) ? "Lock" : "Unlock");
			m_lockState.SetToUIStateExtra((flag && !flag2) ? "Lock" : "Unlock");
		}
	}
}
