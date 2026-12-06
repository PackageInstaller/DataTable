using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardKitSellPanelCtrl : WMBaseDialog
{
	public RawImage Mask;

	public WMScrollGridGroup ScrollGridGroup;

	public GameObject ContentGrid;

	public GameObject ItemHideParent;

	public Text BefroeCoins;

	public Text AfterCoins;

	public KitSellCountPanelCtrl SellCountPanel;

	private CallBackVoid _refreshCallback;

	private Dictionary<int, ResourceModel> _allKitDic = new Dictionary<int, ResourceModel>();

	private List<int> _allKitList = new List<int>();

	private Dictionary<int, int> _kitUseCount = new Dictionary<int, int>();

	private Dictionary<int, KitData> _kitDatas = new Dictionary<int, KitData>();

	private Queue<kitSellResItemCtrl> _itemQueue = new Queue<kitSellResItemCtrl>();

	private Dictionary<int, kitSellResItemCtrl> _kitResItemDic = new Dictionary<int, kitSellResItemCtrl>();

	private Dictionary<int, int> _sellKitDic = new Dictionary<int, int>();

	private ResourceContainer _resContainer;

	private long _coins;

	public static void Show(CallBackVoid refreshCallback = null)
	{
		CardKitSellPanelCtrl cardKitSellPanelCtrl = LogicUtils.AddChild<CardKitSellPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardKit/CardKitSellPanel.prefab", -1, string.Empty);
		cardKitSellPanelCtrl.Init(refreshCallback);
	}

	public void Init(CallBackVoid refreshCallback)
	{
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		_refreshCallback = refreshCallback;
		_resContainer = ClientCache.GetResourceContainer();
		Dictionary<int, ResourceModel> allResDic = _resContainer.GetAllResDic();
		_allKitDic.Clear();
		_allKitList.Clear();
		_kitDatas.Clear();
		foreach (KeyValuePair<int, ResourceModel> item in allResDic)
		{
			if (item.Value.r_type == 13 && !_allKitDic.ContainsKey(item.Value.r_id))
			{
				_allKitDic.set_Item(item.Value.r_id, item.Value);
				_allKitList.Add(item.Value.r_id);
				_kitDatas.Add(item.Value.r_id, new KitData().InitRoleModel(item.Value.r_id));
			}
		}
		_coins = ClientCache.GetResourceContainer().GetResById(4012).r_num;
		BefroeCoins.text = _coins.ToString();
		_sellKitDic.Clear();
		RefreshKitCard();
		ScrollGridGroup.Init(ShowItem, HideItem, RefreshItemIndex, RefreshItemPos);
		ShowKits();
	}

	private void RefreshKitCard()
	{
		IReadOnlyDictionary<int, CardBaseModel> dicCardIdCards = CardManager.Inst.DicCardIdCards;
		_kitUseCount.Clear();
		foreach (KeyValuePair<int, CardBaseModel> item in dicCardIdCards)
		{
			CardBaseModel value = item.Value;
			if (value.KitPos.Count == 0)
			{
				continue;
			}
			foreach (KeyValuePair<string, int> kitPo in value.KitPos)
			{
				int value2 = kitPo.Value;
				if (!_kitUseCount.ContainsKey(value2))
				{
					_kitUseCount.Add(value2, 0);
				}
				_kitUseCount.get_Item(value2)++;
			}
		}
	}

	private void ShowKits()
	{
		if (_kitResItemDic.Count > 0)
		{
			foreach (KeyValuePair<int, kitSellResItemCtrl> item in _kitResItemDic)
			{
				kitSellResItemCtrl value = item.Value;
				value.transform.SetParent(ItemHideParent.transform);
				_itemQueue.Enqueue(value);
			}
			_kitResItemDic.Clear();
		}
		ScrollGridGroup.RefreshShow(_allKitList.Count);
	}

	private kitSellResItemCtrl GetItem(GameObject parent)
	{
		if (_itemQueue.Count == 0)
		{
			return kitSellResItemCtrl.GetItemParent(parent);
		}
		return _itemQueue.Dequeue();
	}

	private void ShowItem(int index, Vector2 pos, ScrollRect scroll)
	{
		int num = _allKitList.get_Item(index);
		int num2 = (_kitUseCount.ContainsKey(num) ? _kitUseCount.get_Item(num) : 0);
		kitSellResItemCtrl item = GetItem(ContentGrid);
		item.transform.SetParent(ScrollGridGroup.transform);
		item.transform.localPosition = pos;
		ResourceModel resById = _resContainer.GetResById(num);
		item.Init(num, (int)resById.r_num - num2, OnClickKit);
		KitData kitData = _kitDatas.get_Item(num);
		_kitResItemDic.Add(num, item);
	}

	private void HideItem(int index)
	{
		int key = _allKitList.get_Item(index);
		kitSellResItemCtrl kitSellResItemCtrl2 = _kitResItemDic.get_Item(key);
		kitSellResItemCtrl2.transform.SetParent(ItemHideParent.transform);
		_kitResItemDic.Remove(key);
		_itemQueue.Enqueue(kitSellResItemCtrl2);
	}

	private void RefreshItemIndex(int index, int newIndex, Vector2 pos)
	{
		int key = _allKitList.get_Item(index);
		kitSellResItemCtrl kitSellResItemCtrl2 = _kitResItemDic.get_Item(key);
		int num = _allKitList.get_Item(newIndex);
		kitSellResItemCtrl2.transform.localPosition = pos;
		int num2 = (_kitUseCount.ContainsKey(num) ? _kitUseCount.get_Item(num) : 0);
		ResourceModel resById = _resContainer.GetResById(num);
		kitSellResItemCtrl2.Init(num, (int)resById.r_num - num2, OnClickKit);
		KitData kitData = _kitDatas.get_Item(num);
		kitSellResItemCtrl2.ChangeLight(_sellKitDic.ContainsKey(num));
		_kitResItemDic.Remove(key);
		_kitResItemDic.Add(num, kitSellResItemCtrl2);
	}

	private void RefreshItemPos(int index, Vector2 pos, ScrollRect scroll)
	{
		int key = _allKitList.get_Item(index);
		kitSellResItemCtrl kitSellResItemCtrl2 = _kitResItemDic.get_Item(key);
		kitSellResItemCtrl2.transform.localPosition = pos;
	}

	private void OnClickKit(string isSelect, int kitId)
	{
		if (!bool.Parse(isSelect))
		{
			if (_sellKitDic.ContainsKey(kitId))
			{
				_sellKitDic.Remove(kitId);
			}
			RefreshSellCount();
		}
		else
		{
			ResourceModel resById = _resContainer.GetResById(kitId);
			int num = (_kitUseCount.ContainsKey(kitId) ? _kitUseCount.get_Item(kitId) : 0);
			SellCountPanel.Show(_kitDatas.get_Item(kitId), (int)resById.r_num - num, AddSellCount);
		}
	}

	private void AddSellCount(string kitString, int count)
	{
		int key = int.Parse(kitString);
		if (count == 0)
		{
			_kitResItemDic.get_Item(key).ChangeLight(isSelect: false);
			return;
		}
		if (!_sellKitDic.ContainsKey(key))
		{
			_sellKitDic.Add(key, 0);
		}
		_sellKitDic.get_Item(key) += count;
		RefreshSellCount();
	}

	public void OnClickHide()
	{
		HideDialog();
	}

	public void OnClickSell()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("subResDic", (object)_sellKitDic);
		RpcClient.inst.RpcWait("main.logic_shop.on_kitExchange", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			ResFinalData data = new ResFinalData
			{
				ResList = (dictionary2.get_Item("resList") as List<object>)
			};
			CommonResSceneCtrl.inst.ShowAll(data, (bool isDrawAgain) =>
			{
				if (_refreshCallback != null)
				{
					_refreshCallback();
				}
				OnClickHide();
			}, isDrawCard: false, HotBehaviour.LANG("2050"));
		}, (string err) =>
		{
			Debug.LogError(err.ToString());
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void RefreshSellCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in _sellKitDic)
		{
			KitData kitData = _kitDatas.get_Item(item.Key);
			num += kitData.SellCount * item.Value;
		}
		AfterCoins.text = (_coins + num).ToString();
	}
}
