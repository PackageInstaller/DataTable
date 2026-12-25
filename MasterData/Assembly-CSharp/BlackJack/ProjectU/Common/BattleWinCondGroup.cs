using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common;

public class BattleWinCondGroup
{
	private readonly List<BattleWinConditionState> _0024vu = new List<BattleWinConditionState>();

	private readonly List<BattleWinConditionState> _0024Vu = new List<BattleWinConditionState>();

	public void _0024AsA(BattleWinConditionState p1)
	{
		if (p1.m_confInfo.PartialWin == 1)
		{
			if (!_0024Vu.Contains(p1))
			{
				_0024Vu.Add(p1);
			}
		}
		else if (!_0024vu.Contains(p1))
		{
			_0024vu.Add(p1);
		}
	}

	public bool _0024bsA()
	{
		foreach (BattleWinConditionState item in _0024vu)
		{
			if (!item.m_isMatch)
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024BsA()
	{
		if (_0024vu.Count == 0)
		{
			return _0024Vu.All((BattleWinConditionState p1) => p1.m_isMatch);
		}
		foreach (BattleWinConditionState item in _0024vu)
		{
			if (!item.m_isMatch)
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024csA()
	{
		foreach (BattleWinConditionState item in _0024Vu)
		{
			if (item.m_isMatch)
			{
				return true;
			}
		}
		return false;
	}
}
