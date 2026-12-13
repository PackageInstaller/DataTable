using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ConfigData;

public static class ConfigDataDiceInfoHelper
{
	private class DiceActivityInfo
	{
		public Dictionary<int, ConfigDataDiceAroundRewardInfo> AroundRewardInfos = new Dictionary<int, ConfigDataDiceAroundRewardInfo>();

		public ConfigDataDiceTableRewardInfo[] DiceRewardInfos;

		public List<int> LuckItemIds = new List<int>();

		public List<ItemInfo> DiceConsumeItemInfos = new List<ItemInfo>();
	}

	private static Dictionary<int, DiceActivityInfo> m_activitList = new Dictionary<int, DiceActivityInfo>();

	public static void AddDiceActivity(ConfigDataDiceTableSetting _1)
	{
		int activityID = _1.ActivityID;
		if (activityID != 0)
		{
			DiceActivityInfo diceActivityInfo = new DiceActivityInfo();
			diceActivityInfo.DiceConsumeItemInfos.AddRange(_1.DiceConsumeItemInfos);
			m_activitList.Add(activityID, diceActivityInfo);
		}
	}

	public static void AddDiceAroundReward(ConfigDataDiceAroundRewardInfo _1)
	{
		int operationID = _1.OperationID;
		if (m_activitList.TryGetValue(operationID, out var value))
		{
			value.AroundRewardInfos.Add(_1.Around, _1);
		}
	}

	public static void AddDiceReward(int _1, ConfigDataDiceTableRewardInfo _1, int _1)
	{
		int operationID = _1.OperationID;
		if (m_activitList.TryGetValue(operationID, out var value))
		{
			if (value.DiceRewardInfos == null)
			{
				value.DiceRewardInfos = new ConfigDataDiceTableRewardInfo[_1];
			}
			value.DiceRewardInfos[_1] = _1;
		}
	}

	public static void AddDiceLuckItem(int _1, int _1)
	{
		if (m_activitList.TryGetValue(_1, out var value))
		{
			value.LuckItemIds.Add(_1);
		}
	}

	public static ConfigDataDiceAroundRewardInfo GetAroundRewardInfo(int _1, int _1)
	{
		if (!m_activitList.TryGetValue(_1, out var value))
		{
			return null;
		}
		if (!value.AroundRewardInfos.TryGetValue(_1, out var value2))
		{
			return null;
		}
		return value2;
	}

	public static bool IsActivityValid(int _1)
	{
		return m_activitList.ContainsKey(_1);
	}

	public static int GetNextLuckyItem(int _1, int _1, out int _1, out int _1, out bool _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = false;
		if (!m_activitList.TryGetValue(_1, out var value))
		{
			return 0;
		}
		int num = value.DiceRewardInfos.Length;
		if (_1 >= num)
		{
			_1 %= num;
		}
		for (int i = _1 + 1; i < num; i++)
		{
			_1++;
			ConfigDataDiceTableRewardInfo configDataDiceTableRewardInfo = value.DiceRewardInfos[i];
			if (configDataDiceTableRewardInfo.IsLuckyItem == 1)
			{
				_1 = configDataDiceTableRewardInfo.SlotIndex;
				return configDataDiceTableRewardInfo.Reward;
			}
		}
		for (int j = 0; j <= _1; j++)
		{
			_1++;
			ConfigDataDiceTableRewardInfo configDataDiceTableRewardInfo2 = value.DiceRewardInfos[j];
			if (configDataDiceTableRewardInfo2.IsLuckyItem == 1)
			{
				_1 = configDataDiceTableRewardInfo2.SlotIndex;
				_1 = true;
				return configDataDiceTableRewardInfo2.Reward;
			}
		}
		return 0;
	}

	public static ConfigDataDiceTableRewardInfo GetNextItem(int _1, int _1, int _1, out int _1, out bool _1)
	{
		if (!m_activitList.TryGetValue(_1, out var value))
		{
			_1 = 0;
			_1 = false;
			return null;
		}
		int num = value.DiceRewardInfos.Length;
		if (_1 + _1 >= num)
		{
			_1 = (_1 + _1) % num;
			_1 = true;
		}
		else
		{
			_1 += _1;
			_1 = false;
		}
		return value.DiceRewardInfos[_1];
	}

	public static bool IsLuckyItem(int _1, int _1)
	{
		if (!m_activitList.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.LuckItemIds.IndexOf(_1) >= 0;
	}

	public static IEnumerable<ItemInfo> GetDiceConsumeItemInfos(int _1)
	{
		if (!m_activitList.TryGetValue(_1, out var value))
		{
			return Enumerable.Empty<ItemInfo>();
		}
		return value.DiceConsumeItemInfos;
	}

	public static void ClearConfigDataCacheForGM()
	{
		m_activitList.Clear();
	}
}
