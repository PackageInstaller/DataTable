using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public static class ClientCsvCacheSystem
{
	private static readonly string _NAME_CSV_SHOP_MALL = "ShopMall";

	private static readonly string _NAME_CSV_SHOP = "Shop";

	private static readonly string _NAME_CSV_SHOP_TYPE = "ShopType";

	private static readonly string _NAME_CSV_SYSTEM_OPEN = "SystemOpen";

	private static readonly string _NAME_CSV_DUNGEON_GAIN = "LevelEffect";

	private static readonly string _NAME_CSV_GACHA_ITEM = "GachaItem";

	private static readonly string _NAME_CSV_GACHA_DETAIL = "GachaDetail";

	private static readonly string _NAME_CSV_GACHA_STAGE = "GachaStage";

	private static Dictionary<int, CSV_shopMall> _dictShopMall = new Dictionary<int, CSV_shopMall>();

	private static Dictionary<int, CSV_shopDailyGift> _dictShopDailyGift = new Dictionary<int, CSV_shopDailyGift>();

	private static Dictionary<int, CSV_shop> _dictShop = new Dictionary<int, CSV_shop>();

	private static Dictionary<int, CSV_shopType> _dictShopType = new Dictionary<int, CSV_shopType>();

	private static Dictionary<int, CSV_shopPay> _dictShopPay = new Dictionary<int, CSV_shopPay>();

	private static Dictionary<int, CSV_systemOpen> _dictSystemOpen = new Dictionary<int, CSV_systemOpen>();

	private static Dictionary<int, CSV_DungeonGain> _dictGain = new Dictionary<int, CSV_DungeonGain>();

	private static Dictionary<int, CSV_GachaItem> _dictGachaItem = new Dictionary<int, CSV_GachaItem>();

	private static Dictionary<int, CSV_Activity> _dictActivity = new Dictionary<int, CSV_Activity>();

	private static Dictionary<int, CSV_ActivitySignIn> _dictActivitySignIn = new Dictionary<int, CSV_ActivitySignIn>();

	private static Dictionary<int, List<CSV_DungeonGain>> _dictLevelDungeonGain = new Dictionary<int, List<CSV_DungeonGain>>();

	private static Dictionary<int, List<CSV_GachaDetail>> _dictGachaDetail = new Dictionary<int, List<CSV_GachaDetail>>();

	private static Dictionary<int, List<CSV_GachaStage>> _dictGachaStage = new Dictionary<int, List<CSV_GachaStage>>();

	public static CSV_shop Get_shop(int in_id)
	{
		if (_dictShop.ContainsKey(in_id))
		{
			return _dictShop.get_Item(in_id);
		}
		return null;
	}

	public static CSV_shopMall Get_shopMall(int in_id)
	{
		if (_dictShopMall.ContainsKey(in_id))
		{
			return _dictShopMall.get_Item(in_id);
		}
		return null;
	}

	public static CSV_shopDailyGift Get_ShopDailyGift(int in_id)
	{
		if (_dictShopDailyGift.ContainsKey(in_id))
		{
			return _dictShopDailyGift.get_Item(in_id);
		}
		return null;
	}

	public static List<CSV_shop> GetAll_shop()
	{
		List<CSV_shop> list = new List<CSV_shop>();
		foreach (KeyValuePair<int, CSV_shop> item in _dictShop)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public static List<CSV_shopMall> GetAll_shopMall()
	{
		List<CSV_shopMall> list = new List<CSV_shopMall>();
		foreach (KeyValuePair<int, CSV_shopMall> item in _dictShopMall)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public static CSV_shopType Get_shopType(int in_id)
	{
		if (_dictShopType.ContainsKey(in_id))
		{
			return _dictShopType.get_Item(in_id);
		}
		return null;
	}

	public static List<CSV_shopType> GetAll_shopType()
	{
		List<CSV_shopType> list = new List<CSV_shopType>();
		foreach (KeyValuePair<int, CSV_shopType> item in _dictShopType)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public static List<CSV_shopPay> GetAll_shopPay()
	{
		List<CSV_shopPay> list = new List<CSV_shopPay>();
		foreach (KeyValuePair<int, CSV_shopPay> item in _dictShopPay)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public static CSV_shopPay Get_shopPayByShopId(int shop_id)
	{
		foreach (KeyValuePair<int, CSV_shopPay> item in _dictShopPay)
		{
			if (item.Value.shop_id == shop_id)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static CSV_shopPay Get_shopPayByProductKey(string product_key)
	{
		foreach (KeyValuePair<int, CSV_shopPay> item in _dictShopPay)
		{
			if (item.Value.product_key == product_key)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static CSV_shopPay Get_shopPay(int shopPayId)
	{
		if (_dictShopPay.ContainsKey(shopPayId))
		{
			return _dictShopPay.get_Item(shopPayId);
		}
		return null;
	}

	public static List<CSV_systemOpen> GetAll_systemOpen()
	{
		List<CSV_systemOpen> list = new List<CSV_systemOpen>();
		foreach (KeyValuePair<int, CSV_systemOpen> item in _dictSystemOpen)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public static CSV_systemOpen Get_systemOpen(int in_id)
	{
		if (_dictSystemOpen.ContainsKey(in_id))
		{
			return _dictSystemOpen.get_Item(in_id);
		}
		return null;
	}

	public static CSV_Activity Get_activity(int in_id)
	{
		if (_dictActivity.ContainsKey(in_id))
		{
			return _dictActivity.get_Item(in_id);
		}
		return null;
	}

	public static List<CSV_Activity> GetAll_activity()
	{
		List<CSV_Activity> list = new List<CSV_Activity>();
		foreach (KeyValuePair<int, CSV_Activity> item in _dictActivity)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public static List<CSV_ActivitySignIn> Get_activitySignList(int activity_id)
	{
		List<CSV_ActivitySignIn> list = new List<CSV_ActivitySignIn>();
		foreach (KeyValuePair<int, CSV_ActivitySignIn> item in _dictActivitySignIn)
		{
			if (item.Value.activity_id == activity_id)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public static void Proto_RefreshServerCsv(Action success, bool fromLogin)
	{
		string url = Proto_getServerCsv.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_getServerCsv proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto.DATA != null)
				{
					saveData_ShopCsv(proto.DATA.Shop);
					saveData_ShopMallCsv(proto.DATA.ShopMall);
					saveData_ShopDailyGiftCsv(proto.DATA.ShopDailyGift);
					saveData_ShopTypeCsv(proto.DATA.ShopType);
					saveData_ShopPayCsv(proto.DATA.ShopPay);
					saveData_SystemOpenCsv(proto.DATA.SystemOpen);
					saveData_LevelEffectCsv(proto.DATA.LevelEffect);
					saveData_GachaItemCsv(proto.DATA.GachaItem);
					saveData_GachaDetailCsv(proto.DATA.GachaDetail);
					saveData_GachaStageCsv(proto.DATA.GachaStage);
					saveData_ActivityCsv(proto.DATA.Activity);
					saveData_ActivitySignCsv(proto.DATA.ActivitySignIn);
				}
				if (success != null)
				{
					success();
				}
			}
			else if (!fromLogin)
			{
				Debug.LogError("Response error: " + errorOrText);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
			}
		}, getVersion_ShopCsv(), getVersion_ShopMallCsv(), getVersion_ShopDailyGiftCsv(), getVersion_ShopTypeCsv(), getVersion_SystemOpenCsv(), getVersion_LevelEffectCsv(), getVersion_GachaItemCsv(), getVersion_GachaDetailCsv(), getVersion_GachaStageCsv(), getVersion_ActivityCsv(), getVersion_ShopPayCsv(), getVersion_ActivitySignCsv());
	}

	private static int getVersion_ShopCsv()
	{
		int result = 0;
		List<CSV_Version_shop> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_Version_shop>();
		if (list != null && list.Count > 0)
		{
			result = list.get_Item(0).version;
		}
		return result;
	}

	private static void saveData_ShopCsv(Proto_getServerCsvData_shop shopData)
	{
		if (shopData != null)
		{
			CSV_Version_shop cSV_Version_shop = new CSV_Version_shop();
			cSV_Version_shop.version = shopData.version;
			Singleton<PlayerDataCacheManager>.Get().Save(cSV_Version_shop);
			if (shopData.gameData != null && shopData.gameData.Length != 0)
			{
				Singleton<PlayerDataCacheManager>.Get().DeleteAll<CSV_shop>();
				List<CSV_shop> list = new List<CSV_shop>();
				for (int i = 0; i < shopData.gameData.Length; i++)
				{
					Proto_getServerCsvData_shopData proto_getServerCsvData_shopData = shopData.gameData[i];
					if (proto_getServerCsvData_shopData != null)
					{
						CSV_shop cSV_shop = new CSV_shop();
						cSV_shop.id = proto_getServerCsvData_shopData.id;
						cSV_shop.shop_id = proto_getServerCsvData_shopData.shop_id;
						cSV_shop.SaveItemsToString(proto_getServerCsvData_shopData.items);
						cSV_shop.name = proto_getServerCsvData_shopData.name;
						cSV_shop.pay_item_id = proto_getServerCsvData_shopData.pay_item_id;
						cSV_shop.pay_value = proto_getServerCsvData_shopData.pay_value;
						cSV_shop.sale_value = proto_getServerCsvData_shopData.sale_value;
						cSV_shop.discount_info = proto_getServerCsvData_shopData.discount_info;
						cSV_shop.show_order = proto_getServerCsvData_shopData.show_order;
						cSV_shop.terms_type = proto_getServerCsvData_shopData.terms_type;
						cSV_shop.terms_value = proto_getServerCsvData_shopData.terms_value;
						cSV_shop.terms_count = proto_getServerCsvData_shopData.terms_count;
						cSV_shop.limitInt = proto_getServerCsvData_shopData.limit;
						cSV_shop.sell_start_at = proto_getServerCsvData_shopData.sell_start_at;
						cSV_shop.sell_end_at = proto_getServerCsvData_shopData.sell_end_at;
						cSV_shop.sale_start_at = proto_getServerCsvData_shopData.sale_start_at;
						cSV_shop.sale_end_at = proto_getServerCsvData_shopData.sale_end_at;
						cSV_shop.gift_type = proto_getServerCsvData_shopData.gift_type;
						cSV_shop.benefit = proto_getServerCsvData_shopData.benefit;
						cSV_shop.characterId = proto_getServerCsvData_shopData.characterId;
						cSV_shop.is_pay = proto_getServerCsvData_shopData.is_pay;
						cSV_shop.link_id = proto_getServerCsvData_shopData.link_id;
						cSV_shop.type = proto_getServerCsvData_shopData.type;
						list.Add(cSV_shop);
					}
				}
				Singleton<PlayerDataCacheManager>.Get().Save(list);
			}
		}
		List<CSV_shop> list2 = Singleton<PlayerDataCacheManager>.Get().Load<CSV_shop>();
		_dictShop.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			CSV_shop cSV_shop2 = list2.get_Item(j);
			if (cSV_shop2 != null && !_dictShop.ContainsKey(cSV_shop2.id))
			{
				_dictShop.Add(cSV_shop2.id, cSV_shop2);
			}
		}
	}

	private static int getVersion_ShopMallCsv()
	{
		int result = 0;
		List<CSV_Version_shopMall> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_Version_shopMall>();
		if (list != null && list.Count > 0)
		{
			result = list.get_Item(0).version;
		}
		return result;
	}

	private static void saveData_ShopMallCsv(Proto_getServerCsvData_shopMall shopMallData)
	{
		if (shopMallData != null)
		{
			CSV_Version_shopMall cSV_Version_shopMall = new CSV_Version_shopMall();
			cSV_Version_shopMall.version = shopMallData.version;
			Singleton<PlayerDataCacheManager>.Get().Save(cSV_Version_shopMall);
			if (shopMallData.gameData != null && shopMallData.gameData.Length != 0)
			{
				Singleton<PlayerDataCacheManager>.Get().DeleteAll<CSV_shopMall>();
				List<CSV_shopMall> list = new List<CSV_shopMall>();
				for (int i = 0; i < shopMallData.gameData.Length; i++)
				{
					Proto_getServerCsvData_shopMallData proto_getServerCsvData_shopMallData = shopMallData.gameData[i];
					if (proto_getServerCsvData_shopMallData != null)
					{
						CSV_shopMall cSV_shopMall = new CSV_shopMall();
						cSV_shopMall.id = proto_getServerCsvData_shopMallData.id;
						cSV_shopMall.shop_id = proto_getServerCsvData_shopMallData.shop_id;
						cSV_shopMall.SaveItemsToString(proto_getServerCsvData_shopMallData.items);
						cSV_shopMall.name = proto_getServerCsvData_shopMallData.name;
						cSV_shopMall.icon = proto_getServerCsvData_shopMallData.icon;
						cSV_shopMall.show_order = proto_getServerCsvData_shopMallData.show_order;
						cSV_shopMall.saleInt = proto_getServerCsvData_shopMallData.sale;
						cSV_shopMall.type = proto_getServerCsvData_shopMallData.type;
						cSV_shopMall.pay_item_id = proto_getServerCsvData_shopMallData.pay_item_id;
						cSV_shopMall.pay_value = proto_getServerCsvData_shopMallData.pay_value;
						cSV_shopMall.terms_type = proto_getServerCsvData_shopMallData.terms_type;
						cSV_shopMall.terms_count = proto_getServerCsvData_shopMallData.terms_count;
						cSV_shopMall.sale_value = proto_getServerCsvData_shopMallData.sale_value;
						cSV_shopMall.discount_info = proto_getServerCsvData_shopMallData.discount_info;
						cSV_shopMall.limitInt = proto_getServerCsvData_shopMallData.limit;
						cSV_shopMall.sell_start_at = proto_getServerCsvData_shopMallData.sell_start_at;
						cSV_shopMall.sell_end_at = proto_getServerCsvData_shopMallData.sell_end_at;
						cSV_shopMall.sale_start_at = proto_getServerCsvData_shopMallData.sale_start_at;
						cSV_shopMall.sale_end_at = proto_getServerCsvData_shopMallData.sale_end_at;
						cSV_shopMall.link_id = proto_getServerCsvData_shopMallData.link_id;
						list.Add(cSV_shopMall);
					}
				}
				Singleton<PlayerDataCacheManager>.Get().Save(list);
			}
		}
		List<CSV_shopMall> list2 = Singleton<PlayerDataCacheManager>.Get().Load<CSV_shopMall>();
		_dictShopMall.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			CSV_shopMall cSV_shopMall2 = list2.get_Item(j);
			if (cSV_shopMall2 != null && !_dictShopMall.ContainsKey(cSV_shopMall2.id))
			{
				_dictShopMall.Add(cSV_shopMall2.id, cSV_shopMall2);
			}
		}
	}

	private static int getVersion_ShopDailyGiftCsv()
	{
		int result = 0;
		List<CSV_Version_shopDailyGift> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_Version_shopDailyGift>();
		if (list != null && list.Count > 0)
		{
			result = list.get_Item(0).version;
		}
		return result;
	}

	private static void saveData_ShopDailyGiftCsv(Proto_getServerCsvData_shopDailyGift shopGiftData)
	{
		if (shopGiftData != null)
		{
			CSV_Version_shopDailyGift cSV_Version_shopDailyGift = new CSV_Version_shopDailyGift();
			cSV_Version_shopDailyGift.version = shopGiftData.version;
			Singleton<PlayerDataCacheManager>.Get().Save(cSV_Version_shopDailyGift);
			if (shopGiftData.gameData != null && shopGiftData.gameData.Length != 0)
			{
				Singleton<PlayerDataCacheManager>.Get().DeleteAll<CSV_shopDailyGift>();
				List<CSV_shopDailyGift> list = new List<CSV_shopDailyGift>();
				for (int i = 0; i < shopGiftData.gameData.Length; i++)
				{
					Proto_getServerCsvData_shopDailyGiftData proto_getServerCsvData_shopDailyGiftData = shopGiftData.gameData[i];
					if (proto_getServerCsvData_shopDailyGiftData != null)
					{
						CSV_shopDailyGift cSV_shopDailyGift = new CSV_shopDailyGift();
						cSV_shopDailyGift.id = proto_getServerCsvData_shopDailyGiftData.id;
						cSV_shopDailyGift.days = proto_getServerCsvData_shopDailyGiftData.days;
						cSV_shopDailyGift.SaveItemsToString(proto_getServerCsvData_shopDailyGiftData.add_items);
						cSV_shopDailyGift.mail_single_id = proto_getServerCsvData_shopDailyGiftData.mail_single_id;
						cSV_shopDailyGift.mail_multiple_id = proto_getServerCsvData_shopDailyGiftData.mail_multiple_id;
						list.Add(cSV_shopDailyGift);
					}
				}
				Singleton<PlayerDataCacheManager>.Get().Save(list);
			}
		}
		List<CSV_shopDailyGift> list2 = Singleton<PlayerDataCacheManager>.Get().Load<CSV_shopDailyGift>();
		_dictShopDailyGift.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			CSV_shopDailyGift cSV_shopDailyGift2 = list2.get_Item(j);
			if (cSV_shopDailyGift2 != null && !_dictShopDailyGift.ContainsKey(cSV_shopDailyGift2.id))
			{
				_dictShopDailyGift.Add(cSV_shopDailyGift2.id, cSV_shopDailyGift2);
			}
		}
	}

	private static int getVersion_ShopTypeCsv()
	{
		int result = 0;
		List<CSV_Version_shopType> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_Version_shopType>();
		if (list != null && list.Count > 0)
		{
			result = list.get_Item(0).version;
		}
		return result;
	}

	private static void saveData_ShopTypeCsv(Proto_getServerCsvData_shopType shopTypeData)
	{
		if (shopTypeData != null)
		{
			CSV_Version_shopType cSV_Version_shopType = new CSV_Version_shopType();
			cSV_Version_shopType.version = shopTypeData.version;
			Singleton<PlayerDataCacheManager>.Get().Save(cSV_Version_shopType);
			if (shopTypeData.gameData != null && shopTypeData.gameData.Length != 0)
			{
				Singleton<PlayerDataCacheManager>.Get().DeleteAll<CSV_shopType>();
				List<CSV_shopType> list = new List<CSV_shopType>();
				for (int i = 0; i < shopTypeData.gameData.Length; i++)
				{
					Proto_getServerCsvData_shopTypeData proto_getServerCsvData_shopTypeData = shopTypeData.gameData[i];
					if (proto_getServerCsvData_shopTypeData != null)
					{
						CSV_shopType cSV_shopType = new CSV_shopType();
						cSV_shopType.id = proto_getServerCsvData_shopTypeData.id;
						cSV_shopType.name = proto_getServerCsvData_shopTypeData.name;
						cSV_shopType.icon = proto_getServerCsvData_shopTypeData.icon;
						cSV_shopType.shop_prior = proto_getServerCsvData_shopTypeData.shop_prior;
						cSV_shopType.shop_type = proto_getServerCsvData_shopTypeData.shop_type;
						cSV_shopType.title_bg = proto_getServerCsvData_shopTypeData.title_bg;
						cSV_shopType.title = proto_getServerCsvData_shopTypeData.title;
						list.Add(cSV_shopType);
					}
				}
				Singleton<PlayerDataCacheManager>.Get().Save(list);
			}
		}
		List<CSV_shopType> list2 = Singleton<PlayerDataCacheManager>.Get().Load<CSV_shopType>();
		_dictShopType.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			CSV_shopType cSV_shopType2 = list2.get_Item(j);
			if (cSV_shopType2 != null && !_dictShopType.ContainsKey(cSV_shopType2.id))
			{
				_dictShopType.Add(cSV_shopType2.id, cSV_shopType2);
			}
		}
	}

	private static int getVersion_ShopPayCsv()
	{
		int result = 0;
		List<CSV_Version_shopPay> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_Version_shopPay>();
		if (list != null && list.Count > 0)
		{
			result = list.get_Item(0).version;
		}
		return result;
	}

	private static int getVersion_ActivitySignCsv()
	{
		int result = 0;
		List<CSV_Version_activitySign> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_Version_activitySign>();
		if (list != null && list.Count > 0)
		{
			result = list.get_Item(0).version;
		}
		return result;
	}

	private static void saveData_ShopPayCsv(Proto_getServerCsvData_shopPay shopPayData)
	{
		if (shopPayData != null)
		{
			CSV_Version_shopPay cSV_Version_shopPay = new CSV_Version_shopPay();
			cSV_Version_shopPay.version = shopPayData.version;
			Singleton<PlayerDataCacheManager>.Get().Save(cSV_Version_shopPay);
			if (shopPayData.gameData != null && shopPayData.gameData.Length != 0)
			{
				Singleton<PlayerDataCacheManager>.Get().DeleteAll<CSV_shopPay>();
				List<CSV_shopPay> list = new List<CSV_shopPay>();
				for (int i = 0; i < shopPayData.gameData.Length; i++)
				{
					Proto_getServerCsvData_shopPayData proto_getServerCsvData_shopPayData = shopPayData.gameData[i];
					if (proto_getServerCsvData_shopPayData != null)
					{
						CSV_shopPay cSV_shopPay = new CSV_shopPay();
						cSV_shopPay.id = proto_getServerCsvData_shopPayData.id;
						cSV_shopPay.shop_id = proto_getServerCsvData_shopPayData.shop_id;
						cSV_shopPay.type = proto_getServerCsvData_shopPayData.type;
						cSV_shopPay.product_key = proto_getServerCsvData_shopPayData.product_key;
						cSV_shopPay.product_name = proto_getServerCsvData_shopPayData.product_name;
						cSV_shopPay.icon = proto_getServerCsvData_shopPayData.icon;
						cSV_shopPay.amount_cny = proto_getServerCsvData_shopPayData.amount_cny;
						cSV_shopPay.amount_usd = proto_getServerCsvData_shopPayData.amount_usd;
						cSV_shopPay.amount_mop = proto_getServerCsvData_shopPayData.amount_mop;
						cSV_shopPay.amount_hkd = proto_getServerCsvData_shopPayData.amount_hkd;
						cSV_shopPay.amount_twd = proto_getServerCsvData_shopPayData.amount_twd;
						cSV_shopPay.item_id = proto_getServerCsvData_shopPayData.item_id;
						cSV_shopPay.item_num = proto_getServerCsvData_shopPayData.item_num;
						cSV_shopPay.double_num = proto_getServerCsvData_shopPayData.double_num;
						cSV_shopPay.more_num = proto_getServerCsvData_shopPayData.more_num;
						list.Add(cSV_shopPay);
					}
				}
				Singleton<PlayerDataCacheManager>.Get().Save(list);
			}
		}
		List<CSV_shopPay> list2 = Singleton<PlayerDataCacheManager>.Get().Load<CSV_shopPay>();
		_dictShopPay.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			CSV_shopPay cSV_shopPay2 = list2.get_Item(j);
			if (cSV_shopPay2 != null && !_dictShopPay.ContainsKey(cSV_shopPay2.id))
			{
				_dictShopPay.Add(cSV_shopPay2.id, cSV_shopPay2);
			}
		}
	}

	private static int getVersion_SystemOpenCsv()
	{
		int result = 0;
		List<CSV_Version_systemOpen> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_Version_systemOpen>();
		if (list != null && list.Count > 0)
		{
			result = list.get_Item(0).version;
		}
		return result;
	}

	private static void saveData_SystemOpenCsv(Proto_getServerCsvData_systemOpen systemOpenData)
	{
		if (systemOpenData != null)
		{
			CSV_Version_systemOpen cSV_Version_systemOpen = new CSV_Version_systemOpen();
			cSV_Version_systemOpen.version = systemOpenData.version;
			Singleton<PlayerDataCacheManager>.Get().Save(cSV_Version_systemOpen);
			if (systemOpenData.gameData != null && systemOpenData.gameData.Length != 0)
			{
				Singleton<PlayerDataCacheManager>.Get().DeleteAll<CSV_systemOpen>();
				List<CSV_systemOpen> list = new List<CSV_systemOpen>();
				for (int i = 0; i < systemOpenData.gameData.Length; i++)
				{
					Proto_getServerCsvData_systemOpenData proto_getServerCsvData_systemOpenData = systemOpenData.gameData[i];
					if (proto_getServerCsvData_systemOpenData != null)
					{
						CSV_systemOpen cSV_systemOpen = new CSV_systemOpen();
						cSV_systemOpen.id = proto_getServerCsvData_systemOpenData.id;
						cSV_systemOpen.system = proto_getServerCsvData_systemOpenData.system;
						cSV_systemOpen.desc = proto_getServerCsvData_systemOpenData.desc;
						cSV_systemOpen.type = proto_getServerCsvData_systemOpenData.type;
						cSV_systemOpen.param = proto_getServerCsvData_systemOpenData.param;
						cSV_systemOpen.close_notify = proto_getServerCsvData_systemOpenData.close_notify;
						cSV_systemOpen.close_brief = proto_getServerCsvData_systemOpenData.close_brief;
						cSV_systemOpen.icon = proto_getServerCsvData_systemOpenData.icon;
						cSV_systemOpen.title = proto_getServerCsvData_systemOpenData.title;
						cSV_systemOpen.desc2 = proto_getServerCsvData_systemOpenData.desc2;
						cSV_systemOpen.goto_string = proto_getServerCsvData_systemOpenData.goto_string;
						cSV_systemOpen.only_show_at_ui = proto_getServerCsvData_systemOpenData.only_show_at_ui;
						list.Add(cSV_systemOpen);
					}
				}
				Singleton<PlayerDataCacheManager>.Get().Save(list);
			}
		}
		List<CSV_systemOpen> list2 = Singleton<PlayerDataCacheManager>.Get().Load<CSV_systemOpen>();
		_dictSystemOpen.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			CSV_systemOpen cSV_systemOpen2 = list2.get_Item(j);
			if (cSV_systemOpen2 != null && !_dictSystemOpen.ContainsKey(cSV_systemOpen2.id))
			{
				_dictSystemOpen.Add(cSV_systemOpen2.id, cSV_systemOpen2);
			}
		}
	}

	private static int getVersion_LevelEffectCsv()
	{
		int result = 0;
		List<CSV_Version_dungeonGain> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_Version_dungeonGain>();
		if (list != null && list.Count > 0)
		{
			result = list.get_Item(0).version;
		}
		return result;
	}

	private static void saveData_LevelEffectCsv(Proto_getServerCsvData_levelEffect LevelEffect)
	{
		if (LevelEffect != null)
		{
			CSV_Version_dungeonGain cSV_Version_dungeonGain = new CSV_Version_dungeonGain();
			cSV_Version_dungeonGain.version = LevelEffect.version;
			Singleton<PlayerDataCacheManager>.Get().Save(cSV_Version_dungeonGain);
			if (LevelEffect.gameData != null && LevelEffect.gameData.Length != 0)
			{
				Singleton<PlayerDataCacheManager>.Get().DeleteAll<CSV_DungeonGain>();
				List<CSV_DungeonGain> list = new List<CSV_DungeonGain>();
				for (int i = 0; i < LevelEffect.gameData.Length; i++)
				{
					Proto_getServerCsvData_levelEffectData proto_getServerCsvData_levelEffectData = LevelEffect.gameData[i];
					if (proto_getServerCsvData_levelEffectData != null)
					{
						CSV_DungeonGain cSV_DungeonGain = new CSV_DungeonGain();
						cSV_DungeonGain.ID = proto_getServerCsvData_levelEffectData.id;
						cSV_DungeonGain.levelId = proto_getServerCsvData_levelEffectData.level_id;
						cSV_DungeonGain.strikeType = proto_getServerCsvData_levelEffectData.effect_type;
						cSV_DungeonGain.strikeId = proto_getServerCsvData_levelEffectData.effect_extra_id;
						cSV_DungeonGain.gainType = proto_getServerCsvData_levelEffectData.effect_result;
						cSV_DungeonGain.priorty = proto_getServerCsvData_levelEffectData.priority;
						cSV_DungeonGain.rewardId = proto_getServerCsvData_levelEffectData.reward_id1;
						cSV_DungeonGain.costDecrease = proto_getServerCsvData_levelEffectData.use_change;
						cSV_DungeonGain.rewardShow = proto_getServerCsvData_levelEffectData.reward_show;
						cSV_DungeonGain.attrIncrease = proto_getServerCsvData_levelEffectData.attribute_change;
						cSV_DungeonGain.startDate = proto_getServerCsvData_levelEffectData.start_date;
						cSV_DungeonGain.endDate = proto_getServerCsvData_levelEffectData.end_date;
						cSV_DungeonGain.startTime = proto_getServerCsvData_levelEffectData.daily_start_date1;
						cSV_DungeonGain.endTime = proto_getServerCsvData_levelEffectData.daily_end_date1;
						list.Add(cSV_DungeonGain);
					}
				}
				Singleton<PlayerDataCacheManager>.Get().Save(list);
			}
		}
		List<CSV_DungeonGain> list2 = Singleton<PlayerDataCacheManager>.Get().Load<CSV_DungeonGain>();
		_dictGain.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			CSV_DungeonGain cSV_DungeonGain2 = list2.get_Item(j);
			if (cSV_DungeonGain2 != null && !_dictGain.ContainsKey(cSV_DungeonGain2.ID))
			{
				_dictGain.Add(cSV_DungeonGain2.ID, cSV_DungeonGain2);
			}
		}
		_dictLevelDungeonGain.Clear();
		foreach (KeyValuePair<int, CSV_DungeonGain> item in _dictGain)
		{
			if (item.Value == null)
			{
				continue;
			}
			if (_dictLevelDungeonGain.ContainsKey(item.Value.levelId))
			{
				bool flag = true;
				for (int k = 0; k < _dictLevelDungeonGain.get_Item(item.Value.levelId).Count; k++)
				{
					if (item.Value.priorty < _dictLevelDungeonGain.get_Item(item.Value.levelId).get_Item(k).priorty)
					{
						_dictLevelDungeonGain.get_Item(item.Value.levelId).Insert(k, item.Value);
						flag = false;
						break;
					}
				}
				if (flag)
				{
					_dictLevelDungeonGain.get_Item(item.Value.levelId).Add(item.Value);
				}
			}
			else
			{
				List<CSV_DungeonGain> value = new List<CSV_DungeonGain> { item.Value };
				_dictLevelDungeonGain.Add(item.Value.levelId, value);
			}
		}
	}

	private static int getVersion_GachaItemCsv()
	{
		int result = 0;
		List<CSV_Version_gachaItem> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_Version_gachaItem>();
		if (list != null && list.Count > 0)
		{
			result = list.get_Item(0).version;
		}
		return result;
	}

	private static void saveData_GachaItemCsv(Proto_getServerCsvData_gachaItem gachaItemData)
	{
		if (gachaItemData != null)
		{
			CSV_Version_gachaItem cSV_Version_gachaItem = new CSV_Version_gachaItem();
			cSV_Version_gachaItem.version = gachaItemData.version;
			Singleton<PlayerDataCacheManager>.Get().Save(cSV_Version_gachaItem);
			if (gachaItemData.gameData != null && gachaItemData.gameData.Length != 0)
			{
				Singleton<PlayerDataCacheManager>.Get().DeleteAll<CSV_GachaItemPack>();
				List<CSV_GachaItemPack> list = new List<CSV_GachaItemPack>();
				CSV_GachaItemPack cSV_GachaItemPack = new CSV_GachaItemPack();
				for (int i = 0; i < gachaItemData.gameData.Length; i++)
				{
					Proto_getServerCsvData_gachaItemData proto_getServerCsvData_gachaItemData = gachaItemData.gameData[i];
					if (proto_getServerCsvData_gachaItemData == null)
					{
						continue;
					}
					GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(proto_getServerCsvData_gachaItemData.itemid);
					if (data != null)
					{
						int num = 1;
						if (data.itemType == 14 || data.itemType == 33)
						{
							GameData_ItemEffect data2 = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(data.ID);
							num = ((data2 == null) ? data.rare : Convert.ToInt32(data2.ext));
						}
						else
						{
							num = data.rare;
						}
						string pack = new CSV_GachaItem
						{
							ID = proto_getServerCsvData_gachaItemData.id,
							poolId = proto_getServerCsvData_gachaItemData.poolid,
							itemId = proto_getServerCsvData_gachaItemData.itemid,
							itemNum = proto_getServerCsvData_gachaItemData.itemnum,
							itemStar = proto_getServerCsvData_gachaItemData.itemstar,
							itemLevel = proto_getServerCsvData_gachaItemData.itemlevel,
							itemType = data.itemType,
							gachaType = data.itemGachaType,
							itemRare = num,
							rate = proto_getServerCsvData_gachaItemData.rate
						}.ToPack();
						if (!cSV_GachaItemPack.Add(pack))
						{
							list.Add(cSV_GachaItemPack);
							cSV_GachaItemPack = new CSV_GachaItemPack();
							cSV_GachaItemPack.Add(pack);
						}
					}
				}
				list.Add(cSV_GachaItemPack);
				Singleton<PlayerDataCacheManager>.Get().Save(list);
			}
		}
		List<CSV_GachaItemPack> list2 = Singleton<PlayerDataCacheManager>.Get().Load<CSV_GachaItemPack>();
		if (list2 == null)
		{
			return;
		}
		_dictGachaItem.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			if (list2.get_Item(j) == null)
			{
				continue;
			}
			foreach (string item in list2.get_Item(j))
			{
				if (!string.IsNullOrEmpty(item))
				{
					CSV_GachaItem cSV_GachaItem = new CSV_GachaItem();
					cSV_GachaItem.UnPack(item);
					if (!_dictGachaItem.ContainsKey(cSV_GachaItem.ID))
					{
						_dictGachaItem.Add(cSV_GachaItem.ID, cSV_GachaItem);
					}
				}
			}
		}
	}

	private static int getVersion_GachaDetailCsv()
	{
		int result = 0;
		List<CSV_Version_gachaDetail> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_Version_gachaDetail>();
		if (list != null && list.Count > 0)
		{
			result = list.get_Item(0).version;
		}
		return result;
	}

	private static void saveData_GachaDetailCsv(Proto_getServerCsvData_gachaDetail gachaDetailData)
	{
		if (gachaDetailData != null)
		{
			CSV_Version_gachaDetail cSV_Version_gachaDetail = new CSV_Version_gachaDetail();
			cSV_Version_gachaDetail.version = gachaDetailData.version;
			Singleton<PlayerDataCacheManager>.Get().Save(cSV_Version_gachaDetail);
			if (gachaDetailData.gameData != null && gachaDetailData.gameData.Length != 0)
			{
				Singleton<PlayerDataCacheManager>.Get().DeleteAll<CSV_GachaDetail>();
				List<CSV_GachaDetail> list = new List<CSV_GachaDetail>();
				for (int i = 0; i < gachaDetailData.gameData.Length; i++)
				{
					Proto_getServerCsvData_gachaDetailData proto_getServerCsvData_gachaDetailData = gachaDetailData.gameData[i];
					if (proto_getServerCsvData_gachaDetailData != null)
					{
						CSV_GachaDetail cSV_GachaDetail = new CSV_GachaDetail();
						cSV_GachaDetail.ID = proto_getServerCsvData_gachaDetailData.id;
						cSV_GachaDetail.detailId = proto_getServerCsvData_gachaDetailData.detail_id;
						cSV_GachaDetail.entryOrder = proto_getServerCsvData_gachaDetailData.order;
						cSV_GachaDetail.type = proto_getServerCsvData_gachaDetailData.type;
						cSV_GachaDetail.title = proto_getServerCsvData_gachaDetailData.title;
						cSV_GachaDetail.content = proto_getServerCsvData_gachaDetailData.content;
						list.Add(cSV_GachaDetail);
					}
				}
				Singleton<PlayerDataCacheManager>.Get().Save(list);
			}
		}
		List<CSV_GachaDetail> list2 = Singleton<PlayerDataCacheManager>.Get().Load<CSV_GachaDetail>();
		if (list2 == null)
		{
			return;
		}
		_dictGachaDetail.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			CSV_GachaDetail cSV_GachaDetail2 = list2.get_Item(j);
			if (cSV_GachaDetail2 == null)
			{
				continue;
			}
			if (_dictGachaDetail.ContainsKey(cSV_GachaDetail2.detailId))
			{
				bool flag = true;
				for (int k = 0; k < _dictGachaDetail.get_Item(cSV_GachaDetail2.detailId).Count; k++)
				{
					if (cSV_GachaDetail2.entryOrder < _dictGachaDetail.get_Item(cSV_GachaDetail2.detailId).get_Item(k).entryOrder)
					{
						_dictGachaDetail.get_Item(cSV_GachaDetail2.detailId).Insert(k, cSV_GachaDetail2);
						flag = false;
						break;
					}
				}
				if (flag)
				{
					_dictGachaDetail.get_Item(cSV_GachaDetail2.detailId).Add(cSV_GachaDetail2);
				}
			}
			else
			{
				List<CSV_GachaDetail> value = new List<CSV_GachaDetail> { cSV_GachaDetail2 };
				_dictGachaDetail.Add(cSV_GachaDetail2.detailId, value);
			}
		}
	}

	private static int getVersion_GachaStageCsv()
	{
		int result = 0;
		List<CSV_Version_gachaStage> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_Version_gachaStage>();
		if (list != null && list.Count > 0)
		{
			result = list.get_Item(0).version;
		}
		return result;
	}

	private static int getVersion_ActivityCsv()
	{
		int result = 0;
		List<CSV_Version_activity> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_Version_activity>();
		if (list != null && list.Count > 0)
		{
			result = list.get_Item(0).version;
		}
		return result;
	}

	private static void saveData_GachaStageCsv(Proto_getServerCsvData_gachaStage gachaStageData)
	{
		if (gachaStageData != null)
		{
			CSV_Version_gachaStage cSV_Version_gachaStage = new CSV_Version_gachaStage();
			cSV_Version_gachaStage.version = gachaStageData.version;
			Singleton<PlayerDataCacheManager>.Get().Save(cSV_Version_gachaStage);
			if (gachaStageData.gameData != null && gachaStageData.gameData.Length != 0)
			{
				Singleton<PlayerDataCacheManager>.Get().DeleteAll<CSV_GachaStage>();
				List<CSV_GachaStage> list = new List<CSV_GachaStage>();
				for (int i = 0; i < gachaStageData.gameData.Length; i++)
				{
					Proto_getServerCsvData_gachaStageData proto_getServerCsvData_gachaStageData = gachaStageData.gameData[i];
					if (proto_getServerCsvData_gachaStageData != null)
					{
						CSV_GachaStage cSV_GachaStage = new CSV_GachaStage();
						cSV_GachaStage.ID = proto_getServerCsvData_gachaStageData.id;
						cSV_GachaStage.name = proto_getServerCsvData_gachaStageData.name;
						cSV_GachaStage.desc = proto_getServerCsvData_gachaStageData.desc;
						cSV_GachaStage.groupId = proto_getServerCsvData_gachaStageData.biggachapoolid;
						cSV_GachaStage.stageId = proto_getServerCsvData_gachaStageData.stageid;
						cSV_GachaStage.poolId = proto_getServerCsvData_gachaStageData.gachapoolid;
						cSV_GachaStage.count = proto_getServerCsvData_gachaStageData.count;
						list.Add(cSV_GachaStage);
					}
				}
				Singleton<PlayerDataCacheManager>.Get().Save(list);
			}
		}
		List<CSV_GachaStage> list2 = Singleton<PlayerDataCacheManager>.Get().Load<CSV_GachaStage>();
		if (list2 == null)
		{
			return;
		}
		_dictGachaStage.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			CSV_GachaStage cSV_GachaStage2 = list2.get_Item(j);
			if (cSV_GachaStage2 == null)
			{
				continue;
			}
			if (_dictGachaStage.ContainsKey(cSV_GachaStage2.groupId))
			{
				bool flag = true;
				for (int k = 0; k < _dictGachaStage.get_Item(cSV_GachaStage2.groupId).Count; k++)
				{
					if (cSV_GachaStage2.stageId < _dictGachaStage.get_Item(cSV_GachaStage2.groupId).get_Item(k).stageId)
					{
						_dictGachaStage.get_Item(cSV_GachaStage2.groupId).Insert(k, cSV_GachaStage2);
						flag = false;
						break;
					}
				}
				if (flag)
				{
					_dictGachaStage.get_Item(cSV_GachaStage2.groupId).Add(cSV_GachaStage2);
				}
			}
			else
			{
				List<CSV_GachaStage> value = new List<CSV_GachaStage> { cSV_GachaStage2 };
				_dictGachaStage.Add(cSV_GachaStage2.groupId, value);
			}
		}
	}

	private static void saveData_ActivityCsv(Proto_getServerCsvData_activity activityData)
	{
		if (activityData != null && activityData.gameData != null && activityData.gameData.Length != 0)
		{
			List<CSV_Activity> list = new List<CSV_Activity>();
			for (int i = 0; i < activityData.gameData.Length; i++)
			{
				Proto_getServerCsvData_activityData proto_getServerCsvData_activityData = activityData.gameData[i];
				if (proto_getServerCsvData_activityData != null)
				{
					CSV_Activity cSV_Activity = new CSV_Activity();
					cSV_Activity.ID = proto_getServerCsvData_activityData.id;
					cSV_Activity.type = proto_getServerCsvData_activityData.type;
					cSV_Activity.expiration = proto_getServerCsvData_activityData.expiration;
					cSV_Activity.start_date = proto_getServerCsvData_activityData.start_date;
					cSV_Activity.end_date = proto_getServerCsvData_activityData.end_date;
					cSV_Activity.systemopen = proto_getServerCsvData_activityData.systemopen;
					cSV_Activity.open_condition = proto_getServerCsvData_activityData.open_condition;
					cSV_Activity.close_condition = proto_getServerCsvData_activityData.close_condition;
					cSV_Activity.sort = proto_getServerCsvData_activityData.sort;
					list.Add(cSV_Activity);
				}
			}
			Singleton<PlayerDataCacheManager>.Get().Save(list);
			CSV_Version_activity cSV_Version_activity = new CSV_Version_activity();
			cSV_Version_activity.version = activityData.version;
			Singleton<PlayerDataCacheManager>.Get().Save(cSV_Version_activity);
		}
		List<CSV_Activity> list2 = Singleton<PlayerDataCacheManager>.Get().Load<CSV_Activity>();
		if (list2 == null)
		{
			return;
		}
		_dictActivity.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			CSV_Activity cSV_Activity2 = list2.get_Item(j);
			if (cSV_Activity2 != null)
			{
				_dictActivity.set_Item(cSV_Activity2.ID, cSV_Activity2);
			}
		}
	}

	private static void saveData_ActivitySignCsv(Proto_getServerCsvData_activitySign activitySignData)
	{
		if (activitySignData != null && activitySignData.gameData != null && activitySignData.gameData.Length != 0)
		{
			List<CSV_ActivitySignIn> list = new List<CSV_ActivitySignIn>();
			for (int i = 0; i < activitySignData.gameData.Length; i++)
			{
				Proto_getServerCsvData_activitySignData proto_getServerCsvData_activitySignData = activitySignData.gameData[i];
				if (proto_getServerCsvData_activitySignData != null)
				{
					CSV_ActivitySignIn cSV_ActivitySignIn = new CSV_ActivitySignIn();
					cSV_ActivitySignIn.ID = proto_getServerCsvData_activitySignData.id;
					cSV_ActivitySignIn.activity_id = proto_getServerCsvData_activitySignData.activity_id;
					cSV_ActivitySignIn.count = proto_getServerCsvData_activitySignData.count;
					cSV_ActivitySignIn.SaveItemsToString(proto_getServerCsvData_activitySignData.items);
					list.Add(cSV_ActivitySignIn);
				}
			}
			Singleton<PlayerDataCacheManager>.Get().Save(list);
			CSV_Version_activity cSV_Version_activity = new CSV_Version_activity();
			cSV_Version_activity.version = activitySignData.version;
			Singleton<PlayerDataCacheManager>.Get().Save(cSV_Version_activity);
		}
		List<CSV_ActivitySignIn> list2 = Singleton<PlayerDataCacheManager>.Get().Load<CSV_ActivitySignIn>();
		if (list2 == null)
		{
			return;
		}
		_dictActivitySignIn.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			CSV_ActivitySignIn cSV_ActivitySignIn2 = list2.get_Item(j);
			if (cSV_ActivitySignIn2 != null)
			{
				_dictActivitySignIn.set_Item(cSV_ActivitySignIn2.ID, cSV_ActivitySignIn2);
			}
		}
	}
}
