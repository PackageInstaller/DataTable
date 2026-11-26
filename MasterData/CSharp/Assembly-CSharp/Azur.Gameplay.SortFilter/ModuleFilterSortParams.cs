using System;
using System.Collections.Generic;

namespace Azur.Gameplay.SortFilter;

public class ModuleFilterSortParams
{
	public bool bShowFilter;

	public bool bShowDropDown;

	public bool bShowReverseButton;

	public List<SortOptionData> sortDropdownOptions;

	public string dropdownText = string.Empty;

	public bool selectedAscending;

	public Action<bool> OnClickDropdown;

	public Action OnClickFilter;

	public Action<int> onFilterDropdownSelected;

	public Action<List<FilterSortRuleData>> onSortRulesChanged;

	public EModuleFilterSortStyle style;
}
