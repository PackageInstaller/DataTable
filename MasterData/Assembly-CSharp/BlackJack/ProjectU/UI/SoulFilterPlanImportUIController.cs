using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulFilterPlanImportUIController : UIControllerBase
{
	private List<SoulFilterPlanInfo> m_allPlans;

	private int m_curSelectIdx;

	private SoulFilterPlanManagerDataUIController m_planDataCtrl;

	private SoulFilterPlanUIData m_editData = new SoulFilterPlanUIData();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/RightGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_hintBtn;

	[AutoBind("./Detail/RightGroup/MiddleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_importBtn;

	[AutoBind("./Detail/LeftGroup/ContentGroup/ToggleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggleAll;

	[AutoBind("./Detail/LeftGroup/ContentGroup/ViewShareView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_planItemPool;

	[AutoBind("./Detail/LeftGroup/ContentGroup/ViewShareView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_planScrollView;

	[AutoBind("./Detail/LeftGroup/ContentGroup/ViewShareView/PlanGroup", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_planItemPrefab;

	[AutoBind("./Detail/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightRootPrefab;

	[AutoBind("./Detail/LeftGroup/ContentGroup/HeadGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./Detail/LeftGroup/ContentGroup/HeadGroup/AvatarImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIcon;

	[AutoBind("./Detail/LeftGroup/ContentGroup/HeadGroup/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroFrameDummy;

	[AutoBind("./Detail/LeftGroup/ContentGroup/HeadGroup/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValue;

	[AutoBind("./Detail/LeftGroup/ContentGroup/HeadGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameValue;

	[AutoBind("./Detail/LeftGroup/ContentGroup/HeadGroup/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_nameTagDummy;

	[AutoBind("./Detail/LeftGroup/ContentGroup/HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_headBtn;

	public List<SoulFilterPlanInfo> SelectPlans { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_planItemPool.CreatePools();
		m_planItemPool.EventOnPoolObjectCreated += OnPlanItemPoolObjectCreate;
		m_planDataCtrl = GameObjectUtility.AddControllerToGameObject<SoulFilterPlanManagerDataUIController>(m_rightRootPrefab.gameObject);
		SelectPlans = new List<SoulFilterPlanInfo>();
		m_toggleAll.onValueChanged.AddListener((bool flag) =>
		{
			OnToggleAllStateChange(flag);
		});
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanelInfo(bool _1, List<SoulFilterPlanInfo> _1, PlayerSimpleInfo _1)
	{
		if (_1)
		{
			m_allPlans = _1;
			SelectPlans.Clear();
			m_curSelectIdx = ((_1 == null || _1.Count <= 0) ? (-1) : 0);
			m_toggleAll.isOn = false;
		}
		if (_1 != null)
		{
			UIUtility.SetPlayerHeadIcon(_1.HeadIcon, m_headIcon, m_rarityImage, m_heroFrameDummy);
			UIUtility.SetPlayerNameplate(m_nameTagDummy, _1.EquipTitle);
			m_nameValue.text = _1.Name;
			m_levelValue.text = _1.Level.ToString();
		}
		UpdateLeftScrollView(_1);
		UpdateRightFilterData();
	}

	private void UpdateLeftScrollView(bool _1)
	{
		int totalCount = ((m_allPlans != null) ? m_allPlans.Count : 0);
		m_planScrollView.totalCount = totalCount;
		if (_1)
		{
			m_planScrollView.RefillCells();
			m_planScrollView.normalizedPosition = Vector2.one;
			return;
		}
		Vector2 normalizedPosition = m_planScrollView.normalizedPosition;
		int num = ((m_planScrollView.StartItemIndex < m_planScrollView.totalCount) ? m_planScrollView.StartItemIndex : 0);
		m_planScrollView.RefillCells(num, _1: false);
		m_planScrollView.normalizedPosition = normalizedPosition;
	}

	private void OnPlanItemPoolObjectCreate(string _1, GameObject _1)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = GameObjectUtility.AddControllerToGameObject<SoulFilterPlanSimpleItemUIController>(_1);
		soulFilterPlanSimpleItemUIController.Init(soulFilterPlanSimpleItemUIController);
		soulFilterPlanSimpleItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(soulFilterPlanSimpleItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnPlanSimpleItemClick));
		soulFilterPlanSimpleItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(soulFilterPlanSimpleItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnPlanSimpleItemFill));
		soulFilterPlanSimpleItemUIController.EventOnToggleClick += OnPlanSimpleItemToggleClick;
	}

	private void OnPlanSimpleItemClick(UIControllerBase _1)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = _1 as SoulFilterPlanSimpleItemUIController;
		m_allPlans.get_Item(soulFilterPlanSimpleItemUIController.ItemIndex);
		m_curSelectIdx = soulFilterPlanSimpleItemUIController.ItemIndex;
		UpdatePlanSimpleItemSelectState(m_curSelectIdx);
		UpdateRightFilterData();
	}

	private void OnPlanSimpleItemToggleClick(bool _1, UIControllerBase _1)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = _1 as SoulFilterPlanSimpleItemUIController;
		SoulFilterPlanInfo item = m_allPlans.get_Item(soulFilterPlanSimpleItemUIController.ItemIndex);
		if (_1 && !SelectPlans.Contains(item))
		{
			SelectPlans.Add(item);
		}
		if (!_1 && SelectPlans.Contains(item))
		{
			SelectPlans.Remove(item);
		}
		soulFilterPlanSimpleItemUIController.UpdateToggleState(SelectPlans.Contains(item), _1: true);
	}

	private void OnPlanSimpleItemFill(UIControllerBase _1)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = _1 as SoulFilterPlanSimpleItemUIController;
		SoulFilterPlanInfo soulFilterPlanInfo = m_allPlans.get_Item(soulFilterPlanSimpleItemUIController.ItemIndex);
		soulFilterPlanSimpleItemUIController.UpdateView(soulFilterPlanInfo);
		soulFilterPlanSimpleItemUIController.UpdateMSelectState(soulFilterPlanSimpleItemUIController.ItemIndex == m_curSelectIdx);
		soulFilterPlanSimpleItemUIController.UpdateToggleState(SelectPlans.Contains(soulFilterPlanInfo), _1: true);
	}

	private void UpdatePlanSimpleItemSelectState(int _1)
	{
		int childCount = m_planScrollView.content.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			SoulFilterPlanSimpleItemUIController component = m_planScrollView.content.GetChild(i).GetComponent<SoulFilterPlanSimpleItemUIController>();
			component.UpdateMSelectState(component.ItemIndex == _1);
		}
	}

	private void UpdateRightFilterData()
	{
		if (m_curSelectIdx >= 0 && m_curSelectIdx < m_allPlans.Count)
		{
			SoulFilterPlanInfo soulFilterPlanInfo = m_allPlans.get_Item(m_curSelectIdx);
			m_editData.SetFilterValues(soulFilterPlanInfo.FilterInfos);
			m_editData.SetSoulTypeIds(soulFilterPlanInfo.NameIds);
		}
		m_planDataCtrl.UpdateView(m_editData, null, _1: false);
		m_planDataCtrl.SetAutoMaskInteractable(_1: false);
	}

	private void OnToggleAllStateChange(bool _1)
	{
		int num = ((m_allPlans != null) ? Enumerable.Count(m_allPlans) : 0);
		if ((_1 && SelectPlans.Count >= num) || (!_1 && SelectPlans.Count == 0))
		{
			return;
		}
		if (!_1)
		{
			SelectPlans.Clear();
		}
		else
		{
			SelectPlans.Clear();
			for (int i = 0; i < num; i++)
			{
				SelectPlans.Add(m_allPlans.get_Item(i));
			}
		}
		int childCount = m_planScrollView.content.transform.childCount;
		for (int j = 0; j < childCount; j++)
		{
			SoulFilterPlanSimpleItemUIController component = m_planScrollView.content.GetChild(j).GetComponent<SoulFilterPlanSimpleItemUIController>();
			component.UpdateToggleState(SelectPlans.Contains(m_allPlans.get_Item(component.ItemIndex)), _1: true);
		}
	}
}
