using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageAccessorySmeltingFilterTip")]
public class PageAccessorySmeltingFilterTip : Page
{
	protected const string INPUT_FIELD = "inputField";

	protected const string TXT_TITLE = "txt_title";

	protected const string LIST_FILTER_TYPE = "list_filterType";

	protected const string BTN_CLEAR = "btn_clear";

	protected const string TXT_INPUT_FIELD_TIP = "txt_inputFieldTip";

	protected const string BTN_BG = "btn_bg";

	protected const string BTN_CONFIRM = "btn_confirm";

	protected const string BTN_CLOSE = "btn_close";

	protected LTMPInputFieldBinderWrap<UnityAction<string>> m_inputField;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LListBinderModuleWrap<CellAccessorySmeltingFilterTipType> m_listFilterType;

	protected LButtonBinderWrap<UnityAction> m_btnClear;

	protected LTextMeshProUGUIBinderWrap<string> m_txtInputFieldTip;

	protected LButtonBinderWrap<UnityAction> m_btnBg;

	protected LButtonBinderWrap<UnityAction> m_btnConfirm;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	private List<ModuleAccessorySmeltingSortFilter.FilterTypeData> _sourceData;

	private List<ModuleAccessorySmeltingSortFilter.FilterTypeData> _editData;

	private List<ModuleAccessorySmeltingSortFilter.FilterTypeData> _viewData;

	private string _searchValue = string.Empty;

	private Action _onConfirm;

