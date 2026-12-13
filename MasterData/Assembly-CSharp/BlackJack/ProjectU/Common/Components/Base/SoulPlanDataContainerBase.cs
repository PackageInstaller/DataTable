using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SoulPlanDataContainerBase : ISoulPlanDataContainerBase
{
	private SoulPlanDataSectionBase _0024PSb;

	public virtual void _0024hfD(SoulPlanDataSectionBase _1)
	{
		_0024PSb = _1;
	}

	public List<SoulPlanInfo> _0024JiE()
	{
		return _0024PSb.m_soulPlanInfoList;
	}

	public SoulPlanInfo _0024kiE(int _1)
	{
		foreach (SoulPlanInfo soulPlanInfo in _0024PSb.m_soulPlanInfoList)
		{
			if (soulPlanInfo.m_instanceId == _1)
			{
				return soulPlanInfo;
			}
		}
		return null;
	}

	public int _0024KiE()
	{
		return _0024PSb.m_soulPlanInfoList.Count;
	}

	public void _0024liE(int _1)
	{
		SoulPlanInfo soulPlanInfo = _0024kiE(_1);
		if (soulPlanInfo != null)
		{
			_0024PSb.m_soulPlanInfoList.Remove(soulPlanInfo);
			_0024PSb._0024uGd();
		}
	}

	public void _0024LiE(SoulPlanInfo _1)
	{
		_0024PSb.m_soulPlanInfoList.Remove(_1);
		_0024PSb._0024uGd();
	}

	public void _0024miE(SoulPlanInfo _1, int _1)
	{
		_0024PSb.m_soulPlanInfoList.Insert(_1, _1);
		_0024PSb._0024uGd();
	}

	public void _0024MiE(SoulPlanInfo _1)
	{
		SoulPlanInfo soulPlanInfo = null;
		foreach (SoulPlanInfo soulPlanInfo2 in _0024PSb.m_soulPlanInfoList)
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
			_0024PSb._0024uGd();
		}
	}

	public int _0024niE()
	{
		return _0024PSb.m_filterPlanInfos.Count;
	}

	public SoulFilterPlanInfo _0024NiE(int _1)
	{
		if (_1 < 0 || _1 >= _0024PSb.m_filterPlanInfos.Count)
		{
			return null;
		}
		return _0024PSb.m_filterPlanInfos.get_Item(_1);
	}

	public void _0024oiE(SoulFilterPlanInfo _1)
	{
		if (_1 != null)
		{
			_0024PSb.m_filterPlanInfos.Add(_1);
			_0024PSb._0024uGd();
		}
	}

	public void _0024OiE(List<SoulFilterPlanInfo> _1)
	{
		if (_1 != null)
		{
			_0024PSb.m_filterPlanInfos.AddRange(_1);
			_0024PSb._0024uGd();
		}
	}

	public void _0024piE(int _1, SoulFilterPlanInfo _1)
	{
		if (_1 != null)
		{
			_0024PSb.m_filterPlanInfos.set_Item(_1, _1);
			_0024PSb._0024uGd();
		}
	}

	public void _0024PiE(int _1, string _1)
	{
		SoulFilterPlanInfo soulFilterPlanInfo = _0024NiE(_1);
		if (soulFilterPlanInfo != null && _1 != null)
		{
			soulFilterPlanInfo.Name = _1;
			_0024PSb._0024uGd();
		}
	}

	public void _0024qiE(int _1)
	{
		if (_1 >= 0 && _1 < _0024PSb.m_filterPlanInfos.Count)
		{
			_0024PSb.m_filterPlanInfos.RemoveAt(_1);
			_0024PSb._0024uGd();
		}
	}
}
