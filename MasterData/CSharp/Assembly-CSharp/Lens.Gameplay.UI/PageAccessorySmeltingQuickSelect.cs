using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageAccessorySmeltingQuickSelect")]
public class PageAccessorySmeltingQuickSelect : Page
{
	public enum EFilterType
	{
		Rarity = 1
	}

	public class FilterOptionData
	{
		public int Id;

		public string Name;

		public bool IsOn;

		public string Icon;

		public EFilterType Type;

		public CellAccessorySmeltingQuickFilter FilterCell;
	}

	public class FilterTypeData
	{
		public EFilterType Type;

		public string Title;

		public bool MultiSelect = true;

		public List<FilterOptionData> Options = new List<FilterOptionData>();

		public CellAccessorySmeltingQuickFilterType TypeCell;
	}

	public class QuickSelectFilterResult
	{
		public Dictionary<EFilterType, List<int>> Selected = new Dictionary<EFilterType, List<int>>();
	}

	public interface IFilterProvider
	{
		EFilterType Type { get; }

		FilterTypeData Build();
	}

	public class RarityFilterProvider : IFilterProvider
	{
		public EFilterType Type => EFilterType.Rarity;

		public FilterTypeData Build()
		{
			string value = TDWordsTable.GetValue("accessory_quick_choose_rarity_text");
			return new FilterTypeData
			{
				Type = Type,
				Title = "",
				MultiSelect = false,
				Options = new List<FilterOptionData>
				{
					new FilterOptionData
					{
						Id = 0,
						Name = string.Format(value, TDWordsTable.GetValue("accessory_quick_choose_rarity_0")),
						Type = Type
					},
					new FilterOptionData
					{
						Id = 1,
						Name = string.Format(value, TDWordsTable.GetValue("accessory_quick_choose_rarity_1")),
						Type = Type
					},
					new FilterOptionData
					{
						Id = 2,
						Name = string.Format(value, TDWordsTable.GetValue("accessory_quick_choose_rarity_2")),
						Type = Type
					},
					new FilterOptionData
					{
						Id = 3,
						Name = string.Format(value, TDWordsTable.GetValue("accessory_quick_choose_rarity_3")),
						Type = Type
					},
					new FilterOptionData
					{
						Id = 4,
						Name = string.Format(value, TDWordsTable.GetValue("accessory_quick_choose_rarity_4")),
						Type = Type
					}
				}
			};
		}
	}

	protected const string LIST_FILTER_TYPE = "list_filterType";

	protected const string TXT_TITLE = "txt_title";

	protected const string BTN_CANCEL = "btn_cancel";

	protected const string BTN_CONFIRM = "btn_confirm";

	protected const string BTN_CLOSE = "btn_close";

	protected const string BTN_BG = "btn_bg";

	protected LListBinderModuleWrap<CellAccessorySmeltingQuickFilterType> m_listFilterType;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LButtonBinderWrap<UnityAction> m_btnCancel;

	protected LButtonBinderWrap<UnityAction> m_btnConfirm;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LButtonBinderWrap<UnityAction> m_btnBg;

	private readonly List<IFilterProvider> _providers = new List<IFilterProvider>();

	private readonly List<FilterTypeData> _filterList = new List<FilterTypeData>();

	private readonly Dictionary<EFilterType, FilterTypeData> _filterDataMap = new Dictionary<EFilterType, FilterTypeData>();

	private PageAccessorySmeltingQuickSelectOption _option;

