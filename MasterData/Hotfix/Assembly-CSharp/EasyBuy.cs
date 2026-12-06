using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public static class EasyBuy
{
	public static void QuickExchange(int _itemId, int _itemNum, Action finishAction)
	{
		GameData_ItemExchange data = Singleton<DataHub>.Get().GetData<GameData_ItemExchange>(_itemId);
		if (data == null)
		{
			CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText7"));
			return;
		}
		GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(_itemId);
		if (data2 == null)
		{
			return;
		}
		GameData_Item costItemData = Singleton<DataHub>.Get().GetData<GameData_Item>(data.useItemId);
		if (costItemData == null)
		{
			return;
		}
		int costItemId = costItemData.ID;
		int costItemNum = _itemNum * data.useItemNum;
		CommonUI.ShowCommonTips(GLMisc.StringText("UIPop_ExchangeStaminaText9", CommonColor.WRed(_itemNum), data2.name, CommonColor.WRed(costItemNum), costItemData.name), GLMisc.StringText("UIPop_ExchangeStaminaText11"), () =>
		{
			int myItemNumber = DataMisc.GetMyItemNumber(costItemId);
			if (myItemNumber < costItemNum)
			{
				CheckDiamondCanExchange(costItemId, costItemNum - myItemNumber, () =>
				{
					SendExchangeItemMsg(_itemId, _itemNum, finishAction);
				}, () =>
				{
					CommonUI.ShowFloatText(GLMisc.StringText("UIPop_ExchangeStaminaText10", costItemData.name));
				});
			}
			else
			{
				SendExchangeItemMsg(_itemId, _itemNum, finishAction);
			}
		});
	}

	private static void CheckDiamondCanExchange(int _itemId, int _needItemNum, Action finishAction = null, Action showNotEnough = null)
	{
		if (_itemId == 1)
		{
			ShowPayDiamondNotEnoughNotify();
		}
		else if (_itemId != 5)
		{
			showNotEnough?.Invoke();
		}
		else if (DataMisc.GetMyItemNumber(1) >= _needItemNum)
		{
			CommonUI.ShowCommonTips(GLMisc.StringText("EasyBuy_FreeDiamondNeedExchange", _needItemNum.ToString()), GLMisc.StringText("UIPop_ExchangeStaminaText11"), () =>
			{
				SendExchangeItemMsg(_itemId, _needItemNum, finishAction);
			});
		}
		else
		{
			ShowPayDiamondNotEnoughNotify();
		}
	}

	public static void ExchangeDiamond()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ExchangeDiamond });
	}

	private static void ShowPayDiamondNotEnoughNotify()
	{
		CommonUI.ShowCommonTips(GLMisc.StringText("EasyBuy_PayDiamondNotEnough"), GLMisc.StringText("UIPop_ExchangeStaminaText11"), () =>
		{
			HelperGotoUI.Go(34 + ";3");
		});
	}

	public static void ShowItemNotEnoughNotify(int _itemId, int needNum, Action endAction = null, Action showNotEnough = null)
	{
		GameData_ItemExchange exchangeData = Singleton<DataHub>.Get().GetData<GameData_ItemExchange>(_itemId);
		if (exchangeData == null)
		{
			if (showNotEnough != null)
			{
				showNotEnough();
			}
			else
			{
				CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText7"));
			}
			return;
		}
		VecInt2 exchangeItemData = new VecInt2(_itemId, needNum);
		int needExchangeTimes = Mathf.CeilToInt((float)needNum / (float)exchangeData.itemNum);
		List<VecInt2> itemList = new List<VecInt2>();
		Action<VecInt2> action = (VecInt2 exdataNeed) =>
		{
			if (exdataNeed.x >= 0)
			{
				VecInt2 item = new VecInt2(exchangeData.useItemId, exdataNeed.y);
				Action action2 = () =>
				{
					SendExchangeItemMsg(_itemId, needExchangeTimes, endAction, showRewardTips: true);
				};
				if (exdataNeed.x == 0)
				{
					itemList.Add(item);
					ShowExchangeItemConfirm(itemList, new VecInt2(_itemId, needExchangeTimes * exchangeData.itemNum), action2);
				}
				else
				{
					VecInt2 item2 = new VecInt2(exchangeData.useItemId, exdataNeed.y - exdataNeed.x);
					if (item2.y > 0)
					{
						itemList.Add(item2);
					}
					CheckItemEnoughToExchange_Part2(Singleton<DataHub>.Get().GetData<GameData_ItemExchange>(exchangeData.useItemId), itemList, exdataNeed, exchangeItemData, action2, showNotEnough);
				}
			}
		};
		if (exchangeData.frequency > 0 || exchangeData.limit > 0)
		{
			WaitExchangeCountMsg(_itemId, (int exchangedTimes) =>
			{
				VecInt2 obj2 = CheckItemEnoughToExchange(exchangeData, needNum, exchangedTimes);
				action(obj2);
			});
		}
		else
		{
			VecInt2 obj = CheckItemEnoughToExchange(exchangeData, needNum, 0);
			action(obj);
		}
	}

	private static VecInt2 CheckItemEnoughToExchange(GameData_ItemExchange exchangeData, int needNum, int exchangeTimes)
	{
		if (exchangeData == null || needNum <= 0 || exchangeData.itemNum <= 0)
		{
			return VecInt2.minusOne;
		}
		int num = Mathf.CeilToInt((float)needNum / (float)exchangeData.itemNum);
		_ = exchangeData.useItemId;
		int limit = exchangeData.limit;
		if (limit != 0 && exchangeTimes + num > limit)
		{
			return VecInt2.minusOne;
		}
		int myItemNumber = DataMisc.GetMyItemNumber(exchangeData.useItemId);
		int num2 = num * exchangeData.useItemNum;
		if (exchangeData.frequency > 0)
		{
			for (int i = 0; i < num; i++)
			{
				num2 += GetExtraAddNum(exchangeTimes, exchangeData.frequency, exchangeData.useItemAdd);
				exchangeTimes++;
			}
		}
		if (myItemNumber >= num2)
		{
			return new VecInt2(0, num2);
		}
		return new VecInt2(num2 - myItemNumber, num2);
	}

	private static void CheckItemEnoughToExchange_Part2(GameData_ItemExchange exchangeData2, List<VecInt2> itemList, VecInt2 exdataNeed, VecInt2 exchangeItemData, Action finalAction, Action showNotEnough = null)
	{
		if (exchangeData2 != null)
		{
			Action<VecInt2> action = (VecInt2 exdata) =>
			{
				if (exdata.x >= 0)
				{
					if (exdata.x == 0)
					{
						VecInt2 item = new VecInt2(exchangeData2.useItemId, exdata.y);
						itemList.Add(item);
						ShowExchangeItemConfirm(itemList, exchangeItemData, () =>
						{
							SendExchangeItemMsg(exchangeData2.ID, exdataNeed.x, finalAction);
						});
					}
					else if (showNotEnough != null)
					{
						showNotEnough();
					}
					else
					{
						CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText7"));
					}
				}
			};
			if (exchangeData2.frequency > 0 || exchangeData2.limit > 0)
			{
				WaitExchangeCountMsg(exchangeData2.ID, (int exchangedTimes) =>
				{
					VecInt2 obj2 = CheckItemEnoughToExchange(exchangeData2, exdataNeed.x, exchangedTimes);
					action(obj2);
				});
			}
			else
			{
				VecInt2 obj = CheckItemEnoughToExchange(exchangeData2, exdataNeed.x, 0);
				action(obj);
			}
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText7"));
		}
	}

	public static int GetExtraAddNum(int exchangedTimes, int frequency, int addNum)
	{
		int num = Mathf.FloorToInt(exchangedTimes / frequency) * addNum;
		if (num >= 0)
		{
			return num;
		}
		return 0;
	}

	public static void WaitExchangeCountMsg(int itemId, Action<int> callBack)
	{
		string url = Proto_ItemExchange__exchangedCount.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ItemExchange__exchangedCount proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				callBack(proto.DATA.count);
			}
		}, itemId);
	}

	public static void SendExchangeItemMsg(int in_cItemId, int in_itemNum, Action action = null, bool showRewardTips = false)
	{
		string url = Proto_ItemExchange__exchange.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ItemExchange__exchange proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.getItemList);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA.useItemList);
				action?.Invoke();
				if (showRewardTips)
				{
					CommonUI.ShowRewardList(proto.DATA.getItemList, null, null, null, isMerge: true, inDungeon: true);
				}
				SSReport.ItemExchange(in_cItemId, in_itemNum);
			}
		}, in_cItemId, in_itemNum);
	}

	public static void ShowExchangeItemConfirm(List<VecInt2> costList, VecInt2 exchangeItem, Action sureAction, string limitStr = "")
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ExchangeItem });
		Singleton<SignalManager>.Get().Find<Signal_Flush_ExchangeItem_RefreshUI>()?.Invoke(costList, exchangeItem, limitStr, sureAction);
	}

	public static void ShowExchangeStaminaConfirm()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ExchangeStamina });
	}
}
