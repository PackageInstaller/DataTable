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

	public static void PDSDKRequestBuyGoods(string p1, int p2, string p3 = "")
	{
		if (p2 < 1)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoods number={p2} is less than 1.");
			return;
		}
		string registerId = GetGoodsRegisterIdByGoodsId(p1);
		if (registerId == null)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoods goodID={p1} can't find registerId.");
			return;
		}
		List<PDSDKGood> list = m_pdsdkGoods.FindAll((PDSDKGood pDSDKGood2) => pDSDKGood2.m_registerID == registerId);
		if (list.Count == 0)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoods failed to find goodid={p1}");
			return;
		}
		if (list.Count > 1)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoods more than 1 good with goodid={p1}");
			return;
		}
		PDSDKGood pDSDKGood = list.get_Item(0);
		m_curBuyingGoodsId = p1;
		Singleton<SDKProxy>.Instance.SetPayItemPrice(pDSDKGood.m_price);
		PDSDK.Instance.DoPay(pDSDKGood.m_name, p2, pDSDKGood.m_ID, pDSDKGood.m_registerID, pDSDKGood.m_price, p3, pDSDKGood.m_desc);
	}

	public static void PDSDKRequestRechargeTryVoucher(string p1, int p2)
	{
		string goodRegisterId = GetGoodsRegisterIdByGoodsId(p1);
		if (goodRegisterId == null || UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_Shop, 11))
		{
			return;
		}
		if (p2 < 1)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoodsTryVoucher number={p2} is less than 1.");
			return;
		}
		List<PDSDKGood> list = m_pdsdkGoods.FindAll((PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == goodRegisterId);
		if (list.Count == 0)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoodsTryVoucher failed to find goodid={p1}");
			return;
		}
		if (list.Count > 1)
		{
			Debug.LogError($"StoreUITask.PDSDKRequestBuyGoodsTryVoucher more than 1 good with goodid={p1}");
			return;
		}
		PDSDKGood good = list.get_Item(0);
		GiftStoreCollectionItemCustomParams giftStoreCollectionItemCustomParams = new GiftStoreCollectionItemCustomParams();
		giftStoreCollectionItemCustomParams.chargeId = p1;
		string param = JsonConvert.SerializeObject(giftStoreCollectionItemCustomParams);
		int num = VoucherSDKIDToItemID(good.m_voucherItemID);
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (num >= 0 && (double)playerContext.GamePlayer._0024kKD() < good.m_price * 10.0)
		{
			num = -1;
		}
		if (num < 0)
		{
			m_curBuyingGoodsId = p1;
			Singleton<SDKProxy>.Instance.SetPayItemPrice(good.m_price);
			PDSDK.Instance.DoPay(good.m_name, p2, good.m_ID, good.m_registerID, good.m_price, param, good.m_desc);
			return;
		}
		VoucherMessageBoxUITask.StartUITask((int)good.m_price).ActionOnUseVoucherResult = (bool flag) =>
		{
			if (!flag)
			{
				m_curBuyingGoodsId = p1;
				Singleton<SDKProxy>.Instance.SetPayItemPrice(good.m_price);
				PDSDK.Instance.DoPay(good.m_name, p2, good.m_ID, good.m_registerID, good.m_price, param, good.m_desc);
			}
			else
			{
				VouchekRechargeNetTask vouchekRechargeNetTask = new VouchekRechargeNetTask(good, p1, param);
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

	public static string GetGoodsRegisterIdByGoodsId(string p1)
	{
		int storeTypeId = GetStoreTypeId(p1);
		int realGoodsId = GetRealGoodsId(p1);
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

	public static bool CheckGoods(string p1)
	{
		if (PDSDK.Instance != null && PDSDK.Instance.isInit && PDSDK.IsLogin)
		{
			string registerId = GetGoodsRegisterIdByGoodsId(p1);
			if (registerId == null)
			{
				return false;
			}
			return m_pdsdkGoods.FindIndex((PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == registerId) >= 0;
		}
		return true;
	}

	public static PDSDKGood GetGoodByGoodId(string p1)
	{
		if (PDSDK.Instance != null && PDSDK.Instance.isInit && PDSDK.IsLogin)
		{
			string registerId = GetGoodsRegisterIdByGoodsId(p1);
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

	public static string GetJsonValue(JsonData p1, string p2)
	{
		try
		{
			return p1[p2].ToString();
		}
		catch
		{
			return null;
		}
	}

	public static void OnPDSDKReqGoodsAck(bool p1)
	{
		PDSDK.Instance.m_eventOnGetProductsList = null;
		if (!p1)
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

	public static int GetRealGoodsId(string p1)
	{
		string[] array = p1.Split('_');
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

	public static int GetStoreTypeId(string p1)
	{
		string[] array = p1.Split('_');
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

	public static int VoucherSDKIDToItemID(string p1)
	{
		foreach (KeyValuePair<int, ConfigDataVoucherInfo> item in ConfigDataLoader.Instance.GetAllConfigDataVoucherInfo())
		{
			if (item.Value.SDKID == p1)
			{
				return item.Key;
			}
		}
		return 1;
	}

	public static bool GiftStoreBuyReq(int p1, ConfigDataGiftStoreItemInfo p2, int p3, string p4 = "")
	{
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024Nae(p2.ID, out var p5);
		if (p5 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p5);
			return false;
		}
		StoreUtil.GiftStoreBuyPreProcess(new GiftStoreBuyParam
		{
			goodsIdInStore = p1,
			giftStoreItem = p2,
			number = p3,
			param = p4
		}, (bool flag) =>
		{
			if (flag)
			{
				GiftStoreBuyReqInternal(p1, p2, p3, p4);
			}
		});
		return true;
	}

	private static bool GiftStoreBuyReqInternal(int p1, ConfigDataGiftStoreItemInfo p2, int p3, string p4 = "")
	{
		if (string.IsNullOrEmpty(p4))
		{
			p4 = JsonConvert.SerializeObject(new GiftStoreCollectionItemCustomParams
			{
				chargeId = p2.CommodityID
			});
		}
		SendGiftStoreBuyStoreItemReq(p1, p2, p3, p4);
		return true;
	}

	public static bool GiftStoreBuyReq(ConfigDataGiftStoreItemInfo p1, int p2, string p3 = "")
	{
		return GiftStoreBuyReq(p1.ID, p1, p2, p3);
	}

	public static bool HaveVoucher(ConfigDataGiftStoreItemInfo p1)
	{
		return false;
	}

	public static void SendGiftStoreBuyStoreItemReq(int p1, ConfigDataGiftStoreItemInfo p2, int p3, string p4 = "")
	{
		if (p3 < 1)
		{
			Debug.LogError($"StoreUITask.SendGiftStoreBuyStoreItemReq number={p3} is less than 1.");
			return;
		}
		PDSDKGood good = default;
		int num = -1;
		if (PDSDK.Instance != null && PDSDK.IsLogin)
		{
			List<PDSDKGood> list = m_pdsdkGoods.FindAll((PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == p2.GoodsRegisterId);
			if (list.Count == 0)
			{
				Debug.LogError($"StoreUITask.SendGiftStoreBuyStoreItemReq failed to find goodid={p2.ID}");
				return;
			}
			if (list.Count > 1)
			{
				Debug.LogError($"StoreUITask.SendGiftStoreBuyStoreItemReq more than 1 good with goodid={p2.ID}");
				return;
			}
			good = list.get_Item(0);
			num = VoucherSDKIDToItemID(good.m_voucherItemID);
			ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
			if (num >= 0 && (double)playerContext.GamePlayer._0024kKD() < good.m_price * 10.0)
			{
				num = -1;
			}
		}
		if (num < 0)
		{
			SendGiftReq(p1, p2, p4);
			return;
		}
		VoucherMessageBoxUITask.StartUITask((int)good.m_price).ActionOnUseVoucherResult = (bool flag) =>
		{
			if (!flag)
			{
				SendGiftReq(p1, p2, p4);
			}
			else
			{
				VouchekRechargeNetTask vouchekRechargeNetTask = new VouchekRechargeNetTask(good, p2.CommodityID, p4);
				vouchekRechargeNetTask.EventOnStop += (Task task) =>
				{
					OnVoucherAck((VouchekRechargeNetTask)task, p4);
				};
				vouchekRechargeNetTask.Start();
			}
		};
	}

	private static void SendGiftReq(int p1, ConfigDataGiftStoreItemInfo p2, string p3)
	{
		GiftStoreBuyStoreItemNetTask giftStoreBuyStoreItemNetTask = new GiftStoreBuyStoreItemNetTask(p2, p1, p3);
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
				OnGiftReqAckSucceed(giftStoreBuyStoreItemNetTask2, p3);
			}
		};
		giftStoreBuyStoreItemNetTask.Start();
	}

	private static void OnGiftReqAckSucceed(GiftStoreBuyStoreItemNetTask p1, string p2 = "")
	{
		GiftStoreItem p3 = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024nae(p1.GoodsIDInStore);
		StoreGiftWareItem.ClearNew(p1.GoodsIDInStore, StoreGiftWareItem.StoreItemRefreshTurnID(p3, p1.m_giftStoreItemGoodsCfg), p3: false);
		if (PDSDK.Instance != null && PDSDK.IsLogin)
		{
			GiftStoreCollectionItemCustomParams giftStoreCollectionItemCustomParams = JsonConvert.DeserializeObject<GiftStoreCollectionItemCustomParams>(p2);
			if (giftStoreCollectionItemCustomParams == null)
			{
				giftStoreCollectionItemCustomParams = new GiftStoreCollectionItemCustomParams();
			}
			giftStoreCollectionItemCustomParams.InstanceId = p1.InstanceId;
			PDSDKRequestBuyGoods(p1.m_giftStoreItemGoodsCfg.CommodityID, 1, JsonConvert.SerializeObject(giftStoreCollectionItemCustomParams));
		}
		else
		{
			Debug.LogError("UnValid SDK");
		}
	}

	private static void OnVoucherAck(VouchekRechargeNetTask p1, string p2 = "")
	{
		if (p1.Result != 0)
		{
			TipWindowUITask.ShowTipWindow(p1.Result, TipWindowUITask.TipType.Normal);
		}
		else
		{
			if (string.IsNullOrEmpty(p1.m_sdkerror))
			{
				return;
			}
			if (p1.m_sdkerror != "1")
			{
				List<ConfigDataSDKError> list = ConfigDataLoader.Instance.GetAllConfigDataSDKError().Values.ToList();
				int num = list.FindIndex((ConfigDataSDKError configDataSDKError) => configDataSDKError.StringError == p1.m_sdkerror);
				string text = "ZLong error code：" + p1.m_sdkerror;
				if (num >= 0)
				{
					text = list.get_Item(num).VoucherError;
				}
				MessageBox.Show(text + ConfigDataUtils._0024thb(StringTableId.StringTableId_SDKErrorDopayContinue), () =>
				{
					PDSDKRequestBuyGoods(p1.m_commodityID, 1, p2);
				}, () =>
				{
				});
			}
			else
			{
				List<ConfigDataSDKError> list2 = ConfigDataLoader.Instance.GetAllConfigDataSDKError().Values.ToList();
				int num2 = list2.FindIndex((ConfigDataSDKError configDataSDKError) => configDataSDKError.StringError == p1.m_sdkerror);
				string p3 = "ZLong ret code：" + p1.m_sdkerror;
				if (num2 >= 0)
				{
					p3 = list2.get_Item(num2).VoucherError;
				}
				TipWindowUITask.ShowTipWindow(p3);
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
			giftStoreCancelBuyNetTask.EventOnStop += (Task p1) =>
			{
				GiftStoreCancelBuyNetTask giftStoreCancelBuyNetTask2 = p1 as GiftStoreCancelBuyNetTask;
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

	public static void CheckOrderReward(Action p1 = null)
	{
		if (IsProcessOrder)
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IEnumerable<string> enumerable = projectUPlayerContext.GamePlayer._0024lyd();
		if (enumerable == null || enumerable.Count() == 0)
		{
			return;
		}
		IsProcessOrder = true;
		string p2 = enumerable.First();
		projectUPlayerContext.GamePlayer._0024myd(p2);
		SendPullOrderRewardReq(p2, () =>
		{
			IsProcessOrder = false;
			if (p1 != null)
			{
				p1();
			}
			CheckOrderReward(p1);
		}, () =>
		{
			IsProcessOrder = false;
		});
	}

	public static void SendPullOrderRewardReq(string p1, Action p2 = null, Action p3 = null)
	{
		PullOrderRewardNetTask pullOrderRewardNetTask = new PullOrderRewardNetTask(p1);
		pullOrderRewardNetTask.EventOnStop += (Task task) =>
		{
			PullOrderRewardNetTask pullOrderRewardNetTask2 = task as PullOrderRewardNetTask;
			if (pullOrderRewardNetTask2.Result != 0)
			{
				Debug.LogError($"SendPullOrderRewardAck Error: {pullOrderRewardNetTask2.Result}");
				if (p3 != null)
				{
					p3();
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
				ShowRewardUITask.StartUITask(m_getRwdBagItems, p2: false, () =>
				{
					if (p2 != null)
					{
						p2();
					}
				});
			}
			else if (p2 != null)
			{
				p2();
			}
		};
		pullOrderRewardNetTask.Start();
	}
}
