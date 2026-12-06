using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule.DataCache;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_MallItemList : MonoBehaviour
{
	public NewCommonLoopScrollList loopScrollList;

	private List<CSV_shop> _shopItemList;

	private List<int> _boughtCountList;

	public void Awake()
	{
		loopScrollList.refreshFunc = RefreshShopItem;
	}

	public void InitLoopList(List<CSV_shop> listItem, List<int> listBoughtCount, bool playAnim = true)
	{
		if (listItem != null && listBoughtCount != null)
		{
			_boughtCountList = listBoughtCount;
			_shopItemList = listItem;
			loopScrollList.InitList(_shopItemList.Count);
		}
	}

	public void RefreshShopItem(int dataIndex, Transform trans)
	{
		if (dataIndex >= _shopItemList.Count)
		{
			return;
		}
		CSV_shop cSV_shop = _shopItemList.get_Item(dataIndex);
		int boughtCount = 0;
		if (_boughtCountList.Count > dataIndex)
		{
			boughtCount = _boughtCountList.get_Item(dataIndex);
		}
		UIComponent_MallItem component = trans.GetComponent<UIComponent_MallItem>();
		if (component != null && cSV_shop != null)
		{
			if (cSV_shop.shop_id == 999)
			{
				component.RefreshRecharge(cSV_shop, boughtCount);
			}
			else
			{
				component.RefreshData(cSV_shop, boughtCount);
			}
		}
	}
}
