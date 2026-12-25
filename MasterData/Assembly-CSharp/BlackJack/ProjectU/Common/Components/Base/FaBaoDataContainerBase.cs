using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FaBaoDataContainerBase : IFaBaoDataContainerBase
{
	protected FaBaoDataSectionBase m_dsBase;

	public virtual void _0024KFD(FaBaoDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public FaBaoInfo _0024lze(int p1)
	{
		return m_dsBase._0024cwc(p1);
	}

	public bool _0024Lze(FaBaoInfo p1)
	{
		return m_dsBase._0024Awc(p1);
	}

	public bool _0024mze(FaBaoInfo p1)
	{
		return m_dsBase._0024bwc(p1);
	}

	public bool _0024Mze(int p1)
	{
		return m_dsBase._0024Bwc(p1);
	}

	public IEnumerable<FaBaoInfo> _0024nze()
	{
		return m_dsBase._0024Cwc();
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024Nze()
	{
		return m_dsBase.m_fabaoLinbaoHandBooks.Values;
	}

	public FaBaoLinbaoHandBookInfo _0024oze(int p1)
	{
		if (!m_dsBase.m_fabaoLinbaoHandBooks.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024Oze(int p1, int p2)
	{
		if (_0024oze(p1) == null)
		{
			FaBaoLinbaoHandBookInfo value = new FaBaoLinbaoHandBookInfo(p1, p2);
			m_dsBase.m_fabaoLinbaoHandBooks.Add(p1, value);
			m_dsBase._0024wHd();
		}
	}

	public void _0024pze(int p1, int p2)
	{
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = _0024oze(p1);
		if (faBaoLinbaoHandBookInfo != null)
		{
			faBaoLinbaoHandBookInfo.LinbaoId = p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024Pze(int p1, int p2)
	{
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = _0024oze(p1);
		if (faBaoLinbaoHandBookInfo != null)
		{
			faBaoLinbaoHandBookInfo.FaBaoId = p2;
		}
	}

	public ConfigDataFaBaoCarry _0024qze()
	{
		if (m_dsBase.CurCarryInfo == null)
		{
			ConfigDataFaBaoCarryProcessInfo defaultCarryProcess = ConfigDataFaBaoCarryProcessInfo.GetDefaultCarryProcess();
			m_dsBase.CurCarryInfo = new FaBaoCarryInfo
			{
				CarryId = defaultCarryProcess.ID
			};
			m_dsBase._0024wHd();
		}
		ConfigDataFaBaoCarryProcessInfo processOfCarryId = ConfigDataFaBaoCarryProcessInfo.GetProcessOfCarryId(m_dsBase.CurCarryInfo.CarryId);
		if (processOfCarryId == null)
		{
			DebugUtility._0024WDb("[FaBao] GetProcessOfCarryId:{0} is null", m_dsBase.CurCarryInfo.CarryId);
		}
		return processOfCarryId?.CarryInfo;
	}

	public void _0024Qze(ConfigDataFaBaoCarry p1)
	{
		if (p1 != null)
		{
			if (m_dsBase.CurCarryInfo == null)
			{
				ConfigDataFaBaoCarryProcessInfo defaultCarryProcess = ConfigDataFaBaoCarryProcessInfo.GetDefaultCarryProcess();
				m_dsBase.CurCarryInfo = new FaBaoCarryInfo
				{
					CarryId = defaultCarryProcess.ID
				};
			}
			m_dsBase.CurCarryInfo.CarryId = p1.CarryId;
			m_dsBase._0024wHd();
		}
	}

	public int _0024rze(int p1)
	{
		if (m_dsBase.CurCarryInfo == null)
		{
			return 0;
		}
		p1--;
		if (p1 < 0 || p1 >= m_dsBase.CurCarryInfo.FaBaoIds.Count)
		{
			return 0;
		}
		return m_dsBase.CurCarryInfo.FaBaoIds.get_Item(p1);
	}

	public void _0024Rze(int p1, int p2)
	{
		if (m_dsBase.CurCarryInfo == null)
		{
			return;
		}
		p1--;
		if (p1 >= 0)
		{
			while (m_dsBase.CurCarryInfo.FaBaoIds.Count <= p1)
			{
				m_dsBase.CurCarryInfo.FaBaoIds.Add(0);
			}
			if (m_dsBase.CurCarryInfo.FaBaoIds.get_Item(p1) != p2)
			{
				m_dsBase.CurCarryInfo.FaBaoIds.set_Item(p1, p2);
				m_dsBase._0024wHd();
			}
		}
	}

	public IEnumerable<FaBaoModeLimitOpenInfo> _0024sze()
	{
		return m_dsBase._0024ewc().Values;
	}

	public void _0024Sze(FaBaoModeLimitOpenInfo p1)
	{
		if (p1 != null)
		{
			m_dsBase._0024ewc().set_Item(p1.ModeType, p1);
			m_dsBase._0024wHd();
		}
	}

	public FaBaoModeLimitOpenInfo _0024tze(FaBaoActivityModeType p1)
	{
		Dictionary<FaBaoActivityModeType, FaBaoModeLimitOpenInfo> dictionary = m_dsBase._0024ewc();
		FaBaoModeLimitOpenInfo value = null;
		if (!dictionary.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	public void _0024Tze(FaBaoActivityModeType p1)
	{
		if (m_dsBase._0024ewc().Remove(p1))
		{
			m_dsBase._0024wHd();
		}
	}

	public void _0024uze()
	{
		m_dsBase._0024ewc().Clear();
		m_dsBase._0024wHd();
	}

	public void _0024Uze(int p1, ConfigDataFaBaoSoulSlotInfo p2)
	{
		FaBaoInfo faBaoInfo = _0024lze(p1);
		if (faBaoInfo != null && p2 != null)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = FaBaoSoulSlotInfo._0024hib(p2.ID);
			faBaoInfo.SoulSlotInfos.set_Item(faBaoSoulSlotInfo.SlotId, faBaoSoulSlotInfo);
			m_dsBase._0024dwc(faBaoInfo);
		}
	}
}
