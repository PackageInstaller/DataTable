using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.SortFilter;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageMountSnackBag")]
public class PageMountSnackBag : Page
{
	private enum SnackSortKey
	{
		stamina,
		amount,
		rarity
	}

	protected const string BTN_CLOSE = "btn_Close";

	protected const string BTN_ONE_KEY = "btn_OneKey";

	protected const string TXT_SATIETY = "txt_satiety";

	protected const string GB_FOOD_ICON = "gb_foodIcon";

	protected const string GB_FOOD_ICON_EMPTY = "gb_foodIconEmpty";

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LButtonBinderWrap<UnityAction> m_btnOneKey;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSatiety;

	protected GameObjectBinderWrapBool m_gbFoodIcon;

	protected GameObjectBinderWrapBool m_gbFoodIconEmpty;

	protected const string MODULE_MOUNT_SNACK_BAG = "Module_MountSnackBag";

	protected const string MODULE_MOUNT_SNACK_AUTO_USE = "Module_MountSnackAutoUse";

	protected const string MODULE_SELECT_ITEM_UI_BINDING1 = "Module_SelectItemUIBinding1";

	protected const string MODULE_SELECT_ITEM_UI_BINDING2 = "Module_SelectItemUIBinding2";

	protected const string MODULE_SELECT_ITEM_UI_BINDING3 = "Module_SelectItemUIBinding3";

	protected const string MODULE_SELECT_ITEM_UI_BINDING4 = "Module_SelectItemUIBinding4";

	protected const string LIST_SNACK = "list_snack";

	protected const string MODULE_FILTER_SORT_DARK_UI_BINDING = "moduleFilterSortDarkUIBinding";

	protected const string MODULE_SATIETY_EFFECT_UI_BINDING = "ModuleSatietyEffectUIBinding";

	protected const string MODULE_MOUNT_SNACK_SELECT_UI_BINDING = "ModuleMountSnackSelectUIBinding";

	protected const string ANIM_FOOD_ICON = "anim_foodIcon";

	protected const string ANIM_SATIETY = "anim_satiety";

	protected UIBinding m_moduleMountSnackBag;

	protected UIBinding m_moduleMountSnackAutoUse;

	protected UIBinding m_moduleSelectItemUibinding1;

	protected UIBinding m_moduleSelectItemUibinding2;

	protected UIBinding m_moduleSelectItemUibinding3;

	protected UIBinding m_moduleSelectItemUibinding4;

	protected LGridView m_listSnack;

	protected UIBinding m_moduleFilterSortDarkUIBinding;

	protected UIBinding m_moduleSatietyEffectUibinding;

	protected UIBinding m_moduleMountSnackSelectUibinding;

	protected Animation m_animFoodIcon;

	protected Animation m_animSatiety;

	private TableComponent<CellIconItemSatiety> m_snackItemTable;

	private CellMountSnackAutoUse m_moduleAutoUse;

	private CellMountSnackSelectedItem m_moduleSelectItem1;

	private CellMountSnackSelectedItem m_moduleSelectItem2;

	private CellMountSnackSelectedItem m_moduleSelectItem3;

	private CellMountSnackSelectedItem m_moduleSelectItem4;

	private ModuleSortFilterCSharp m_moduleFilter;

	private ModuleSatietyEffect m_moduleSatietyEffect;

	private ModuleSnackSelect m_moduleSnackSelect;

	private const int SELECT_SLOT_COUNT = 4;

	private const int MIN_SNACK_LIST_COUNT = 10;

	private const int SNACK_BAG_TYPE = 1;

	private const string m_filterCountKey = "menu_common_amount";

	private const string m_filterValuekey = "ui_kibo_snackbag_hungerpoint";

	private const string m_filterRarity = "menu_common_rarity";

	private const float m_selectYOffset = 100f;

	private List<FilterSortRuleData> m_sortRules;

	private int MAX_SNACK_STACK = 999;

	private List<int> m_snackItemIds = new List<int>();

	private int[] m_selectedItemIds = new int[4];

	private int[] m_selectedItemNums = new int[4];

	private int[] m_oldSelectedItemIds = new int[4];

	private int[] m_oldSelectedItemNums = new int[4];

