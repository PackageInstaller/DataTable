using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.SortFilter;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageSoulEssenceMaterial")]
public class PageSoulEssenceMaterial : Page
{
	private enum SoulEssenceSortKey
	{
		level = 1,
		rarity,
		profession,
		configId,
		getTime,
		lockState
	}

	protected const string MATERIAL_LIST = "materialList";

	protected const string GO_MATERIAL_LIST = "go_materialList";

	protected const string GO_EMPTY = "go_empty";

	protected const string MODULE_SORT = "module_sort";

	protected const string CLICK_MASK = "click_mask";

	protected const string MODULE_ITEM_TIP = "moduleItemTip";

	protected const string GO_MODULE_ITEM_TIP = "go_moduleItemTip";

	protected const string TXT_TITLE = "txt_title";

	protected LGridViewBinderModuleWrap<CellSoulEssenceSubmitItem> m_materialList;

	protected GameObjectBinderWrapBool m_goMaterialList;

	protected GameObjectBinderWrapBool m_goEmpty;

	protected UIBindingBinderWrap<ModuleSortFilterCSharp> m_moduleSort;

	protected LButtonBinderWrap<UnityAction> m_clickMask;

	protected UIBindingBinderWrap<ModuleItemTip> m_moduleItemTip;

	protected GameObjectBinderWrapBool m_goModuleItemTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private const int MaxCostSlot = 4;

	private int m_funcType = 1;

	private int m_soulEssenceGuid;

	private readonly List<CellSoulEssenceSubmitItemParams> m_materialListData = new List<CellSoulEssenceSubmitItemParams>();

	private List<SoulEssenceManager.SelectItem> m_selectItems = new List<SoulEssenceManager.SelectItem>();

	private Action<List<SoulEssenceManager.SelectItem>> m_onSelectItemChange;

	private Func<CellSoulEssenceSubmitItemParams, int, bool> m_onLevelMaterialSelectDelta;

	private Func<CellSoulEssenceSubmitItemParams, int, bool> m_onStarMaterialSelectDelta;

	private CellSoulEssenceSubmitItem m_currentSelectCell;

	private const string BOTTOM_GROUP_MAIN = "Main";

	private const string BOTTOM_GROUP_REDUCE = "ReduceGroup";

	private const string INPUT_AREA_OPTION = "OptionArea";

	private bool m_isSortDropdownOpen;

	private UIInputActionBinding m_inputActionBinding;

	private pageSoulEssenceMaterialOptions Option => options as pageSoulEssenceMaterialOptions;

