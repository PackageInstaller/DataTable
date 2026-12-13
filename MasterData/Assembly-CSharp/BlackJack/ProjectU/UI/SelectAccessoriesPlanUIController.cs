using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SelectAccessoriesPlanUIController : UIControllerBase
{
	public const int PlanCount = 3;

	public const int EquipTypeMaxNum = 4;

	private List<JewelryPlanInfo> m_planList;

	private GameObject[] m_planItemGroups;

	private Button[] m_selectButtons;

	private CommonUIStateController[] m_selectStateCtrls;

	private UIItemList<CommonItemIconUIController>[] m_planContentLists;

	private int m_planIndex = -1;

	[AutoBind("./Item_01/SkillGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_planItemGroup1;

	[AutoBind("./Item_01", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_selectButton1;

	[AutoBind("./Item_01", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl1;

	[AutoBind("./Item_02/SkillGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_planItemGroup2;

	[AutoBind("./Item_02", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_selectButton2;

	[AutoBind("./Item_02", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl2;

	[AutoBind("./Item_03/SkillGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_planItemGroup3;

	[AutoBind("./Item_03", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_selectButton3;

	[AutoBind("./Item_03", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl3;

	[AutoBind("./ApplyButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_applyButton;

	public event Action<JewelryPlanInfo> EventOnApplyPlan;

	public void UpdateView(List<JewelryPlanInfo> _1)
	{
		_1.Sort(new JewelryPlanSorter());
		m_planList = _1;
		for (int i = 0; i < 3; i++)
		{
			JewelryPlanInfo planByIndex = GetPlanByIndex(i);
			RefreshPlanContent(i, planByIndex);
			UpdateApplyButtonState(i, planByIndex);
		}
		OnSelectPlan(0);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_planItemGroups = new GameObject[3] { m_planItemGroup1, m_planItemGroup2, m_planItemGroup3 };
		m_selectButtons = new Button[3] { m_selectButton1, m_selectButton2, m_selectButton3 };
		m_selectStateCtrls = new CommonUIStateController[3] { m_selectStateCtrl1, m_selectStateCtrl2, m_selectStateCtrl3 };
		m_planContentLists = new UIItemList<CommonItemIconUIController>[3];
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
		for (int i = 0; i < 3; i++)
		{
			m_planContentLists[i] = new UIItemList<CommonItemIconUIController>();
			m_planContentLists[i].Create(m_planItemGroups[i], m_planItemGroups[i].transform, gameObject, 4);
			int planIndex = i;
			m_selectButtons[i].onClick.AddListener(() =>
			{
				OnSelectPlan(planIndex);
			});
		}
		m_applyButton.onClick.AddListener(OnApplyButtonClick);
	}

	private void OnApplyButtonClick()
	{
		JewelryPlanInfo planByIndex = GetPlanByIndex(m_planIndex);
		if (planByIndex == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JewelryPlanApplyNoticeTip3);
			return;
		}
		bool flag = true;
		int[] jewelryIds = planByIndex.m_jewelryIds;
		for (int i = 0; i < jewelryIds.Length; i++)
		{
			if (jewelryIds[i] != 0)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JewelryPlanApplyNoticeTip3);
		}
		else if (EventOnApplyPlan != null)
		{
			EventOnApplyPlan(planByIndex);
		}
	}

	private void OnSelectPlan(int _1)
	{
		m_planIndex = _1;
		for (int i = 0; i < m_selectStateCtrls.Length; i++)
		{
			m_selectStateCtrls[i].SetToUIStateExtra((i == _1) ? "Select" : "UnSelect");
		}
	}

	private void RefreshPlanContent(int _1, JewelryPlanInfo _1)
	{
		m_planContentLists[_1].ClearItem();
		if (_1 == null)
		{
			SpawnEmptyItems(_1);
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_planContentLists[_1].CreateItem();
			commonItemIconUIController.RegisterDefaultItemClick();
			int[] jewelryIds = _1.m_jewelryIds;
			if (jewelryIds[i] != 0)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(jewelryIds[i]);
				commonItemIconUIController.SetItemInfo(configDataItemInfo);
				commonItemIconUIController.SetEnableItemClick(_1: true);
			}
			else
			{
				commonItemIconUIController.SetNoItemInfo();
				commonItemIconUIController.SetEnableItemClick(_1: false);
			}
		}
	}

	private void SpawnEmptyItems(int _1)
	{
		for (int i = 0; i < 4; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_planContentLists[_1].CreateItem();
			commonItemIconUIController.RegisterDefaultItemClick();
			commonItemIconUIController.SetNoItemInfo();
			commonItemIconUIController.SetEnableItemClick(_1: false);
		}
	}

	private void UpdateApplyButtonState(int _1, JewelryPlanInfo _1)
	{
		m_selectStateCtrls[_1].SetToUIStateExtra("UnSelect");
	}

	private JewelryPlanInfo GetPlanByIndex(int _1)
	{
		if (m_planList == null)
		{
			return null;
		}
		foreach (JewelryPlanInfo plan in m_planList)
		{
			if (plan.m_index == _1)
			{
				return plan;
			}
		}
		return null;
	}
}
