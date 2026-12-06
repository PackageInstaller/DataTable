using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.Helper;

public static class GachaDailyLimit
{
	public static bool HasDailyLimit(int poolId)
	{
		return GetDailyMaxCount(poolId) > 0;
	}

	public static int GetBindShopItemId(int poolId)
	{
		int bindShopItemIdFromConfig = GetBindShopItemIdFromConfig(poolId);
		if (bindShopItemIdFromConfig > 0 && ClientCsvCacheSystem.Get_shop(bindShopItemIdFromConfig) == null)
		{
			Debug.LogError("[GachaDailyLimit] pool " + poolId + " 绑定的商品 " + bindShopItemIdFromConfig + " 在 Shop 表中不存在");
			return 0;
		}
		return bindShopItemIdFromConfig;
	}

	private static int GetBindShopItemIdFromConfig(int poolId)
	{
		string str = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_GACHA_DAILY_LIMIT_BIND);
		if (string.IsNullOrEmpty(str))
		{
			return 0;
		}
		string[] array = str.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				string[] array2 = array[i].Split(';');
				if (array2.Length < 2 || !int.TryParse(array2[0].Trim(), out var result) || !int.TryParse(array2[1].Trim(), out var result2))
				{
					Debug.LogError("[GachaDailyLimit] 绑定配置格式错误: '" + array[i] + "'，正确格式为 poolId;shopId|poolId;shopId|...");
				}
				else if (result == poolId)
				{
					return result2;
				}
			}
		}
		return 0;
	}

	public static int GetDailyMaxCount(int poolId)
	{
		int bindShopItemId = GetBindShopItemId(poolId);
		if (bindShopItemId <= 0)
		{
			return 0;
		}
		return ClientCsvCacheSystem.Get_shop(bindShopItemId)?.terms_count ?? 0;
	}

	public static int GetDailyUsedCount(int poolId)
	{
		int bindShopItemId = GetBindShopItemId(poolId);
		if (bindShopItemId <= 0)
		{
			return 0;
		}
		return Singleton<DataModelManager>.Get().GetModel<ShopModel>().GetShopHistory(bindShopItemId)?.num ?? 0;
	}

	public static int GetDailyRemainCount(int poolId)
	{
		int dailyMaxCount = GetDailyMaxCount(poolId);
		if (dailyMaxCount <= 0)
		{
			return int.MaxValue;
		}
		return Mathf.Max(dailyMaxCount - GetDailyUsedCount(poolId), 0);
	}

	public static void ShowDailyLimitNotEnoughTip()
	{
		string text = GLMisc.StringText("UI_GachaDailyLimit_NotEnough");
		if (string.IsNullOrEmpty(text) || text == "UI_GachaDailyLimit_NotEnough")
		{
			text = "今日抽卡次数不足";
		}
		CommonUI.ShowConfirmTips(text, string.Empty);
	}

	public static void SilentBuy(int shopItemId, int num, Action onSuccess)
	{
		string url = Proto_Shop_buy.GetUrl(shopItemId, num);
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Shop_buy proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA._usedItemList);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA._getItemList);
				Singleton<DataModelManager>.Get().GetModel<ShopModel>().RefreshHistoryLimitBuyNum(shopItemId, proto.DATA.num);
				Singleton<SignalManager>.Get().Find<Signal_Shop__FinishBuy>()?.Invoke(shopItemId, proto.DATA.num);
				onSuccess?.Invoke();
			}
			else
			{
				Debug.LogError("[GachaDailyLimit] 购买限次商品失败(已中止抽卡) shopItemId=" + shopItemId + " num=" + num + " error=" + errorOrText);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Localization.Get("FloatText__serverCommonError"),
					string.Empty
				});
			}
		});
	}
}