	public override void BindComponent()
	{
		base.BindComponent();
		m_inputField = new LTMPInputFieldBinderWrap<UnityAction<string>>("inputField", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_listFilterType = new LListBinderModuleWrap<CellAccessorySmeltingFilterTipType>("list_filterType", bind, this);
		m_btnClear = new LButtonBinderWrap<UnityAction>("btn_clear", bind);
		m_txtInputFieldTip = new LTextMeshProUGUIBinderWrap<string>("txt_inputFieldTip", bind);
		m_btnBg = new LButtonBinderWrap<UnityAction>("btn_bg", bind);
		m_btnConfirm = new LButtonBinderWrap<UnityAction>("btn_confirm", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listFilterType.Dispose();
	}

	public override void Created()
	{
		if (m_inputField.bindData.obj is LTMPInputField lTMPInputField)
		{
			lTMPInputField.contentType = TMP_InputField.ContentType.Standard;
			lTMPInputField.inputType = TMP_InputField.InputType.Standard;
			lTMPInputField.keyboardType = TouchScreenKeyboardType.Default;
			lTMPInputField.characterValidation = TMP_InputField.CharacterValidation.None;
		}
		m_listFilterType.SetOnAddAction(ListHandle_TypeFilter);
		m_btnClear.Add = OnClickClear;
		m_inputField.Add = OnInputValueChange;
		if (options is PageAccessorySmeltingFilterTipOption pageAccessorySmeltingFilterTipOption)
		{
			_sourceData = pageAccessorySmeltingFilterTipOption.FilterTypeData ?? new List<ModuleAccessorySmeltingSortFilter.FilterTypeData>();
			_editData = DeepCloneFilterTypeData(_sourceData);
			_viewData = _editData;
			_onConfirm = pageAccessorySmeltingFilterTipOption.OnConfirm;
		}
		else
		{
			_sourceData = new List<ModuleAccessorySmeltingSortFilter.FilterTypeData>();
			_editData = new List<ModuleAccessorySmeltingSortFilter.FilterTypeData>();
			_viewData = new List<ModuleAccessorySmeltingSortFilter.FilterTypeData>();
			_onConfirm = null;
		}
		string value = "";
		if (_viewData != null && _editData.Count > 0)
		{
			value = _viewData.get_Item(0).Title;
		}
		m_txtTitle.Value = value;
		m_btnConfirm.Add = OnClickConfirm;
		m_btnClose.Add = CloseSelf;
		m_btnBg.Add = CloseSelf;
		m_txtInputFieldTip.Value = TDWordsTable.GetValue("ui_accessory_filter_input_box_notice_text");
		RefreshView();
	}

	private void OnInputValueChange(string value)
	{
		_searchValue = value ?? string.Empty;
		RebuildViewDataBySearch();
	}

	private void RebuildViewDataBySearch()
	{
		if (_editData == null)
		{
			_viewData = new List<ModuleAccessorySmeltingSortFilter.FilterTypeData>();
			RefreshView();
			return;
		}
		if (string.IsNullOrWhiteSpace(_searchValue))
		{
			_viewData = _editData;
			RefreshView();
			return;
		}
		Regex regex = new Regex(Regex.Escape(_searchValue), RegexOptions.IgnoreCase);
		List<ModuleAccessorySmeltingSortFilter.FilterTypeData> list = new List<ModuleAccessorySmeltingSortFilter.FilterTypeData>(_editData.Count);
		foreach (ModuleAccessorySmeltingSortFilter.FilterTypeData editDatum in _editData)
		{
			if (editDatum == null)
			{
				continue;
			}
			List<ModuleAccessorySmeltingSortFilter.FilterElementData> list2 = new List<ModuleAccessorySmeltingSortFilter.FilterElementData>(editDatum.ElementData?.Count ?? 0);
			if (editDatum.ElementData != null)
			{
				foreach (ModuleAccessorySmeltingSortFilter.FilterElementData elementDatum in editDatum.ElementData)
				{
					if (elementDatum != null)
					{
						string input = elementDatum.Name ?? string.Empty;
						if (regex.IsMatch(input))
						{
							list2.Add(elementDatum);
						}
					}
				}
			}
			if (list2.Count > 0)
			{
				list.Add(new ModuleAccessorySmeltingSortFilter.FilterTypeData
				{
					Type = editDatum.Type,
					ShowType = editDatum.ShowType,
					Title = editDatum.Title,
					ElementData = list2
				});
			}
		}
		_viewData = list;
		RefreshView();
	}

	private void RefreshView()
	{
		m_listFilterType.Count = _viewData?.Count ?? 0;
	}

	private void ListHandle_TypeFilter(GameObject go, int index, bool arg2, CellAccessorySmeltingFilterTipType cell)
	{
		if (_viewData != null && index >= 0 && index < _viewData.Count)
		{
			ModuleAccessorySmeltingSortFilter.FilterTypeData data = _viewData.get_Item(index);
			cell.SetData(data, null);
		}
	}

	private void OnClickClear()
	{
		if (_editData == null)
		{
			return;
		}
		foreach (ModuleAccessorySmeltingSortFilter.FilterTypeData editDatum in _editData)
		{
			if (editDatum == null || editDatum.ElementData == null)
			{
				continue;
			}
			foreach (ModuleAccessorySmeltingSortFilter.FilterElementData elementDatum in editDatum.ElementData)
			{
				if (elementDatum != null)
				{
					elementDatum.IsOn = false;
				}
			}
		}
		RebuildViewDataBySearch();
	}

	private void OnClickConfirm()
	{
		ApplyEditDataToSourceData();
		_onConfirm?.Invoke();
		CloseSelf();
	}

	private void CloseSelf()
	{
		UIManager.Close(name);
	}

	private void ApplyEditDataToSourceData()
	{
		if (_sourceData == null || _editData == null)
		{
			return;
		}
		Dictionary<ModuleAccessorySmeltingSortFilter.EFilterType, ModuleAccessorySmeltingSortFilter.FilterTypeData> dictionary = _sourceData.Where((ModuleAccessorySmeltingSortFilter.FilterTypeData t) => t != null).ToDictionary((ModuleAccessorySmeltingSortFilter.FilterTypeData t) => t.Type, (ModuleAccessorySmeltingSortFilter.FilterTypeData t) => t);
		foreach (ModuleAccessorySmeltingSortFilter.FilterTypeData editDatum in _editData)
		{
			if (editDatum == null || !dictionary.TryGetValue(editDatum.Type, out var value) || value.ElementData == null || editDatum.ElementData == null)
			{
				continue;
			}
			Dictionary<int, ModuleAccessorySmeltingSortFilter.FilterElementData> dictionary2 = value.ElementData.Where((ModuleAccessorySmeltingSortFilter.FilterElementData e) => e != null).ToDictionary((ModuleAccessorySmeltingSortFilter.FilterElementData e) => e.Id, (ModuleAccessorySmeltingSortFilter.FilterElementData e) => e);
			foreach (ModuleAccessorySmeltingSortFilter.FilterElementData elementDatum in editDatum.ElementData)
			{
				if (elementDatum != null && dictionary2.TryGetValue(elementDatum.Id, out var value2))
				{
					value2.IsOn = elementDatum.IsOn;
				}
			}
		}
	}

	private List<ModuleAccessorySmeltingSortFilter.FilterTypeData> DeepCloneFilterTypeData(List<ModuleAccessorySmeltingSortFilter.FilterTypeData> source)
	{
		if (source == null)
		{
			return new List<ModuleAccessorySmeltingSortFilter.FilterTypeData>();
		}
		List<ModuleAccessorySmeltingSortFilter.FilterTypeData> list = new List<ModuleAccessorySmeltingSortFilter.FilterTypeData>(source.Count);
		foreach (ModuleAccessorySmeltingSortFilter.FilterTypeData item in source)
		{
			list.Add(CloneFilterTypeData(item));
		}
		return list;
	}

	private ModuleAccessorySmeltingSortFilter.FilterTypeData CloneFilterTypeData(ModuleAccessorySmeltingSortFilter.FilterTypeData source)
	{
		if (source == null)
		{
			return null;
		}
		ModuleAccessorySmeltingSortFilter.FilterTypeData filterTypeData = new ModuleAccessorySmeltingSortFilter.FilterTypeData
		{
			Type = source.Type,
			ShowType = source.ShowType,
			Title = source.Title,
			ElementData = new List<ModuleAccessorySmeltingSortFilter.FilterElementData>(source.ElementData?.Count ?? 0)
		};
		if (source.ElementData != null)
		{
			foreach (ModuleAccessorySmeltingSortFilter.FilterElementData elementDatum in source.ElementData)
			{
				filterTypeData.ElementData.Add(CloneFilterElementData(elementDatum, filterTypeData));
			}
		}
		return filterTypeData;
	}

	private ModuleAccessorySmeltingSortFilter.FilterElementData CloneFilterElementData(ModuleAccessorySmeltingSortFilter.FilterElementData source, ModuleAccessorySmeltingSortFilter.FilterTypeData typeData)
	{
		if (source == null)
		{
			return null;
		}
		return new ModuleAccessorySmeltingSortFilter.FilterElementData
		{
			Id = source.Id,
			TypeData = typeData,
			ShowIcon = source.ShowIcon,
			Icon = source.Icon,
			elementType = source.elementType,
			isElementType = source.isElementType,
			isProfession = source.isProfession,
			ShowName = source.ShowName,
			Name = source.Name,
			Bg = source.Bg,
			IsOn = source.IsOn
		};
	}

	private List<ModuleAccessorySmeltingSortFilter.FilterElementData> GetSelectedElements(List<ModuleAccessorySmeltingSortFilter.FilterTypeData> data)
	{
		if (data == null)
		{
			return new List<ModuleAccessorySmeltingSortFilter.FilterElementData>();
		}
		return (from e in data.Where((ModuleAccessorySmeltingSortFilter.FilterTypeData t) => t != null && t.ElementData != null).SelectMany((ModuleAccessorySmeltingSortFilter.FilterTypeData t) => t.ElementData)
			where e?.IsOn ?? false
			select e).ToList();
	}
}
