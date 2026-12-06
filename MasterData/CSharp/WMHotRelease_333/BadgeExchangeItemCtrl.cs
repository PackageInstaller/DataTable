using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BadgeExchangeItemCtrl : HotBehaviour
{
	public Text NameText;

	public Text CountText;

	public Text PriceText;

	public GameObject SoldOutMask;

	public RawImage ResIconImg;

	public Image Logo;

	public Text LastNum;

	public GameObject Cross;

	private string _logoName;

	private BadgeExchangeItemData _data;

	private CallBackVoid _onRefreshCb;

	public static BadgeExchangeItemCtrl Show(Transform parentTran)
	{
		return LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/Shop/BadgeExchange/BadgeExchangeItem", -1, string.Empty).GetHotComponent<BadgeExchangeItemCtrl>();
	}

	public void Init(BadgeExchangeItemData data, string logoName, CallBackVoid onRefreshCb)
	{
		_logoName = logoName;
		Refresh(data, logoName, onRefreshCb);
	}

	public void Refresh(BadgeExchangeItemData data, string logoName, CallBackVoid onRefreshCb)
	{
		_data = data;
		_onRefreshCb = onRefreshCb;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(data.resourceGet.r_id);
		WMResourcesHelper.LoadTextureToRawImage(ResIconImg, "ResTexture/Res168/" + readOnlyDictionary.get_Item("img") + ".png", (Texture tex) =>
		{
			ResIconImg.SetNativeSize();
		});
		NameText.text = LogicCache.DicResInfo.get_Item(data.resourceGet.r_id).get_Item("name");
		CountText.text = "x" + data.resourceGet.r_num;
		if (data.maxTimes < 0)
		{
			LastNum.text = HotBehaviour.LANG("1065");
		}
		else
		{
			LastNum.text = string.Format(HotBehaviour.LANG("828"), data.maxTimes - data.soldTimes);
		}
		PriceText.text = data.resourceSub.r_num.ToString();
		PriceText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, PriceText.preferredWidth);
		SoldOutMask.gameObject.SetActive(data.isSoldOut);
		gameObject.GetComponent<WmCommonButton>().onClick.RemoveListener(OnClick);
		if (!data.isSoldOut)
		{
			gameObject.GetComponent<WmCommonButton>().onClick.AddListener(OnClick);
		}
		WMResourcesHelper.LoadSpriteToImage(Logo, "ShopScene", logoName);
		Logo.SetNativeSize();
	}

	private void OnClick()
	{
		if (_data.isSoldOut)
		{
			return;
		}
		SpecificGoodsInfoPanelCtrl.Show(_data, "ShopScene", _logoName, (int buyNum) =>
		{
			ResFinalData data = new ResFinalData();
			Dictionary<string, object> data2 = new Dictionary<string, object>
			{
				["goodsId"] = _data.goodsId,
				["number"] = buyNum,
				["goodstype"] = _data.goodsType,
				["badgeType"] = _data.badgeType
			};
			RpcClient.inst.RpcWait("main.logic_shop.on_buyGoods", data2, (object rst2) =>
			{
				Dictionary<string, object> dictionary = rst2 as Dictionary<string, object>;
				data.ResList = dictionary.get_Item("resList") as List<object>;
				CommonResSceneCtrl.inst.ShowAll(data, (bool isDrawAgain) =>
				{
					if (_onRefreshCb != null)
					{
						_onRefreshCb();
					}
				}, isDrawCard: false, HotBehaviour.LANG("2050"));
			}, (string err) =>
			{
				Debug.LogError(err);
				AlertManager.ShowMini(err);
			});
		});
	}
}
