using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SoulPlanDataContainerBase : ISoulPlanDataContainerBase
{
	private SoulPlanDataSectionBase _0024tPb;

	public virtual void _0024JaD(SoulPlanDataSectionBase _1)
	{
		_0024tPb = _1;
	}

	public List<SoulPlanInfo> _0024bBE()
	{
		return _0024tPb.m_soulPlanInfoList;
	}

	public SoulPlanInfo _0024BBE(int _1)
	{
		foreach (SoulPlanInfo soulPlanInfo in _0024tPb.m_soulPlanInfoList)
		{
			if (soulPlanInfo.m_instanceId == _1)
			{
				return soulPlanInfo;
			}
		}
		return null;
	}

	public int _0024cBE()
	{
		return _0024tPb.m_soulPlanInfoList.Count;
	}

	public void _0024CBE(int _1)
	{
		SoulPlanInfo soulPlanInfo = _0024BBE(_1);
		if (soulPlanInfo != null)
		{
			_0024tPb.m_soulPlanInfoList.Remove(soulPlanInfo);
			_0024tPb._0024scd();
		}
	}

	public void _0024dBE(SoulPlanInfo _1)
	{
		_0024tPb.m_soulPlanInfoList.Remove(_1);
		_0024tPb._0024scd();
	}

	public void _0024DBE(SoulPlanInfo _1, int _1)
	{
		_0024tPb.m_soulPlanInfoList.Insert(_1, _1);
		_0024tPb._0024scd();
	}

	public void _0024eBE(SoulPlanInfo _1)
	{
		SoulPlanInfo soulPlanInfo = null;
		foreach (SoulPlanInfo soulPlanInfo2 in _0024tPb.m_soulPlanInfoList)
		{
			if (soulPlanInfo2.m_instanceId == _1.m_instanceId)
			{
				soulPlanInfo = soulPlanInfo2;
				break;
			}
		}
		if (soulPlanInfo != null)
		{
			soulPlanInfo.m_name = _1.m_name;
			soulPlanInfo.m_soulInstanceIds = _1.m_soulInstanceIds;
			soulPlanInfo.m_isTop = _1.m_isTop;
			_0024tPb._0024scd();
		}
	}

	public int _0024EBE()
	{
		return _0024tPb.m_filterPlanInfos.Count;
	}

	public SoulFilterPlanInfo _0024fBE(int _1)
	{
		if (_1 < 0 || _1 >= _0024tPb.m_filterPlanInfos.Count)
		{
			return null;
		}
		return _0024tPb.m_filterPlanInfos.get_Item(_1);
	}

	public void _0024FBE(SoulFilterPlanInfo _1)
	{
		if (_1 != null)
		{
			_0024tPb.m_filterPlanInfos.Add(_1);
			_0024tPb._0024scd();
		}
	}

	public void _0024gBE(List<SoulFilterPlanInfo> _1)
	{
		if (_1 != null)
		{
			_0024tPb.m_filterPlanInfos.AddRange(_1);
			_0024tPb._0024scd();
		}
	}

	public void _0024GBE(int _1, SoulFilterPlanInfo _1)
	{
		if (_1 != null)
		{
			_0024tPb.m_filterPlanInfos.set_Item(_1, _1);
			_0024tPb._0024scd();
		}
	}

	public void _0024hBE(int _1, string _1)
	{
		SoulFilterPlanInfo soulFilterPlanInfo = _0024fBE(_1);
		if (soulFilterPlanInfo != null && _1 != null)
		{
			soulFilterPlanInfo.Name = _1;
			_0024tPb._0024scd();
		}
	}

	public void _0024HBE(int _1)
	{
		if (_1 >= 0 && _1 < _0024tPb.m_filterPlanInfos.Count)
		{
			_0024tPb.m_filterPlanInfos.RemoveAt(_1);
			_0024tPb._0024scd();
		}
	}
}
