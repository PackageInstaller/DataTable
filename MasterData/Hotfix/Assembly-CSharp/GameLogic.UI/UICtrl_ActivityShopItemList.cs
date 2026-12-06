using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule.DataCache;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_ActivityShopItemList : MonoBehaviour
{
	public NewCommonLoopScrollList loopScrollList;

	private List<(CSV_shop, int)> _shopItemList = new List<(CSV_shop, int)>();

	public void Awake()
	{
		loopScrollList.refreshFunc = RefreshShopItem;
	}

	public void InitLoopList(List<CSV_shop> listItem, Dictionary<int, ProtoData_history> distHistory)
	{
		if (listItem == null)
		{
			return;
		}
		_shopItemList.Clear();
		for (int i = 0; i < listItem.Count; i++)
		{
			int item = 0;
			if (distHistory != null && distHistory.ContainsKey(listItem.get_Item(i).id))
			{
				item = distHistory.get_Item(listItem.get_Item(i).id).num;
			}
			_shopItemList.Add((listItem.get_Item(i), item));
		}
		loopScrollList.InitList(_shopItemList.Count);
	}

	public void RefreshShopItem(int dataIndex, Transform trans)
	{
		if (dataIndex < _shopItemList.Count)
		{
			CSV_shop item = _shopItemList.get_Item(dataIndex).Item1;
			int item2 = _shopItemList.get_Item(dataIndex).Item2;
			UIComponent_ShopItem component = trans.GetComponent<UIComponent_ShopItem>();
			if (component != null && item != null)
			{
				component.RefreshData(item, item2);
			}
		}
	}
}
