using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateMissionListUIController : UIControllerBase
{
	public Action<int> actionOnMissionSelectionChanged;

	public Action actionOnHandleConfirmBtnClick;

	private List<int> m_missionIdList = new List<int>();

	private List<int> m_acceptableMissionIdList = new List<int>();

	private List<DelegateMissionItemUIController> m_missionItemCtrlList = new List<DelegateMissionItemUIController>();

	private DelegateMissionItemUIController m_selectedMissionItemCtrl;

	[AutoBind("./DelegationListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./DelegationListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	[AutoBind("./ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_confirmBtn;

	[AutoBind("./EmptyGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_emptyObj;

	[AutoBind("./PrestigeGroup/RelationGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_relationImg;

	[AutoBind("./PrestigeGroup/RelationGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_relationTxt;

	[AutoBind("./PrestigeGroup/ReputationGroup/ReputationValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_curPrestigeText;

	[AutoBind("./PrestigeGroup/ReputationGroup/ReputationDenominatorText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_maxPrestigeText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Init(OnMissionItemInit, OnMissionItemFetch, null);
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClicked);
	}

	private void OnMissionItemInit(GameObjectPool.PoolObjHolder _1)
	{
		DelegateMissionItemUIController delegateMissionItemUIController = GameObjectUtility.AddControllerToGameObject<DelegateMissionItemUIController>(_1.obj);
		delegateMissionItemUIController.actionOnHandleClick = OnHandleMissionItemClick;
		_1.AddComponent(delegateMissionItemUIController);
	}

	private void OnMissionItemFetch(GameObjectPool.PoolObjHolder _1)
	{
		_1.GetComponent<DelegateMissionItemUIController>().SetSelect(_1: false);
	}

	private void OnConfirmBtnClicked()
	{
		if (actionOnHandleConfirmBtnClick != null)
		{
			actionOnHandleConfirmBtnClick();
		}
		if (m_selectedMissionItemCtrl != null)
		{
			m_selectedMissionItemCtrl.EraseRedPoint();
		}
	}

	private void OnHandleMissionItemClick(DelegateMissionItemUIController _1)
	{
		Select(_1);
	}

	public void UpdateView(DelegateDistrictInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_curPrestigeText.text = _1.prestigeValue.ToString();
		int num = ((_1.prestigeInfo != null) ? _1.prestigeInfo.MaxValue : 0);
		m_maxPrestigeText.text = num.ToString();
		if (_1.prestigeInfo != null)
		{
			m_relationImg.enabled = true;
			m_relationTxt.enabled = true;
			m_relationTxt.text = _1.prestigeInfo.Name;
			float r = (float)_1.prestigeInfo.ColorR / 255f;
			float g = (float)_1.prestigeInfo.ColorG / 255f;
			float b = (float)_1.prestigeInfo.ColorB / 255f;
			Color color = new Color(r, g, b);
			m_relationImg.color = color;
			m_relationTxt.color = color;
		}
		else
		{
			m_relationImg.enabled = false;
			m_relationTxt.enabled = false;
		}
		m_missionItemCtrlList.Clear();
		m_pool.ReleaseAll();
		RefreshMissionList(_1.missionList);
		m_emptyObj.SetActiveSafely(m_missionIdList.Count == 0);
		m_confirmBtn.SetActiveSafely(m_missionIdList.Count > 0);
		foreach (int missionId in m_missionIdList)
		{
			DelegateMissionItemUIController delegateMissionItemUIController = m_pool.FetchComponent<DelegateMissionItemUIController>();
			bool flag = m_acceptableMissionIdList.Contains(missionId);
			delegateMissionItemUIController.UpdateView(missionId, flag);
			m_missionItemCtrlList.Add(delegateMissionItemUIController);
		}
		int num2 = -1;
		if (m_selectedMissionItemCtrl != null)
		{
			num2 = m_missionItemCtrlList.IndexOf(m_selectedMissionItemCtrl);
			m_selectedMissionItemCtrl = null;
		}
		if (num2 < 0)
		{
			num2 = 0;
		}
		Select((num2 >= 0 && num2 < m_missionItemCtrlList.Count) ? m_missionItemCtrlList.get_Item(num2) : null);
		m_scrollRect.verticalNormalizedPosition = 1f;
	}

	private void Select(DelegateMissionItemUIController _1)
	{
		if (m_selectedMissionItemCtrl != null)
		{
			m_selectedMissionItemCtrl.EraseRedPoint();
			m_selectedMissionItemCtrl.SetSelect(_1: false);
		}
		m_selectedMissionItemCtrl = _1;
		if (m_selectedMissionItemCtrl != null)
		{
			m_selectedMissionItemCtrl.EraseRedPoint();
			m_selectedMissionItemCtrl.SetSelect(_1: true);
			m_confirmBtn.SetActiveSafely(m_acceptableMissionIdList.Contains(m_selectedMissionItemCtrl.missionId));
		}
		else
		{
			m_confirmBtn.SetActiveSafely(_1: false);
		}
		if (actionOnMissionSelectionChanged != null)
		{
			actionOnMissionSelectionChanged((_1 != null) ? _1.missionId : 0);
		}
	}

	public bool SelectMission(int _1)
	{
		for (int i = 0; i < m_missionItemCtrlList.Count; i++)
		{
			if (m_missionItemCtrlList.get_Item(i).missionId == _1)
			{
				Select(m_missionItemCtrlList.get_Item(i));
				return true;
			}
		}
		return false;
	}

	private void RefreshMissionList(List<ConfigDataDelegateMissionInfo> _1)
	{
		m_missionIdList.Clear();
		m_acceptableMissionIdList.Clear();
		foreach (ConfigDataDelegateMissionInfo item in _1)
		{
			int iD = item.ID;
			if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MountainRiverMission, iD, false))
			{
				bool flag = GameStaticVar.gamePlayer._0024nKD(iD, out var _);
				if (flag && !m_acceptableMissionIdList.Contains(iD))
				{
					m_acceptableMissionIdList.Add(iD);
				}
				bool flag2 = GameStaticVar.gamePlayer._0024GKD(iD) != null;
				bool flag3 = GameStaticVar.gamePlayer._0024qKD(iD) != null;
				bool flag4 = GameStaticVar.gamePlayer._0024JKD(iD);
				bool flag5 = GameStaticVar.gamePlayer._0024KKD(iD) | flag2 | flag4 | flag3;
				if ((flag || (!flag5 && DelegateUIUtility.CheckMissionAlwaysShow(item))) && !m_missionIdList.Contains(iD))
				{
					m_missionIdList.Add(item.ID);
				}
			}
		}
		m_missionIdList.Sort(OnMissionInfoSort);
	}

	private int OnMissionInfoSort(int _1, int _1)
	{
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			bool flag = Singleton<GuideManager>.Instance.NeedSortActorId(_1);
			bool flag2 = Singleton<GuideManager>.Instance.NeedSortActorId(_1);
			if (flag != flag2)
			{
				return flag2.CompareTo(flag);
			}
		}
		int num = m_acceptableMissionIdList.Contains(_1).CompareTo(m_acceptableMissionIdList.Contains(_1));
		if (num != 0)
		{
			return num;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		num = GetMissionPriorityByCategory(configDataDelegateMissionInfo) - GetMissionPriorityByCategory(configDataDelegateMissionInfo2);
		if (num != 0)
		{
			return num;
		}
		num = ((configDataDelegateMissionInfo != null && configDataDelegateMissionInfo2 != null) ? (configDataDelegateMissionInfo.SortID - configDataDelegateMissionInfo2.SortID) : 0);
		if (num != 0)
		{
			return num;
		}
		return _1 - _1;
	}

	private int GetMissionPriorityByCategory(ConfigDataDelegateMissionInfo _1)
	{
		if (DelegateUIUtility.IsMissionDaily(_1))
		{
			return 1;
		}
		if (DelegateUIUtility.IsMissionLimitDaily(_1))
		{
			return 2;
		}
		if (DelegateUIUtility.IsMissionAssist(_1))
		{
			return 3;
		}
		if (DelegateUIUtility.IsMissionUnique(_1))
		{
			return 4;
		}
		return 5;
	}
}
