using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkinShopDialogCtrl : BaseTabsCtrl
{
	public ToggleGroup TabsGroup;

	public HorizontalLayoutGroup ItemLayoutGroup;

	private Coroutine _tryShowGoodsCoroutine;

	private bool _hasGotReqRst;

	private List<ShopSkinInfo> _allSkinInfo = new List<ShopSkinInfo>();

	private UIItemPoolComponentV2 _skinItemPool;

	public override void InitShow(int firstJumpTabId = 0)
	{
		base.InitShow(firstJumpTabId);
		StartShow();
	}

	private new void Awake()
	{
		base.Awake();
		_skinItemPool = new UIItemPoolComponentV2(CreateSkinShop);
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		_skinItemPool.Clear();
	}

	private SkinShopItemCtrl CreateSkinShop()
	{
		return SkinShopItemCtrl.GetItem(ItemLayoutGroup.gameObject);
	}

	private void StartShow()
	{
		ReqAndRefreshData();
		InitStart();
	}

	public void ReqAndRefreshData()
	{
		_hasGotReqRst = false;
		_allSkinInfo.Clear();
		RpcClient.inst.RpcWait("main.logic_shop.on_reqSkinShopInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			List<object> list = dictionary.get_Item("AllSkinInfo") as List<object>;
			foreach (object item2 in list)
			{
				Dictionary<string, object> dictionary2 = item2 as Dictionary<string, object>;
				ShopSkinInfo item = default;
				item.goodsId = dictionary2.get_Item("goodsId").ToString();
				item.CardId = int.Parse(dictionary2.get_Item("cardId").ToString());
				item.SkinId = int.Parse(dictionary2.get_Item("skinId").ToString());
				item.LastTime = float.Parse(dictionary2.get_Item("lastTime").ToString());
				item.IsHave = bool.Parse(dictionary2.get_Item("haveGet").ToString());
				item.RealMoneyType = LogicCache.DicGoodsConfig.get_Item(item.goodsId).get_Item("real_money_type");
				if (IAPHelper.HasGoodsLocalPrice(item.goodsId))
				{
					ProductDetails productDetails = IAPHelper.ProductDetailsDic.get_Item(item.goodsId);
					LogicUtils.ShowGoodsPrice(productDetails);
					item.RealMoneyPrice = productDetails.realMoneyPrice;
					item.RealMoneySymbol = productDetails.realMoneySymbol;
				}
				else
				{
					item.RealMoneyPrice = LogicCache.DicGoodsConfig.get_Item(item.goodsId).get_Item("real_money_discount_price");
					if (LogicCache.DicGoodsCurrencyConfig.ContainsKey(item.RealMoneyType))
					{
						item.RealMoneySymbol = LogicCache.DicGoodsCurrencyConfig.get_Item(item.RealMoneyType).get_Item("symbol");
					}
				}
				string[] array = LogicCache.DicGoodsConfig.get_Item(item.goodsId).get_Item("sub_common_res").Split('-');
				if (array.Length == 3)
				{
					item.TokenType = array[1];
					item.TokenPrice = array[2];
				}
				_allSkinInfo.Add(item);
			}
			_hasGotReqRst = true;
		}, (string err) =>
		{
			Debug.LogError("SkinShopDialogCtrl.ReqAndRefreshData:" + err.ToString());
			AlertManager.ShowMini(err.ToString());
		});
	}

	public void InitStart()
	{
		Dictionary<string, ShopSecondaryTabCtrl> dictionary = new Dictionary<string, ShopSecondaryTabCtrl>();
		string[] array = LogicCache.DicShopsConfig.get_Item(3).get_Item("tabs").Split(';');
		string[] array2 = array;
		foreach (string key in array2)
		{
			IReadOnlyDictionary<string, string> dic = _shopsTabsConfig.get_Item(key);
			ShopSecondaryTabCtrl value = ShopSecondaryTabCtrl.Show(TabsGroup.transform, dic, null, TabsGroup);
			dictionary.Add(key, value);
		}
		dictionary.get_Item(array[0]).GetComponent<Toggle>().isOn = true;
		InitUI();
	}

	public void InitUI()
	{
		if (_tryShowGoodsCoroutine != null)
		{
			StopCoroutine(_tryShowGoodsCoroutine);
		}
		_tryShowGoodsCoroutine = StartCoroutine(TryShowSkin());
	}

	public void RefreshUI()
	{
		_skinItemPool.RecycleAll();
		_allSkinInfo.Sort(SkinSort);
		int num = 0;
		foreach (ShopSkinInfo item in _allSkinInfo)
		{
			SkinShopItemCtrl skinShopItemCtrl = _skinItemPool.GetObject() as SkinShopItemCtrl;
			skinShopItemCtrl.gameObject.SetActive(value: true);
			skinShopItemCtrl.transform.SetAsLastSibling();
			skinShopItemCtrl.Show(item, num, OnClickBuyDialog);
			num++;
		}
	}

	private int SkinSort(ShopSkinInfo a, ShopSkinInfo b)
	{
		if (a.IsHave && !b.IsHave)
		{
			return 1;
		}
		if (!a.IsHave && b.IsHave)
		{
			return -1;
		}
		return 0;
	}

	private IEnumerator TryShowSkin()
	{
		while (!_hasGotReqRst)
		{
			yield return new WaitForSeconds(0.1f);
		}
		RefreshUI();
	}

	public void OnClickBuyDialog(int index)
	{
		SkinShopBuyDialogCtrl dialog = SkinShopBuyDialogCtrl.GetDialog();
		dialog.Show(this, _allSkinInfo, index);
	}
}
