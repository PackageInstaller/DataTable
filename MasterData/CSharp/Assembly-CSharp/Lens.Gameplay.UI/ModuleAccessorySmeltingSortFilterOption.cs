using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleAccessorySmeltingSortFilterOption : UIModuleOptions
{
	public List<ModuleAccessorySmeltingSortFilter.EFilterType> EnabledFilterTypes;

	public List<ModuleAccessorySmeltingSortFilter.IItemInputData> ItemList;

	public Dictionary<ModuleAccessorySmeltingSortFilter.EFilterType, List<int>> DefaultSelectedMap;

	public List<ModuleAccessorySmeltingSortFilter.SortOptionData> DefaultSortList;

	public Action<List<ModuleAccessorySmeltingSortFilter.IItemInputData>> OnFilterSortResultChanged;

	public Action<List<ModuleAccessorySmeltingSortFilter.SortOptionData>> OnSortChanged;

	public Action<Dictionary<ModuleAccessorySmeltingSortFilter.EFilterType, List<int>>> OnConfirm;

	public override void OnReset()
	{
		base.OnReset();
		EnabledFilterTypes = null;
		ItemList = null;
		DefaultSelectedMap = null;
		DefaultSortList = null;
		OnFilterSortResultChanged = null;
		OnSortChanged = null;
		OnConfirm = null;
	}
}
