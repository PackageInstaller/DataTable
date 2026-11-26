using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

[CSPage("pageAccessorySmelting")]
public class PageAccessorySmelting : Page
{
	protected const string MODULE_COMMON_DECOMPOSE = "moduleCommonDecompose";

	protected UIBindingBinderWrap<ModuleItemDecompose> m_moduleCommonDecompose;

	private const int ALL_TAB = 99999999;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonDecompose = new UIBindingBinderWrap<ModuleItemDecompose>("moduleCommonDecompose", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleCommonDecompose.Dispose();
	}

	public override void Created()
	{
		InitItemDecomposeModule();
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		if (name == UIManager.GetTopPage(EUIGroup.Stack)?.name)
		{
			m_moduleCommonDecompose.Value.RefreshBagDataIfDirty();
		}
	}

	private void InitItemDecomposeModule()
	{
		m_moduleCommonDecompose.Value.SetOptions(new ModuleItemDecomposeOptions
		{
			TabIdList = BuildAccessoryTabList(),
			IncludeStarUpItems = false,
			IncludeEnhancedItems = false,
			OnRequestSourceItems = BuildAccessorySourceItems,
			OnConfirm = OnConfirmAccessoryDecompose,
			OnShowMessage = AzurWorld.FlymsgManager.ShowNormalMsg
		});
	}

	private List<int> BuildAccessoryTabList()
	{
		List<int> list = new List<int> { 99999999 };
		TDCommonItemBagType data = TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetData(2);
		if (data != null && data.subType != null)
		{
			foreach (int item in data.subType)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<ModuleItemDecompose.SelectItem> BuildAccessorySourceItems()
	{
		List<ModuleItemDecompose.SelectItem> list = new List<ModuleItemDecompose.SelectItem>();
		Dictionary<int, AccessoryManager.AccessoryItem> heroAccessory = AzurWorld.AccessoryMgr.getHeroAccessory();
		if (heroAccessory == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, AccessoryManager.AccessoryItem> item in heroAccessory)
		{
			AccessoryManager.AccessoryItem value = item.Value;
			if (value != null && value.wearHero == 0)
			{
				TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(value.accessoryId);
				if (!(data == null))
				{
					list.Add(new ModuleItemDecompose.SelectItem
					{
						guid = value.guid,
						itemType = 15,
						itemId = value.accessoryId,
						itemShowType = 2,
						level = value.level,
						quality = data.rarity,
						subType = data.type,
						wearHero = (int)value.wearHero,
						bLock = value.bLock,
						decomposes = value.decomposes,
						star = (int)value.grade,
						hasEnhance = (value.level > 0),
						bSelected = false,
						waitDecompose = false
					});
				}
			}
		}
		return list;
	}

	private void OnConfirmAccessoryDecompose(List<ModuleItemDecompose.SelectItem> selectedItems, List<CellBasicItemParams> rewardItems)
	{
		if (selectedItems == null || selectedItems.Count <= 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_accessory_smelt_chose"));
			return;
		}
		List<CellBasicItemParams> list = new List<CellBasicItemParams>(selectedItems.Count);
		foreach (ModuleItemDecompose.SelectItem selectedItem in selectedItems)
		{
			if (selectedItem != null)
			{
				list.Add(new CellBasicItemParams
				{
					guid = (ulong)selectedItem.guid,
					itemType = selectedItem.itemType,
					itemId = selectedItem.itemId,
					noReddot = true,
					noTip = true
				});
			}
		}
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		if (luaOptions?.table != null)
		{
			luaOptions.table.Set("accessoryLst", list);
			luaOptions.table.Set("itemLst", rewardItems);
			luaOptions.table.Set("itemDataList", selectedItems);
			luaOptions.table.Set<string, Action>("btnAction", () =>
			{
				RequestAccessorySmelt(selectedItems);
			});
		}
		UIManager.Open("pageAccessorySmeltingTipMedium", luaOptions);
	}

	private void RequestAccessorySmelt(List<ModuleItemDecompose.SelectItem> selectedItems)
	{
		if (selectedItems == null || selectedItems.Count == 0)
		{
			return;
		}
		List<uint> list = new List<uint>(selectedItems.Count);
		foreach (ModuleItemDecompose.SelectItem selectedItem in selectedItems)
		{
			if (selectedItem != null)
			{
				list.Add((uint)selectedItem.guid);
			}
		}
		m_moduleCommonDecompose.Value.RefreshData(clearSelection: true, clearFocus: true);
		AzurWorld.AccessoryMgr.req_CSProtoAccessorySmeltOrnament(1, list.ToArray());
	}
}
