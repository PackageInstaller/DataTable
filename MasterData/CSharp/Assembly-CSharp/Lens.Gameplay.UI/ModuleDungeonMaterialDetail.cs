using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleDungeonMaterialDetail : UIModule
{
	protected const string TEXT_NAME = "text_name";

	protected const string TEXT_STAMINA_COST = "text_stamina_cost";

	protected const string ON_CLICK_SINGLE = "on_click_single";

	protected const string ON_CLICK_MULTIPLE = "on_click_multiple";

	protected const string IMG_STAMINA = "img_stamina";

	protected const string TXT_COST_DESC = "txt_costDesc";

	protected const string GO_COST_STAMINA = "go_costStamina";

	protected const string ON_CLICK_PREV_DIFFICULTY = "on_click_prev_difficulty";

	protected const string ON_CLICK_NEXT_DIFFICULTY = "on_click_next_difficulty";

	protected const string LIST_REWARD_PREVIEW = "list_rewardPreview";

	protected LTextMeshProUGUIBinderWrap<string> m_textName;

	protected LTextMeshProUGUIBinderWrap<string> m_textStaminaCost;

	protected LButtonBinderWrap<UnityAction> m_onClickSingle;

	protected LButtonBinderWrap<UnityAction> m_onClickMultiple;

	protected LImageBinderWrap<string> m_imgStamina;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCostDesc;

	protected GameObjectBinderWrapBool m_goCostStamina;

	protected LButtonBinderWrap<UnityAction> m_onClickPrevDifficulty;

	protected LButtonBinderWrap<UnityAction> m_onClickNextDifficulty;

	protected LTableViewBinderWrapTable m_listRewardPreview;

	private UnityAction<GameObject, int, bool, CellBasicItem> m_list_rewardPreview_CellBasicItem_action;

	private TableComponent<CellBasicItem> m_list_rewardPreviewCellBasicItemTable;

	protected const string BTN_PREV_DIFFICULTY = "btn_prev_difficulty";

	protected const string BTN_NEXT_DIFFICULTY = "btn_next_difficulty";

	protected const string LIST_DIFFICULTY = "list_difficulty";

	protected const string LIST_STARS = "list_stars";

	protected LButton m_btnPrevDifficulty;

	protected LButton m_btnNextDifficulty;

	protected LList m_listDifficulty;

	protected LList m_listStars;

	private const int CONDITION_COUNT = 3;

	private TableComponent<CellDungeonMaterialDifficulty> m_diffTaleCom;

	private TableComponent<CellDungeonMaterialStarInfo> m_starsTaleCom;

	private Action<int> m_onDungeonMaterialChanged;

	private TDDungeonMaterialType m_curTypeConfig;

	private int m_jumpDungeonMatId;

	private int m_curDungeonMatIndex;

	private TDDungeonMaterial m_curDungeonMatConfig;

	private bool m_defaultSelectDirty;

	private int m_curIndex;

	private int m_typeId;

	private List<int> m_showDungeonMatIds;

	private Dictionary<int, List<CellDungeonMaterialStarInfoParam>> m_starInfoCache;

	private Dictionary<int, List<RangeRewardData>> m_rewardPreviewCache;

	private void AddlistRewardPreviewAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellBasicItem1")
		{
			CellBasicItem arg = m_list_rewardPreviewCellBasicItemTable.Spawn(go, index);
			m_list_rewardPreview_CellBasicItem_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnPrevDifficulty = bind.GetComponent<LButton>("btn_prev_difficulty");
		m_btnNextDifficulty = bind.GetComponent<LButton>("btn_next_difficulty");
		m_listDifficulty = bind.GetComponent<LList>("list_difficulty");
		m_listStars = bind.GetComponent<LList>("list_stars");
		m_textName = new LTextMeshProUGUIBinderWrap<string>("text_name", bind);
		m_textStaminaCost = new LTextMeshProUGUIBinderWrap<string>("text_stamina_cost", bind);
		m_onClickSingle = new LButtonBinderWrap<UnityAction>("on_click_single", bind);
		m_onClickMultiple = new LButtonBinderWrap<UnityAction>("on_click_multiple", bind);
		m_imgStamina = new LImageBinderWrap<string>("img_stamina", bind);
		m_txtCostDesc = new LTextMeshProUGUIBinderWrap<string>("txt_costDesc", bind);
		m_goCostStamina = new GameObjectBinderWrapBool("go_costStamina", bind);
		m_onClickPrevDifficulty = new LButtonBinderWrap<UnityAction>("on_click_prev_difficulty", bind);
		m_onClickNextDifficulty = new LButtonBinderWrap<UnityAction>("on_click_next_difficulty", bind);
		m_listRewardPreview = new LTableViewBinderWrapTable("list_rewardPreview", bind);
		m_list_rewardPreviewCellBasicItemTable = AddComponent<TableComponent<CellBasicItem>>();
		m_listRewardPreview.SetOnAddAction(AddlistRewardPreviewAction);
	}

	public override void Created()
	{
		m_onClickPrevDifficulty.Add = _OnClickPrevDifficulty;
		m_onClickNextDifficulty.Add = _OnClickNextDifficulty;
		m_onClickSingle.Add = _OnClickSingle;
		m_onClickMultiple.Add = _OnClickMultiple;
		LList listDifficulty = m_listDifficulty;
		listDifficulty.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listDifficulty.onAddHandler, new Action<GameObject, int, bool>(_OnListDiffAddCell));
		LList listStars = m_listStars;
		listStars.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listStars.onAddHandler, new Action<GameObject, int, bool>(_OnListStarAddCell));
		m_showDungeonMatIds = new List<int>();
		m_starInfoCache = new Dictionary<int, List<CellDungeonMaterialStarInfoParam>>();
		m_rewardPreviewCache = new Dictionary<int, List<RangeRewardData>>();
		m_list_rewardPreview_CellBasicItem_action = OnRewardPreviewAdd;
		m_diffTaleCom = AddComponent<TableComponent<CellDungeonMaterialDifficulty>>();
		m_starsTaleCom = AddComponent<TableComponent<CellDungeonMaterialStarInfo>>();
	}

	public override void OnClose()
	{
		m_onClickPrevDifficulty.Remove = _OnClickPrevDifficulty;
		m_onClickNextDifficulty.Remove = _OnClickNextDifficulty;
		m_onClickSingle.Remove = _OnClickSingle;
		m_onClickMultiple.Remove = _OnClickMultiple;
		LList listDifficulty = m_listDifficulty;
		listDifficulty.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listDifficulty.onAddHandler, new Action<GameObject, int, bool>(_OnListDiffAddCell));
		LList listStars = m_listStars;
		listStars.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listStars.onAddHandler, new Action<GameObject, int, bool>(_OnListStarAddCell));
		if (m_defaultSelectDirty && m_curDungeonMatConfig != null)
		{
			AzurWorld.DungeonEntrustManager.SetMatTypeDefaultSelect(m_curDungeonMatConfig.type, m_curDungeonMatConfig.id);
		}
		foreach (List<CellDungeonMaterialStarInfoParam> value in m_starInfoCache.Values)
		{
			foreach (CellDungeonMaterialStarInfoParam item in value)
			{
				ClassManager.Free(item);
			}
		}
		m_starInfoCache = null;
		m_rewardPreviewCache = null;
		m_showDungeonMatIds = null;
		base.OnClose();
	}

	public void SetChangeCallback(Action<int> onDungeonMaterialChanged)
	{
		m_onDungeonMaterialChanged = onDungeonMaterialChanged;
	}

	public void Refresh(int typeId, int tagId, int jumpDungeonMaterialId = 0)
	{
		m_curTypeConfig = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(typeId);
		if (!(m_curTypeConfig == null))
		{
			_ClearData();
			int matTypeDefaultSelect = AzurWorld.DungeonEntrustManager.GetMatTypeDefaultSelect(typeId);
			TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(jumpDungeonMaterialId);
			bool flag = data != null && data.type == typeId && AzurWorld.DungeonEntrustManager.IsDungeonMaterialDiffUnlock(jumpDungeonMaterialId);
			m_jumpDungeonMatId = (flag ? jumpDungeonMaterialId : matTypeDefaultSelect);
			m_defaultSelectDirty = flag && matTypeDefaultSelect != jumpDungeonMaterialId;
			m_typeId = tagId;
			_Refresh();
		}
	}

	private void _ClearData()
	{
		if (m_defaultSelectDirty && m_curDungeonMatConfig != null)
		{
			AzurWorld.DungeonEntrustManager.SetMatTypeDefaultSelect(m_curDungeonMatConfig.type, m_curDungeonMatConfig.id);
		}
		m_defaultSelectDirty = false;
		m_curIndex = -1;
		m_curDungeonMatConfig = default;
		m_showDungeonMatIds.Clear();
	}

	private void _Refresh()
	{
		_RefreshDungeonMaterialList();
		_RefreshDungeonMaterial();
	}

	private void _RefreshDungeonMaterialList()
	{
		List<int> dungeonMaterialList = AzurWorld.DungeonEntrustManager.GetDungeonMaterialList(m_curTypeConfig.tagId, m_curTypeConfig.id);
		if (dungeonMaterialList == null || dungeonMaterialList.Count <= 0)
		{
			return;
		}
		int count = dungeonMaterialList.Count;
		int num = int.MinValue;
		int num2 = -1;
		for (int i = 0; i < count; i++)
		{
			TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(dungeonMaterialList.get_Item(i));
			if (!(data == null) && AzurWorld.ConditionMgr.CheckCond(data.showCondition))
			{
				int count2 = m_showDungeonMatIds.Count;
				bool flag = AzurWorld.DungeonEntrustManager.IsDungeonMaterialDiffUnlock(data.id);
				if (flag && data.diff > num)
				{
					num = data.diff;
					num2 = count2;
				}
				if (flag && data.id == m_jumpDungeonMatId)
				{
					m_curDungeonMatConfig = data;
					m_curIndex = count2;
				}
				m_showDungeonMatIds.Add(data.id);
			}
		}
		if (m_showDungeonMatIds.Count > 0)
		{
			if (m_curIndex < 0 && num2 >= 0)
			{
				m_curIndex = num2;
				m_curDungeonMatConfig = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(m_showDungeonMatIds.get_Item(m_curIndex));
			}
			m_listDifficulty.totalCount = m_showDungeonMatIds.Count;
			m_listDifficulty.ReloadData(isReload: true);
		}
	}

	private void _RefreshDungeonMaterial()
	{
		if (!(m_curDungeonMatConfig == null))
		{
			m_textName.Value = m_curDungeonMatConfig.name.value;
			bool flag = AzurWorld.DungeonEntrustManager.IsDungeonMaterialFirstRewardFree(m_curDungeonMatConfig.id);
			m_txtCostDesc.Value = TDWordsTable.GetValue(flag ? "ui_commission_first_reward_free" : "ui_repeat_event_reward_cost");
			m_goCostStamina.Value = !flag;
			m_textStaminaCost.Value = m_curDungeonMatConfig.stamina.ToString();
			_RefreshStarList();
			_RefreshRewardPreview();
		}
	}

	private void _RefreshStarList()
	{
		if (m_starInfoCache.TryGetValue(m_curDungeonMatConfig.id, out var value))
		{
			m_listStars.totalCount = value.Count;
			m_listStars.ReloadData(isReload: true);
			return;
		}
		value = new List<CellDungeonMaterialStarInfoParam>(3);
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(m_curDungeonMatConfig.dungeonId);
		if (data == null)
		{
			return;
		}
		List<uint> list = AzurWorld.DungeonEntrustManager.DungeonStarCompleteList(m_curDungeonMatConfig.id);
		int num = Math.Min(3, data.challengeDes.Count);
		for (int i = 0; i < num; i++)
		{
			CellDungeonMaterialStarInfoParam cellDungeonMaterialStarInfoParam = ClassManager.Get<CellDungeonMaterialStarInfoParam>();
			cellDungeonMaterialStarInfoParam.OnReset();
			cellDungeonMaterialStarInfoParam.desc = data.challengeDes.get_Item(i).value;
			cellDungeonMaterialStarInfoParam.complete = list != null && i < list.Count && list.get_Item(i) == 1;
			List<RewardData> list2 = i switch
			{
				0 => DataUtil.ParseRewardConfig(m_curDungeonMatConfig.starRewardShow1), 
				1 => DataUtil.ParseRewardConfig(m_curDungeonMatConfig.starRewardShow2), 
				2 => DataUtil.ParseRewardConfig(m_curDungeonMatConfig.starRewardShow3), 
			};
			if (list2 != null && list2.Count > 0)
			{
				cellDungeonMaterialStarInfoParam.rewardCountStr = list2.get_Item(0).itemNum.ToString();
				cellDungeonMaterialStarInfoParam.rewardIcon = AzurWorld.ItemMgr.getItemConfig(list2.get_Item(0).itemType, list2.get_Item(0).itemId)?.icon ?? string.Empty;
				cellDungeonMaterialStarInfoParam.useUIStateController = true;
				value.Add(cellDungeonMaterialStarInfoParam);
			}
		}
		m_starInfoCache.Add(m_curDungeonMatConfig.id, value);
		m_listStars.totalCount = value.Count;
		m_listStars.ReloadData(isReload: true);
	}

	private void _RefreshRewardPreview()
	{
		if (m_rewardPreviewCache.TryGetValue(m_curDungeonMatConfig.id, out var value))
		{
			m_listRewardPreview.Count = value.Count;
			return;
		}
		value = new List<RangeRewardData>(DataUtil.ParseRangeRewardConfig(m_curDungeonMatConfig.rewardShow));
		m_rewardPreviewCache.Add(m_curDungeonMatConfig.id, value);
		m_listRewardPreview.Count = value.Count;
	}

	private void OnRewardPreviewAdd(GameObject go, int index, bool isAnim, CellBasicItem cell)
	{
		if (cell != null && !(m_curDungeonMatConfig == null) && m_rewardPreviewCache.TryGetValue(m_curDungeonMatConfig.id, out var value) && index >= 0 && index < value.Count)
		{
			RangeRewardData rangeRewardData = value.get_Item(index);
			cell.SetDataContent(new CellBasicItemParams
			{
				itemType = rangeRewardData.itemType,
				itemId = rangeRewardData.itemId,
				itemNum = 0,
				noReddot = true,
				qualityLineActive = true
			}, index);
			if (!string.IsNullOrEmpty(rangeRewardData.itemNumTxt))
			{
				cell.SetNumInfo(rangeRewardData.itemNumTxt);
			}
		}
	}

	private void _OnClickPrevDifficulty()
	{
		if (m_curIndex > 0)
		{
			m_diffTaleCom.GetCellByIndex(m_curIndex - 1)?.PerformClick();
		}
	}

	private void _OnClickNextDifficulty()
	{
		if (m_curIndex >= 0 && m_curIndex < m_showDungeonMatIds.Count - 1)
		{
			m_diffTaleCom.GetCellByIndex(m_curIndex + 1)?.PerformClick();
		}
	}

	private void _OnListDiffAddCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index <= m_showDungeonMatIds.Count)
		{
			CellDungeonMaterialDifficulty cellDungeonMaterialDifficulty = m_diffTaleCom.Spawn(go, index);
			cellDungeonMaterialDifficulty.Refresh(m_showDungeonMatIds.get_Item(index), index, _OnSelectDungeonMaterialChange, index == m_showDungeonMatIds.Count - 1);
			cellDungeonMaterialDifficulty.SetSelect(index == m_curIndex);
		}
	}

	private void _OnListStarAddCell(GameObject go, int index, bool isAnim)
	{
		if (m_starInfoCache.TryGetValue(m_curDungeonMatConfig.id, out var value) && index >= 0 && index <= m_showDungeonMatIds.Count)
		{
			CellDungeonMaterialStarInfo cellDungeonMaterialStarInfo = m_starsTaleCom.Spawn(go, index);
			cellDungeonMaterialStarInfo.Refresh(value.get_Item(index));
			cellDungeonMaterialStarInfo.SetLastState(index == m_listStars.totalCount - 1);
		}
	}

	private void _OnClickSingle()
	{
		if (m_curDungeonMatConfig == null || (m_typeId == 3 && !AzurWorld.AccessoryMgr.CheckInventorySpaceAndShowTip()))
		{
			return;
		}
		if (StoreManager.GetStore<MultiTeamStore>().GetLevelId() > 0)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			string value = TDWordsTable.GetValue("dungeon_crisiscrusade_team_tips");
			pageCommonTipParams.txtContent = value;
			pageCommonTipParams.confirmCallback = () =>
			{
				StoreManager.GetStore<MultiTeamStore>().ReqExitTeam(isLeader: false, () =>
				{
					_OnStartSingle();
				});
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			_OnStartSingle();
		}
	}

	private void _OnStartSingle()
	{
		if (!(m_curDungeonMatConfig == null))
		{
			UIManager.Open<PageDungeonMaterialEntrustDetail>(new PageDungeonMaterialEntrustDetailUIOption
			{
				DungeonMaterialEntrustId = m_curDungeonMatConfig.id,
				OnDungeonMaterialChanged = _OnSelectDungeonMaterialChange
			});
		}
	}

	private void _OnClickMultiple()
	{
		if (m_curIndex < 0 || m_curIndex >= m_showDungeonMatIds.Count || (m_typeId == 3 && !AzurWorld.AccessoryMgr.CheckInventorySpaceAndShowTip()))
		{
			return;
		}
		int num = m_showDungeonMatIds.get_Item(m_curIndex);
		MultiTeamStore store = StoreManager.GetStore<MultiTeamStore>();
		if (store.GetLevelId() > 0 && store.GetLevelId() != num)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			string value = TDWordsTable.GetValue("dungeon_crisiscrusade_team_tips");
			pageCommonTipParams.txtContent = value;
			pageCommonTipParams.confirmCallback = () =>
			{
				StoreManager.GetStore<MultiTeamStore>().ReqExitTeam(isLeader: false, () =>
				{
					_OnStartMultiple();
				});
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			_OnStartMultiple();
		}
	}

	private void _OnStartMultiple()
	{
		if (m_curIndex >= 0 && m_curIndex < m_showDungeonMatIds.Count)
		{
			int num = m_showDungeonMatIds.get_Item(m_curIndex);
			AzurWorld.DungeonEntrustManager.store.SetCurChallenge(EDungeonEntrustChallengeType.MultiMaterial, num);
			AzurWorld.MultiTeamMgr.OpenDungeonMaterialMultipleTeamPage(num);
		}
	}

	private void _OnSelectDungeonMaterialChange(int index)
	{
		if (index != m_curIndex)
		{
			if (m_curIndex >= 0)
			{
				m_diffTaleCom.GetCellByIndex(m_curIndex)?.SetSelect(select: false);
			}
			m_curIndex = index;
			m_diffTaleCom.GetCellByIndex(m_curIndex)?.SetSelect(select: true);
			int num = m_showDungeonMatIds.get_Item(index);
			m_curDungeonMatConfig = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(num);
			_RefreshDungeonMaterial();
			m_onDungeonMaterialChanged?.Invoke(num);
			AzurWorld.DungeonEntrustManager.SetMatTypeDefaultSelect(m_curDungeonMatConfig.type, m_curDungeonMatConfig.id, write: false);
			m_defaultSelectDirty = true;
		}
	}
}
