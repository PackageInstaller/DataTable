using System.Collections.Generic;
using UnityEngine;

public class GiftBagGoodsItemData
{
	public string goodsId;

	public string goodsType;

	public List<ResourceModel> resourceGetList;

	public List<ResourceModel> resourceSubList;

	public int soldTimes;

	public int maxTimes;

	public bool isSoldOut;

	public SpecifiedGoodsResetTimesType resetType;

	public string realMoneyType;

	public string realMoneySymbol;

	public string realMoneyPrice;

	public string commonResPrice;

	public string goodsName;

	public string sellTime;

	public string limitedTime;

	public string goodsTex;

	public string goodsBagType;

	public long lastTime;

	public bool isOrderBuy = true;

	public bool isTokenBuy = true;

	public bool isFree;

	public int limitLv;

	public string discount;

	public virtual void Record(string goodsId, int soldTimes, int maxTimes, bool isSoldOut, bool neverBuy = false)
	{
		this.goodsId = goodsId;
		this.soldTimes = soldTimes;
		this.maxTimes = maxTimes;
		this.isSoldOut = isSoldOut;
		if (!LogicCache.DicGoodsConfig.ContainsKey(goodsId))
		{
			Debug.LogError("check goodId in t_goods?");
			return;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(goodsId);
		realMoneyType = readOnlyDictionary.get_Item("real_money_type");
		if (IAPHelper.HasGoodsLocalPrice(goodsId))
		{
			ProductDetails productDetails = IAPHelper.ProductDetailsDic.get_Item(goodsId);
			LogicUtils.ShowGoodsPrice(productDetails);
			realMoneyPrice = productDetails.realMoneyPrice;
			realMoneySymbol = productDetails.realMoneySymbol;
		}
		else
		{
			realMoneyPrice = readOnlyDictionary.get_Item("real_money_discount_price");
			if (LogicCache.DicGoodsCurrencyConfig.ContainsKey(realMoneyType))
			{
				realMoneySymbol = LogicCache.DicGoodsCurrencyConfig.get_Item(realMoneyType).get_Item("symbol");
			}
		}
		commonResPrice = readOnlyDictionary.get_Item("sub_common_res");
		goodsName = readOnlyDictionary.get_Item("name");
		goodsType = readOnlyDictionary.get_Item("goods_type");
		sellTime = readOnlyDictionary.get_Item("sell_time");
		limitedTime = readOnlyDictionary.get_Item("limited_time");
		goodsTex = readOnlyDictionary.get_Item("goods_tex");
		discount = readOnlyDictionary.get_Item("discount");
		string text = readOnlyDictionary.get_Item("resInfo");
		resourceGetList = new List<ResourceModel>();
		string[] array = text.Split(';');
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				ResourceModel resourceModel = new ResourceModel();
				string[] array3 = text2.Split('-');
				resourceModel.r_type = int.Parse(array3[0]);
				resourceModel.r_id = int.Parse(array3[1]);
				resourceModel.r_num = long.Parse(array3[2]);
				resourceGetList.Add(resourceModel);
			}
		}
		if (resourceGetList.Count > 0)
		{
			if (neverBuy && readOnlyDictionary.get_Item("first_charge_double") == "1")
			{
				ResourceModel resourceModel2 = new ResourceModel();
				resourceModel2.r_type = 4;
				resourceModel2.r_id = 4008;
				resourceModel2.r_num = resourceGetList.get_Item(0).r_num;
				resourceGetList.Add(resourceModel2);
			}
			else if (!neverBuy && !string.IsNullOrEmpty(readOnlyDictionary.get_Item("bonus_number")) && readOnlyDictionary.get_Item("bonus_number") != "0")
			{
				ResourceModel resourceModel3 = new ResourceModel();
				resourceModel3.r_type = 4;
				resourceModel3.r_id = 4008;
				resourceModel3.r_num = int.Parse(readOnlyDictionary.get_Item("bonus_number"));
				resourceGetList.Add(resourceModel3);
			}
		}
		resourceSubList = new List<ResourceModel>();
		string[] array4 = commonResPrice.Split(';');
		string[] array5 = array4;
		foreach (string text3 in array5)
		{
			if (!string.IsNullOrEmpty(text3))
			{
				ResourceModel resourceModel4 = new ResourceModel();
				string[] array6 = text3.Split('-');
				resourceModel4.r_type = int.Parse(array6[0]);
				resourceModel4.r_id = int.Parse(array6[1]);
				resourceModel4.r_num = long.Parse(array6[2]);
				resourceSubList.Add(resourceModel4);
			}
		}
		isOrderBuy = !string.IsNullOrEmpty(realMoneyPrice);
		isTokenBuy = !string.IsNullOrEmpty(commonResPrice);
		isFree = string.IsNullOrEmpty(realMoneyPrice) && string.IsNullOrEmpty(commonResPrice);
		if (LogicCache.DictGiftBagShopConfig.ContainsKey(goodsId))
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DictGiftBagShopConfig.get_Item(goodsId);
			resetType = (SpecifiedGoodsResetTimesType)int.Parse(readOnlyDictionary2.get_Item("reset_times_type"));
			goodsBagType = readOnlyDictionary2.get_Item("gift_bag_type");
			limitLv = int.Parse(readOnlyDictionary2.get_Item("limited_lv"));
		}
	}
}
