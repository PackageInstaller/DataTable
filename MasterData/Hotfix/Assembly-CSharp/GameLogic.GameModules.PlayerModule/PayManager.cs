using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class PayManager : IDisposable
{
	[Serializable]
	public class PayOrderInfo
	{
		public string cpOrder = "NA";

		public string productId = "NA";

		public string currencyType = "NA";

		public float amount = 1f;

		public string productName = "NA";

		public string exParam = "NA";

		public string payCallBackUrl = "";

		public string playerId;

		public string playerName;

		public int playerLevel;
	}

	public static readonly string NAME_PAY_TIMER = "CreatePayOrder";

	public static string PAY_CURRENCY = "USD";

	public static string QuickSdkCallbackUrl = "";

	private string _payOrderId;

	private string product_id;

	private List<ProtoData_Item> _fixRewardList = new List<ProtoData_Item>();

	public string PayOrderId => _payOrderId;

	public ProductInfo ProductAllInfo { get; private set; }

	public void OnPaySuccess(string payInfo)
	{
		int lastSec = -1;
		string token = "";
		string text = "";
		if (payInfo.IsNullOrEmpty())
		{
			return;
		}
		string[] array = payInfo.Split('|');
		if (array.Length != 2 || array[0].IsNullOrEmpty() || array[1].IsNullOrEmpty())
		{
			return;
		}
		token = array[0];
		text = array[1];
		payInfoReport(PayOrderId, token, text);
		GameTimer.Clear(NAME_PAY_TIMER, ignoreAction: true);
		GameTimer.Create(NAME_PAY_TIMER, 120f, (float t1, float t2) =>
		{
			int num = (int)t1;
			if (num != lastSec)
			{
				lastSec = num;
				Singleton<PayManager>.Get().RequesetPayResult(PayOrderId, token, SDKBridge.PAY_CHANNEL);
			}
		}, null);
	}

	public void OnPayCancel()
	{
		GameTimer.Clear(NAME_PAY_TIMER, ignoreAction: true);
		Singleton<SignalManager>.Get().Find<Signal_Pay_SdkCancel>()?.Invoke();
	}

	public void OnPayFailed()
	{
		GameTimer.Clear(NAME_PAY_TIMER, ignoreAction: true);
		Singleton<SignalManager>.Get().Find<Signal_Pay_SdkFail>()?.Invoke();
	}

	private PayManager()
	{
	}

	public void InitPay()
	{
		MonoSingleton<ChannelSDKBridge>.Get().initPay();
	}

	public void ReqProductInfo()
	{
		List<CSV_shopPay> all_shopPay = ClientCsvCacheSystem.GetAll_shopPay();
		List<string> list = new List<string>();
		foreach (CSV_shopPay item in all_shopPay)
		{
			list.Add(item.product_key);
		}
		MonoSingleton<ChannelSDKBridge>.Get().getPayItemInfos(list.ToArray(), (ProductInfo productInfo) =>
		{
			ProductAllInfo = productInfo;
			if (productInfo != null && productInfo.productModels != null && productInfo.productModels.Length != 0)
			{
				PAY_CURRENCY = productInfo.productModels[0].priceCurrencyCode;
			}
		});
	}

	public void CreatePayOrder(int shopPayId)
	{
		string url = Proto_vrPay__createProduct.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_vrPay__createProduct proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto.DATA != null && proto.DATA.result == 1)
				{
					_payOrderId = proto.DATA.order_id;
					product_id = proto.DATA.product_id;
					RequesetPaySDK(proto.DATA.order_id, proto.DATA.product_id);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, shopPayId, SDKBridge.PAY_CHANNEL);
	}

	public void RequesetPaySDK(string payOrder, string product)
	{
		if (payOrder.IsNullOrEmpty() || product.IsNullOrEmpty())
		{
			Debug.LogError("RequesetPaySDK param error");
			return;
		}
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByProductKey(product);
		if (cSV_shopPay == null)
		{
			Debug.LogError("pay product error: " + product);
			return;
		}
		float num = 0f;
		string productName = cSV_shopPay.ProductName;
		string text = "USD";
		ProductModel productModel = GetProductModel(cSV_shopPay);
		if (productModel != null)
		{
			num = ExtractNumber(productModel.formatterPrice);
			text = productModel.priceCurrencyCode;
		}
		else
		{
			Debug.LogError("pay productInfo error: ");
		}
		if (num == 0f)
		{
			num = (float)cSV_shopPay.amount_usd / 100f;
		}
		SSReport.PayRequest(payOrder, product, text, num);
		int lastSec2 = -1;
		GameTimer.Clear(NAME_PAY_TIMER, ignoreAction: true);
		GameTimer.Create(NAME_PAY_TIMER, 160f, (float t1, float t2) =>
		{
			int num2 = (int)t1;
			if (num2 != lastSec2)
			{
				lastSec2 = num2;
				Singleton<PayManager>.Get().RequesetPayResult(PayOrderId, "0", SDKBridge.PAY_CHANNEL);
			}
		}, null);
		if (SDKBridge.SdkName == "LeiDian")
		{
			PayOrderInfo obj = new PayOrderInfo
			{
				cpOrder = payOrder,
				productId = product,
				currencyType = text,
				amount = StringToFloat(productModel.priceAmountMicros),
				productName = productName,
				payCallBackUrl = QuickSdkCallbackUrl
			};
			MonoSingleton<ChannelSDKBridge>.Get().pay(new SDKBridge.PayOrderInfo
			{
				payCallBackUrl = JsonUtility.ToJson(obj)
			});
		}
		else
		{
			MonoSingleton<ChannelSDKBridge>.Get().pay(new SDKBridge.PayOrderInfo
			{
				cpOrder = payOrder,
				productId = product,
				amount = num,
				productName = productName,
				payCallBackUrl = QuickSdkCallbackUrl,
				playerId = Singleton<PlayerManager>.Get().Master.UserID.ToString(),
				playerName = Singleton<PlayerManager>.Get().Master.Name,
				playerLevel = Singleton<PlayerManager>.Get().Master.Level
			});
		}
	}

	private float StringToFloat(string str)
	{
		int num = str.IndexOf('.');
		int num2 = 0;
		if (num >= 0)
		{
			num2 = str.Length - 1 - num;
		}
		return (float)((double)long.Parse(str.Replace(".", "")) / Math.Pow(10.0, num2));
	}

	public void RequesetPayResult(string order, string token, string channel)
	{
		string url = Proto_vrPay__getPayResult.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_vrPay__getPayResult proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null && proto.DATA.sucess == 1)
			{
				GameTimer.Clear(NAME_PAY_TIMER, ignoreAction: true);
				Singleton<SignalManager>.Get().Find<Signal_Pay_Success>()?.Invoke();
				Ctrl_Shop controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
				CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPay(proto.DATA.iap_id);
				if (cSV_shopPay != null && cSV_shopPay.type == 1)
				{
					controller.UpdateFristRechargeHistory(cSV_shopPay);
				}
				controller.UpdateTotalRecharge(proto.DATA.pay_total);
				controller.UpdateTotalRechargeCNY(proto.DATA.amount_cny);
				if (proto.DATA.item != null)
				{
					controller.ShowRewardList(proto.DATA.item, null);
				}
				if (proto.DATA.shop_info != null)
				{
					controller.UpdateShopItemHistory(proto.DATA.shop_info);
				}
				DealMonthCard(proto.DATA.mothly_card, (ProtoData_Item[] rewards) =>
				{
					CommonUI.ShowRewardList(new List<ProtoData_Item>(rewards));
				});
				DealPassport(proto.DATA.passport, (ProtoData_Item[] rewards) =>
				{
					CommonUI.ShowRewardList(new List<ProtoData_Item>(rewards));
				});
				Singleton<SignalManager>.Get().Find<Signal_Shop__RefreshInfoAfterBuy>()?.Invoke();
				UpdatePayRed();
				SSReport.PayGetResult(order, product_id);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, order, token, channel);
	}

	public void RequesetFixPayResult(Action success, Action<Proto_vrPay__fixPayResult, string> fail)
	{
		string url = Proto_vrPay__fixPayResult.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_vrPay__fixPayResult proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_fixRewardList.Clear();
				if (proto.DATA.result != null)
				{
					for (int i = 0; i < proto.DATA.result.Length; i++)
					{
						ProtoData_vrPay__getPayResult protoData_vrPay__getPayResult = proto.DATA.result[i];
						if (protoData_vrPay__getPayResult != null)
						{
							Ctrl_Shop controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
							CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPay(protoData_vrPay__getPayResult.iap_id);
							if (cSV_shopPay != null && cSV_shopPay.type == 1)
							{
								controller.UpdateFristRechargeHistory(cSV_shopPay);
							}
							controller.UpdateTotalRecharge(protoData_vrPay__getPayResult.pay_total);
							controller.UpdateTotalRechargeCNY(protoData_vrPay__getPayResult.amount_cny);
							if (protoData_vrPay__getPayResult.item != null)
							{
								Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(protoData_vrPay__getPayResult.item);
								_fixRewardList.AddRange(protoData_vrPay__getPayResult.item);
							}
							if (protoData_vrPay__getPayResult.shop_info != null)
							{
								controller.UpdateShopItemHistory(protoData_vrPay__getPayResult.shop_info);
							}
							DealMonthCard(protoData_vrPay__getPayResult.mothly_card, (ProtoData_Item[] rewards) =>
							{
								_fixRewardList.AddRange(rewards);
							});
							DealPassport(protoData_vrPay__getPayResult.passport, (ProtoData_Item[] rewards) =>
							{
								_fixRewardList.AddRange(rewards);
							});
						}
					}
				}
				UpdatePayRed();
				success?.Invoke();
			}
			else
			{
				fail?.Invoke(proto, errorOrText);
				Debug.LogError("Response error: " + errorOrText);
			}
		}, VGMain.AccountInfoGlobal.channelId);
	}

	public void CheckShowFixPayResult(Action action = null)
	{
		if (_fixRewardList.Count <= 0)
		{
			return;
		}
		MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UI_CommonTip, WaitActionSort.Reward, () =>
		{
			CommonUI.ShowConfirmTips(GLMisc.StringText("UI_PayResultFix"), "", () =>
			{
				CommonUI.ShowFixRewardList(_fixRewardList, null, null, () =>
				{
					action?.Invoke();
					_fixRewardList.Clear();
				}, isMerge: true, inDungeon: true);
			});
		});
	}

	public void EnterMall()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Mall });
		RequesetFixPayResult(() =>
		{
			if (_fixRewardList.Count > 0)
			{
				CommonUI.ShowConfirmTips(GLMisc.StringText("UI_PayResultFix"), "", () =>
				{
					CommonUI.ShowRewardList(_fixRewardList, null, null, () =>
					{
						_fixRewardList.Clear();
					}, isMerge: true, inDungeon: true);
				});
			}
		}, null);
	}

	public void UpdatePayRed()
	{
		Singleton<RedManager>.Get().UpdateTotalRechargeRed();
		Singleton<RedManager>.Get().UpdateActivityTotalRechargeRed();
		Singleton<SignalManager>.Get().Find<RedUpdate_Activity_RewardGet>()?.Invoke();
		Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Shop>()?.Invoke();
		Singleton<SignalManager>.Get().Find<Signal_Mall_RefreshTotalRechargeRedPoint>()?.Invoke();
	}

	public void DealMonthCard(ProtoData_MonthCard__buy mothly_card, Action<ProtoData_Item[]> action = null)
	{
		if (mothly_card != null)
		{
			Singleton<SignRewardManager>.Get().UpdateMonthCardInfo(mothly_card.monthlyCardAt);
			if (mothly_card.reward != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(mothly_card.reward);
				action?.Invoke(mothly_card.reward);
			}
		}
	}

	public void DealPassport(ProtoData_vrPay_Passport passport, Action<ProtoData_Item[]> action = null)
	{
		if (passport != null && passport.pay > 0)
		{
			Singleton<DataModelManager>.Get().GetModel<PassportModel>().UpdatePassportAdvanceData(passport);
			action?.Invoke(passport.add_item_list);
		}
	}

	public void Dispose()
	{
	}

	public ProductModel GetProductModel(CSV_shopPay shopPay)
	{
		if (shopPay != null)
		{
			return new ProductModel
			{
				priceCurrencyCode = "CNY",
				formatterPrice = "¥" + ((float)shopPay.amount_cny / 100f).ToString("F2"),
				productId = shopPay.product_key,
				name = shopPay.ProductName
			};
		}
		if (ProductAllInfo != null && shopPay != null)
		{
			ProductModel productModel = ProductAllInfo.GetProductModel(shopPay.product_key);
			if (productModel != null)
			{
				return productModel;
			}
		}
		return null;
	}

	public void proto_Shop_PayExtReward(int id, Action action)
	{
		string text = "diamond";
		text = "amount_cny";
		string url = Proto_Shop_PayExtReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Shop_PayExtReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				if (proto.DATA != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
					CommonUI.ShowRewardList(new List<ProtoData_Item>(proto.DATA));
				}
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>().UpdateTotalRechargeHistory(id);
				UpdatePayRed();
				action?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, id, text);
	}

	public float ExtractNumber(string input)
	{
		string pattern = "\\d+\\.\\d+";
		string pattern2 = "\\d+";
		Match match = Regex.Match(input, pattern);
		if (match.Success)
		{
			return float.Parse(match.Value);
		}
		Match match2 = Regex.Match(input, pattern2);
		if (match2.Success)
		{
			return float.Parse(match2.Value);
		}
		return 0f;
	}

	public int GetRealAmount(GameData_ShopPayExt payExt)
	{
		return PAY_CURRENCY switch
		{
			"USD" => payExt.Amount_USD, 
			"MOP" => payExt.Amount_MOP, 
			"HKD" => payExt.Amount_HKD, 
			"TWD" => payExt.Amount_TWD, 
			_ => payExt.Amount_CNY, 
		};
	}

	private void payInfoReport(string payOrderId, string token, string in_payProductKey)
	{
		string text = "NA";
		string text2 = "NA";
		float num = 0f;
		if (!in_payProductKey.IsNullOrEmpty())
		{
			CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByProductKey(in_payProductKey);
			if (cSV_shopPay != null)
			{
				text = cSV_shopPay.product_key.Replace("com.vaneplus.wonderworld.iap", "pid");
				text2 = "CNY";
				num = (float)cSV_shopPay.amount_cny / 100f;
				MonoSingleton<ChannelSDKBridge>.Get().Singular_InAppPurchase(text);
				MonoSingleton<ChannelSDKBridge>.Get().Singular_CustomRevenue(payOrderId, token, text, text2, num);
				SSReport.PaySuccess(payOrderId, text, text2, num, cSV_shopPay);
			}
			else
			{
				Debug.LogError("no CSV_shopPay");
			}
		}
		else
		{
			Debug.LogError("no ProductKey");
		}
	}
}
