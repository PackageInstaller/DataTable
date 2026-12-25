using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class HotSpringDataContainerBase : IHotSpringDataContainerBase
{
	private HotSpringDataSectionBase _0024pSb;

	public virtual void _0024PFD(HotSpringDataSectionBase p1)
	{
		_0024pSb = p1;
	}

	public void _0024dcE()
	{
		_0024pSb._0024uwc();
	}

	public int _0024DcE(int p1)
	{
		_0024pSb.m_levelScores.TryGetValue(p1, out var value);
		return value;
	}

	public void _0024ecE(int p1, int p2)
	{
		_0024pSb.m_levelScores.set_Item(p1, p2);
		_0024pSb._0024wHd();
	}

	public int _0024EcE(int p1)
	{
		if (!_0024pSb.m_roleInfos.TryGetValue(p1, out var value))
		{
			return 0;
		}
		return value.Feeling;
	}

	public HotSpringRoleInfo _0024fcE(int p1)
	{
		_0024pSb.m_roleInfos.TryGetValue(p1, out var value);
		return value;
	}

	public void _0024FcE(int p1, int p2, int p3, int p4, int p5)
	{
		if (!_0024pSb.m_roleInfos.TryGetValue(p1, out var value))
		{
			value = new HotSpringRoleInfo
			{
				RoleId = p1
			};
			_0024pSb.m_roleInfos.Add(p1, value);
		}
		value.MeetCount++;
		value.HeartCount = p2;
		value.FinishWishCount = p3;
		value.FinishTimeLimitWishCount = p4;
		value.Feeling = p5;
		_0024pSb._0024wHd();
	}

	public bool _0024gcE(int p1, int p2)
	{
		if (!_0024pSb.m_roleInfos.TryGetValue(p1, out var value))
		{
			return false;
		}
		return value.FeelingRewardRecords.Contains(p2);
	}

	public void _0024GcE(int p1, int p2)
	{
		if (_0024pSb.m_roleInfos.TryGetValue(p1, out var value) && value.FeelingRewardRecords.Add(p2))
		{
			_0024pSb._0024wHd();
		}
	}

	public int _0024hcE(int p1)
	{
		int num = 0;
		foreach (HotSpringRoleInfo value in _0024pSb.m_roleInfos.Values)
		{
			if (value.Feeling >= p1)
			{
				num++;
			}
		}
		return num;
	}

	public int _0024HcE()
	{
		return _0024pSb.StartLevelId;
	}

	public int _0024icE()
	{
		return _0024pSb.StartRandomSeed;
	}

	public bool _0024IcE(int p1)
	{
		return _0024pSb.m_randomRoles.Contains(p1);
	}

	public void _0024jcE(int p1, int p2, List<int> p3)
	{
		_0024pSb.StartLevelId = p1;
		_0024pSb.StartRandomSeed = p2;
		if (p3 != null)
		{
			_0024pSb.m_randomRoles.Clear();
			foreach (int item in p3)
			{
				_0024pSb.m_randomRoles.Add(item);
			}
		}
		_0024pSb._0024wHd();
	}

	public void _0024JcE()
	{
		_0024pSb.StartLevelId = 0;
		_0024pSb.StartRandomSeed = 0;
		_0024pSb.m_randomRoles.Clear();
		_0024pSb._0024wHd();
	}
}
