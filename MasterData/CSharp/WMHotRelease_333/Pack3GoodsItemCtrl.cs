using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Pack3GoodsItemCtrl : HotBehaviour
{
	public Text Name;

	public RawImage GoodsImg;

	public Text GoodsPrice;

	public GameObject SellOutObj;

	public Text SellOutText;

	public GameObject BuyObj;

	private GiftBagGoodsItemData _itemData;

	private void Awake()
	{
		RpcClient.inst.On("rechargeCMD", (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			string text = dictionary.get_Item("goodsId").ToString();
			if (text == _itemData.goodsId)
			{
				_itemData.soldTimes++;
				if (_itemData.soldTimes == _itemData.maxTimes)
				{
					_itemData.isSoldOut = true;
					BuyObj.SetActive(value: false);
					SellOutObj.SetActive(value: true);
				}
			}
		}, this);
	}

	private void OnDestroy()
	{
		RpcClient.inst.RemoveOn("rechargeCMD", this);
	}

	public virtual void Init(string goodsId)
	{
		SellOutText.text = string.Format("-{0}-", HotBehaviour.LANG("496"));
		Dictionary<string, object> dictionary = RecommendGoodsContentBase.netGoodsInfoDic.get_Item(goodsId);
		int soldTimes = int.Parse(dictionary.get_Item("sellNumber").ToString());
		int maxTimes = int.Parse(dictionary.get_Item("maxSellNumber").ToString());
		bool isSoldOut = bool.Parse(dictionary.get_Item("isSoldOut").ToString());
		_itemData = new GiftBagGoodsItemData();
		_itemData.Record(goodsId, soldTimes, maxTimes, isSoldOut);
		Name.text = _itemData.goodsName;
		WMResourcesHelper.LoadTextureToRawImage(GoodsImg, "ShopScene/" + _itemData.goodsTex + ".png");
		if (_itemData.isOrderBuy)
		{
			GoodsPrice.text = _itemData.realMoneySymbol + _itemData.realMoneyPrice;
		}
		if (_itemData.isSoldOut)
		{
			BuyObj.SetActive(value: false);
			SellOutObj.SetActive(value: true);
		}
		else
		{
			BuyObj.SetActive(value: true);
			SellOutObj.SetActive(value: false);
		}
	}

	public void OnClickItem()
	{
		GiftBagBuyInfoPanelCtrl dialog = GiftBagBuyInfoPanelCtrl.GetDialog();
		dialog.Show(_itemData, null);
	}
}
