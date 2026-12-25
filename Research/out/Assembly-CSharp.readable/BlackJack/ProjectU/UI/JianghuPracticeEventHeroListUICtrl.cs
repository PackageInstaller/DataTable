using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEventHeroListUICtrl : UIControllerBase
{
	private JianghuPracticeEditEventHeroGroupCtrl m_heroGroupCtrl;

	private List<int> m_allActors;

	private JianghuPracticeDataModel m_model;

	private ConfigDataCliqueChallengeEventInfo m_eventCfg;

	private IEnumerable<int> m_occupiedActors;

	private ESortType m_sortType;

	private List<JiangHuActorUIController> m_itemCtrlList = new List<JiangHuActorUIController>();

	[AutoBind("./HeroListScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_item;

	[AutoBind("./HeroListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	[AutoBind("./HeroListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./SortButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_sortButton;

	[AutoBind("./SortButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_sortText;

	public event Action<List<int>> actionAfterActorClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Init(OnActorItemInit);
		m_sortButton.onClick.AddListener(OnSortBtnClicked);
		Singleton<EventManager>.Instance._0024xob<int, bool>(EventID.JiangHuPracticeActorItemSlotClicked, OnActorItemClickInternal);
	}

	public void UnRegisterListener()
	{
		Singleton<EventManager>.Instance._0024Zob<int, bool>(EventID.JiangHuPracticeActorItemSlotClicked, OnActorItemClickInternal);
	}

	public void RefreshList(JianghuPracticeEditEventHeroGroupCtrl p1, JianghuPracticeDataModel p2, ConfigDataCliqueChallengeEventInfo p3, IEnumerable<int> p4)
	{
		m_heroGroupCtrl = p1;
		m_allActors = p2.ProvideAllSelectableActorsByType(p3.CliqueType);
		m_model = p2;
		m_eventCfg = p3;
		m_occupiedActors = p4;
		m_model.GetEventInfo(m_eventCfg.ID);
		List<int> curActorIdGroup = m_heroGroupCtrl.GetCurActorIdGroup();
		m_itemCtrlList.Clear();
		UpdateSort();
		m_pool.ReleaseAll();
		foreach (int allActor in m_allActors)
		{
			JiangHuActorUIController jiangHuActorUIController = m_pool.FetchComponent<JiangHuActorUIController>();
			jiangHuActorUIController.UpdateView(allActor);
			jiangHuActorUIController.SetActorDelegateState(curActorIdGroup.Contains(allActor));
			jiangHuActorUIController.SetActorOccupiedState(allActor, p4);
			m_itemCtrlList.Add(jiangHuActorUIController);
		}
		m_scrollRect.verticalNormalizedPosition = 1f;
	}

	private void UpdateSort()
	{
		HeroSortCriteria.funcOnCalcActorConditionFitCount += OnCalcActorConditionFit;
		HeroSortCriteria.funcOnCalcActorConditionFitWeight += OnCalcActorConditionFitWeight;
		switch (m_sortType)
		{
		case ESortType.Quality:
			m_sortText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_StarLv);
			m_allActors.Sort(HeroSortCriteria.OnSortByStarLevel);
			break;
		case ESortType.Condition:
			m_sortText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Delegate_ConditionFit);
			m_allActors.Sort(HeroSortCriteria.OnSortByCondition);
			break;
		}
		HeroSortCriteria.funcOnCalcActorConditionFitCount -= OnCalcActorConditionFit;
		HeroSortCriteria.funcOnCalcActorConditionFitWeight -= OnCalcActorConditionFitWeight;
	}

	private void OnSortBtnClicked()
	{
		m_sortType++;
		if (m_sortType >= ESortType.Max)
		{
			m_sortType = ESortType.Condition;
		}
		RefreshList(m_heroGroupCtrl, m_model, m_eventCfg, m_occupiedActors);
	}

	private void OnActorItemInit(GameObjectPool.PoolObjHolder p1)
	{
		JiangHuActorUIController jiangHuActorUIController = GameObjectUtility.AddControllerToGameObject<JiangHuActorUIController>(p1.obj);
		jiangHuActorUIController.actionOnClicked = (Action<int>)Delegate.Combine(jiangHuActorUIController.actionOnClicked, new Action<int>(OnActorItemClick));
		p1.AddComponent(jiangHuActorUIController);
	}

	private void OnActorItemClick(int p1)
	{
		foreach (JiangHuActorUIController itemCtrl in m_itemCtrlList)
		{
			if (itemCtrl.actorId == p1 && itemCtrl.isOccupied)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JianghuEventHeroOccupied);
				return;
			}
		}
		List<int> curActorIdGroup = m_heroGroupCtrl.GetCurActorIdGroup();
		OnActorItemClickInternal(p1, curActorIdGroup.Contains(p1));
	}

	private void OnActorItemClickInternal(int p1, bool p2)
	{
		if (!gameObject.activeInHierarchy || m_heroGroupCtrl == null)
		{
			return;
		}
		bool flag = false;
		List<JianghuStarNumUIController> allStarNums = m_heroGroupCtrl.GetAllStarNums();
		List<DelegateActorSlotUIController> allSlots = m_heroGroupCtrl.GetAllSlots();
		for (int i = 0; i < allSlots.Count; i++)
		{
			DelegateActorSlotUIController delegateActorSlotUIController = allSlots.get_Item(i);
			if (p2)
			{
				if (!delegateActorSlotUIController.isEmpty && p1 == delegateActorSlotUIController.actorId)
				{
					delegateActorSlotUIController.SetEmptyNormal();
					allStarNums.get_Item(i).SetActiveSafely(p2: false);
					flag = true;
					break;
				}
			}
			else if (delegateActorSlotUIController.isEmpty)
			{
				delegateActorSlotUIController.SetActorNormal(p1);
				allStarNums.get_Item(i).SetActiveSafely(p2: true);
				allStarNums.get_Item(i).SetStarNumber(p1);
				flag = true;
				break;
			}
		}
		m_heroGroupCtrl.UpdateLoadStatus(p1: true);
		if (flag)
		{
			UpdateSelectionState();
			if (actionAfterActorClick != null)
			{
				actionAfterActorClick(m_heroGroupCtrl.GetCurActorIdGroup());
			}
		}
		else if (m_heroGroupCtrl.IsDelegatedHeroNumMax())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JianghuEventReachedNumberLimit);
		}
	}

	private void UpdateSelectionState()
	{
		List<int> curActorIdGroup = m_heroGroupCtrl.GetCurActorIdGroup();
		foreach (JiangHuActorUIController itemCtrl in m_itemCtrlList)
		{
			if (!itemCtrl.isOccupied)
			{
				if (curActorIdGroup.Contains(itemCtrl.actorId))
				{
					itemCtrl.SetActorDelegateState(p1: true);
				}
				else
				{
					itemCtrl.SetActorDelegateState(p1: false);
				}
			}
		}
	}

	public int OnCalcActorConditionFit(int p1)
	{
		if (m_eventCfg == null)
		{
			return -1;
		}
		int num = 0;
		foreach (int completeCond in m_eventCfg.CompleteCondList)
		{
			ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventCompleteInfo(completeCond);
			bool flag = m_model.CheckEventCompletedConditions(completeCond, p1, out var _);
			num += (flag ? 1 : 0);
		}
		return num;
	}

	public int OnCalcActorConditionFitWeight(int p1)
	{
		if (m_eventCfg == null)
		{
			return -1;
		}
		int num = 0;
		int num2 = (int)Math.Pow(2.0, m_eventCfg.CompleteCondList.Count);
		foreach (int completeCond in m_eventCfg.CompleteCondList)
		{
			ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventCompleteInfo(completeCond);
			bool flag = m_model.CheckEventCompletedConditions(completeCond, p1, out var _);
			num += (flag ? num2 : 0);
			num2 /= 2;
		}
		return num;
	}
}
