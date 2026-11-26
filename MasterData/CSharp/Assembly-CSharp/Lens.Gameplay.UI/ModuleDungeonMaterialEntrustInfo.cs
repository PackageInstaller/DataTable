using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleDungeonMaterialEntrustInfo : UIModule
{
	protected const string GB_RECOMMEND = "gb_recommend";

	protected const string ACTIVE_SELECT_BTN = "active_selectBtn";

	protected const string BTN_SELECT = "btn_select";

	protected const string ACTIVE_DIFFICULTY_CHANGE = "active_difficultyChange";

	protected const string TXT_DIFFCULTY = "txt_diffculty";

	protected const string ACTIVE_DIFFICULTY_CHANGE_LIST = "active_difficultyChangeList";

	protected const string GO_STAMINA_COST = "go_staminaCost";

	protected const string GO_FIRST_NO_COST = "go_firstNoCost";

	protected GameObjectBinderWrapBool m_gbRecommend;

	protected GameObjectBinderWrapBool m_activeSelectBtn;

	protected LButtonBinderWrap<UnityAction> m_btnSelect;

	protected GameObjectBinderWrapBool m_activeDifficultyChange;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDiffculty;

	protected GameObjectBinderWrapBool m_activeDifficultyChangeList;

	protected GameObjectBinderWrapBool m_goStaminaCost;

	protected GameObjectBinderWrapBool m_goFirstNoCost;

	protected const string BTN_FOCUS_REWARDS = "btn_focus_rewards";

	protected const string BTN_PREV_DIFFICULTY = "btn_prev_difficulty";

	protected const string BTN_NEXT_DIFFICULTY = "btn_next_difficulty";

	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_RECOMMEND_LEVEL = "txt_recommendLevel";

	protected const string MODULE_MONSTER_DETAIL = "module_monsterDetail";

	protected const string LIST_TASKCONDITION = "list_taskcondition";

	protected const string LIST_REWARD = "list_reward";

	protected const string LIST_ELEMENT = "list_element";

	protected const string IMG_COST_ICON = "img_costIcon";

	protected const string TXT_COST_NUM = "txt_costNum";

	protected const string LIST_DIFFICULTY = "list_difficulty";

	protected const string ANIM_CHANGE = "anim_change";

	protected LButton m_btnFocusRewards;

	protected LButton m_btnPrevDifficulty;

	protected LButton m_btnNextDifficulty;

	protected LTextMeshProUGUI m_txtTitle;

	protected LTextMeshProUGUI m_txtRecommendLevel;

	protected UIBinding m_moduleMonsterDetail;

	protected LList m_listTaskcondition;

	protected LTableView m_listReward;

	protected LList m_listElement;

	protected LImage m_imgCostIcon;

	protected LTextMeshProUGUI m_txtCostNum;

	protected LList m_listDifficulty;

	protected Animation m_animChange;

	private CellDungeonEntrustMonsterDetail m_dungeonEntrustMonsterDetail;

	private Action<int> m_OnDifficultyChange;

	private Action m_onClickSelect;

	private TableComponent<CellDungeonMaterialStarInfo> m_conditionTable;

	private TableComponent<CellBasicItem> m_rewardTable;

	private TableComponent<CellDungeonMaterialDifficulty> m_difficultyTable;

	private List<CellDungeonMaterialStarInfoParam> m_conditionDataList;

	private List<RangeRewardData> m_rewardDataList;

	private List<int> m_showDungeonMatIds;

	private List<int> m_recommendElementList;

	private int m_curDiffIndex = -1;

	private DungeonEntrustConfig m_config;

	private float m_rewardCellStableSize;

	private Color m_costNumNormalColor;

	private static readonly Color CostNumInsufficientColor = new Color32(byte.MaxValue, 126, 109, byte.MaxValue);

	private bool m_singleMode;

	private bool m_isFirst;

	private bool m_multiShowDifficultyChange;

	private const string m_diffChangeAnimName = "anim_form_troop_detail_change";

	public int ConfigId => m_config.ConfigId;

	public int DungeonId => m_config.DungeonId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnFocusRewards = bind.GetComponent<LButton>("btn_focus_rewards");
		m_btnPrevDifficulty = bind.GetComponent<LButton>("btn_prev_difficulty");
		m_btnNextDifficulty = bind.GetComponent<LButton>("btn_next_difficulty");
		m_txtTitle = bind.GetComponent<LTextMeshProUGUI>("txt_title");
		m_txtRecommendLevel = bind.GetComponent<LTextMeshProUGUI>("txt_recommendLevel");
		m_moduleMonsterDetail = bind.GetComponent<UIBinding>("module_monsterDetail");
		m_listTaskcondition = bind.GetComponent<LList>("list_taskcondition");
		m_listReward = bind.GetComponent<LTableView>("list_reward");
		m_listElement = bind.GetComponent<LList>("list_element");
		m_imgCostIcon = bind.GetComponent<LImage>("img_costIcon");
		m_txtCostNum = bind.GetComponent<LTextMeshProUGUI>("txt_costNum");
		m_listDifficulty = bind.GetComponent<LList>("list_difficulty");
		m_animChange = bind.GetComponent<Animation>("anim_change");
		m_gbRecommend = new GameObjectBinderWrapBool("gb_recommend", bind);
		m_activeSelectBtn = new GameObjectBinderWrapBool("active_selectBtn", bind);
		m_btnSelect = new LButtonBinderWrap<UnityAction>("btn_select", bind);
		m_activeDifficultyChange = new GameObjectBinderWrapBool("active_difficultyChange", bind);
		m_txtDiffculty = new LTextMeshProUGUIBinderWrap<string>("txt_diffculty", bind);
		m_activeDifficultyChangeList = new GameObjectBinderWrapBool("active_difficultyChangeList", bind);
		m_goStaminaCost = new GameObjectBinderWrapBool("go_staminaCost", bind);
		m_goFirstNoCost = new GameObjectBinderWrapBool("go_firstNoCost", bind);
	}

	public override void Created()
	{
		m_btnPrevDifficulty?.onClick.AddListener(_OnClickPrevDifficulty);
		m_btnNextDifficulty?.onClick.AddListener(_OnClickNextDifficulty);
		m_dungeonEntrustMonsterDetail = AddModule<CellDungeonEntrustMonsterDetail, GameObject>(this, m_moduleMonsterDetail.gameObject);
		m_listTaskcondition.onAddHandler = OnTaskConditionListAddCell;
		m_listReward.cellOnUseDelegate = OnDungeonEntrustRewardListAddCell;
		m_rewardCellStableSize = GetDungeonEntrustRewardListStableCellSize();
		LTableView listReward = m_listReward;
		listReward.getCellSizeDelegate = (GetSizeForCellDelegate)Delegate.Combine(listReward.getCellSizeDelegate, new GetSizeForCellDelegate(OnDungeonEntrustRewardListGetCellSize));
		LList listDifficulty = m_listDifficulty;
		listDifficulty.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listDifficulty.onAddHandler, new Action<GameObject, int, bool>(OnListDiffAddCell));
		m_conditionTable = AddComponent<TableComponent<CellDungeonMaterialStarInfo>>();
		m_rewardTable = AddComponent<TableComponent<CellBasicItem>>();
		m_difficultyTable = AddComponent<TableComponent<CellDungeonMaterialDifficulty>>();
		m_conditionDataList = new List<CellDungeonMaterialStarInfoParam>();
		m_rewardDataList = new List<RangeRewardData>();
		m_showDungeonMatIds = new List<int>();
		m_recommendElementList = new List<int>();
		m_listElement.onAddHandler = OnElementListAddCell;
		m_btnSelect.Add = _OnClickSelect;
		m_costNumNormalColor = m_txtCostNum.color;
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("refreshAttr", OnStaminaChanged);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.ChangeDungeonLevelSucess, OnMultipleTeamChangeLevel);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.SwitchTeamStep, OnSwitchTeamStep);
	}

	public override void OnClose()
	{
		m_btnPrevDifficulty?.onClick.RemoveAllListeners();
		m_btnNextDifficulty?.onClick.RemoveAllListeners();
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.SwitchTeamStep, OnSwitchTeamStep);
		LList listTaskcondition = m_listTaskcondition;
		listTaskcondition.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listTaskcondition.onAddHandler, new Action<GameObject, int, bool>(OnTaskConditionListAddCell));
		LTableView listReward = m_listReward;
		listReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listReward.cellOnUseDelegate, new CellOnUseDelegate(OnDungeonEntrustRewardListAddCell));
		LTableView listReward2 = m_listReward;
		listReward2.getCellSizeDelegate = (GetSizeForCellDelegate)Delegate.Remove(listReward2.getCellSizeDelegate, new GetSizeForCellDelegate(OnDungeonEntrustRewardListGetCellSize));
		LList listDifficulty = m_listDifficulty;
		listDifficulty.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listDifficulty.onAddHandler, new Action<GameObject, int, bool>(OnListDiffAddCell));
		LList listElement = m_listElement;
		listElement.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listElement.onAddHandler, new Action<GameObject, int, bool>(OnElementListAddCell));
		m_OnDifficultyChange = null;
		m_btnSelect.Remove = _OnClickSelect;
		m_onClickSelect = null;
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("refreshAttr", OnStaminaChanged);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.ChangeDungeonLevelSucess, OnMultipleTeamChangeLevel);
		base.OnClose();
	}

	private void OnMultipleTeamChangeLevel(TeamMatchEvents events, VarList args)
	{
		m_animChange?.Rewind();
		m_animChange?.Play("anim_form_troop_detail_change");
	}

	private void OnSwitchTeamStep(TeamMatchEvents events, VarList args)
	{
		m_listReward.GetComponent<CanvasGroup>().interactable = !StoreManager.GetStore<TeamMatchStore>().Beh.IsEnterReadying();
	}

	private void _RefreshModule()
	{
		if (m_singleMode)
		{
			m_activeSelectBtn.Value = false;
			m_activeDifficultyChange.Value = m_config.ShowDifficultyBtn;
			m_activeDifficultyChangeList.Value = m_config.ShowDifficulty;
		}
		else
		{
			m_activeSelectBtn.Value = m_multiShowDifficultyChange;
			m_activeDifficultyChange.Value = true;
			m_activeDifficultyChangeList.Value = false;
		}
		if (!m_config.ConfigEmpty())
		{
			m_dungeonEntrustMonsterDetail?.SetData(m_config);
			_RefreshTitle();
			m_txtDiffculty.Value = m_config.DifficultyStr;
			m_txtRecommendLevel.text = m_config.RecommendLevelStr;
			_RefreshConditionList();
			_RefreshRecommendElement();
			_RefreshRewardList();
			_RefreshStaminaCost();
		}
	}

	private void _RefreshTitle()
	{
		string text = string.Empty;
		if (!m_config.ConfigEmpty())
		{
			text = m_config.Title;
		}
		m_txtTitle.text = text;
	}

	private void _RefreshConditionList()
	{
		if (m_config.ConfigEmpty())
		{
			return;
		}
		m_conditionDataList.Clear();
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(m_config.DungeonId);
		if (data.id == 0)
		{
			m_listTaskcondition.totalCount = 0;
			m_listTaskcondition.ReloadData();
			return;
		}
		List<LangString> challengeDes = data.challengeDes;
		List<List<RewardData>> list = new List<List<RewardData>>
		{
			DataUtil.ParseRewardConfig(m_config.StarReward1),
			DataUtil.ParseRewardConfig(m_config.StarReward2),
			DataUtil.ParseRewardConfig(m_config.StarReward3)
		};
		if (challengeDes != null && challengeDes.Count > 0)
		{
			List<uint> list2 = m_config.DungeonStarCompleteList();
			for (int i = 0; i < challengeDes.Count; i++)
			{
				bool complete = list2 != null && list2.get_Item(i) != 0;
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
					List<RewardData> list3 = list.get_Item(i);
					if (list3 != null && list3.Count > 0)
					{
						RewardData rewardData = list3.get_Item(0);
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
		m_listTaskcondition.totalCount = m_conditionDataList.Count;
		m_listTaskcondition.ReloadData();
	}

	private void _RefreshRecommendElement()
	{
		m_gbRecommend.Value = false;
		if (!m_config.ConfigEmpty())
		{
			m_recommendElementList.Clear();
			List<int> recommendElement = m_config.GetRecommendElement();
			if (recommendElement == null || recommendElement.Count == 0)
			{
				m_listElement.totalCount = 0;
				m_listElement.ReloadData();
				return;
			}
			m_gbRecommend.Value = true;
			m_recommendElementList.AddRange(recommendElement);
			m_listElement.totalCount = m_recommendElementList.Count;
			m_listElement.ReloadData();
		}
	}

	private void OnElementListAddCell(GameObject go, int index, bool isAnim)
	{
		if (m_recommendElementList == null || index < 0 || index >= m_recommendElementList.Count)
		{
			return;
		}
		LImage component = go.GetComponent<LImage>();
		if (!(component == null))
		{
			TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(m_recommendElementList.get_Item(index));
			if (!(data == null) && data.elementIcon.Length >= 3)
			{
				component.LoadSprite(data.elementIcon[2]);
			}
		}
	}

	private void _RefreshRewardList()
	{
		if (!m_config.ConfigEmpty())
		{
			m_rewardDataList.Clear();
			List<RangeRewardData> list = DataUtil.ParseRangeRewardConfig(m_config.RewardShow);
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
		if (!m_config.ConfigEmpty())
		{
			m_txtCostNum.color = m_costNumNormalColor;
			bool flag = m_config.configType == DungeonEntrustConfig.EConfigType.MaterialEntrust || m_config.configType == DungeonEntrustConfig.EConfigType.MainEntrust;
			StaminaBoxSystemType staminaBoxSystemType = ((m_singleMode || m_config.configType != DungeonEntrustConfig.EConfigType.MaterialEntrust) ? StaminaBoxSystemType.SbstCampaign : StaminaBoxSystemType.SbstMultiCampaign);
			m_isFirst = flag && AzurWorld.DungeonEntrustManager.IsDungeonFirstRewardFree(m_config.DungeonId, staminaBoxSystemType);
			m_goStaminaCost.Value = !m_isFirst;
			m_goFirstNoCost.Value = m_isFirst;
			if (!m_isFirst)
			{
				m_imgCostIcon.LoadSprite(m_config.StaminaIcon);
				m_txtCostNum.text = m_config.Stamina.ToString();
				int num = _GetCurrentCostCurrency();
				m_txtCostNum.color = ((m_config.configType == DungeonEntrustConfig.EConfigType.CriseConfrontation && num < m_config.Stamina) ? CostNumInsufficientColor : m_costNumNormalColor);
			}
		}
	}

	private int _GetCurrentCostCurrency()
	{
		int t = 3;
		if (m_config.configType == DungeonEntrustConfig.EConfigType.CriseConfrontation && m_config.crisiscrusadeCfg != null && m_config.crisiscrusadeCfg.stamina != null && m_config.crisiscrusadeCfg.stamina.Count > 0)
		{
			t = m_config.crisiscrusadeCfg.stamina.get_Item(0);
		}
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
			CellBasicItem cellBasicItem = m_rewardTable.Spawn(cell.gameObject, id);
			RangeRewardData rangeRewardData = m_rewardDataList.get_Item(id);
			cellBasicItem.SetDataContent(new CellBasicItemParams
			{
				itemType = rangeRewardData.itemType,
				itemId = rangeRewardData.itemId,
				itemNum = 0,
				noReddot = true,
				qualityLineActive = true
			}, id);
			if (!string.IsNullOrEmpty(rangeRewardData.itemNumTxt))
			{
				cellBasicItem.SetNumInfo(rangeRewardData.itemNumTxt);
			}
		}
	}

	private float OnDungeonEntrustRewardListGetCellSize(LScrollRect tableView, LTableViewCell cell)
	{
		if (!(m_rewardCellStableSize > 0f))
		{
			return cell.GetSize(tableView).get_Item((int)tableView.direction);
		}
		return m_rewardCellStableSize;
	}

	private float GetDungeonEntrustRewardListStableCellSize()
	{
		LTableViewCell[] array = m_listReward?.TableViewCellList;
		if (array == null || array.Length == 0 || array[0] == null)
		{
			return 0f;
		}
		return array[0].GetRealSize(m_listReward).get_Item((int)m_listReward.direction);
	}

	private void _RefreshDifficultyList()
	{
		if (!m_config.ConfigEmpty())
		{
			m_showDungeonMatIds.Clear();
			m_curDiffIndex = -1;
			m_config.GetDungeonIds(m_showDungeonMatIds, ref m_curDiffIndex);
			m_listDifficulty.totalCount = m_showDungeonMatIds.Count;
			m_listDifficulty.ReloadData(isReload: true);
		}
	}

	private void OnListDiffAddCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_showDungeonMatIds.Count)
		{
			CellDungeonMaterialDifficulty cellDungeonMaterialDifficulty = m_difficultyTable.Spawn(go, index);
			if (m_config.configType == DungeonEntrustConfig.EConfigType.WeeklyBoss)
			{
				cellDungeonMaterialDifficulty.Refresh(m_showDungeonMatIds.get_Item(index), index, _OnSelectDifficultyChange, index == m_showDungeonMatIds.Count - 1, isWeekly: true);
			}
			else
			{
				cellDungeonMaterialDifficulty.Refresh(m_showDungeonMatIds.get_Item(index), index, _OnSelectDifficultyChange, index == m_showDungeonMatIds.Count - 1);
			}
			cellDungeonMaterialDifficulty.SetSelect(index == m_curDiffIndex);
		}
	}

	private void _OnSelectDifficultyChange(int index)
	{
		if (index == m_curDiffIndex)
		{
			return;
		}
		int dungeonId = m_showDungeonMatIds.get_Item(index);
		if (m_config.RefreshSelected(dungeonId))
		{
			if (m_curDiffIndex >= 0)
			{
				m_difficultyTable.GetCellByIndex(m_curDiffIndex)?.SetSelect(select: false);
			}
			m_curDiffIndex = index;
			m_difficultyTable.GetCellByIndex(m_curDiffIndex)?.SetSelect(select: true);
			_RefreshModule();
			m_OnDifficultyChange?.Invoke(index);
		}
	}

	private void _OnClickPrevDifficulty()
	{
		if (m_curDiffIndex > 0)
		{
			m_difficultyTable.GetCellByIndex(m_curDiffIndex - 1)?.PerformClick();
		}
	}

	private void _OnClickNextDifficulty()
	{
		if (m_curDiffIndex >= 0 && m_curDiffIndex < m_showDungeonMatIds.Count - 1)
		{
			m_difficultyTable.GetCellByIndex(m_curDiffIndex + 1)?.PerformClick();
		}
	}

	public void SetData(TDDungeonMaterial materialEntrustCfg, Action<int> onSelectDifficultyChange = null, bool single = false)
	{
		m_singleMode = single;
		m_OnDifficultyChange = onSelectDifficultyChange;
		m_config = new DungeonEntrustConfig(materialEntrustCfg);
		_RefreshDifficultyList();
		_RefreshModule();
	}

	public void SetData(TDDungeonCrisiscrusade crisiscrusadeCfg, Action<int> onSelectDifficultyChange = null, bool single = false)
	{
		m_singleMode = single;
		m_OnDifficultyChange = onSelectDifficultyChange;
		m_config = new DungeonEntrustConfig(crisiscrusadeCfg);
		_RefreshDifficultyList();
		_RefreshModule();
	}

	public void SetData(TDDungeonWeekly weeklyBossCfg, Action<int> onSelectDifficultyChange = null, bool single = false)
	{
		m_singleMode = single;
		m_OnDifficultyChange = onSelectDifficultyChange;
		m_config = new DungeonEntrustConfig(weeklyBossCfg);
		_RefreshDifficultyList();
		_RefreshModule();
	}

	public void SetData(TDDungeonEntrust mainEntrustCfg, Action<int> onSelectDifficultyChange = null, bool single = false)
	{
		m_singleMode = single;
		m_OnDifficultyChange = onSelectDifficultyChange;
		m_config = new DungeonEntrustConfig(mainEntrustCfg);
		_RefreshDifficultyList();
		_RefreshModule();
	}

	public void SetActiveSelectBtn(bool active)
	{
		m_multiShowDifficultyChange = active;
		m_activeSelectBtn.Value = active;
	}

	private void _OnClickSelect()
	{
		m_onClickSelect?.Invoke();
	}

	public void SetOnClickSelect(Action onClickSelect)
	{
		m_onClickSelect = onClickSelect;
	}

	public bool ConfigEmpty()
	{
		return m_config.ConfigEmpty();
	}
}
