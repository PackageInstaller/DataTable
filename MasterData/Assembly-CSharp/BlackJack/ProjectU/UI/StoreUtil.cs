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
		if (GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_None, 3, out var ) &&  / 10 == configDataVersionInfo.Value / 10)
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
			GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_None, 3, configDataVersionInfo.Value);
		}
	}

	public static void GiftStoreBuyPreProcess(GiftStoreBuyParam _1, Action<bool> _1, int _1 = 0)
	{
		if (GiftStoreBuyPreCheckStepList.Count == 0)
		{
			if (_1 != null)
			{
				_1(obj: true);
			}
			return;
		}
		if (_1 == GiftStoreBuyPreCheckStepList.Count)
		{
			if (_1 != null)
			{
				_1(obj: true);
			}
			return;
		}
		Action<GiftStoreBuyParam, Action<bool>> action = GiftStoreBuyPreCheckStepList.get_Item(_1);
		if (action == null)
		{
			if (_1 != null)
			{
				Debug.LogError($"GiftStoreBuyPreCheckList error checkAction is null ! startCheckIndex:{_1}");
				_1(obj: false);
			}
			return;
		}
		action(_1, (bool flag) =>
		{
			if (flag)
			{
				GiftStoreBuyPreProcess(_1, _1, _1 + 1);
			}
			else if (_1 != null)
			{
				_1(obj: false);
			}
		});
	}

	public static void CheckBuyKillEffectIsAllUnlock(GiftStoreBuyParam _1, Action<bool> _1)
	{
		List<ItemInfo> list = _1.giftStoreItem.Reward.FindAll((ItemInfo itemInfo3) => itemInfo3.ItemType == ItemType.ItemType_KillEffectSkin);
		if (list.Count == 0)
		{
			_1(obj: true);
			return;
		}
		if (list.Count > 1)
		{
			Debug.LogError("GiftStoreBuyPreCheckStepList error killEffects.Count>1");
			_1(obj: false);
			return;
		}
		ItemInfo itemInfo = list.First();
		if (!ConfigDataCharacterKillEffectInfo.KillEffectIdGetByUnlockItemId(itemInfo.ItemId, out var _2))
		{
			Debug.LogError($"KillEffectIdGetByUnlockItemId not found itemId:{itemInfo.ItemId}");
			_1(obj: false);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024qPd(_2))
		{
			_1(obj: true);
			return;
		}
		GameStaticVar.gamePlayer._0024yHD(_2);
		if (GameStaticVar.gamePlayer._0024vHD(_2, out var _))
		{
			_1(obj: true);
			return;
		}
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(_2);
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataCharacterKillEffectInfo.DecomposeDropId);
		if (configDataDropGroupInfo == null)
		{
			Debug.LogError($"dropGroupInfo is null dropGroupId:{configDataCharacterKillEffectInfo.DecomposeDropId}");
			_1(obj: false);
			return;
		}
		if (configDataDropGroupInfo.ConstantDropIds.Count != 1)
		{
			Debug.LogError($"dropGroupInfo.ConstantDropIds.Count!=1 dropGroupId:{configDataCharacterKillEffectInfo.DecomposeDropId}");
			_1(obj: false);
			return;
		}
		ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0));
		if (configDataDropRewardInfo == null)
		{
			Debug.LogError($"dropRewardInfo is null dropGroupId:{configDataCharacterKillEffectInfo.DecomposeDropId}");
			_1(obj: false);
			return;
		}
		if (configDataDropRewardInfo.DropRewards.Count != 1)
		{
			Debug.LogError($"dropRewardInfo.DropRewards.Count!=1 dropGroupId:{configDataCharacterKillEffectInfo.DecomposeDropId}");
			_1(obj: false);
			return;
		}
		ItemInfo itemInfo2 = configDataDropRewardInfo.DropRewards.get_Item(0);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo2.ItemId);
		if (configDataItemInfo == null)
		{
			Debug.LogError($"itemConfig is null itemId:{itemInfo2.ItemId}");
			_1(obj: false);
			return;
		}
		string itemName = configDataItemInfo.ItemName;
		MessageBox.Show(string.Format(StringTableId.StringTableId_GiftStoreKillEffectAllUnLockTip.GetString(), itemInfo2.Count.ToString(), itemName), () =>
		{
			_1(obj: true);
		}, () =>
		{
			_1(obj: false);
		});
	}

	public static void QueryVoucherNum()
	{
		new VoucherNumQueryNetTask().Send(null);
	}
}
