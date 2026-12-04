#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using CSnap.Math;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using cfg.client;
using cfg.common;

namespace Model;

public class ModelShop : ModelBase
{
	public enum ReasonLanguageID
	{
		SoldOut = 219,
		Owned = 506,
		Conver = 194437
	}

	private Dictionary<int, List<int>> _shopTab = new Dictionary<int, List<int>>();

	private Dictionary<int, ShopData> _shopDataList = new Dictionary<int, ShopData>();

	private Dictionary<int, Dictionary<int, Product>> _productDataListOfShop = new Dictionary<int, Dictionary<int, Product>>();

	private Dictionary<int, HashSet<int>> _productFreeDic = new Dictionary<int, HashSet<int>>();

	private Dictionary<ProductcCountdownState, string> _ProductcCountdownStateSmallImg = new Dictionary<ProductcCountdownState, string>
	{
		[ProductcCountdownState.DisCountEnd] = "Assets/GameRes/UI/Lobby/Atlas/shop/Icon_Shop_Tag_Discount.png",
		[ProductcCountdownState.End] = "Assets/GameRes/UI/Lobby/Atlas/Shop/Icon_Shop_Tag_Time_2.png",
		[ProductcCountdownState.Refresh] = "Assets/GameRes/UI/Lobby/Atlas/Shop/Icon_Shop_Tag_Refresh.png"
	};

