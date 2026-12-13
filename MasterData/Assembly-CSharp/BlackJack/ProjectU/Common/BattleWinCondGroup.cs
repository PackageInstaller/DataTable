using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common;

public class BattleWinCondGroup
{
	private readonly List<BattleWinConditionState> _0024ku = new List<BattleWinConditionState>();

	private readonly List<BattleWinConditionState> _0024Ku = new List<BattleWinConditionState>();

	public void _0024HRA(BattleWinConditionState _1)
	{
		if (_1.m_confInfo.PartialWin == 1)
		{
			if (!_0024Ku.Contains(_1))
			{
				_0024Ku.Add(_1);
			}
		}
		else if (!_0024ku.Contains(_1))
		{
			_0024ku.Add(_1);
		}
	}

	public bool _0024iRA()
	{
		foreach (BattleWinConditionState item in _0024ku)
		{
			if (!item.m_isMatch)
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024IRA()
	{
		if (_0024ku.Count == 0)
		{
			return _0024Ku.All((BattleWinConditionState battleWinConditionState) => battleWinConditionState.m_isMatch);
		}
		foreach (BattleWinConditionState item in _0024ku)
		{
			if (!item.m_isMatch)
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024jRA()
	{
		foreach (BattleWinConditionState item in _0024Ku)
		{
			if (item.m_isMatch)
			{
				return true;
			}
		}
		return false;
	}
}
