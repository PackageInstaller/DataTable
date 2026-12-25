using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class StoreUtil
{
	private static List<Action<GiftStoreBuyParam, Action<bool>>> GiftStoreBuyPreCheckStepList = new List<Action<GiftStoreBuyParam, Action<bool>>> { CheckBuyKillEffectIsAllUnlock };

	public static bool IsNewVersion()
	{
		ConfigDataVersionInfo configDataVersionInfo = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3);
		if (configDataVersionInfo == null)
		{
			return false;
		}
		if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_None, 3, out var p) && p / 10 == configDataVersionInfo.Value / 10)
		{
			return false;
		}
		return true;
	}

	public static void ClearNewVersion()
	{
		ConfigDataVersionInfo configDataVersionInfo = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3);
		if (configDataVersionInfo != null)
		{
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_None, 3, configDataVersionInfo.Value);
		}
	}

	public static void GiftStoreBuyPreProcess(GiftStoreBuyParam p1, Action<bool> p2, int p3 = 0)
	{
		if (GiftStoreBuyPreCheckStepList.Count == 0)
		{
			if (p2 != null)
			{
				p2(obj: true);
			}
			return;
		}
		if (p3 == GiftStoreBuyPreCheckStepList.Count)
		{
			if (p2 != null)
			{
				p2(obj: true);
			}
			return;
		}
		Action<GiftStoreBuyParam, Action<bool>> action = GiftStoreBuyPreCheckStepList.get_Item(p3);
		if (action == null)
		{
			if (p2 != null)
			{
				Debug.LogError($"GiftStoreBuyPreCheckList error checkAction is null ! startCheckIndex:{p3}");
				p2(obj: false);
			}
			return;
		}
		action(p1, (bool flag) =>
		{
			if (flag)
			{
				GiftStoreBuyPreProcess(p1, p2, p3 + 1);
			}
			else if (p2 != null)
			{
				p2(obj: false);
			}
		});
	}

	public static void CheckBuyKillEffectIsAllUnlock(GiftStoreBuyParam p1, Action<bool> p2)
	{
		List<ItemInfo> list = p1.giftStoreItem.Reward.FindAll((ItemInfo itemInfo3) => itemInfo3.ItemType == ItemType.ItemType_KillEffectSkin);
		if (list.Count == 0)
		{
			p2(obj: true);
			return;
		}
		if (list.Count > 1)
		{
			Debug.LogError("GiftStoreBuyPreCheckStepList error killEffects.Count>1");
			p2(obj: false);
			return;
		}
		ItemInfo itemInfo = list.First();
		if (!ConfigDataCharacterKillEffectInfo.KillEffectIdGetByUnlockItemId(itemInfo.ItemId, out var p3))
		{
			Debug.LogError($"KillEffectIdGetByUnlockItemId not found itemId:{itemInfo.ItemId}");
			p2(obj: false);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024wvd(p3))
		{
			p2(obj: true);
			return;
		}
		GameStaticVar.gamePlayer._0024qoD(p3);
		if (GameStaticVar.gamePlayer._0024noD(p3, out var _))
		{
			p2(obj: true);
			return;
		}
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(p3);
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataCharacterKillEffectInfo.DecomposeDropId);
		if (configDataDropGroupInfo == null)
		{
			Debug.LogError($"dropGroupInfo is null dropGroupId:{configDataCharacterKillEffectInfo.DecomposeDropId}");
			p2(obj: false);
			return;
		}
		if (configDataDropGroupInfo.ConstantDropIds.Count != 1)
		{
			Debug.LogError($"dropGroupInfo.ConstantDropIds.Count!=1 dropGroupId:{configDataCharacterKillEffectInfo.DecomposeDropId}");
			p2(obj: false);
			return;
		}
		ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0));
		if (configDataDropRewardInfo == null)
		{
			Debug.LogError($"dropRewardInfo is null dropGroupId:{configDataCharacterKillEffectInfo.DecomposeDropId}");
			p2(obj: false);
			return;
		}
		if (configDataDropRewardInfo.DropRewards.Count != 1)
		{
			Debug.LogError($"dropRewardInfo.DropRewards.Count!=1 dropGroupId:{configDataCharacterKillEffectInfo.DecomposeDropId}");
			p2(obj: false);
			return;
		}
		ItemInfo itemInfo2 = configDataDropRewardInfo.DropRewards.get_Item(0);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo2.ItemId);
		if (configDataItemInfo == null)
		{
			Debug.LogError($"itemConfig is null itemId:{itemInfo2.ItemId}");
			p2(obj: false);
			return;
		}
		string itemName = configDataItemInfo.ItemName;
		MessageBox.Show(string.Format(StringTableId.StringTableId_GiftStoreKillEffectAllUnLockTip.GetString(), itemInfo2.Count.ToString(), itemName), () =>
		{
			p2(obj: true);
		}, () =>
		{
			p2(obj: false);
		});
	}

	public static void QueryVoucherNum()
	{
		new VoucherNumQueryNetTask().Send(null);
	}
}
