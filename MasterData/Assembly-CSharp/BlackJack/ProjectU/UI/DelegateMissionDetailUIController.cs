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
		m_reachGroup.SetActiveSafely(_1: false);
		m_pool.Init(OnItemInit);
		IntiCondition(m_conditionItem1, m_nessCondItemList);
		IntiCondition(m_conditionItem2, m_nessCondItemList);
		IntiCondition(m_conditionItem3, m_nessCondItemList);
		IntiCondition(m_bonusConditionItem1, m_addCondItemList);
		IntiCondition(m_bonusConditionItem2, m_addCondItemList);
		IntiCondition(m_bonusConditionItem3, m_addCondItemList);
	}

	private void IntiCondition(GameObject _1, List<DelegateMissionConditionItemUIController> _1)
	{
		_1.Add(GameObjectUtility.AddControllerToGameObject<DelegateMissionConditionItemUIController>(_1));
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		PrefabControllerCreater.CreateAllControllers(_1.obj);
		_1.CollectComponents();
		_1.GetComponent<CommonItemIconUIController>().RegisterDefaultItemClick();
	}

	public void UpdateView(int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		m_descText.text = ConfigDataUtils._0024kGb(configDataDelegateMissionInfo.DescStrKey);
		m_descScrollRect.verticalNormalizedPosition = 1f;
		UpdateConditionView(configDataDelegateMissionInfo, _1: false, null);
		DelegateUIUtility.RefreshItemPool(m_pool, configDataDelegateMissionInfo, null, _1: true);
		m_itemScrollRect.verticalNormalizedPosition = 1f;
		m_reachGroup.SetActive(value: false);
	}

	public void UpdateView(int _1, List<int> _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		m_descText.text = ConfigDataUtils._0024kGb(configDataDelegateMissionInfo.DescStrKey);
		m_descScrollRect.verticalNormalizedPosition = 1f;
		UpdateConditionView(configDataDelegateMissionInfo, _1: true, _1);
		DelegateUIUtility.RefreshItemPool(m_pool, configDataDelegateMissionInfo, _1, _1: true);
		m_itemScrollRect.verticalNormalizedPosition = 1f;
	}

	public void SetCompleteObjActive(bool _1)
	{
		m_reachGroup.SetActive(_1);
	}

	private void UpdateConditionView(ConfigDataDelegateMissionInfo _1, bool _1, IList<int> _1)
	{
		for (int i = 0; i < m_nessCondItemList.Count; i++)
		{
			DelegateMissionConditionItemUIController delegateMissionConditionItemUIController = m_nessCondItemList.get_Item(i);
			if (i < _1.AcceptCondList.Count)
			{
				delegateMissionConditionItemUIController.SetActiveSafely(_1: true);
				if (_1)
				{
					delegateMissionConditionItemUIController.UpdateProgressView(_1.AcceptCondList.get_Item(i), _1);
				}
				else
				{
					delegateMissionConditionItemUIController.UpdateTargetView(_1.AcceptCondList.get_Item(i));
				}
			}
			else
			{
				delegateMissionConditionItemUIController.SetActiveSafely(_1: false);
			}
		}
		List<DelegateAcceptCondInfo> list = new List<DelegateAcceptCondInfo>();
		list.AddRange(_1.BonusCond1);
		list.AddRange(_1.BonusCond2);
		list.AddRange(_1.BonusCond3);
		m_conditionGroup2.SetActiveSafely(list.Count > 0);
		for (int j = 0; j < m_addCondItemList.Count; j++)
		{
			DelegateMissionConditionItemUIController delegateMissionConditionItemUIController2 = m_addCondItemList.get_Item(j);
			if (j < list.Count)
			{
				delegateMissionConditionItemUIController2.SetActiveSafely(_1: true);
				if (_1)
				{
					delegateMissionConditionItemUIController2.UpdateProgressView(list.get_Item(j), _1);
				}
				else
				{
					delegateMissionConditionItemUIController2.UpdateTargetView(list.get_Item(j));
				}
			}
			else
			{
				delegateMissionConditionItemUIController2.SetActiveSafely(_1: false);
			}
		}
	}
}
