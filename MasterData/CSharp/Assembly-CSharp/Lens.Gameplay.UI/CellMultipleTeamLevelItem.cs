using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellMultipleTeamLevelItem : UIModule
{
	private const string TEXT_NAME = "text_name";

	private const string ON_CLICK_CHANGE = "on_click_change";

	private const string ACTIVE_REWARD_TABLE = "active_reward_table";

	private const string ACTIVE_DIFF_LIST = "active_diff_list";

	private LTextMeshProUGUIBinderWrap<string> m_textName;

	private LButtonBinderWrap<UnityAction> m_onClickChange;

	private GameObjectBinderWrapBool m_activeRewardTable;

	private GameObjectBinderWrapBool m_activeDiffList;

	private const string BTN_GAMEPAD_SUBMIT = "btn_gamepad_submit";

	private const string TABLE_REWARD = "table_reward";

	private const string LIST_DIFF = "list_diff";

	private LButton m_btnGamepadSubmit;

	private LTableView m_tableReward;

	private LList m_listDiff;

	private CellMultipleTeamLevelItemParam m_param;

	private TableComponent<CellIconBag> m_rewardTable;

	private int m_totalRewardCount;

	private int m_rangeRewardCount;

	private int m_rewardCount;

	private CellMultipleTeamDiffItemParam m_curDiffParam;

	private TableComponent<CellMultipleTeamDiffItem> m_diffTable;

	private int m_curDiffIndex;

	private bool m_submitted;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnGamepadSubmit = bind.GetComponent<LButton>("btn_gamepad_submit");
		m_tableReward = bind.GetComponent<LTableView>("table_reward");
		m_listDiff = bind.GetComponent<LList>("list_diff");
		m_textName = new LTextMeshProUGUIBinderWrap<string>("text_name", bind);
		m_onClickChange = new LButtonBinderWrap<UnityAction>("on_click_change", bind);
		m_activeRewardTable = new GameObjectBinderWrapBool("active_reward_table", bind);
		m_activeDiffList = new GameObjectBinderWrapBool("active_diff_list", bind);
	}

	public override void Created()
	{
		m_rewardTable = AddComponent<TableComponent<CellIconBag>>();
		m_diffTable = AddComponent<TableComponent<CellMultipleTeamDiffItem>>();
		m_onClickChange.Add = _OnClickChange;
		LTableView tableReward = m_tableReward;
		tableReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableReward.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardTableAddCell));
		LList listDiff = m_listDiff;
		listDiff.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listDiff.onAddHandler, new Action<GameObject, int, bool>(_OnDiffListAddCell));
		m_btnGamepadSubmit?.onClick.AddListener(_OnGamepadSubmit);
		m_btnGamepadSubmit?.onSelected.AddListener(_OnSelected);
		m_btnGamepadSubmit?.onDeselected.AddListener(_OnDeselected);
		EnableInputActionBinding(enable: false);
		EnableNavigationBinding(enable: false);
		m_submitted = false;
	}

	public override void OnClose()
	{
		m_onClickChange.Remove = _OnClickChange;
		LTableView tableReward = m_tableReward;
		tableReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(tableReward.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardTableAddCell));
		LList listDiff = m_listDiff;
		listDiff.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listDiff.onAddHandler, new Action<GameObject, int, bool>(_OnDiffListAddCell));
		m_btnGamepadSubmit?.onClick.RemoveAllListeners();
		m_btnGamepadSubmit?.onSelected.RemoveAllListeners();
		m_btnGamepadSubmit?.onDeselected.RemoveAllListeners();
		base.OnClose();
	}

	public void Refresh(CellMultipleTeamLevelItemParam param)
	{
		m_param = param;
		m_curDiffIndex = m_param.defaultSelectDiffIndex;
		_RefreshDiffList();
		_RefreshDiffInfo();
	}

	private void _RefreshDiffInfo()
	{
		m_curDiffParam = m_param.diffList.get_Item(m_curDiffIndex);
		m_textName.Value = m_curDiffParam.name;
		m_rangeRewardCount = m_curDiffParam.rangeRewardList?.Count ?? 0;
		m_rewardCount = m_curDiffParam.rewardList?.Count ?? 0;
		m_totalRewardCount = m_rangeRewardCount + m_rewardCount;
		if (m_rangeRewardCount <= 0)
		{
			m_activeRewardTable.Value = false;
			return;
		}
		m_activeRewardTable.Value = true;
		m_tableReward.totalCount = m_totalRewardCount;
		m_tableReward.ReloadData();
	}

	private void _RefreshDiffList()
	{
		List<CellMultipleTeamDiffItemParam> diffList = m_param.diffList;
		if (diffList == null || diffList.Count <= 0)
		{
			m_activeDiffList.Value = false;
			return;
		}
		m_activeDiffList.Value = true;
		m_curDiffIndex = math.clamp(m_param.defaultSelectDiffIndex, 0, m_param.diffList.Count - 1);
		m_listDiff.totalCount = m_param.diffList.Count;
		m_listDiff.ReloadData(isReload: true);
	}

	private void _OnClickChange()
	{
		int id = m_param.diffList.get_Item(m_curDiffIndex).id;
		VarList varList = VarList.Get();
		varList.AddInt(id);
		AzurWorld.MultiTeamMgr.DispatchEvent(EPlayerEvent.MultipleTeamChangeLevel, varList);
	}

	private void _OnRewardTableAddCell(LTableViewCell cell, bool isReload, bool isAnim)
	{
		int id = cell.id;
		if (id >= 0 && id < m_rangeRewardCount)
		{
			CellIconBag cellIconBag = m_rewardTable.Spawn(cell.gameObject, id);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			if (id < m_rangeRewardCount)
			{
				RangeRewardData rangeRewardData = m_curDiffParam.rangeRewardList.get_Item(id);
				luaTable.Set("itemNumTxt", rangeRewardData.itemNumTxt);
				cellIconBag.scriptObject.DoAction("setGeneralContent", rangeRewardData.itemType, rangeRewardData.itemId, luaTable);
			}
			else
			{
				RewardData rewardData = m_curDiffParam.rewardList.get_Item(id - m_rangeRewardCount);
				luaTable.Set("itemNumTxt", rewardData.itemNum);
				cellIconBag.scriptObject.DoAction("setGeneralContent", rewardData.itemType, rewardData.itemId, luaTable);
			}
			luaTable.Dispose();
		}
	}

	private void _OnDiffListAddCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_param.diffList.Count)
		{
			CellMultipleTeamDiffItem cellMultipleTeamDiffItem = m_diffTable.Spawn(go, index);
			cellMultipleTeamDiffItem.Refresh(m_param.diffList.get_Item(index), _OnSelectDiff);
			cellMultipleTeamDiffItem.SetSelect(index == m_curDiffIndex);
		}
	}

	private void _OnSelectDiff(int index)
	{
		if (index != m_curDiffIndex)
		{
			if (m_curDiffIndex >= 0)
			{
				m_diffTable.GetCellByIndex(m_curDiffIndex)?.SetSelect(selected: false);
			}
			m_curDiffIndex = index;
			m_diffTable.GetCellByIndex(m_curDiffIndex)?.SetSelect(selected: true);
			_RefreshDiffInfo();
		}
	}

	private void _OnGamepadSubmit()
	{
		if (InputManager.IsEnableGamePad)
		{
			GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
			if (currentSelectedGameObject != null && m_btnGamepadSubmit != null && m_btnGamepadSubmit.gameObject == currentSelectedGameObject)
			{
				string parentPageName = GetParentPageName();
				UIPageAreaStateMachine.instance.RequireSwitchArea(parentPageName, "DifficultyList");
				m_submitted = true;
				EnableNavigationBinding(enable: true);
				EnableInputActionBinding(enable: true);
			}
		}
	}

	private void _OnSelected()
	{
		EnableNavigationBinding(enable: false);
		EnableInputActionBinding(enable: false);
		m_submitted = false;
	}

	private void _OnDeselected()
	{
		if (!m_submitted)
		{
			EnableNavigationBinding(enable: false);
			EnableInputActionBinding(enable: false);
		}
		else
		{
			m_submitted = false;
		}
	}

	private void EnableInputActionBinding(bool enable)
	{
		UIInputActionBinding component = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
		if (component != null)
		{
			component.enabled = enable;
		}
	}

	private void EnableNavigationBinding(bool enable)
	{
		UINavigationBinding component = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
		if (component != null)
		{
			component.enabled = enable;
		}
	}
}
