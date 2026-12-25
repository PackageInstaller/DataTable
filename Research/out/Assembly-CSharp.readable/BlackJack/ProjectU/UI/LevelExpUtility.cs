using System.Collections.Generic;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class LevelExpUtility
{
	public enum EExpType
	{
		Player,
		Character,
		PeakArenaStar
	}

	private static int m_minPlayerLevel;

	private static int m_maxPlayerLevel;

	public static int minPlayerLevel => m_minPlayerLevel;

	public static int maxPlayerLevel => m_maxPlayerLevel;

	static LevelExpUtility()
	{
		m_minPlayerLevel = int.MaxValue;
		m_maxPlayerLevel = int.MinValue;
		foreach (KeyValuePair<int, ConfigDataPlayerLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPlayerLevelInfo())
		{
			m_minPlayerLevel = Mathf.Min(m_minPlayerLevel, item.Value.ID);
			m_maxPlayerLevel = Mathf.Max(m_maxPlayerLevel, item.Value.ID);
		}
	}

	public static int GetDifferenceTotalExp(EExpType p1, int p2, int p3, int p4, int p5)
	{
		return GetTotalExp(p1, p2, p3) - GetTotalExp(p1, p4, p5);
	}

	public static int GetTotalExp(EExpType p1, int p2, int p3)
	{
		for (int i = 0; i < p2; i++)
		{
			p3 += GetLevelExp(p1, i);
		}
		return p3;
	}

	public static void GetLevelExp(EExpType p1, int p2, out int p3, out int p4)
	{
		int maxLevel = GetMaxLevel(p1);
		for (int i = 0; i < maxLevel; i++)
		{
			int levelExp = GetLevelExp(p1, i);
			if (levelExp > p2 || (p2 == 0 && levelExp == 0))
			{
				p3 = i;
				p4 = p2;
				return;
			}
			p2 -= levelExp;
		}
		p3 = maxLevel;
		p4 = p2;
	}

	public static int GetLevelExp(EExpType p1, int p2)
	{
		return p1 switch
		{
			EExpType.Character => GetCharacterLevelExp(p2), 
			EExpType.Player => GetPlayerLevelExp(p2), 
			EExpType.PeakArenaStar => GetPeakArenaStar(p2), 
			_ => 0, 
		};
	}

	public static int GetMaxLevel(EExpType p1)
	{
		return p1 switch
		{
			EExpType.Character => GetCharacterMaxLevel(), 
			EExpType.Player => GetPlayerMaxLevel(), 
			EExpType.PeakArenaStar => GetPeakArenaMaxLevel(), 
			_ => 0, 
		};
	}

	public static int GetCharacterLevelExp(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(p1)?.Exp ?? 0;
	}

	public static int GetPlayerLevelExp(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(p1)?.Exp ?? 0;
	}

	public static int GetPeakArenaStar(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(p1)?.BaselineStar ?? 0;
	}

	public static int GetArenaLevelExp(int p1, int p2)
	{
		foreach (KeyValuePair<int, ConfigDataArenaSeasonLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaSeasonLevelInfo())
		{
			if (item.Value.Season == p1 && item.Value.Level == p2)
			{
				return item.Value.Exp;
			}
		}
		return 0;
	}

	public static int GetPlayerMaxLevel()
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataPlayerLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPlayerLevelInfo())
		{
			if (item.Key > num)
			{
				num = item.Key;
			}
		}
		return num;
	}

	public static int GetCharacterMaxLevel()
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataCharacterLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterLevelInfo())
		{
			if (item.Key > num)
			{
				num = item.Key;
			}
		}
		return num;
	}

	public static int GetMaxArenaLevel(int p1)
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataArenaSeasonLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaSeasonLevelInfo())
		{
			if (item.Value.Season == p1 && item.Key > num)
			{
				num = item.Key;
			}
		}
		return num;
	}

	public static int GetPeakArenaMaxLevel()
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataPeakArenaDanInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaDanInfo())
		{
			if (item.Key > num)
			{
				num = item.Key;
			}
		}
		return num;
	}
}
