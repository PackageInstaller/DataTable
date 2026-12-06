using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExtraChapterShopItemCtrl : HotBehaviour
{
	public Text LastNumText;

	public Text NameText;

	public Text PriceText;

	public Image SoldOutMask;

	public GameObject ResAnchor;

	public CanvasGroup CanvasGroup;

	public WmCommonButton ClickAreaBtn;

	public GameObject LLine;

	public GameObject RLine;

	private CommonResItemCtrl _itemCtrl;

	private SpecificGoodsItemData _data;

	private ExtraChapterShopSceneCtrl _parentCtrl;

	public static ExtraChapterShopItemCtrl Show(Transform parentTran, ExtraChapterShopSceneCtrl parentCtrl, SpecificGoodsItemData data)
	{
		ExtraChapterShopItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/Shop/ExtraChapterShop/ExtraChapterShopItem", -1, string.Empty).GetHotComponent<ExtraChapterShopItemCtrl>();
		hotComponent.Init(parentCtrl, data);
		return hotComponent;
	}

	private void Init(ExtraChapterShopSceneCtrl parentCtrl, SpecificGoodsItemData data)
	{
		_parentCtrl = parentCtrl;
		_itemCtrl = CommonResItemCtrl.GetItem(ResAnchor, null);
		ClickAreaBtn.onClick.AddListener(OnClick);
		if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			LLine.SetActive(value: false);
			RLine.SetActive(value: false);
		}
		Refresh(data);
	}

	public void Refresh(SpecificGoodsItemData data)
	{
		_data = data;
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
			LastNumText.text = string.Format(HotBehaviour.LANG("828"), "：" + (data.maxTimes - data.soldTimes));
		}
		LastNumText.rectTransform.sizeDelta = new Vector2(LastNumText.preferredWidth + 1f, LastNumText.rectTransform.sizeDelta.y);
		PriceText.text = data.resourceSub.r_num.ToString();
		CanvasGroup.alpha = ((!data.isSoldOut) ? 1f : 0.5f);
		SoldOutMask.gameObject.SetActive(data.isSoldOut);
	}

	private void OnClick()
	{
		if (_data == null || _data.isSoldOut)
		{
			return;
		}
		SpecificGoodsInfoPanelCtrl.Show(_data, "ExtraChapterShop", "ui-zy-rshy-ej-dh-hb", (int buyNum) =>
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
