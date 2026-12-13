using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FaBaoDataContainerBase : IFaBaoDataContainerBase
{
	protected FaBaoDataSectionBase m_dsBase;

	public virtual void _0024lZd(FaBaoDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public FaBaoInfo _0024cRe(int _1)
	{
		return m_dsBase._0024mQc(_1);
	}

	public bool _0024CRe(FaBaoInfo _1)
	{
		return m_dsBase._0024KQc(_1);
	}

	public bool _0024dRe(FaBaoInfo _1)
	{
		return m_dsBase._0024lQc(_1);
	}

	public bool _0024DRe(int _1)
	{
		return m_dsBase._0024LQc(_1);
	}

	public IEnumerable<FaBaoInfo> _0024eRe()
	{
		return m_dsBase._0024MQc();
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024ERe()
	{
		return m_dsBase.m_fabaoLinbaoHandBooks.Values;
	}

	public FaBaoLinbaoHandBookInfo _0024fRe(int _1)
	{
		if (!m_dsBase.m_fabaoLinbaoHandBooks.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024FRe(int _1, int _1)
	{
		if (_0024fRe(_1) == null)
		{
			FaBaoLinbaoHandBookInfo value = new FaBaoLinbaoHandBookInfo(_1, _1);
			m_dsBase.m_fabaoLinbaoHandBooks.Add(_1, value);
			m_dsBase._0024scd();
		}
	}

	public void _0024gRe(int _1, int _1)
	{
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = _0024fRe(_1);
		if (faBaoLinbaoHandBookInfo != null)
		{
			faBaoLinbaoHandBookInfo.LinbaoId = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024GRe(int _1, int _1)
	{
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = _0024fRe(_1);
		if (faBaoLinbaoHandBookInfo != null)
		{
			faBaoLinbaoHandBookInfo.FaBaoId = _1;
		}
	}

	public ConfigDataFaBaoCarry _0024hRe()
	{
		if (m_dsBase.CurCarryInfo == null)
		{
			ConfigDataFaBaoCarryProcessInfo defaultCarryProcess = ConfigDataFaBaoCarryProcessInfo.GetDefaultCarryProcess();
			m_dsBase.CurCarryInfo = new FaBaoCarryInfo
			{
				CarryId = defaultCarryProcess.ID
			};
			m_dsBase._0024scd();
		}
		ConfigDataFaBaoCarryProcessInfo processOfCarryId = ConfigDataFaBaoCarryProcessInfo.GetProcessOfCarryId(m_dsBase.CurCarryInfo.CarryId);
		if (processOfCarryId == null)
		{
			DebugUtility._0024Pdb("[FaBao] GetProcessOfCarryId:{0} is null", m_dsBase.CurCarryInfo.CarryId);
		}
		return processOfCarryId?.CarryInfo;
	}

	public void _0024HRe(ConfigDataFaBaoCarry _1)
	{
		if (_1 != null)
		{
			if (m_dsBase.CurCarryInfo == null)
			{
				ConfigDataFaBaoCarryProcessInfo defaultCarryProcess = ConfigDataFaBaoCarryProcessInfo.GetDefaultCarryProcess();
				m_dsBase.CurCarryInfo = new FaBaoCarryInfo
				{
					CarryId = defaultCarryProcess.ID
				};
			}
			m_dsBase.CurCarryInfo.CarryId = _1.CarryId;
			m_dsBase._0024scd();
		}
	}

	public int _0024iRe(int _1)
	{
		if (m_dsBase.CurCarryInfo == null)
		{
			return 0;
		}
		_1--;
		if (_1 < 0 || _1 >= m_dsBase.CurCarryInfo.FaBaoIds.Count)
		{
			return 0;
		}
		return m_dsBase.CurCarryInfo.FaBaoIds.get_Item(_1);
	}

	public void _0024IRe(int _1, int _1)
	{
		if (m_dsBase.CurCarryInfo == null)
		{
			return;
		}
		_1--;
		if (_1 >= 0)
		{
			while (m_dsBase.CurCarryInfo.FaBaoIds.Count <= _1)
			{
				m_dsBase.CurCarryInfo.FaBaoIds.Add(0);
			}
			if (m_dsBase.CurCarryInfo.FaBaoIds.get_Item(_1) != _1)
			{
				m_dsBase.CurCarryInfo.FaBaoIds.set_Item(_1, _1);
				m_dsBase._0024scd();
			}
		}
	}

	public IEnumerable<FaBaoModeLimitOpenInfo> _0024jRe()
	{
		return m_dsBase._0024oQc().Values;
	}

	public void _0024JRe(FaBaoModeLimitOpenInfo _1)
	{
		if (_1 != null)
		{
			m_dsBase._0024oQc().set_Item(_1.ModeType, _1);
			m_dsBase._0024scd();
		}
	}

	public FaBaoModeLimitOpenInfo _0024kRe(FaBaoActivityModeType _1)
	{
		Dictionary<FaBaoActivityModeType, FaBaoModeLimitOpenInfo> dictionary = m_dsBase._0024oQc();
		FaBaoModeLimitOpenInfo value = null;
		if (!dictionary.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public void _0024KRe(FaBaoActivityModeType _1)
	{
		if (m_dsBase._0024oQc().Remove(_1))
		{
			m_dsBase._0024scd();
		}
	}

	public void _0024lRe()
	{
		m_dsBase._0024oQc().Clear();
		m_dsBase._0024scd();
	}

	public void _0024LRe(int _1, ConfigDataFaBaoSoulSlotInfo _1)
	{
		FaBaoInfo faBaoInfo = _0024cRe(_1);
		if (faBaoInfo != null && _1 != null)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = FaBaoSoulSlotInfo._0024Yhb(_1.ID);
			faBaoInfo.SoulSlotInfos.set_Item(faBaoSoulSlotInfo.SlotId, faBaoSoulSlotInfo);
			m_dsBase._0024nQc(faBaoInfo);
		}
	}
}