	public override void BindComponent()
	{
		base.BindComponent();
		m_materialList = new LGridViewBinderModuleWrap<CellSoulEssenceSubmitItem>("materialList", bind, this);
		m_goMaterialList = new GameObjectBinderWrapBool("go_materialList", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_moduleSort = new UIBindingBinderWrap<ModuleSortFilterCSharp>("module_sort", bind, this);
		m_clickMask = new LButtonBinderWrap<UnityAction>("click_mask", bind);
		m_moduleItemTip = new UIBindingBinderWrap<ModuleItemTip>("moduleItemTip", bind, this);
		m_goModuleItemTip = new GameObjectBinderWrapBool("go_moduleItemTip", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_materialList.Dispose();
		m_moduleSort.Dispose();
		m_moduleItemTip.Dispose();
	}

	public override void Created()
	{
		m_clickMask.Add = onClickMask;
		m_materialList.SetOnAddAction(OnMaterialItemAdd);
		pageSoulEssenceMaterialOptions option = Option;
		if (option != null)
		{
			m_funcType = option.funcType;
			m_selectItems = option.selectItems ?? new List<SoulEssenceManager.SelectItem>();
			m_soulEssenceGuid = option.soulEssenceGuid;
			m_onSelectItemChange = option.onSelectItemChange;
			m_onLevelMaterialSelectDelta = option.onLevelMaterialSelectDelta;
			m_onStarMaterialSelectDelta = option.onStarMaterialSelectDelta;
		}
		m_goModuleItemTip.Value = false;
		if (m_funcType == 1)
		{
			InitLevelSortModule();
			if (m_moduleSort.Value != null)
			{
				m_moduleSort.Value.gameObject.SetActive(value: true);
			}
			m_txtTitle.Value = TDWordsTable.GetValue("ui_soulessence_level_up_interface_title");
		}
		else
		{
			if (m_moduleSort.Value != null)
			{
				m_moduleSort.Value.gameObject.SetActive(value: false);
			}
			m_txtTitle.Value = TDWordsTable.GetValue("ui_soulessence_star_up_interface_title");
		}
		RefreshMaterialList();
		m_inputActionBinding = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
	}

	public override void OnPreOpen()
	{
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.SoulEssenceLockStatusChange, onEvent_refreshSoulEssence);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_Square_Down, OnSquareKeyDown);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_Square_Up, OnSquareKeyUp);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_materialList.SetOnAddAction(null);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.SoulEssenceLockStatusChange, onEvent_refreshSoulEssence);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_Square_Down, OnSquareKeyDown);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_Square_Up, OnSquareKeyUp);
	}

	private void RefreshMaterialList()
	{
		if (m_funcType == 1)
		{
			SetLevelMaterials();
		}
		else if (m_funcType == 2)
		{
			SetStarMaterialList();
		}
	}

	private void SetLevelMaterials()
	{
		m_materialListData.Clear();
		TDGame data = TDGameTable.GetData("SOULESSENCE_EXP_ITEM");
		List<CellSoulEssenceSubmitItemParams> list = new List<CellSoulEssenceSubmitItemParams>();
		int index;
		if (!data.IsEmpty())
		{
			IReadOnlyList<int> listVal = data.listVal;
			for (int i = 0; i < listVal.Count; i++)
			{
				int num = listVal.get_Item(i);
				int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(num);
				TryGetSelectedItem(3, num, out var data2, out index);
				int itemSelectNum = data2?.itemSelectNum ?? 0;
				TDCommonItem data3 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(num);
				int rarity = ((data3.id != 0) ? data3.rarity : 0);
				list.Add(new CellSoulEssenceSubmitItemParams
				{
					itemType = 3,
					itemId = num,
					guid = 0,
					itemNum = itemNumByItemId,
					level = 0,
					rarity = rarity,
					getTime = 0,
					lockState = 0,
					bMuti = true,
					bGrayDisplay = (itemNumByItemId <= 0),
					itemSelectNum = itemSelectNum,
					selectCallback = OnCellSelect,
					deselectCallback = OnCellDeselect
				});
			}
		}
		list.Sort((CellSoulEssenceSubmitItemParams a, CellSoulEssenceSubmitItemParams b) =>
		{
			int num3 = a.rarity.CompareTo(b.rarity);
			return (num3 != 0) ? num3 : a.itemId.CompareTo(b.itemId);
		});
		List<CellSoulEssenceSubmitItemParams> list2 = new List<CellSoulEssenceSubmitItemParams>();
		foreach (KeyValuePair<int, SoulEssenceManager.SoulessenceItem> item in AzurWorld.SoulEssenceMgr.getSoulEssenceMap())
		{
			SoulEssenceManager.SoulessenceItem value = item.Value;
			TDSoulessence data4 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(value.soulEssenceId);
			if (value.wearHero == 0L && value.guid != m_soulEssenceGuid && data4.rarity != 4)
			{
				TryGetSelectedItem(9, value.guid, out var data5, out index);
				int itemSelectNum2 = data5?.itemSelectNum ?? 0;
				int rarity2 = data4.rarity;
				list2.Add(new CellSoulEssenceSubmitItemParams
				{
					itemType = 9,
					itemId = value.soulEssenceId,
					guid = value.guid,
					itemNum = 1,
					level = value.level,
					rarity = rarity2,
					getTime = value.getTime,
					lockState = (value.bLock ? 1 : 0),
					bMuti = false,
					itemSelectNum = itemSelectNum2,
					selectCallback = OnCellSelect,
					deselectCallback = OnCellDeselect
				});
			}
		}
		SortSoulEssenceMaterialData(list2);
		m_materialListData.AddRange(list);
		m_materialListData.AddRange(list2);
		for (int num2 = 0; num2 < m_materialListData.Count; num2++)
		{
			m_materialListData.get_Item(num2).selectDeltaFunc = (int idx, int delta) => HandleLevelMaterialSelectDelta(idx, delta);
		}
		m_materialList.Count = m_materialListData.Count;
		bool flag = m_materialListData.Count > 0;
		m_goMaterialList.Value = flag;
		m_goEmpty.Value = !flag;
	}

	private void InitLevelSortModule()
	{
		List<SortOptionData> sortDropdownOptions = BuildSortDropdownOptions();
		m_moduleSort.Value.SetData(new ModuleFilterSortParams
		{
			bShowFilter = false,
			bShowDropDown = true,
			bShowReverseButton = true,
			sortDropdownOptions = sortDropdownOptions,
			selectedAscending = false,
			OnClickFilter = OnClickFilterCallback,
			onSortRulesChanged = OnSortRulesChanged
		});
	}

	private List<SortOptionData> BuildSortDropdownOptions()
	{
		return new List<SortOptionData>
		{
			new SortOptionData
			{
				key = 6,
				name = "lock",
				visible = false,
				sortBeforePrimary = true,
				defaultAscending = true
			},
			new SortOptionData
			{
				key = 2,
				name = TDWordsTable.GetValue("ui_soulessence_filter_btn_1"),
				visible = true,
				defaultAscending = false
			},
			new SortOptionData
			{
				key = 1,
				name = TDWordsTable.GetValue("menu_common_level"),
				visible = true,
				isDefaultSelected = true,
				defaultAscending = false
			},
			new SortOptionData
			{
				key = 3,
				name = "profession",
				visible = false,
				defaultAscending = false
			},
			new SortOptionData
			{
				key = 4,
				name = "configId",
				visible = false,
				defaultAscending = false
			},
			new SortOptionData
			{
				key = 5,
				name = TDWordsTable.GetValue("ui_soulessence_obtain_order"),
				visible = true,
				defaultAscending = false
			}
		};
	}

	private void OnSortRulesChanged(List<FilterSortRuleData> _)
	{
		if (m_funcType == 1)
		{
			RefreshMaterialList();
			if (m_isSortDropdownOpen)
			{
				m_isSortDropdownOpen = false;
				UIPageAreaStateMachine.instance.OnPageEsc(name);
			}
		}
	}

	private bool HandleLevelMaterialSelectDelta(int index, int delta)
	{
		if (m_funcType != 1 || index < 0 || index >= m_materialListData.Count)
		{
			return false;
		}
		CellSoulEssenceSubmitItemParams cellSoulEssenceSubmitItemParams = m_materialListData.get_Item(index);
		if (cellSoulEssenceSubmitItemParams == null)
		{
			return false;
		}
		bool flag = cellSoulEssenceSubmitItemParams.itemType == 3;
		bool flag2 = cellSoulEssenceSubmitItemParams.itemType == 9;
		if (flag && cellSoulEssenceSubmitItemParams.itemNum <= 0)
		{
			ShowMaterialItemTip(cellSoulEssenceSubmitItemParams);
			return false;
		}
		if (flag2 && cellSoulEssenceSubmitItemParams.lockState > 0)
		{
			ShowMaterialFlyMsg("ui_soulessence_lock_tip");
			ShowMaterialItemTip(cellSoulEssenceSubmitItemParams);
			return false;
		}
		Func<CellSoulEssenceSubmitItemParams, int, bool> onLevelMaterialSelectDelta = m_onLevelMaterialSelectDelta;
		if (onLevelMaterialSelectDelta == null || !onLevelMaterialSelectDelta(cellSoulEssenceSubmitItemParams, delta))
		{
			if (flag2 | flag)
			{
				ShowMaterialItemTip(cellSoulEssenceSubmitItemParams);
			}
			return false;
		}
		cellSoulEssenceSubmitItemParams.itemSelectNum += delta;
		RefreshMaterialCellSelectView(index);
		RefreshBottomCutsGroupByCell(m_currentSelectCell);
		if (cellSoulEssenceSubmitItemParams.itemSelectNum > 0)
		{
			ShowMaterialItemTip(cellSoulEssenceSubmitItemParams);
		}
		else
		{
			HideMaterialItemTip();
		}
		return true;
	}

	private void SortSoulEssenceMaterialData(List<CellSoulEssenceSubmitItemParams> soulRows)
	{
		List<FilterSortRuleData> rules = m_moduleSort.Value.GetOrderedSortRules();
		if (soulRows != null && soulRows.Count > 1 && rules != null && rules.Count != 0)
		{
			soulRows.Sort((CellSoulEssenceSubmitItemParams a, CellSoulEssenceSubmitItemParams b) => ModuleSortFilterCSharp.CompareRuleChain(a, b, rules, CompareSoulEssenceBySortKey));
		}
	}

	private static int CompareSoulEssenceBySortKey(CellSoulEssenceSubmitItemParams a, CellSoulEssenceSubmitItemParams b, int key, bool ascending)
	{
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(a.itemId);
		TDSoulessence data2 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(b.itemId);
		return ((SoulEssenceSortKey)key) switch
		{
			SoulEssenceSortKey.level => ModuleSortFilterCSharp.CompareInt(a.level, b.level, ascending), 
			SoulEssenceSortKey.rarity => ModuleSortFilterCSharp.CompareInt(a.rarity, b.rarity, ascending), 
			SoulEssenceSortKey.profession => ModuleSortFilterCSharp.CompareInt(data.validProfession, data2.validProfession, ascending), 
			SoulEssenceSortKey.configId => ModuleSortFilterCSharp.CompareInt(a.itemId, b.itemId, ascending), 
			SoulEssenceSortKey.getTime => ModuleSortFilterCSharp.CompareLong(a.getTime, b.getTime, ascending), 
			SoulEssenceSortKey.lockState => ModuleSortFilterCSharp.CompareInt(a.lockState, b.lockState, ascending), 
			_ => 0, 
		};
	}

	private void SetStarMaterialList()
	{
		m_materialListData.Clear();
		List<CellSoulEssenceSubmitItemParams> list = new List<CellSoulEssenceSubmitItemParams>();
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
		int gradeItem = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId).gradeItem;
		int index;
		if (gradeItem > 0)
		{
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(gradeItem);
			TryGetSelectedItem(3, gradeItem, out var data, out index);
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(gradeItem);
			int rarity = ((data2.id != 0) ? data2.rarity : 0);
			list.Add(new CellSoulEssenceSubmitItemParams
			{
				itemType = 3,
				itemId = gradeItem,
				guid = gradeItem,
				itemNum = itemNumByItemId,
				level = 0,
				rank = 0,
				rarity = rarity,
				getTime = 0,
				lockState = 0,
				bMuti = true,
				bGrayDisplay = (itemNumByItemId <= 0),
				itemSelectNum = (data?.itemSelectNum ?? 0),
				selectCallback = OnCellSelect,
				deselectCallback = OnCellDeselect
			});
		}
		List<CellSoulEssenceSubmitItemParams> list2 = new List<CellSoulEssenceSubmitItemParams>();
		foreach (KeyValuePair<int, SoulEssenceManager.SoulessenceItem> item in AzurWorld.SoulEssenceMgr.getSoulEssenceMap())
		{
			SoulEssenceManager.SoulessenceItem value = item.Value;
			if (value != null && value.guid != m_soulEssenceGuid && value.wearHero == 0L)
			{
				TDSoulessence data3 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(value.soulEssenceId);
				if (data3.id != 0 && value.soulEssenceId == soulessenceItem.soulEssenceId)
				{
					TryGetSelectedItem(9, value.guid, out var data4, out index);
					list2.Add(new CellSoulEssenceSubmitItemParams
					{
						itemType = 9,
						itemId = value.soulEssenceId,
						guid = value.guid,
						itemNum = 1,
						level = value.level,
						rank = value.rank,
						rarity = data3.rarity,
						getTime = value.getTime,
						lockState = (value.bLock ? 1 : 0),
						bMuti = false,
						itemSelectNum = (data4?.itemSelectNum ?? 0),
						selectCallback = OnCellSelect,
						deselectCallback = OnCellDeselect
					});
				}
			}
		}
		list2.Sort(CompareStarSoulRows);
		list.AddRange(list2);
		m_materialListData.AddRange(list);
		for (int i = 0; i < m_materialListData.Count; i++)
		{
			m_materialListData.get_Item(i).selectDeltaFunc = (int idx, int delta) => HandleStarMaterialSelectDelta(idx, delta);
		}
		m_materialList.Count = m_materialListData.Count;
		bool flag = m_materialListData.Count > 0;
		m_goMaterialList.Value = flag;
		m_goEmpty.Value = !flag;
	}

	private bool HandleStarMaterialSelectDelta(int index, int delta)
	{
		if (m_funcType != 2 || index < 0 || index >= m_materialListData.Count)
		{
			return false;
		}
		CellSoulEssenceSubmitItemParams cellSoulEssenceSubmitItemParams = m_materialListData.get_Item(index);
		if (cellSoulEssenceSubmitItemParams == null)
		{
			return false;
		}
		if (cellSoulEssenceSubmitItemParams.empty)
		{
			return false;
		}
		bool flag = cellSoulEssenceSubmitItemParams.itemType == 3;
		bool flag2 = cellSoulEssenceSubmitItemParams.itemType == 9;
		if (flag && cellSoulEssenceSubmitItemParams.itemNum <= 0)
		{
			ShowMaterialItemTip(cellSoulEssenceSubmitItemParams);
			return false;
		}
		if (flag2 && cellSoulEssenceSubmitItemParams.lockState > 0)
		{
			ShowMaterialFlyMsg("ui_soulessence_lock_tip");
			ShowMaterialItemTip(cellSoulEssenceSubmitItemParams);
			return false;
		}
		Func<CellSoulEssenceSubmitItemParams, int, bool> onStarMaterialSelectDelta = m_onStarMaterialSelectDelta;
		if (onStarMaterialSelectDelta == null || !onStarMaterialSelectDelta(cellSoulEssenceSubmitItemParams, delta))
		{
			if (flag2 | flag)
			{
				ShowMaterialItemTip(cellSoulEssenceSubmitItemParams);
			}
			return false;
		}
		cellSoulEssenceSubmitItemParams.itemSelectNum += delta;
		RefreshMaterialCellSelectView(index);
		RefreshBottomCutsGroupByCell(m_currentSelectCell);
		if (flag2)
		{
			if (cellSoulEssenceSubmitItemParams.itemSelectNum > 0)
			{
				ShowMaterialItemTip(cellSoulEssenceSubmitItemParams);
			}
			else
			{
				HideMaterialItemTip();
			}
		}
		else if (flag)
		{
			ShowMaterialItemTip(cellSoulEssenceSubmitItemParams);
		}
		return true;
	}

	private static int CompareStarSoulRows(CellSoulEssenceSubmitItemParams a, CellSoulEssenceSubmitItemParams b)
	{
		int num = a.lockState.CompareTo(b.lockState);
		if (num != 0)
		{
			return num;
		}
		num = a.level.CompareTo(b.level);
		if (num != 0)
		{
			return num;
		}
		num = a.rank.CompareTo(b.rank);
		if (num != 0)
		{
			return num;
		}
		num = a.getTime.CompareTo(b.getTime);
		if (num != 0)
		{
			return num;
		}
		return a.itemId.CompareTo(b.itemId);
	}

	private bool TryGetSelectedItem(int itemType, int id, out SoulEssenceManager.SelectItem data, out int index)
	{
		for (int i = 0; i < m_selectItems.Count; i++)
		{
			SoulEssenceManager.SelectItem selectItem = m_selectItems.get_Item(i);
			if (selectItem != null)
			{
				int num = ((selectItem.itemType == 9) ? selectItem.guid : selectItem.itemId);
				if (selectItem.itemType == itemType && num == id)
				{
					data = selectItem;
					index = i;
					return true;
				}
			}
		}
		data = null;
		index = -1;
		return false;
	}

	private void RefreshMaterialCell(int index)
	{
		if (index >= 0 && index < m_materialListData.Count)
		{
			CellSoulEssenceSubmitItemParams data = m_materialListData.get_Item(index);
			m_materialList.ModuleTable?.GetCellByIndex(index)?.Refresh(data, index);
		}
	}

	private void RefreshMaterialCellSelectView(int index)
	{
		if (index >= 0 && index < m_materialListData.Count)
		{
			m_materialList.ModuleTable?.GetCellByIndex(index)?.UpdateSelectView();
		}
	}

	private void OnMaterialItemAdd(GameObject go, int index, bool isAnim, CellSoulEssenceSubmitItem cell)
	{
		if (index >= 0 && index < m_materialListData.Count && cell != null)
		{
			CellSoulEssenceSubmitItemParams data = m_materialListData.get_Item(index);
			cell.Refresh(data, index);
		}
	}

	private void OnEmptyStockMaterialInteract(CellSoulEssenceSubmitItemParams row)
	{
		if (row != null && !row.empty)
		{
			ShowMaterialItemTip(row);
		}
	}

	private void ShowMaterialItemTip(CellSoulEssenceSubmitItemParams row)
	{
		m_goModuleItemTip.Value = true;
		ModuleItemTipParams moduleItemTipParams = ClassManager.Get<ModuleItemTipParams>();
		moduleItemTipParams.itemType = row.itemType;
		moduleItemTipParams.itemId = row.itemId;
		moduleItemTipParams.guid = (ulong)row.guid;
		moduleItemTipParams.bHideFuncBtn = true;
		m_moduleItemTip.Value.InitModule(moduleItemTipParams);
	}

	private void HideMaterialItemTip()
	{
		m_goModuleItemTip.Value = false;
	}

	private void OnClickFilterCallback()
	{
	}

	public void onClickMask()
	{
		if (!m_goModuleItemTip.Value)
		{
			UIManager.Close(name);
		}
		else
		{
			HideMaterialItemTip();
		}
	}

	private static void ShowMaterialFlyMsg(string wordsKey)
	{
		string value = TDWordsTable.GetValue(wordsKey);
		if (!string.IsNullOrEmpty(value))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
	}

	private void onEvent_refreshSoulEssence(EBagEvent events, VarList varList)
	{
		bool flag = varList.GetBool(1);
		int num = varList.GetInt(0);
		for (int i = 0; i < m_materialListData.Count; i++)
		{
			CellSoulEssenceSubmitItemParams cellSoulEssenceSubmitItemParams = m_materialListData.get_Item(i);
			if (cellSoulEssenceSubmitItemParams.itemType != 9 || cellSoulEssenceSubmitItemParams.guid != num)
			{
				continue;
			}
			if (flag)
			{
				if (m_funcType == 1)
				{
					HandleLevelMaterialSelectDelta(i, -1);
				}
				else
				{
					HandleStarMaterialSelectDelta(i, -1);
				}
			}
			cellSoulEssenceSubmitItemParams.lockState = (flag ? 1 : 0);
			RefreshMaterialCell(i);
			break;
		}
	}

	private void OnSquareKeyDown(bool isPressed)
	{
		if (m_currentSelectCell != null)
		{
			m_currentSelectCell.OnDownReduceBtn();
		}
	}

	private void OnSquareKeyUp(bool isPressed)
	{
		if (m_currentSelectCell != null)
		{
			m_currentSelectCell.OnUpReduceBtn();
		}
	}

	private void OnCellSelect(CellSoulEssenceSubmitItem cell)
	{
		m_currentSelectCell = cell;
		if (m_inputActionBinding != null)
		{
			CellSoulEssenceSubmitItemParams cellSoulEssenceSubmitItemParams = cell?.Data;
			if (cellSoulEssenceSubmitItemParams != null && cellSoulEssenceSubmitItemParams.itemSelectNum > 0)
			{
				m_inputActionBinding.SetBottomCutsGroupInitName("ReduceGroup", "Default", bDispatchEvent: true);
			}
			else
			{
				m_inputActionBinding.SetBottomCutsGroupInitName("Main", "Default", bDispatchEvent: true);
			}
		}
		if (InputManager.IsEnableGamePad)
		{
			if (cell?.Data != null && !cell.Data.empty)
			{
				ShowMaterialItemTip(cell.Data);
			}
			else
			{
				HideMaterialItemTip();
			}
		}
	}

	private void OnCellDeselect(CellSoulEssenceSubmitItem cell)
	{
		if (m_currentSelectCell == cell)
		{
			m_currentSelectCell = null;
		}
	}

	private void RefreshBottomCutsGroupByCell(CellSoulEssenceSubmitItem cell)
	{
		if (m_inputActionBinding != null)
		{
			CellSoulEssenceSubmitItemParams cellSoulEssenceSubmitItemParams = cell?.Data;
			if (cellSoulEssenceSubmitItemParams != null && cellSoulEssenceSubmitItemParams.itemSelectNum > 0)
			{
				m_inputActionBinding.SetBottomCutsGroupInitName("ReduceGroup", "Default", bDispatchEvent: true);
			}
			else
			{
				m_inputActionBinding.SetBottomCutsGroupInitName("Main", "Default", bDispatchEvent: true);
			}
		}
	}
}
