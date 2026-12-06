using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Synthetic : UIBase
{
	[Header("\ufffdл\ufffd")]
	public DEffect_Toggle toggle;

	public Transform ItemPanel;

	public Transform SuitPanel;

	[Header("\ufffd\ufffd\ufffd\ufffdչʾ")]
	public NewCommonLoopScrollList uiList_ItemList;

	public UIInst_Sort _uiInst_sort;

	public UILabel label_itemSelectDes;

	[Header("\ufffd\ufffd\ufffd\ufffdѡ\ufffd\ufffd")]
	public Transform trans_targetSuit;

	public UILabel label_groupName;

	public UILabel label_groupEffect;

	public UILabel label_groupEffect1;

	public Transform trans_groupItemList;

	public Transform trans_groupItem;

	public Transform trans_seatList;

	public Transform trans_seatItem;

	public Transform trans_groupTypeFour;

	public Transform trans_groupTypeTwo;

	private Ctrl_ItemCombine ctrl_itemCombine;

	private List<GameData_ItemCombine> itemCombineDatas = new List<GameData_ItemCombine>();

	private ItemCombineFilterData itemCombineFilterData;

	private ItemReplaceFilterData itemReplaceFilterData;

	private int currSuitGroupType = GlobalConfig.SUIT_GROUP_Type_Four;

	private List<GameData_EquipSuitGroup> equipSuitGroupDatas = new List<GameData_EquipSuitGroup>();

	private int _curSelectedIndex;

	private CombineType currShowType = CombineType.Item;

	public override void Init()
	{
		base.Init();
		ctrl_itemCombine = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ItemCombine>();
		uiList_ItemList.refreshFunc = ItemListRenderer;
		itemCombineFilterData = new ItemCombineFilterData(new SortType[1] { SortType.Star }, new FiltType[2]
		{
			FiltType.Star,
			FiltType.Trait
		}, OnSortChanged, OnFilterChanged);
		itemReplaceFilterData = new ItemReplaceFilterData(new SortType[1] { SortType.Star }, new FiltType[2]
		{
			FiltType.Star,
			FiltType.Trait
		}, OnSortChanged, OnFilterChanged);
	}

	public override void ParseOptions(string[] options)
	{
		if (options != null && options.Length != 0 && !string.IsNullOrEmpty(options[0]) && int.TryParse(options[0], out var result))
		{
			currShowType = (CombineType)result;
		}
		RefreshPanel(noAnim: true);
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		RefreshPanel();
	}

	private void RefreshPanel(bool noAnim = false)
	{
		switch (currShowType)
		{
		case CombineType.Replace:
			toggle.SwitchTo(1, OnToggleChanged, noAnim);
			GLMisc.SetText(label_itemSelectDes, Localization.Get("UI_SyntheticSelectDes2"));
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Synthetic_Replace", PrefabName);
			break;
		case CombineType.Suit:
			toggle.SwitchTo(2, OnToggleChanged, noAnim);
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Synthetic_SuitTitle", PrefabName);
			break;
		case CombineType.Item:
			toggle.SwitchTo(0, OnToggleChanged, noAnim);
			GLMisc.SetText(label_itemSelectDes, Localization.Get("UI_SyntheticSelectDes"));
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Synthetic_ItemTitle", PrefabName);
			break;
		}
	}

	public override void Term()
	{
		base.Term();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		switch (currShowType)
		{
		case CombineType.Replace:
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Synthetic_Replace", PrefabName);
			break;
		case CombineType.Suit:
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Synthetic_SuitTitle", PrefabName);
			break;
		default:
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Synthetic_ItemTitle", PrefabName);
			break;
		}
	}

	private void ItemListRenderer(int dataIndex, Transform transform)
	{
		transform.GetComponent<UICombineItem>().RefreshItem(itemCombineDatas.get_Item(dataIndex));
		GLMisc.AddButtonListener(transform, () =>
		{
			CommonUI.ShowItemCombine(itemCombineDatas.get_Item(dataIndex).ID);
		});
	}

	private void SetSortUI()
	{
		FilterData filterData = GetFilterData();
		List<SortType> list = new List<SortType>();
		list.AddRange(filterData.Types);
		SortOrder order = filterData.Order;
		int initSortTypeIndex = Math.Max(0, list.IndexOf(filterData.CurrentType));
		List<string> list2 = new List<string>();
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add(GLMisc.GetSortTypeText(list.get_Item(i)));
		}
		_uiInst_sort.Init(list, list2, CallBack_RefreshSortData, order, initSortTypeIndex);
	}

	private void CallBack_RefreshSortData(SortType type, SortOrder order)
	{
		GetFilterData()?.SetSortAndOrder(type, order);
	}

	private FilterData GetFilterData()
	{
		if (toggle.Index == 0)
		{
			return itemCombineFilterData;
		}
		if (toggle.Index == 1)
		{
			return itemReplaceFilterData;
		}
		return null;
	}

	private void OnSortChanged()
	{
		SortItemList();
		uiList_ItemList.RefreshList(itemCombineDatas.Count);
	}

	private void OnFilterChanged()
	{
		FilterItemList();
		SortItemList();
		uiList_ItemList.RefreshList(itemCombineDatas.Count);
	}

	private void SortItemList()
	{
		FilterData filterData = GetFilterData();
		if (filterData == null)
		{
			return;
		}
		itemCombineDatas.Sort((GameData_ItemCombine a, GameData_ItemCombine b) =>
		{
			if (a.IsCanCombine != b.IsCanCombine)
			{
				if (!a.IsCanCombine)
				{
					return 1;
				}
				return -1;
			}
			if (a.trait != b.trait)
			{
				return a.trait.CompareTo(b.trait);
			}
			return (a.ItemData.rare != b.ItemData.rare && filterData.CurrentType == SortType.Star) ? ((filterData.Order == SortOrder.Ascend) ? a.ItemData.rare.CompareTo(b.ItemData.rare) : b.ItemData.rare.CompareTo(a.ItemData.rare)) : a.ID.CompareTo(b.ID);
		});
	}

	private void FilterItemList()
	{
		ctrl_itemCombine.GetItemCombineList((toggle.Index != 0) ? CombineType.Replace : CombineType.Item, itemCombineDatas);
		FilterData filterData = GetFilterData();
		if (filterData == null)
		{
			return;
		}
		for (int num = itemCombineDatas.Count - 1; num >= 0; num--)
		{
			foreach (KeyValuePair<FiltType, List<int>> filter in filterData.Filters)
			{
				if (filter.Value.Count != 0)
				{
					if (filter.Key == FiltType.Star && filter.Value.IndexOf(itemCombineDatas.get_Item(num).ItemData.rare) < 0)
					{
						itemCombineDatas.RemoveAt(num);
						break;
					}
					if (filter.Key == FiltType.Trait && filter.Value.IndexOf(itemCombineDatas.get_Item(num).trait) < 0)
					{
						itemCombineDatas.RemoveAt(num);
						break;
					}
				}
			}
		}
	}

	private void OnToggleChanged()
	{
		if (toggle.Index != 2)
		{
			GLMisc.SetActive(ItemPanel, in_enable: true);
			GLMisc.SetActive(SuitPanel, in_enable: false);
			SetSortUI();
			FilterItemList();
			SortItemList();
			uiList_ItemList.RefreshList(itemCombineDatas.Count);
		}
		else
		{
			GLMisc.SetActive(ItemPanel, in_enable: false);
			GLMisc.SetActive(SuitPanel, in_enable: true);
			RefreshSuitGroupType();
		}
	}

	private void RefreshSuitGroupType()
	{
		GLMisc.SetActive(trans_groupTypeFour, "Select", currSuitGroupType == GlobalConfig.SUIT_GROUP_Type_Four);
		GLMisc.SetActive(trans_groupTypeFour, "UnSelect", currSuitGroupType != GlobalConfig.SUIT_GROUP_Type_Four);
		GLMisc.SetActive(trans_groupTypeTwo, "Select", currSuitGroupType == GlobalConfig.SUIT_GROUP_Type_Two);
		GLMisc.SetActive(trans_groupTypeTwo, "UnSelect", currSuitGroupType != GlobalConfig.SUIT_GROUP_Type_Two);
		ctrl_itemCombine.GetEquipSuitGroup(currSuitGroupType, equipSuitGroupDatas);
		RefreshSuitGroupList(equipSuitGroupDatas);
	}

	private void RefreshSuitGroupList(List<GameData_EquipSuitGroup> groupDatas)
	{
		GLMisc.HideAllChild(trans_groupItemList);
		for (int i = 0; i < Math.Max(groupDatas.Count, 15); i++)
		{
			Transform childWithClone = GLMisc.GetChildWithClone(trans_groupItemList, i.ToString(), trans_groupItem);
			RefreshSuitGroupItem((groupDatas.Count > i) ? groupDatas.get_Item(i) : null, childWithClone);
		}
		SafeReposition(trans_groupItemList);
		ChangeSuitGroupSelect(_curSelectedIndex);
	}

	private void RefreshSuitGroupItem(GameData_EquipSuitGroup data, Transform trans)
	{
		if (data != null)
		{
			for (int i = 0; i < trans.childCount; i++)
			{
				GLMisc.SetActive(trans.GetChild(i), in_enable: true);
			}
			GLMisc.SetActive(trans, "spriteNull", in_enable: false);
			GLMisc.SetUI2DSprite(trans, "spriteIcon", MonoSingleton<UIAtlasMgr>.Get().SuitGroup.GetSprite(data.icon));
			int groupMaxRare = GetGroupMaxRare(data);
			GLMisc.SetUI2DSprite(trans, "spriteRarity", MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite("RewardBg" + groupMaxRare));
			SetStarNum(GLMisc.GetChild(trans, "Stars"), groupMaxRare);
			GLMisc.AddButtonListener(trans, () =>
			{
				ChangeSuitGroupSelect(int.Parse(trans.name));
			});
			GLMisc.SetActive(trans, "sprite_black", !CanSynthetic(data));
		}
		else
		{
			GLMisc.HideAllChild(trans);
			GLMisc.SetActive(trans, "spriteNull", in_enable: true);
			GLMisc.AddButtonListener(trans, null);
		}
	}

	private bool CanSynthetic(GameData_EquipSuitGroup data)
	{
		string[] array = data.synthetic_item.Split('|');
		if (array.Length != 0 && int.TryParse(array[0], out var result))
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_ItemCombine> dataList);
			foreach (GameData_ItemCombine item in dataList)
			{
				if (item.Flag == CombineType.Suit && item.ItemId == result)
				{
					return item.IsCanCombine;
				}
			}
		}
		return false;
	}

	private int GetGroupMaxRare(GameData_EquipSuitGroup data)
	{
		int num = 1;
		string[] array = data.synthetic_item.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
				if (data2 != null && data2.rare > num)
				{
					num = data2.rare;
				}
			}
		}
		return num;
	}

	private void ChangeSuitGroupSelect(int index)
	{
		_curSelectedIndex = index;
		for (int i = 0; i < trans_groupItemList.childCount; i++)
		{
			Transform child = trans_groupItemList.GetChild(i);
			GLMisc.SetActive(child, "Select", child.name == _curSelectedIndex.ToString());
		}
		GameData_EquipSuitGroup groupData = equipSuitGroupDatas.get_Item(_curSelectedIndex);
		RefreshSuitSeat(groupData);
		RefreshSuitDes(groupData);
	}

	private void RefreshSuitSeat(GameData_EquipSuitGroup groupData)
	{
		List<GameData_Item> seatItems = GetSeatItems(groupData);
		int count = seatItems.Count;
		for (int i = 0; i < trans_seatList.childCount; i++)
		{
			Transform child = trans_seatList.GetChild(i);
			if (count > i)
			{
				child.gameObject.SetActive(value: true);
				GameData_Item itemData = seatItems.get_Item(i);
				GLMisc.SetUI2DSprite(child, "spriteIcon", MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(itemData.icon));
				GLMisc.AddButtonListener(child, () =>
				{
					ctrl_itemCombine.GetItemCombineList(CombineType.Suit, itemCombineDatas);
					GameData_ItemCombine gameData_ItemCombine = null;
					foreach (GameData_ItemCombine itemCombineData in itemCombineDatas)
					{
						if (itemCombineData.ItemId == itemData.ID)
						{
							gameData_ItemCombine = itemCombineData;
						}
					}
					if (gameData_ItemCombine == null)
					{
						Debug.LogError($"Not find id:{itemData.ID} in GameData_ItemCombine");
					}
					else
					{
						CommonUI.ShowItemCombine(gameData_ItemCombine.ID);
					}
				});
			}
			else
			{
				child.gameObject.SetActive(value: false);
			}
		}
		SafeReposition(trans_seatList);
	}

	private List<GameData_Item> GetSeatItems(GameData_EquipSuitGroup groupData)
	{
		string[] array = groupData.synthetic_item.Split('|');
		List<GameData_Item> list = new List<GameData_Item>();
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				list.Add(Singleton<DataHub>.Get().GetData<GameData_Item>(result));
			}
		}
		return list;
	}

	private void RefreshSuitDes(GameData_EquipSuitGroup groupData)
	{
		GLMisc.SetUI2DSprite(trans_targetSuit, "spriteIcon", MonoSingleton<UIAtlasMgr>.Get().SuitGroup.GetSprite(groupData.icon));
		string[] suitGroupEffectText = GLMisc.GetSuitGroupEffectText(groupData);
		string text = (string.IsNullOrEmpty(suitGroupEffectText[0]) ? "" : (Localization.Format("UI_SuitGroupCount", 2) + ":" + suitGroupEffectText[0]));
		string text2 = (string.IsNullOrEmpty(suitGroupEffectText[1]) ? "" : (Localization.Format("UI_SuitGroupCount", 4) + ":" + suitGroupEffectText[1]));
		GLMisc.SetText(label_groupName, groupData.name);
		GLMisc.SetText(label_groupEffect, text);
		GLMisc.SetText(label_groupEffect1, text2);
	}

	private void SetStarNum(Transform parent, int num)
	{
		for (int i = 0; i < parent.childCount; i++)
		{
			parent.GetChild(i).gameObject.SetActive(i < num);
		}
		SafeReposition(parent);
	}

	private void SafeReposition(Transform trans)
	{
		UIGrid component = trans.GetComponent<UIGrid>();
		if (component != null)
		{
			component.Reposition();
		}
	}

	public void CB_ClickItemCombine()
	{
		currShowType = CombineType.Item;
		RefreshPanel();
	}

	public void CB_ClickSuitCombine()
	{
		currShowType = CombineType.Suit;
		RefreshPanel();
	}

	public void CB_ClickItemReplace()
	{
		currShowType = CombineType.Replace;
		RefreshPanel();
	}

	public void CB_ClickFilter()
	{
		FilterData filterData = GetFilterData();
		if (filterData != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopFilter });
			Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_InitData>()?.Invoke(filterData);
		}
	}

	public void CB_ClickTwo()
	{
		currSuitGroupType = GlobalConfig.SUIT_GROUP_Type_Two;
		_curSelectedIndex = 0;
		RefreshSuitGroupType();
	}

	public void CB_ClickFour()
	{
		currSuitGroupType = GlobalConfig.SUIT_GROUP_Type_Four;
		_curSelectedIndex = 0;
		RefreshSuitGroupType();
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