	private Dictionary<ProductcCountdownState, string> _ProductcCountdownStateBigImg = new Dictionary<ProductcCountdownState, string>
	{
		[ProductcCountdownState.NotArrived] = "Assets/GameRes/UI/Common/Atlas/BattleCom/Icon_Shop_Time.png",
		[ProductcCountdownState.SellLock] = "Assets/GameRes/UI/Lobby/Atlas/shop/Img_NewStart_Lock.png"
	};

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_BuyProduct), On_SC_BuyProduct);
		BindServerMessage(typeof(SC_RefreshShop), On_SC_RefreshShop);
		BindServerMessage(typeof(SC_NotifyDelShopId), On_SC_NotifyDelShopId);
		BindServerMessage(typeof(SC_NotifyALLShop), On_SC_NotifyALLShop);
		BindServerMessage(typeof(SC_NotifyShop), On_SC_NotifyShop);
		BindServerMessage(typeof(SC_NotifyShopProduct), On_SC_NotifyShopProduct);
	}

	protected override void Dtor()
	{
	}

	protected override void OnReset()
	{
		_shopTab.Clear();
		_shopDataList.Clear();
		_productDataListOfShop.Clear();
		_productFreeDic.Clear();
	}

	public override bool OnCheckNavigateUI(int tbId)
	{
		Navigate navigate = PbConfigManager.GetTables().TbNavigate.Get(tbId);
		if (navigate.Type == 1100)
		{
			return ShowStoreWindow(navigate.IParam1, navigate.IParam2);
		}
		return false;
	}

	public void ShowRechargeWindow()
	{
		ShowStoreWindow(13001);
	}

	public bool ShowStoreWindow(int shopId = 0, int productId = 0)
	{
		if (shopId > 0 && !CheckShopIsOpen(shopId))
		{
			return false;
		}
		if (productId > 0)
		{
			TryGetProductList(shopId, out var data);
			List<int> lotteryList = ModelFacade4Lobby.GetModel<ModelStoreLottery>().GetLotteryList();
			if (!data.Contains(productId) && !lotteryList.Contains(productId))
			{
				return false;
			}
		}
		StoreParameterData param = new StoreParameterData(shopId, productId);
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("StoreWindowController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("StoreWindowController", param);
		}
		else
		{
			Signals.Get<ShopJumpWindowSignal>().Dispatch(shopId, productId);
		}
		return true;
	}

	public void ShowSingleStoreWindow(int ShopId)
	{
		StoreParameterData param = new StoreParameterData(ShopId);
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SingleStoreWindowController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SingleStoreWindowController", param);
		}
		else
		{
			Signals.Get<ShopJumpWindowSignal>().Dispatch(ShopId, 0);
		}
	}

	public void ShowStorePurchaseWindow(int productId)
	{
		if (CheckProductIsSingle(productId))
		{
			GetSingleProduct(productId, out var itemId, out var _);
			if (itemId != 0)
			{
				int type = PbConfigManager.GetTables().TbItemsBase.Get(itemId).Type;
				if (type == 105 || type == 106 || type == 110)
				{
					MonoSingleton<UIViewManager>.Instance.OpenScreen("SingleSkinStoreWindowController", new StoreParameterData(0, productId));
				}
				else
				{
					ShowStorePurchasePanelController(productId);
				}
			}
		}
		else
		{
			ShowStorePurchasePanelController(productId);
		}
	}

	public void ShowStorePurchasePanelController(int productId)
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("StorePurchasePanelController", new StoreParameterData(0, productId));
	}

	public void Req_BuyProduct(int productId, int num, int index = 0)
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(productId);
		if (productList == null)
		{
			CSnapLogInstance.Error("这个商品id无法从配表中查到  id:" + productId);
			return;
		}
		int shopId = productList.ShopId;
		Req_BuyProduct(shopId, productId, num, index);
	}

	public void Req_BuyProduct(int shopId, int productId, int num, int index = 0)
	{
		CS_BuyProduct cS_BuyProduct = GenericPool<CS_BuyProduct>.Get();
		cS_BuyProduct.ShopId = (uint)shopId;
		cS_BuyProduct.ProductId = (uint)productId;
		cS_BuyProduct.Index = index;
		cS_BuyProduct.ProductNum = (uint)num;
		NetManager.Instance.Send(cS_BuyProduct);
		GenericPool<CS_BuyProduct>.Release(cS_BuyProduct, collectionCheck: false);
	}

	public void Req_RefreshShop(uint shopId)
	{
		CS_RefreshShop cS_RefreshShop = GenericPool<CS_RefreshShop>.Get();
		cS_RefreshShop.ShopId = shopId;
		NetManager.Instance.Send(cS_RefreshShop);
		GenericPool<CS_RefreshShop>.Release(cS_RefreshShop, collectionCheck: false);
	}

	public void Req_LookProduct(int productId)
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(productId);
		if (productList == null)
		{
			CSnapLogInstance.Error("这个商品id无法从配表中查到  id:" + productId);
			return;
		}
		int shopId = productList.ShopId;
		Req_LookProduct(shopId, productId);
	}

	public void Req_LookProduct(int shopId, int productId)
	{
		if (!_shopDataList.TryGetValue(shopId, out var value))
		{
			return;
		}
		if (productId == 0)
		{
			if (value.newCount == 0)
			{
				return;
			}
			value.newCount = 0;
			if (!_productDataListOfShop.ContainsKey(shopId))
			{
				return;
			}
			foreach (Product value2 in _productDataListOfShop.get_Item(shopId).Values)
			{
				value2.IsNew = false;
			}
			value.newCount = 0;
			_shopDataList.set_Item(shopId, value);
		}
		else
		{
			TryGetProductData(shopId, productId, out var data);
			if (data == null || !data.IsNew || GetProductCountdown(productId, out var _) == ProductcCountdownState.NotArrived)
			{
				return;
			}
			if (data.IsNew)
			{
				data.IsNew = false;
				value.newCount--;
				_shopDataList.set_Item(shopId, value);
			}
		}
		if (value.newCount == 0)
		{
			ModelRedDot model = ModelFacade4All.GetModel<ModelRedDot>();
			model.MarkRedDotUnitDirty(eRedDotUnit.NewShopPage_Mul, shopId);
			ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(shopId);
			if (shopList.SupShopId > 0)
			{
				model.MarkRedDotUnitDirty(eRedDotUnit.NewShopPage_Mul, shopList.SupShopId);
			}
		}
		CS_LookShopProductInfo cS_LookShopProductInfo = GenericPool<CS_LookShopProductInfo>.Get();
		cS_LookShopProductInfo.ShopId = (uint)shopId;
		cS_LookShopProductInfo.ProductId = (uint)productId;
		NetManager.Instance.Send(cS_LookShopProductInfo);
		GenericPool<CS_LookShopProductInfo>.Release(cS_LookShopProductInfo, collectionCheck: false);
	}

	public void On_SC_BuyProduct(IMessage iMsg)
	{
		SC_BuyProduct sC_BuyProduct = (SC_BuyProduct)iMsg;
		if (sC_BuyProduct.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_BuyProduct.ErrorCode);
			return;
		}
		SetProductDataWithPage(sC_BuyProduct.ProductInfo);
		Signals.Get<ProductDataRefreshSignal>().Dispatch((int)sC_BuyProduct.ProductInfo.ProductId);
	}

	public void On_SC_RefreshShop(IMessage iMsg)
	{
		SC_RefreshShop sC_RefreshShop = (SC_RefreshShop)iMsg;
		if (sC_RefreshShop.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_RefreshShop.ErrorCode);
			return;
		}
		if (_productDataListOfShop.ContainsKey((int)sC_RefreshShop.ShopInfo.ShopId))
		{
			_productDataListOfShop.Remove((int)sC_RefreshShop.ShopInfo.ShopId);
		}
		ShopData value = MsgShop2ShopData(sC_RefreshShop.ShopInfo);
		_shopDataList.set_Item((int)sC_RefreshShop.ShopInfo.ShopId, value);
		InitShopTab(isRedDotDirty: true);
		Signals.Get<RefreshStoreWindowSignal>().Dispatch((int)sC_RefreshShop.ShopInfo.ShopId);
	}

	public void On_SC_NotifyALLShop(IMessage iMsg)
	{
		SC_NotifyALLShop sC_NotifyALLShop = (SC_NotifyALLShop)iMsg;
		_shopDataList.Clear();
		_productDataListOfShop.Clear();
		foreach (KeyValuePair<uint, Shop> item in sC_NotifyALLShop.ShopMap)
		{
			ShopData value = MsgShop2ShopData(item.Value);
			_shopDataList.set_Item((int)item.Value.ShopId, value);
		}
		InitShopTab(isRedDotDirty: true);
		Signals.Get<UpdateStoreWindowSignal>().Dispatch();
	}

	public void On_SC_NotifyShop(IMessage iMsg)
	{
		foreach (KeyValuePair<uint, Shop> item in ((SC_NotifyShop)iMsg).ShopMap)
		{
			if (_productDataListOfShop.ContainsKey((int)item.Value.ShopId))
			{
				_productDataListOfShop.Remove((int)item.Value.ShopId);
			}
			ShopData value = MsgShop2ShopData(item.Value);
			_shopDataList.set_Item((int)item.Value.ShopId, value);
		}
		InitShopTab(isRedDotDirty: true);
		Signals.Get<UpdateStoreWindowSignal>().Dispatch();
	}

	public void On_SC_NotifyShopProduct(IMessage iMsg)
	{
		SC_NotifyShopProduct sC_NotifyShopProduct = (SC_NotifyShopProduct)iMsg;
		SetProductDataWithPage(sC_NotifyShopProduct.Product);
		Signals.Get<ProductDataRefreshSignal>().Dispatch((int)sC_NotifyShopProduct.Product.ProductId);
	}

	public void On_SC_NotifyDelShopId(IMessage iMsg)
	{
		SC_NotifyDelShopId sC_NotifyDelShopId = (SC_NotifyDelShopId)iMsg;
		_shopDataList.Remove((int)sC_NotifyDelShopId.ShopId);
		_productDataListOfShop.Remove((int)sC_NotifyDelShopId.ShopId);
		InitShopTab(isRedDotDirty: true);
		Signals.Get<UpdateStoreWindowSignal>().Dispatch();
	}

	private void MarkRedDotUnitDirty()
	{
		ModelRedDot model = ModelFacade4All.GetModel<ModelRedDot>();
		foreach (KeyValuePair<int, List<int>> item in _shopTab)
		{
			if (item.Value.Count > 0)
			{
				for (int i = 0; i < item.Value.Count; i++)
				{
					model.MarkRedDotUnitDirty(eRedDotUnit.NewShopPage_Mul, item.Value.get_Item(i));
				}
			}
			model.MarkRedDotUnitDirty(eRedDotUnit.NewShopPage_Mul, item.Key);
		}
	}

	private void MarkRedDotUnitDirty(int shopId)
	{
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewShopPage_Mul, shopId);
	}

	public int IsShopPageNew(int shopId)
	{
		if (shopId == 0)
		{
			int num = 0;
			{
				foreach (ShopData value in _shopDataList.Values)
				{
					num += value.newCount;
				}
				return num;
			}
		}
		if (_shopTab.ContainsKey(shopId))
		{
			ShopData data2;
			if (_shopTab.get_Item(shopId).Count > 0)
			{
				for (int i = 0; i < _shopTab.get_Item(shopId).Count; i++)
				{
					if (TryGetShopData(_shopTab.get_Item(shopId).get_Item(i), out var data) && data.newCount > 0)
					{
						return 1;
					}
				}
			}
			else if (TryGetShopData(shopId, out data2))
			{
				return data2.newCount;
			}
		}
		ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(shopId);
		if (shopList == null || shopList.SupShopId == 0 || !_shopTab.ContainsKey(shopList.SupShopId))
		{
			return 0;
		}
		if (TryGetShopData(shopId, out var data3))
		{
			return data3.newCount;
		}
		return 0;
	}

	public bool IsShopPageFree(int shopId)
	{
		if (shopId == 0)
		{
			foreach (KeyValuePair<int, HashSet<int>> item in _productFreeDic)
			{
				if (IsShopPageFree(item.Key))
				{
					return true;
				}
			}
			return false;
		}
		if (_shopTab.ContainsKey(shopId))
		{
			List<int> list = _shopTab.get_Item(shopId);
			if (list.Count <= 0)
			{
				if (_productFreeDic.ContainsKey(shopId))
				{
					foreach (int item2 in _productFreeDic.get_Item(shopId))
					{
						if (!IsProductSelout(item2))
						{
							return true;
						}
					}
				}
			}
			else
			{
				foreach (int item3 in list)
				{
					if (!_productFreeDic.ContainsKey(item3))
					{
						continue;
					}
					foreach (int item4 in _productFreeDic.get_Item(shopId))
					{
						if (!IsProductSelout(item4))
						{
							return true;
						}
					}
				}
			}
		}
		ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(shopId);
		if (shopList == null || shopList.SupShopId == 0 || !_shopTab.ContainsKey(shopList.SupShopId))
		{
			return false;
		}
		if (_productFreeDic.ContainsKey(shopId))
		{
			foreach (int item5 in _productFreeDic.get_Item(shopId))
			{
				if (!IsProductSelout(item5))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsProductNew(int shopId, int productId)
	{
		TryGetProductData(shopId, productId, out var data);
		if (data == null)
		{
			return false;
		}
		if (GetProductCountdown(productId, out var _) == ProductcCountdownState.NotArrived)
		{
			return false;
		}
		return data.IsNew;
	}

	public string ProductBuyConditionStr(int productId)
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(productId);
		if (productList == null || productList.ConditionOnly.Length == 0)
		{
			return string.Empty;
		}
		int[] array = productList.ConditionOnly[0];
		if (array.Length == 0)
		{
			return string.Empty;
		}
		int[] targetParam = array.Skip(1).ToArray();
		return MonoSingleton<ConditionManager>.Instance.GetConditionString(array[0], targetParam);
	}

	public bool IsCompleted(int shopId)
	{
		if (!TryGetProductList(shopId, out var data))
		{
			return false;
		}
		for (int i = 0; i < data.Count; i++)
		{
			int num = data.get_Item(i);
			ProductList productList = PbConfigManager.GetTables().TbProductList.Get(num);
			TryGetProductData(shopId, num, out var data2);
			if (productList.Time == 0)
			{
				return false;
			}
			if (data2.Times < productList.Time)
			{
				return false;
			}
		}
		return true;
	}

	public bool TryGetShopData(int shopId, out ShopData data)
	{
		if (!_shopDataList.ContainsKey(shopId))
		{
			data = default;
			data.shopId = -1;
			return false;
		}
		data = _shopDataList.get_Item(shopId);
		return true;
	}

	public bool CheckShopIsOpen(int shopId)
	{
		ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(shopId);
		if (shopList == null)
		{
			return false;
		}
		if (shopList.UIStyle == 7021 && ModelFacade4Lobby.GetModel<ModelStoreLottery>().GetLotteryList().Count <= 0)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(shopList.StartTime) && !string.IsNullOrEmpty(shopList.EndTime))
		{
			long serverTimeStampMs = Util.GetServerTimeStampMs();
			long num = Util.TBConvertToUnixTimestampMs(shopList.StartTime, isLocalTime: true);
			if (serverTimeStampMs < num)
			{
				return false;
			}
			return Util.TBConvertToUnixTimestampMs(shopList.EndTime, isLocalTime: false) > serverTimeStampMs;
		}
		if (shopList.Duration > 0)
		{
			TryGetShopData(shopId, out var data);
			long num2 = data.initTime + shopList.Duration * 60 * 60 * 1000;
			long serverTimeStampMs2 = Util.GetServerTimeStampMs();
			return num2 > serverTimeStampMs2;
		}
		return true;
	}

	public long GetEndTime(int shopId)
	{
		ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(shopId);
		if (shopList == null)
		{
			return -1L;
		}
		if (!string.IsNullOrEmpty(shopList.EndTime))
		{
			return Util.TBConvertToUnixTimestampMs(shopList.EndTime, isLocalTime: false);
		}
		if (shopList.Duration > 0)
		{
			TryGetShopData(shopId, out var data);
			return data.initTime + shopList.Duration * 60 * 60 * 1000;
		}
		return -1L;
	}

	public string GetEndTimeStr(int shopId)
	{
		return Util.TimeStampSecond2DateStr(GetEndTime(shopId));
	}

	public bool TryGetProductList(int shopId, out List<int> data)
	{
		data = new List<int>();
		if (!_productDataListOfShop.ContainsKey(shopId))
		{
			return false;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		TryGetShopData(shopId, out var data2);
		data2.newCount = 0;
		foreach (KeyValuePair<int, Product> item in _productDataListOfShop.get_Item(shopId))
		{
			ProductList productList = PbConfigManager.GetTables().TbProductList.Get(item.Key);
			if (CheckProduckIsLaunch(productList, serverTimeStampMs))
			{
				if (item.Value.IsNew)
				{
					data2.newCount++;
				}
				data.Add(productList.Id);
			}
		}
		_shopDataList.set_Item(shopId, data2);
		MarkRedDotUnitDirty(shopId);
		return true;
	}

	public bool IsProductSelout(int productId)
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(productId);
		if (productList == null)
		{
			return false;
		}
		if (productList.Time == 0)
		{
			return false;
		}
		if (!TryGetProductData(productId, out var data))
		{
			return false;
		}
		return data.Times >= productList.Time;
	}

	public bool IsProductFree(int productId)
	{
		ProductList tbData = PbConfigManager.GetTables().TbProductList.Get(productId);
		return IsProductFree(tbData);
	}

	public bool IsProductFree(ProductList tbData)
	{
		if (tbData.RechargeId > 0)
		{
			return false;
		}
		int num = tbData.PriceCount.Length;
		for (int i = 0; i < num; i++)
		{
			if (tbData.PriceCount[i][1] > 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckProduckIsLaunch(ProductList productData)
	{
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		if (!string.IsNullOrEmpty(productData.ListeningStartTime))
		{
			long num = Util.TBConvertToUnixTimestampMs(productData.ListeningStartTime, productData.IsLocalTime);
			if (serverTimeStampMs < num)
			{
				return false;
			}
		}
		if (!string.IsNullOrEmpty(productData.ListeningEndTime))
		{
			long num2 = Util.TBConvertToUnixTimestampMs(productData.ListeningEndTime, productData.IsLocalTime);
			if (serverTimeStampMs > num2)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckProduckIsLaunch(ProductList productData, long curTime)
	{
		if (!string.IsNullOrEmpty(productData.ListeningStartTime))
		{
			long num = Util.TBConvertToUnixTimestampMs(productData.ListeningStartTime, productData.IsLocalTime);
			if (curTime < num)
			{
				return false;
			}
		}
		if (!string.IsNullOrEmpty(productData.ListeningEndTime))
		{
			long num2 = Util.TBConvertToUnixTimestampMs(productData.ListeningEndTime, productData.IsLocalTime);
			if (curTime > num2)
			{
				return false;
			}
		}
		return true;
	}

	public bool TryGetProductData(int productId, out Product data)
	{
		data = null;
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(productId);
		if (productList == null)
		{
			CSnapLogInstance.Error("这个商品id无法从配表中查到  id:" + productId);
			return false;
		}
		int shopId = productList.ShopId;
		TryGetProductData(shopId, productId, out data);
		return true;
	}

	public bool TryGetProductData(int shopId, int productId, out Product data)
	{
		data = null;
		if (!_productDataListOfShop.ContainsKey(shopId))
		{
			CSnapLogInstance.Error("这个商店id没有数据  id:" + shopId);
			return false;
		}
		Dictionary<int, Product> dictionary = _productDataListOfShop.get_Item(shopId);
		if (!dictionary.ContainsKey(productId))
		{
			CSnapLogInstance.Error("这个商品id没有数据  id:" + productId);
			return false;
		}
		data = dictionary.get_Item(productId);
		return true;
	}

	public int GetParentProductData(int childProductId)
	{
		foreach (ProductList data in PbConfigManager.GetTables().TbProductList.DataList)
		{
			if (data.Suitpackage.Count > 0 && data.Suitpackage.Contains(childProductId))
			{
				return data.Id;
			}
		}
		return -1;
	}

	public void GetFirstShopTab(ref List<int> shopList)
	{
		InitShopTab();
		shopList = _shopTab.Keys.ToList();
		shopList.Sort(ShopCompareOfConfig);
	}

	public List<int> GetFirstShopTab(int uiStyle)
	{
		InitShopTab();
		List<int> list = new List<int>();
		foreach (int key in _shopTab.Keys)
		{
			if (PbConfigManager.GetTables().TbShopList.Get(key).UIStyle == uiStyle)
			{
				list.Add(key);
			}
		}
		return list;
	}

	public List<int> GetSecShopMenu(int fstId)
	{
		InitShopTab();
		List<int> valueOrDefault = _shopTab.GetValueOrDefault(fstId);
		valueOrDefault.Sort(ShopCompareOfConfig);
		return valueOrDefault;
	}

	public long GetInterval(int refreshInterval)
	{
		return refreshInterval switch
		{
			1 => 3600000L, 
			2 => 86400000L, 
			3 => 604800000L, 
			_ => 0L, 
		};
	}

	public void GetProductItemCoust(int id, int index, out int itemId, out int num)
	{
		itemId = 0;
		num = 0;
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(id);
		if (productList == null)
		{
			CSnapLogInstance.Error("当前商品id查询不到  _productId ：" + id);
			return;
		}
		if (productList.PriceCount.Length < index + 1)
		{
			CSnapLogInstance.Error("当前商品id价格配置出错  _productId ：" + id);
			return;
		}
		itemId = productList.PriceCount[index][0];
		num = productList.PriceCount[index][1];
	}

	public void GetProductDiscountItemCoust(int id, int index, out int itemId, out int num)
	{
		itemId = 0;
		num = 0;
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(id);
		if (productList == null)
		{
			CSnapLogInstance.Error("当前商品id查询不到  _productId ：" + id);
			return;
		}
		ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(productList.ShopId);
		if (shopList == null)
		{
			CSnapLogInstance.Error("当前商品的商店id查询不到  _productId ：" + id);
		}
		else if (productList.PriceCount.Length < index + 1)
		{
			CSnapLogInstance.Error("当前商品id价格配置出错  _productId ：" + id);
		}
		else
		{
			if (!TryGetProductData(id, out var data))
			{
				return;
			}
			if (shopList.ShopType == 1 && data.DiscountIdx > -1)
			{
				int discountIdx = data.DiscountIdx;
				if (productList.BlackDiscount.Length < discountIdx + 1)
				{
					CSnapLogInstance.Error("黑市商店index越界  index ：" + discountIdx);
					return;
				}
				int[] array = productList.BlackDiscount[discountIdx];
				itemId = array[2 + index * 2];
				num = array[3 + index * 2];
			}
			else if (productList.Suitpackage.Count > 0)
			{
				itemId = productList.Discount[0][1];
				num = (int)GetAutoFixProductPrice(id);
			}
			else if (productList.Discount.Length >= index + 1)
			{
				itemId = productList.Discount[index][1];
				num = productList.Discount[index][2];
			}
			else
			{
				itemId = productList.PriceCount[index][0];
				num = productList.PriceCount[index][1];
			}
		}
	}

	public int GetProductDiscount(Product data, int index = 0)
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get((int)data.ProductId);
		if (productList == null)
		{
			CSnapLogInstance.Error("当前商品id查询不到  _productId ：" + data.ProductId);
			return 100;
		}
		ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(productList.ShopId);
		if (shopList == null)
		{
			CSnapLogInstance.Error("当前商品的商店id查询不到  _productId ：" + data.ProductId);
			return 100;
		}
		if (shopList.ShopType == 1)
		{
			if (data.DiscountIdx < 0)
			{
				return 100;
			}
			if (productList.BlackDiscount.Length < data.DiscountIdx + 1)
			{
				return 100;
			}
			return (int)math.ceil(productList.BlackDiscount[data.DiscountIdx][0] / 100);
		}
		if (productList.Discount.Length < index + 1)
		{
			return 100;
		}
		GetSingleProduct((int)data.ProductId, out var _, out var _);
		return (int)math.ceil(productList.Discount[index][0] / 100);
	}

	public long GetProductRrefresh(int id)
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(id);
		if (productList == null)
		{
			CSnapLogInstance.Error("查询了一个配表中不存在的值  " + id);
			return 0L;
		}
		return GetProductRrefresh((ShopRefreshType)productList.Refresh);
	}

	public long GetProductRrefresh(ShopRefreshType type)
	{
		return type switch
		{
			ShopRefreshType.Hour => Util.GetNextFullHourUtcMs(-1L), 
			ShopRefreshType.Daily => Util.GetNextServerRefreshUtc(-1L) * 1000, 
			ShopRefreshType.Weekly => Util.GetNextMondayRefreshUtc(-1L), 
			ShopRefreshType.Monthly => Util.GetNextMonthRefreshUtc(-1L), 
			_ => 0L, 
		};
	}

	public ProductcCountdownState GetProductCountdown(int id, out long time)
	{
		time = 0L;
		if (GetProductNoShelvesTime(id, out time))
		{
			return ProductcCountdownState.NotArrived;
		}
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(id);
		if (productList == null)
		{
			CSnapLogInstance.Error("查询了一个配表中不存在的值");
			return ProductcCountdownState.None;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		long num4 = 0L;
		if (!string.IsNullOrEmpty(productList.ListeningEndTime))
		{
			num = Util.TBConvertToUnixTimestampMs(productList.ListeningEndTime, productList.IsLocalTime);
		}
		if (!string.IsNullOrEmpty(productList.DiscountStartTime))
		{
			num2 = Util.TBConvertToUnixTimestampMs(productList.DiscountStartTime, productList.IsLocalTime);
		}
		if (!string.IsNullOrEmpty(productList.DiscountEndTime))
		{
			num3 = Util.TBConvertToUnixTimestampMs(productList.DiscountEndTime, productList.IsLocalTime);
		}
		num4 = GetProductRrefresh(id);
		List<(ProductcCountdownState, long)> list = new List<(ProductcCountdownState, long)>();
		if (num > 0 && serverTimeStampMs < num)
		{
			list.Add((ProductcCountdownState.End, num - serverTimeStampMs));
		}
		if (num4 > 0 && serverTimeStampMs < num4)
		{
			list.Add((ProductcCountdownState.Refresh, num4 - serverTimeStampMs));
		}
		if (num2 > 0 && serverTimeStampMs < num2 && (num <= 0 || num2 < num))
		{
			list.Add((ProductcCountdownState.DisCountStart, num2 - serverTimeStampMs));
		}
		if (num3 > 0 && serverTimeStampMs < num3 && (num <= 0 || num3 < num))
		{
			list.Add((ProductcCountdownState.DisCountEnd, num3 - serverTimeStampMs));
		}
		if (list.Count == 0)
		{
			if (num > 0 && serverTimeStampMs >= num)
			{
				return ProductcCountdownState.Ended;
			}
			return ProductcCountdownState.None;
		}
		(ProductcCountdownState state, long remainingTime) shortest = list.OrderBy(((ProductcCountdownState state, long remainingTime) x) => x.remainingTime).First();
		List<(ProductcCountdownState, long)> list2 = list.Where(((ProductcCountdownState state, long remainingTime) x) => x.remainingTime == shortest.remainingTime).ToList();
		if (list2.Count > 1)
		{
			foreach (ProductcCountdownState priorityState in new List<ProductcCountdownState>
			{
				ProductcCountdownState.End,
				ProductcCountdownState.Refresh,
				ProductcCountdownState.DisCountStart,
				ProductcCountdownState.DisCountEnd
			})
			{
				(ProductcCountdownState, long) tuple = list2.FirstOrDefault(((ProductcCountdownState state, long remainingTime) x) => x.state == priorityState);
				if (tuple.Item1 != ProductcCountdownState.None)
				{
					time = tuple.Item2;
					return tuple.Item1;
				}
			}
		}
		time = shortest.remainingTime;
		return shortest.state;
	}

	public bool GetProductNoShelvesTime(int id, out long time)
	{
		time = 0L;
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(id);
		if (productList == null)
		{
			CSnapLogInstance.Error("查询了一个配表中不存在的值");
			return false;
		}
		if (!string.IsNullOrEmpty(productList.ListeningStartTime))
		{
			long serverTimeStampMs = Util.GetServerTimeStampMs();
			long num = Util.TBConvertToUnixTimestampMs(productList.ListeningStartTime, productList.IsLocalTime);
			time = num - serverTimeStampMs;
			if (time > 0)
			{
				return true;
			}
		}
		return false;
	}

	public int GetActivityShopId(int actId, ShopUIStyle uiStyle)
	{
		foreach (KeyValuePair<int, ShopData> shopData in _shopDataList)
		{
			ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(shopData.Key);
			if (shopList != null && shopList.ActivityId == actId && shopList.UIStyle == (int)uiStyle)
			{
				return shopData.Key;
			}
		}
		return 0;
	}

	public void GetSingleProduct(int id, out int itemId, out int itemCount)
	{
		itemId = 0;
		itemCount = 0;
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(id);
		if (productList == null)
		{
			CSnapLogInstance.Error("当前商品查询不到， Product：" + id);
			return;
		}
		using (Dictionary<int, int>.Enumerator enumerator = productList.ItemId.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				itemId = current.Key;
				itemCount = current.Value;
			}
		}
		if (itemId == 0)
		{
			CSnapLogInstance.Error("当前商品不包含任何道具， Product：" + id);
		}
	}

	public bool CheckProductIsSingle(int id)
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(id);
		if (productList == null)
		{
			CSnapLogInstance.Error("当前商品查询不到， Product：" + id);
			return false;
		}
		if (productList.ItemId.Count > 1)
		{
			return false;
		}
		foreach (KeyValuePair<int, int> item in productList.ItemId)
		{
			if (PbConfigManager.GetTables().TbItemsBase.Get(item.Key).ItemsShow.Length > 1)
			{
				return false;
			}
		}
		return true;
	}

	public List<int> GetProductList(int id)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> item in PbConfigManager.GetTables().TbProductList.Get(id).ItemId)
		{
			list.Add(item.Key);
		}
		return list;
	}

	private ShopData MsgShop2ShopData(Shop netData)
	{
		ShopData result = new ShopData
		{
			shopId = (int)netData.ShopId,
			refreshCount = (int)netData.RefreshCount,
			freeRefreshCount = netData.FreeRefreshTimes,
			refreshTime = netData.RefreshTime,
			initTime = netData.InitTime
		};
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		for (int i = 0; i < netData.ProductList.Count; i++)
		{
			Product product = netData.ProductList.get_Item(i);
			if (!CheckProductValidity(product.ProductId, netData.ShopId))
			{
				continue;
			}
			int productId = (int)product.ProductId;
			ProductList productList = PbConfigManager.GetTables().TbProductList.Get(productId);
			if (productList == null)
			{
				CSnapLogInstance.Error("这个商品id无法从配表中查到  id:" + productId);
				continue;
			}
			SetProductData(product, productList);
			if (!CheckProduckIsLaunch(productList, serverTimeStampMs))
			{
				continue;
			}
			if (IsProductFree(productList))
			{
				if (!_productFreeDic.ContainsKey((int)netData.ShopId))
				{
					_productFreeDic.Add((int)netData.ShopId, new HashSet<int>());
				}
				_productFreeDic.get_Item((int)netData.ShopId).Add(productList.Id);
			}
			if (product.IsNew)
			{
				result.newCount++;
			}
		}
		return result;
	}

	private void SetProductData(Product Product, ProductList tbData)
	{
		int shopId = tbData.ShopId;
		if (!_productDataListOfShop.ContainsKey(shopId))
		{
			_productDataListOfShop.Add(shopId, new Dictionary<int, Product>());
		}
		_productDataListOfShop.get_Item(shopId).set_Item(tbData.Id, Product);
	}

	private void SetProductDataWithPage(Product Product)
	{
		int productId = (int)Product.ProductId;
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(productId);
		if (productList == null)
		{
			CSnapLogInstance.Error("这个商品id无法从配表中查到  id:" + productId);
			return;
		}
		int shopId = productList.ShopId;
		if (!_productDataListOfShop.ContainsKey(shopId))
		{
			return;
		}
		Dictionary<int, Product> dictionary = _productDataListOfShop.get_Item(shopId);
		if (dictionary.ContainsKey(productId))
		{
			int num = 0;
			if (dictionary.get_Item(productId).IsNew != Product.IsNew)
			{
				num = (Product.IsNew ? 1 : (-1));
			}
			dictionary.set_Item(productId, Product);
			if (_shopDataList.TryGetValue(shopId, out var value))
			{
				value.newCount += num;
				_shopDataList.set_Item(shopId, value);
			}
		}
	}

	private void InitShopTab(bool isRedDotDirty = false)
	{
		_shopTab.Clear();
		foreach (KeyValuePair<int, ShopData> shopData in _shopDataList)
		{
			ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(shopData.Key);
			if (shopList == null)
			{
				CSnapLogInstance.Error("后端配置中出现了没有策划配置的商店id ：" + shopData.Key);
			}
			else if (shopList.SupShopId == 0 && shopList.UIStyle < 9999 && CheckShopIsOpen(shopData.Key))
			{
				_shopTab.set_Item(shopList.Id, new List<int>());
			}
		}
		foreach (KeyValuePair<int, ShopData> shopData2 in _shopDataList)
		{
			ShopList shopList2 = PbConfigManager.GetTables().TbShopList.Get(shopData2.Key);
			if (shopList2 == null)
			{
				CSnapLogInstance.Error("后端配置中出现了没有策划配置的商店id ：" + shopData2.Key);
			}
			else if (shopList2.SupShopId != 0 && shopList2.UIStyle < 9999 && _shopTab.ContainsKey(shopList2.SupShopId) && CheckShopIsOpen(shopData2.Key))
			{
				_shopTab.get_Item(shopList2.SupShopId).Add(shopList2.Id);
				if (isRedDotDirty)
				{
					MarkRedDotUnitDirty();
				}
			}
		}
	}

	private int ShopCompareOfConfig(int left, int right)
	{
		ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(left);
		ShopList shopList2 = PbConfigManager.GetTables().TbShopList.Get(right);
		if (shopList.Order != shopList2.Order)
		{
			return shopList2.Order - shopList.Order;
		}
		return shopList.Id - shopList2.Id;
	}

	public int ProductListSort(int a, int b)
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(a);
		ProductList productList2 = PbConfigManager.GetTables().TbProductList.Get(b);
		if (productList == null || productList2 == null)
		{
			CSnapLogInstance.Error($"商品数据查询不到，a:{a}  b:{b}");
			return b - a;
		}
		TryGetProductData(a, out var _);
		TryGetProductData(b, out var _);
		int num = (ChackProductBuy(a, out var reasonStr) ? 1 : 0);
		int num2 = (ChackProductBuy(b, out reasonStr) ? 1 : 0);
		int num3 = (GetProductNoShelvesTime(a, out var time) ? 1 : 0);
		int num4 = (GetProductNoShelvesTime(b, out time) ? 1 : 0);
		if (num != num2)
		{
			return num2 - num;
		}
		if (num3 != num4)
		{
			return num3 - num4;
		}
		if (productList.Order != productList2.Order)
		{
			return productList2.Order - productList.Order;
		}
		return a - b;
	}

	public List<int> ResourceSort(List<int> orlist)
	{
		if (orlist == null)
		{
			return new List<int>();
		}
		if (orlist.Count <= 1)
		{
			return orlist;
		}
		List<int> list = new List<int>(orlist);
		list.Sort(UIUtils.CommonItemSort);
		List<int> list2 = new List<int>();
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) == 1)
			{
				flag = true;
			}
			else if (list.get_Item(i) == 2)
			{
				flag2 = true;
			}
			else
			{
				list2.Add(list.get_Item(i));
			}
		}
		if (flag)
		{
			list2.Add(1);
		}
		if (flag2)
		{
			list2.Add(2);
		}
		return list2;
	}

	public bool ChackProductBuy(int productId, out string reasonStr)
	{
		reasonStr = string.Empty;
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(productId);
		if (productList == null)
		{
			return false;
		}
		if (!TryGetProductData(productId, out var data))
		{
			return false;
		}
		if (productList.Time > 0 && productList.Time - (int)data.Times <= 0)
		{
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(ReasonLanguageID.SoldOut), out reasonStr);
			return false;
		}
		if (productList.ItemId.Count == 1)
		{
			GetSingleProduct(productId, out var itemId, out var _);
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
			if (itemsBase == null)
			{
				return false;
			}
			ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
			if (model.IsDecoration((EItemType)itemsBase.Type))
			{
				DecorationData ownedDecoration = model.GetOwnedDecoration(itemsBase.Param1);
				bool flag = false;
				if (itemsBase.Type == 130)
				{
					flag = ModelFacade4Lobby.GetModel<ModelAvatarDecoration>().IsTrailingEffectOwned(itemsBase.Param1, out var _);
				}
				if ((ownedDecoration?.IsOwned() ?? false) | flag)
				{
					LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(ReasonLanguageID.Owned), out reasonStr);
					return false;
				}
			}
			int type = itemsBase.Type;
			if (type == 100 || (uint)(type - 105) <= 1u)
			{
				ModelItem model2 = ModelFacade4All.GetModel<ModelItem>();
				if (model2 != null && model2.CheckHaveImportantItem(itemId))
				{
					if (productList.ResourceCheckSwitch)
					{
						reasonStr = "×" + itemsBase.Transform.get_Item(1);
						return true;
					}
					LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(ReasonLanguageID.Owned), out reasonStr);
					return false;
				}
			}
		}
		return true;
	}

	public bool CheckItemIsGet(int itemId)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			return false;
		}
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		if (model.IsDecoration((EItemType)itemsBase.Type))
		{
			DecorationData ownedDecoration = model.GetOwnedDecoration(itemsBase.Param1);
			if (ownedDecoration != null && ownedDecoration.IsOwned())
			{
				return true;
			}
		}
		int type = itemsBase.Type;
		if (type == 100 || (uint)(type - 105) <= 1u)
		{
			ModelItem model2 = ModelFacade4All.GetModel<ModelItem>();
			if (model2 != null && model2.CheckHaveImportantItem(itemId))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckProductValidity(uint productId, uint shopId)
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get((int)productId);
		if (productList == null || productList.ShopId != shopId)
		{
			return false;
		}
		return true;
	}

	public bool CheckProductIsGet(int productId)
	{
		if (!TryGetProductData(productId, out var data))
		{
			return false;
		}
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(productId);
		if (productList == null)
		{
			return false;
		}
		if (productList.Time > 0 && productList.Time - (int)data.Times <= 0)
		{
			return true;
		}
		return false;
	}

	public bool CheckAutoFixProductBuy(int productId, out int notGetCount)
	{
		notGetCount = 0;
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(productId);
		if (productList == null)
		{
			return false;
		}
		if (!TryGetProductData(productId, out var data))
		{
			return false;
		}
		bool flag = true;
		List<int> productList2 = GetProductList(productId);
		for (int i = 0; i < productList2.Count - 1; i++)
		{
			if (!CheckItemIsGet(productList2.get_Item(i)))
			{
				notGetCount++;
			}
			flag = flag && CheckItemIsGet(productList2.get_Item(i));
		}
		if (!CheckItemIsGet(productList2.get_Item(productList2.Count - 1)))
		{
			flag = false;
		}
		if (flag)
		{
			return false;
		}
		if (productList.Time > 0 && productList.Time - (int)data.Times <= 0)
		{
			return false;
		}
		return true;
	}

	public float GetAutoFixProductPrice(int productID, bool isSavePrice = false)
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(productID);
		List<int> productList2 = GetProductList(productID);
		if (productList.Suitpackage.Count <= 0)
		{
			if (productList.Discount.Length != 0)
			{
				int num = productList.Discount[0][2];
				int num2 = productList.PriceCount[0][1];
				if (isSavePrice)
				{
					return num2 - num;
				}
				return num;
			}
			return productList.PriceCount[0][1];
		}
		float num3 = productList.Discount[0][2];
		float num4 = (float)productList.Discount[0][0] / 10000f;
		float num5 = productList.PriceCount[0][1];
		for (int i = 0; i < productList2.Count - 1; i++)
		{
			if (CheckItemIsGet(productList2.get_Item(i)))
			{
				ProductList productList3 = PbConfigManager.GetTables().TbProductList.Get(productList.Suitpackage.get_Item(i));
				int num6 = productList3.PriceCount[0][1];
				num3 -= (float)num6 * num4;
				num5 -= (float)productList3.PriceCount[0][1];
			}
		}
		if (isSavePrice)
		{
			return num5 - num3;
		}
		return num3;
	}

	public bool SetTagImage(ProductcCountdownState state, Image image, bool isSmall)
	{
		string text;
		if (isSmall)
		{
			if (!_ProductcCountdownStateSmallImg.ContainsKey(state))
			{
				CSnapLogInstance.Error("商店标签图片加载失败 ，新的类型！");
				return false;
			}
			text = _ProductcCountdownStateSmallImg.get_Item(state);
		}
		else
		{
			if (!_ProductcCountdownStateBigImg.ContainsKey(state))
			{
				CSnapLogInstance.Error("商店标签图片加载失败 ，新的类型！");
				return false;
			}
			text = _ProductcCountdownStateBigImg.get_Item(state);
		}
		if (string.IsNullOrEmpty(text))
		{
			CSnapLogInstance.Error("商店标签图片加载失败 ，当前路径无效1！");
			return false;
		}
		Sprite sprite = AssetFacadeAdapter.LoadSprite(text);
		if (sprite == null)
		{
			CSnapLogInstance.Error("商店标签图片加载失败 ，当前路径无效2！");
			return false;
		}
		image.sprite = sprite;
		return true;
	}
}
