using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleWeeklyBossRewardContent : UIModule
{
	private const string TXT_IMG_CONSUME = "image_consume";

	private const string TXT_TEXT_CONSUME = "txt_consume";

	private LImageBinderWrap<string> m_image_consume;

	private LImageBinderWrap<string> m_txt_consume;

	private const string LIST_REWARDS = "list_rewards";

	private LTableView m_list_rewards;

	private int _tabId;

	private TableComponent<CellEntrustTaskReward> m_weeklyBossRewardCells;

	public override void BindComponent()
	{
		base.BindComponent();
		m_list_rewards = bind.GetComponent<LTableView>("list_rewards");
		m_image_consume = new LImageBinderWrap<string>("image_consume", bind);
		m_txt_consume = new LImageBinderWrap<string>("txt_consume", bind);
	}

	public void SetData(int tabId)
	{
		_tabId = tabId;
		TDDungeonWeekly data = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(_tabId);
		List<List<int>> stamina = data.stamina;
		m_image_consume.Value = AzurWorld.ItemMgr.getItemConfig(stamina.get_Item(0).get_Item(0), stamina.get_Item(0).get_Item(1)).icon;
		m_txt_consume.Value = stamina.get_Item(0).get_Item(2).ToString();
		List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardShow);
		m_list_rewards.totalCount = list.Count;
		m_list_rewards.ReloadData();
	}

	public override void Created()
	{
		LTableView list_rewards = m_list_rewards;
		list_rewards.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(list_rewards.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardTableViewAddCell));
		m_weeklyBossRewardCells = AddComponent<TableComponent<CellEntrustTaskReward>>();
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnClose()
	{
		LTableView list_rewards = m_list_rewards;
		list_rewards.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(list_rewards.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardTableViewAddCell));
		base.OnClose();
	}

	private void _OnRewardTableViewAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		m_weeklyBossRewardCells.Spawn(go, id).SetRewardData(TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(_tabId).rewardShow, id);
	}
}
