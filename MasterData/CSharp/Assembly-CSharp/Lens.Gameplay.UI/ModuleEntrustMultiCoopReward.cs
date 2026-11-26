using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using XLua;

namespace Lens.Gameplay.UI;

[LuaCallCSharp(GenFlag.No)]
public class ModuleEntrustMultiCoopReward : UIModule
{
	private struct RewardData
	{
		public int ItemType;

		public int ItemId;

		public string ItemNumText;
	}

	private readonly List<RewardData> m_rewardDataList = new List<RewardData>();

	private TableComponent<CellBasicItem> m_rewardTable;

	private LTableView m_rewardList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rewardList = gameObject.GetComponentInChildren<LTableView>(includeInactive: true);
	}

	public override void Created()
	{
		if (!(m_rewardList == null))
		{
			m_rewardTable = AddComponent<TableComponent<CellBasicItem>>();
			LTableView rewardList = m_rewardList;
			rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(rewardList.cellOnUseDelegate, new CellOnUseDelegate(OnRewardCellUse));
		}
	}

	public override void OnClose()
	{
		if (m_rewardList != null)
		{
			LTableView rewardList = m_rewardList;
			rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(rewardList.cellOnUseDelegate, new CellOnUseDelegate(OnRewardCellUse));
		}
		base.OnClose();
	}

	public void RefreshRewardList(LuaTable rewards)
	{
		m_rewardDataList.Clear();
		if (rewards != null)
		{
			for (int i = 1; i <= rewards.Length; i++)
			{
				LuaTable luaTable = rewards.Get<LuaTable>(i);
				if (luaTable != null)
				{
					int num = luaTable.Get<int>(1);
					int num2 = luaTable.Get<int>(2);
					if (num != 0 && num2 != 0)
					{
						m_rewardDataList.Add(new RewardData
						{
							ItemType = num,
							ItemId = num2,
							ItemNumText = luaTable.Get<string>(3)
						});
					}
				}
			}
		}
		if (m_rewardList != null)
		{
			m_rewardList.totalCount = m_rewardDataList.Count;
			m_rewardList.ReloadData();
		}
	}

	private void OnRewardCellUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		if (m_rewardTable == null)
		{
			return;
		}
		int id = cell.id;
		if (id >= 0 && id < m_rewardDataList.Count)
		{
			RewardData rewardData = m_rewardDataList.get_Item(id);
			CellBasicItem cellBasicItem = m_rewardTable.Spawn(cell.gameObject, id);
			cellBasicItem.SetDataContent(new CellBasicItemParams
			{
				itemType = rewardData.ItemType,
				itemId = rewardData.ItemId,
				itemNum = 0,
				noReddot = true,
				qualityLineActive = true
			}, id);
			if (!string.IsNullOrEmpty(rewardData.ItemNumText))
			{
				cellBasicItem.SetNumInfo(rewardData.ItemNumText);
			}
		}
	}
}
