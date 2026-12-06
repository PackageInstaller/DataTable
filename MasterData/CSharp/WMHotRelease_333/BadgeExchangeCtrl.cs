using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BadgeExchangeCtrl : BaseTabsCtrl
{
	public ToggleGroup TabsGroup;

	public Image CurHaveResIconImg;

	public RectTransform ItemAnchor;

	public Text CurNumText;

	public Text CountdownText;

	public GridLayoutGroup ItemLayoutGroup;

	public ScrollRect Scroll;

	public Transform CurHaveResTrans;

	private int _curId;

	private int _curBadgeId;

	private bool _hasGotReqRst;

	private Dictionary<string, object> _rstDic = new Dictionary<string, object>();

	private List<BadgeExchangeItemCtrl> _itemList = new List<BadgeExchangeItemCtrl>();

	private Dictionary<string, ShopSecondaryTabCtrl> _tabsDic = new Dictionary<string, ShopSecondaryTabCtrl>();

	private UIItemPoolComponent<BadgeExchangeItemCtrl> _BadgeExchangePool;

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
			_countdownCoroutine = StartCoroutine(Countdown(leftSeconds, string.Empty));
		}
	}

	private BadgeExchangeItemCtrl CreateBadgeExchange()
	{
		return BadgeExchangeItemCtrl.Show(ItemAnchor);
	}

	private void HideBadgeExchange(BadgeExchangeItemCtrl item)
	{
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
		RpcClient.inst.RpcWait("main.logic_shop.on_reqBadgeExchangeInfo", null, (object rst) =>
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
		string[] array = LogicCache.DicShopsConfig.get_Item(4).get_Item("tabs").Split(';');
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
		_curBadgeId = int.Parse(array[0]);
		CurNumText.text = ClientCache.GetResourceContainer().GetResById(_curBadgeId).r_num.ToString();
		WMResourcesHelper.LoadSpriteToImage(CurHaveResIconImg, "ShopScene", array[1]);
		CurHaveResIconImg.SetNativeSize();
		if (_tryShowGoodsCoroutine != null)
		{
			StopCoroutine(_tryShowGoodsCoroutine);
		}
		_tryShowGoodsCoroutine = StartCoroutine(TryShowGoods(array[2]));
	}

	private IEnumerator TryShowGoods(string logoName)
	{
		while (!_hasGotReqRst)
		{
			yield return new WaitForSeconds(0.1f);
		}
		ShowGoods(logoName);
	}

	private void ShowGoods(string logoName)
	{
		string text = _shopsTabsConfig.get_Item(_curId.ToString()).get_Item("goods");
		List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(text, LogicCache.DicBadgeExchangeTypeConfig);
		string item = _rstDic.get_Item("curMonth").ToString();
		List<IReadOnlyDictionary<string, string>> list = new List<IReadOnlyDictionary<string, string>>();
		foreach (IReadOnlyDictionary<string, string> item2 in listByKey)
		{
			List<string> list2 = new List<string>(item2.get_Item("exist_month").ToString().Split(';'));
			if (list2.Contains(item))
			{
				list.Add(item2);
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
		_countdownCoroutine = StartCoroutine(Countdown(leftSeconds, logoName));
		int constraintCount = Mathf.CeilToInt((float)list.Count / 2f);
		ItemLayoutGroup.constraintCount = constraintCount;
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
			string text2 = list.get_Item(num3).get_Item("goods_id");
			Dictionary<string, object> dictionary = null;
			for (int num4 = 0; num4 < list3.Count; num4++)
			{
				Dictionary<string, object> dictionary2 = list3.get_Item(num4) as Dictionary<string, object>;
				if (text2 == dictionary2.get_Item("goodsId").ToString())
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
				badgeExchangeItemData.Record(text, text2, soldTimes, maxTimes, flag);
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
			badgeExchangeItemCtrl.gameObject.SetActive(value: true);
			badgeExchangeItemCtrl.transform.SetAsLastSibling();
			badgeExchangeItemCtrl.Init(item3, logoName, () =>
			{
				RefreshDataAndUI(logoName);
			});
			_itemList.Add(badgeExchangeItemCtrl);
		}
	}

	private void RefreshDataAndUI(string logoName)
	{
		ReqAndRefreshData();
		RefreshUI();
	}

	private IEnumerator Countdown(int leftSeconds, string logoName)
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
		RefreshDataAndUI(logoName);
	}

	private void OnClickBadgeRes()
	{
		if (_hasGotReqRst)
		{
			FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(_curBadgeId, CurHaveResTrans.position);
		}
	}
}
