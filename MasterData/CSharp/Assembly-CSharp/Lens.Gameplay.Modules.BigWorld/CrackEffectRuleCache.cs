using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CrackEffectRuleCache
{
	private struct WeightItem
	{
		public int jumpCount;

		public int weight;
	}

	private class RuleKey : IEquatable<RuleKey>
	{
		public int min;

		public int max;

		public int result;

		public bool Equals(RuleKey other)
		{
			if (other != null && min == other.min && max == other.max)
			{
				return result == other.result;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as RuleKey);
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(min, max, result);
		}
	}

	private readonly Dictionary<RuleKey, List<WeightItem>> m_RuleMap = new Dictionary<RuleKey, List<WeightItem>>();

	private readonly List<(int min, int max)> m_Ranges = new List<(int, int)>();

	public bool BuildRuleCache(string config)
	{
		m_RuleMap.Clear();
		m_Ranges.Clear();
		if (string.IsNullOrWhiteSpace(config))
		{
			return false;
		}
		string[] array = config.Split(';', StringSplitOptions.RemoveEmptyEntries);
		HashSet<string> hashSet = new HashSet<string>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string text = array2[i].Trim();
			if (text.Length != 0)
			{
				string[] array3 = text.Split('|');
				if (array3.Length != 3)
				{
					MJLog.LogError("[CrackRule] 配置格式错误(应为 区间|成败|权重串): {0}", text, ELogModule.PetCatch);
					return false;
				}
				if (!TryParseRange(array3[0].Trim(), out var min, out var max))
				{
					MJLog.LogError("[CrackRule] 区间格式错误: {0}", array3[0], ELogModule.PetCatch);
					return false;
				}
				if (!int.TryParse(array3[1].Trim(), out var result) || (result != 0 && result != 1))
				{
					MJLog.LogError("[CrackRule] 成败标记错误(应为0/1): {0}", array3[1], ELogModule.PetCatch);
					return false;
				}
				if (!TryParseWeightList(array3[2].Trim(), out var list))
				{
					MJLog.LogError("[CrackRule] 权重串格式错误: {0}", array3[2], ELogModule.PetCatch);
					return false;
				}
				RuleKey key = new RuleKey
				{
					min = min,
					max = max,
					result = result
				};
				if (m_RuleMap.ContainsKey(key))
				{
					MJLog.LogError("[CrackRule] 重复配置: [{0}-{1})|{2}", min, max, result, ELogModule.PetCatch);
					return false;
				}
				m_RuleMap.Add(key, list);
				string item = $"{min}-{max}";
				if (!hashSet.Contains(item))
				{
					hashSet.Add(item);
					m_Ranges.Add((min, max));
				}
			}
		}
		m_Ranges.Sort(((int min, int max) a, (int min, int max) b) => a.min.CompareTo(b.min));
		return true;
	}

	public bool TryPickPlayIndex(float successRate, int serverResult, int randomValue, out int playIndex)
	{
		playIndex = 1;
		if (serverResult != 0 && serverResult != 1)
		{
			return false;
		}
		if (m_Ranges.Count == 0)
		{
			return false;
		}
		int num = Mathf.Clamp(Mathf.FloorToInt(successRate), 0, 100);
		int num2 = -1;
		int max = -1;
		for (int i = 0; i < m_Ranges.Count; i++)
		{
			(int, int) tuple = m_Ranges.get_Item(i);
			if (num >= tuple.Item1 && num < tuple.Item2)
			{
				(num2, max) = tuple;
				break;
			}
		}
		if (num2 < 0 && num == 100)
		{
			for (int j = 0; j < m_Ranges.Count; j++)
			{
				(int, int) tuple3 = m_Ranges.get_Item(j);
				if (tuple3.Item1 == 100)
				{
					(num2, max) = tuple3;
					break;
				}
			}
		}
		if (num2 < 0)
		{
			return false;
		}
		RuleKey key = new RuleKey
		{
			min = num2,
			max = max,
			result = serverResult
		};
		if (!m_RuleMap.TryGetValue(key, out var value) || value == null || value.Count == 0)
		{
			return false;
		}
		int num3 = 0;
		for (int k = 0; k < value.Count; k++)
		{
			num3 += value.get_Item(k).weight;
		}
		if (num3 <= 0)
		{
			return false;
		}
		int num4 = Mathf.Abs(randomValue) % num3 + 1;
		int num5 = 0;
		for (int l = 0; l < value.Count; l++)
		{
			num5 += value.get_Item(l).weight;
			if (num4 <= num5)
			{
				playIndex = value.get_Item(l).jumpCount;
				return true;
			}
		}
		List<WeightItem> list = value;
		playIndex = list.get_Item(list.Count - 1).jumpCount;
		return true;
	}

	private bool TryParseRange(string text, out int min, out int max)
	{
		min = (max = 0);
		if (text.Contains("-"))
		{
			string[] array = text.Split('-', StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 2)
			{
				return false;
			}
			if (!int.TryParse(array[0].Trim(), out min))
			{
				return false;
			}
			if (!int.TryParse(array[1].Trim(), out max))
			{
				return false;
			}
			if (max <= min)
			{
				return false;
			}
			return true;
		}
		if (!int.TryParse(text.Trim(), out min))
		{
			return false;
		}
		max = min + 1;
		return true;
	}

	private bool TryParseWeightList(string text, out List<WeightItem> list)
	{
		list = new List<WeightItem>();
		string[] array = text.Split(',', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Trim().Split('#');
			if (array2.Length != 2)
			{
				return false;
			}
			if (!int.TryParse(array2[0].Trim(), out var result))
			{
				return false;
			}
			if (!int.TryParse(array2[1].Trim(), out var result2))
			{
				return false;
			}
			if (result <= 0 || result2 <= 0)
			{
				return false;
			}
			list.Add(new WeightItem
			{
				jumpCount = result,
				weight = result2
			});
		}
		return list.Count > 0;
	}
}
