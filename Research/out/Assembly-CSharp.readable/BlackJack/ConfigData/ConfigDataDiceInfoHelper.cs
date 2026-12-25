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

	public static void AddDiceActivity(ConfigDataDiceTableSetting p1)
	{
		int activityID = p1.ActivityID;
		if (activityID != 0)
		{
			DiceActivityInfo diceActivityInfo = new DiceActivityInfo();
			diceActivityInfo.DiceConsumeItemInfos.AddRange(p1.DiceConsumeItemInfos);
			m_activitList.Add(activityID, diceActivityInfo);
		}
	}

	public static void AddDiceAroundReward(ConfigDataDiceAroundRewardInfo p1)
	{
		int operationID = p1.OperationID;
		if (m_activitList.TryGetValue(operationID, out var value))
		{
			value.AroundRewardInfos.Add(p1.Around, p1);
		}
	}

	public static void AddDiceReward(int p1, ConfigDataDiceTableRewardInfo p2, int p3)
	{
		int operationID = p2.OperationID;
		if (m_activitList.TryGetValue(operationID, out var value))
		{
			if (value.DiceRewardInfos == null)
			{
				value.DiceRewardInfos = new ConfigDataDiceTableRewardInfo[p3];
			}
			value.DiceRewardInfos[p1] = p2;
		}
	}

	public static void AddDiceLuckItem(int p1, int p2)
	{
		if (m_activitList.TryGetValue(p1, out var value))
		{
			value.LuckItemIds.Add(p2);
		}
	}

	public static ConfigDataDiceAroundRewardInfo GetAroundRewardInfo(int p1, int p2)
	{
		if (!m_activitList.TryGetValue(p1, out var value))
		{
			return null;
		}
		if (!value.AroundRewardInfos.TryGetValue(p2, out var value2))
		{
			return null;
		}
		return value2;
	}

	public static bool IsActivityValid(int p1)
	{
		return m_activitList.ContainsKey(p1);
	}

	public static int GetNextLuckyItem(int p1, int p2, out int p3, out int p4, out bool p5)
	{
		p3 = 0;
		p4 = 0;
		p5 = false;
		if (!m_activitList.TryGetValue(p1, out var value))
		{
			return 0;
		}
		int num = value.DiceRewardInfos.Length;
		if (p2 >= num)
		{
			p2 %= num;
		}
		for (int i = p2 + 1; i < num; i++)
		{
			p3++;
			ConfigDataDiceTableRewardInfo configDataDiceTableRewardInfo = value.DiceRewardInfos[i];
			if (configDataDiceTableRewardInfo.IsLuckyItem == 1)
			{
				p4 = configDataDiceTableRewardInfo.SlotIndex;
				return configDataDiceTableRewardInfo.Reward;
			}
		}
		for (int j = 0; j <= p2; j++)
		{
			p3++;
			ConfigDataDiceTableRewardInfo configDataDiceTableRewardInfo2 = value.DiceRewardInfos[j];
			if (configDataDiceTableRewardInfo2.IsLuckyItem == 1)
			{
				p4 = configDataDiceTableRewardInfo2.SlotIndex;
				p5 = true;
				return configDataDiceTableRewardInfo2.Reward;
			}
		}
		return 0;
	}

	public static ConfigDataDiceTableRewardInfo GetNextItem(int p1, int p2, int p3, out int p4, out bool p5)
	{
		if (!m_activitList.TryGetValue(p1, out var value))
		{
			p4 = 0;
			p5 = false;
			return null;
		}
		int num = value.DiceRewardInfos.Length;
		if (p2 + p3 >= num)
		{
			p4 = (p2 + p3) % num;
			p5 = true;
		}
		else
		{
			p4 = p2 + p3;
			p5 = false;
		}
		return value.DiceRewardInfos[p4];
	}

	public static bool IsLuckyItem(int p1, int p2)
	{
		if (!m_activitList.TryGetValue(p1, out var value))
		{
			return false;
		}
		return value.LuckItemIds.IndexOf(p2) >= 0;
	}

	public static IEnumerable<ItemInfo> GetDiceConsumeItemInfos(int p1)
	{
		if (!m_activitList.TryGetValue(p1, out var value))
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
