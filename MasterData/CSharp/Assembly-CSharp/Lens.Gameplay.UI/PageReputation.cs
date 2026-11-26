using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageReputation")]
public class PageReputation : Page, ICheckable, IEscSystem, IUISystem
{
	protected const string MODULE_CELL_REPUTATION_FORCE = "moduleCellReputationForce";

	protected const string MODULE_CELL_REPUTATION_REWARDS = "moduleCellReputationRewards";

	protected const string GO_TIP = "go_tip";

	protected const string LOCAL_POSITION_TIP = "localPosition_tip";

	protected const string LOCAL_POSITION_HANDLE = "localPosition_Handle";

	protected const string ON_CLICK_CLOSE = "onClickClose";

	protected const string ON_CLOSE_TIPS = "onCloseTips";

	protected const string ON_VALUE_CHANGE_MODULE_CELL_REPUTATION_FORCE = "onValueChange_moduleCellReputationForce";

	protected LTableViewBinderWrapTable m_moduleCellReputationForce;

	protected LTableViewBinderWrapTable m_moduleCellReputationRewards;

	protected GameObjectBinderWrapBool m_goTip;

	protected RectTransformBinderWrapVector3 m_localPositionTip;

	protected RectTransformBinderWrapVector3 m_localPositionHandle;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LButtonBinderWrap<UnityAction> m_onCloseTips;

	protected LTableViewBinderWrap<UnityAction<Vector2>> m_onValueChangeModuleCellReputationForce;

	private UnityAction<GameObject, int, bool, CellReputationForce> m_moduleCellReputationForce_CellReputationForce_action;

	private UnityAction<GameObject, int, bool, CellReputationRewards> m_moduleCellReputationRewards_CellReputationRewards_action;

	private TableComponent<CellReputationForce> m_moduleCellReputationForceCellReputationForceTable;

	private TableComponent<CellReputationRewards> m_moduleCellReputationRewardsCellReputationRewardsTable;

	protected const string TABLE_VIEW_FORCE = "tableViewForce";

	protected const string TABLE_VIEW_FORCE_REWARD = "tableViewForceReward";

	protected const string RECT_MODULE_HOME_LEVEL_INFO_TIP = "rect_moduleHomeLevelInfoTip";

	protected const string RECT_BOARD = "rect_Board";

	protected const string RECT_MODULE_TIP = "rect_module_tip";

	protected LTableView m_tableViewForce;

	protected LTableView m_tableViewForceReward;

	protected RectTransform m_rectModuleHomeLevelInfoTip;

	protected RectTransform m_rectBoard;

	protected RectTransform m_rectModuleTip;

	private int m_selectedForceId;

	private List<int> m_forceIdList;

	private List<TDReputationLevel> m_tdReputationLevelList;

	private ModuleHomeInfoTip m_moduleHomeInfoTip;

	private TimerComponent m_timer;

	private const string TIPS_AREA_NAME = "AreaTips";

	private void AddmoduleCellReputationForceAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellReputationForce")
		{
			CellReputationForce arg = m_moduleCellReputationForceCellReputationForceTable.Spawn(go, index);
			m_moduleCellReputationForce_CellReputationForce_action?.Invoke(go, index, isAn, arg);
		}
	}

	private void AddmoduleCellReputationRewardsAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellReputationRewards")
		{
			CellReputationRewards arg = m_moduleCellReputationRewardsCellReputationRewardsTable.Spawn(go, index);
			m_moduleCellReputationRewards_CellReputationRewards_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_tableViewForce = bind.GetComponent<LTableView>("tableViewForce");
		m_tableViewForceReward = bind.GetComponent<LTableView>("tableViewForceReward");
		m_rectModuleHomeLevelInfoTip = bind.GetComponent<RectTransform>("rect_moduleHomeLevelInfoTip");
		m_rectBoard = bind.GetComponent<RectTransform>("rect_Board");
		m_rectModuleTip = bind.GetComponent<RectTransform>("rect_module_tip");
		m_moduleCellReputationForce = new LTableViewBinderWrapTable("moduleCellReputationForce", bind);
		m_moduleCellReputationRewards = new LTableViewBinderWrapTable("moduleCellReputationRewards", bind);
		m_goTip = new GameObjectBinderWrapBool("go_tip", bind);
		m_localPositionTip = new RectTransformBinderWrapVector3("localPosition_tip", bind);
		m_localPositionHandle = new RectTransformBinderWrapVector3("localPosition_Handle", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClickClose", bind);
		m_onCloseTips = new LButtonBinderWrap<UnityAction>("onCloseTips", bind);
		m_onValueChangeModuleCellReputationForce = new LTableViewBinderWrap<UnityAction<Vector2>>("onValueChange_moduleCellReputationForce", bind);
		m_moduleCellReputationForceCellReputationForceTable = AddComponent<TableComponent<CellReputationForce>>();
		m_moduleCellReputationForce.SetOnAddAction(AddmoduleCellReputationForceAction);
		m_moduleCellReputationRewardsCellReputationRewardsTable = AddComponent<TableComponent<CellReputationRewards>>();
		m_moduleCellReputationRewards.SetOnAddAction(AddmoduleCellReputationRewardsAction);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_moduleCellReputationForce_CellReputationForce_action = OnCellReputationForceAdd;
		m_moduleCellReputationRewards_CellReputationRewards_action = OnCellReputationRewardsAdd;
		m_onClickClose.Add = OnClickClose;
		m_onCloseTips.Add = HideTips;
		m_onValueChangeModuleCellReputationForce.Add = OnValueChangeScrollList;
		m_moduleHomeInfoTip = AddModule<ModuleHomeInfoTip, GameObject>(this, m_rectModuleTip.gameObject);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InitData();
		RefreshForceScrollList();
		RefreshForceSelected();
		RefreshRewardsScrollList();
		m_timer.AddTimer("update", OnUpdate);
	}

	public bool Check(UIOptions options)
	{
		return true;
	}

	public void OnUpdate(float time)
	{
		if (Input.GetMouseButtonDown(0))
		{
			if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "AreaTips" } && m_goTip.Value)
			{
				UIPageAreaStateMachine.instance.Pop();
			}
			HideTips();
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer.ClearTimer();
	}

	private void InitData()
	{
		m_forceIdList = TDReputationLevelTable.GetTotalForceList();
		m_selectedForceId = ((m_forceIdList.Count > 0) ? m_forceIdList.get_Item(0) : (-1));
	}

	private void RefreshForceScrollList()
	{
		m_moduleCellReputationForce.Count = m_forceIdList.Count;
	}

	private void RefreshForceSelected()
	{
		foreach (CellReputationForce value in m_moduleCellReputationForceCellReputationForceTable.GetCells().Values)
		{
			bool selected = value.GetForceId() == m_selectedForceId;
			value.SetSelected(selected);
		}
	}

	private void RefreshRewardsScrollList()
	{
		m_tdReputationLevelList = TDReputationLevelTable.GetAllTplByForce(m_selectedForceId);
		m_moduleCellReputationRewards.Count = m_tdReputationLevelList.Count;
	}

	private void RefreshSelectedReward(int level, int rewardId)
	{
		foreach (CellReputationRewards value in m_moduleCellReputationRewardsCellReputationRewardsTable.GetCells().Values)
		{
			value.SetSelected(level, rewardId);
		}
	}

	private void UpdateLeftLine()
	{
		foreach (CellReputationForce value in m_moduleCellReputationForceCellReputationForceTable.GetCells().Values)
		{
			if (value.GetForceId() == m_selectedForceId)
			{
				Vector3 vector = m_rectBoard.transform.InverseTransformPoint(value.gameObject.transform.position);
				if (AppConfigManager.IsPcPlatformForUI)
				{
					m_localPositionHandle.Value = new Vector3(0f, vector.y + 25f, 0f);
				}
				else
				{
					m_localPositionHandle.Value = new Vector3(0f, vector.y + 10f, 0f);
				}
				return;
			}
		}
		m_localPositionHandle.Value = new Vector3(-10f, -2000f, 0f);
	}

	private void ShowTips(int id, int type, Vector3 pos)
	{
		if (bind != null)
		{
			m_goTip.Value = true;
			m_moduleHomeInfoTip.Reset();
			m_moduleHomeInfoTip.SetData(type, id);
			Vector3 value = m_rectBoard.transform.InverseTransformPoint(pos) + new Vector3(50f, 20f, 0f);
			float y = m_rectModuleHomeLevelInfoTip.sizeDelta.y;
			float x = m_rectModuleHomeLevelInfoTip.sizeDelta.x;
			float num = m_rectBoard.rect.height / 2f;
			if (value.y - y < 0f - num)
			{
				value.y = 0f - num + y;
			}
			float num2 = m_rectBoard.rect.width / 2f;
			if (value.x + y > num2)
			{
				value.x = num2 - x;
			}
			m_localPositionTip.Value = value;
		}
	}

	private void HideTips()
	{
		if (bind == null)
		{
			return;
		}
		m_goTip.Value = false;
		foreach (CellReputationRewards value in m_moduleCellReputationRewardsCellReputationRewardsTable.GetCells().Values)
		{
			value.ClearSelect();
		}
	}

	public void OnValueChangeScrollList(Vector2 value)
	{
		UpdateLeftLine();
	}

	private void OnCellReputationForceAdd(GameObject obj, int index, bool isAnimation, CellReputationForce cell)
	{
		if (index >= 0 && index < m_forceIdList.Count)
		{
			int num = m_forceIdList.get_Item(index);
			bool isSelected = m_selectedForceId == num;
			cell.SetData(num, isSelected, OnCellReputationForceCallback);
		}
	}

	private void OnCellReputationForceCallback(int forceId)
	{
		if (m_selectedForceId != forceId)
		{
			SetSelectedForceId(forceId);
		}
	}

	private void SetSelectedForceId(int forceId)
	{
		m_selectedForceId = forceId;
		HideTips();
		RefreshForceSelected();
		RefreshRewardsScrollList();
		UpdateLeftLine();
	}

	private void OnCellReputationRewardsAdd(GameObject obj, int index, bool isAnimation, CellReputationRewards cell)
	{
		if (index >= 0 && index < m_tdReputationLevelList.Count)
		{
			TDReputationLevel tdReputationLevel = m_tdReputationLevelList.get_Item(index);
			cell.SetData(tdReputationLevel, OnCellReputationRewardsCallback);
		}
	}

	private void OnCellReputationRewardsCallback(int level, int id, int type, Vector3 rectPos)
	{
		RefreshSelectedReward(level, id);
		ShowTips(id, type, rectPos);
	}

	private void OnClickClose()
	{
		ClosePage();
	}

	public void OnEsc()
	{
		ClosePage();
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}
}
