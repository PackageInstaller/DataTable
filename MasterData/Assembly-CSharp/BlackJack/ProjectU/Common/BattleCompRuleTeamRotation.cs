using System.Collections;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompRuleTeamRotation(IBattleCompOwner _1) : BattleCompRuleNormalBase(_1)
{
	private readonly List<BattleTeamBase> _0024Yu = new List<BattleTeamBase>();

	private IBattleCompSouShenBattleEventPipe _0024zu;

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024zu = m_owner._0024cdd();
		_0024uad(BattleCamp.Attack);
		return true;
	}

	public override IEnumerator _0024Sad()
	{
		BattleTeamBase battleTeamBase = _0024Vad();
		while (battleTeamBase != null && m_curActionCamp != battleTeamBase._0024NHA())
		{
			m_curActionCamp = battleTeamBase._0024NHA();
			yield return _0024oRA(m_curActionCamp.Value);
		}
		if (battleTeamBase != null)
		{
			yield return _0024xad(battleTeamBase);
			BattleActorChar battleActorChar = _0024qRA();
			if (battleActorChar != null)
			{
				m_nextDefaultActionActor = battleActorChar;
				yield return _0024ORA(m_nextDefaultActionActor);
			}
		}
		else
		{
			yield return _0024Xad();
		}
	}

	public override void _0024Uad(BattleTeamBase _1)
	{
		if (!_0024Yu.Contains(_1))
		{
			_0024Yu.Add(_1);
			m_lastActionTeam = null;
			_0024TRA(_1);
		}
	}

	public override bool _0024vad(BattleTeamBase _1)
	{
		return _0024Yu.Contains(_1);
	}

	protected override BattleTeamBase _0024Vad()
	{
		BattleTeamBase battleTeamBase = _0024MRA();
		if (battleTeamBase != null)
		{
			return battleTeamBase;
		}
		m_tempTeamList.Clear();
		foreach (BattleTeamBase item in m_compActorContainer._0024JUC())
		{
			if (item._0024oHA() != ControllerId.ControllerId_None && !_0024Yu.Contains(item))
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

	protected override IEnumerator _0024Xad()
	{
		m_lastActionTeam = null;
		_0024Yu.Clear();
		return base._0024Xad();
	}

	private void _0024tRA(BattleEvent _1)
	{
		if (_0024zu != null)
		{
			_0024zu._0024axC(_1);
		}
	}

	private void _0024TRA(BattleTeamBase _1)
	{
		BattleEventOnSouShenControllerEnd battleEventOnSouShenControllerEnd = new BattleEventOnSouShenControllerEnd(_1._0024oHA());
		_0024tRA(battleEventOnSouShenControllerEnd);
	}
}
