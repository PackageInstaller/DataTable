using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.UI;

public static class GameDoPay
{
	public enum PDSDKGoodType
	{
		Normal,
		FirstCharge,
		Activity,
		AnyCharge,
		IosSubscribe
	}

	public struct PDSDKGood
	{
		public string m_ID;

		public string m_registerID;

		public string m_name;

		public double m_price;

		public double m_showprice;

		public PDSDKGoodType m_type;

		public string m_desc;

		public string m_voucherItemID;
	}

	private static bool IsProcessOrder = false;

	public static List<PDSDKGood> m_pdsdkGoods = new List<PDSDKGood>();

	public static string m_curBuyingGoodsId = null;

	private static List<BagItem> m_getRwdBagItems = new List<BagItem>(12);

	public static void PDSDKRequestBuyGoods(string _1, int _1, string _1 = "")
	{
		if (_1 < 1)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoods number={_1} is less than 1.");
			return;
		}
		string registerId = GetGoodsRegisterIdByGoodsId(_1);
		if (registerId == null)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoods goodID={_1} can't find registerId.");
			return;
		}
		List<PDSDKGood> list = m_pdsdkGoods.FindAll((PDSDKGood pDSDKGood2) => pDSDKGood2.m_registerID == registerId);
		if (list.Count == 0)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoods failed to find goodid={_1}");
			return;
		}
		if (list.Count > 1)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoods more than 1 good with goodid={_1}");
			return;
		}
		PDSDKGood pDSDKGood = list.get_Item(0);
		m_curBuyingGoodsId = _1;
		Singleton<SDKProxy>.Instance.SetPayItemPrice(pDSDKGood.m_price);
		PDSDK.Instance.DoPay(pDSDKGood.m_name, _1, pDSDKGood.m_ID, pDSDKGood.m_registerID, pDSDKGood.m_price, _1, pDSDKGood.m_desc);
	}

	public static void PDSDKRequestRechargeTryVoucher(string _1, int _1)
	{
		string goodRegisterId = GetGoodsRegisterIdByGoodsId(_1);
		if (goodRegisterId == null || UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_Shop, 11))
		{
			return;
		}
		if (_1 < 1)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoodsTryVoucher number={_1} is less than 1.");
			return;
		}
		List<PDSDKGood> list = m_pdsdkGoods.FindAll((PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == goodRegisterId);
		if (list.Count == 0)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoodsTryVoucher failed to find goodid={_1}");
			return;
		}
		if (list.Count > 1)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoodsTryVoucher more than 1 good with goodid={_1}");
			return;
		}
		PDSDKGood good = list.get_Item(0);
		GiftStoreCollectionItemCustomParams giftStoreCollectionItemCustomParams = new GiftStoreCollectionItemCustomParams();
		giftStoreCollectionItemCustomParams.chargeId = _1;
		string param = JsonConvert.SerializeObject(giftStoreCollectionItemCustomParams);
		int num = VoucherSDKIDToItemID(good.m_voucherItemID);
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (num >= 0 && (double)playerContext.GamePlayer._0024JED() < good.m_price * 10.0)
		{
			num = -1;
		}
		if (num < 0)
		{
			m_curBuyingGoodsId = _1;
			Singleton<SDKProxy>.Instance.SetPayItemPrice(good.m_price);
			PDSDK.Instance.DoPay(good.m_name, _1, good.m_ID, good.m_registerID, good.m_price, param, good.m_desc);
			return;
		}
		VoucherMessageBoxUITask.StartUITask((int)good.m_price).ActionOnUseVoucherResult = (bool flag) =>
		{
			if (!flag)
			{
				m_curBuyingGoodsId = _1;
				Singleton<SDKProxy>.Instance.SetPayItemPrice(good.m_price);
				PDSDK.Instance.DoPay(good.m_name, _1, good.m_ID, good.m_registerID, good.m_price, param, good.m_desc);
			}
			else
			{
				VouchekRechargeNetTask vouchekRechargeNetTask = new VouchekRechargeNetTask(good, _1, param);
				vouchekRechargeNetTask.EventOnStop += (Task task) =>
				{
					OnVoucherAck((VouchekRechargeNetTask)task, param);
				};
				vouchekRechargeNetTask.Start();
			}
		};
	}

	public static List<PDSDKGood> PDSDKGetGoods()
	{
		return m_pdsdkGoods;
	}

	public static string GetGoodsRegisterIdByGoodsId(string _1)
	{
		int storeTypeId = GetStoreTypeId(_1);
		int realGoodsId = GetRealGoodsId(_1);
		switch (storeTypeId)
		{
		case 4:
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(realGoodsId);
			if (configDataGiftStoreItemInfo != null)
			{
				return configDataGiftStoreItemInfo.GoodsRegisterId;
			}
			break;
		}
		case 3:
		{
			ConfigDataRechargeStoreItemInfo configDataRechargeStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataRechargeStoreItemInfo(realGoodsId);
			if (configDataRechargeStoreItemInfo != null)
			{
				return configDataRechargeStoreItemInfo.GoodsRegisterId;
			}
			break;
		}
		}
		return null;
	}

	public static bool CheckGoods(string _1)
	{
		if (PDSDK.Instance != null && PDSDK.Instance.isInit && PDSDK.IsLogin)
		{
			string registerId = GetGoodsRegisterIdByGoodsId(_1);
			if (registerId == null)
			{
				return false;
			}
			return m_pdsdkGoods.FindIndex((PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == registerId) >= 0;
		}
		return true;
	}

	public static PDSDKGood GetGoodByGoodId(string _1)
	{
		if (PDSDK.Instance != null && PDSDK.Instance.isInit && PDSDK.IsLogin)
		{
			string registerId = GetGoodsRegisterIdByGoodsId(_1);
			if (registerId == null)
			{
				return default;
			}
			return m_pdsdkGoods.Find((PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == registerId);
		}
		return default;
	}

	public static void PDSDKRequestGoodsEX()
	{
		if (PDSDKGetGoods().Count < 1)
		{
			PDSDKRequestGoods();
		}
	}

	public static void PDSDKRequestGoods()
	{
		if (PDSDK.Instance != null && PDSDK.Instance.isInit && PDSDK.IsLogin)
		{
			PDSDK.Instance.m_eventOnGetProductsList = OnPDSDKReqGoodsAck;
			PDSDK.Instance.GetProductsList();
		}
		else
		{
			Debug.LogError("StoreUITask.PDSDKRequestGoods pdsdk is not ready yet.");
		}
	}

	public static string GetJsonValue(JsonData _1, string _1)
	{
		try
		{
			return _1[_1].ToString();
		}
		catch
		{
			return null;
		}
	}

	public static void OnPDSDKReqGoodsAck(bool _1)
	{
		PDSDK.Instance.m_eventOnGetProductsList = null;
		if (!_1)
		{
			return;
		}
		m_pdsdkGoods.Clear();
		try
		{
			if (PDSDK.goodlistjson == null)
			{
				return;
			}
			for (int i = 0; i < PDSDK.goodlistjson.Count; i++)
			{
				PDSDKGood item = default;
				try
				{
					item.m_ID = PDSDK.goodlistjson[i]["goods_id"].ToString();
					item.m_price = (item.m_showprice = double.Parse(PDSDK.goodlistjson[i]["goods_price"].ToString()));
					item.m_type = (PDSDKGoodType)int.Parse(PDSDK.goodlistjson[i]["type"].ToString());
					item.m_registerID = PDSDK.goodlistjson[i]["goods_register_id"].ToString();
					item.m_name = PDSDK.goodlistjson[i]["goods_name"].ToString();
					item.m_desc = PDSDK.goodlistjson[i]["goods_describe"].ToString();
					item.m_voucherItemID = PDSDK.goodlistjson[i]["voucher_id"].ToString();
				}
				catch (Exception ex)
				{
					Debug.LogError("OnPDSDKReqGoodsAck:" + ex.ToString());
				}
				finally
				{
					m_pdsdkGoods.Add(item);
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError($"StoreUITask.OnPDSDKReqGoodsAck exception = {ex2.Message}");
		}
	}

	public static int GetRealGoodsId(string _1)
	{
		string[] array = _1.Split('_');
		if (array.Length != 2)
		{
			return 0;
		}
		if (int.TryParse(array[1], out var result))
		{
			return result;
		}
		return 0;
	}

	public static int GetStoreTypeId(string _1)
	{
		string[] array = _1.Split('_');
		if (array.Length != 2)
		{
			return 0;
		}
		if (int.TryParse(array[0], out var result))
		{
			return result;
		}
		return 0;
	}

	public static int VoucherSDKIDToItemID(string _1)
	{
		foreach (KeyValuePair<int, ConfigDataVoucherInfo> item in ConfigDataLoader.Instance.GetAllConfigDataVoucherInfo())
		{
			if (item.Value.SDKID == _1)
			{
				return item.Key;
			}
		}
		return 1;
	}

	public static bool GiftStoreBuyReq(int _1, ConfigDataGiftStoreItemInfo _1, int _1, string _1 = "")
	{
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024uTD(_1.ID, out var _2);
		if (_2 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return false;
		}
		StoreUtil.GiftStoreBuyPreProcess(new GiftStoreBuyParam
		{
			goodsIdInStore = _1,
			giftStoreItem = _1,
			number = _1,
			param = _1
		}, (bool flag) =>
		{
			if (flag)
			{
				GiftStoreBuyReqInternal(_1, _1, _1, _1);
			}
		});
		return true;
	}

	private static bool GiftStoreBuyReqInternal(int _1, ConfigDataGiftStoreItemInfo _1, int _1, string _1 = "")
	{
		if (string.IsNullOrEmpty(_1))
		{
			_1 = JsonConvert.SerializeObject(new GiftStoreCollectionItemCustomParams
			{
				chargeId = _1.CommodityID
			});
		}
		SendGiftStoreBuyStoreItemReq(_1, _1, _1, _1);
		return true;
	}

	public static bool GiftStoreBuyReq(ConfigDataGiftStoreItemInfo _1, int _1, string _1 = "")
	{
		return GiftStoreBuyReq(_1.ID, _1, _1, _1);
	}

	public static bool HaveVoucher(ConfigDataGiftStoreItemInfo _1)
	{
		return false;
	}

	public static void SendGiftStoreBuyStoreItemReq(int _1, ConfigDataGiftStoreItemInfo _1, int _1, string _1 = "")
	{
		if (_1 < 1)
		{
			Debug.LogError($"StoreUITask.SendGiftStoreBuyStoreItemReq number={_1} is less than 1.");
			return;
		}
		PDSDKGood good = default;
		int num = -1;
		if (PDSDK.Instance != null && PDSDK.IsLogin)
		{
			List<PDSDKGood> list = m_pdsdkGoods.FindAll((PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == _1.GoodsRegisterId);
			if (list.Count == 0)
			{
				Debug.LogError($"StoreUITask.SendGiftStoreBuyStoreItemReq failed to find goodid={_1.ID}");
				return;
			}
			if (list.Count > 1)
			{
				Debug.LogError($"StoreUITask.SendGiftStoreBuyStoreItemReq more than 1 good with goodid={_1.ID}");
				return;
			}
			good = list.get_Item(0);
			num = VoucherSDKIDToItemID(good.m_voucherItemID);
			ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
			if (num >= 0 && (double)playerContext.GamePlayer._0024JED() < good.m_price * 10.0)
			{
				num = -1;
			}
		}
		if (num < 0)
		{
			SendGiftReq(_1, _1, _1);
			return;
		}
		VoucherMessageBoxUITask.StartUITask((int)good.m_price).ActionOnUseVoucherResult = (bool flag) =>
		{
			if (!flag)
			{
				SendGiftReq(_1, _1, _1);
			}
			else
			{
				VouchekRechargeNetTask vouchekRechargeNetTask = new VouchekRechargeNetTask(good, _1.CommodityID, _1);
				vouchekRechargeNetTask.EventOnStop += (Task task) =>
				{
					OnVoucherAck((VouchekRechargeNetTask)task, _1);
				};
				vouchekRechargeNetTask.Start();
			}
		};
	}

	private static void SendGiftReq(int _1, ConfigDataGiftStoreItemInfo _1, string _1)
	{
		GiftStoreBuyStoreItemNetTask giftStoreBuyStoreItemNetTask = new GiftStoreBuyStoreItemNetTask(_1, _1, _1);
		giftStoreBuyStoreItemNetTask.EventOnStop += (Task task) =>
		{
			GiftStoreBuyStoreItemNetTask giftStoreBuyStoreItemNetTask2 = task as GiftStoreBuyStoreItemNetTask;
			int result = giftStoreBuyStoreItemNetTask2.Result;
			if (result != 0)
			{
				TipWindowUITask.ShowTipWindow(result, TipWindowUITask.TipType.Normal);
			}
			else
			{
				OnGiftReqAckSucceed(giftStoreBuyStoreItemNetTask2, _1);
			}
		};
		giftStoreBuyStoreItemNetTask.Start();
	}

	private static void OnGiftReqAckSucceed(GiftStoreBuyStoreItemNetTask _1, string _1 = "")
	{
		GiftStoreItem giftStoreItem = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024TTD(_1.GoodsIDInStore);
		StoreGiftWareItem.ClearNew(_1.GoodsIDInStore, StoreGiftWareItem.StoreItemRefreshTurnID(giftStoreItem, _1.m_giftStoreItemGoodsCfg), false);
		if (PDSDK.Instance != null && PDSDK.IsLogin)
		{
			GiftStoreCollectionItemCustomParams giftStoreCollectionItemCustomParams = JsonConvert.DeserializeObject<GiftStoreCollectionItemCustomParams>(_1);
			if (giftStoreCollectionItemCustomParams == null)
			{
				giftStoreCollectionItemCustomParams = new GiftStoreCollectionItemCustomParams();
			}
			giftStoreCollectionItemCustomParams.InstanceId = _1.InstanceId;
			PDSDKRequestBuyGoods(_1.m_giftStoreItemGoodsCfg.CommodityID, 1, JsonConvert.SerializeObject(giftStoreCollectionItemCustomParams));
		}
		else
		{
			Debug.LogError("UnValid SDK");
		}
	}

	private static void OnVoucherAck(VouchekRechargeNetTask _1, string _1 = "")
	{
		if (_1.Result != 0)
		{
			TipWindowUITask.ShowTipWindow(_1.Result, TipWindowUITask.TipType.Normal);
		}
		else
		{
			if (string.IsNullOrEmpty(_1.m_sdkerror))
			{
				return;
			}
			if (_1.m_sdkerror != "1")
			{
				List<ConfigDataSDKError> list = ConfigDataLoader.Instance.GetAllConfigDataSDKError().Values.ToList();
				int num = list.FindIndex((ConfigDataSDKError configDataSDKError) => configDataSDKError.StringError == _1.m_sdkerror);
				string text = "ZLong error code：" + _1.m_sdkerror;
				if (num >= 0)
				{
					text = list.get_Item(num).VoucherError;
				}
				MessageBox.Show(text + ConfigDataUtils._0024KGb(StringTableId.StringTableId_SDKErrorDopayContinue), () =>
				{
					PDSDKRequestBuyGoods(_1.m_commodityID, 1, _1);
				}, () =>
				{
				});
			}
			else
			{
				List<ConfigDataSDKError> list2 = ConfigDataLoader.Instance.GetAllConfigDataSDKError().Values.ToList();
				int num2 = list2.FindIndex((ConfigDataSDKError configDataSDKError) => configDataSDKError.StringError == _1.m_sdkerror);
				string text2 = "ZLong ret code：" + _1.m_sdkerror;
				if (num2 >= 0)
				{
					text2 = list2.get_Item(num2).VoucherError;
				}
				TipWindowUITask.ShowTipWindow(text2);
			}
		}
	}

	public static void SendStoreItemCancelBuyReq()
	{
		if (string.IsNullOrEmpty(m_curBuyingGoodsId))
		{
			return;
		}
		int storeTypeId = GetStoreTypeId(m_curBuyingGoodsId);
		int realGoodsId = GetRealGoodsId(m_curBuyingGoodsId);
		if (storeTypeId == 4)
		{
			GiftStoreCancelBuyNetTask giftStoreCancelBuyNetTask = new GiftStoreCancelBuyNetTask(realGoodsId);
			giftStoreCancelBuyNetTask.EventOnStop += (Task task) =>
			{
				GiftStoreCancelBuyNetTask giftStoreCancelBuyNetTask2 = task as GiftStoreCancelBuyNetTask;
				if (giftStoreCancelBuyNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(giftStoreCancelBuyNetTask2.Result);
				}
			};
			giftStoreCancelBuyNetTask.Start();
		}
		ClearBuyingGoodsCache();
	}

	public static void ClearBuyingGoodsCache()
	{
		m_curBuyingGoodsId = null;
	}

	public static void CheckOrderReward(Action _1 = null)
	{
		if (IsProcessOrder)
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IEnumerable<string> enumerable = projectUPlayerContext.GamePlayer._0024ESd();
		if (enumerable == null || enumerable.Count() == 0)
		{
			return;
		}
		IsProcessOrder = true;
		string text = enumerable.First();
		projectUPlayerContext.GamePlayer._0024FSd(text);
		SendPullOrderRewardReq(text, () =>
		{
			IsProcessOrder = false;
			if (_1 != null)
			{
				_1();
			}
			CheckOrderReward(_1);
		}, () =>
		{
			IsProcessOrder = false;
		});
	}

	public static void SendPullOrderRewardReq(string _1, Action _1 = null, Action _1 = null)
	{
		PullOrderRewardNetTask pullOrderRewardNetTask = new PullOrderRewardNetTask(_1);
		pullOrderRewardNetTask.EventOnStop += (Task task) =>
		{
			PullOrderRewardNetTask pullOrderRewardNetTask2 = task as PullOrderRewardNetTask;
			if (pullOrderRewardNetTask2.Result != 0)
			{
				Debug.LogError($"SendPullOrderRewardAck Error: {pullOrderRewardNetTask2.Result}");
				if (_1 != null)
				{
					_1();
				}
			}
			else if (pullOrderRewardNetTask2.Reward.Rewards.Count > 0)
			{
				m_getRwdBagItems.Clear();
				for (int i = 0; i < pullOrderRewardNetTask2.Reward.Rewards.Count; i++)
				{
					ItemInfo itemInfo = pullOrderRewardNetTask2.Reward.Rewards.get_Item(i);
					BagItem item = new BagItem(itemInfo.ItemType, itemInfo.ItemId, itemInfo.Count);
					m_getRwdBagItems.Add(item);
				}
				ShowRewardUITask.StartUITask(m_getRwdBagItems, _1: false, () =>
				{
					if (_1 != null)
					{
						_1();
					}
				});
			}
			else if (_1 != null)
			{
				_1();
			}
		};
		pullOrderRewardNetTask.Start();
	}
}
