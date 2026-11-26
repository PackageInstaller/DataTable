using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleItemDecomposeOptions : UIModuleOptions
{
	public List<int> TabIdList;

	public int DefaultTabIndex;

	public PageAccessorySmeltingQuickSelect.QuickSelectFilterResult DefaultQuickFilterData;

	public bool IncludeStarUpItems = true;

	public bool IncludeEnhancedItems = true;

	public List<int> DefaultSelectedGuids;

	public bool AutoRegisterBagEvents = true;

	public Func<List<ModuleItemDecompose.SelectItem>> OnRequestSourceItems;

	public Action<List<ModuleItemDecompose.SelectItem>, List<CellBasicItemParams>> OnConfirm;

	public Action<List<ModuleItemDecompose.SelectItem>> OnSelectionChanged;

	public Action<List<CellBasicItemParams>> OnRewardChanged;

	public Action<ModuleItemDecompose.SelectItem> OnPreviewChanged;

	public Action<string> OnShowMessage;

	public Action RegisterEvents;

	public Action UnregisterEvents;

	public override void OnReset()
	{
		base.OnReset();
		TabIdList = null;
		DefaultTabIndex = 0;
		DefaultQuickFilterData = null;
		IncludeStarUpItems = true;
		IncludeEnhancedItems = true;
		DefaultSelectedGuids = null;
		AutoRegisterBagEvents = true;
		OnRequestSourceItems = null;
		OnConfirm = null;
		OnSelectionChanged = null;
		OnRewardChanged = null;
		OnPreviewChanged = null;
		OnShowMessage = null;
		RegisterEvents = null;
		UnregisterEvents = null;
	}
}
