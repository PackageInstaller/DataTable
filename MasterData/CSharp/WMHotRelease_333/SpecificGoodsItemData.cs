using System.Collections.Generic;

public class SpecificGoodsItemData
{
	public string goodsId;

	public string goodsType;

	public ResourceModel resourceGet;

	public ResourceModel resourceSub;

	public int soldTimes;

	public int maxTimes;

	public bool isSoldOut;

	public SpecifiedGoodsResetTimesType resetType;

	public virtual void Record(string goodsId, int soldTimes, int maxTimes, bool isSoldOut)
	{
		this.goodsId = goodsId;
		this.soldTimes = soldTimes;
		this.maxTimes = maxTimes;
		this.isSoldOut = isSoldOut;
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
