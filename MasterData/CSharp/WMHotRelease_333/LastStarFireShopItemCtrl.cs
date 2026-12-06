using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LastStarFireShopItemCtrl : HotBehaviour
{
	public Text LastNumText;

	public Text NameText;

	public Text PriceText;

	public Image SoldOutMask;

	public GameObject ResAnchor;

	public CanvasGroup CanvasGroup;

	public WmCommonButton ClickAreaBtn;

	public RawImage BgImage;

	private CommonResItemCtrl _itemCtrl;

	private SpecificGoodsItemData _data;

	private LastStarFireShopSceneCtrl _parentCtrl;

	public static LastStarFireShopItemCtrl Show(Transform parentTran, LastStarFireShopSceneCtrl parentCtrl, SpecificGoodsItemData data, int selectTab)
	{
		LastStarFireShopItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/Shop/LastStarFireShop/LastStarFireShopItem", -1, string.Empty).GetHotComponent<LastStarFireShopItemCtrl>();
		hotComponent.Init(parentCtrl, data, selectTab);
		return hotComponent;
	}

	private void Init(LastStarFireShopSceneCtrl parentCtrl, SpecificGoodsItemData data, int selectTab)
	{
		_parentCtrl = parentCtrl;
		_itemCtrl = CommonResItemCtrl.GetItem(ResAnchor, null);
		ClickAreaBtn.onClick.AddListener(OnClick);
		ChangeBg(selectTab);
		Refresh(data, selectTab);
	}

	public void Refresh(SpecificGoodsItemData data, int selectTab)
	{
		_data = data;
		ChangeBg(selectTab);
		_itemCtrl.ShowResUINoName(data.resourceGet.r_id.ToString(), data.resourceGet.r_num.ToString());
		Transform transform = _itemCtrl.transform.GetComponentsInChildren<Transform>()[1];
		transform.GetComponent<Button>().enabled = false;
		transform.GetComponent<RawImage>().raycastTarget = false;
		NameText.text = LogicCache.DicResInfo.get_Item(data.resourceGet.r_id).get_Item("name");
		if (data.maxTimes < 0)
		{
			LastNumText.text = HotBehaviour.LANG("1065");
		}
		else
		{
			int num = ((data.maxTimes - data.soldTimes >= 0) ? (data.maxTimes - data.soldTimes) : 0);
			LastNumText.text = string.Format(HotBehaviour.LANG("828"), "：" + num);
		}
		LastNumText.rectTransform.sizeDelta = new Vector2(LastNumText.preferredWidth + 1f, LastNumText.rectTransform.sizeDelta.y);
		PriceText.text = data.resourceSub.r_num.ToString();
		CanvasGroup.alpha = ((!data.isSoldOut) ? 1f : 0.5f);
		SoldOutMask.gameObject.SetActive(data.isSoldOut);
		base.transform.SetAsLastSibling();
		gameObject.SetActive(value: true);
	}

	private void ChangeBg(int selectTab)
	{
		if (selectTab == 4)
		{
			WMResourcesHelper.LoadTextureToRawImage(BgImage, "LastStarFire/ui_yzcf_bg3.png");
			NameText.color = new Color(242f / 255f, 236f / 255f, 217f / 255f);
			PriceText.color = new Color(146f / 255f, 87f / 255f, 49f / 255f);
			LastNumText.color = new Color(242f / 255f, 236f / 255f, 217f / 255f);
		}
		else
		{
			WMResourcesHelper.LoadTextureToRawImage(BgImage, "LastStarFire/ui_yzcf_bg4.png");
			NameText.color = new Color(146f / 255f, 87f / 255f, 49f / 255f);
			PriceText.color = new Color(242f / 255f, 236f / 255f, 217f / 255f);
			LastNumText.color = new Color(103f / 255f, 92f / 255f, 80f / 255f);
		}
	}

	private void OnClick()
	{
		if (_data == null || _data.isSoldOut)
		{
			return;
		}
		SpecificGoodsInfoPanelCtrl.Show(_data, "ActivityScene", "ui_yzcf_icon1", (int buyNum) =>
		{
			ResFinalData data = new ResFinalData();
			Dictionary<string, object> data2 = new Dictionary<string, object>
			{
				["goodsId"] = _data.goodsId,
				["number"] = buyNum,
				["goodstype"] = _data.goodsType
			};
			RpcClient.inst.RpcWait("main.logic_shop.on_buyGoods", data2, (object rst2) =>
			{
				Dictionary<string, object> dictionary = rst2 as Dictionary<string, object>;
				data.ResList = dictionary.get_Item("resList") as List<object>;
				CommonResSceneCtrl.inst.ShowAll(data, (bool closeback) =>
				{
					_parentCtrl.RefreshCoinsAndGoods();
				}, isDrawCard: false, HotBehaviour.LANG("2050"));
			}, (string err) =>
			{
				Debug.LogError("ExtraChapterShopItemData.OnClick error: " + err);
				AlertManager.ShowMini(err);
			});
		});
	}
}
