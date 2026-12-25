using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public static class RefineDemonHelper
{
	public static bool _0024Gtc(this RefineDemonGameInstance p1, int p2, List<int> p3)
	{
		if (p3.Count != 0)
		{
			p3.Clear();
		}
		ConfigDataRefineDemonOrderDispatchInfo orderDispatchInfo = p1.m_context.m_orderDispatchInfo;
		if (p2 == 0)
		{
			DebugUtility._0024VDb("开局派单");
			return p1._0024htc(p3, p3: true);
		}
		if (p2 * 1000 % orderDispatchInfo.RefreshTime != 0)
		{
			return false;
		}
		return p1._0024htc(p3, p3: false);
	}

	private static bool _0024htc(this RefineDemonGameInstance p1, List<int> p2, bool p3)
	{
		ConfigDataRefineDemonOrderDispatchInfo orderDispatchInfo = p1.m_context.m_orderDispatchInfo;
		int num = 0;
		num = ((!p3) ? 1 : orderDispatchInfo.InitOrderCount);
		for (int i = 0; i < num; i++)
		{
			if ((i == 0) & p3)
			{
				p2.Add(p1._0024itc(p2: false));
			}
			else if (p1.m_context.m_canReceiveConditionOderPool.Count == 0)
			{
				p2.Add(p1._0024itc(p2: false));
			}
			else
			{
				p2.Add(p1._0024Itc());
			}
		}
		return true;
	}

	public static int _0024Htc(this RefineDemonGameInstance p1, List<WeightItem> p2)
	{
		int num = 0;
		foreach (WeightItem item in p2)
		{
			num += item.Weight;
		}
		int num2 = p1.m_context.m_randomFix64.Next(1, num);
		int num3 = 0;
		foreach (WeightItem item2 in p2)
		{
			num3 += item2.Weight;
			if (num3 >= num2)
			{
				return item2.OrderId;
			}
		}
		DebugUtility._0024WDb("抽取随机订单错误");
		return 0;
	}

	public static int _0024itc(this RefineDemonGameInstance p1, bool p2)
	{
		ConfigDataRefineDemonOrderDispatchInfo orderDispatchInfo = p1.m_context.m_orderDispatchInfo;
		List<WeightItem> p3 = (p2 ? orderDispatchInfo.BonusRandonWeight : orderDispatchInfo.RandonWeight);
		int num = p1._0024Htc(p3);
		DebugUtility._0024VDb($"PeakRandomOrder isBonusOrder:{p2} orderConfigId:{num}");
		return num;
	}

	public static int _0024Itc(this RefineDemonGameInstance p1)
	{
		List<int> canReceiveConditionOderPool = p1.m_context.m_canReceiveConditionOderPool;
		if (canReceiveConditionOderPool.Count == 0)
		{
			DebugUtility._0024WDb("条件订单池数量为0");
			return 0;
		}
		int index = p1.m_context.m_randomFix64.Next(0, canReceiveConditionOderPool.Count - 1);
		int num = canReceiveConditionOderPool.get_Item(index);
		canReceiveConditionOderPool.RemoveAt(index);
		DebugUtility._0024VDb($"PeakConditionOrderAndRemove orderConfigId:{num}");
		return num;
	}

	public static List<int> _0024jtc(this RefineDemonGameInstance p1, RefineDemonMaterialType p2)
	{
		DebugUtility._0024VDb($"GetUnlockedMats matType:{p2}");
		List<int> list = new List<int>();
		ConfigDataLoader.Instance.GetAllConfigDataRefineDemonMaterialInfo();
		int entryId = p1.m_context.m_entryId;
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(entryId);
		try
		{
			foreach (int material in configDataRefineDemonEntryInfo.MaterialList)
			{
				if (ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(material).Type == p2 && p1.m_context.m_gamePlayer._0024fhe(entryId, material))
				{
					list.Add(material);
				}
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024WDb($"获取已解锁的指定类型材料列表错误 {ex.ToString()}");
		}
		return list;
	}

	public static int _0024Jtc(this RefineDemonGameInstance p1, List<int> p2)
	{
		if (p2.Count == 0)
		{
			DebugUtility._0024WDb("PeakRandomUnlockedMat 已解锁材料列表为空");
			return 0;
		}
		int index = p1.m_context.m_randomFix64.Next(0, p2.Count);
		return p2.get_Item(index);
	}

	public static void _0024ktc(this RefineDemonGameInstance p1, List<int> p2, List<int> p3, int p4)
	{
		if (p2.Count == 0)
		{
			DebugUtility._0024WDb("PeakMultipleNoRepeatRandomUnlockedMat 已解锁材料列表为空");
			return;
		}
		if (p4 > p2.Count)
		{
			DebugUtility._0024WDb("随机数量超出解锁材料数");
			return;
		}
		List<int> randomPeakBuffer = p1.m_context.m_randomPeakBuffer;
		randomPeakBuffer.Clear();
		p3.Clear();
		foreach (int item2 in p2)
		{
			randomPeakBuffer.Add(item2);
		}
		for (int i = 0; i < p4; i++)
		{
			int item = p1._0024Jtc(randomPeakBuffer);
			randomPeakBuffer.Remove(item);
			p3.Add(item);
		}
	}
}
