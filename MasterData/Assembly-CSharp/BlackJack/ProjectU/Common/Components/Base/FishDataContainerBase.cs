using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FishDataContainerBase : IFishDataContainerBase
{
	private FishDataSectionBase _0024opb;

	public virtual void _0024mZd(FishDataSectionBase _1)
	{
		_0024opb = _1;
	}

	public void _0024Wse()
	{
		_0024opb.m_levelId2HighestScore.Clear();
		_0024opb.m_fishId2CatchCount.Clear();
		_0024opb._0024scd();
	}

	public int _0024Tse()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in _0024opb.m_levelId2HighestScore)
		{
			num += item.Value;
		}
		return num;
	}

	public int _0024use(int _1)
	{
		if (!_0024opb.m_levelId2HighestScore.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value;
	}

	public void _0024Use(int _1, int _1)
	{
		_0024opb.m_levelId2HighestScore.set_Item(_1, _1);
		_0024opb._0024scd();
	}

	public void _0024vse(List<int> _1)
	{
		foreach (int item in _1)
		{
			if (!_0024opb.m_fishId2CatchCount.ContainsKey(item))
			{
				_0024opb.m_fishId2CatchCount.set_Item(item, 1);
			}
			else
			{
				_0024opb.m_fishId2CatchCount.get_Item(item)++;
			}
		}
		_0024opb._0024scd();
	}

	public int _0024Vse()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in _0024opb.m_fishId2CatchCount)
		{
			num += item.Value;
		}
		return num;
	}

	public Dictionary<int, int> _0024wse()
	{
		return _0024opb.m_fishId2CatchCount;
	}
}
