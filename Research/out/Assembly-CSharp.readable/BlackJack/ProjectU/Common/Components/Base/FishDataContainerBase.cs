using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FishDataContainerBase : IFishDataContainerBase
{
	private FishDataSectionBase _0024hSb;

	public virtual void _0024LFD(FishDataSectionBase p1)
	{
		_0024hSb = p1;
	}

	public void _0024FaE()
	{
		_0024hSb.m_levelId2HighestScore.Clear();
		_0024hSb.m_fishId2CatchCount.Clear();
		_0024hSb._0024wHd();
	}

	public int _0024CaE()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in _0024hSb.m_levelId2HighestScore)
		{
			num += item.Value;
		}
		return num;
	}

	public int _0024daE(int p1)
	{
		if (!_0024hSb.m_levelId2HighestScore.TryGetValue(p1, out var value))
		{
			return 0;
		}
		return value;
	}

	public void _0024DaE(int p1, int p2)
	{
		_0024hSb.m_levelId2HighestScore.set_Item(p1, p2);
		_0024hSb._0024wHd();
	}

	public void _0024eaE(List<int> p1)
	{
		foreach (int item in p1)
		{
			if (!_0024hSb.m_fishId2CatchCount.ContainsKey(item))
			{
				_0024hSb.m_fishId2CatchCount.set_Item(item, 1);
			}
			else
			{
				_0024hSb.m_fishId2CatchCount.get_Item(item)++;
			}
		}
		_0024hSb._0024wHd();
	}

	public int _0024EaE()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in _0024hSb.m_fishId2CatchCount)
		{
			num += item.Value;
		}
		return num;
	}

	public Dictionary<int, int> _0024faE()
	{
		return _0024hSb.m_fishId2CatchCount;
	}
}
