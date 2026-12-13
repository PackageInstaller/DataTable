using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class WuDaoCupDataContainerBase : IWuDaoCupDataContainerBase
{
	protected WuDaoCupDataSectionBase m_dsBase;

	public virtual void _0024taD(WuDaoCupDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public WuDaoCupEntryInfo _0024EDE(int _1)
	{
		m_dsBase.m_entryInfos.TryGetValue(_1, out var value);
		return value;
	}

	public bool _0024fDE(int _1, int _1)
	{
		return _0024EDE(_1)?.FinishedLevels.Contains(_1) ?? false;
	}

	public WuDaoCupSectPassRecord _0024FDE(int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024EDE(_1);
		if (wuDaoCupEntryInfo == null)
		{
			return null;
		}
		wuDaoCupEntryInfo.PassedSectMax.TryGetValue(_1, out var value);
		return value;
	}

	public bool _0024gDE(int _1, int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024EDE(_1);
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

	public int _0024GDE(int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024EDE(_1);
		if (wuDaoCupEntryInfo == null)
		{
			return 0;
		}
		wuDaoCupEntryInfo.ChampionBySect.TryGetValue(_1, out var value);
		return value;
	}

	public int _0024hDE(int _1)
	{
		return _0024EDE(_1)?.CurrentDifficulty ?? 0;
	}

	public int _0024HDE(int _1)
	{
		return _0024EDE(_1)?.ProsperityLevel ?? 1;
	}

	public void _0024iDE(int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024mPc(_1);
		if (wuDaoCupEntryInfo.CurrentDifficulty != _1)
		{
			wuDaoCupEntryInfo.CurrentDifficulty = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024IDE(int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024EDE(_1);
		if (wuDaoCupEntryInfo != null)
		{
			wuDaoCupEntryInfo._0024hnb();
			m_dsBase._0024scd();
		}
	}

	public void _0024jDE(int _1, int _1, int _1, int _1, int _1, int _1, List<RewardSlotKey> _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024mPc(_1);
		wuDaoCupEntryInfo.FinishedLevels.Add(_1);
		wuDaoCupEntryInfo.ProsperityLevel = _1;
		WuDaoCupSectPassRecord wuDaoCupSectPassRecord = new WuDaoCupSectPassRecord
		{
			SectId = _1,
			Difficulty = _1,
			ProsperityLevel = _1
		};
		if (!wuDaoCupEntryInfo.PassedSectMax.TryGetValue(_1, out var value) || WuDaoCupSectPassRecord._0024inb(value, wuDaoCupSectPassRecord))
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
		m_dsBase._0024scd();
	}

	public void _0024JDE(int _1, int _1, int _1)
	{
		_0024mPc(_1).ChampionBySect.set_Item(_1, _1);
		m_dsBase._0024scd();
	}

	public void _0024kDE(int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024EDE(_1);
		if (wuDaoCupEntryInfo != null && wuDaoCupEntryInfo.ChampionBySect.Remove(_1))
		{
			m_dsBase._0024scd();
		}
	}

	public void _0024KDE(int _1)
	{
		m_dsBase._0024mRc(_1);
	}

	public void _0024lDE()
	{
		m_dsBase._0024MRc();
	}

	public void _0024LDE(int _1)
	{
		_0024mPc(_1);
	}

	protected WuDaoCupEntryInfo _0024mPc(int _1)
	{
		if (!m_dsBase.m_entryInfos.TryGetValue(_1, out var value))
		{
			value = new WuDaoCupEntryInfo
			{
				EntryId = _1
			};
			m_dsBase.m_entryInfos.set_Item(_1, value);
			m_dsBase._0024scd();
		}
		return value;
	}
}
