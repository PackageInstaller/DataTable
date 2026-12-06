using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GiftBagDialogCtrl : BaseTabsCtrl
{
	public ToggleGroup TabsGroup;

	public GridLayoutGroup ItemLayoutGroup;

	private Dictionary<string, ShopSecondaryTabCtrl> _tabsDic = new Dictionary<string, ShopSecondaryTabCtrl>();

	private List<object> _goodList;

	private List<object> _goodSortDicList = new List<object>();

	private Dictionary<string, object> _dicGoodNameDic = new Dictionary<string, object>();

	private UIItemPoolComponentV2 _giftBagPool;

	private int _curTadId = 17;

	private int _firstJump;

	public override void InitShow(int firstJumpTabId = 0)
	{
		base.InitShow(firstJumpTabId);
		StartShow(firstJumpTabId);
	}

	private new void Awake()
	{
		base.Awake();
		_giftBagPool = new UIItemPoolComponentV2(CreateGiftBag);
		RpcClient.inst.On("rechargeCMD", (object rst) =>
		{
			if (rst != null)
			{
				Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
				string key = dictionary.get_Item("goodsId").ToString();
				if (_dicGoodNameDic.ContainsKey(key))
				{
					ReqAndRefreshData();
				}
			}
		}, this);
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		_giftBagPool.Clear();
		RpcClient.inst.RemoveOn("rechargeCMD", this);
	}

	private GiftBagItemCtrl CreateGiftBag()
	{
		return GiftBagItemCtrl.GetItem(ItemLayoutGroup.gameObject);
	}

	private void StartShow(int firstJump = 0)
	{
		_firstJump = firstJump;
		ReqAndRefreshData();
	}

	public void ReqAndRefreshData()
	{
		_dicGoodNameDic.Clear();
		RpcClient.inst.RpcWait("main.logic_shop.on_req_giftbag_info", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			_goodList = dictionary.get_Item("goodsList") as List<object>;
			LVGiftGoodMove();
			if (_tabsDic.Count == 0)
			{
				InitStart();
			}
			else
			{
				InitUI(_curTadId);
			}
		}, (string err) =>
		{
			Debug.LogError("GiftBagDialogCtrl.ReqAndRefreshData:" + err.ToString());
			AlertManager.ShowMini(err.ToString());
		});
	}

	public void LVGiftGoodMove()
	{
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dictGiftBagShopConfig = LogicCache.DictGiftBagShopConfig;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < _goodList.Count; i++)
		{
			Dictionary<string, object> dictionary2 = _goodList.get_Item(i) as Dictionary<string, object>;
			string key = dictionary2.get_Item("goodsId").ToString();
			_dicGoodNameDic.Add(key, _goodList.get_Item(i));
			string text = dictGiftBagShopConfig.get_Item(key).get_Item("limited_lv_group");
			if (text == "0")
			{
				continue;
			}
			if (bool.Parse(dictionary2.get_Item("isSoldOut").ToString()))
			{
				_goodList.Remove(_goodList.get_Item(i));
				i--;
				continue;
			}
			int num = int.Parse(dictGiftBagShopConfig.get_Item(key).get_Item("limited_lv"));
			if (!dictionary.ContainsKey(text))
			{
				dictionary.Add(text, num);
			}
			else if (dictionary.get_Item(text) <= num)
			{
				_goodList.Remove(_goodList.get_Item(i));
				i--;
			}
			else
			{
				_goodList.Remove(dictionary.get_Item(text));
				i--;
				dictionary.set_Item(text, num);
			}
		}
	}

	public void SortGiftGoodList(int tabId)
	{
		_goodSortDicList.Clear();
		List<object> list = new List<object>();
		List<object> list2 = new List<object>();
		string key = tabId.ToString();
		string[] array = _shopsTabsConfig.get_Item(key).get_Item("goods").Split(';');
		string[] array2 = array;
		foreach (string key2 in array2)
		{
			if (_dicGoodNameDic.ContainsKey(key2) && _goodList.Contains(_dicGoodNameDic.get_Item(key2)))
			{
				Dictionary<string, object> dictionary = _dicGoodNameDic.get_Item(key2) as Dictionary<string, object>;
				if (bool.Parse(dictionary.get_Item("isSoldOut").ToString()))
				{
					list2.Add(_dicGoodNameDic.get_Item(key2));
				}
				else
				{
					list.Add(_dicGoodNameDic.get_Item(key2));
				}
			}
		}
		_goodSortDicList.AddRange(list);
		_goodSortDicList.AddRange(list2);
	}

	public void InitStart()
	{
		string[] array = LogicCache.DicShopsConfig.get_Item(2).get_Item("tabs").Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (BaseTabsCtrl.CheckTabIsOpen(text))
			{
				IReadOnlyDictionary<string, string> dic = _shopsTabsConfig.get_Item(text);
				ShopSecondaryTabCtrl value = ShopSecondaryTabCtrl.Show(TabsGroup.transform, dic, InitUI, TabsGroup);
				_tabsDic.Add(text, value);
			}
		}
		if (_firstJump != 0)
		{
			_tabsDic.get_Item(_firstJump.ToString()).GetComponent<Toggle>().isOn = true;
			_firstJump = 0;
		}
		else
		{
			_tabsDic.get_Item(array[0]).GetComponent<Toggle>().isOn = true;
		}
	}

	public void InitUI(int tabId)
	{
		_curTadId = tabId;
		SortGiftGoodList(_curTadId);
		RefreshUI();
	}

	public void RefreshUI()
	{
		_giftBagPool.RecycleAll();
		int constraintCount = Mathf.CeilToInt((float)_goodSortDicList.Count / 2f);
		if (_goodSortDicList.Count < 8)
		{
			constraintCount = 4;
		}
		ItemLayoutGroup.constraintCount = constraintCount;
		int count = _goodSortDicList.Count;
		for (int i = 0; i < count; i++)
		{
			Dictionary<string, object> dictionary = _goodSortDicList.get_Item(i) as Dictionary<string, object>;
			string goodsId = dictionary.get_Item("goodsId").ToString();
			int soldTimes = int.Parse(dictionary.get_Item("sellNumber").ToString());
			int maxTimes = int.Parse(dictionary.get_Item("maxSellNumber").ToString());
			bool isSoldOut = bool.Parse(dictionary.get_Item("isSoldOut").ToString());
			GiftBagGoodsItemData giftBagGoodsItemData = new GiftBagGoodsItemData();
			giftBagGoodsItemData.Record(goodsId, soldTimes, maxTimes, isSoldOut);
			GiftBagItemCtrl giftBagItemCtrl = _giftBagPool.GetObject() as GiftBagItemCtrl;
			giftBagItemCtrl.Show(giftBagGoodsItemData, ReqAndRefreshData);
		}
	}
}
