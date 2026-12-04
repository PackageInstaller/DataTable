using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_AssetBar : UIBaseNode
{
	protected class UIB_UIN_AssetBar
	{
		public GameObject item { get; protected set; }

		public GameObject showRoot { get; protected set; }

		public GameObject energyItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("item", out var value);
			item = value;
			__binding.TryGetVariableValue<GameObject>("showRoot", out var value2);
			showRoot = value2;
			__binding.TryGetVariableValue<GameObject>("energyItem", out var value3);
			energyItem = value3;
		}
	}

	private ListScrollAdapter<UIN_AssetBarItem> _assetItems;

	private List<int> _itemCids = new List<int>();

	private UIN_EnergyItem _energyItem;

	protected UIB_UIN_AssetBar ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_AssetBar();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_assetItems = InitListScroll<UIN_AssetBarItem>(ui.item, OnItemRefresh);
		_energyItem = InitChildNode<UIN_EnergyItem>(ui.energyItem, showFollowParent: true);
	}

	protected override void OnShow()
	{
		_assetItems?.RefreshCells();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(List<int> itemCids)
	{
		Show();
		_itemCids.Clear();
		if (itemCids != null && itemCids.Count > 0)
		{
			_itemCids.AddRange(itemCids);
		}
		bool flag = _itemCids.Contains(4);
		if (flag)
		{
			_energyItem.ShowEnergy();
			_itemCids.Remove(4);
		}
		else
		{
			_energyItem.Hide();
		}
		ui.showRoot.SetActive(value: true);
		_assetItems.RefillCells(_itemCids.Count);
		ui.showRoot.SetActive((_itemCids.Count > 0) | flag);
	}

	private void OnItemRefresh(UIN_AssetBarItem cell, int index)
	{
		cell.Show(_itemCids.get_Item(index));
	}
}
