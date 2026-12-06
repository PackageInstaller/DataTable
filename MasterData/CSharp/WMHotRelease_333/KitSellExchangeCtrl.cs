using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KitSellExchangeCtrl : BaseTabsCtrl
{
	public ToggleGroup TabsGroup;

	public RectTransform AllParentAnchor;

	public RectTransform GoldItemAnchor;

	public RectTransform SilverItemAnchor;

	public Transform HideParentAnchor;

	public Text CurNum1Text;

	public Text CurNum2Text;

	public Text CountdownText;

	public Transform CurHaveResTrans1;

	public Transform CurHaveResTrans2;

	private int _curId;

	private int _curBadgeId;

	private bool _hasGotReqRst;

	private Dictionary<string, object> _rstDic = new Dictionary<string, object>();

	private List<BadgeExchangeItemCtrl> _itemList = new List<BadgeExchangeItemCtrl>();

	private Dictionary<string, ShopSecondaryTabCtrl> _tabsDic = new Dictionary<string, ShopSecondaryTabCtrl>();

	private UIItemPoolComponent<BadgeExchangeItemCtrl> _BadgeExchangePool;

	private Dictionary<KitExchangeType, string> _kitTypeLogoName = new Dictionary<KitExchangeType, string>();

	private Coroutine _tryShowGoodsCoroutine;

	private Coroutine _countdownCoroutine;

	public override void InitShow(int firstJumpTabId = 0)
	{
		base.InitShow(firstJumpTabId);
		StartShow();
	}

	private new void Awake()
	{
		base.Awake();
		_BadgeExchangePool = new UIItemPoolComponent<BadgeExchangeItemCtrl>();
		_BadgeExchangePool.Init(CreateBadgeExchange, HideBadgeExchange);
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		_BadgeExchangePool.Clear();
	}

	private void OnEnable()
	{
		if (_countdownCoroutine != null)
		{
			long serverTime = RpcClient.inst.ServerTime;
			long num = long.Parse(_rstDic.get_Item("nextRefreshTime").ToString());
			int leftSeconds = (int)num - (int)serverTime;
			StopCoroutine(_countdownCoroutine);
			_countdownCoroutine = StartCoroutine(Countdown(leftSeconds));
		}
	}

	private BadgeExchangeItemCtrl CreateBadgeExchange()
	{
		return BadgeExchangeItemCtrl.Show(SilverItemAnchor);
	}

	private void HideBadgeExchange(BadgeExchangeItemCtrl item)
	{
		item.transform.SetParent(HideParentAnchor);
		item.gameObject.SetActive(value: false);
	}

	private void StartShow()
	{
		ReqAndRefreshData();
		InitStart();
	}

	private void ReqAndRefreshData()
	{
		_hasGotReqRst = false;
		RpcClient.inst.RpcWait("main.logic_shop.on_reqKitExchangeInfo", null, (object rst) =>
		{
			_rstDic = rst as Dictionary<string, object>;
			_hasGotReqRst = true;
		}, (string err) =>
		{
			Debug.LogError("BadgeExchangeCtrl.ReqAndRefreshData:" + err.ToString());
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void InitStart()
	{
		string[] array = LogicCache.DicShopsConfig.get_Item(5).get_Item("tabs").Split(';');
		string[] array2 = array;
		foreach (string key in array2)
		{
			IReadOnlyDictionary<string, string> dic = _shopsTabsConfig.get_Item(key);
			ShopSecondaryTabCtrl value = ShopSecondaryTabCtrl.Show(TabsGroup.transform, dic, (int id) =>
			{
				_curId = id;
				RefreshUI();
			}, TabsGroup);
			_tabsDic.Add(key, value);
		}
		_tabsDic.get_Item(array[0]).GetComponent<Toggle>().isOn = true;
	}

	private void RefreshUI()
	{
		string[] array = _shopsTabsConfig.get_Item(_curId.ToString()).get_Item("custom_param").Split(';');
		RefreshCoins();
		_kitTypeLogoName.Clear();
		_kitTypeLogoName.Add(KitExchangeType.Gold, array[0]);
		_kitTypeLogoName.Add(KitExchangeType.Silver, array[1]);
		if (_tryShowGoodsCoroutine != null)
		{
			StopCoroutine(_tryShowGoodsCoroutine);
		}
		_tryShowGoodsCoroutine = StartCoroutine(TryShowGoods());
	}

	private void RefreshCoins()
	{
		CurNum1Text.text = ClientCache.GetResourceContainer().GetResById(4011).r_num.ToString();
		CurNum2Text.text = ClientCache.GetResourceContainer().GetResById(4012).r_num.ToString();
	}

	private IEnumerator TryShowGoods()
	{
		while (!_hasGotReqRst)
		{
			yield return new WaitForSeconds(0.1f);
		}
		ShowGoods();
	}

	private void ShowGoods()
	{
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicKitExchangeConfig = LogicCache.DicKitExchangeConfig;
		string item = _rstDic.get_Item("curMonth").ToString();
		List<IReadOnlyDictionary<string, string>> list = new List<IReadOnlyDictionary<string, string>>();
		foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item2 in dicKitExchangeConfig)
		{
			List<string> list2 = new List<string>(item2.Value.get_Item("exist_month").ToString().Split(';'));
			if (list2.Contains(item))
			{
				list.Add(item2.Value);
			}
		}
		list.Sort((IReadOnlyDictionary<string, string> a, IReadOnlyDictionary<string, string> b) => int.Parse(a.get_Item("order")).CompareTo(int.Parse(b.get_Item("order"))));
		long serverTime = RpcClient.inst.ServerTime;
		long num = long.Parse(_rstDic.get_Item("nextRefreshTime").ToString());
		int leftSeconds = (int)num - (int)serverTime;
		if (_countdownCoroutine != null)
		{
			StopCoroutine(_countdownCoroutine);
		}
		_countdownCoroutine = StartCoroutine(Countdown(leftSeconds));
		List<object> list3 = _rstDic.get_Item("goodsList") as List<object>;
		for (int num2 = 0; num2 < _itemList.Count; num2++)
		{
			_BadgeExchangePool.HideObject(_itemList.get_Item(num2));
		}
		_itemList.Clear();
		List<BadgeExchangeItemData> list4 = new List<BadgeExchangeItemData>();
		List<BadgeExchangeItemData> list5 = new List<BadgeExchangeItemData>();
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			string text = list.get_Item(num3).get_Item("goods_id");
			string typeStr = list.get_Item(num3).get_Item("kit_type");
			Dictionary<string, object> dictionary = null;
			for (int num4 = 0; num4 < list3.Count; num4++)
			{
				Dictionary<string, object> dictionary2 = list3.get_Item(num4) as Dictionary<string, object>;
				if (text == dictionary2.get_Item("goodsId").ToString())
				{
					dictionary = dictionary2;
					break;
				}
			}
			if (dictionary != null)
			{
				int soldTimes = int.Parse(dictionary.get_Item("sellNumber").ToString());
				int maxTimes = int.Parse(dictionary.get_Item("maxSellNumber").ToString());
				bool flag = bool.Parse(dictionary.get_Item("isSoldOut").ToString());
				BadgeExchangeItemData badgeExchangeItemData = new BadgeExchangeItemData();
				badgeExchangeItemData.Record(typeStr, text, soldTimes, maxTimes, flag);
				if (flag)
				{
					list5.Add(badgeExchangeItemData);
				}
				else
				{
					list4.Add(badgeExchangeItemData);
				}
			}
		}
		List<BadgeExchangeItemData> list6 = new List<BadgeExchangeItemData>();
		list6.AddRange(list4);
		list6.AddRange(list5);
		foreach (BadgeExchangeItemData item3 in list6)
		{
			BadgeExchangeItemCtrl badgeExchangeItemCtrl = _BadgeExchangePool.GetObject();
			KitExchangeType badgeType = (KitExchangeType)item3.badgeType;
			if (badgeType == KitExchangeType.Gold)
			{
				badgeExchangeItemCtrl.transform.SetParent(GoldItemAnchor);
			}
			else
			{
				badgeExchangeItemCtrl.transform.SetParent(SilverItemAnchor);
			}
			badgeExchangeItemCtrl.gameObject.SetActive(value: true);
			badgeExchangeItemCtrl.transform.SetAsLastSibling();
			badgeExchangeItemCtrl.Init(item3, _kitTypeLogoName.get_Item(badgeType), () =>
			{
				RefreshDataAndUI();
			});
			_itemList.Add(badgeExchangeItemCtrl);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(AllParentAnchor);
	}

	private void RefreshDataAndUI()
	{
		ReqAndRefreshData();
		RefreshUI();
	}

	private IEnumerator Countdown(int leftSeconds)
	{
		while (leftSeconds > 0)
		{
			TimeSpan ts = new TimeSpan(0, 0, leftSeconds);
			string timeStr = string.Empty;
			if (ts.Days >= 1)
			{
				timeStr = timeStr + ts.Days + "D ";
			}
			string text = timeStr;
			timeStr = text + ts.Hours + ":" + ts.Minutes + ":" + ts.Seconds;
			CountdownText.text = string.Format(HotBehaviour.LANG("1025"), timeStr);
			yield return new WaitForSecondsRealtime(1f);
			leftSeconds--;
		}
		RefreshDataAndUI();
	}

	private void OnClickRes1()
	{
		if (_hasGotReqRst)
		{
			FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4011, CurHaveResTrans1.position);
		}
	}

	private void OnClickRes2()
	{
		if (_hasGotReqRst)
		{
			FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4012, CurHaveResTrans2.position);
		}
	}

	public void ShowKitSellPanel()
	{
		if (_hasGotReqRst)
		{
			CardKitSellPanelCtrl.Show(RefreshCoins);
		}
	}
}
