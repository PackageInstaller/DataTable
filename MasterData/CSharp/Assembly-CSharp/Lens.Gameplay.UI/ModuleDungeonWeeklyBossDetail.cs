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

public class ModuleDungeonWeeklyBossDetail : UIModule
{
	private const string TXT_TITLE = "txt_title";

	private const string TXT_RECOMMEND_LEVEL = "txt_recommendLevel";

	private const string MODULE_MONSTER_DETAIL = "module_monsterDetail";

	private const string LIST_TASKCONDITION = "list_taskcondition";

	private const string LIST_REWARD = "list_reward";

	private const string IMG_COST_ICON = "img_costIcon";

	private const string TXT_COST_NUM = "txt_costNum";

	private const string LIST_DIFFICULTY = "list_difficulty";

	private LTextMeshProUGUI m_txtTitle;

	private LTextMeshProUGUI m_txtRecommendLevel;

	private CellDungeonEntrustMonsterDetail m_dungeonEntrustMonsterDetail;

	private LList m_listTaskConditions;

	private LTableView m_listReward;

	private LImage m_imgCostIcon;

	private LTextMeshProUGUI m_txtCostNum;

	private LList m_listDifficulty;

	private Action<int> m_OnDifficultyChange;

	public TDDungeonWeekly weeklyEntrustCfg;

	private TableComponent<CellDungeonMaterialStarInfo> m_conditionTable;

	private TableComponent<CellEntrustTaskReward> m_rewardTable;

	private TableComponent<CellDungeonEntrustWeeklyBossDifficultyTab> m_difficultyTable;

	private List<CellDungeonMaterialStarInfoParam> m_conditionDataList;

	private List<RangeRewardData> m_rewardDataList;

	private int _dungeonGroupId;

	private int _curDifficultyId;

	private Dictionary<int, List<int>> m_weeklyDatas;

