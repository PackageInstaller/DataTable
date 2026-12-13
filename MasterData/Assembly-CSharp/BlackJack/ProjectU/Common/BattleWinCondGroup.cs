using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common;

public class BattleWinCondGroup
{
	private readonly List<BattleWinConditionState> _0024gu = new List<BattleWinConditionState>();

	private readonly List<BattleWinConditionState> _0024Gu = new List<BattleWinConditionState>();

	public void _0024fRA(BattleWinConditionState _1)
	{
		if (_1.m_confInfo.PartialWin == 1)
		{
			if (!_0024Gu.Contains(_1))
			{
				_0024Gu.Add(_1);
			}
		}
		else if (!_0024gu.Contains(_1))
		{
			_0024gu.Add(_1);
		}
	}

	public bool _0024FRA()
	{
		foreach (BattleWinConditionState item in _0024gu)
		{
			if (!item.m_isMatch)
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024gRA()
	{
		if (_0024gu.Count == 0)
		{
			return _0024Gu.All((BattleWinConditionState battleWinConditionState) => battleWinConditionState.m_isMatch);
		}
		foreach (BattleWinConditionState item in _0024gu)
		{
			if (!item.m_isMatch)
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024GRA()
	{
		foreach (BattleWinConditionState item in _0024Gu)
		{
			if (item.m_isMatch)
			{
				return true;
			}
		}
		return false;
	}
}
