using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMainEntrustChapter : UIModule
{
	protected const string IMG_DUNGEON_NAME = "img_dungeon_name";

	protected LImageBinderWrap<string> m_imgDungeonName;

	protected const string LIST_DUNGEONS = "list_dungeons";

	protected const string DYNAMIC_BG = "dynamic_bg";

	protected LTableView m_listDungeons;

	protected LDynamicModule m_dynamicBg;

	private const string BG_MODULE_KEY = "ModuleMainEntrustChapterBg";

	private const string BG_ASSET_NAME_FORMAT = "UI/Pages/DungeonEntrust/{0}";

	private TableComponent<CellMainEntrustChapterItem> m_chapterItemCells;

	private bool m_hasInit;

	private bool m_isAllShow;

	private bool m_hasJump;

	private TDDungeonEntrustGroup m_chapterConfig;

	private int m_defaultDungeonId;

	private List<TDDungeonEntrust> m_dungeonList;

	private int m_firstIncompleteIndex = -1;

	private bool m_isAllComplete;

	private Dictionary<int, int> m_targetTaskDict;

	private ModuleMainEntrustChapterBg m_moduleBg;

	private bool m_hasHide;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listDungeons = bind.GetComponent<LTableView>("list_dungeons");
		m_dynamicBg = bind.GetComponent<LDynamicModule>("dynamic_bg");
		m_imgDungeonName = new LImageBinderWrap<string>("img_dungeon_name", bind);
	}

	public override void Created()
	{
		m_chapterItemCells = AddComponent<TableComponent<CellMainEntrustChapterItem>>();
		LTableView listDungeons = m_listDungeons;
		listDungeons.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listDungeons.cellOnUseDelegate, new CellOnUseDelegate(_OnTableViewAddCell));
		m_listDungeons.onValueChanged.AddListener(_OnScrollValueChanged);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, _OnControlSchemeChange);
		_ApplyScaleEffectByControlScheme();
	}

	public override void OnClose()
	{
		LTableView listDungeons = m_listDungeons;
		listDungeons.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listDungeons.cellOnUseDelegate, new CellOnUseDelegate(_OnTableViewAddCell));
		m_listDungeons.onValueChanged.RemoveListener(_OnScrollValueChanged);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, _OnControlSchemeChange);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_hasHide)
		{
			_RefreshItemList();
			m_hasHide = false;
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		m_hasHide = true;
	}

	public void SetData(TDDungeonEntrustGroup groupConfig, Dictionary<int, int> targetTaskDict, int defaultDungeonId = 0)
	{
		if (!m_hasInit && !(groupConfig == null))
		{
			m_chapterConfig = groupConfig;
			m_imgDungeonName.Value = groupConfig.titlePic[0];
			m_defaultDungeonId = defaultDungeonId;
			m_targetTaskDict = targetTaskDict;
			_RefreshItemList();
			_InitBg();
			m_hasInit = true;
		}
	}

	private void _RefreshItemList()
	{
		if (m_chapterConfig == null)
		{
			return;
		}
		if (m_isAllShow)
		{
			_RefreshFirstIncomplete();
			return;
		}
		if (m_dungeonList == null)
		{
			m_dungeonList = new List<TDDungeonEntrust>();
		}
		int count = m_dungeonList.Count;
		m_dungeonList.Clear();
		m_isAllShow = true;
		List<int> dungeonListByGroupId = TDDungeonEntrustTable.GetDungeonListByGroupId(m_chapterConfig.id);
		if (!m_hasJump && m_defaultDungeonId <= 0)
		{
			int lastCompleteDungeonEntrustId = AzurWorld.DungeonEntrustManager.GetLastCompleteDungeonEntrustId();
			m_defaultDungeonId = math.min(lastCompleteDungeonEntrustId + 1, dungeonListByGroupId.get_Item(dungeonListByGroupId.Count - 1));
		}
		int count2 = dungeonListByGroupId.Count;
		int num = -1;
		for (int i = 0; i < count2; i++)
		{
			TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(dungeonListByGroupId.get_Item(i));
			int dungeonEntrustStarNum = AzurWorld.DungeonEntrustManager.GetDungeonEntrustStarNum(data.id);
			if (m_firstIncompleteIndex < 0 && dungeonEntrustStarNum == 0)
			{
				m_firstIncompleteIndex = m_dungeonList.Count;
				m_isAllComplete = false;
			}
			if (!AzurWorld.ConditionMgr.CheckCond(data.taskShow))
			{
				m_isAllShow = false;
				continue;
			}
			if (m_defaultDungeonId > 0 && m_defaultDungeonId == data.id)
			{
				num = m_dungeonList.Count;
			}
			m_dungeonList.Add(data);
		}
		m_defaultDungeonId = 0;
		if (m_firstIncompleteIndex < 0)
		{
			m_firstIncompleteIndex = m_dungeonList.Count - 1;
			m_isAllComplete = true;
		}
		if (count != m_dungeonList.Count)
		{
			m_hasJump = true;
			m_listDungeons.totalCount = m_dungeonList.Count;
			if (num >= 0)
			{
				m_listDungeons.ReloadData(num);
			}
			else
			{
				m_listDungeons.ReloadData();
			}
		}
	}

	private void _RefreshFirstIncomplete()
	{
		if (!m_isAllComplete || (m_firstIncompleteIndex >= 0 && !m_chapterItemCells.TryGetCell(m_firstIncompleteIndex, out var _)))
		{
			return;
		}
		int firstIncompleteIndex = m_firstIncompleteIndex;
		m_firstIncompleteIndex = -1;
		for (int i = firstIncompleteIndex; i < m_dungeonList.Count; i++)
		{
			int dungeonEntrustStarNum = AzurWorld.DungeonEntrustManager.GetDungeonEntrustStarNum(m_dungeonList.get_Item(i).id);
			if (m_firstIncompleteIndex < 0 && dungeonEntrustStarNum == 0)
			{
				m_firstIncompleteIndex = m_dungeonList.Count;
				m_isAllComplete = false;
				break;
			}
		}
		if (m_firstIncompleteIndex < 0)
		{
			m_firstIncompleteIndex = m_dungeonList.Count - 1;
			m_isAllComplete = true;
		}
		m_chapterItemCells.GetCellByIndex(m_firstIncompleteIndex)?.RefreshFirstIncomplete(bFirstIncomplete: true);
	}

	public void OnDetailPageOpen()
	{
		LTableView listDungeons = m_listDungeons;
		if ((object)listDungeons != null)
		{
			listDungeons.SetActive(_active: false);
		}
	}

	public void OnDetailPageClose()
	{
		LTableView listDungeons = m_listDungeons;
		if ((object)listDungeons != null)
		{
			listDungeons.SetActive(_active: true);
		}
	}

	private void _InitBg()
	{
		if (m_moduleBg != null)
		{
			return;
		}
		switch (m_chapterConfig.id)
		{
		case 1:
		case 2:
		case 3:
			m_dynamicBg.SetCurrentModule(this, "ModuleMainEntrustChapterBg", StringTool.Format("UI/Pages/DungeonEntrust/{0}", m_chapterConfig.prefeb), ELPrefabLoadType.ForceSync, (ModuleMainEntrustChapterBg model) =>
			{
				m_moduleBg = model;
			});
			break;
		case 4:
			m_dynamicBg.SetCurrentModule(this, "ModuleMainEntrustChapterBg", StringTool.Format("UI/Pages/DungeonEntrust/{0}", m_chapterConfig.prefeb), ELPrefabLoadType.ForceSync, (ModuleMainEntrustChapterBg_4 model) =>
			{
				m_moduleBg = model;
			});
			break;
		}
	}

	private void _RefreshBgAnimProgress()
	{
		float horizontalNormalizedPosition = m_listDungeons.horizontalNormalizedPosition;
		m_moduleBg?.SetProgress(horizontalNormalizedPosition);
	}

	private void _OnTableViewAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellMainEntrustChapterItem cellMainEntrustChapterItem = m_chapterItemCells.Spawn(go, id);
		if (id >= 0 && id < m_dungeonList.Count)
		{
			cellMainEntrustChapterItem.SetData(m_dungeonList.get_Item(id), m_targetTaskDict?.GetValueOrDefault(m_dungeonList.get_Item(id).id, 0) ?? 0);
			cellMainEntrustChapterItem.RefreshFirstIncomplete(id == m_firstIncompleteIndex);
		}
	}

	private void _OnScrollValueChanged(Vector2 value)
	{
		_RefreshBgAnimProgress();
	}

	private void _OnControlSchemeChange(BaseEventArgs args)
	{
		_ApplyScaleEffectByControlScheme();
	}

	private void _ApplyScaleEffectByControlScheme()
	{
		if (!(m_listDungeons == null))
		{
			m_listDungeons.EnableScaleEffect = !InputManager.IsEnableGamePad;
		}
	}
}
