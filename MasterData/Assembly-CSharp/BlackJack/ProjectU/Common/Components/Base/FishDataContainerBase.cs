using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FishDataContainerBase : IFishDataContainerBase
{
	private FishDataSectionBase _0024Ksb;

	public virtual void _0024JED(FishDataSectionBase _1)
	{
		_0024Ksb = _1;
	}

	public void _0024QYe()
	{
		_0024Ksb.m_levelId2HighestScore.Clear();
		_0024Ksb.m_fishId2CatchCount.Clear();
		_0024Ksb._0024uGd();
	}

	public int _0024NYe()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in _0024Ksb.m_levelId2HighestScore)
		{
			num += item.Value;
		}
		return num;
	}

	public int _0024oYe(int _1)
	{
		if (!_0024Ksb.m_levelId2HighestScore.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value;
	}

	public void _0024OYe(int _1, int _1)
	{
		_0024Ksb.m_levelId2HighestScore.set_Item(_1, _1);
		_0024Ksb._0024uGd();
	}

	public void _0024pYe(List<int> _1)
	{
		foreach (int item in _1)
		{
			if (!_0024Ksb.m_fishId2CatchCount.ContainsKey(item))
			{
				_0024Ksb.m_fishId2CatchCount.set_Item(item, 1);
			}
			else
			{
				_0024Ksb.m_fishId2CatchCount.get_Item(item)++;
			}
		}
		_0024Ksb._0024uGd();
	}

	public int _0024PYe()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in _0024Ksb.m_fishId2CatchCount)
		{
			num += item.Value;
		}
		return num;
	}

	public Dictionary<int, int> _0024qYe()
	{
		return _0024Ksb.m_fishId2CatchCount;
	}
}
