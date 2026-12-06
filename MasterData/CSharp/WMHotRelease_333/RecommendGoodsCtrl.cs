using System.Collections.Generic;
using System.Linq;
using System.Text;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class RecommendGoodsCtrl : BaseTabsCtrl
{
	public ToggleGroup TabsGroup;

	public RectTransform TabsGroupRect;

	public Transform ContentAnchor;

	public Transform PointsAnchor;

	public GameObject Point;

	public GameObject Arrow;

	private List<Image> _pointList = new List<Image>();

	private int _curTabId = -1;

	private List<int> _tabIdList = new List<int>();

	private Dictionary<int, ShopSecondaryTabCtrl> _tabsDic = new Dictionary<int, ShopSecondaryTabCtrl>();

	private Dictionary<int, GameObject> _contentDic = new Dictionary<int, GameObject>();

	private Dictionary<string, int> _giftBagGoodsIdAndTabIdDic = new Dictionary<string, int>();

	private List<string> _tabIdArry;

	private Dictionary<string, Dictionary<string, object>> _netGoodsInfoDic = new Dictionary<string, Dictionary<string, object>>();

	private ShopTab[] _sellOutNeedHideTabs = new ShopTab[5]
	{
		ShopTab.SpecialGiftPack1Tap,
		ShopTab.SpecialGiftPack4Tap,
		ShopTab.SpecialGiftPack14Tap,
		ShopTab.SpecialGiftPack15Tap,
		ShopTab.SpecialGiftPack16Tap
	};

	private float time;

	public int RotationTime = 60;

	private int _tabIdListCount;

	private int _nowShowPage;

	private int Size = 335;

	public override void Update()
	{
		time += Time.deltaTime;
		if (time > (float)RotationTime)
		{
			Change(next: true);
		}
	}

	public override void InitShow(int firstJumpTabId = 0)
	{
		base.InitShow(firstJumpTabId);
		StartShow(firstJumpTabId);
	}

	private void StartShow(int firstJump = 0)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("goodIdStr", (object)GetRecommendGoodsStr());
		dictionary.set_Item("goodsType", (object)12);
		RpcClient.inst.RpcWait("main.logic_shop.on_getDesignatedGoodsInfo", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			List<object> list = dictionary2.get_Item("goodsList") as List<object>;
			for (int i = 0; i < list.Count; i++)
			{
				Dictionary<string, object> dictionary3 = list.get_Item(i) as Dictionary<string, object>;
				string key = dictionary3.get_Item("goodsId").ToString();
				_netGoodsInfoDic.Add(key, dictionary3);
			}
			RecommendGoodsContentBase.netGoodsInfoDic = _netGoodsInfoDic;
			foreach (string item in _tabIdArry)
			{
				int num = int.Parse(item);
				IReadOnlyDictionary<string, string> readOnlyDictionary = _shopsTabsConfig.get_Item(item);
				if (_sellOutNeedHideTabs.Contains((ShopTab)num))
				{
					string key2 = readOnlyDictionary.get_Item("goods");
					if (bool.Parse(_netGoodsInfoDic.get_Item(key2).get_Item("isSoldOut").ToString()))
					{
						continue;
					}
					_giftBagGoodsIdAndTabIdDic.Add(key2, num);
				}
				if (BaseTabsCtrl.CheckTabIsOpen(item))
				{
					CheckRedPoint(item);
					int nowShowPage = _tabIdList.Count;
					ShopSecondaryTabCtrl value = ShopSecondaryTabCtrl.Show(TabsGroup.transform, readOnlyDictionary, (int id) =>
					{
						RefreshPointsStatus(id);
						SwitchContent(id);
						time = 0f;
						_nowShowPage = nowShowPage;
					}, TabsGroup);
					_tabIdList.Add(num);
					_tabsDic.Add(num, value);
				}
			}
			InitTipPoint();
			if (!_tabIdList.Contains(firstJump))
			{
				_tabsDic.get_Item(_tabIdList.get_Item(0)).GetComponent<Toggle>().isOn = true;
				_nowShowPage = 0;
			}
			else
			{
				_tabsDic.get_Item(firstJump).GetComponent<Toggle>().isOn = true;
				_nowShowPage = firstJump;
			}
			_tabIdListCount = _tabIdList.Count;
		}, (string err) =>
		{
			Debug.LogError("GiftBagDialogCtrl.ReqAndRefreshData:" + err.ToString());
			AlertManager.ShowMini(err.ToString());
		});
	}

	public static void CheckRedPoint(string tabIdStr)
	{
		List<string> list = LogicCache.DicShopsConfig.get_Item(0).get_Item("tabs").Split(';')
			.ToList();
		if (!(tabIdStr != "5") || !(tabIdStr != "8") || !(tabIdStr != "9"))
		{
			if (!list.Contains("5"))
			{
				Cookie.SetPrivate("TabId5GoodsTab", "false");
			}
			else if (!bool.Parse(Cookie.GetPrivate("TabId5IsOpen", "false")))
			{
				Cookie.SetPrivate("TabId5IsOpen", "true");
				Cookie.SetPrivate("TabId5GoodsTab", "true");
				Cookie.SetPrivate("MainSceneShopRedPoint", "true");
			}
		}
	}

	private void InitTipPoint()
	{
		for (int i = 0; i < _tabIdList.Count; i++)
		{
			GameObject gameObject = Object.Instantiate(Point);
			gameObject.transform.SetParent(PointsAnchor);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.SetActive(value: true);
			_pointList.Add(gameObject.GetComponent<Image>());
		}
		if (_tabIdList.Count > 1)
		{
			Arrow.SetActive(value: true);
		}
	}

	private string GetRecommendGoodsStr()
	{
		_tabIdArry = LogicCache.DicShopsConfig.get_Item(0).get_Item("tabs").Split(';')
			.ToList();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string item in _tabIdArry)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append(";");
			}
			string value = _shopsTabsConfig.get_Item(item).get_Item("goods");
			stringBuilder.Append(value);
		}
		return stringBuilder.ToString();
	}

	private void HideOldContent()
	{
		if (_contentDic.ContainsKey(_curTabId))
		{
			GameObject oldConent = _contentDic.get_Item(_curTabId);
			WMUIAnimationUtil.GetInstance().PlaySceneHideAnimation(oldConent, () =>
			{
				oldConent.SetActive(value: false);
			});
		}
	}

	private void SwitchContent(int tabId)
	{
		HideOldContent();
		_curTabId = tabId;
		if (_contentDic.ContainsKey(tabId))
		{
			_contentDic.get_Item(tabId).SetActive(value: true);
		}
		else
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = _shopsTabsConfig.get_Item(tabId.ToString());
			if (string.IsNullOrEmpty(readOnlyDictionary.get_Item("custom_param")))
			{
				Debug.LogError("还没有在t_shops_tabs表配置id为" + tabId + "的商店详情页预制体路径!");
				return;
			}
			RecommendGoodsContentBase recommendGoodsContentBase = LogicUtils.AddChild<RecommendGoodsContentBase>(ContentAnchor, readOnlyDictionary.get_Item("custom_param").Split(';')[0], -1, string.Empty);
			recommendGoodsContentBase.Init(tabId, readOnlyDictionary);
			_contentDic.Add(tabId, recommendGoodsContentBase.gameObject);
		}
		SendPlayerActionLog(tabId);
	}

	private void SendPlayerActionLog(int tabId)
	{
		LogPlayerActionType type = LogPlayerActionType.click_shop_recommend;
		if (tabId == 2)
		{
			type = LogPlayerActionType.click_take_office;
		}
		if (tabId == 3)
		{
			type = LogPlayerActionType.click_shop_develop;
		}
		NeteaseLog.SendPlayerActionLog(type);
	}

	private void RefreshPointsStatus(int tabId)
	{
		for (int i = 0; i < _pointList.Count; i++)
		{
			_pointList.get_Item(i).DOFade((i != _tabIdList.IndexOf(tabId)) ? 0.5f : 1f, 0f);
		}
	}

	private void OnClickLeft()
	{
		int num = _tabIdList.IndexOf(_curTabId);
		num--;
		if (num < 0)
		{
			num += _tabIdList.Count;
		}
		_tabsDic.get_Item(_tabIdList.get_Item(num)).GetComponent<Toggle>().isOn = true;
	}

	private void OnClickRight()
	{
		int num = _tabIdList.IndexOf(_curTabId);
		num++;
		if (num >= _tabIdList.Count)
		{
			num -= _tabIdList.Count;
		}
		_tabsDic.get_Item(_tabIdList.get_Item(num)).GetComponent<Toggle>().isOn = true;
	}

	private void OnEnable()
	{
		RpcClient.inst.On("rechargeCMD", (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			string text = dictionary.get_Item("goodsId").ToString();
			if (!string.IsNullOrEmpty(text) && _giftBagGoodsIdAndTabIdDic.ContainsKey(text))
			{
				int num = _giftBagGoodsIdAndTabIdDic.get_Item(text);
				_giftBagGoodsIdAndTabIdDic.Remove(text);
				int index = _tabIdList.IndexOf(num);
				HotBehaviour.Destroy(_pointList.get_Item(index).gameObject);
				_pointList.RemoveAt(index);
				_tabIdList.Remove(num);
				if (_curTabId == num)
				{
					_tabsDic.get_Item(_tabIdList.get_Item(0)).GetComponent<Toggle>().isOn = true;
				}
				HotBehaviour.Destroy(_tabsDic.get_Item(num).gameObject);
				_tabsDic.Remove(num);
				if (_contentDic.ContainsKey(num))
				{
					HotBehaviour.Destroy(_contentDic.get_Item(num));
					_contentDic.Remove(num);
				}
			}
		}, this);
	}

	private void Change(bool next)
	{
		time = 0f;
		if (_nowShowPage >= _tabIdListCount - 1)
		{
			_nowShowPage = 0;
		}
		else
		{
			_nowShowPage++;
		}
		if (_nowShowPage > 3)
		{
			TabsGroupRect.localPosition = new Vector3(TabsGroupRect.localPosition.x - (float)Size, TabsGroupRect.localPosition.y, TabsGroupRect.localPosition.z);
		}
		else if (_nowShowPage == 0)
		{
			TabsGroupRect.localPosition = new Vector3(0f, TabsGroupRect.localPosition.y, TabsGroupRect.localPosition.z);
		}
		_tabsDic.get_Item(_tabIdList.get_Item(_nowShowPage)).GetComponent<Toggle>().isOn = true;
	}

	private void OnDisable()
	{
		RpcClient.inst.RemoveOn("rechargeCMD", this);
	}
}
