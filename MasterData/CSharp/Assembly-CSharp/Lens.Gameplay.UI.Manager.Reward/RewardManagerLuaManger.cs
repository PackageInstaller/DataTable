using System;
using System.Collections;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using XLua;

namespace Lens.Gameplay.UI.Manager.Reward;

[LuaCallCSharp(GenFlag.No)]
public class RewardManagerLuaManger
{
	public static bool IsUseCsImplementation
	{
		get
		{
			return RewardManager.UseCsImplementation;
		}
		set
		{
			RewardManager.UseCsImplementation = value;
		}
	}

	public static void ShowReward(object rewards, bool isOne, LuaTable interactType, int src, bool needCombine)
	{
		if (RewardManager.UseCsImplementation)
		{
			AzurWorld.RewardManager?.ShowReward_Lua(rewards, isOne, interactType, src, needCombine);
		}
	}

	public static void ShowPage(object sData, int srcId, int pageRewardType)
	{
		if (RewardManager.UseCsImplementation)
		{
			AzurWorld.RewardManager?.ShowPage(sData, srcId, pageRewardType);
		}
	}

	public static void ShowTplReward(object rewards, int srcId, int pageRewardType)
	{
		if (RewardManager.UseCsImplementation)
		{
			AzurWorld.RewardManager?.ShowTplReward(rewards, srcId, pageRewardType);
		}
	}

	public static void ShowBattlePage(object sData, object sType)
	{
		if (RewardManager.UseCsImplementation)
		{
			AzurWorld.RewardManager?.ShowBattlePage(sData, sType);
		}
	}

	public static void ShowFullPageReward(object rewardsList, Action closeCallback, string title)
	{
		if (RewardManager.UseCsImplementation)
		{
			AzurWorld.RewardManager?.ShowFullPageReward(ConvertRewardsList(rewardsList), closeCallback, title);
		}
	}

	public static bool HasMorePetEgg()
	{
		if (!RewardManager.UseCsImplementation)
		{
			return false;
		}
		return AzurWorld.RewardManager?.HasMorePetEgg() ?? false;
	}

	private static List<Protocal.Cs.CommonItem> ConvertRewardsList(object rewardsList)
	{
		List<Protocal.Cs.CommonItem> list = new List<Protocal.Cs.CommonItem>();
		if (rewardsList == null)
		{
			return list;
		}
		if (rewardsList is List<Protocal.Cs.CommonItem> result)
		{
			return result;
		}
		if (rewardsList is IList list2)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				if (list2.get_Item(i) is Protocal.Cs.CommonItem item)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}
}
