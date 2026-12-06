using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ActivityShopItemCtrl : HotBehaviour
{
	public Text LastNumText;

	public Text NameText;

	public Text PriceText;

	public Image SoldOutMask;

	public GameObject ResAnchor;

	public CanvasGroup CanvasGroup;

	public WmCommonButton ClickAreaBtn;

	private CommonResItemCtrl _itemCtrl;

	private SpecificGoodsItemData _data;

	private CallbackVoid _callbackVoid;

	public static ActivityShopItemCtrl Show(string path, Transform parentTran, CallbackVoid callbackVoid, SpecificGoodsItemData data, int selectTab)
	{
		ActivityShopItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parentTran, path, -1, string.Empty).GetHotComponent<ActivityShopItemCtrl>();
		hotComponent.Init(callbackVoid, data, selectTab);
		return hotComponent;
	}

	private void Init(CallbackVoid callbackVoid, SpecificGoodsItemData data, int selectTab)
	{
		_callbackVoid = callbackVoid;
		_itemCtrl = CommonResItemCtrl.GetItem(ResAnchor, null);
		ClickAreaBtn.onClick.AddListener(OnClick);
		Refresh(data, selectTab);
	}

	public void Refresh(SpecificGoodsItemData data, int selectTab)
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

	private void OnClick()
	{
		if (_data == null || _data.isSoldOut)
		{
			return;
		}
		SpecificGoodsInfoPanelCtrl.Show(_data, "ActivityScene", "ui_whbug_icon1", (int buyNum) =>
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
					if (_callbackVoid != null)
					{
						_callbackVoid();
					}
				}, isDrawCard: false, HotBehaviour.LANG("2050"));
			}, (string err) =>
			{
				Debug.LogError("ExtraChapterShopItemData.OnClick error: " + err);
				AlertManager.ShowMini(err);
			});
		});
	}
}
