using System.Collections.Generic;

public class BadgeExchangeItemData : SpecificGoodsItemData
{
	public int badgeType;

	public void Record(string typeStr, string goodsId, int soldTimes, int maxTimes, bool isSoldOut)
	{
		base.goodsId = goodsId;
		base.soldTimes = soldTimes;
		base.maxTimes = maxTimes;
		base.isSoldOut = isSoldOut;
		badgeType = int.Parse(typeStr);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(goodsId);
		goodsType = readOnlyDictionary.get_Item("goods_type");
		string text = readOnlyDictionary.get_Item("resInfo");
		string[] array = text.Split('-');
		resourceGet = new ResourceModel();
		resourceGet.r_type = int.Parse(array[0]);
		resourceGet.r_id = int.Parse(array[1]);
		resourceGet.r_num = long.Parse(array[2]);
		string text2 = readOnlyDictionary.get_Item("sub_common_res");
		string[] array2 = text2.Split('-');
		resourceSub = new ResourceModel();
		resourceSub.r_type = int.Parse(array2[0]);
		resourceSub.r_id = int.Parse(array2[1]);
		resourceSub.r_num = long.Parse(array2[2]);
	}
}
