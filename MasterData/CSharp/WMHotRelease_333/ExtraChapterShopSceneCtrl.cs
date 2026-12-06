using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExtraChapterShopSceneCtrl : WMBaseScene
{
	public RawImage Title;

	public Text CoffeeName;

	public Text CoffeeCountTxt;

	public GridLayoutGroup ItemGroup;

	private List<ExtraChapterShopItemCtrl> _itemList = new List<ExtraChapterShopItemCtrl>();

	private int _activityId = -1;

	private int _resId = 4007;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		if (sceneData.objParam != null)
		{
			string[] array = sceneData.objParam.ToString().Split('_');
			_activityId = int.Parse(array[1]);
		}
		RefreshCoinsAndGoods();
	}

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(Title, "Textures/ExtraChapterShop/ui-lz-title.png");
		CoffeeName.text = LogicCache.DicResInfo.get_Item(_resId).get_Item("name");
	}

	public void RefreshCoinsAndGoods()
	{
		RefreshCoins();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait("main.logic_shop.on_req_extra_chapter_shop_info", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			List<object> list = dictionary2.get_Item("goodsList") as List<object>;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				Dictionary<string, object> dictionary3 = list.get_Item(i) as Dictionary<string, object>;
				string goodsId = dictionary3.get_Item("goodsId").ToString();
				int soldTimes = int.Parse(dictionary3.get_Item("sellNumber").ToString());
				int maxTimes = int.Parse(dictionary3.get_Item("maxSellNumber").ToString());
				bool isSoldOut = bool.Parse(dictionary3.get_Item("isSoldOut").ToString());
				SpecificGoodsItemData specificGoodsItemData = new SpecificGoodsItemData();
				specificGoodsItemData.Record(goodsId, soldTimes, maxTimes, isSoldOut);
				if (i < _itemList.Count)
				{
					_itemList.get_Item(i).Refresh(specificGoodsItemData);
				}
				else
				{
					ExtraChapterShopItemCtrl item = ExtraChapterShopItemCtrl.Show(ItemGroup.transform, this, specificGoodsItemData);
					_itemList.Add(item);
				}
			}
		}, (string err) =>
		{
			Debug.LogError("ExtraChapterShopSceneCtrl.InitScene error: " + err.ToString());
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void RefreshCoins()
	{
		ResourceModel resById = ClientCache.GetResourceContainer().GetResById(_resId);
		CoffeeCountTxt.text = "X " + LogicUtils.ConvertResNumToString(resById.r_num);
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene();
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	public void OnClickCoin()
	{
		StorageResInfoDialogCtrl.GetDialog().Show(_resId, isJump: true);
	}
}
