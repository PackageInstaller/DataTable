using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class PrestigeDataContainerBase : IPrestigeDataContainerBase
{
	protected PrestigeDataSectionBase m_dsBase;

	public virtual void _0024CEE(PrestigeDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024ZeE(DistrictType _1)
	{
		return m_dsBase.m_districtPrestigeInfos.Exists((DistrictPrestigeInfo districtPrestigeInfo) => districtPrestigeInfo.m_districtType == _1);
	}

	public bool _0024aEE(DistrictType _1)
	{
		if (_0024ZeE(_1))
		{
			return false;
		}
		DistrictPrestigeInfo item = new DistrictPrestigeInfo
		{
			m_districtType = _1,
			m_exp = 0
		};
		m_dsBase.m_districtPrestigeInfos.Add(item);
		m_dsBase._0024uGd();
		return true;
	}

	public void _0024AEE(DistrictType _1)
	{
		int num = m_dsBase.m_districtPrestigeInfos.FindIndex((DistrictPrestigeInfo districtPrestigeInfo) => districtPrestigeInfo.m_districtType == _1);
		if (num != -1)
		{
			m_dsBase.m_districtPrestigeInfos.RemoveAt(num);
			m_dsBase._0024uGd();
		}
	}

	public int _0024bEE(DistrictType _1)
	{
		return m_dsBase.m_districtPrestigeInfos.Find((DistrictPrestigeInfo districtPrestigeInfo) => districtPrestigeInfo.m_districtType == _1)?.m_exp ?? 0;
	}

	public void _0024BEE(DistrictType _1, int _1)
	{
		DistrictPrestigeInfo districtPrestigeInfo = m_dsBase.m_districtPrestigeInfos.Find((DistrictPrestigeInfo districtPrestigeInfo2) => districtPrestigeInfo2.m_districtType == _1);
		if (districtPrestigeInfo == null)
		{
			return;
		}
		if (_1 > 0)
		{
			if (districtPrestigeInfo.m_exp > 0 && int.MaxValue - districtPrestigeInfo.m_exp < _1)
			{
				districtPrestigeInfo.m_exp = int.MaxValue;
			}
			else
			{
				districtPrestigeInfo.m_exp += _1;
			}
		}
		else if (_1 < 0)
		{
			if (districtPrestigeInfo.m_exp < 0 && int.MinValue - districtPrestigeInfo.m_exp > _1)
			{
				districtPrestigeInfo.m_exp = int.MinValue;
			}
			else
			{
				districtPrestigeInfo.m_exp += _1;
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
		m_dsBase._0024uGd();
	}

	public IEnumerable<DistrictPrestigeInfo> _0024cEE()
	{
		return m_dsBase.m_districtPrestigeInfos;
	}
}
