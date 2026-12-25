using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SoulPlanDataContainerBase : ISoulPlanDataContainerBase
{
	private SoulPlanDataSectionBase _0024mtb;

	public virtual void _0024jgD(SoulPlanDataSectionBase p1)
	{
		_0024mtb = p1;
	}

	public List<SoulPlanInfo> _0024aJE()
	{
		return _0024mtb.m_soulPlanInfoList;
	}

	public SoulPlanInfo _0024AJE(int p1)
	{
		foreach (SoulPlanInfo soulPlanInfo in _0024mtb.m_soulPlanInfoList)
		{
			if (soulPlanInfo.m_instanceId == p1)
			{
				return soulPlanInfo;
			}
		}
		return null;
	}

	public int _0024bJE()
	{
		return _0024mtb.m_soulPlanInfoList.Count;
	}

	public void _0024BJE(int p1)
	{
		SoulPlanInfo soulPlanInfo = _0024AJE(p1);
		if (soulPlanInfo != null)
		{
			_0024mtb.m_soulPlanInfoList.Remove(soulPlanInfo);
			_0024mtb._0024wHd();
		}
	}

	public void _0024cJE(SoulPlanInfo p1)
	{
		_0024mtb.m_soulPlanInfoList.Remove(p1);
		_0024mtb._0024wHd();
	}

	public void _0024CJE(SoulPlanInfo p1, int p2)
	{
		_0024mtb.m_soulPlanInfoList.Insert(p2, p1);
		_0024mtb._0024wHd();
	}

	public void _0024dJE(SoulPlanInfo p1)
	{
		SoulPlanInfo soulPlanInfo = null;
		foreach (SoulPlanInfo soulPlanInfo2 in _0024mtb.m_soulPlanInfoList)
		{
			if (soulPlanInfo2.m_instanceId == p1.m_instanceId)
			{
				soulPlanInfo = soulPlanInfo2;
				break;
			}
		}
		if (soulPlanInfo != null)
		{
			soulPlanInfo.m_name = p1.m_name;
			soulPlanInfo.m_soulInstanceIds = p1.m_soulInstanceIds;
			soulPlanInfo.m_isTop = p1.m_isTop;
			_0024mtb._0024wHd();
		}
	}

	public int _0024DJE()
	{
		return _0024mtb.m_filterPlanInfos.Count;
	}

	public SoulFilterPlanInfo _0024eJE(int p1)
	{
		if (p1 < 0 || p1 >= _0024mtb.m_filterPlanInfos.Count)
		{
			return null;
		}
		return _0024mtb.m_filterPlanInfos.get_Item(p1);
	}

	public void _0024EJE(SoulFilterPlanInfo p1)
	{
		if (p1 != null)
		{
			_0024mtb.m_filterPlanInfos.Add(p1);
			_0024mtb._0024wHd();
		}
	}

	public void _0024fJE(List<SoulFilterPlanInfo> p1)
	{
		if (p1 != null)
		{
			_0024mtb.m_filterPlanInfos.AddRange(p1);
			_0024mtb._0024wHd();
		}
	}

	public void _0024FJE(int p1, SoulFilterPlanInfo p2)
	{
		if (p2 != null)
		{
			_0024mtb.m_filterPlanInfos.set_Item(p1, p2);
			_0024mtb._0024wHd();
		}
	}

	public void _0024gJE(int p1, string p2)
	{
		SoulFilterPlanInfo soulFilterPlanInfo = _0024eJE(p1);
		if (soulFilterPlanInfo != null && p2 != null)
		{
			soulFilterPlanInfo.Name = p2;
			_0024mtb._0024wHd();
		}
	}

	public void _0024GJE(int p1)
	{
		if (p1 >= 0 && p1 < _0024mtb.m_filterPlanInfos.Count)
		{
			_0024mtb.m_filterPlanInfos.RemoveAt(p1);
			_0024mtb._0024wHd();
		}
	}
}
