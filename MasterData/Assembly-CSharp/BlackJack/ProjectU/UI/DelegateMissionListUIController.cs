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

	private void OnMissionItemInit(GameObjectPool.PoolObjHolder p1)
	{
		DelegateMissionItemUIController delegateMissionItemUIController = GameObjectUtility.AddControllerToGameObject<DelegateMissionItemUIController>(p1.obj);
		delegateMissionItemUIController.actionOnHandleClick = OnHandleMissionItemClick;
		p1.AddComponent(delegateMissionItemUIController);
	}

	private void OnMissionItemFetch(GameObjectPool.PoolObjHolder p1)
	{
		p1.GetComponent<DelegateMissionItemUIController>().SetSelect(p1: false);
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

	private void OnHandleMissionItemClick(DelegateMissionItemUIController p1)
	{
		Select(p1);
	}

	public void UpdateView(DelegateDistrictInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		m_curPrestigeText.text = p1.prestigeValue.ToString();
		int num = ((p1.prestigeInfo != null) ? p1.prestigeInfo.MaxValue : 0);
		m_maxPrestigeText.text = num.ToString();
		if (p1.prestigeInfo != null)
		{
			m_relationImg.enabled = true;
			m_relationTxt.enabled = true;
			m_relationTxt.text = p1.prestigeInfo.Name;
			float r = (float)p1.prestigeInfo.ColorR / 255f;
			float g = (float)p1.prestigeInfo.ColorG / 255f;
			float b = (float)p1.prestigeInfo.ColorB / 255f;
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
		RefreshMissionList(p1.missionList);
		m_emptyObj.SetActiveSafely(m_missionIdList.Count == 0);
		m_confirmBtn.SetActiveSafely(m_missionIdList.Count > 0);
		foreach (int missionId in m_missionIdList)
		{
			DelegateMissionItemUIController delegateMissionItemUIController = m_pool.FetchComponent<DelegateMissionItemUIController>();
			bool p2 = m_acceptableMissionIdList.Contains(missionId);
			delegateMissionItemUIController.UpdateView(missionId, p2);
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

	private void Select(DelegateMissionItemUIController p1)
	{
		if (m_selectedMissionItemCtrl != null)
		{
			m_selectedMissionItemCtrl.EraseRedPoint();
			m_selectedMissionItemCtrl.SetSelect(p1: false);
		}
		m_selectedMissionItemCtrl = p1;
		if (m_selectedMissionItemCtrl != null)
		{
			m_selectedMissionItemCtrl.EraseRedPoint();
			m_selectedMissionItemCtrl.SetSelect(p1: true);
			m_confirmBtn.SetActiveSafely(m_acceptableMissionIdList.Contains(m_selectedMissionItemCtrl.missionId));
		}
		else
		{
			m_confirmBtn.SetActiveSafely(p2: false);
		}
		if (actionOnMissionSelectionChanged != null)
		{
			actionOnMissionSelectionChanged((p1 != null) ? p1.missionId : 0);
		}
	}

	public bool SelectMission(int p1)
	{
		for (int i = 0; i < m_missionItemCtrlList.Count; i++)
		{
			if (m_missionItemCtrlList.get_Item(i).missionId == p1)
			{
				Select(m_missionItemCtrlList.get_Item(i));
				return true;
			}
		}
		return false;
	}

	private void RefreshMissionList(List<ConfigDataDelegateMissionInfo> p1)
	{
		m_missionIdList.Clear();
		m_acceptableMissionIdList.Clear();
		foreach (ConfigDataDelegateMissionInfo item in p1)
		{
			int iD = item.ID;
			if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MountainRiverMission, iD, p3: false))
			{
				bool flag = GameStaticVar.gamePlayer._0024frD(iD, out var _);
				if (flag && !m_acceptableMissionIdList.Contains(iD))
				{
					m_acceptableMissionIdList.Add(iD);
				}
				bool flag2 = GameStaticVar.gamePlayer._0024YQD(iD) != null;
				bool flag3 = GameStaticVar.gamePlayer._0024irD(iD) != null;
				bool flag4 = GameStaticVar.gamePlayer._0024BrD(iD);
				bool flag5 = GameStaticVar.gamePlayer._0024CrD(iD) | flag2 | flag4 | flag3;
				if ((flag || (!flag5 && DelegateUIUtility.CheckMissionAlwaysShow(item))) && !m_missionIdList.Contains(iD))
				{
					m_missionIdList.Add(item.ID);
				}
			}
		}
		m_missionIdList.Sort(OnMissionInfoSort);
	}

	private int OnMissionInfoSort(int p1, int p2)
	{
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			bool flag = Singleton<GuideManager>.Instance.NeedSortActorId(p1);
			bool flag2 = Singleton<GuideManager>.Instance.NeedSortActorId(p2);
			if (flag != flag2)
			{
				return flag2.CompareTo(flag);
			}
		}
		int num = m_acceptableMissionIdList.Contains(p2).CompareTo(m_acceptableMissionIdList.Contains(p1));
		if (num != 0)
		{
			return num;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p2);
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
		return p1 - p2;
	}

	private int GetMissionPriorityByCategory(ConfigDataDelegateMissionInfo p1)
	{
		if (DelegateUIUtility.IsMissionDaily(p1))
		{
			return 1;
		}
		if (DelegateUIUtility.IsMissionLimitDaily(p1))
		{
			return 2;
		}
		if (DelegateUIUtility.IsMissionAssist(p1))
		{
			return 3;
		}
		if (DelegateUIUtility.IsMissionUnique(p1))
		{
			return 4;
		}
		return 5;
	}
}
