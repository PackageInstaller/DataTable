using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleAccessorySmeltingSortFilter : UIModule
{
	public enum EFilterType
	{
		None = 0,
		Set = 1,
		Rarity = 2,
		ElementalAttribute = 4,
		GearQuality = 5,
		SkillModifier = 6
	}

	public enum ECellShowType
	{
		Select,
		Add
	}

	public enum ESortType
	{
		None,
		Rarity,
		EnhancedState,
		StarredState,
		EnhanceLevel,
		StarLevel,
		SetId,
		EquipSlot,
		ClassRole,
		ItemId,
		ElementMainAttribute,
		AcquireOrder
	}

	public enum ESortOrder
	{
		Asc,
		Desc
	}

	public class SortOptionData
	{
		public ESortType SortType;

		public ESortOrder SortOrder;
	}

	public interface IItemInputData
	{
		int GetItemId();

		int GetItemType();

		long GetGuid();
	}

	public class FilterTypeData
	{
		public EFilterType Type;

		public ECellShowType ShowType;

		public string Title;

		public List<FilterElementData> ElementData = new List<FilterElementData>();

		public Dictionary<int, FilterElementData> ElementDataDic = new Dictionary<int, FilterElementData>();

		public HashSet<int> SelectedIdSet = new HashSet<int>();
	}

	public class FilterElementData
	{
		public int Id;

		public FilterTypeData TypeData;

		public bool ShowIcon;

		public string Icon;

		public int elementType;

		public bool isElementType;

		public bool isProfession;

		public bool ShowName;

		public string Name;

		public string Bg;

		private bool _isOn;

		public bool IsOn
		{
			get
			{
				return _isOn;
			}
			set
			{
				_isOn = value;
				if (TypeData != null)
				{
					if (_isOn)
					{
						TypeData.SelectedIdSet.Add(Id);
					}
					else
					{
						TypeData.SelectedIdSet.Remove(Id);
					}
				}
			}
		}
	}

	protected const string LIST_FILTER_TYPE = "list_filterType";

	protected const string GO_FILTER_ON = "go_filterOn";

	protected const string BTN_FILTER = "btn_filter";

	protected const string BTN_HIDE = "btn_hide";

	protected const string GO_HIDE_BTN = "go_hideBtn";

	protected const string BTN_CLEAR = "btn_clear";

	protected const string ANIM_PLAY = "anim_play";

	protected const string ANIM_ON_END = "anim_onEnd";

	protected LListBinderModuleWrap<CellAccessorySmeltingFilterType> m_listFilterType;

	protected GameObjectBinderWrapBool m_goFilterOn;

	protected LButtonBinderWrap<UnityAction> m_btnFilter;

	protected LButtonBinderWrap<UnityAction> m_btnHide;

	protected GameObjectBinderWrapBool m_goHideBtn;

	protected LButtonBinderWrap<UnityAction> m_btnClear;

	protected LAnimationBinderWrap<string> m_animPlay;

	protected LAnimationBinderWrap<UnityAction<string>> m_animOnEnd;

	protected const string ANIMATOR_FILTER_BTN = "animator_filterBtn";

	protected Animator m_animatorFilterBtn;

	private static readonly int FilterOnHash = Animator.StringToHash("On");

	private ModuleAccessorySmeltingSortFilterOption _option;

	private readonly List<FilterTypeData> _filterTypeList = new List<FilterTypeData>();

	private readonly Dictionary<EFilterType, FilterTypeData> _filterTypeDic = new Dictionary<EFilterType, FilterTypeData>();

	private IReadOnlyList<IItemInputData> _itemList = EmptyItemList;

	private List<SortOptionData> _sortOptionList = EmptySortOptionList;

	private readonly List<IItemInputData> _filterSortResultList = new List<IItemInputData>();

	private Action _OnOpenFilter;

	public Action<List<FilterTypeData>> OnInitFilterPanel;

	public Action<List<IItemInputData>> OnFilterSortResultChanged;

	private bool m_isHiding;

	private bool m_isInitialized;

	private bool m_hasFilterAnimatorState;

	private bool m_filterAnimatorOn;

	private readonly List<IItemInputData> _tempEnumerableItemList = new List<IItemInputData>();

	private readonly Dictionary<long, bool> _lockCache = new Dictionary<long, bool>();

	private readonly Dictionary<long, int> _acquireOrderCache = new Dictionary<long, int>();

	private readonly Dictionary<(long guid, ESortType sortType), int> _sortValueCache = new Dictionary<(long, ESortType), int>();

	private Comparison<IItemInputData> _compareItemHandler;

	private static readonly List<int> EmptyIntList = new List<int>();

	private static readonly List<IItemInputData> EmptyItemList = new List<IItemInputData>();

	private const int RarityFilterCount = 5;

	private static readonly EFilterType[] DefaultEnabledFilterTypes = new EFilterType[5]
	{
		EFilterType.Set,
		EFilterType.Rarity,
		EFilterType.ElementalAttribute,
		EFilterType.GearQuality,
		EFilterType.SkillModifier
	};

	private readonly List<SortOptionData> _singleSortOptionList = new List<SortOptionData>(1)
	{
		new SortOptionData()
	};

	private static readonly List<SortOptionData> EmptySortOptionList = new List<SortOptionData>();

	private static readonly List<SortOptionData> DefaultSortOptionList = new List<SortOptionData>
	{
		new SortOptionData
		{
			SortType = ESortType.Rarity,
			SortOrder = ESortOrder.Asc
		},
		new SortOptionData
		{
			SortType = ESortType.EnhancedState,
			SortOrder = ESortOrder.Asc
		},
		new SortOptionData
		{
			SortType = ESortType.StarredState,
			SortOrder = ESortOrder.Asc
		},
		new SortOptionData
		{
			SortType = ESortType.EnhanceLevel,
			SortOrder = ESortOrder.Asc
		},
		new SortOptionData
		{
			SortType = ESortType.StarLevel,
			SortOrder = ESortOrder.Asc
		},
		new SortOptionData
		{
			SortType = ESortType.SetId,
			SortOrder = ESortOrder.Asc
		},
		new SortOptionData
		{
			SortType = ESortType.EquipSlot,
			SortOrder = ESortOrder.Asc
		},
		new SortOptionData
		{
			SortType = ESortType.ClassRole,
			SortOrder = ESortOrder.Asc
		},
		new SortOptionData
		{
			SortType = ESortType.ItemId,
			SortOrder = ESortOrder.Asc
		},
		new SortOptionData
		{
			SortType = ESortType.ElementMainAttribute,
			SortOrder = ESortOrder.Asc
		},
		new SortOptionData
		{
			SortType = ESortType.AcquireOrder,
			SortOrder = ESortOrder.Asc
		}
	};

	public override void BindComponent()
	{
		base.BindComponent();
		m_animatorFilterBtn = bind.GetComponent<Animator>("animator_filterBtn");
		m_listFilterType = new LListBinderModuleWrap<CellAccessorySmeltingFilterType>("list_filterType", bind, this);
		m_goFilterOn = new GameObjectBinderWrapBool("go_filterOn", bind);
		m_btnFilter = new LButtonBinderWrap<UnityAction>("btn_filter", bind);
		m_btnHide = new LButtonBinderWrap<UnityAction>("btn_hide", bind);
		m_goHideBtn = new GameObjectBinderWrapBool("go_hideBtn", bind);
		m_btnClear = new LButtonBinderWrap<UnityAction>("btn_clear", bind);
		m_animPlay = new LAnimationBinderWrap<string>("anim_play", bind);
		m_animOnEnd = new LAnimationBinderWrap<UnityAction<string>>("anim_onEnd", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listFilterType.Dispose();
	}

	public override void Created()
	{
		m_listFilterType.SetOnAddAction(ListHandle);
		m_btnFilter.Add = OnClick_FilterOn;
		m_btnHide.Add = OnClick_Hide;
		m_btnClear.Add = OnClickClear;
		m_animOnEnd.Add = OnAnimEnd;
	}

	public override void SetOptions(UIModuleOptions op)
	{
		base.SetOptions(op);
		_option = op as ModuleAccessorySmeltingSortFilterOption;
		Init();
	}

	public override void OnClose()
	{
		base.OnClose();
		_itemList = EmptyItemList;
		_sortOptionList = EmptySortOptionList;
		_filterTypeList.Clear();
		_filterTypeDic.Clear();
		_filterSortResultList.Clear();
		OnInitFilterPanel = null;
		OnFilterSortResultChanged = null;
		_OnOpenFilter = null;
		_option = null;
		m_isHiding = false;
		m_isInitialized = false;
		m_hasFilterAnimatorState = false;
	}

	private void Init()
	{
		if (_option?.OnFilterSortResultChanged != null)
		{
			OnFilterSortResultChanged = _option.OnFilterSortResultChanged;
		}
		InitData();
		InitView();
		NotifyResultChanged();
	}

	private void InitData()
	{
		if (!m_isInitialized)
		{
			m_isInitialized = true;
			_itemList = EmptyItemList;
			_sortOptionList = EmptySortOptionList;
			_filterTypeList.Clear();
			_filterTypeDic.Clear();
			_filterSortResultList.Clear();
			InitItemList();
			InitSortOptions();
			InitFilterTypes();
			RestoreDefaultSelected();
		}
	}

	private void InitItemList()
	{
		if (_option?.ItemList != null && _option.ItemList.Count > 0)
		{
			_itemList = _option.ItemList;
		}
		else
		{
			_itemList = EmptyItemList;
		}
	}

	private void InitSortOptions()
	{
		if (_option?.DefaultSortList != null && _option.DefaultSortList.Count > 0)
		{
			_sortOptionList = _option.DefaultSortList;
		}
		else
		{
			_sortOptionList = DefaultSortOptionList;
		}
	}

	private void InitFilterTypes()
	{
		IReadOnlyList<EFilterType> enabledFilterTypeList = GetEnabledFilterTypeList();
		for (int i = 0; i < enabledFilterTypeList.Count; i++)
		{
			EFilterType eFilterType = enabledFilterTypeList.get_Item(i);
			FilterTypeData filterTypeData = new FilterTypeData
			{
				Type = eFilterType,
				ShowType = BuildShowType(eFilterType),
				Title = GetFilterTypeTitle(eFilterType)
			};
			filterTypeData.ElementData = BuildElementList(filterTypeData);
			filterTypeData.ElementDataDic = BuildElementDataDic(filterTypeData.ElementData);
			_filterTypeList.Add(filterTypeData);
			_filterTypeDic.set_Item(eFilterType, filterTypeData);
		}
	}

	private Dictionary<int, FilterElementData> BuildElementDataDic(List<FilterElementData> elementList)
	{
		Dictionary<int, FilterElementData> dictionary = new Dictionary<int, FilterElementData>(elementList?.Count ?? 0);
		if (elementList == null)
		{
			return dictionary;
		}
		for (int i = 0; i < elementList.Count; i++)
		{
			FilterElementData filterElementData = elementList.get_Item(i);
			if (filterElementData != null)
			{
				dictionary.set_Item(filterElementData.Id, filterElementData);
			}
		}
		return dictionary;
	}

	private IReadOnlyList<EFilterType> GetEnabledFilterTypeList()
	{
		if (_option?.EnabledFilterTypes != null && _option.EnabledFilterTypes.Count > 0)
		{
			return _option.EnabledFilterTypes;
		}
		return DefaultEnabledFilterTypes;
	}

	private void RestoreDefaultSelected()
	{
		if (_option?.DefaultSelectedMap == null || _option.DefaultSelectedMap.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<EFilterType, List<int>> item in _option.DefaultSelectedMap)
		{
			FilterTypeData filterTypeData = GetFilterTypeData(item.Key);
			if (filterTypeData == null || item.Value == null || item.Value.Count == 0)
			{
				continue;
			}
			for (int i = 0; i < item.Value.Count; i++)
			{
				int key = item.Value.get_Item(i);
				if (filterTypeData.ElementDataDic.TryGetValue(key, out var value))
				{
					value.IsOn = true;
				}
			}
		}
	}

	private void InitView()
	{
		m_listFilterType.Count = _filterTypeList.Count;
		OnInitFilterPanel?.Invoke(_filterTypeList);
	}

	public void InitClickAction(Action onFilterClickAction)
	{
		_OnOpenFilter = onFilterClickAction;
	}

	public void SetItemList(IReadOnlyList<IItemInputData> itemList, bool notify = true)
	{
		_itemList = itemList ?? EmptyItemList;
		if (notify)
		{
			NotifyResultChanged();
		}
	}

	public void SetSortOptions(List<SortOptionData> sortList, bool notify = true)
	{
		_sortOptionList = sortList ?? EmptySortOptionList;
		NotifySortChanged();
		if (notify)
		{
			NotifyResultChanged();
		}
	}

	public void SetSingleSort(ESortType sortType, ESortOrder sortOrder, bool notify = true)
	{
		if (sortType == ESortType.None)
		{
			_sortOptionList = EmptySortOptionList;
		}
		else
		{
			SortOptionData sortOptionData = _singleSortOptionList.get_Item(0);
			sortOptionData.SortType = sortType;
			sortOptionData.SortOrder = sortOrder;
			_sortOptionList = _singleSortOptionList;
		}
		NotifySortChanged();
		if (notify)
		{
			NotifyResultChanged();
		}
	}

	public void ClearSortOptions(bool notify = true)
	{
		if (_sortOptionList != null && _sortOptionList.Count != 0)
		{
			_sortOptionList = EmptySortOptionList;
			NotifySortChanged();
			if (notify)
			{
				NotifyResultChanged();
			}
		}
	}

	public List<SortOptionData> GetSortOptions()
	{
		return _sortOptionList ?? EmptySortOptionList;
	}

	public void Confirm()
	{
		_option?.OnConfirm?.Invoke(BuildSelectedResultMap());
	}

	public void ClearSelected(EFilterType filterType)
	{
		FilterTypeData filterTypeData = GetFilterTypeData(filterType);
		if (filterTypeData != null && filterTypeData.SelectedIdSet.Count != 0)
		{
			for (int i = 0; i < filterTypeData.ElementData.Count; i++)
			{
				filterTypeData.ElementData.get_Item(i).IsOn = false;
			}
			NotifyResultChanged();
		}
	}

	public void ClearAllSelected()
	{
		bool flag = false;
		for (int i = 0; i < _filterTypeList.Count; i++)
		{
			FilterTypeData filterTypeData = _filterTypeList.get_Item(i);
			if (filterTypeData.SelectedIdSet.Count != 0)
			{
				for (int j = 0; j < filterTypeData.ElementData.Count; j++)
				{
					filterTypeData.ElementData.get_Item(j).IsOn = false;
				}
				flag = true;
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (CellAccessorySmeltingFilterType item in m_listFilterType.ModuleTable)
		{
			item.RefreshShow();
		}
		NotifyResultChanged();
	}

	public bool HasAnySelected()
	{
		for (int i = 0; i < _filterTypeList.Count; i++)
		{
			if (_filterTypeList.get_Item(i).SelectedIdSet.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetSelectedIds(EFilterType filterType)
	{
		FilterTypeData filterTypeData = GetFilterTypeData(filterType);
		if (filterTypeData == null || filterTypeData.SelectedIdSet.Count == 0)
		{
			return EmptyIntList;
		}
		List<int> list = new List<int>(filterTypeData.SelectedIdSet.Count);
		foreach (int item in filterTypeData.SelectedIdSet)
		{
			list.Add(item);
		}
		return list;
	}

	public List<FilterTypeData> GetFilterTypeDataList()
	{
		return _filterTypeList;
	}

	public List<IItemInputData> GetFilteredItemList()
	{
		_filterSortResultList.Clear();
		if (_itemList == null || _itemList.Count == 0)
		{
			return _filterSortResultList;
		}
		for (int i = 0; i < _itemList.Count; i++)
		{
			IItemInputData itemInputData = _itemList.get_Item(i);
			if (itemInputData != null && IsMatchAllFilter(itemInputData))
			{
				_filterSortResultList.Add(itemInputData);
			}
		}
		SortItemList(_filterSortResultList);
		return _filterSortResultList;
	}

	public void NotifyFilterSelectionChanged(EFilterType filterType)
	{
		if (GetFilterTypeData(filterType) != null)
		{
			NotifyResultChanged();
			if (filterType == EFilterType.Set)
			{
				ResetNavigationArea();
			}
		}
	}

	public void OnTipFilterListRebuilt()
	{
		ResetNavigationArea();
	}

	private void ResetNavigationArea()
	{
		IUIEntity iUIEntity = parent;
		while (iUIEntity != null && !(iUIEntity is Page))
		{
			iUIEntity = iUIEntity.parent;
		}
		if (iUIEntity is Page page && (bool)page.inputActionBinding && (bool)page.navigationBinding)
		{
			page.navigationBinding.ResetCurrentArea();
		}
	}

	private void NotifyResultChanged()
	{
		RefreshFilterAnimatorState();
		List<IItemInputData> filteredItemList = GetFilteredItemList();
		OnFilterSortResultChanged?.Invoke(filteredItemList);
	}

	private void RefreshFilterAnimatorState()
	{
		bool flag = HasAnySelected();
		if (!m_hasFilterAnimatorState || m_filterAnimatorOn != flag)
		{
			m_hasFilterAnimatorState = true;
			m_filterAnimatorOn = flag;
			m_animatorFilterBtn.SetBool(FilterOnHash, flag);
		}
	}

	private void NotifySortChanged()
	{
		List<SortOptionData> sortOptions = GetSortOptions();
		_option?.OnSortChanged?.Invoke(sortOptions);
	}

	private Dictionary<EFilterType, List<int>> BuildSelectedResultMap()
	{
		Dictionary<EFilterType, List<int>> dictionary = new Dictionary<EFilterType, List<int>>(_filterTypeList.Count);
		for (int i = 0; i < _filterTypeList.Count; i++)
		{
			FilterTypeData filterTypeData = _filterTypeList.get_Item(i);
			List<int> list = new List<int>(filterTypeData.SelectedIdSet.Count);
			foreach (int item in filterTypeData.SelectedIdSet)
			{
				list.Add(item);
			}
			dictionary.set_Item(filterTypeData.Type, list);
		}
		return dictionary;
	}

	private void ListHandle(GameObject go, int index, bool arg2, CellAccessorySmeltingFilterType cell)
	{
		if (index >= 0 && index < _filterTypeList.Count && cell != null)
		{
			FilterTypeData data = _filterTypeList.get_Item(index);
			cell.SetData(this, data, OnClickElement);
		}
	}

	private void OnClickElement(EFilterType filterType)
	{
		NotifyFilterSelectionChanged(filterType);
	}

	private void OnClick_FilterOn()
	{
		_OnOpenFilter?.Invoke();
		m_goFilterOn.Value = !m_goFilterOn.Value;
		m_goHideBtn.Value = m_goFilterOn.Value;
		m_animPlay.Value = "anim_pageAccessorySmelting_board_open";
		if (m_goFilterOn.Value)
		{
			UIPageAreaStateMachine.instance.NotifyDropdownContentActive(m_goFilterOn.bindData.obj as GameObject, isActive: true);
		}
	}

	public void OnClick_Hide()
	{
		if (!m_isHiding)
		{
			m_animPlay.Value = "anim_pageAccessorySmelting_board_close";
			m_isHiding = true;
		}
	}

	private void OnAnimEnd(string name)
	{
		if (name == "anim_pageAccessorySmelting_board_close")
		{
			m_goFilterOn.Value = false;
			m_goHideBtn.Value = false;
			m_isHiding = false;
			UIPageAreaStateMachine.instance.NotifyDropdownContentActive(m_goFilterOn.bindData.obj as GameObject, isActive: false);
		}
	}

	private void OnClickClear()
	{
		ClearAllSelected();
	}

	private bool IsMatchAllFilter(IItemInputData itemData)
	{
		for (int i = 0; i < _filterTypeList.Count; i++)
		{
			if (!IsMatchFilterType(itemData, _filterTypeList.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsMatchFilterType(IItemInputData itemData, FilterTypeData filterTypeData)
	{
		if (filterTypeData == null || filterTypeData.SelectedIdSet.Count == 0)
		{
			return true;
		}
		if (itemData == null)
		{
			return false;
		}
		HashSet<int> selectedIdSet = filterTypeData.SelectedIdSet;
		int itemId = itemData.GetItemId();
		switch (filterTypeData.Type)
		{
		case EFilterType.Rarity:
		{
			int item = QueryByItemId_Rarity(itemId);
			return selectedIdSet.Contains(item);
		}
		case EFilterType.Set:
		{
			int num2 = QueryByItemId_Set(itemId);
			if (num2 > 0)
			{
				return selectedIdSet.Contains(num2);
			}
			return false;
		}
		case EFilterType.ElementalAttribute:
			return MatchElementAttribute(itemId, selectedIdSet);
		case EFilterType.GearQuality:
		{
			int num = QueryByGuid_GearQuality((int)itemData.GetGuid());
			if (num > 0)
			{
				return selectedIdSet.Contains(num);
			}
			return false;
		}
		case EFilterType.SkillModifier:
			return MatchSkillModifier(itemId, selectedIdSet);
		default:
			return true;
		}
	}

	private bool MatchElementAttribute(int itemId, HashSet<int> selectedSet)
	{
		if (itemId <= 0 || selectedSet == null || selectedSet.Count == 0)
		{
			return false;
		}
		AccessoryManager.AccessoryAttPack previewPackAttByConfigId = AzurWorld.AccessoryMgr.getPreviewPackAttByConfigId(itemId);
		if (previewPackAttByConfigId == null || previewPackAttByConfigId.elemAtt == null)
		{
			return false;
		}
		return selectedSet.Contains(previewPackAttByConfigId.elemAtt.elemType);
	}

	private bool MatchSkillModifier(int itemId, HashSet<int> selectedSet)
	{
		if (itemId <= 0 || selectedSet == null || selectedSet.Count == 0)
		{
			return false;
		}
		List<AccessoryManager.SkillEntry> subAttByIdAndGrade = AzurWorld.AccessoryMgr.GetSubAttByIdAndGrade(itemId, 0);
		if (subAttByIdAndGrade == null || subAttByIdAndGrade.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < subAttByIdAndGrade.Count; i++)
		{
			if (selectedSet.Contains(subAttByIdAndGrade.get_Item(i).skillEntryId))
			{
				return true;
			}
		}
		return false;
	}

	public void SortItemList(List<IItemInputData> list)
	{
		if (list != null && list.Count > 1)
		{
			_lockCache.Clear();
			_acquireOrderCache.Clear();
			_sortValueCache.Clear();
			if (_compareItemHandler == null)
			{
				_compareItemHandler = CompareItem;
			}
			list.Sort(_compareItemHandler);
			_lockCache.Clear();
			_acquireOrderCache.Clear();
			_sortValueCache.Clear();
		}
	}

	private int CompareItem(IItemInputData a, IItemInputData b)
	{
		if (a == b)
		{
			return 0;
		}
		if (a == null)
		{
			return 1;
		}
		if (b == null)
		{
			return -1;
		}
		int num = CompareLockLast(a, b);
		if (num != 0)
		{
			return num;
		}
		for (int i = 0; i < _sortOptionList.Count; i++)
		{
			SortOptionData sort = _sortOptionList.get_Item(i);
			int num2 = CompareBySortOption(a, b, sort);
			if (num2 != 0)
			{
				return num2;
			}
		}
		int num3 = CompareInt(QueryAcquireOrderCached(a), QueryAcquireOrderCached(b), ESortOrder.Asc);
		if (num3 != 0)
		{
			return num3;
		}
		int num4 = CompareInt(a.GetItemId(), b.GetItemId(), ESortOrder.Asc);
		if (num4 != 0)
		{
			return num4;
		}
		return a.GetGuid().CompareTo(b.GetGuid());
	}

	private int CompareLockLast(IItemInputData a, IItemInputData b)
	{
		bool flag = QueryIsLockedCached(a);
		bool flag2 = QueryIsLockedCached(b);
		if (flag == flag2)
		{
			return 0;
		}
		if (!flag)
		{
			return -1;
		}
		return 1;
	}

	private int CompareBySortOption(IItemInputData a, IItemInputData b, SortOptionData sort)
	{
		if (sort == null || sort.SortType == ESortType.None)
		{
			return 0;
		}
		int a2 = QuerySortValueCached(a, sort.SortType);
		int b2 = QuerySortValueCached(b, sort.SortType);
		return CompareInt(a2, b2, sort.SortOrder);
	}

	private int CompareInt(int a, int b, ESortOrder order)
	{
		int num = a.CompareTo(b);
		if (order != ESortOrder.Desc)
		{
			return num;
		}
		return -num;
	}

	private bool QueryIsLockedCached(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return false;
		}
		long guid = itemData.GetGuid();
		if (guid <= 0)
		{
			return false;
		}
		if (_lockCache.TryGetValue(guid, out var value))
		{
			return value;
		}
		value = QueryIsLocked(itemData);
		_lockCache.set_Item(guid, value);
		return value;
	}

	private int QueryAcquireOrderCached(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return 0;
		}
		long guid = itemData.GetGuid();
		if (guid <= 0)
		{
			return 0;
		}
		if (_acquireOrderCache.TryGetValue(guid, out var value))
		{
			return value;
		}
		value = QueryAcquireOrder(itemData);
		_acquireOrderCache.set_Item(guid, value);
		return value;
	}

	private int QuerySortValueCached(IItemInputData itemData, ESortType sortType)
	{
		if (itemData == null || sortType == ESortType.None)
		{
			return 0;
		}
		long guid = itemData.GetGuid();
		(long, ESortType) key = (guid, sortType);
		if (_sortValueCache.TryGetValue(key, out var value))
		{
			return value;
		}
		value = QuerySortValueNoCache(itemData, sortType);
		_sortValueCache.set_Item(key, value);
		return value;
	}

	private int QuerySortValueNoCache(IItemInputData itemData, ESortType sortType)
	{
		return sortType switch
		{
			ESortType.Rarity => QuerySort_Rarity(itemData), 
			ESortType.EnhancedState => QuerySort_EnhancedState(itemData), 
			ESortType.StarredState => QuerySort_StarredState(itemData), 
			ESortType.EnhanceLevel => QuerySort_EnhanceLevel(itemData), 
			ESortType.StarLevel => QuerySort_StarLevel(itemData), 
			ESortType.SetId => QuerySort_SetId(itemData), 
			ESortType.EquipSlot => QuerySort_EquipSlot(itemData), 
			ESortType.ItemId => QuerySort_ItemId(itemData), 
			ESortType.ElementMainAttribute => QuerySort_ElementMainAttribute(itemData), 
			ESortType.AcquireOrder => QuerySort_AcquireOrder(itemData), 
			_ => 0, 
		};
	}

	private int QuerySort_Rarity(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return 0;
		}
		return QueryByItemId_Rarity(itemData.GetItemId());
	}

	private int QuerySort_EnhancedState(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return 0;
		}
		if (!QueryByGuid_IsEnhanced((int)itemData.GetGuid()))
		{
			return 0;
		}
		return 1;
	}

	private int QuerySort_StarredState(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return 0;
		}
		AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory((int)itemData.GetGuid());
		if (accessory == null || accessory.grade == 0)
		{
			return 0;
		}
		return 1;
	}

	private int QuerySort_EnhanceLevel(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return 0;
		}
		return AzurWorld.AccessoryMgr.getAccessory((int)itemData.GetGuid())?.level ?? 0;
	}

	private int QuerySort_StarLevel(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return 0;
		}
		return (int)(AzurWorld.AccessoryMgr.getAccessory((int)itemData.GetGuid())?.grade ?? 0);
	}

	private int QuerySort_SetId(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return 0;
		}
		return QueryByItemId_Set(itemData.GetItemId());
	}

	private int QuerySort_EquipSlot(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return 0;
		}
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(itemData.GetItemId());
		if (data == null)
		{
			return 0;
		}
		return data.type;
	}

	private int QuerySort_ClassRole(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return 0;
		}
		return QueryByItemId_ClassRole(itemData.GetItemId());
	}

	private int QuerySort_ItemId(IItemInputData itemData)
	{
		return itemData?.GetItemId() ?? 0;
	}

	private int QuerySort_ElementMainAttribute(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return 0;
		}
		int itemId = itemData.GetItemId();
		if (itemId <= 0)
		{
			return 0;
		}
		AccessoryManager.AccessoryAttPack previewPackAttByConfigId = AzurWorld.AccessoryMgr.getPreviewPackAttByConfigId(itemId);
		if (previewPackAttByConfigId == null || previewPackAttByConfigId.mainAtt == null || previewPackAttByConfigId.mainAtt.Count == 0)
		{
			return 0;
		}
		int num = previewPackAttByConfigId.mainAtt.get_Item(0).attId;
		for (int i = 1; i < previewPackAttByConfigId.mainAtt.Count; i++)
		{
			int attId = previewPackAttByConfigId.mainAtt.get_Item(i).attId;
			if (attId < num)
			{
				num = attId;
			}
		}
		return num;
	}

	private int QuerySort_AcquireOrder(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return 0;
		}
		return QueryAcquireOrder(itemData);
	}

	private ECellShowType BuildShowType(EFilterType filterType)
	{
		return filterType switch
		{
			EFilterType.Rarity => ECellShowType.Select, 
			EFilterType.Set => ECellShowType.Add, 
			EFilterType.ElementalAttribute => ECellShowType.Select, 
			EFilterType.GearQuality => ECellShowType.Select, 
			EFilterType.SkillModifier => ECellShowType.Add, 
			_ => ECellShowType.Select, 
		};
	}

	private List<FilterElementData> BuildElementList(FilterTypeData filterType)
	{
		switch (filterType.Type)
		{
		case EFilterType.Rarity:
			return BuildElementList_Rarity(filterType);
		case EFilterType.Set:
			return BuildElementList_SetEffect(filterType);
		case EFilterType.ElementalAttribute:
			return BuildElementList_ElementalAttribute(filterType);
		case EFilterType.GearQuality:
			return BuildElementList_GearQuality(filterType);
		case EFilterType.SkillModifier:
			return BuildElementList_SkillModifier(filterType);
		default:
			MJLog.LogError("没有实现的内容{0}", filterType.Type);
			return new List<FilterElementData>();
		}
	}

	private List<FilterElementData> BuildElementList_Rarity(FilterTypeData data)
	{
		List<FilterElementData> list = new List<FilterElementData>(5);
		for (int i = 0; i < 5; i++)
		{
			list.Add(new FilterElementData
			{
				Id = i,
				TypeData = data,
				ShowName = true,
				Name = TDWordsTable.GetValue("ui_accessory_filter_rarity_" + i)
			});
		}
		return list;
	}

	private List<FilterElementData> BuildElementList_SetEffect(FilterTypeData data)
	{
		TDAccessorySetTable instance = TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>.GetInstance();
		if (instance == null)
		{
			MJLog.LogError("未获取到配置 TDAccessorySetTable");
			return new List<FilterElementData>();
		}
		List<FilterElementData> list = new List<FilterElementData>();
		foreach (KeyValuePair<int, TDAccessorySet> item in instance)
		{
			TDAccessorySet value = item.Value;
			if (!(value == null))
			{
				list.Add(new FilterElementData
				{
					Id = value.id,
					Name = value.name.value,
					TypeData = data,
					ShowIcon = false
				});
			}
		}
		return list;
	}

	private List<FilterElementData> BuildElementList_ClassRole(FilterTypeData data)
	{
		TDProfessionTable instance = TDBaseTable<TDProfessionTable, TDProfession, int>.GetInstance();
		if (instance == null)
		{
			MJLog.LogError("未获取到配置 TDProfessionTable");
			return new List<FilterElementData>();
		}
		List<FilterElementData> list = new List<FilterElementData>();
		foreach (var (id, tDProfession2) in instance)
		{
			string icon = "";
			if (tDProfession2.icon != null && tDProfession2.icon.Length > 1)
			{
				icon = tDProfession2.icon[1];
			}
			list.Add(new FilterElementData
			{
				Id = id,
				TypeData = data,
				ShowName = true,
				ShowIcon = true,
				isProfession = true,
				Name = tDProfession2.name.value,
				Icon = icon
			});
		}
		return list;
	}

	private List<FilterElementData> BuildElementList_ElementalAttribute(FilterTypeData data)
	{
		TDElementTypeTable instance = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance();
		if (instance == null)
		{
			MJLog.LogError("未获取到配置 TDElementTypeTable");
			return new List<FilterElementData>();
		}
		List<FilterElementData> list = new List<FilterElementData>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, TDElementType> item in instance)
		{
			TDElementType value = item.Value;
			string value2 = value.abbrName.value;
			string[] elementIcon = value.elementIcon;
			if (!string.IsNullOrEmpty(value2) && elementIcon != null && elementIcon.Length > 2 && !string.IsNullOrEmpty(elementIcon[2]) && hashSet.Add(value.id))
			{
				list.Add(new FilterElementData
				{
					Id = value.id,
					Name = value2,
					Icon = elementIcon[2],
					elementType = value.id,
					isElementType = true,
					ShowName = true,
					ShowIcon = true,
					TypeData = data
				});
			}
		}
		return list;
	}

	private List<FilterElementData> BuildElementList_GearQuality(FilterTypeData data)
	{
		TDAccessoryQualityTable instance = TDBaseTable<TDAccessoryQualityTable, TDAccessoryQuality, int>.GetInstance();
		if (instance == null)
		{
			MJLog.LogError("未获取到配置 TDAccessoryQualityTable");
			return new List<FilterElementData>();
		}
		List<FilterElementData> list = new List<FilterElementData>();
		foreach (KeyValuePair<int, TDAccessoryQuality> item in instance)
		{
			TDAccessoryQuality value = item.Value;
			if (!(value == null))
			{
				list.Add(new FilterElementData
				{
					Id = value.id,
					Name = value.name.value,
					ShowName = true,
					TypeData = data
				});
			}
		}
		return list;
	}

	private List<FilterElementData> BuildElementList_SkillModifier(FilterTypeData data)
	{
		TDSkillEntryTable instance = TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance();
		if (instance == null)
		{
			MJLog.LogError("未获取到配置 TDAccessorySkillEntryTable");
			return new List<FilterElementData>();
		}
		List<FilterElementData> list = new List<FilterElementData>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, TDSkillEntry> item in instance)
		{
			TDSkillEntry value = item.Value;
			if (!(value == null) && value.skillType == 1 && !hashSet.Contains(value.skillEntryId))
			{
				hashSet.Add(value.skillEntryId);
				string icon = "";
				if (value.icon != null && value.icon.Length != 0)
				{
					icon = GetFirstIcon(value.icon);
				}
				list.Add(new FilterElementData
				{
					Id = value.skillEntryId,
					Name = value.skillName.value,
					ShowName = true,
					ShowIcon = true,
					Icon = icon,
					TypeData = data
				});
			}
		}
		return list;
	}

	public string GetFilterTypeTitle(EFilterType filterType)
	{
		return filterType switch
		{
			EFilterType.Rarity => TDWordsTable.GetValue("ui_accessory_filter_title_rarity"), 
			EFilterType.Set => TDWordsTable.GetValue("ui_accessory_filter_title_set"), 
			EFilterType.ElementalAttribute => TDWordsTable.GetValue("ui_accessory_filter_title_element"), 
			EFilterType.GearQuality => TDWordsTable.GetValue("ui_accessory_filter_title_quality"), 
			EFilterType.SkillModifier => TDWordsTable.GetValue("ui_accessory_filter_skill_text"), 
			_ => string.Empty, 
		};
	}

	private int QueryByItemId_Rarity(int itemId)
	{
		if (itemId <= 0)
		{
			return 0;
		}
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(itemId);
		if (!(data != null))
		{
			return 0;
		}
		return data.rarity;
	}

	private bool QueryByGuid_IsEnhanced(int guid)
	{
		if (guid <= 0)
		{
			return false;
		}
		AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(guid);
		if (accessory != null)
		{
			return accessory.level > 0;
		}
		return false;
	}

	private int QueryByItemId_Set(int itemId)
	{
		if (itemId <= 0)
		{
			return 0;
		}
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(itemId);
		if (!(data != null))
		{
			return 0;
		}
		return data.setId;
	}

	private int QueryByItemId_ClassRole(int itemId)
	{
		if (itemId <= 0)
		{
			return 0;
		}
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(itemId);
		if (!(data != null))
		{
			return 0;
		}
		return data.position;
	}

	private int QueryByGuid_GearQuality(int guid)
	{
		if (guid <= 0)
		{
			return 0;
		}
		return (int)(AzurWorld.AccessoryMgr.getAccessory(guid)?.quality ?? 0);
	}

	private List<int> QueryByItemId_SkillModifier(int itemId)
	{
		if (itemId <= 0)
		{
			return EmptyIntList;
		}
		List<AccessoryManager.SkillEntry> subAttByIdAndGrade = AzurWorld.AccessoryMgr.GetSubAttByIdAndGrade(itemId, 0);
		if (subAttByIdAndGrade == null || subAttByIdAndGrade.Count == 0)
		{
			return EmptyIntList;
		}
		List<int> list = new List<int>(subAttByIdAndGrade.Count);
		for (int i = 0; i < subAttByIdAndGrade.Count; i++)
		{
			list.Add(subAttByIdAndGrade.get_Item(i).skillEntryId);
		}
		return list;
	}

	private bool QueryIsLocked(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return false;
		}
		return AzurWorld.AccessoryMgr.getAccessory((int)itemData.GetGuid())?.bLock ?? false;
	}

	private int QueryAcquireOrder(IItemInputData itemData)
	{
		if (itemData == null)
		{
			return 0;
		}
		return AzurWorld.AccessoryMgr.getAccessory((int)itemData.GetGuid())?.guid ?? 0;
	}

	private FilterTypeData GetFilterTypeData(EFilterType filterType)
	{
		if (_filterTypeDic.TryGetValue(filterType, out var value))
		{
			return value;
		}
		return null;
	}

	private string GetFirstIcon(string[] icons)
	{
		if (icons == null || icons.Length == 0)
		{
			return string.Empty;
		}
		return icons[0];
	}
}
