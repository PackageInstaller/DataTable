using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleDungeonEntrustInfo : UIModule
{
	private const string TXT_TITLE = "txt_title";

	private const string TXT_RECOMMEND_LEVEL = "txt_recommendLevel";

	private const string MODULE_MONSTER_DETAIL = "module_monsterDetail";

	private const string LIST_TASKCONDITION = "list_taskcondition";

	private const string LIST_REWARD = "list_reward";

	private const string IMG_COST_ICON = "img_costIcon";

	private const string TXT_COST_NUM = "txt_costNum";

	private LTextMeshProUGUI m_txtTitle;

	private LTextMeshProUGUI m_txtRecommendLevel;

	private CellDungeonEntrustMonsterDetail m_dungeonEntrustMonsterDetail;

	private LList m_listTaskConditions;

	private LTableView m_listReward;

	private LImage m_imgCostIcon;

	private LTextMeshProUGUI m_txtCostNum;

	private TDDungeonEntrust m_cfg;

	private TableComponent<CellDungeonMaterialStarInfo> m_conditionTable;

	private TableComponent<CellEntrustTaskReward> m_rewardTable;

	private List<CellDungeonMaterialStarInfoParam> m_conditionDataList;

	private List<RangeRewardData> m_rewardDataList;

	public override void Created()
	{
		m_txtTitle = bind.GetComponent<LTextMeshProUGUI>("txt_title");
		m_txtRecommendLevel = bind.GetComponent<LTextMeshProUGUI>("txt_recommendLevel");
		m_dungeonEntrustMonsterDetail = AddModule<CellDungeonEntrustMonsterDetail, GameObject>(this, bind.GetComponent<UIBinding>("module_monsterDetail").gameObject);
		m_listTaskConditions = bind.GetComponent<LList>("list_taskcondition");
		m_listReward = bind.GetComponent<LTableView>("list_reward");
		m_imgCostIcon = bind.GetComponent<LImage>("img_costIcon");
		m_txtCostNum = bind.GetComponent<LTextMeshProUGUI>("txt_costNum");
		m_listTaskConditions.onAddHandler = OnTaskConditionListAddCell;
		m_listReward.cellOnUseDelegate = OnDungeonEntrustRewardListAddCell;
		m_conditionTable = AddComponent<TableComponent<CellDungeonMaterialStarInfo>>();
		m_rewardTable = AddComponent<TableComponent<CellEntrustTaskReward>>();
		m_conditionDataList = new List<CellDungeonMaterialStarInfoParam>();
		m_rewardDataList = new List<RangeRewardData>();
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("refreshAttr", OnStaminaChanged);
	}

	public override void OnClose()
	{
		LList listTaskConditions = m_listTaskConditions;
		listTaskConditions.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listTaskConditions.onAddHandler, new Action<GameObject, int, bool>(OnTaskConditionListAddCell));
		LTableView listReward = m_listReward;
		listReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listReward.cellOnUseDelegate, new CellOnUseDelegate(OnDungeonEntrustRewardListAddCell));
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("refreshAttr", OnStaminaChanged);
		base.OnClose();
	}

	public void SetData(TDDungeonEntrust cfg)
	{
		m_cfg = cfg;
		_RefreshModule();
	}

	private void _RefreshModule()
	{
		if (!(m_cfg == null))
		{
			m_dungeonEntrustMonsterDetail?.SetData(m_cfg);
			m_txtTitle.text = $"{m_cfg.subName} {m_cfg.name}";
			m_txtRecommendLevel.text = m_cfg.level.ToString();
			_RefreshConditionList();
			_RefreshRewardList();
			_RefreshStaminaCost();
		}
	}

	private void _RefreshConditionList()
	{
		if (m_cfg == null)
		{
			return;
		}
		m_conditionDataList.Clear();
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(m_cfg.dungeonId);
		if (data.id == 0)
		{
			m_listTaskConditions.totalCount = 0;
			m_listTaskConditions.ReloadData();
			return;
		}
		List<LangString> challengeDes = data.challengeDes;
		List<List<RewardData>> list = new List<List<RewardData>>
		{
			DataUtil.ParseRewardConfig(m_cfg.starRewardShow1),
			DataUtil.ParseRewardConfig(m_cfg.starRewardShow2),
			DataUtil.ParseRewardConfig(m_cfg.starRewardShow3)
		};
		if (challengeDes != null && challengeDes.Count > 0)
		{
			List<uint> mainEntrustStarCompleteList = AzurWorld.DungeonEntrustManager.GetMainEntrustStarCompleteList(m_cfg.dungeonId);
			for (int i = 0; i < challengeDes.Count; i++)
			{
				bool complete = mainEntrustStarCompleteList != null && mainEntrustStarCompleteList.get_Item(i) != 0;
				CellDungeonMaterialStarInfoParam cellDungeonMaterialStarInfoParam = new CellDungeonMaterialStarInfoParam
				{
					complete = complete,
					desc = challengeDes.get_Item(i).value,
					rewardIcon = "",
					rewardCountStr = string.Empty,
					useUIStateController = true
				};
				if (i < list.Count)
				{
					List<RewardData> list2 = list.get_Item(i);
					if (list2 != null && list2.Count > 0)
					{
						RewardData rewardData = list2.get_Item(0);
						ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(rewardData.itemType, rewardData.itemId);
						if (itemConfig != null)
						{
							cellDungeonMaterialStarInfoParam.rewardIcon = itemConfig.icon;
							cellDungeonMaterialStarInfoParam.rewardCountStr = rewardData.itemNum.ToString();
						}
					}
				}
				m_conditionDataList.Add(cellDungeonMaterialStarInfoParam);
			}
		}
		m_listTaskConditions.totalCount = m_conditionDataList.Count;
		m_listTaskConditions.ReloadData();
	}

	private void _RefreshRewardList()
	{
		if (!(m_cfg == null))
		{
			m_rewardDataList.Clear();
			List<RangeRewardData> list = DataUtil.ParseRangeRewardConfig(m_cfg.rewardShow);
			if (list != null && list.Count > 0)
			{
				m_rewardDataList.AddRange(list);
			}
			m_listReward.totalCount = m_rewardDataList.Count;
			m_listReward.ReloadData();
		}
	}

	private void _RefreshStaminaCost()
	{
		if (!(m_cfg == null))
		{
			int itemID = 3;
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(10, itemID);
			if (itemConfig != null)
			{
				m_imgCostIcon.LoadSprite(itemConfig.icon);
			}
			m_txtCostNum.text = m_cfg.stamina.ToString();
		}
	}

	private int _GetCurrentStamina()
	{
		int t = 3;
		return (int)LuaShitManager.L_PlayerStore.DoFunc<int, long>("getCurrencyNum", t);
	}

	private void OnStaminaChanged()
	{
		_RefreshStaminaCost();
	}

	private void OnTaskConditionListAddCell(GameObject go, int index, bool isAnim)
	{
		if (m_conditionDataList != null && index >= 0 && index < m_conditionDataList.Count)
		{
			m_conditionTable.Spawn(go, index).Refresh(m_conditionDataList.get_Item(index));
		}
	}

	private void OnDungeonEntrustRewardListAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (m_rewardDataList != null && id >= 0 && id < m_rewardDataList.Count)
		{
			CellEntrustTaskReward cellEntrustTaskReward = m_rewardTable.Spawn(cell.gameObject, id);
			RangeRewardData rangeRewardData = m_rewardDataList.get_Item(id);
			cellEntrustTaskReward.SetRewardData(rangeRewardData.itemType, rangeRewardData.itemId, 0, rangeRewardData.itemNumTxt);
		}
	}
}
