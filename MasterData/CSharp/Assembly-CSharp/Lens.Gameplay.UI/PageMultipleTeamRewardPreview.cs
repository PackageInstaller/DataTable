using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PageMultipleTeamRewardPreview")]
public class PageMultipleTeamRewardPreview : Page
{
	private const string TEXT_STAMINIA_COST = "text_staminia_cost";

	private const string ON_CLICK_CLOSE = "on_click_close";

	private const string ACTIVE_TABLE_REWARDS = "active_table_rewards";

	private const string ACTIVE_LIST_REWARDS = "active_list_rewards";

	private const string ON_CLICK_BG = "on_click_bg";

	private LTextMeshProUGUIBinderWrap<string> m_textStaminiaCost;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private GameObjectBinderWrapBool m_activeTableRewards;

	private GameObjectBinderWrapBool m_activeListRewards;

	private LButtonBinderWrap<UnityAction> m_onClickBg;

	private const string LIST_FINISH_CONDITION = "list_finishCondition";

	private const string TABLE_REWARDS = "table_rewards";

	private const string LIST_REWARDS = "list_rewards";

	private LList m_listFinishCondition;

	private LTableView m_tableRewards;

	private LList m_listRewards;

	private const int MAX_STAR_CONDITION_NUM = 3;

	private const int MAX_MIDDLE_REWARDS_NUM = 7;

	private PageMultipleTeamRewardPreviewParam m_param;

	private TableComponent<CellMultipleTeamStarItem> m_starItemTable;

	private TableComponent<CellIconBag> m_rewardTable;

	private int m_totalRewardCount;

	private int m_rangeRewardCount;

	private int m_rewardCount;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listFinishCondition = bind.GetComponent<LList>("list_finishCondition");
		m_tableRewards = bind.GetComponent<LTableView>("table_rewards");
		m_listRewards = bind.GetComponent<LList>("list_rewards");
		m_textStaminiaCost = new LTextMeshProUGUIBinderWrap<string>("text_staminia_cost", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("on_click_close", bind);
		m_activeTableRewards = new GameObjectBinderWrapBool("active_table_rewards", bind);
		m_activeListRewards = new GameObjectBinderWrapBool("active_list_rewards", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("on_click_bg", bind);
	}

	public override void Created()
	{
		m_starItemTable = AddComponent<TableComponent<CellMultipleTeamStarItem>>();
		m_rewardTable = AddComponent<TableComponent<CellIconBag>>();
		m_onClickClose.Add = _OnClickClose;
		m_onClickBg.Add = _OnClickClose;
		LList listFinishCondition = m_listFinishCondition;
		listFinishCondition.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listFinishCondition.onAddHandler, new Action<GameObject, int, bool>(_OnListConditionAddCell));
		LTableView tableRewards = m_tableRewards;
		tableRewards.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableRewards.cellOnUseDelegate, new CellOnUseDelegate(_OnTableRewardsAddCell));
		LList listRewards = m_listRewards;
		listRewards.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listRewards.onAddHandler, new Action<GameObject, int, bool>(_OnListRewardsAddCell));
		m_param = options as PageMultipleTeamRewardPreviewParam;
	}

	public override void OnClose()
	{
		m_onClickClose.Remove = _OnClickClose;
		m_onClickBg.Remove = _OnClickClose;
		LList listFinishCondition = m_listFinishCondition;
		listFinishCondition.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listFinishCondition.onAddHandler, new Action<GameObject, int, bool>(_OnListConditionAddCell));
		LTableView tableRewards = m_tableRewards;
		tableRewards.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(tableRewards.cellOnUseDelegate, new CellOnUseDelegate(_OnTableRewardsAddCell));
		LList listRewards = m_listRewards;
		listRewards.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listRewards.onAddHandler, new Action<GameObject, int, bool>(_OnListRewardsAddCell));
		if (options is PageMultipleTeamRewardPreviewParam obj)
		{
			ClassManager.Free(obj);
		}
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		_Refresh();
	}

	private void _Refresh()
	{
		if (m_param != null)
		{
			m_textStaminiaCost.Value = m_param.staminaCost.ToString();
			_RefreshFinishCondition();
			_RefreshRewards();
		}
	}

	private void _RefreshFinishCondition()
	{
		List<CellMultipleTeamStarItemParam> starConditions = m_param.starConditions;
		if (starConditions != null && starConditions.Count > 0)
		{
			m_listFinishCondition.totalCount = math.min(3, m_param.starConditions.Count);
			m_listFinishCondition.ReloadData(isReload: true);
		}
	}

	private void _RefreshRewards()
	{
		m_rangeRewardCount = m_param.rangeRewardDataList?.Count ?? 0;
		m_rewardCount = m_param.rewardDataList?.Count ?? 0;
		m_totalRewardCount = m_rangeRewardCount + m_rewardCount;
		if (m_totalRewardCount <= 7)
		{
			m_activeListRewards.Value = true;
			m_activeTableRewards.Value = false;
			m_listRewards.totalCount = m_totalRewardCount;
			m_listRewards.ReloadData(isReload: true);
		}
		else
		{
			m_activeListRewards.Value = false;
			m_activeTableRewards.Value = true;
			m_tableRewards.totalCount = m_totalRewardCount;
			m_tableRewards.ReloadData();
		}
	}

	private void _OnClickClose()
	{
		UIManager.Close(name);
	}

	private void _OnListConditionAddCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_param.starConditions.Count && index < 3)
		{
			m_starItemTable.Spawn(go, index).Refresh(m_param.starConditions.get_Item(index));
		}
	}

	private void _OnTableRewardsAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0 && id < m_totalRewardCount)
		{
			CellIconBag cellIconBag = m_rewardTable.Spawn(cell.gameObject, id);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			if (id < m_rangeRewardCount)
			{
				RangeRewardData rangeRewardData = m_param.rangeRewardDataList.get_Item(id);
				luaTable.Set("itemNumTxt", rangeRewardData.itemNumTxt);
				cellIconBag.scriptObject.DoAction("setGeneralContent", rangeRewardData.itemType, rangeRewardData.itemId, luaTable);
			}
			else
			{
				RewardData rewardData = m_param.rewardDataList.get_Item(id - m_rangeRewardCount);
				luaTable.Set("itemNumTxt", rewardData.itemNum);
				cellIconBag.scriptObject.DoAction("setGeneralContent", rewardData.itemType, rewardData.itemId, luaTable);
			}
			luaTable.Dispose();
		}
	}

	private void _OnListRewardsAddCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_totalRewardCount)
		{
			CellIconBag cellIconBag = m_rewardTable.Spawn(go, index);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			if (index < m_rangeRewardCount)
			{
				RangeRewardData rangeRewardData = m_param.rangeRewardDataList.get_Item(index);
				luaTable.Set("itemNumTxt", rangeRewardData.itemNumTxt);
				cellIconBag.scriptObject.DoAction("setGeneralContent", rangeRewardData.itemType, rangeRewardData.itemId, luaTable);
			}
			else
			{
				RewardData rewardData = m_param.rewardDataList.get_Item(index - m_rangeRewardCount);
				luaTable.Set("itemNumTxt", rewardData.itemNum);
				cellIconBag.scriptObject.DoAction("setGeneralContent", rewardData.itemType, rewardData.itemId, luaTable);
			}
			luaTable.Dispose();
		}
	}
}
