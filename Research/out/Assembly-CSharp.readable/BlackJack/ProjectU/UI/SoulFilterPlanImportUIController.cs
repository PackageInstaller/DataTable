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
		m_toggleAll.onValueChanged.AddListener((bool p1) =>
		{
			OnToggleAllStateChange(p1);
		});
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanelInfo(bool p1, List<SoulFilterPlanInfo> p2, PlayerSimpleInfo p3)
	{
		if (p1)
		{
			m_allPlans = p2;
			SelectPlans.Clear();
			m_curSelectIdx = ((p2 == null || p2.Count <= 0) ? (-1) : 0);
			m_toggleAll.isOn = false;
		}
		if (p3 != null)
		{
			UIUtility.SetPlayerHeadIcon(p3.HeadIcon, m_headIcon, m_rarityImage, m_heroFrameDummy);
			UIUtility.SetPlayerNameplate(m_nameTagDummy, p3.EquipTitle);
			m_nameValue.text = p3.Name;
			m_levelValue.text = p3.Level.ToString();
		}
		UpdateLeftScrollView(p1);
		UpdateRightFilterData();
	}

	private void UpdateLeftScrollView(bool p1)
	{
		int totalCount = ((m_allPlans != null) ? m_allPlans.Count : 0);
		m_planScrollView.totalCount = totalCount;
		if (p1)
		{
			m_planScrollView.RefillCells();
			m_planScrollView.normalizedPosition = Vector2.one;
			return;
		}
		Vector2 normalizedPosition = m_planScrollView.normalizedPosition;
		int p2 = ((m_planScrollView.StartItemIndex < m_planScrollView.totalCount) ? m_planScrollView.StartItemIndex : 0);
		m_planScrollView.RefillCells(p2, p2: false);
		m_planScrollView.normalizedPosition = normalizedPosition;
	}

	private void OnPlanItemPoolObjectCreate(string p1, GameObject p2)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = GameObjectUtility.AddControllerToGameObject<SoulFilterPlanSimpleItemUIController>(p2);
		soulFilterPlanSimpleItemUIController.Init(soulFilterPlanSimpleItemUIController);
		soulFilterPlanSimpleItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(soulFilterPlanSimpleItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnPlanSimpleItemClick));
		soulFilterPlanSimpleItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(soulFilterPlanSimpleItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnPlanSimpleItemFill));
		soulFilterPlanSimpleItemUIController.EventOnToggleClick += OnPlanSimpleItemToggleClick;
	}

	private void OnPlanSimpleItemClick(UIControllerBase p1)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = p1 as SoulFilterPlanSimpleItemUIController;
		m_allPlans.get_Item(soulFilterPlanSimpleItemUIController.ItemIndex);
		m_curSelectIdx = soulFilterPlanSimpleItemUIController.ItemIndex;
		UpdatePlanSimpleItemSelectState(m_curSelectIdx);
		UpdateRightFilterData();
	}

	private void OnPlanSimpleItemToggleClick(bool p1, UIControllerBase p2)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = p2 as SoulFilterPlanSimpleItemUIController;
		SoulFilterPlanInfo item = m_allPlans.get_Item(soulFilterPlanSimpleItemUIController.ItemIndex);
		if (p1 && !SelectPlans.Contains(item))
		{
			SelectPlans.Add(item);
		}
		if (!p1 && SelectPlans.Contains(item))
		{
			SelectPlans.Remove(item);
		}
		soulFilterPlanSimpleItemUIController.UpdateToggleState(SelectPlans.Contains(item), p2: true);
	}

	private void OnPlanSimpleItemFill(UIControllerBase p1)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = p1 as SoulFilterPlanSimpleItemUIController;
		SoulFilterPlanInfo soulFilterPlanInfo = m_allPlans.get_Item(soulFilterPlanSimpleItemUIController.ItemIndex);
		soulFilterPlanSimpleItemUIController.UpdateView(soulFilterPlanInfo);
		soulFilterPlanSimpleItemUIController.UpdateMSelectState(soulFilterPlanSimpleItemUIController.ItemIndex == m_curSelectIdx);
		soulFilterPlanSimpleItemUIController.UpdateToggleState(SelectPlans.Contains(soulFilterPlanInfo), p2: true);
	}

	private void UpdatePlanSimpleItemSelectState(int p1)
	{
		int childCount = m_planScrollView.content.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			SoulFilterPlanSimpleItemUIController component = m_planScrollView.content.GetChild(i).GetComponent<SoulFilterPlanSimpleItemUIController>();
			component.UpdateMSelectState(component.ItemIndex == p1);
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
		m_planDataCtrl.UpdateView(m_editData, null, p3: false);
		m_planDataCtrl.SetAutoMaskInteractable(p1: false);
	}

	private void OnToggleAllStateChange(bool p1)
	{
		int num = ((m_allPlans != null) ? Enumerable.Count(m_allPlans) : 0);
		if ((p1 && SelectPlans.Count >= num) || (!p1 && SelectPlans.Count == 0))
		{
			return;
		}
		if (!p1)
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
			component.UpdateToggleState(SelectPlans.Contains(m_allPlans.get_Item(component.ItemIndex)), p2: true);
		}
	}
}
