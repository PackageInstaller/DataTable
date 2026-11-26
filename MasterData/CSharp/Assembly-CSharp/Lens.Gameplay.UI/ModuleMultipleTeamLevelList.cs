using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleMultipleTeamLevelList : UIModule
{
	protected const string TABLE_LEVEL = "table_level";

	protected const string ANIM_SHOW = "anim_show";

	protected LTableView m_tableLevel;

	protected Animation m_animShow;

	private TableComponent<CellMultipleTeamLevelItem> m_levelItemTable;

	private TableComponent<cellMultipleTeamCrisiscrusadeLevelItem> m_crisiscrusadeItemTable;

	private List<CellMultipleTeamLevelItemParam> m_levelParamList;

	private int m_systemId;

	private const string AnimNameLevelItemShow = "anim_multipleteamlevelItem_show";

	public override void BindComponent()
	{
		base.BindComponent();
		m_tableLevel = bind.GetComponent<LTableView>("table_level");
		m_animShow = bind.GetComponent<Animation>("anim_show");
	}

	public override void Created()
	{
		LTableView tableLevel = m_tableLevel;
		tableLevel.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableLevel.cellOnUseDelegate, new CellOnUseDelegate(_OnLevelTableAddCell));
		m_tableLevel.getCellReuseIdentifierDelegate = _GetLevelCellReuseIdentifier;
		m_tableLevel.scrollbar.direction = Scrollbar.Direction.BottomToTop;
		m_levelItemTable = AddComponent<TableComponent<CellMultipleTeamLevelItem>>();
		m_crisiscrusadeItemTable = AddComponent<TableComponent<cellMultipleTeamCrisiscrusadeLevelItem>>();
	}

	public override void OnClose()
	{
		LTableView tableLevel = m_tableLevel;
		tableLevel.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(tableLevel.cellOnUseDelegate, new CellOnUseDelegate(_OnLevelTableAddCell));
		m_tableLevel.getCellReuseIdentifierDelegate = null;
		base.OnClose();
	}

	public override void OnHide()
	{
		base.OnHide();
		navigationBinding.enabled = false;
		inputActionBinding.enabled = false;
	}

	public override void OnShow()
	{
		base.OnShow();
		navigationBinding.enabled = true;
		inputActionBinding.enabled = true;
	}

	public void Refresh(List<CellMultipleTeamLevelItemParam> levelParamList, int systemId, int defaultTabIndex = 0)
	{
		if (m_levelParamList == null)
		{
			m_levelParamList = levelParamList;
			m_systemId = systemId;
			m_tableLevel.totalCount = m_levelParamList.Count;
			m_tableLevel.ReloadData(defaultTabIndex, fillViewRect: true, refreshImmediately: true);
		}
	}

	private void _OnLevelTableAddCell(LTableViewCell cell, bool isReload, bool isAnim)
	{
		int id = cell.id;
		if (id >= 0)
		{
			if (m_systemId == 1733)
			{
				m_crisiscrusadeItemTable.Spawn(cell.gameObject, id).Refresh(m_levelParamList.get_Item(id), m_systemId);
			}
			else
			{
				m_levelItemTable.Spawn(cell.gameObject, id).Refresh(m_levelParamList.get_Item(id));
			}
		}
	}

	private string _GetLevelCellReuseIdentifier(int index)
	{
		LTableViewCell[] tableViewCellList = m_tableLevel.TableViewCellList;
		if (tableViewCellList == null || tableViewCellList.Length == 0)
		{
			return null;
		}
		if (m_systemId == 1733 && tableViewCellList.Length > 1)
		{
			return tableViewCellList[1].reuseIdentifier;
		}
		return tableViewCellList[0].reuseIdentifier;
	}

	public void PlayLevelItemShowAnim()
	{
		m_animShow?.Rewind();
		m_animShow?.Play("anim_multipleteamlevelItem_show");
	}
}