	public override void Created()
	{
		m_txtTitle = bind.GetComponent<LTextMeshProUGUI>("txt_title");
		m_txtRecommendLevel = bind.GetComponent<LTextMeshProUGUI>("txt_recommendLevel");
		m_dungeonEntrustMonsterDetail = AddModule<CellDungeonEntrustMonsterDetail, GameObject>(this, bind.GetComponent<UIBinding>("module_monsterDetail").gameObject);
		m_listTaskConditions = bind.GetComponent<LList>("list_taskcondition");
		m_listReward = bind.GetComponent<LTableView>("list_reward");
		m_imgCostIcon = bind.GetComponent<LImage>("img_costIcon");
		m_txtCostNum = bind.GetComponent<LTextMeshProUGUI>("txt_costNum");
		m_listDifficulty = bind.GetComponent<LList>("list_difficulty");
		m_listTaskConditions.onAddHandler = OnTaskConditionListAddCell;
		m_listReward.cellOnUseDelegate = OnDungeonEntrustRewardListAddCell;
		LList listDifficulty = m_listDifficulty;
		listDifficulty.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listDifficulty.onAddHandler, new Action<GameObject, int, bool>(OnListDiffAddCell));
		m_conditionTable = AddComponent<TableComponent<CellDungeonMaterialStarInfo>>();
		m_rewardTable = AddComponent<TableComponent<CellEntrustTaskReward>>();
		m_difficultyTable = AddComponent<TableComponent<CellDungeonEntrustWeeklyBossDifficultyTab>>();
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
		LList listDifficulty = m_listDifficulty;
		listDifficulty.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listDifficulty.onAddHandler, new Action<GameObject, int, bool>(OnListDiffAddCell));
		m_OnDifficultyChange = null;
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("refreshAttr", OnStaminaChanged);
		base.OnClose();
	}

	public void SetData(TDDungeonWeekly cfg, Action<int> onDifficultyChange, int dungeonGroupId, int curDifficultyId)
	{
		if (m_weeklyDatas == null)
		{
			m_weeklyDatas = AzurWorld.DungeonEntrustManager.m_weeklyDatas;
		}
		weeklyEntrustCfg = cfg;
		m_OnDifficultyChange = onDifficultyChange;
		_dungeonGroupId = dungeonGroupId;
		_curDifficultyId = curDifficultyId;
		_RefreshDifficultyList();
		_RefreshModule();
	}

	private void _RefreshModule()
	{
		if (!(weeklyEntrustCfg == null))
		{
			m_dungeonEntrustMonsterDetail?.SetData(weeklyEntrustCfg);
			_RefreshTitle();
			m_txtRecommendLevel.text = weeklyEntrustCfg.recommendedlevel.ToString();
			_RefreshConditionList();
			_RefreshRewardList();
			_RefreshStaminaCost();
		}
	}

	private void _RefreshTitle()
	{
		m_txtTitle.text = weeklyEntrustCfg.name.ToString();
	}

	private void _RefreshConditionList()
	{
		if (weeklyEntrustCfg == null)
		{
			return;
		}
		m_conditionDataList.Clear();
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(weeklyEntrustCfg.dungeonId);
		if (data.id == 0)
		{
			m_listTaskConditions.totalCount = 0;
			m_listTaskConditions.ReloadData();
			return;
		}
		List<LangString> challengeDes = data.challengeDes;
		List<List<RewardData>> list = new List<List<RewardData>>
		{
			DataUtil.ParseRewardConfig(weeklyEntrustCfg.starRewardShow1),
			DataUtil.ParseRewardConfig(weeklyEntrustCfg.starRewardShow2),
			DataUtil.ParseRewardConfig(weeklyEntrustCfg.starRewardShow3)
		};
		if (challengeDes != null && challengeDes.Count > 0)
		{
			int multiCampaignStarInfo = AzurWorld.DungeonEntrustManager.GetMultiCampaignStarInfo(weeklyEntrustCfg.dungeonId);
			for (int i = 0; i < challengeDes.Count; i++)
			{
				bool complete = (multiCampaignStarInfo & (1 << i)) != 0;
				CellDungeonMaterialStarInfoParam cellDungeonMaterialStarInfoParam = new CellDungeonMaterialStarInfoParam
				{
					complete = complete,
					desc = challengeDes.get_Item(i).value,
					rewardIcon = string.Empty,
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
		if (!(weeklyEntrustCfg == null))
		{
			m_rewardDataList.Clear();
			List<RangeRewardData> list = DataUtil.ParseRangeRewardConfig(weeklyEntrustCfg.rewardShow);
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
		if (!(weeklyEntrustCfg == null))
		{
			int itemID = 3;
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(10, itemID);
			if (itemConfig != null)
			{
				m_imgCostIcon.LoadSprite(itemConfig.icon);
			}
			m_txtCostNum.text = weeklyEntrustCfg.stamina.get_Item(0).get_Item(2).ToString();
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
			CellDungeonMaterialStarInfo cellDungeonMaterialStarInfo = m_conditionTable.Spawn(go, index);
			cellDungeonMaterialStarInfo.Refresh(m_conditionDataList.get_Item(index));
			cellDungeonMaterialStarInfo.SetLastState(index == m_conditionDataList.Count - 1);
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

	private void _RefreshDifficultyList()
	{
		m_listDifficulty.totalCount = m_weeklyDatas.get_Item(_dungeonGroupId).Count;
		m_listDifficulty.ReloadData();
	}

	private void OnListDiffAddCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_weeklyDatas.get_Item(_dungeonGroupId).Count)
		{
			CellDungeonEntrustWeeklyBossDifficultyTab cellDungeonEntrustWeeklyBossDifficultyTab = m_difficultyTable.Spawn(go, index);
			TDDungeonWeekly data = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(m_weeklyDatas.get_Item(_dungeonGroupId).get_Item(index));
			cellDungeonEntrustWeeklyBossDifficultyTab.Refresh(index, data, _OnSelectDifficultyChange, index < m_weeklyDatas.get_Item(_dungeonGroupId).Count - 1);
			cellDungeonEntrustWeeklyBossDifficultyTab.Select(index == _curDifficultyId);
		}
	}

	private void _OnSelectDifficultyChange(int index)
	{
		_RefreshModule();
		m_OnDifficultyChange?.Invoke(index);
	}
}
