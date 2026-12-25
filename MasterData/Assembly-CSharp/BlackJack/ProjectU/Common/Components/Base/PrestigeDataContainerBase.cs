using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class PrestigeDataContainerBase : IPrestigeDataContainerBase
{
	protected PrestigeDataSectionBase m_dsBase;

	public virtual void _0024tFE(PrestigeDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public bool _0024qFE(DistrictType p1)
	{
		return m_dsBase.m_districtPrestigeInfos.Exists((DistrictPrestigeInfo districtPrestigeInfo) => districtPrestigeInfo.m_districtType == p1);
	}

	public bool _0024QFE(DistrictType p1)
	{
		if (_0024qFE(p1))
		{
			return false;
		}
		DistrictPrestigeInfo item = new DistrictPrestigeInfo
		{
			m_districtType = p1,
			m_exp = 0
		};
		m_dsBase.m_districtPrestigeInfos.Add(item);
		m_dsBase._0024wHd();
		return true;
	}

	public void _0024rFE(DistrictType p1)
	{
		int num = m_dsBase.m_districtPrestigeInfos.FindIndex((DistrictPrestigeInfo districtPrestigeInfo) => districtPrestigeInfo.m_districtType == p1);
		if (num != -1)
		{
			m_dsBase.m_districtPrestigeInfos.RemoveAt(num);
			m_dsBase._0024wHd();
		}
	}

	public int _0024RFE(DistrictType p1)
	{
		return m_dsBase.m_districtPrestigeInfos.Find((DistrictPrestigeInfo districtPrestigeInfo) => districtPrestigeInfo.m_districtType == p1)?.m_exp ?? 0;
	}

	public void _0024sFE(DistrictType p1, int p2)
	{
		DistrictPrestigeInfo districtPrestigeInfo = m_dsBase.m_districtPrestigeInfos.Find((DistrictPrestigeInfo districtPrestigeInfo2) => districtPrestigeInfo2.m_districtType == p1);
		if (districtPrestigeInfo == null)
		{
			return;
		}
		if (p2 > 0)
		{
			if (districtPrestigeInfo.m_exp > 0 && int.MaxValue - districtPrestigeInfo.m_exp < p2)
			{
				districtPrestigeInfo.m_exp = int.MaxValue;
			}
			else
			{
				districtPrestigeInfo.m_exp += p2;
			}
		}
		else if (p2 < 0)
		{
			if (districtPrestigeInfo.m_exp < 0 && int.MinValue - districtPrestigeInfo.m_exp > p2)
			{
				districtPrestigeInfo.m_exp = int.MinValue;
			}
			else
			{
				districtPrestigeInfo.m_exp += p2;
			}
		}
		KeyValuePair<int, PrestigeLevel>[] prestigeLimitedExp = ConfigDataLoader.Instance.GetPrestigeLimitedExp();
		if (districtPrestigeInfo.m_exp < prestigeLimitedExp[0].Key)
		{
			districtPrestigeInfo.m_exp = prestigeLimitedExp[0].Key;
		}
		else if (districtPrestigeInfo.m_exp > prestigeLimitedExp[1].Key)
		{
			districtPrestigeInfo.m_exp = prestigeLimitedExp[1].Key;
		}
		m_dsBase._0024wHd();
	}

	public IEnumerable<DistrictPrestigeInfo> _0024SFE()
	{
		return m_dsBase.m_districtPrestigeInfos;
	}
}
