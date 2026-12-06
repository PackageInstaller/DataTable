using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LastStarFireShopSceneCtrl : WMBaseScene
{
	public RawImage Title;

	public Text CoffeeCountTxt;

	public GridLayoutGroup ItemGroup;

	public ToggleGroup TabGroup;

	public GameObject LockMask;

	private List<LastStarFireShopItemCtrl> _itemList = new List<LastStarFireShopItemCtrl>();

	private Dictionary<int, List<SpecificGoodsItemData>> _tabGoodsDic = new Dictionary<int, List<SpecificGoodsItemData>>();

	private Dictionary<int, LastStarFireShopTabItemCtrl> _tabItemDic = new Dictionary<int, LastStarFireShopTabItemCtrl>();

	private int _activityId = -1;

	private int _resId = 4014;

	private int _selectTab = -1;

	private long _unlockEliteChapterTime;

	private bool _unLcok;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(Title, "LastStarFire/ui_yzcf_logo.png");
	}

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

	public void RefreshCoinsAndGoods()
	{
		RefreshCoins();
		string dateStr = LogicCache.DicExtendChapterStoryLineConfig.get_Item(5 + "_" + 16).get_Item("unlock_time");
		_unlockEliteChapterTime = LogicUtils.DateTimeToUnixTimeStamp(dateStr);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait("main.logic_shop.on_req_last_star_shop_info", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			List<object> list = dictionary2.get_Item("goodsList") as List<object>;
			int count = list.Count;
			List<IReadOnlyDictionary<string, string>> list2 = LogicCache.DicExtendShopTabConfig.get_Item(_activityId.ToString());
			_tabGoodsDic.Clear();
			int num = -1;
			foreach (IReadOnlyDictionary<string, string> item in list2)
			{
				int num2 = int.Parse(item.get_Item("id"));
				num = ((num != -1) ? num : num2);
				if (!_tabGoodsDic.ContainsKey(num2))
				{
					_tabGoodsDic.Add(num2, new List<SpecificGoodsItemData>());
				}
				if (!_tabItemDic.ContainsKey(num2))
				{
					LastStarFireShopTabItemCtrl value = LastStarFireShopTabItemCtrl.Show(TabGroup.transform, item, RefreshTabInfo, TabGroup);
					_tabItemDic.Add(num2, value);
				}
			}
			for (int i = 0; i < count; i++)
			{
				Dictionary<string, object> dictionary3 = list.get_Item(i) as Dictionary<string, object>;
				string text = dictionary3.get_Item("goodsId").ToString();
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicLastStarPersonShopConfig.get_Item(text);
				int key = int.Parse(readOnlyDictionary.get_Item("tab_id"));
				int soldTimes = int.Parse(dictionary3.get_Item("sellNumber").ToString());
				int maxTimes = int.Parse(dictionary3.get_Item("maxSellNumber").ToString());
				bool isSoldOut = bool.Parse(dictionary3.get_Item("isSoldOut").ToString());
				SpecificGoodsItemData specificGoodsItemData = new SpecificGoodsItemData();
				specificGoodsItemData.Record(text, soldTimes, maxTimes, isSoldOut);
				_tabGoodsDic.get_Item(key).Add(specificGoodsItemData);
			}
			if (_selectTab == -1)
			{
				_selectTab = num;
			}
			else
			{
				RefreshTabInfo(_selectTab);
			}
			_tabItemDic.get_Item(_selectTab).ToggleBtn.isOn = true;
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void RefreshCoins()
	{
		ResourceModel resById = ClientCache.GetResourceContainer().GetResById(_resId);
		CoffeeCountTxt.text = LogicUtils.ConvertResNumToString(resById.r_num);
	}

	private void RefreshTabInfo(int tabId)
	{
		_selectTab = tabId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicExtendShopTabById.get_Item(_selectTab);
		_unLcok = false;
		if (readOnlyDictionary.get_Item("is_open") != "1" && FeatureUnlockManager.FeatureLocked((FeatureType)int.Parse(readOnlyDictionary.get_Item("feature_unlock_id"))))
		{
			_unLcok = true;
		}
		LockMask.SetActive(_unLcok);
		RefreshItemShow();
	}

	private void RefreshItemShow()
	{
		List<SpecificGoodsItemData> list = _tabGoodsDic.get_Item(_selectTab);
		for (int i = 0; i < list.Count; i++)
		{
			if (i < _itemList.Count)
			{
				_itemList.get_Item(i).Refresh(list.get_Item(i), _selectTab);
				continue;
			}
			LastStarFireShopItemCtrl item = LastStarFireShopItemCtrl.Show(ItemGroup.transform, this, list.get_Item(i), _selectTab);
			_itemList.Add(item);
		}
		if (list.Count < _itemList.Count)
		{
			for (int j = list.Count; j < _itemList.Count; j++)
			{
				_itemList.get_Item(j).gameObject.SetActive(value: false);
			}
		}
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

	public void OnClick4012From()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4014, CoffeeCountTxt.transform.parent.position);
	}

	private bool CheckAfterBattleTimeUnLock()
	{
		int num = (int)(_unlockEliteChapterTime - RpcClient.inst.ServerTime);
		return num <= 0;
	}
}
