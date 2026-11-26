using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class cellMultipleTeamCrisiscrusadeLevelItem : UIModule
{
	protected const string TEXT_NAME = "text_name";

	protected const string ON_CLICK_CHANGE = "on_click_change";

	protected const string ACTIVE_REWARD_TABLE = "active_reward_table";

	protected const string ACTIVE_DIFF_LIST = "active_diff_list";

	protected const string IMG_COIN = "img_coin";

	protected const string TXT_COST_COIN = "txt_costCoin";

	protected const string TXT_BOSS_LEVEL = "txt_bossLevel";

	protected const string TXT_BOSS_NAME = "txt_bossName";

	protected const string BTN_DETAIL = "btn_detail";

	protected const string IMG_BOSS_ICON = "img_bossIcon";

	protected const string RECT_BOSS_ICON = "rect_bossIcon";

	protected LTextMeshProUGUIBinderWrap<string> m_textName;

	protected LButtonBinderWrap<UnityAction> m_onClickChange;

	protected GameObjectBinderWrapBool m_activeRewardTable;

	protected GameObjectBinderWrapBool m_activeDiffList;

	protected LImageBinderWrap<string> m_imgCoin;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCostCoin;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBossLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBossName;

	protected LButtonBinderWrap<UnityAction> m_btnDetail;

	protected LImageBinderWrap<string> m_imgBossIcon;

	private const string BTN_GAMEPAD_SUBMIT = "btn_gamepad_submit";

	protected const string TABLE_REWARD = "table_reward";

	protected const string LIST_DIFF = "list_diff";

	protected const string LIST_ELEMENT = "list_element";

	protected LTableView m_tableReward;

	protected LList m_listDiff;

	protected LList m_listElement;

	protected LButton m_btnGamepadSubmit;

	private CellMultipleTeamLevelItemParam m_param;

	private Transform m_rectBossIcon;

	private int m_systemId;

	private Vector3 m_originOffsetAndScale;

	private TableComponent<CellIconBag> m_rewardTable;

	private int m_totalRewardCount;

	private int m_rangeRewardCount;

	private int m_rewardCount;

	private CellMultipleTeamDiffItemParam m_curDiffParam;

	private TableComponent<CellMultipleTeamDiffItem> m_diffTable;

	private int m_curDiffIndex;

	private List<int> m_recommendElementList;

	private bool m_submitted;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnGamepadSubmit = bind.GetComponent<LButton>("btn_gamepad_submit");
		m_tableReward = bind.GetComponent<LTableView>("table_reward");
		m_listDiff = bind.GetComponent<LList>("list_diff");
		m_listElement = bind.GetComponent<LList>("list_element");
		m_textName = new LTextMeshProUGUIBinderWrap<string>("text_name", bind);
		m_onClickChange = new LButtonBinderWrap<UnityAction>("on_click_change", bind);
		m_activeRewardTable = new GameObjectBinderWrapBool("active_reward_table", bind);
		m_activeDiffList = new GameObjectBinderWrapBool("active_diff_list", bind);
		m_imgCoin = new LImageBinderWrap<string>("img_coin", bind);
		m_txtCostCoin = new LTextMeshProUGUIBinderWrap<string>("txt_costCoin", bind);
		m_txtBossLevel = new LTextMeshProUGUIBinderWrap<string>("txt_bossLevel", bind);
		m_txtBossName = new LTextMeshProUGUIBinderWrap<string>("txt_bossName", bind);
		m_btnDetail = new LButtonBinderWrap<UnityAction>("btn_detail", bind);
		m_imgBossIcon = new LImageBinderWrap<string>("img_bossIcon", bind);
	}

	public override void Created()
	{
		m_rewardTable = AddComponent<TableComponent<CellIconBag>>();
		m_diffTable = AddComponent<TableComponent<CellMultipleTeamDiffItem>>();
		m_rectBossIcon = bind.Get<Transform>("rect_bossIcon");
		m_recommendElementList = new List<int>();
		if (m_rectBossIcon != null)
		{
			m_originOffsetAndScale = new Vector3(m_rectBossIcon.localPosition.x, m_rectBossIcon.localPosition.y, m_rectBossIcon.localScale.x);
		}
		else
		{
			m_originOffsetAndScale = new Vector3(0f, 0f, 1f);
		}
		m_onClickChange.Add = _OnClickChange;
		m_btnDetail.Add = _OnClickDetail;
		LTableView tableReward = m_tableReward;
		tableReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableReward.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardTableAddCell));
		LList listDiff = m_listDiff;
		listDiff.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listDiff.onAddHandler, new Action<GameObject, int, bool>(_OnDiffListAddCell));
		LList listElement = m_listElement;
		listElement.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listElement.onAddHandler, new Action<GameObject, int, bool>(_OnElementListAddCell));
		m_btnGamepadSubmit?.onSelected.AddListener(_OnSelected);
		m_btnGamepadSubmit?.onDeselected.AddListener(_OnDeselected);
	}

	public override void OnClose()
	{
		m_onClickChange.Remove = _OnClickChange;
		m_btnDetail.Remove = _OnClickDetail;
		LTableView tableReward = m_tableReward;
		tableReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(tableReward.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardTableAddCell));
		LList listDiff = m_listDiff;
		listDiff.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listDiff.onAddHandler, new Action<GameObject, int, bool>(_OnDiffListAddCell));
		LList listElement = m_listElement;
		listElement.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listElement.onAddHandler, new Action<GameObject, int, bool>(_OnElementListAddCell));
		m_btnGamepadSubmit?.onSelected.RemoveAllListeners();
		m_btnGamepadSubmit?.onDeselected.RemoveAllListeners();
		base.OnClose();
	}

	public void Refresh(CellMultipleTeamLevelItemParam param, int systemId)
	{
		m_param = param;
		m_systemId = systemId;
		m_curDiffIndex = m_param.defaultSelectDiffIndex;
		_RefreshDiffList();
		_RefreshDiffInfo();
		_RefreshBossIcon();
	}

	private void _RefreshDiffInfo()
	{
		m_curDiffParam = m_param.diffList.get_Item(m_curDiffIndex);
		m_textName.Value = m_curDiffParam.name;
		_RefreshRecommendElement();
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
		m_activeDiffList.Value = m_systemId != 1733;
		m_curDiffIndex = math.clamp(m_param.defaultSelectDiffIndex, 0, m_param.diffList.Count - 1);
		m_listDiff.totalCount = m_param.diffList.Count;
		m_listDiff.ReloadData(isReload: true);
	}

	private void _RefreshBossIcon()
	{
		if (m_systemId != 1733 || m_curDiffParam == null)
		{
			return;
		}
		TDDungeonCrisiscrusade data = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(m_curDiffParam.id);
		if (data == null)
		{
			return;
		}
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(TDDungeonTable.GetDungeonEnemyBoss(data.dungeonId));
		if (data2 != null)
		{
			m_txtBossName.Value = data2.name.value;
		}
		m_txtBossLevel.Value = "LV." + data.level;
		if (data.stamina.Count >= 2)
		{
			TDCurrency data3 = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(data.stamina.get_Item(0));
			if (data3 != null)
			{
				m_imgCoin.Value = data3.iconSmall[0];
			}
			m_txtCostCoin.Value = data.stamina.get_Item(1).ToString();
		}
		if (data.bossPic != null && data.bossPic.Length != 0)
		{
			m_imgBossIcon.Value = data.bossPic[0];
			if (data.bossPicPos != null && data.bossPicPos.Count >= 3)
			{
				m_rectBossIcon.localPosition = new Vector3(data.bossPicPos.get_Item(0), data.bossPicPos.get_Item(1));
				m_rectBossIcon.localScale = Vector3.one * data.bossPicPos.get_Item(2);
			}
			else
			{
				m_rectBossIcon.localPosition = new Vector3(m_originOffsetAndScale.x, m_originOffsetAndScale.y);
				m_rectBossIcon.localScale = Vector3.one * m_originOffsetAndScale.z;
			}
		}
	}

	private void _RefreshRecommendElement()
	{
		m_recommendElementList.Clear();
		List<int> element = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(TDDungeonTable.GetDungeonEnemyBoss(TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(m_curDiffParam.id).dungeonId)).element;
		if (element == null || element.Count == 0)
		{
			m_listElement.totalCount = 0;
			m_listElement.ReloadData();
		}
		else
		{
			m_recommendElementList.AddRange(element);
			m_listElement.totalCount = m_recommendElementList.Count;
			m_listElement.ReloadData();
		}
	}

	private void _OnClickChange()
	{
		int id = m_param.diffList.get_Item(m_curDiffIndex).id;
		VarList varList = VarList.Get();
		varList.AddInt(id);
		AzurWorld.MultiTeamMgr.DispatchEvent(EPlayerEvent.MultipleTeamChangeLevel, varList);
	}

	private void _OnClickDetail()
	{
		TDDungeonCrisiscrusade data = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(m_curDiffParam.id);
		if (!(data == null))
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("dungeonId", data.dungeonId);
			luaOptions.table.Set("entrustType", 1);
			UIManager.Open("pageEntrustEnemyDetail", luaOptions);
		}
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

	private void _OnElementListAddCell(GameObject go, int index, bool isAnim)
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

	private void _OnSelected()
	{
		if ((bool)navigationBinding)
		{
			navigationBinding.enabled = true;
		}
		if ((bool)inputActionBinding)
		{
			inputActionBinding.enabled = true;
		}
	}

	private void _OnDeselected()
	{
		if (!UIPageAreaStateMachine.instance.isPushing)
		{
			if ((bool)navigationBinding)
			{
				navigationBinding.enabled = false;
			}
			if ((bool)inputActionBinding)
			{
				inputActionBinding.enabled = false;
			}
		}
	}
}
