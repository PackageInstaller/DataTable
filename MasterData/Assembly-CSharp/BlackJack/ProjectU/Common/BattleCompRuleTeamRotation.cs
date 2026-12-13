using System.Collections;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompRuleTeamRotation(IBattleCompOwner _1) : BattleCompRuleNormalBase(_1)
{
	private readonly List<BattleTeamBase> _0024Uu = new List<BattleTeamBase>();

	private IBattleCompSouShenBattleEventPipe _0024vu;

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024vu = m_owner._0024aYC();
		_0024sVC(BattleCamp.Attack);
		return true;
	}

	public override IEnumerator _0024QVC()
	{
		BattleTeamBase battleTeamBase = _0024TVC();
		while (battleTeamBase != null && m_curActionCamp != battleTeamBase._0024QHA())
		{
			m_curActionCamp = battleTeamBase._0024QHA();
			yield return _0024LRA(m_curActionCamp.Value);
		}
		if (battleTeamBase != null)
		{
			yield return _0024vVC(battleTeamBase);
			BattleActorChar battleActorChar = _0024NRA();
			if (battleActorChar != null)
			{
				m_nextDefaultActionActor = battleActorChar;
				yield return _0024mRA(m_nextDefaultActionActor);
			}
		}
		else
		{
			yield return _0024VVC();
		}
	}

	public override void _0024SVC(BattleTeamBase _1)
	{
		if (!_0024Uu.Contains(_1))
		{
			_0024Uu.Add(_1);
			m_lastActionTeam = null;
			_0024rRA(_1);
		}
	}

	public override bool _0024tVC(BattleTeamBase _1)
	{
		return _0024Uu.Contains(_1);
	}

	protected override BattleTeamBase _0024TVC()
	{
		BattleTeamBase battleTeamBase = _0024kRA();
		if (battleTeamBase != null)
		{
			return battleTeamBase;
		}
		m_tempTeamList.Clear();
		foreach (BattleTeamBase item in m_compActorContainer._0024hqC())
		{
			if (item._0024rHA() != ControllerId.ControllerId_None && !_0024Uu.Contains(item))
			{
				m_tempTeamList.Add(item);
			}
		}
		m_tempTeamList.Sort(TeamActionComparison);
		if (m_tempTeamList.Count > 0)
		{
			return m_tempTeamList.get_Item(0);
		}
		return null;
	}

	protected override IEnumerator _0024VVC()
	{
		m_lastActionTeam = null;
		_0024Uu.Clear();
		return base._0024VVC();
	}

	private void _0024QRA(BattleEvent _1)
	{
		if (_0024vu != null)
		{
			_0024vu._0024XsC(_1);
		}
	}

	private void _0024rRA(BattleTeamBase _1)
	{
		BattleEventOnSouShenControllerEnd battleEventOnSouShenControllerEnd = new BattleEventOnSouShenControllerEnd(_1._0024rHA());
		_0024QRA(battleEventOnSouShenControllerEnd);
	}
}
