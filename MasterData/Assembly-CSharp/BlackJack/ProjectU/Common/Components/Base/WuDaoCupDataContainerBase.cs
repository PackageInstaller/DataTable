using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class WuDaoCupDataContainerBase : IWuDaoCupDataContainerBase
{
	protected WuDaoCupDataSectionBase m_dsBase;

	public virtual void _0024TgD(WuDaoCupDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public WuDaoCupEntryInfo _0024MmE(int p1)
	{
		m_dsBase.m_entryInfos.TryGetValue(p1, out var value);
		return value;
	}

	public bool _0024nmE(int p1, int p2)
	{
		return _0024MmE(p1)?.FinishedLevels.Contains(p2) ?? false;
	}

	public WuDaoCupSectPassRecord _0024NmE(int p1, int p2)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024MmE(p1);
		if (wuDaoCupEntryInfo == null)
		{
			return null;
		}
		wuDaoCupEntryInfo.PassedSectMax.TryGetValue(p2, out var value);
		return value;
	}

	public bool _0024omE(int p1, int p2, int p3)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024MmE(p1);
		if (wuDaoCupEntryInfo == null)
		{
			return false;
		}
		RewardSlotKey item = new RewardSlotKey
		{
			Difficulty = p2,
			ProsperityId = p3
		};
		return wuDaoCupEntryInfo.RewardedSlots.Contains(item);
	}

	public int _0024OmE(int p1, int p2)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024MmE(p1);
		if (wuDaoCupEntryInfo == null)
		{
			return 0;
		}
		wuDaoCupEntryInfo.ChampionBySect.TryGetValue(p2, out var value);
		return value;
	}

	public int _0024pmE(int p1)
	{
		return _0024MmE(p1)?.CurrentDifficulty ?? 0;
	}

	public int _0024PmE(int p1)
	{
		return _0024MmE(p1)?.ProsperityLevel ?? 1;
	}

	public void _0024qmE(int p1, int p2)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024cvc(p1);
		if (wuDaoCupEntryInfo.CurrentDifficulty != p2)
		{
			wuDaoCupEntryInfo.CurrentDifficulty = p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024QmE(int p1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024MmE(p1);
		if (wuDaoCupEntryInfo != null)
		{
			wuDaoCupEntryInfo._0024QNb();
			m_dsBase._0024wHd();
		}
	}

	public void _0024rmE(int p1, int p2, int p3, int p4, int p5, int p6, List<RewardSlotKey> p7)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024cvc(p1);
		wuDaoCupEntryInfo.FinishedLevels.Add(p2);
		wuDaoCupEntryInfo.ProsperityLevel = p6;
		WuDaoCupSectPassRecord wuDaoCupSectPassRecord = new WuDaoCupSectPassRecord
		{
			SectId = p3,
			Difficulty = p4,
			ProsperityLevel = p5
		};
		if (!wuDaoCupEntryInfo.PassedSectMax.TryGetValue(p3, out var value) || WuDaoCupSectPassRecord._0024RNb(value, wuDaoCupSectPassRecord))
		{
			wuDaoCupEntryInfo.PassedSectMax.set_Item(p3, wuDaoCupSectPassRecord);
		}
		if (p7 != null)
		{
			foreach (RewardSlotKey item in p7)
			{
				wuDaoCupEntryInfo.RewardedSlots.Add(item);
			}
		}
		m_dsBase._0024wHd();
	}

	public void _0024RmE(int p1, int p2, int p3)
	{
		_0024cvc(p1).ChampionBySect.set_Item(p2, p3);
		m_dsBase._0024wHd();
	}

	public void _0024smE(int p1, int p2)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024MmE(p1);
		if (wuDaoCupEntryInfo != null && wuDaoCupEntryInfo.ChampionBySect.Remove(p2))
		{
			m_dsBase._0024wHd();
		}
	}

	public void _0024SmE(int p1)
	{
		m_dsBase._0024dxc(p1);
	}

	public void _0024tmE()
	{
		m_dsBase._0024Dxc();
	}

	public void _0024TmE(int p1)
	{
		_0024cvc(p1);
	}

	protected WuDaoCupEntryInfo _0024cvc(int p1)
	{
		if (!m_dsBase.m_entryInfos.TryGetValue(p1, out var value))
		{
			value = new WuDaoCupEntryInfo
			{
				EntryId = p1
			};
			m_dsBase.m_entryInfos.set_Item(p1, value);
			m_dsBase._0024wHd();
		}
		return value;
	}
}
