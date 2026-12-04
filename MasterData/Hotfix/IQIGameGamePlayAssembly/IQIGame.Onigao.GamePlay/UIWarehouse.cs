using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIWarehouse : UIBaseWindow
{
	protected class UIB_UIWarehouse
	{
		public GameObject tag { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public GameObject empty { get; protected set; }

		public GameObject itemTipsPanel { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public ExButton buttonRecycle { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("tag", out var value);
			tag = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value2);
			loopVerticalScrollRect = value2;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value3);
			assetBar = value3;
			__binding.TryGetVariableValue<GameObject>("empty", out var value4);
			empty = value4;
			__binding.TryGetVariableValue<GameObject>("itemTipsPanel", out var value5);
			itemTipsPanel = value5;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value6);
			topLeftBack = value6;
			__binding.TryGetVariableValue<ExButton>("buttonRecycle", out var value7);
			buttonRecycle = value7;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIWarehouse",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private int WarehouseTabCount;

	private ListScrollAdapter<UIN_WarehouseTab> tabs;

	private LoopScrollAdapter<UIN_WarehouseItem> itemCells;

	private UIN_CommonItemTips itemTip;

	private int indexSelectedTab = -1;

	private List<ItemData> dataList = new List<ItemData>(8);

	private Dictionary<int, int> dicTabItemSelected = new Dictionary<int, int>(2);

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIWarehouse ui { get; set; }

	private UIMsgDispatcher currMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIWarehouse();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		WarehouseTabCount = Enum.GetValues(typeof(UIWarehouseTabType)).Length;
		ui.empty.SetActive(value: false);
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIWarehouse.assetBarItems);
		itemTip = InitChildNode<UIN_CommonItemTips>(ui.itemTipsPanel);
		tabs = InitListScroll<UIN_WarehouseTab>(ui.tag, OnTabChanged);
		tabs.InitSelector(UnitSelectType.ByExToggle, OnTabSelected);
		itemCells = InitLoopScroll<UIN_WarehouseItem>(ui.loopVerticalScrollRect, OnItemChanged);
		itemCells.InitSelector(UnitSelectType.ByExToggle, OnItemSelected);
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
	}

	protected override void OnShow(UIBaseData data)
	{
		int selectIndex = ((data is UD_UIWarehouse uD_UIWarehouse) ? uD_UIWarehouse.index : 0);
		tabs.RefillCells(WarehouseTabCount, selectIndex);
		ui.buttonRecycle.SetActive(Singleton<ExchangeModule>.Instance.CheckRecyclelMaterial());
	}

	protected override void OnHide()
	{
		ClearDataList();
	}

	protected override void AddUGUIListener()
	{
		ui.buttonRecycle.onClick.AddListener(OnRecycleBtnClick);
	}

	protected override void AddMsgListeners()
	{
		currMsgDispatcher.AddListener(MsgEventType.ItemChanged, OnMsgItemChanged);
	}

	protected override void OnDispose()
	{
	}

	private void OnTabChanged(UIN_WarehouseTab tab, int index)
	{
		tab.gameObject.name = "Toggle_Mould_" + index;
		tab.Show(index);
	}

	private void OnTabSelected(int index, UIN_WarehouseTab tab, bool isOn)
	{
		if (isOn)
		{
			indexSelectedTab = index;
			ViewRightItem();
		}
	}

	private void ViewRightItem()
	{
		InitDataList();
		int count = dataList.Count;
		if (!dicTabItemSelected.TryGetValue(indexSelectedTab, out var value))
		{
			value = 0;
		}
		itemCells.RefillCells(count, value);
		if (count == 0)
		{
			ViewItemTip(null);
		}
	}

	private void ClearDataList()
	{
		dataList.Clear();
	}

	private void InitDataList()
	{
		ClearDataList();
		foreach (ItemData value in GameDataCenter.PlayerData.item.items.Values)
		{
			if (value.cfgData.Type != ItemType.Equip && IsItemShowInThisTab(value, indexSelectedTab))
			{
				dataList.Add(value);
			}
		}
		dataList.Sort(SortItems);
	}

	private int SortItems(ItemData a, ItemData b)
	{
		CfgItem cfgData = a.cfgData;
		CfgItem cfgData2 = b.cfgData;
		if (cfgData.Sort != cfgData2.Sort)
		{
			if (cfgData.Sort <= cfgData2.Sort)
			{
				return 1;
			}
			return -1;
		}
		if (a.id <= b.id)
		{
			return 1;
		}
		return -1;
	}

	private bool IsItemShowInThisTab(ItemData itemData, int specifiedTab)
	{
		if (itemData.num > 0)
		{
			CfgItem cfgData = itemData.cfgData;
			if (cfgData != null && cfgData.IsVisible && cfgData.Tab > 0 && (specifiedTab == 0 || cfgData.Tab == specifiedTab))
			{
				return true;
			}
		}
		return false;
	}

	private void OnItemChanged(UIN_WarehouseItem item, int index)
	{
		ItemData itemData = dataList.get_Item(index);
		item.Show(itemData);
	}

	private void OnItemSelected(int index, UIN_WarehouseItem item, bool isOn)
	{
		if (isOn)
		{
			dicTabItemSelected.set_Item(indexSelectedTab, index);
			ItemData itemData = dataList.get_Item(index);
			ViewItemTip(itemData);
		}
	}

	private void ViewItemTip(ItemData itemData)
	{
		if (itemData == null)
		{
			itemTip.Hide();
		}
		else
		{
			itemTip.Show(itemData);
		}
		bool active = itemData == null || itemData.cfgData == null;
		ui.empty.SetActive(active);
	}

	private void OnMsgItemChanged()
	{
		ViewRightItem();
		ui.buttonRecycle.SetActive(Singleton<ExchangeModule>.Instance.CheckRecyclelMaterial());
	}

	private void OnRecycleBtnClick()
	{
		OpenUI<UIExchangeSoulPieces>();
	}
}
