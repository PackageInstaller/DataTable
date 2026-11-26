using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageMultipleTeamChangeLevel")]
public class PageMultipleTeamChangeLevel : Page
{
	private const string ON_CLICK_CLOSE = "on_click_close";

	private const string ON_CLICK_BG = "on_click_bg";

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private LButtonBinderWrap<UnityAction> m_onClickBg;

	private const string TABLE_TAG = "table_tag";

	private const string DYNAMIC_LEVEL_LIST = "dynamic_levelList";

	private LTableView m_tableTag;

	private LDynamicModule m_dynamicLevelList;

	private const string DEFAULT_AREA = "TypeList";

	private const int MAX_CANNOT_SCROLL_TAB_COUNT = 5;

	private const string LEVEL_MODULE_NAME = "ModuleMultipleTeamLevelList_{0}";

	private const string LEVEL_MODULE_ASSET_NAME = "UI/Pages/MultipleTeam/moduleMultipleTeamLevelList.prefab";

	private PageMultipleTeamChangeLevelParam m_param;

	private TableComponent<CellMultipleTeamChangeLevelTab> m_tabTable;

	private int m_curIndex;

	private Dictionary<int, string> m_indexToModuleName;

	private bool m_playShowAnimOnReady;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tableTag = bind.GetComponent<LTableView>("table_tag");
		m_dynamicLevelList = bind.GetComponent<LDynamicModule>("dynamic_levelList");
		m_onClickClose = new LButtonBinderWrap<UnityAction>("on_click_close", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("on_click_bg", bind);
	}

	public override void Created()
	{
		m_tabTable = AddComponent<TableComponent<CellMultipleTeamChangeLevelTab>>();
		m_indexToModuleName = new Dictionary<int, string>();
		m_onClickClose.Add = _OnClickClose;
		m_onClickBg.Add = _OnClickClose;
		LTableView tableTag = m_tableTag;
		tableTag.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableTag.cellOnUseDelegate, new CellOnUseDelegate(_OnTagTableAddCell));
		m_param = options as PageMultipleTeamChangeLevelParam;
		if (m_param != null)
		{
			m_curIndex = m_param.defaultTabIndex;
		}
		navigationBinding.TrySetConfigDefaultSelectedIndex("TypeList", 0, m_curIndex);
	}

	public override void OnClose()
	{
		m_onClickClose.Remove = _OnClickClose;
		m_onClickBg.Remove = _OnClickClose;
		LTableView tableTag = m_tableTag;
		tableTag.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(tableTag.cellOnUseDelegate, new CellOnUseDelegate(_OnTagTableAddCell));
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		_RefreshTabList();
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.InterruptMatching);
	}

	private void _RefreshTabList()
	{
		if (m_param?.tabNameList != null)
		{
			int count = m_param.tabNameList.Count;
			m_tableTag.disableScroll = count <= 5;
			m_tableTag.totalCount = count;
			m_tableTag.ReloadData(m_curIndex);
			_RefreshLevelList();
		}
	}

	private void _RefreshLevelList(bool playShowAnim = false)
	{
		if (m_param?.levelList != null)
		{
			m_playShowAnimOnReady = playShowAnim;
			m_dynamicLevelList.SetCurrentModule<ModuleMultipleTeamLevelList>(this, _GetLevelModuleName(m_curIndex), "UI/Pages/MultipleTeam/moduleMultipleTeamLevelList.prefab", ELPrefabLoadType.ForceSync, _OnLevelModuleReady);
		}
	}

	private string _GetLevelModuleName(int index)
	{
		if (!m_indexToModuleName.TryGetValue(index, out var value))
		{
			value = StringTool.Format("ModuleMultipleTeamLevelList_{0}", index);
			m_indexToModuleName.Add(index, value);
		}
		return value;
	}

	private void _OnClickClose()
	{
		UIManager.Close(name);
	}

	private void _OnTagTableAddCell(LTableViewCell cell, bool isReload, bool isAnim)
	{
		int id = cell.id;
		if (id >= 0 && id < m_param.tabNameList.Count)
		{
			CellMultipleTeamChangeLevelTab cellMultipleTeamChangeLevelTab = m_tabTable.Spawn(cell.gameObject, id);
			cellMultipleTeamChangeLevelTab.Refresh(m_param.tabNameList.get_Item(id), id, _OnTabSelect);
			cellMultipleTeamChangeLevelTab.SetSelect(id == m_curIndex);
		}
	}

	private void _OnTabSelect(int index)
	{
		if (index != m_curIndex)
		{
			if (m_curIndex >= 0)
			{
				m_tabTable.GetCellByIndex(m_curIndex).SetSelect(selected: false);
			}
			m_curIndex = index;
			m_tabTable.GetCellByIndex(m_curIndex).SetSelect(selected: true);
			_RefreshLevelList(playShowAnim: true);
		}
	}

	private void _OnLevelModuleReady(ModuleMultipleTeamLevelList module)
	{
		if (m_param.levelList.Count > m_curIndex)
		{
			int defaultTabIndex = ((m_curIndex == m_param.defaultTabIndex && m_param.defaultLevelIndex >= 0) ? m_param.defaultLevelIndex : 0);
			module.Refresh(m_param.levelList.get_Item(m_curIndex), m_param.systemId, defaultTabIndex);
			if (m_curIndex == m_param.defaultTabIndex && m_param.defaultLevelIndex >= 0)
			{
				m_param.defaultLevelIndex = -1;
			}
			if (m_playShowAnimOnReady)
			{
				m_playShowAnimOnReady = false;
				module.PlayLevelItemShowAnim();
			}
		}
	}
}
