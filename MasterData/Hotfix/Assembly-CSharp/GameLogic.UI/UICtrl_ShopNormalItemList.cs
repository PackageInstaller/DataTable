using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule.DataCache;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_ShopNormalItemList : MonoBehaviour
{
	public NewCommonLoopScrollList loopScrollList;

	private List<CSV_shop> _shopItemList;

	private Dictionary<int, int> _boughtCountDict = new Dictionary<int, int>();

	public void Awake()
	{
		loopScrollList.refreshFunc = RefreshShopItem;
	}

	public void InitLoopList(List<CSV_shop> listItem, Dictionary<int, int> listBoughtCount, bool playAnim = true)
	{
		if (listItem != null && listBoughtCount != null)
		{
			_boughtCountDict = listBoughtCount;
			_shopItemList = listItem;
			loopScrollList.InitList(_shopItemList.Count);
		}
	}

	public void RefreshShopItem(int dataIndex, Transform trans)
	{
		if (dataIndex < _shopItemList.Count)
		{
			CSV_shop cSV_shop = _shopItemList.get_Item(dataIndex);
			int boughtCount = GetBoughtCount(cSV_shop.id);
			UIComponent_ShopItem component = trans.GetComponent<UIComponent_ShopItem>();
			if (component != null && cSV_shop != null)
			{
				component.RefreshData(cSV_shop, boughtCount);
			}
		}
	}

	public int GetBoughtCount(int id)
	{
		if (_boughtCountDict.ContainsKey(id))
		{
			return _boughtCountDict.get_Item(id);
		}
		return 0;
	}
}