	private QuickSelectFilterResult _enterData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listFilterType = new LListBinderModuleWrap<CellAccessorySmeltingQuickFilterType>("list_filterType", bind, this);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_btnCancel = new LButtonBinderWrap<UnityAction>("btn_cancel", bind);
		m_btnConfirm = new LButtonBinderWrap<UnityAction>("btn_confirm", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_btnBg = new LButtonBinderWrap<UnityAction>("btn_bg", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listFilterType.Dispose();
	}

	public override void Created()
	{
		_option = options as PageAccessorySmeltingQuickSelectOption;
		_enterData = _option?.EnterData;
		m_listFilterType.SetOnAddAction(ListHandle);
		InitProviders();
		InitFilterData();
		InitModuleCommonTip();
		InitList();
		InitEnterView();
	}

	public override void OnClose()
	{
		base.OnClose();
		_providers.Clear();
		_filterList.Clear();
		_filterDataMap.Clear();
		_option = null;
	}

	private void InitProviders()
	{
		_providers.Clear();
		List<EFilterType> list = _option?.EnabledFilterTypes;
		if (list == null || list.Count == 0)
		{
			list = new List<EFilterType> { EFilterType.Rarity };
		}
		foreach (EFilterType item in list)
		{
			IFilterProvider filterProvider = CreateProvider(item);
			if (filterProvider != null)
			{
				_providers.Add(filterProvider);
			}
			else
			{
				MJLog.LogError("没有实现这种类型的构造器，TYPE：{0}", item);
			}
		}
	}

	private IFilterProvider CreateProvider(EFilterType type)
	{
		if (type == EFilterType.Rarity)
		{
			return new RarityFilterProvider();
		}
		return null;
	}

	private void InitFilterData()
	{
		_filterList.Clear();
		_filterDataMap.Clear();
		foreach (IFilterProvider provider in _providers)
		{
			FilterTypeData filterTypeData = provider.Build();
			if (filterTypeData != null)
			{
				_filterList.Add(filterTypeData);
				_filterDataMap.set_Item(filterTypeData.Type, filterTypeData);
			}
		}
	}

	private void InitModuleCommonTip()
	{
		m_txtTitle.Value = TDWordsTable.GetValue("ui_accessory_filter_accessory_quick_select");
		m_btnCancel.Add = OnClickCommonTip_Cancel;
		m_btnConfirm.Add = OnClickCommonTip_Confirm;
		m_btnClose.Add = OnClickCommonTip_Close;
		m_btnBg.Add = OnClickCommonTip_Bg;
	}

	private void InitList()
	{
		m_listFilterType.Count = _filterList.Count;
	}

	private void InitEnterView()
	{
		if (_enterData == null || _enterData.Selected == null || _enterData.Selected.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<EFilterType, List<int>> item in _enterData.Selected)
		{
			EFilterType key = item.Key;
			List<int> value = item.Value;
			if (!_filterDataMap.TryGetValue(key, out var value2) || value2 == null || value2.Options == null || value == null || value.Count == 0)
			{
				continue;
			}
			if (value2.MultiSelect)
			{
				HashSet<int> hashSet = new HashSet<int>(value);
				foreach (FilterOptionData option in value2.Options)
				{
					option.IsOn = hashSet.Contains(option.Id);
				}
			}
			else
			{
				int num = value.get_Item(0);
				foreach (FilterOptionData option2 in value2.Options)
				{
					option2.IsOn = option2.Id == num;
				}
			}
			value2.TypeCell?.RefreshView();
		}
	}

	private void RefreshAllTypeCells()
	{
		foreach (FilterTypeData filter in _filterList)
		{
			filter?.TypeCell?.RefreshView();
		}
	}

	private void OnClickCommonTip_Bg()
	{
		CloseSelf();
	}

	private void OnClickCommonTip_Confirm()
	{
		QuickSelectFilterResult quickSelectFilterResult = new QuickSelectFilterResult();
		foreach (FilterTypeData filter in _filterList)
		{
			EFilterType type = filter.Type;
			quickSelectFilterResult.Selected.set_Item(type, new List<int>());
			foreach (FilterOptionData option in filter.Options)
			{
				if (option.IsOn)
				{
					quickSelectFilterResult.Selected.get_Item(type).Add(option.Id);
				}
			}
		}
		_option?.OnConfirm?.Invoke(quickSelectFilterResult);
		CloseSelf();
	}

	private void OnClickCommonTip_Close()
	{
		CloseSelf();
	}

	private void OnClickCommonTip_Cancel()
	{
		CloseSelf();
	}

	private void CloseSelf()
	{
		UIManager.Close(name);
	}

	private void ListHandle(GameObject go, int index, bool arg2, CellAccessorySmeltingQuickFilterType cell)
	{
		if (index >= 0 && index < _filterList.Count)
		{
			FilterTypeData filterTypeData = _filterList.get_Item(index);
			filterTypeData.TypeCell = cell;
			cell.SetData(filterTypeData, OnCellClick);
		}
	}

	private void OnCellClick(FilterOptionData cellData)
	{
		if (cellData == null)
		{
			return;
		}
		EFilterType type = cellData.Type;
		if (!_filterDataMap.TryGetValue(type, out var value) || value == null || value.MultiSelect)
		{
			return;
		}
		foreach (FilterOptionData option in value.Options)
		{
			if (option != cellData)
			{
				option.IsOn = false;
			}
		}
		value.TypeCell?.RefreshView();
	}
}
