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

	public static int GetDifferenceTotalExp(EExpType _1, int _1, int _1, int _1, int _1)
	{
		return GetTotalExp(_1, _1, _1) - GetTotalExp(_1, _1, _1);
	}

	public static int GetTotalExp(EExpType _1, int _1, int _1)
	{
		for (int i = 0; i < _1; i++)
		{
			_1 += GetLevelExp(_1, i);
		}
		return _1;
	}

	public static void GetLevelExp(EExpType _1, int _1, out int _1, out int _1)
	{
		int maxLevel = GetMaxLevel(_1);
		for (int i = 0; i < maxLevel; i++)
		{
			int levelExp = GetLevelExp(_1, i);
			if (levelExp > _1 || (_1 == 0 && levelExp == 0))
			{
				_1 = i;
				_1 = _1;
				return;
			}
			_1 -= levelExp;
		}
		_1 = maxLevel;
		_1 = _1;
	}

	public static int GetLevelExp(EExpType _1, int _1)
	{
		return _1 switch
		{
			EExpType.Character => GetCharacterLevelExp(_1), 
			EExpType.Player => GetPlayerLevelExp(_1), 
			EExpType.PeakArenaStar => GetPeakArenaStar(_1), 
			_ => 0, 
		};
	}

	public static int GetMaxLevel(EExpType _1)
	{
		return _1 switch
		{
			EExpType.Character => GetCharacterMaxLevel(), 
			EExpType.Player => GetPlayerMaxLevel(), 
			EExpType.PeakArenaStar => GetPeakArenaMaxLevel(), 
			_ => 0, 
		};
	}

	public static int GetCharacterLevelExp(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(_1)?.Exp ?? 0;
	}

	public static int GetPlayerLevelExp(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_1)?.Exp ?? 0;
	}

	public static int GetPeakArenaStar(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(_1)?.BaselineStar ?? 0;
	}

	public static int GetArenaLevelExp(int _1, int _1)
	{
		foreach (KeyValuePair<int, ConfigDataArenaSeasonLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaSeasonLevelInfo())
		{
			if (item.Value.Season == _1 && item.Value.Level == _1)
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

	public static int GetMaxArenaLevel(int _1)
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataArenaSeasonLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaSeasonLevelInfo())
		{
			if (item.Value.Season == _1 && item.Key > num)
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
