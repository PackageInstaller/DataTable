using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RaShaKitchenSceneCtrl : WMBaseScene
{
	public RawImage Title;

	public Text EggCountTxt;

	public GridLayoutGroup ItemGroup;

	private List<ReShaKitChenItemCtrl> _itemList = new List<ReShaKitChenItemCtrl>();

	private int _resId = 4009;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		RefreshCoinsAndGoods();
	}

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(Title, "Textures/ExtraChapterShop/ui-dpcf-title.png");
	}

	public void RefreshCoinsAndGoods()
	{
		RefreshCoins();
		RpcClient.inst.RpcWait("main.logic_shop.on_req_resha_kitchen_info", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			List<object> list = dictionary.get_Item("goodsList") as List<object>;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				Dictionary<string, object> dictionary2 = list.get_Item(i) as Dictionary<string, object>;
				string goodsId = dictionary2.get_Item("goodsId").ToString();
				int soldTimes = int.Parse(dictionary2.get_Item("sellNumber").ToString());
				int maxTimes = int.Parse(dictionary2.get_Item("maxSellNumber").ToString());
				bool isSoldOut = bool.Parse(dictionary2.get_Item("isSoldOut").ToString());
				SpecificGoodsItemData specificGoodsItemData = new SpecificGoodsItemData();
				specificGoodsItemData.Record(goodsId, soldTimes, maxTimes, isSoldOut);
				if (i < _itemList.Count)
				{
					_itemList.get_Item(i).Refresh(specificGoodsItemData);
				}
				else
				{
					ReShaKitChenItemCtrl item = ReShaKitChenItemCtrl.Show(ItemGroup.transform, this, specificGoodsItemData);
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
		EggCountTxt.text = "X " + LogicUtils.ConvertResNumToString(resById.r_num);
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
