using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public static class RefineDemonHelper
{
	public static bool _0024Uoc(this RefineDemonGameInstance _1, int _1, List<int> _1)
	{
		if (_1.Count != 0)
		{
			_1.Clear();
		}
		ConfigDataRefineDemonOrderDispatchInfo orderDispatchInfo = _1.m_context.m_orderDispatchInfo;
		if (_1 == 0)
		{
			DebugUtility._0024Odb("开局派单");
			return _1._0024voc(_1, _1: true);
		}
		if (_1 * 1000 % orderDispatchInfo.RefreshTime != 0)
		{
			return false;
		}
		return _1._0024voc(_1, _1: false);
	}

	private static bool _0024voc(this RefineDemonGameInstance _1, List<int> _1, bool _1)
	{
		ConfigDataRefineDemonOrderDispatchInfo orderDispatchInfo = _1.m_context.m_orderDispatchInfo;
		int num = 0;
		num = ((!_1) ? 1 : orderDispatchInfo.InitOrderCount);
		for (int i = 0; i < num; i++)
		{
			if ((i == 0) & _1)
			{
				_1.Add(_1._0024woc(_1: false));
			}
			else if (_1.m_context.m_canReceiveConditionOderPool.Count == 0)
			{
				_1.Add(_1._0024woc(_1: false));
			}
			else
			{
				_1.Add(_1._0024Woc());
			}
		}
		return true;
	}

	public static int _0024Voc(this RefineDemonGameInstance _1, List<WeightItem> _1)
	{
		int num = 0;
		foreach (WeightItem item in _1)
		{
			num += item.Weight;
		}
		int num2 = _1.m_context.m_randomFix64.Next(1, num);
		int num3 = 0;
		foreach (WeightItem item2 in _1)
		{
			num3 += item2.Weight;
			if (num3 >= num2)
			{
				return item2.OrderId;
			}
		}
		DebugUtility._0024Pdb("抽取随机订单错误");
		return 0;
	}

	public static int _0024woc(this RefineDemonGameInstance _1, bool _1)
	{
		ConfigDataRefineDemonOrderDispatchInfo orderDispatchInfo = _1.m_context.m_orderDispatchInfo;
		List<WeightItem> list = (_1 ? orderDispatchInfo.BonusRandonWeight : orderDispatchInfo.RandonWeight);
		int num = _1._0024Voc(list);
		DebugUtility._0024Odb($"PeakRandomOrder isBonusOrder:{_1} orderConfigId:{num}");
		return num;
	}

	public static int _0024Woc(this RefineDemonGameInstance _1)
	{
		List<int> canReceiveConditionOderPool = _1.m_context.m_canReceiveConditionOderPool;
		if (canReceiveConditionOderPool.Count == 0)
		{
			DebugUtility._0024Pdb("条件订单池数量为0");
			return 0;
		}
		int index = _1.m_context.m_randomFix64.Next(0, canReceiveConditionOderPool.Count - 1);
		int num = canReceiveConditionOderPool.get_Item(index);
		canReceiveConditionOderPool.RemoveAt(index);
		DebugUtility._0024Odb($"PeakConditionOrderAndRemove orderConfigId:{num}");
		return num;
	}

	public static List<int> _0024xoc(this RefineDemonGameInstance _1, RefineDemonMaterialType _1)
	{
		DebugUtility._0024Odb($"GetUnlockedMats matType:{_1}");
		List<int> list = new List<int>();
		ConfigDataLoader.Instance.GetAllConfigDataRefineDemonMaterialInfo();
		int entryId = _1.m_context.m_entryId;
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(entryId);
		try
		{
			foreach (int material in configDataRefineDemonEntryInfo.MaterialList)
			{
				if (ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(material).Type == _1 && _1.m_context.m_gamePlayer._0024XZD(entryId, material))
				{
					list.Add(material);
				}
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024Pdb($"获取已解锁的指定类型材料列表错误 {ex.ToString()}");
		}
		return list;
	}

	public static int _0024Xoc(this RefineDemonGameInstance _1, List<int> _1)
	{
		if (_1.Count == 0)
		{
			DebugUtility._0024Pdb("PeakRandomUnlockedMat 已解锁材料列表为空");
			return 0;
		}
		int index = _1.m_context.m_randomFix64.Next(0, _1.Count);
		return _1.get_Item(index);
	}

	public static void _0024yoc(this RefineDemonGameInstance _1, List<int> _1, List<int> _1, int _1)
	{
		if (_1.Count == 0)
		{
			DebugUtility._0024Pdb("PeakMultipleNoRepeatRandomUnlockedMat 已解锁材料列表为空");
			return;
		}
		if (_1 > _1.Count)
		{
			DebugUtility._0024Pdb("随机数量超出解锁材料数");
			return;
		}
		List<int> randomPeakBuffer = _1.m_context.m_randomPeakBuffer;
		randomPeakBuffer.Clear();
		_1.Clear();
		foreach (int item2 in _1)
		{
			randomPeakBuffer.Add(item2);
		}
		for (int i = 0; i < _1; i++)
		{
			int item = _1._0024Xoc(randomPeakBuffer);
			randomPeakBuffer.Remove(item);
			_1.Add(item);
		}
	}
}
