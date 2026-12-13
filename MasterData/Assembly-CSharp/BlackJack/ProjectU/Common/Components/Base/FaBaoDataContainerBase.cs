using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FaBaoDataContainerBase : IFaBaoDataContainerBase
{
	protected FaBaoDataSectionBase m_dsBase;

	public virtual void _0024IED(FaBaoDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public FaBaoInfo _0024wXe(int _1)
	{
		return m_dsBase._0024hvc(_1);
	}

	public bool _0024WXe(FaBaoInfo _1)
	{
		return m_dsBase._0024Fvc(_1);
	}

	public bool _0024xXe(FaBaoInfo _1)
	{
		return m_dsBase._0024gvc(_1);
	}

	public bool _0024XXe(int _1)
	{
		return m_dsBase._0024Gvc(_1);
	}

	public IEnumerable<FaBaoInfo> _0024yXe()
	{
		return m_dsBase._0024Hvc();
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024YXe()
	{
		return m_dsBase.m_fabaoLinbaoHandBooks.Values;
	}

	public FaBaoLinbaoHandBookInfo _0024zXe(int _1)
	{
		if (!m_dsBase.m_fabaoLinbaoHandBooks.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024ZXe(int _1, int _1)
	{
		if (_0024zXe(_1) == null)
		{
			FaBaoLinbaoHandBookInfo value = new FaBaoLinbaoHandBookInfo(_1, _1);
			m_dsBase.m_fabaoLinbaoHandBooks.Add(_1, value);
			m_dsBase._0024uGd();
		}
	}

	public void _0024aye(int _1, int _1)
	{
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = _0024zXe(_1);
		if (faBaoLinbaoHandBookInfo != null)
		{
			faBaoLinbaoHandBookInfo.LinbaoId = _1;
			m_dsBase._0024uGd();
		}
	}

	public void _0024Aye(int _1, int _1)
	{
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = _0024zXe(_1);
		if (faBaoLinbaoHandBookInfo != null)
		{
			faBaoLinbaoHandBookInfo.FaBaoId = _1;
		}
	}

	public ConfigDataFaBaoCarry _0024bye()
	{
		if (m_dsBase.CurCarryInfo == null)
		{
			ConfigDataFaBaoCarryProcessInfo defaultCarryProcess = ConfigDataFaBaoCarryProcessInfo.GetDefaultCarryProcess();
			m_dsBase.CurCarryInfo = new FaBaoCarryInfo
			{
				CarryId = defaultCarryProcess.ID
			};
			m_dsBase._0024uGd();
		}
		ConfigDataFaBaoCarryProcessInfo processOfCarryId = ConfigDataFaBaoCarryProcessInfo.GetProcessOfCarryId(m_dsBase.CurCarryInfo.CarryId);
		if (processOfCarryId == null)
		{
			DebugUtility._0024rdb("[FaBao] GetProcessOfCarryId:{0} is null", m_dsBase.CurCarryInfo.CarryId);
		}
		return processOfCarryId?.CarryInfo;
	}

	public void _0024Bye(ConfigDataFaBaoCarry _1)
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
			m_dsBase._0024uGd();
		}
	}

	public int _0024cye(int _1)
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

	public void _0024Cye(int _1, int _1)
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
				m_dsBase._0024uGd();
			}
		}
	}

	public IEnumerable<FaBaoModeLimitOpenInfo> _0024dye()
	{
		return m_dsBase._0024jvc().Values;
	}

	public void _0024Dye(FaBaoModeLimitOpenInfo _1)
	{
		if (_1 != null)
		{
			m_dsBase._0024jvc().set_Item(_1.ModeType, _1);
			m_dsBase._0024uGd();
		}
	}

	public FaBaoModeLimitOpenInfo _0024eye(FaBaoActivityModeType _1)
	{
		Dictionary<FaBaoActivityModeType, FaBaoModeLimitOpenInfo> dictionary = m_dsBase._0024jvc();
		FaBaoModeLimitOpenInfo value = null;
		if (!dictionary.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public void _0024Eye(FaBaoActivityModeType _1)
	{
		if (m_dsBase._0024jvc().Remove(_1))
		{
			m_dsBase._0024uGd();
		}
	}

	public void _0024fye()
	{
		m_dsBase._0024jvc().Clear();
		m_dsBase._0024uGd();
	}

	public void _0024Fye(int _1, ConfigDataFaBaoSoulSlotInfo _1)
	{
		FaBaoInfo faBaoInfo = _0024wXe(_1);
		if (faBaoInfo != null && _1 != null)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = FaBaoSoulSlotInfo._0024bHb(_1.ID);
			faBaoInfo.SoulSlotInfos.set_Item(faBaoSoulSlotInfo.SlotId, faBaoSoulSlotInfo);
			m_dsBase._0024ivc(faBaoInfo);
		}
	}
}
