using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateMissionDetailUIController : UIControllerBase
{
	[AutoBind("./ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_itemScrollRect;

	[AutoBind("./ItemListScrollView/Viewport/Content/InfoGroup/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_descScrollRect;

	[AutoBind("./ItemListScrollView/Viewport/Content/InfoGroup/DescScrollView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	[AutoBind("./ItemListScrollView/Viewport/Content/ConditionGroup/ReachGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_reachGroup;

	[AutoBind("./ItemListScrollView/Viewport/Content/ConditionGroup/ConditionGroup1/ConditionItem1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_conditionItem1;

	[AutoBind("./ItemListScrollView/Viewport/Content/ConditionGroup/ConditionGroup1/ConditionItem2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_conditionItem2;

	[AutoBind("./ItemListScrollView/Viewport/Content/ConditionGroup/ConditionGroup1/ConditionItem3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_conditionItem3;

	[AutoBind("./ItemListScrollView/Viewport/Content/ConditionGroup/ConditionGroup2/ConditionItem1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bonusConditionItem1;

	[AutoBind("./ItemListScrollView/Viewport/Content/ConditionGroup/ConditionGroup2/ConditionItem2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bonusConditionItem2;

	[AutoBind("./ItemListScrollView/Viewport/Content/ConditionGroup/ConditionGroup2/ConditionItem3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bonusConditionItem3;

	[AutoBind("./ItemListScrollView/Viewport/Content/RewardGroup/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	[AutoBind("./ItemListScrollView/Viewport/Content/ConditionGroup/ConditionGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_conditionGroup2;

	private List<DelegateMissionConditionItemUIController> m_nessCondItemList = new List<DelegateMissionConditionItemUIController>();

	private List<DelegateMissionConditionItemUIController> m_addCondItemList = new List<DelegateMissionConditionItemUIController>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_reachGroup.SetActiveSafely(p2: false);
		m_pool.Init(OnItemInit);
		IntiCondition(m_conditionItem1, m_nessCondItemList);
		IntiCondition(m_conditionItem2, m_nessCondItemList);
		IntiCondition(m_conditionItem3, m_nessCondItemList);
		IntiCondition(m_bonusConditionItem1, m_addCondItemList);
		IntiCondition(m_bonusConditionItem2, m_addCondItemList);
		IntiCondition(m_bonusConditionItem3, m_addCondItemList);
	}

	private void IntiCondition(GameObject p1, List<DelegateMissionConditionItemUIController> p2)
	{
		p2.Add(GameObjectUtility.AddControllerToGameObject<DelegateMissionConditionItemUIController>(p1));
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		PrefabControllerCreater.CreateAllControllers(p1.obj);
		p1.CollectComponents();
		p1.GetComponent<CommonItemIconUIController>().RegisterDefaultItemClick();
	}

	public void UpdateView(int p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		m_descText.text = ConfigDataUtils._0024Shb(configDataDelegateMissionInfo.DescStrKey);
		m_descScrollRect.verticalNormalizedPosition = 1f;
		UpdateConditionView(configDataDelegateMissionInfo, p2: false, null);
		DelegateUIUtility.RefreshItemPool(m_pool, configDataDelegateMissionInfo, null, p4: true);
		m_itemScrollRect.verticalNormalizedPosition = 1f;
		m_reachGroup.SetActive(value: false);
	}

	public void UpdateView(int p1, List<int> p2)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		m_descText.text = ConfigDataUtils._0024Shb(configDataDelegateMissionInfo.DescStrKey);
		m_descScrollRect.verticalNormalizedPosition = 1f;
		UpdateConditionView(configDataDelegateMissionInfo, p2: true, p2);
		DelegateUIUtility.RefreshItemPool(m_pool, configDataDelegateMissionInfo, p2, p4: true);
		m_itemScrollRect.verticalNormalizedPosition = 1f;
	}

	public void SetCompleteObjActive(bool p1)
	{
		m_reachGroup.SetActive(p1);
	}

	private void UpdateConditionView(ConfigDataDelegateMissionInfo p1, bool p2, IList<int> p3)
	{
		for (int i = 0; i < m_nessCondItemList.Count; i++)
		{
			DelegateMissionConditionItemUIController delegateMissionConditionItemUIController = m_nessCondItemList.get_Item(i);
			if (i < p1.AcceptCondList.Count)
			{
				delegateMissionConditionItemUIController.SetActiveSafely(p2: true);
				if (p2)
				{
					delegateMissionConditionItemUIController.UpdateProgressView(p1.AcceptCondList.get_Item(i), p3);
				}
				else
				{
					delegateMissionConditionItemUIController.UpdateTargetView(p1.AcceptCondList.get_Item(i));
				}
			}
			else
			{
				delegateMissionConditionItemUIController.SetActiveSafely(p2: false);
			}
		}
		List<DelegateAcceptCondInfo> list = new List<DelegateAcceptCondInfo>();
		list.AddRange(p1.BonusCond1);
		list.AddRange(p1.BonusCond2);
		list.AddRange(p1.BonusCond3);
		m_conditionGroup2.SetActiveSafely(list.Count > 0);
		for (int j = 0; j < m_addCondItemList.Count; j++)
		{
			DelegateMissionConditionItemUIController delegateMissionConditionItemUIController2 = m_addCondItemList.get_Item(j);
			if (j < list.Count)
			{
				delegateMissionConditionItemUIController2.SetActiveSafely(p2: true);
				if (p2)
				{
					delegateMissionConditionItemUIController2.UpdateProgressView(list.get_Item(j), p3);
				}
				else
				{
					delegateMissionConditionItemUIController2.UpdateTargetView(list.get_Item(j));
				}
			}
			else
			{
				delegateMissionConditionItemUIController2.SetActiveSafely(p2: false);
			}
		}
	}
}
