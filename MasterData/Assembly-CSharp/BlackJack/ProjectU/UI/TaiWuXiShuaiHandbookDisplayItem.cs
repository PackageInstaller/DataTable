using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiHandbookDisplayItem
{
	private bool m_runtimeHandbookInfoResolved;

	private bool m_hasRuntimeHandbookInfo;

	private TaiWuXiShuaiHandbookInfo m_runtimeHandbookInfo;

	public TaiWuXiShuaiHandbookKey Key { get; private set; }

	public TaiWuXiShuaiHandbookDisplayItem(TaiWuXiShuaiHandbookKey _1)
	{
		Key = _1;
	}

	public TaiWuXiShuaiHandbookDisplayItem(TaiWuXiShuaiHandbookKey _1, TaiWuXiShuaiHandbookInfo _1)
		: this(_1)
	{
		SetRuntimeHandbookInfo(_1, _1: true);
	}

	public TaiWuXiShuaiHandbookDisplayItem(TaiWuXiShuaiHandbookKey _1, TaiWuXiShuaiHandbookInfo _1, bool _1)
		: this(_1)
	{
		SetRuntimeHandbookInfo(_1, _1);
	}

	public int GetGrade()
	{
		if (m_hasRuntimeHandbookInfo && m_runtimeHandbookInfo.Grade > 0)
		{
			return m_runtimeHandbookInfo.Grade;
		}
		if (Key.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(Key.ColorId);
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(Key.PartId);
			return Math.Max(configDataTaiWuXiShuaiCricketNormalColorInfo?.Grade ?? 0, configDataTaiWuXiShuaiCricketPartInfo?.Grade ?? 0);
		}
		if (Key.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(Key.SpecialId)?.Grade ?? 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(Key.SpecialId)?.Grade ?? 0;
	}

	public int GetSortId()
	{
		if (Key.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			return Key.ColorId * 100000 + Key.PartId;
		}
		return (int)Key.CricketType * 1000000 + Key.SpecialId;
	}

	public string GetName()
	{
		if (Key.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(Key.ColorId);
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(Key.PartId);
			if (configDataTaiWuXiShuaiCricketNormalColorInfo == null && configDataTaiWuXiShuaiCricketPartInfo == null)
			{
				return string.Empty;
			}
			return TaiWuXiShuaiUIUtility.GetNormalCricketName(configDataTaiWuXiShuaiCricketNormalColorInfo, configDataTaiWuXiShuaiCricketPartInfo, string.Empty, string.Empty);
		}
		if (Key.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(Key.SpecialId);
			if (configDataTaiWuXiShuaiTrueColorCricketInfo != null)
			{
				return configDataTaiWuXiShuaiTrueColorCricketInfo.TrueColorName;
			}
			return string.Empty;
		}
		ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(Key.SpecialId);
		if (configDataTaiWuXiShuaiRareCricketInfo != null)
		{
			return configDataTaiWuXiShuaiRareCricketInfo.RareCricketName;
		}
		return string.Empty;
	}

	public string GetIconPath()
	{
		if (Key.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(Key.PartId);
			if (configDataTaiWuXiShuaiCricketPartInfo != null)
			{
				return configDataTaiWuXiShuaiCricketPartInfo.CricketIcon;
			}
			return string.Empty;
		}
		if (Key.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(Key.SpecialId);
			if (configDataTaiWuXiShuaiTrueColorCricketInfo != null)
			{
				return configDataTaiWuXiShuaiTrueColorCricketInfo.CricketIcon;
			}
			return string.Empty;
		}
		ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(Key.SpecialId);
		if (configDataTaiWuXiShuaiRareCricketInfo != null)
		{
			return configDataTaiWuXiShuaiRareCricketInfo.CricketIcon;
		}
		return string.Empty;
	}

	public string GetPoemText()
	{
		if (Key.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(Key.PartId);
			if (configDataTaiWuXiShuaiCricketPartInfo != null)
			{
				return configDataTaiWuXiShuaiCricketPartInfo.PoemText;
			}
			return string.Empty;
		}
		if (Key.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(Key.SpecialId);
			if (configDataTaiWuXiShuaiTrueColorCricketInfo != null)
			{
				return configDataTaiWuXiShuaiTrueColorCricketInfo.PoemText;
			}
			return string.Empty;
		}
		ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(Key.SpecialId);
		if (configDataTaiWuXiShuaiRareCricketInfo != null)
		{
			return configDataTaiWuXiShuaiRareCricketInfo.PoemText;
		}
		return string.Empty;
	}

	public bool TryGetRuntimeHandbookInfo(int _1, out TaiWuXiShuaiHandbookInfo _1)
	{
		if (m_runtimeHandbookInfoResolved)
		{
			_1 = m_runtimeHandbookInfo;
			return m_hasRuntimeHandbookInfo;
		}
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024cZD(_1);
		if (taiWuXiShuaiEntryInfo?.HandbookInfos != null)
		{
			foreach (TaiWuXiShuaiHandbookInfo handbookInfo in taiWuXiShuaiEntryInfo.HandbookInfos)
			{
				if (TaiWuXiShuaiHandbookKey.FromHandbookInfo(handbookInfo).Equals(Key))
				{
					SetRuntimeHandbookInfo(handbookInfo, _1: true);
					_1 = m_runtimeHandbookInfo;
					return true;
				}
			}
		}
		SetRuntimeHandbookInfo(default, _1: false);
		_1 = default;
		return false;
	}

	private void SetRuntimeHandbookInfo(TaiWuXiShuaiHandbookInfo _1, bool _1)
	{
		m_runtimeHandbookInfoResolved = true;
		m_hasRuntimeHandbookInfo = _1;
		m_runtimeHandbookInfo = _1;
	}
}
