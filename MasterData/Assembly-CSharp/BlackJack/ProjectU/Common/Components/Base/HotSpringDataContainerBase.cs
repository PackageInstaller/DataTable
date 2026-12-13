using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class HotSpringDataContainerBase : IHotSpringDataContainerBase
{
	private HotSpringDataSectionBase _0024Ssb;

	public virtual void _0024NED(HotSpringDataSectionBase _1)
	{
		_0024Ssb = _1;
	}

	public void _0024oAE()
	{
		_0024Ssb._0024zvc();
	}

	public int _0024OAE(int _1)
	{
		_0024Ssb.m_levelScores.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024pAE(int _1, int _1)
	{
		_0024Ssb.m_levelScores.set_Item(_1, _1);
		_0024Ssb._0024uGd();
	}

	public int _0024PAE(int _1)
	{
		if (!_0024Ssb.m_roleInfos.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value.Feeling;
	}

	public HotSpringRoleInfo _0024qAE(int _1)
	{
		_0024Ssb.m_roleInfos.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024QAE(int _1, int _1, int _1, int _1, int _1)
	{
		if (!_0024Ssb.m_roleInfos.TryGetValue(_1, out var value))
		{
			value = new HotSpringRoleInfo
			{
				RoleId = _1
			};
			_0024Ssb.m_roleInfos.Add(_1, value);
		}
		value.MeetCount++;
		value.HeartCount = _1;
		value.FinishWishCount = _1;
		value.FinishTimeLimitWishCount = _1;
		value.Feeling = _1;
		_0024Ssb._0024uGd();
	}

	public bool _0024rAE(int _1, int _1)
	{
		if (!_0024Ssb.m_roleInfos.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.FeelingRewardRecords.Contains(_1);
	}

	public void _0024RAE(int _1, int _1)
	{
		if (_0024Ssb.m_roleInfos.TryGetValue(_1, out var value) && value.FeelingRewardRecords.Add(_1))
		{
			_0024Ssb._0024uGd();
		}
	}

	public int _0024sAE(int _1)
	{
		int num = 0;
		foreach (HotSpringRoleInfo value in _0024Ssb.m_roleInfos.Values)
		{
			if (value.Feeling >= _1)
			{
				num++;
			}
		}
		return num;
	}

	public int _0024SAE()
	{
		return _0024Ssb.StartLevelId;
	}

	public int _0024tAE()
	{
		return _0024Ssb.StartRandomSeed;
	}

	public bool _0024TAE(int _1)
	{
		return _0024Ssb.m_randomRoles.Contains(_1);
	}

	public void _0024uAE(int _1, int _1, List<int> _1)
	{
		_0024Ssb.StartLevelId = _1;
		_0024Ssb.StartRandomSeed = _1;
		if (_1 != null)
		{
			_0024Ssb.m_randomRoles.Clear();
			foreach (int item in _1)
			{
				_0024Ssb.m_randomRoles.Add(item);
			}
		}
		_0024Ssb._0024uGd();
	}

	public void _0024UAE()
	{
		_0024Ssb.StartLevelId = 0;
		_0024Ssb.StartRandomSeed = 0;
		_0024Ssb.m_randomRoles.Clear();
		_0024Ssb._0024uGd();
	}
}
