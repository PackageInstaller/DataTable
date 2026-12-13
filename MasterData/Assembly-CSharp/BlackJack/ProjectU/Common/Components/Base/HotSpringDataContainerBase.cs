using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class HotSpringDataContainerBase : IHotSpringDataContainerBase
{
	private HotSpringDataSectionBase _0024wpb;

	public virtual void _0024qZd(HotSpringDataSectionBase _1)
	{
		_0024wpb = _1;
	}

	public void _0024uue()
	{
		_0024wpb._0024erc();
	}

	public int _0024Uue(int _1)
	{
		_0024wpb.m_levelScores.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024vue(int _1, int _1)
	{
		_0024wpb.m_levelScores.set_Item(_1, _1);
		_0024wpb._0024scd();
	}

	public int _0024Vue(int _1)
	{
		if (!_0024wpb.m_roleInfos.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value.Feeling;
	}

	public HotSpringRoleInfo _0024wue(int _1)
	{
		_0024wpb.m_roleInfos.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024Wue(int _1, int _1, int _1, int _1, int _1)
	{
		if (!_0024wpb.m_roleInfos.TryGetValue(_1, out var value))
		{
			value = new HotSpringRoleInfo
			{
				RoleId = _1
			};
			_0024wpb.m_roleInfos.Add(_1, value);
		}
		value.MeetCount++;
		value.HeartCount = _1;
		value.FinishWishCount = _1;
		value.FinishTimeLimitWishCount = _1;
		value.Feeling = _1;
		_0024wpb._0024scd();
	}

	public bool _0024xue(int _1, int _1)
	{
		if (!_0024wpb.m_roleInfos.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.FeelingRewardRecords.Contains(_1);
	}

	public void _0024Xue(int _1, int _1)
	{
		if (_0024wpb.m_roleInfos.TryGetValue(_1, out var value) && value.FeelingRewardRecords.Add(_1))
		{
			_0024wpb._0024scd();
		}
	}

	public int _0024yue(int _1)
	{
		int num = 0;
		foreach (HotSpringRoleInfo value in _0024wpb.m_roleInfos.Values)
		{
			if (value.Feeling >= _1)
			{
				num++;
			}
		}
		return num;
	}

	public int _0024Yue()
	{
		return _0024wpb.StartLevelId;
	}

	public int _0024zue()
	{
		return _0024wpb.StartRandomSeed;
	}

	public bool _0024Zue(int _1)
	{
		return _0024wpb.m_randomRoles.Contains(_1);
	}

	public void _0024aUe(int _1, int _1, List<int> _1)
	{
		_0024wpb.StartLevelId = _1;
		_0024wpb.StartRandomSeed = _1;
		if (_1 != null)
		{
			_0024wpb.m_randomRoles.Clear();
			foreach (int item in _1)
			{
				_0024wpb.m_randomRoles.Add(item);
			}
		}
		_0024wpb._0024scd();
	}

	public void _0024AUe()
	{
		_0024wpb.StartLevelId = 0;
		_0024wpb.StartRandomSeed = 0;
		_0024wpb.m_randomRoles.Clear();
		_0024wpb._0024scd();
	}
}
