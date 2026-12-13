using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class WuDaoCupDataContainerBase : IWuDaoCupDataContainerBase
{
	protected WuDaoCupDataSectionBase m_dsBase;

	public virtual void _0024RfD(WuDaoCupDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public WuDaoCupEntryInfo _0024vKE(int _1)
	{
		m_dsBase.m_entryInfos.TryGetValue(_1, out var value);
		return value;
	}

	public bool _0024VKE(int _1, int _1)
	{
		return _0024vKE(_1)?.FinishedLevels.Contains(_1) ?? false;
	}

	public WuDaoCupSectPassRecord _0024wKE(int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024vKE(_1);
		if (wuDaoCupEntryInfo == null)
		{
			return null;
		}
		wuDaoCupEntryInfo.PassedSectMax.TryGetValue(_1, out var value);
		return value;
	}

	public bool _0024WKE(int _1, int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024vKE(_1);
		if (wuDaoCupEntryInfo == null)
		{
			return false;
		}
		RewardSlotKey item = new RewardSlotKey
		{
			Difficulty = _1,
			ProsperityId = _1
		};
		return wuDaoCupEntryInfo.RewardedSlots.Contains(item);
	}

	public int _0024xKE(int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024vKE(_1);
		if (wuDaoCupEntryInfo == null)
		{
			return 0;
		}
		wuDaoCupEntryInfo.ChampionBySect.TryGetValue(_1, out var value);
		return value;
	}

	public int _0024XKE(int _1)
	{
		return _0024vKE(_1)?.CurrentDifficulty ?? 0;
	}

	public int _0024yKE(int _1)
	{
		return _0024vKE(_1)?.ProsperityLevel ?? 1;
	}

	public void _0024YKE(int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024huc(_1);
		if (wuDaoCupEntryInfo.CurrentDifficulty != _1)
		{
			wuDaoCupEntryInfo.CurrentDifficulty = _1;
			m_dsBase._0024uGd();
		}
	}

	public void _0024zKE(int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024vKE(_1);
		if (wuDaoCupEntryInfo != null)
		{
			wuDaoCupEntryInfo._0024Knb();
			m_dsBase._0024uGd();
		}
	}

	public void _0024ZKE(int _1, int _1, int _1, int _1, int _1, int _1, List<RewardSlotKey> _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024huc(_1);
		wuDaoCupEntryInfo.FinishedLevels.Add(_1);
		wuDaoCupEntryInfo.ProsperityLevel = _1;
		WuDaoCupSectPassRecord wuDaoCupSectPassRecord = new WuDaoCupSectPassRecord
		{
			SectId = _1,
			Difficulty = _1,
			ProsperityLevel = _1
		};
		if (!wuDaoCupEntryInfo.PassedSectMax.TryGetValue(_1, out var value) || WuDaoCupSectPassRecord._0024Lnb(value, wuDaoCupSectPassRecord))
		{
			wuDaoCupEntryInfo.PassedSectMax.set_Item(_1, wuDaoCupSectPassRecord);
		}
		if (_1 != null)
		{
			foreach (RewardSlotKey item in _1)
			{
				wuDaoCupEntryInfo.RewardedSlots.Add(item);
			}
		}
		m_dsBase._0024uGd();
	}

	public void _0024alE(int _1, int _1, int _1)
	{
		_0024huc(_1).ChampionBySect.set_Item(_1, _1);
		m_dsBase._0024uGd();
	}

	public void _0024AlE(int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024vKE(_1);
		if (wuDaoCupEntryInfo != null && wuDaoCupEntryInfo.ChampionBySect.Remove(_1))
		{
			m_dsBase._0024uGd();
		}
	}

	public void _0024blE(int _1)
	{
		m_dsBase._0024iwc(_1);
	}

	public void _0024BlE()
	{
		m_dsBase._0024Iwc();
	}

	public void _0024clE(int _1)
	{
		_0024huc(_1);
	}

	protected WuDaoCupEntryInfo _0024huc(int _1)
	{
		if (!m_dsBase.m_entryInfos.TryGetValue(_1, out var value))
		{
			value = new WuDaoCupEntryInfo
			{
				EntryId = _1
			};
			m_dsBase.m_entryInfos.set_Item(_1, value);
			m_dsBase._0024uGd();
		}
		return value;
	}
}
