using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MainCityBuffGroup : UIBaseNode
{
	protected class UIB_UIN_MainCityBuffGroup
	{
		public GameObject buffItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("buffItem", out var value);
			buffItem = value;
		}
	}

	private ListScrollAdapter<UIN_MaincityBuffItem> _buffList;

	private List<ItemData> _items = new List<ItemData>();

	protected UIB_UIN_MainCityBuffGroup ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MainCityBuffGroup();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_buffList = InitListScroll<UIN_MaincityBuffItem>(ui.buffItem, OnUpdateBuffItem);
	}

	protected override void OnShow()
	{
		Refresh();
	}

	protected override void OnHide()
	{
		_buffList.RefillCells(0);
		_items.Clear();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, OnItemChanged);
	}

	protected override void OnDispose()
	{
	}

	private void Refresh()
	{
		_items.Clear();
		foreach (ItemData value in GameDataCenter.PlayerData.item.items.Values)
		{
			if (value.cfgData != null && value.cfgData.Type == ItemType.Food)
			{
				_items.Add(value);
			}
		}
		_buffList.RefillCells(_items.Count);
	}

	private void OnUpdateBuffItem(UIN_MaincityBuffItem cell, int index)
	{
		cell.Show(_items.get_Item(index));
	}

	private void OnItemChanged(ItemData itemData, ItemChangeType type)
	{
		if (itemData.cfgData.Type == ItemType.Food)
		{
			Refresh();
		}
	}
}
