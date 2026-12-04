#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class BPPurchaseWindowController : AWindowController
{
	private enum LanguageID
	{
		PurchaseSuccessful = 604,
		BuyBPLv = 110113
	}

	private MonoBPPurchaseWindowController monoData;

	private ComStorePriceItem _HighStorePrice;

	private ModelBP _modelBP;

	private ModelShop _modelShop;

	private const int ProductNum = 3;

	private ActivityBpInfos _bpData;

	private int bpDeluxeGiveLv;

	private int _actId;

	private int _curShopId;

	private ShopData _shopData;

	private const ShopUIStyle StoreUIStyle = ShopUIStyle.Bp;

	private int _highProductId;

	private int _deluxeProductId;

	private int _upgradeProductId;

	private BPLeftPreviewRewardItem _bpLeftPreviewRewardItem;

	protected override void OnOpen()
	{
		if (_modelBP == null)
		{
			_modelBP = ModelFacade4Lobby.GetModel<ModelBP>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = Data as ActivityParamData;
			_actId = activityParamData.actId;
			_curShopId = _modelShop.GetActivityShopId(_actId, ShopUIStyle.Bp);
		}
		RefreshProductId();
		RefreshUI();
		if (_bpLeftPreviewRewardItem == null)
		{
			_bpLeftPreviewRewardItem = monoData.BPLeftPreviewRewardItem.GetComponent<BPLeftPreviewRewardItem>();
		}
		monoData.btnBuyHigh.onClick.AddListener(OnBtnBuyHighClick);
		monoData.btnBuyDeluxe.onClick.AddListener(OnBtnBuyDeluxeClick);
		Signals.Get<ProductDataRefreshSignal>().AddListener(OnProductRefresh);
		Signals.Get<BPLevelChange>().AddListener(OnLevelChange);
	}

	protected override void OnReset()
	{
		_bpLeftPreviewRewardItem.SetData(_actId, BPLeftPreviewRewardItem.UIStyle.Shop);
	}

	protected override void OnClose()
	{
		monoData.btnBuyHigh.onClick.RemoveListener(OnBtnBuyHighClick);
		monoData.btnBuyDeluxe.onClick.RemoveListener(OnBtnBuyDeluxeClick);
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(OnProductRefresh);
		Signals.Get<BPLevelChange>().RemoveListener(OnLevelChange);
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false, ITEM_POPSHOW_REASON.BP);
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false, ITEM_POPSHOW_REASON.BPLvShow);
	}

	protected void OnProductRefresh(int productId)
	{
		if (productId == _highProductId || productId == _deluxeProductId || productId == _upgradeProductId)
		{
			RefreshUI();
			ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false, ITEM_POPSHOW_REASON.BP);
		}
	}

	private void OnLevelChange(BPExpRefreshData data)
	{
		if (data.oldLv != data.newLv)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BPLvUpPanelController", new ActivityParamData(_actId));
		}
	}

	private void RefreshProductId()
	{
		_highProductId = 0;
		_deluxeProductId = 0;
		_upgradeProductId = 0;
		if (!_modelShop.TryGetShopData(_curShopId, out _shopData) || !_modelShop.TryGetProductList(_curShopId, out var data))
		{
			return;
		}
		if (data.Count != 3)
		{
			CSnapLogInstance.Error("bp商店配置错误 商品数量必须为" + 3);
			return;
		}
		for (int i = 0; i < data.Count; i++)
		{
			ProductList productList = PbConfigManager.GetTables().TbProductList.Get(data.get_Item(i));
			bool flag = true;
			foreach (KeyValuePair<int, int> item in productList.ItemId)
			{
				if (item.Key == 9 && productList.ItemId.Count == 1)
				{
					_highProductId = data.get_Item(i);
					flag = false;
					break;
				}
				if (item.Key == 9 && productList.ItemId.Count > 1)
				{
					_deluxeProductId = data.get_Item(i);
					flag = false;
					break;
				}
			}
			if (flag)
			{
				_upgradeProductId = data.get_Item(i);
			}
		}
	}

	private void RefreshUI()
	{
		if (_highProductId == 0 || _deluxeProductId == 0 || _upgradeProductId == 0)
		{
			CSnapLogInstance.Error("bp商店配置错误 没有找到对应商品");
			return;
		}
		_bpData = _modelBP.GetBPData(_actId);
		if (!_modelShop.TryGetProductData(_highProductId, out var data) || !_modelShop.TryGetProductData(_deluxeProductId, out var data2) || !_modelShop.TryGetProductData(_upgradeProductId, out var data3))
		{
			return;
		}
		int num = 0;
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_deluxeProductId);
		List<int> bPConfig = _modelBP.GetBPConfig(_actId);
		if (bPConfig.Count <= 0)
		{
			return;
		}
		int itemid = PbConfigManager.GetTables().TbBPConfig.Get(bPConfig.First()).Itemid;
		BPLevel bPLevelConfig = _modelBP.GetBPLevelConfig(_actId);
		foreach (KeyValuePair<int, int> item in productList.ItemId)
		{
			if (item.Key == itemid)
			{
				num = (int)math.floor(item.Value / bPLevelConfig.NeedExp);
				break;
			}
		}
		if (num > 0)
		{
			UIUtils.SetActive(monoData.goDeluxeLv, flag: true);
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.BuyBPLv), out var value);
			monoData.txtDeluxeLv.SetText(string.Format(value, IntToStringCache.ToStringCached(num)));
		}
		else
		{
			UIUtils.SetActive(monoData.goDeluxeLv, flag: false);
		}
		bpDeluxeGiveLv = num;
		if ((data.Times != 0 && data3.Times != 0) || data2.Times != 0)
		{
			UIUtils.SetActive(monoData.btnBuyHigh.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnHighGrey.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnBuyDeluxe.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnDeluxeGrey.gameObject, flag: true);
		}
		else if (data.Times != 0)
		{
			UIUtils.SetActive(monoData.btnBuyHigh.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnHighGrey.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnBuyDeluxe.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnDeluxeGrey.gameObject, flag: false);
			RefreshPrice(_upgradeProductId);
		}
		else
		{
			UIUtils.SetActive(monoData.btnBuyHigh.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnHighGrey.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnBuyDeluxe.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnDeluxeGrey.gameObject, flag: false);
			_HighStorePrice.SetData(_highProductId);
			RefreshPrice(_deluxeProductId);
		}
		RefreshHighReward();
		RefreshDeluxeReward();
	}

	private void RefreshHighReward()
	{
		if (!_modelShop.TryGetProductData(_highProductId, out var data) || !_modelShop.TryGetProductData(_deluxeProductId, out var data2))
		{
			return;
		}
		BPLevel bPLevelConfig = _modelBP.GetBPLevelConfig(_actId);
		bool flag = _bpData.Level >= bPLevelConfig.LevelUplimit;
		bool flag2 = data.Times != 0;
		bool flag3 = data2.Times != 0;
		if (flag & flag2)
		{
			UIUtils.SetActive(monoData.goEmptyHigh, flag: true);
			UIUtils.SetActive(monoData.goHighInfo, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.goEmptyHigh, flag: false);
		UIUtils.SetActive(monoData.goHighInfo, flag: true);
		List<RewardData> list = new List<RewardData>();
		List<RewardData> list2 = new List<RewardData>();
		foreach (var item in (from config in _modelBP.GetBPRewardGroup(_actId)
			where config.bpIds.Count > 1
			select new
			{
				Config = config,
				BPReward = PbConfigManager.GetTables().TbBPReward.Get(config.bpIds.get_Item(1), config.level)
			}).ToList())
		{
			((_bpData.Level >= item.Config.level) ? list : list2).AddRange(CreateRewardDataList(item.BPReward.Reward));
		}
		if ((list.Count == 0) | flag2 | flag3)
		{
			UIUtils.SetActive(monoData.goRewardNml, flag: false);
		}
		else
		{
			UIUtils.SetActive(monoData.goRewardNml, flag: true);
			monoData.scrollHighReward.UpdateScrollView(list);
		}
		if (flag)
		{
			UIUtils.SetActive(monoData.goRewardHigh, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.goRewardHigh, flag: true);
		monoData.scrollUpHighReward.UpdateScrollView(list2);
	}

	private void RefreshDeluxeReward()
	{
		if (!_modelShop.TryGetProductData(_highProductId, out var data))
		{
			return;
		}
		bool flag = data.Times != 0;
		Product data2 = null;
		if (flag)
		{
			if (!_modelShop.TryGetProductData(_upgradeProductId, out data2))
			{
				return;
			}
		}
		else if (!_modelShop.TryGetProductData(_deluxeProductId, out data2))
		{
			return;
		}
		BPLevel bPLevelConfig = _modelBP.GetBPLevelConfig(_actId);
		bool flag2 = _bpData.Level + bpDeluxeGiveLv >= bPLevelConfig.LevelUplimit;
		bool flag3 = data2.Times != 0;
		if (flag2 & flag3)
		{
			UIUtils.SetActive(monoData.goEmptyDeluxe, flag: true);
			UIUtils.SetActive(monoData.goDeluxeInfo, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.goEmptyDeluxe, flag: false);
		UIUtils.SetActive(monoData.goDeluxeInfo, flag: true);
		List<BPRewardCellData> bPRewardGroup = _modelBP.GetBPRewardGroup(_actId);
		List<RewardData> list = new List<RewardData>();
		List<RewardData> list2 = new List<RewardData>();
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_deluxeProductId);
		List<int> bPConfig = _modelBP.GetBPConfig(_actId);
		if (bPConfig.Count <= 0)
		{
			return;
		}
		int itemid = PbConfigManager.GetTables().TbBPConfig.Get(bPConfig.First()).Itemid;
		foreach (KeyValuePair<int, int> item in productList.ItemId)
		{
			if (item.Key != 9 && item.Key != itemid)
			{
				list.Add(new RewardData
				{
					id = (uint)item.Key,
					count = item.Value,
					isGet = false
				});
			}
		}
		foreach (var item2 in (from config in bPRewardGroup
			where config.bpIds.Count > 1
			select new
			{
				Config = config,
				BPReward = PbConfigManager.GetTables().TbBPReward.Get(config.bpIds.get_Item(1), config.level)
			}).ToList())
		{
			List<RewardData> list3 = null;
			if (!flag3 && _bpData.Level + bpDeluxeGiveLv < item2.Config.level)
			{
				list3 = list2;
			}
			else if (flag3 && _bpData.Level < item2.Config.level)
			{
				list3 = list2;
			}
			else
			{
				if ((flag3 | flag) && item2.Config.level <= _bpData.Level)
				{
					continue;
				}
				list3 = list;
			}
			list3.AddRange(CreateRewardDataList(item2.BPReward.Reward));
		}
		if (flag3 || list.Count == 0)
		{
			UIUtils.SetActive(monoData.goReward, flag: false);
		}
		else
		{
			UIUtils.SetActive(monoData.goReward, flag: true);
			monoData.scrollDeluxeReward.UpdateScrollView(list);
		}
		if (flag2)
		{
			UIUtils.SetActive(monoData.goRewardDeluxe, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.goRewardDeluxe, flag: true);
		monoData.scrollUpDeluxeReward.UpdateScrollView(list2);
	}

	private void RefreshPrice(int productId)
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(productId);
		if (productList != null && productList.RechargeId > 0)
		{
			MonoSimpleStorePriceShowItem component = monoData.DeluxePriceShow.GetComponent<MonoSimpleStorePriceShowItem>();
			Recharge recharge = PbConfigManager.GetTables().TbRecharge.Get(productList.RechargeId);
			string localCurrencySymbol = UIUtils.GetLocalCurrencySymbol();
			component.txtCurrencyNum.SetText(localCurrencySymbol + recharge.PayPriceUs);
			UIUtils.SetActive(component.imgCurrency.gameObject, flag: false);
			if (!string.IsNullOrEmpty(recharge.OriginalPriceUs))
			{
				UIUtils.SetActive(component.txtOriginNum.gameObject, flag: true);
				component.txtOriginNum.SetText(recharge.OriginalPriceUs);
			}
			else
			{
				UIUtils.SetActive(component.txtOriginNum.gameObject, flag: false);
			}
			if (!string.IsNullOrEmpty(recharge.DiscountDisplay))
			{
				UIUtils.SetActive(monoData.goDeluxeProductDiscount.gameObject, flag: true);
				int num = (int.Parse(recharge.DiscountDisplay) - 10000) / 100;
				monoData.txtDeluxeDiscount.SetText(num + "%");
			}
			else
			{
				UIUtils.SetActive(monoData.goDeluxeProductDiscount.gameObject, flag: false);
			}
		}
	}

	private IEnumerable<RewardData> CreateRewardDataList(Dictionary<int, int> rewards)
	{
		return rewards.Select((KeyValuePair<int, int> reward) => new RewardData
		{
			id = (uint)reward.Key,
			count = reward.Value,
			isGet = false
		});
	}

	private void OnBtnBuyHighClick()
	{
		if (_highProductId == 0)
		{
			CSnapLogInstance.Error("为设置商品id");
			return;
		}
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_highProductId);
		Product data;
		if (productList == null)
		{
			CSnapLogInstance.Error("这个商品查询不到" + _highProductId);
		}
		else if (_modelShop.TryGetProductData(productList.ShopId, _highProductId, out data) && data.Times < productList.Time && productList.RechargeId > 0)
		{
			ModelFacade4All.GetModel<ModelPay>().Pay(productList.RechargeId);
			ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: true, ITEM_POPSHOW_REASON.BP);
		}
	}

	private void OnBtnBuyDeluxeClick()
	{
		int num = 0;
		if (!_modelShop.TryGetProductData(_highProductId, out var data))
		{
			return;
		}
		num = ((data.Times == 0) ? _deluxeProductId : _upgradeProductId);
		if (num == 0)
		{
			CSnapLogInstance.Error("为设置商品id");
			return;
		}
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(num);
		Product data2;
		if (productList == null)
		{
			CSnapLogInstance.Error("这个商品查询不到" + num);
		}
		else if (_modelShop.TryGetProductData(productList.ShopId, num, out data2) && data2.Times < productList.Time && productList.RechargeId > 0)
		{
			ModelFacade4All.GetModel<ModelPay>().Pay(productList.RechargeId);
			ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: true, ITEM_POPSHOW_REASON.BP);
			if (bpDeluxeGiveLv > 0)
			{
				ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: true, ITEM_POPSHOW_REASON.BPLvShow);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBPPurchaseWindowController>();
		}
		if (_HighStorePrice == null)
		{
			_HighStorePrice = monoData.transHighStorePrice.GetComponent<ComStorePriceItem>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