	private CellMountSnackSelectedItem[] m_selectItemSlots;

	private const string AREA_TOP = "topArea";

	private const string AREA_BAG = "bagArea";

	private const string AREA_FILTER = "filterArea";

	private const string AREA_SELECT = "selectArea";

	private UINavigationBinding m_navBinding;

	private int m_lastClickedItemId;

	private bool m_hasInitSelectArea;

	private int m_curSatiety;

	private Tween m_satietyTween;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleMountSnackBag = bind.GetComponent<UIBinding>("Module_MountSnackBag");
		m_moduleMountSnackAutoUse = bind.GetComponent<UIBinding>("Module_MountSnackAutoUse");
		m_moduleSelectItemUibinding1 = bind.GetComponent<UIBinding>("Module_SelectItemUIBinding1");
		m_moduleSelectItemUibinding2 = bind.GetComponent<UIBinding>("Module_SelectItemUIBinding2");
		m_moduleSelectItemUibinding3 = bind.GetComponent<UIBinding>("Module_SelectItemUIBinding3");
		m_moduleSelectItemUibinding4 = bind.GetComponent<UIBinding>("Module_SelectItemUIBinding4");
		m_listSnack = bind.GetComponent<LGridView>("list_snack");
		m_moduleFilterSortDarkUIBinding = bind.GetComponent<UIBinding>("moduleFilterSortDarkUIBinding");
		m_moduleSatietyEffectUibinding = bind.GetComponent<UIBinding>("ModuleSatietyEffectUIBinding");
		m_moduleMountSnackSelectUibinding = bind.GetComponent<UIBinding>("ModuleMountSnackSelectUIBinding");
		m_animFoodIcon = bind.GetComponent<Animation>("anim_foodIcon");
		m_animSatiety = bind.GetComponent<Animation>("anim_satiety");
		m_navBinding = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_Close", bind);
		m_btnOneKey = new LButtonBinderWrap<UnityAction>("btn_OneKey", bind);
		m_txtSatiety = new LTextMeshProUGUIBinderWrap<string>("txt_satiety", bind);
		m_gbFoodIcon = new GameObjectBinderWrapBool("gb_foodIcon", bind);
		m_gbFoodIconEmpty = new GameObjectBinderWrapBool("gb_foodIconEmpty", bind);
	}

	public override void Created()
	{
		m_snackItemTable = AddComponent<TableComponent<CellIconItemSatiety>>();
		MAX_SNACK_STACK = TDGameTable.QueryInt(ConstType.SNACKBAG_SLOT_FOOD_MAX_LIMIT);
		m_btnClose.Add = OnCloseClick;
		m_btnOneKey.Add = OnOneKeyClick;
		m_moduleAutoUse = AddModule<CellMountSnackAutoUse, GameObject>(this, m_moduleMountSnackAutoUse.gameObject);
		m_moduleSelectItem1 = AddModuleMulti<CellMountSnackSelectedItem, GameObject>(this, m_moduleSelectItemUibinding1.gameObject);
		m_moduleSelectItem2 = AddModuleMulti<CellMountSnackSelectedItem, GameObject>(this, m_moduleSelectItemUibinding2.gameObject);
		m_moduleSelectItem3 = AddModuleMulti<CellMountSnackSelectedItem, GameObject>(this, m_moduleSelectItemUibinding3.gameObject);
		m_moduleSelectItem4 = AddModuleMulti<CellMountSnackSelectedItem, GameObject>(this, m_moduleSelectItemUibinding4.gameObject);
		m_moduleFilter = AddModule<ModuleSortFilterCSharp, GameObject>(this, m_moduleFilterSortDarkUIBinding.gameObject);
		m_moduleSatietyEffect = AddModule<ModuleSatietyEffect, GameObject>(this, m_moduleSatietyEffectUibinding.gameObject);
		m_moduleSatietyEffect?.SetActive(isActive: false);
		m_moduleSnackSelect = AddModule<ModuleSnackSelect, GameObject>(this, m_moduleMountSnackSelectUibinding.gameObject);
		m_moduleSnackSelect?.SetActive(isActive: false);
		m_selectItemSlots = new CellMountSnackSelectedItem[4] { m_moduleSelectItem1, m_moduleSelectItem2, m_moduleSelectItem3, m_moduleSelectItem4 };
		for (int i = 0; i < 4; i++)
		{
			int slotIndex = i;
			m_selectItemSlots[i].OnRemoveCallback = () =>
			{
				OnRemoveSelectedItem(slotIndex);
			};
		}
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnBagChange);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.refreshSnackBag, OnBagChange);
		LGridView listSnack = m_listSnack;
		listSnack.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listSnack.cellOnUseDelegate, new CellOnUseDelegate(OnListAddSnackItem));
		LGridView listSnack2 = m_listSnack;
		listSnack2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(listSnack2.refreshCellsFinish, new RefreshCellsFinish(OnSnackListRefreshFinish));
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshView();
		_InitFilter();
	}

	public override void OnClose()
	{
		if (m_moduleAutoUse != null)
		{
			int snackBagThreshold = AzurWorld.BagMgr.getSnackBagThreshold(1);
			if (m_moduleAutoUse.CurrentValue != snackBagThreshold)
			{
				SendSetSnackBagNum(m_moduleAutoUse.CurrentValue);
			}
		}
		LGridView listSnack = m_listSnack;
		listSnack.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listSnack.cellOnUseDelegate, new CellOnUseDelegate(OnListAddSnackItem));
		LGridView listSnack2 = m_listSnack;
		listSnack2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(listSnack2.refreshCellsFinish, new RefreshCellsFinish(OnSnackListRefreshFinish));
		m_btnClose.Remove = OnCloseClick;
		m_btnOneKey.Remove = OnOneKeyClick;
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnBagChange);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.refreshSnackBag, OnBagChange);
		m_satietyTween?.Kill();
		m_satietyTween = null;
		base.OnClose();
	}

	private void RefreshView()
	{
		m_moduleAutoUse.Init(_OnClickTip);
		RefreshSnackList();
		RefreshSelectedItems();
		_RefreshSatiety();
	}

	private void RefreshSnackList()
	{
		m_snackItemIds.Clear();
		List<CellBasicItemParams> commonItemDataList = AzurWorld.BagMgr.GetCommonItemDataList(4);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (CellBasicItemParams item in commonItemDataList)
		{
			if (!hashSet.Contains(item.itemId))
			{
				TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData(item.itemId);
				if (data != null && data.satietyScore > 0)
				{
					m_snackItemIds.Add(item.itemId);
					hashSet.Add(item.itemId);
				}
			}
		}
		_ResortSnackList();
	}

	private void RefreshSelectedItems()
	{
		Array.Copy(m_selectedItemIds, m_oldSelectedItemIds, 4);
		Array.Copy(m_selectedItemNums, m_oldSelectedItemNums, 4);
		for (int i = 0; i < 4; i++)
		{
			SnackSlot snackBagSlot = AzurWorld.BagMgr.GetSnackBagSlot(1, i);
			if (snackBagSlot != null && snackBagSlot.itemId != 0)
			{
				int itemId = (int)snackBagSlot.itemId;
				int itemNum = (int)snackBagSlot.itemNum;
				bool flag = false;
				for (int j = 0; j < 4; j++)
				{
					if (m_oldSelectedItemIds[j] != 0 && m_oldSelectedItemIds[j] == itemId && m_oldSelectedItemNums[j] == itemNum)
					{
						m_oldSelectedItemIds[j] = 0;
						flag = true;
						break;
					}
				}
				m_selectedItemIds[i] = itemId;
				m_selectedItemNums[i] = itemNum;
				m_selectItemSlots[i].SetData(itemId, itemNum, !flag);
			}
			else
			{
				m_selectedItemIds[i] = 0;
				m_selectedItemNums[i] = 0;
				m_selectItemSlots[i].SetData(0, 0);
			}
		}
	}

	private void _InitFilter()
	{
		List<SortOptionData> sortDropdownOptions = new List<SortOptionData>
		{
			new SortOptionData
			{
				key = 0,
				name = TDWordsTable.GetValue("ui_kibo_snackbag_hungerpoint"),
				isDefaultSelected = true,
				defaultAscending = false
			},
			new SortOptionData
			{
				key = 1,
				name = TDWordsTable.GetValue("menu_common_amount"),
				isDefaultSelected = false,
				defaultAscending = false
			},
			new SortOptionData
			{
				key = 2,
				name = TDWordsTable.GetValue("menu_common_rarity"),
				isDefaultSelected = false,
				defaultAscending = false
			}
		};
		ModuleFilterSortParams data = new ModuleFilterSortParams
		{
			bShowDropDown = true,
			bShowReverseButton = true,
			sortDropdownOptions = sortDropdownOptions,
			onSortRulesChanged = _OnSortRulesChange,
			OnClickDropdown = _OnClickDropDown,
			selectedAscending = false
		};
		m_moduleFilter.SetData(data);
	}

	private void _OnSortRulesChange(List<FilterSortRuleData> sortRules)
	{
		m_sortRules = sortRules;
		_ResortSnackList();
		if (UIPageAreaStateMachine.instance.IsCurrentArea(name, "filterArea"))
		{
			UIPageAreaStateMachine.instance.Pop();
		}
	}

	private void _ResortSnackList()
	{
		if (m_sortRules != null && m_sortRules.Count > 0)
		{
			m_snackItemIds.Sort((int a, int b) =>
			{
				int num2 = ModuleSortFilterCSharp.CompareRuleChain(a, b, m_sortRules, _CompareSnackBySortKey);
				return (num2 != 0) ? num2 : _CompareSnackFallback(a, b);
			});
		}
		else
		{
			m_snackItemIds.Sort((int a, int b) => _CompareSnackFallback(a, b));
		}
		int num = ((m_snackItemIds.Count < 10) ? 10 : m_snackItemIds.Count);
		while (m_snackItemIds.Count < num)
		{
			m_snackItemIds.Add(0);
		}
		m_listSnack.totalCount = num;
		m_listSnack.ReloadData();
	}

	private int _CompareSnackBySortKey(int a, int b, int key, bool ascending)
	{
		if (a == 0 || b == 0)
		{
			if (a != 0)
			{
				return -1;
			}
			if (b != 0)
			{
				return 1;
			}
			return 0;
		}
		switch ((SnackSortKey)key)
		{
		case SnackSortKey.stamina:
		{
			TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData(a);
			TDFood data2 = TDBaseTable<TDFoodTable, TDFood, int>.GetData(b);
			int va2 = ((data != null) ? data.satietyScore : 0);
			int vb2 = ((data2 != null) ? data2.satietyScore : 0);
			return ModuleSortFilterCSharp.CompareInt(va2, vb2, ascending);
		}
		case SnackSortKey.amount:
			return ModuleSortFilterCSharp.CompareInt(AzurWorld.BagMgr.getItemNumByItemId(a), AzurWorld.BagMgr.getItemNumByItemId(b), ascending);
		case SnackSortKey.rarity:
		{
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(3, a);
			ItemManager.ItemConfigData itemConfig2 = AzurWorld.ItemMgr.getItemConfig(3, b);
			int va = itemConfig?.quality ?? 0;
			int vb = itemConfig2?.quality ?? 0;
			return ModuleSortFilterCSharp.CompareInt(va, vb, ascending);
		}
		default:
			return 0;
		}
	}

	private int _CompareSnackFallback(int a, int b)
	{
		if (a == 0 || b == 0)
		{
			if (a != 0)
			{
				return -1;
			}
			if (b != 0)
			{
				return 1;
			}
			return 0;
		}
		TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData(a);
		TDFood data2 = TDBaseTable<TDFoodTable, TDFood, int>.GetData(b);
		int num = ((data != null) ? data.satietyScore : 0);
		int num2 = ((data2 != null) ? data2.satietyScore : 0);
		if (num != num2)
		{
			return num2.CompareTo(num);
		}
		long num3 = AzurWorld.BagMgr.getItemNumByItemId(a);
		long num4 = AzurWorld.BagMgr.getItemNumByItemId(b);
		if (num3 != num4)
		{
			return num4.CompareTo(num3);
		}
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(3, a);
		ItemManager.ItemConfigData itemConfig2 = AzurWorld.ItemMgr.getItemConfig(3, b);
		int num5 = itemConfig?.quality ?? 0;
		int num6 = itemConfig2?.quality ?? 0;
		if (num5 != num6)
		{
			return num6.CompareTo(num5);
		}
		return a.CompareTo(b);
	}

	private void OnListAddSnackItem(LTableViewCell cell, bool isStart, bool isReload)
	{
		int num = m_snackItemIds.get_Item(cell.id);
		CellIconItemSatiety cellIconItemSatiety = m_snackItemTable.Spawn(cell.gameObject);
		if (num <= 0)
		{
			cellIconItemSatiety.SetDataContent(new CellSatietyBagItemParams
			{
				itemId = 0,
				itemNum = 0,
				itemType = 0,
				itemName = string.Empty,
				satietyScore = 0,
				isEmpty = true
			});
		}
		else
		{
			TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData(num);
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(num);
			cellIconItemSatiety.SetDataContent(new CellSatietyBagItemParams
			{
				itemId = num,
				itemNum = AzurWorld.BagMgr.getItemNumByItemId(num),
				itemType = 3,
				itemName = ((data2 != null) ? data2.name.ToString() : string.Empty),
				satietyScore = ((data != null) ? data.satietyScore : 0),
				isEmpty = false,
				isDisableBuff = true
			});
			cellIconItemSatiety.OnClickItemCallback = OnSnackItemClick;
		}
	}

	private void OnSnackItemClick(CellSatietyBagItemParams data)
	{
		if (data == null || data.isEmpty)
		{
			return;
		}
		m_moduleSnackSelect?.InitModule(data.itemId, _SetSnackItem, _OnCloseSelectModule);
		m_moduleSnackSelect?.SetActive(isActive: true);
		int num = m_snackItemIds.IndexOf(data.itemId);
		if (num >= 0)
		{
			LTableViewCell itemByIndex = m_listSnack.GetItemByIndex(num);
			if (itemByIndex != null)
			{
				m_moduleSnackSelect?.SetPositionByTarget(itemByIndex.gameObject, 100f);
			}
		}
		if (!m_hasInitSelectArea)
		{
			m_hasInitSelectArea = true;
			UniTask.Delay(300).ContinueWith(() =>
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(name, "selectArea", isReplace: false, -1, -1, isPop: false, ignoreSwitchCheck: true);
			}).Forget();
		}
		else
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "selectArea", isReplace: false, -1, -1, isPop: false, ignoreSwitchCheck: true);
		}
	}

	private void OnRemoveSelectedItem(int slotIndex)
	{
		if (slotIndex >= 0 && slotIndex < 4)
		{
			m_selectedItemIds[slotIndex] = 0;
			m_selectedItemNums[slotIndex] = 0;
			m_selectItemSlots[slotIndex].SetData(0, 0);
			SendOperateSnackBag(slotIndex, 0);
		}
	}

	private void _SetSnackItem(int itemId, int num)
	{
		m_lastClickedItemId = itemId;
		if (UIPageAreaStateMachine.instance.IsCurrentArea(name, "selectArea"))
		{
			UIPageAreaStateMachine.instance.Pop();
		}
		int num2 = num;
		for (int i = 0; i < 4; i++)
		{
			if (m_selectedItemIds[i] == itemId)
			{
				int num3 = m_selectedItemNums[i];
				int num4 = MAX_SNACK_STACK - num3;
				if (num4 > 0 && num2 > 0)
				{
					int num5 = ((num2 < num4) ? num2 : num4);
					int num6 = num3 + num5;
					m_selectedItemNums[i] = num6;
					m_selectItemSlots[i].SetData(itemId, num6);
					SendOperateSnackBag(i, itemId, num5);
					num2 -= num5;
				}
				if (num2 <= 0)
				{
					return;
				}
			}
		}
		while (num2 > 0)
		{
			int num7 = -1;
			for (int j = 0; j < 4; j++)
			{
				if (m_selectedItemIds[j] <= 0)
				{
					num7 = j;
					break;
				}
			}
			if (num7 < 0)
			{
				m_lastClickedItemId = 0;
				if (num2 >= num)
				{
					LuaShitManager.FlyMsgManager.DoFunc<string, string>("showNormalMsg", TDWordsTable.GetValue("ui_kibo_snackbag_tips1_full"));
				}
				break;
			}
			int num8 = ((num2 < MAX_SNACK_STACK) ? num2 : MAX_SNACK_STACK);
			m_selectedItemIds[num7] = itemId;
			m_selectedItemNums[num7] = num8;
			m_selectItemSlots[num7].SetData(itemId, num8);
			SendOperateSnackBag(num7, itemId, num8);
			num2 -= num8;
		}
	}

	private void _RefreshSatiety()
	{
		bool hasFood = false;
		SnackBag snackBag = AzurWorld.BagMgr.GetSnackBag(1);
		if (snackBag == null || snackBag.items == null || snackBag.items.Count == 0)
		{
			SetSatiety(0);
			UpdateFoodIconShow(hasFood);
			return;
		}
		uint num = 0u;
		foreach (SnackSlot item in snackBag.items)
		{
			if (item != null && item.itemId != 0)
			{
				hasFood = true;
				TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData((int)item.itemId);
				if (data != null)
				{
					num += (uint)(int)(data.satietyScore * item.itemNum);
				}
			}
		}
		UpdateFoodIconShow(hasFood);
		SetSatiety((int)num);
	}

	private void SetSatiety(int satiety)
	{
		if (satiety == m_curSatiety)
		{
			m_satietyTween?.Kill();
			m_satietyTween = null;
			m_txtSatiety.Value = satiety.ToString();
			return;
		}
		m_animFoodIcon?.Rewind();
		m_animFoodIcon?.Play();
		m_animSatiety?.Rewind();
		m_animSatiety?.Play();
		int fromSatiety = m_curSatiety;
		m_satietyTween?.Kill();
		m_satietyTween = DOTween.To(() => fromSatiety, (float x) =>
		{
			int num = Mathf.RoundToInt(x);
			m_txtSatiety.Value = num.ToString();
		}, satiety, 0.6f).SetEase(Ease.OutQuart).OnComplete(() =>
		{
			m_curSatiety = satiety;
			m_satietyTween = null;
		});
	}

	private void UpdateFoodIconShow(bool hasFood)
	{
		m_gbFoodIcon.Value = hasFood;
		m_gbFoodIconEmpty.Value = !hasFood;
	}

	private void OnCloseClick()
	{
		UIManager.Close(name);
	}

	private bool CheckSnackItemNull()
	{
		if (m_snackItemIds.Count == 0)
		{
			return true;
		}
		foreach (int snackItemId in m_snackItemIds)
		{
			if (snackItemId > 0)
			{
				return false;
			}
		}
		return true;
	}

	private void OnOneKeyClick()
	{
		if (CheckSnackItemNull())
		{
			LuaShitManager.FlyMsgManager.DoFunc<string, string>("showNormalMsg", TDWordsTable.GetValue("ui_kibo_snackbag_tips4_nofood"));
			return;
		}
		bool flag = false;
		for (int i = 0; i < m_snackItemIds.Count; i++)
		{
			int num = m_snackItemIds.get_Item(i);
			int num2 = AzurWorld.BagMgr.getItemNumByItemId(num);
			for (int j = 0; j < 4; j++)
			{
				if (m_selectedItemIds[j] == num)
				{
					int num3 = MAX_SNACK_STACK - m_selectedItemNums[j];
					if (num3 > 0 && num2 > 0)
					{
						int num4 = Math.Min(num2, num3);
						int num5 = m_selectedItemNums[j] + num4;
						m_selectedItemNums[j] = num5;
						m_selectItemSlots[j].SetData(num, num5);
						SendOperateSnackBag(j, num, num4);
						num2 -= num4;
						flag = true;
					}
					if (num2 <= 0)
					{
						break;
					}
				}
			}
			while (num2 > 0)
			{
				int num6 = -1;
				for (int k = 0; k < 4; k++)
				{
					if (m_selectedItemIds[k] <= 0)
					{
						num6 = k;
						break;
					}
				}
				if (num6 < 0)
				{
					break;
				}
				int num7 = Math.Min(num2, MAX_SNACK_STACK);
				m_selectedItemIds[num6] = num;
				m_selectedItemNums[num6] = num7;
				m_selectItemSlots[num6].SetData(num, num7);
				SendOperateSnackBag(num6, num, num7);
				num2 -= num7;
				flag = true;
			}
		}
		if (!flag)
		{
			LuaShitManager.FlyMsgManager.DoFunc<string, string>("showNormalMsg", TDWordsTable.GetValue("ui_kibo_snackbag_tips1_full"));
		}
	}

	private void _OnClickTip()
	{
		m_moduleSatietyEffect?.SetActive(isActive: true);
	}

	private void OnBagChange(EBagEvent eventType, VarList varList)
	{
		RefreshView();
	}

	private void SendOperateSnackBag(int slotIndex, int itemId, int itemNum = 0)
	{
		CSOperateSnackBag cSOperateSnackBag = ProtoFactory.Get<CSOperateSnackBag>();
		cSOperateSnackBag.sourceBag = 1u;
		cSOperateSnackBag.sourceSlot = (uint)slotIndex;
		if (itemId > 0)
		{
			cSOperateSnackBag.operateType = 1u;
			cSOperateSnackBag.itemId = (uint)itemId;
			cSOperateSnackBag.itemNum = (uint)itemNum;
		}
		else
		{
			cSOperateSnackBag.operateType = 0u;
		}
		AzurWorld.BagMgr.req_CSProtoOperateSnackBag(cSOperateSnackBag);
	}

	private void SendSetSnackBagNum(int num)
	{
		CSSetSnackBagNum cSSetSnackBagNum = ProtoFactory.Get<CSSetSnackBagNum>();
		cSSetSnackBagNum.infoes.Add(new CSSetSnackBagNum.SnackBagNum
		{
			bagType = 1u,
			num = (uint)num
		});
		AzurWorld.BagMgr.req_CSProtoSetSnackBagNum(cSSetSnackBagNum);
	}

	public override bool GamepadEsc()
	{
		if (!InputManager.IsEnableGamePad)
		{
			return false;
		}
		if (m_moduleSatietyEffect != null && m_moduleSatietyEffect.gameObject.activeSelf)
		{
			m_moduleSatietyEffect.SetActive(isActive: false).Forget();
		}
		if (m_moduleSnackSelect != null && m_moduleSnackSelect.gameObject.activeSelf)
		{
			m_moduleSnackSelect.SetActive(isActive: false).Forget();
		}
		if (m_moduleFilter != null)
		{
			m_moduleFilter.HideDropdown();
		}
		return base.GamepadEsc();
	}

	private void _OnClickDropDown(bool isShow)
	{
		if (isShow)
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "filterArea");
		}
		else if (UIPageAreaStateMachine.instance.IsCurrentArea(name, "filterArea"))
		{
			UIPageAreaStateMachine.instance.Pop();
		}
	}

	private void OnSnackListRefreshFinish()
	{
		HandleGamepadFocus();
	}

	private void HandleGamepadFocus()
	{
		bool flag = false;
		SnackBag snackBag = AzurWorld.BagMgr.GetSnackBag(1);
		if (snackBag == null || snackBag.items == null || snackBag.items.Count == 0)
		{
			return;
		}
		foreach (SnackSlot item in snackBag.items)
		{
			if (item != null && item.itemId != 0)
			{
				flag = true;
			}
		}
		if (!flag && UIPageAreaStateMachine.instance.IsCurrentArea(name, "topArea"))
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "bagArea", isReplace: true);
		}
		else if (UIPageAreaStateMachine.instance.IsCurrentArea(name, "topArea"))
		{
			m_navBinding?.SetSelectedIndex(0);
		}
		if (m_lastClickedItemId > 0 && !m_snackItemIds.Contains(m_lastClickedItemId) && UIPageAreaStateMachine.instance.IsCurrentArea(name, "bagArea"))
		{
			m_navBinding?.ResetCurrentArea();
			m_lastClickedItemId = 0;
		}
	}

	private void _OnCloseSelectModule()
	{
		if (UIPageAreaStateMachine.instance.IsCurrentArea(name, "selectArea"))
		{
			UIPageAreaStateMachine.instance.Pop();
		}
	}
}
