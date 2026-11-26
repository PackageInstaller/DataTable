using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Utility;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleDungeonMaterialContent : UIModule
{
	protected const string LIST_DUNGEON_TYPE = "list_dungeonType";

	protected const string TRANS_LIST_DUNGEON = "trans_ListDungeon";

	protected const string LAYOUT_CONTENT = "layout_Content";

	protected const string MODULE_DUNGEON_MATERIAL_TYPE_INFO = "moduleDungeonMaterialTypeInfo";

	protected const string TRANS_SUPER_OFFSET = "trans_superOffset";

	protected const string MASK_LIST = "mask_list";

	protected LTableView m_listDungeonType;

	protected RectTransform m_transListDungeon;

	protected HorizontalLayoutGroup m_layoutContent;

	protected RectTransform m_moduleDungeonMaterialTypeInfo;

	protected RectTransform m_transSuperOffset;

	protected RectMask2D m_maskList;

	private const double TYPE_LIST_ANIM_INTERVAL = 40.0;

	private TableComponent<CellDungeonMaterialType> m_typeTableCom;

	private ModuleDungeonMaterialDetail m_detailModule;

	private TDDungeonMaterialTag m_tagConfig;

	private int m_jumpTypeId;

	private int m_jumpDungeonMatId;

	private List<int> m_dungeonTypeList;

	private int m_curSelectIndex;

	private Action<int> m_onSelectTypeChange;

	private CancellationTokenSource m_animCancelTokenSource;

	private bool m_showTypeDirty;

	private bool m_hidden;

	private readonly Vector2 SuperScreenOffsetAnchoredPosition = new Vector2(-206f, 0f);

	private const float SuperScreenListSizeDeltaX = 1547.33f;

	private readonly Vector2 NormalListAnchoredPosition = new Vector2(292f, 16f);

	private readonly Vector2 MultiListAnchoredPosition = new Vector2(201f, -6.9f);

	private const float NormalListSpacing = 98.8f;

	private const float MultiListSpacing = 36.6f;

	private const int LIST_VISIBLE_MAX = 3;

	public int CurrentMaterialType
	{
		get
		{
			if (m_dungeonTypeList == null || m_curSelectIndex < 0 || m_curSelectIndex >= m_dungeonTypeList.Count)
			{
				return 0;
			}
			return m_dungeonTypeList.get_Item(m_curSelectIndex);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_listDungeonType = bind.GetComponent<LTableView>("list_dungeonType");
		m_transListDungeon = bind.GetComponent<RectTransform>("trans_ListDungeon");
		m_layoutContent = bind.GetComponent<HorizontalLayoutGroup>("layout_Content");
		m_moduleDungeonMaterialTypeInfo = bind.GetComponent<RectTransform>("moduleDungeonMaterialTypeInfo");
		m_transSuperOffset = bind.GetComponent<RectTransform>("trans_superOffset");
		m_maskList = bind.GetComponent<RectMask2D>("mask_list");
	}

	public override void Created()
	{
		m_typeTableCom = AddComponent<TableComponent<CellDungeonMaterialType>>();
		m_detailModule = AddModule<ModuleDungeonMaterialDetail, GameObject>(this, m_moduleDungeonMaterialTypeInfo.gameObject);
		m_detailModule.SetChangeCallback(_OnSelectDiff);
		m_curSelectIndex = -1;
		m_dungeonTypeList = new List<int>();
		LTableView listDungeonType = m_listDungeonType;
		listDungeonType.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listDungeonType.cellOnUseDelegate, new CellOnUseDelegate(_OnAddCell));
		AzurWorld.DungeonEntrustManager.RegisterEvent(EDungeonEntrustEvents.DungeonMaterialTypeShow, _OnTypeCanShow);
	}

	public override void OnClose()
	{
		LTableView listDungeonType = m_listDungeonType;
		listDungeonType.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listDungeonType.cellOnUseDelegate, new CellOnUseDelegate(_OnAddCell));
		AzurWorld.DungeonEntrustManager.UnregisterEvent(EDungeonEntrustEvents.DungeonMaterialTypeShow, _OnTypeCanShow);
		m_dungeonTypeList = null;
		m_onSelectTypeChange = null;
		m_animCancelTokenSource?.Cancel();
		m_animCancelTokenSource?.Dispose();
		m_animCancelTokenSource = null;
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshSuperScreenVisible();
	}

	public override void OnShow()
	{
		if (m_hidden)
		{
			_RefreshTypeList();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		_HideShowingTypeCell();
		m_hidden = true;
	}

	public void SetData(int tagId, Action<int> onSelectTypeChange, int jumpTypeId = 0, int jumpDungeonMatId = 0)
	{
		m_tagConfig = TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetData(tagId);
		if (!(m_tagConfig == null))
		{
			m_jumpTypeId = jumpTypeId;
			m_onSelectTypeChange = onSelectTypeChange;
			m_jumpDungeonMatId = jumpDungeonMatId;
			m_showTypeDirty = true;
			_RefreshTypeList();
		}
	}

	private void _RefreshTypeList()
	{
		if (m_tagConfig == null)
		{
			return;
		}
		if (m_showTypeDirty)
		{
			int num = ((m_curSelectIndex >= 0 && m_curSelectIndex < m_dungeonTypeList.Count) ? m_dungeonTypeList.get_Item(m_curSelectIndex) : 0);
			m_dungeonTypeList.Clear();
			m_curSelectIndex = -1;
			int num2 = -1;
			List<int> typeListByTagId = TDDungeonMaterialTypeTable.GetTypeListByTagId(m_tagConfig.id);
			if (typeListByTagId == null)
			{
				return;
			}
			foreach (int item in typeListByTagId)
			{
				if (AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(item, EDungeonMaterialConditionType.TypeShow))
				{
					int count = m_dungeonTypeList.Count;
					bool flag = AzurWorld.DungeonEntrustManager.IsDungeonMaterialTypeUnlock(item);
					if (flag && num2 < 0)
					{
						num2 = count;
					}
					if (flag && m_jumpTypeId > 0 && m_jumpTypeId == item)
					{
						m_curSelectIndex = count;
					}
					else if (flag && m_jumpTypeId <= 0 && num == item)
					{
						m_curSelectIndex = count;
					}
					m_dungeonTypeList.Add(item);
				}
			}
			if (m_curSelectIndex < 0)
			{
				m_curSelectIndex = num2;
			}
			m_showTypeDirty = false;
			_SetScrollView();
			m_listDungeonType.totalCount = m_dungeonTypeList.Count;
			m_listDungeonType.ReloadData(math.max(m_curSelectIndex, 0), fillViewRect: true, refreshImmediately: true);
			_HideShowingTypeCell();
			if (m_listDungeonType.totalCount <= 0 || m_curSelectIndex < 0)
			{
				return;
			}
			_RefreshTypeDetail();
		}
		_PlayTypeListAnim().Forget((Exception e) =>
		{
			MJLog.LogException(e);
		});
	}

	private void _SetScrollView()
	{
		if (m_dungeonTypeList.Count > 3)
		{
			m_listDungeonType.cellSpacing = 36.6f;
			m_layoutContent.spacing = 36.6f;
			m_transListDungeon.anchoredPosition = MultiListAnchoredPosition;
			m_maskList.enabled = true;
		}
		else
		{
			m_listDungeonType.cellSpacing = 98.8f;
			m_layoutContent.spacing = 98.8f;
			m_transListDungeon.anchoredPosition = NormalListAnchoredPosition;
			m_maskList.enabled = false;
		}
		_ApplyScrollEnable();
	}

	private void _ApplyScrollEnable()
	{
		m_listDungeonType.disableScroll = m_dungeonTypeList.Count <= 3;
	}

	private void _RefreshTypeDetail()
	{
		int num = ((m_dungeonTypeList.get_Item(m_curSelectIndex) == m_jumpTypeId) ? m_jumpDungeonMatId : 0);
		m_detailModule.Refresh(m_dungeonTypeList.get_Item(m_curSelectIndex), m_tagConfig.id, num);
		if (num > 0)
		{
			m_jumpTypeId = 0;
			m_jumpDungeonMatId = 0;
		}
	}

	private void _OnAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0 && id < m_dungeonTypeList.Count)
		{
			CellDungeonMaterialType cellDungeonMaterialType = m_typeTableCom.Spawn(cell.gameObject, id);
			cellDungeonMaterialType.SetData(jumpDungeonMatId: (m_dungeonTypeList.get_Item(id) == m_jumpTypeId) ? m_jumpDungeonMatId : 0, typeId: m_dungeonTypeList.get_Item(id), index: id, onSelect: _OnSelectType);
			cellDungeonMaterialType.SetSelect(m_curSelectIndex == id);
			cellDungeonMaterialType.SetOffsetY(id);
		}
	}

	private void _OnSelectType(int index)
	{
		if (m_curSelectIndex != index)
		{
			if (m_curSelectIndex >= 0)
			{
				m_typeTableCom.GetCellByIndex(m_curSelectIndex)?.SetSelect(select: false);
			}
			m_onSelectTypeChange?.Invoke(m_dungeonTypeList.get_Item(index));
			m_curSelectIndex = index;
			m_typeTableCom.GetCellByIndex(index)?.SetSelect(select: true);
			_RefreshTypeDetail();
		}
	}

	private void _OnSelectDiff(int materialId)
	{
		CellDungeonMaterialType cellByIndex = m_typeTableCom.GetCellByIndex(m_curSelectIndex);
		if (cellByIndex != null && cellByIndex.Select())
		{
			cellByIndex.SetDungeonMaterial(materialId);
		}
	}

	private void _OnTypeCanShow(EDungeonEntrustEvents type, VarList showType)
	{
		if (!(m_tagConfig == null) && AzurWorld.DungeonEntrustManager.GetDungeonMaterialTypeInfo(m_tagConfig.id).ContainsKey(showType.GetInt(0)))
		{
			if (bShow)
			{
				m_showTypeDirty = true;
				_RefreshTypeList();
			}
			else
			{
				m_showTypeDirty = true;
			}
		}
	}

	private void RefreshSuperScreenVisible()
	{
		if (ResolutionUtility.CheckSuperWidthScreen())
		{
			m_transSuperOffset.anchoredPosition = SuperScreenOffsetAnchoredPosition;
			m_transListDungeon.sizeDelta = new Vector2(1547.33f, m_transListDungeon.sizeDelta.y);
		}
	}

	private void _HideShowingTypeCell()
	{
		int totalCount = m_listDungeonType.totalCount;
		for (int i = 0; i < totalCount; i++)
		{
			LTableViewCell itemByIndex = m_listDungeonType.GetItemByIndex(i);
			if (itemByIndex != null)
			{
				m_typeTableCom.GetCellByIndex(itemByIndex.id).SetShow(show: false);
			}
		}
	}

	private async UniTask _PlayTypeListAnim()
	{
		if (m_dungeonTypeList.Count <= 0)
		{
			return;
		}
		m_animCancelTokenSource?.Cancel();
		m_animCancelTokenSource?.Dispose();
		m_animCancelTokenSource = new CancellationTokenSource();
		CancellationToken token = m_animCancelTokenSource.Token;
		m_listDungeonType.disableScroll = true;
		try
		{
			int totalCount = m_listDungeonType.totalCount;
			for (int i = 0; i < totalCount; i++)
			{
				await UniTask.Delay(TimeSpan.FromMilliseconds(40.0), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
				token.ThrowIfCancellationRequested();
				LTableViewCell itemByIndex = m_listDungeonType.GetItemByIndex(i);
				if (itemByIndex != null)
				{
					m_typeTableCom.GetCellByIndex(itemByIndex.id).SetShow(show: true);
				}
			}
		}
		catch (OperationCanceledException)
		{
			return;
		}
		catch (Exception ex2)
		{
			MJLog.LogException(ex2);
		}
		CancellationToken value = token;
		CancellationToken? cancellationToken = m_animCancelTokenSource?.Token;
		if (value == cancellationToken)
		{
			_ApplyScrollEnable();
		}
	}
}
